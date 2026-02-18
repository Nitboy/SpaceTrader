using System.Text.Json.Serialization;

namespace VisualizerService.Models
{
    public class Asset
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
        
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;
        
        [JsonPropertyName("position")]
        public Position Position { get; set; } = new Position();
        
        [JsonPropertyName("velocity")]
        public Velocity Velocity { get; set; } = new Velocity();
        
        [JsonPropertyName("timestamp")]
        public long Timestamp { get; set; }
    }

    public class Position
    {
        [JsonPropertyName("x")]
        public float X { get; set; }
        
        [JsonPropertyName("y")]
        public float Y { get; set; }
    }

    public class Velocity
    {
        [JsonPropertyName("x")]
        public float X { get; set; }
        
        [JsonPropertyName("y")]
        public float Y { get; set; }
    }
} 