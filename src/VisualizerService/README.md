# Space Trader Visualizer Service

This service provides real-time visualization of the Space Trader universe. It connects to Kafka and consumes position updates from various assets (ships, planets, stars, etc.) to display them in a visual representation.

## Features

- Real-time visualization of space assets
- Multiple visualization modes:
  - Basic ASCII console mode (works everywhere)
  - Advanced Spectre.Console mode with rich visuals
  - Hybrid mode (start with basic, switch to advanced)
- Auto-scaling view that adjusts to show all assets
- Display of asset information and statistics
- Velocity vectors for ships
- Color-coded asset types

## Prerequisites

- .NET 6.0 SDK
- Running Kafka instance (default: localhost:9092)
- The TickService, UniverseService, and other Space Trader services publishing position updates

## Configuration

The following settings can be adjusted in the `Program.cs` file:

- `_bootstrapServers`: Kafka server address (default: "localhost:9092")
- `_topicPositionUpdates`: Kafka topic for position updates (default: "space-trader-position-updates")
- `_consumerGroupId`: Consumer group ID (default: "visualizer-group")

## Usage

1. Build the service:
   ```
   dotnet build
   ```

2. Run the service:
   ```
   dotnet run
   ```

3. Select visualization mode:
   - 1: Basic Console (ASCII, works everywhere)
   - 2: Advanced Console (Spectre.Console, rich display)
   - 3: Hybrid (start with basic, press 'S' to switch)

4. In hybrid mode, press 'S' to switch from basic to advanced visualization.

5. Press Ctrl+C to exit the application.

## Integration with Space Trader

This visualizer integrates with the Space Trader system by consuming Kafka messages that contain position updates. The expected message format is a JSON representation of the `AssetPosition` class, which includes:

- Id: Unique identifier for the asset
- Name: Asset name
- Type: Asset type (Ship, Planet, Star, Asteroid, Space Station)
- Position: X and Y coordinates
- Velocity: X and Y velocity components
- Timestamp: Timestamp of the position update

For this visualizer to work, other services in the Space Trader system should publish position updates to the specified Kafka topic in the expected format. 