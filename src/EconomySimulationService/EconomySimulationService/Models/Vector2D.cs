using System;
using Newtonsoft.Json;

namespace EconomySimulationService.Models
{
    public class Vector2D
    {
        [JsonProperty("x")]
        public float X { get; set; }

        [JsonProperty("y")]
        public float Y { get; set; }

        public Vector2D()
        {
        }

        public Vector2D(float x, float y)
        {
            X = x;
            Y = y;
        }

        public float Magnitude => (float)Math.Sqrt(X * X + Y * Y);

        public Vector2D Normalized
        {
            get
            {
                float mag = Magnitude;
                if (mag > 0)
                {
                    return new Vector2D(X / mag, Y / mag);
                }
                return new Vector2D(0, 0);
            }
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
            return new Vector2D(a.X / scalar, a.Y / scalar);
        }

        public static float Distance(Vector2D a, Vector2D b)
        {
            float dx = a.X - b.X;
            float dy = a.Y - b.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
} 