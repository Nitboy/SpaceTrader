#!/bin/bash

# Kafka configuration
BOOTSTRAP_SERVER="kafka:29092"
PARTITIONS=3
REPLICATION_FACTOR=1

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

echo -e "${YELLOW}Setting up Kafka topics for Space Trader${NC}"
echo "Bootstrap Server: $BOOTSTRAP_SERVER"
echo "Partitions: $PARTITIONS"
echo "Replication Factor: $REPLICATION_FACTOR"
echo ""

# Wait for Kafka to be ready
echo -e "${YELLOW}Waiting for Kafka to be ready...${NC}"
sleep 15

# Function to create topic
create_topic() {
    local topic_name=$1
    echo -e "${YELLOW}Creating topic: $topic_name${NC}"
    
    if kafka-topics --bootstrap-server $BOOTSTRAP_SERVER --create --if-not-exists --topic $topic_name --partitions $PARTITIONS --replication-factor $REPLICATION_FACTOR; then
        echo -e "${GREEN}✓ Topic '$topic_name' created successfully${NC}"
    else
        echo -e "${RED}✗ Failed to create topic '$topic_name'${NC}"
        return 1
    fi
}

# Create all required topics
echo -e "${YELLOW}Creating Kafka topics...${NC}"

# Core system topics
create_topic "simulation-ticks"
create_topic "space-trader-position-updates"
create_topic "space-trader-agent-updates"
create_topic "space-trader-agent-missions"

# Additional topics for expanded functionality
create_topic "space-trader-market-updates"
create_topic "space-trader-ship-updates"
create_topic "space-trader-system-updates"

echo ""
echo -e "${YELLOW}Listing all topics:${NC}"
kafka-topics --bootstrap-server $BOOTSTRAP_SERVER --list

echo ""
echo -e "${GREEN}Kafka setup complete!${NC}" 