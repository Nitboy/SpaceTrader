using System;
using System.Numerics;
using Newtonsoft.Json;

namespace DataGeneratorService.Models
{
    public class CelestialBody
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("position")]
        public Vector2D Position { get; set; }

        [JsonProperty("velocity")]
        public Vector2D Velocity { get; set; }

        [JsonProperty("mass")]
        public float Mass { get; set; }

        [JsonProperty("radius")]
        public float Radius { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("distance_from_star")]
        public float? DistanceFromStar { get; set; }

        [JsonProperty("image_key")]
        public string ImageKey { get; set; }

        public CelestialBody()
        {
            Id = Guid.NewGuid().ToString();
            Name = string.Empty;
            Type = string.Empty;
            Description = string.Empty;
            ImageKey = string.Empty;
            Position = new Vector2D();
            Velocity = new Vector2D();
        }

        public CelestialBody(string name, string type, float x, float y, string? description = null)
        {
            Id = Guid.NewGuid().ToString();
            Name = name;
            Type = type;
            Position = new Vector2D { X = x, Y = y };
            Velocity = new Vector2D();
            Description = description ?? $"{type} named {name}";
            
            // Set default values based on type
            switch (Type.ToLower())
            {
                case "star":
                    Mass = 10000.0f;
                    Radius = 15.0f;
                    ImageKey = "duren";
                    break;
                case "planet":
                    Mass = 1000.0f;
                    Radius = 5.0f;
                    ImageKey = name.ToLower();
                    break;
                case "asteroid":
                    Mass = 50.0f;
                    Radius = 1.0f;
                    ImageKey = "roid1";
                    break;
                case "space station":
                    Mass = 200.0f;
                    Radius = 3.0f;
                    ImageKey = "relay";
                    break;
                default:
                    Mass = 100.0f;
                    Radius = 2.0f;
                    ImageKey = "generic";
                    break;
            }
        }

        public void UpdatePosition(float deltaTime)
        {
            Position.X += Velocity.X * deltaTime;
            Position.Y += Velocity.Y * deltaTime;
        }

        public void ApplyGravity(CelestialBody other, float deltaTime)
        {
            if (other == null || other == this)
                return;

            // Skip gravity for space stations and other artificial structures
            if (Type.ToLower() == "space station" || Type.ToLower() == "orbital facility")
                return;

            float dx = other.Position.X - Position.X;
            float dy = other.Position.Y - Position.Y;
            float distanceSquared = dx * dx + dy * dy;

            if (distanceSquared < 0.1f)
                return; // Avoid division by near-zero

            const float G = 0.1f; // Gravitational constant (adjusted for simulation)
            float force = G * (Mass * other.Mass) / distanceSquared;

            float distance = (float)Math.Sqrt(distanceSquared);
            float forceX = force * dx / distance;
            float forceY = force * dy / distance;

            // F = ma, so a = F/m
            float accelerationX = forceX / Mass;
            float accelerationY = forceY / Mass;

            Velocity.X += accelerationX * deltaTime;
            Velocity.Y += accelerationY * deltaTime;
        }
    }

    public class Vector2D
    {
        [JsonProperty("x")]
        public float X { get; set; }

        [JsonProperty("y")]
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

        public Vector2D Normalize()
        {
            float length = Length();
            if (length > 0)
            {
                return new Vector2D(X / length, Y / length);
            }
            return new Vector2D(0, 0);
        }

        public override string ToString()
        {
            return $"({X:F2}, {Y:F2})";
        }
    }
} 