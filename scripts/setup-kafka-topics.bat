@echo off
echo Setting up Kafka topics for Space Trader

:: Kafka configuration
set BOOTSTRAP_SERVER=kafka:29092
set PARTITIONS=3
set REPLICATION_FACTOR=1
set KAFKA_CONTAINER=spacetrader-kafka-1

echo Bootstrap Server: %BOOTSTRAP_SERVER%
echo Partitions: %PARTITIONS%
echo Replication Factor: %REPLICATION_FACTOR%
echo.

:: First, make sure Kafka container is running
echo Ensuring Kafka container is running...
docker-compose up -d

:: Wait for Kafka to be fully up
echo Waiting for Kafka to start up...
timeout /t 15 /nobreak > nul

:: Function to create topic (using labels for pseudo-function)
goto :create_topics

:create_topic
set topic_name=%1
echo Creating topic: %topic_name%
docker exec -it %KAFKA_CONTAINER% kafka-topics --create --if-not-exists --topic %topic_name% --partitions %PARTITIONS% --replication-factor %REPLICATION_FACTOR% --bootstrap-server %BOOTSTRAP_SERVER%
if %errorlevel% equ 0 (
    echo [32m✓ Topic '%topic_name%' created successfully[0m
) else (
    echo [31m✗ Failed to create topic '%topic_name%'[0m
)
goto :eof

:create_topics
echo Creating Kafka topics...
echo.

:: Core system topics
call :create_topic simulation-ticks
call :create_topic space-trader-position-updates
call :create_topic space-trader-agent-updates
call :create_topic space-trader-agent-missions

:: Additional topics for expanded functionality
call :create_topic space-trader-market-updates
call :create_topic space-trader-ship-updates
call :create_topic space-trader-system-updates

echo.
echo Listing all topics:
docker exec -it %KAFKA_CONTAINER% kafka-topics --list --bootstrap-server %BOOTSTRAP_SERVER%

echo.
echo [32mKafka setup complete![0m 