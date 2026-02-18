using System;
using System.Collections.Generic;
using System.Numerics;

namespace UniverseService.Models
{
    public class UniverseState
    {
        public List<Asset> Assets { get; private set; } = new List<Asset>();
        public List<Ship> Ships { get; private set; } = new List<Ship>();

        public void InitializeFromSystemData(SystemData systemData)
        {
            Assets.Clear();

            // Add star
            var star = systemData.Nodes.Find(n => n.Type.Equals("Star", StringComparison.OrdinalIgnoreCase));
            if (star != null)
            {
                Assets.Add(new Asset
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = star.Name,
                    Type = "Star",
                    Position = new Vector2((float)star.Coordinates.X, (float)star.Coordinates.Y),
                    Velocity = Vector2.Zero,
                    Mass = 1000000.0f,  // Arbitrary large mass for the star
                    Description = star.Description
                });
            }

            // Add planets
            foreach (var node in systemData.Nodes)
            {
                if (node.Type.Equals("Planet", StringComparison.OrdinalIgnoreCase))
                {
                    // Calculate orbital velocity based on distance from star
                    float distanceFromStar;
                    if (node.DistanceFromStar is double distanceValue)
                    {
                        distanceFromStar = (float)distanceValue;
                    }
                    else
                    {
                        // Default distance if not specified
                        distanceFromStar = (float)Math.Sqrt(
                            Math.Pow(node.Coordinates.X, 2) + 
                            Math.Pow(node.Coordinates.Y, 2));
                    }

                    // Calculate orbital velocity (simplified model)
                    // v = sqrt(G*M/r) where G*M is a constant we'll set to 1000 for simplicity
                    float orbitalSpeed = (float)Math.Sqrt(1000 / distanceFromStar);
                    
                    // Calculate velocity vector perpendicular to position vector
                    float x = (float)node.Coordinates.X;
                    float y = (float)node.Coordinates.Y;
                    float positionDistance = (float)Math.Sqrt(x * x + y * y);
                    
                    // Normalize position vector
                    float nx = x / positionDistance;
                    float ny = y / positionDistance;
                    
                    // Perpendicular vector (for orbital motion)
                    float vx = -ny * orbitalSpeed;
                    float vy = nx * orbitalSpeed;

                    Assets.Add(new Asset
                    {
                        Id = Guid.NewGuid().ToString(),
                        Name = node.Name,
                        Type = "Planet",
                        Position = new Vector2((float)node.Coordinates.X, (float)node.Coordinates.Y),
                        Velocity = new Vector2(vx, vy),
                        Mass = 1000.0f,  // Arbitrary mass for planets
                        Description = node.Description
                    });
                }
            }

            // Add stations and facilities
            foreach (var node in systemData.Nodes)
            {
                if (node.Type.Equals("Space Station", StringComparison.OrdinalIgnoreCase) ||
                    node.Type.Equals("Orbital Facility", StringComparison.OrdinalIgnoreCase))
                {
                    // Stations have a small orbital velocity
                    float x = (float)node.Coordinates.X;
                    float y = (float)node.Coordinates.Y;
                    float positionDistance = (float)Math.Sqrt(x * x + y * y);
                    
                    // Normalize position vector
                    float nx = x / positionDistance;
                    float ny = y / positionDistance;
                    
                    // Perpendicular vector (for orbital motion)
                    float orbitalSpeed = 0.1f;  // Slow orbital speed for stations
                    float vx = -ny * orbitalSpeed;
                    float vy = nx * orbitalSpeed;

                    Assets.Add(new Asset
                    {
                        Id = Guid.NewGuid().ToString(),
                        Name = node.Name,
                        Type = node.Type,
                        Position = new Vector2((float)node.Coordinates.X, (float)node.Coordinates.Y),
                        Velocity = new Vector2(vx, vy),
                        Mass = 100.0f,  // Arbitrary mass for stations
                        Description = node.Description
                    });
                }
            }

            // Add asteroid belt (as multiple asteroid objects)
            var belt = systemData.Nodes.Find(n => n.Type.Equals("Asteroid Belt", StringComparison.OrdinalIgnoreCase));
            if (belt != null && belt.Coordinates.RadiusInner.HasValue && belt.Coordinates.RadiusOuter.HasValue)
            {
                float innerRadius = (float)belt.Coordinates.RadiusInner.Value;
                float outerRadius = (float)belt.Coordinates.RadiusOuter.Value;
                
                // Create 50 asteroids randomly distributed in the belt
                var random = new Random(42);  // Fixed seed for reproducibility
                for (int i = 0; i < 50; i++)
                {
                    // Random radius within belt
                    float radius = innerRadius + (float)random.NextDouble() * (outerRadius - innerRadius);
                    
                    // Random angle
                    float angle = (float)(random.NextDouble() * 2 * Math.PI);
                    
                    // Position
                    float x = (float)(radius * Math.Cos(angle));
                    float y = (float)(radius * Math.Sin(angle));
                    
                    // Orbital velocity
                    float orbitalSpeed = (float)Math.Sqrt(1000 / radius) * 0.8f;  // Slightly slower than planets
                    float vx = -y / radius * orbitalSpeed;
                    float vy = x / radius * orbitalSpeed;

                    Assets.Add(new Asset
                    {
                        Id = Guid.NewGuid().ToString(),
                        Name = $"Asteroid-{i+1}",
                        Type = "Asteroid",
                        Position = new Vector2(x, y),
                        Velocity = new Vector2(vx, vy),
                        Mass = 10.0f * (float)random.NextDouble(),  // Random small mass
                        Description = $"Part of {belt.Name}"
                    });
                }
            }
        }

        public void AddShip(Ship ship)
        {
            Ships.Add(ship);
            Assets.Add(ship); // Also add to the general assets list for physics simulation
        }

        public void RemoveShip(string shipId)
        {
            var ship = Ships.Find(s => s.Id == shipId);
            if (ship != null)
            {
                Ships.Remove(ship);
                Assets.RemoveAll(a => a.Id == shipId);
            }
        }

        public Ship? GetShip(string shipId)
        {
            return Ships.Find(s => s.Id == shipId);
        }

        public IEnumerable<Ship> GetShipsInRange(Vector2 position, float range)
        {
            foreach (var ship in Ships)
            {
                float distance = Vector2.Distance(position, ship.Position);
                if (distance <= range)
                {
                    yield return ship;
                }
            }
        }
    }
} 