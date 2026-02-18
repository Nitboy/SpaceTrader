using System.Numerics;

namespace UniverseService.Models
{
    public class Asset
    {
        public string Id { get; set; } = string.Empty;
        
        public string Name { get; set; } = string.Empty;
        
        public string Type { get; set; } = string.Empty;
        
        // Legacy Vector2 coordinates (for backwards compatibility)
        public Vector2 Position { get; set; }
        
        public Vector2 Velocity { get; set; }
        
        // NEW: Grid-based coordinates (primary format)
        public GridCoordinate? GridPosition { get; set; }
        
        public GridVelocity? GridVelocity { get; set; }
        
        public float Mass { get; set; } = 1.0f;
        
        public string Description { get; set; } = string.Empty;
        
        // Additional properties that could be added later:
        // - Rotation
        // - Size/dimensions
        // - Faction ownership
        // - Status/health
        // - Cargo capacity (for ships)
    }
} 