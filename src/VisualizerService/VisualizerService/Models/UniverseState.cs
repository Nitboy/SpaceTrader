namespace VisualizerService.Models;

public class UniverseState
{
    public List<AssetPosition> Assets { get; set; } = new();
    public DateTime LastUpdate { get; set; }
    public int TotalAssets { get; set; }
    public int Ships { get; set; }
    public int CelestialBodies { get; set; }
}

public enum AssetType
{
    Ship,
    Planet,
    Star,
    Asteroid,
    SpaceStation,
    Unknown
} 