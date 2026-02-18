using System;
using System.Collections.Generic;
using System.Numerics;
using Microsoft.Extensions.Logging;
using UniverseService.Models;

namespace UniverseService.Services
{
    public class UniverseSimulator
    {
        private readonly UniverseState _universeState;
        private readonly ShipMovementController _shipMovementController;
        private readonly bool _enableGravity;
        private readonly float _gravitationalConstant;
        
        public UniverseSimulator(UniverseState universeState, ILogger<ShipMovementController> logger, bool enableGravity = false, float gravitationalConstant = 0.1f)
        {
            _universeState = universeState;
            _shipMovementController = new ShipMovementController(logger);
            _enableGravity = enableGravity;
            _gravitationalConstant = gravitationalConstant;
        }
        
        public void Update(TimeSpan deltaTime)
        {
            // Update all ships using the turn-based movement system
            _shipMovementController.ProcessTurnMovement(_universeState.Ships);
            
            // Apply gravity if enabled
            if (_enableGravity)
            {
                ApplyGravitationalForces(deltaTime);
            }
            
            // Update positions of all assets based on their velocities
            foreach (var asset in _universeState.Assets)
            {
                // Skip if the asset is a ship (already handled by ship movement controller)
                if (asset.Type == "Ship")
                    continue;
                    
                // Update position based on velocity
                asset.Position += asset.Velocity * (float)deltaTime.TotalSeconds;
            }
        }
        
        private void ApplyGravitationalForces(TimeSpan deltaTime)
        {
            // Get all massive bodies (planets, stars, etc.)
            var massiveBodies = new List<Asset>();
            foreach (var asset in _universeState.Assets)
            {
                if (asset.Mass > 0 && (asset.Type == "Planet" || asset.Type == "Star" || asset.Type == "Moon"))
                {
                    massiveBodies.Add(asset);
                }
            }
            
            // Apply gravitational forces to all assets
            foreach (var asset in _universeState.Assets)
            {
                // Skip massive bodies themselves (or make them affect each other if desired)
                if (massiveBodies.Contains(asset))
                    continue;
                    
                // Calculate combined gravitational force from all massive bodies
                Vector2 totalForce = Vector2.Zero;
                
                foreach (var massiveBody in massiveBodies)
                {
                    // Calculate vector from asset to massive body
                    Vector2 direction = massiveBody.Position - asset.Position;
                    float distance = direction.Length();
                    
                    // Skip if too close to prevent extreme forces
                    if (distance < 1.0f)
                        continue;
                        
                    // Calculate gravitational force magnitude: F = G * m1 * m2 / r^2
                    float forceMagnitude = _gravitationalConstant * massiveBody.Mass * asset.Mass / (distance * distance);
                    
                    // Calculate force vector (direction normalized * magnitude)
                    Vector2 force = Vector2.Normalize(direction) * forceMagnitude;
                    
                    // Add to total force
                    totalForce += force;
                }
                
                // Apply force to create acceleration (F = ma, so a = F/m)
                if (asset.Mass > 0)
                {
                    Vector2 acceleration = totalForce / asset.Mass;
                    asset.Velocity += acceleration * (float)deltaTime.TotalSeconds;
                }
            }
        }
    }
} 