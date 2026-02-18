using System.Text.Json.Serialization;

namespace SpaceTrader.Common;

/// <summary>
/// Represents a position on the grid-based coordinate system used throughout the SpaceTrader universe.
/// This is the shared implementation used for all inter-service communication including Kafka messages.
/// </summary>
public record GridCoordinate
{
    /// <summary>
    /// X coordinate on the grid (horizontal axis)
    /// </summary>
    [JsonPropertyName("x")]
    public int X { get; init; }

    /// <summary>
    /// Y coordinate on the grid (vertical axis)
    /// </summary>
    [JsonPropertyName("y")]
    public int Y { get; init; }

    /// <summary>
    /// Creates a new GridCoordinate at origin (0, 0)
    /// </summary>
    public GridCoordinate() : this(0, 0) { }

    /// <summary>
    /// Creates a new GridCoordinate at the specified position
    /// </summary>
    /// <param name="x">X coordinate</param>
    /// <param name="y">Y coordinate</param>
    public GridCoordinate(int x, int y)
    {
        X = x;
        Y = y;
    }

    /// <summary>
    /// Calculates the Manhattan distance to another coordinate
    /// </summary>
    /// <param name="other">Target coordinate</param>
    /// <returns>Manhattan distance (|x1-x2| + |y1-y2|)</returns>
    public int DistanceTo(GridCoordinate other)
    {
        return Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
    }

    /// <summary>
    /// Creates a new coordinate by adding a velocity vector
    /// </summary>
    /// <param name="velocity">Velocity to add</param>
    /// <returns>New coordinate after movement</returns>
    public GridCoordinate Add(GridVelocity velocity)
    {
        return new GridCoordinate(X + velocity.X, Y + velocity.Y);
    }

    /// <summary>
    /// String representation of the coordinate
    /// </summary>
    /// <returns>Formatted coordinate string</returns>
    public override string ToString() => $"({X},{Y})";
}

/// <summary>
/// Represents a velocity vector in the grid-based movement system.
/// Used for ship movement and momentum calculations.
/// </summary>
public record GridVelocity
{
    /// <summary>
    /// X component of velocity (horizontal movement per turn)
    /// </summary>
    [JsonPropertyName("x")]
    public int X { get; init; }

    /// <summary>
    /// Y component of velocity (vertical movement per turn)
    /// </summary>
    [JsonPropertyName("y")]
    public int Y { get; init; }

    /// <summary>
    /// Creates a new GridVelocity with zero velocity
    /// </summary>
    public GridVelocity() : this(0, 0) { }

    /// <summary>
    /// Creates a new GridVelocity with the specified components
    /// </summary>
    /// <param name="x">X velocity component</param>
    /// <param name="y">Y velocity component</param>
    public GridVelocity(int x, int y)
    {
        X = x;
        Y = y;
    }

    /// <summary>
    /// Adds another velocity vector to this one
    /// </summary>
    /// <param name="other">Velocity to add</param>
    /// <returns>New velocity representing the sum</returns>
    public GridVelocity Add(GridVelocity other)
    {
        return new GridVelocity(X + other.X, Y + other.Y);
    }

    /// <summary>
    /// Creates a new velocity by adjusting this one by the specified thrust
    /// </summary>
    /// <param name="thrustX">Thrust in X direction (-1, 0, or +1)</param>
    /// <param name="thrustY">Thrust in Y direction (-1, 0, or +1)</param>
    /// <returns>New velocity after applying thrust</returns>
    public GridVelocity ApplyThrust(int thrustX, int thrustY)
    {
        return new GridVelocity(X + thrustX, Y + thrustY);
    }

    /// <summary>
    /// Gets the magnitude of this velocity vector (Manhattan distance)
    /// </summary>
    /// <returns>Total movement per turn</returns>
    public int Magnitude => Math.Abs(X) + Math.Abs(Y);

    /// <summary>
    /// String representation of the velocity
    /// </summary>
    /// <returns>Formatted velocity string</returns>
    public override string ToString() => $"velocity({X},{Y})";
} 