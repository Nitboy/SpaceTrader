using System;
using System.Numerics;

namespace VisualizerService.Models
{
    public class AssetPosition
    {
        public string Id { get; set; } = string.Empty;
        
        public string Name { get; set; } = string.Empty;
        
        public string Type { get; set; } = string.Empty;
        
        public long Timestamp { get; set; }
        
        // Support both legacy Vector2D and new grid coordinates
        public Vector2D Position { get; set; } = new Vector2D();
        
        public Vector2D Velocity { get; set; } = new Vector2D();
        
        // New grid-based properties
        public GridCoordinate? GridPosition { get; set; }
        
        public GridVelocity? GridVelocity { get; set; }
        
        public float Mass { get; set; }
        
        public float Radius { get; set; }
        
        public string? ImageKey { get; set; }
        
        public string? OwnerName { get; set; }
        
        public string? OwnerFaction { get; set; }
        
        // For visualization
        public char Symbol 
        { 
            get
            {
                return Type switch
                {
                    "Ship" => '▲',
                    "Planet" => '●',
                    "Star" => '★',
                    "Asteroid" => '∗',
                    "Space Station" => '■',
                    _ => '?'
                };
            }
        }
        
        public ConsoleColor GetColor()
        {
            return Type switch
            {
                "Ship" => ConsoleColor.Cyan,
                "Planet" => ConsoleColor.Green,
                "Star" => ConsoleColor.Yellow,
                "Asteroid" => ConsoleColor.Gray,
                "Space Station" => ConsoleColor.Magenta,
                _ => ConsoleColor.White
            };
        }
        
        // Convert to Vector2 for calculations - use grid coordinates if available
        public Vector2 GetPositionVector()
        {
            if (GridPosition != null)
            {
                return new Vector2(GridPosition.X, GridPosition.Y);
            }
            return new Vector2(Position.X, Position.Y);
        }
        
        public Vector2 GetVelocityVector()
        {
            if (GridVelocity != null)
            {
                return new Vector2(GridVelocity.X, GridVelocity.Y);
            }
            return new Vector2(Velocity.X, Velocity.Y);
        }
        
        public float GetSpeed()
        {
            if (GridVelocity != null)
            {
                return (float)Math.Sqrt(GridVelocity.X * GridVelocity.X + GridVelocity.Y * GridVelocity.Y);
            }
            return (float)Math.Sqrt(Velocity.X * Velocity.X + Velocity.Y * Velocity.Y);
        }
        
        /// <summary>
        /// Get display position for rendering (prioritizes grid coordinates)
        /// </summary>
        public (float X, float Y) GetDisplayPosition()
        {
            if (GridPosition != null)
            {
                return (GridPosition.X, GridPosition.Y);
            }
            return (Position.X, Position.Y);
        }
        
        /// <summary>
        /// Get velocity for rendering velocity vectors
        /// </summary>
        public (float X, float Y) GetDisplayVelocity()
        {
            if (GridVelocity != null)
            {
                return (GridVelocity.X, GridVelocity.Y);
            }
            return (Velocity.X, Velocity.Y);
        }
    }
    
    /// <summary>
    /// Grid coordinate for simplified movement system (VisualizerService copy)
    /// </summary>
    public class GridCoordinate
    {
        public int X { get; set; }
        public int Y { get; set; }

        public GridCoordinate()
        {
            X = 0;
            Y = 0;
        }

        public GridCoordinate(int x, int y)
        {
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }

    /// <summary>
    /// Grid velocity for vector rally movement (VisualizerService copy)
    /// </summary>
    public class GridVelocity
    {
        public int X { get; set; }
        public int Y { get; set; }

        public GridVelocity()
        {
            X = 0;
            Y = 0;
        }

        public GridVelocity(int x, int y)
        {
            X = x;
            Y = y;
        }

        public int Magnitude => Math.Abs(X) + Math.Abs(Y);
        
        public bool IsZero => X == 0 && Y == 0;

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
    
    public class Vector2D
    {
        public float X { get; set; }
        public float Y { get; set; }

        public Vector2D()
        {
            X = 0;
            Y = 0;
        }

        public Vector2D(float x, float y)
        {
            X = x;
            Y = y;
        }

        public float Length()
        {
            return (float)Math.Sqrt(X * X + Y * Y);
        }

        public float DistanceTo(Vector2D other)
        {
            float dx = X - other.X;
            float dy = Y - other.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        public Vector2D Normalize()
        {
            float length = Length();
            if (length > 0)
            {
                return new Vector2D(X / length, Y / length);
            }
            return new Vector2D(0, 0);
        }

        public static Vector2D operator +(Vector2D a, Vector2D b)
        {
            return new Vector2D(a.X + b.X, a.Y + b.Y);
        }

        public static Vector2D operator -(Vector2D a, Vector2D b)
        {
            return new Vector2D(a.X - b.X, a.Y - b.Y);
        }

        public static Vector2D operator *(Vector2D a, float scalar)
        {
            return new Vector2D(a.X * scalar, a.Y * scalar);
        }

        public static Vector2D operator /(Vector2D a, float scalar)
        {
            if (scalar == 0)
            {
                throw new DivideByZeroException("Cannot divide Vector2D by zero");
            }
            return new Vector2D(a.X / scalar, a.Y / scalar);
        }

        public override string ToString()
        {
            return $"({X:F2}, {Y:F2})";
        }
    }
} 