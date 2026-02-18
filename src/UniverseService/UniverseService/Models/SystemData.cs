using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace UniverseService.Models
{
    public class SystemData
    {
        [JsonPropertyName("system_name")]
        public string SystemName { get; set; } = string.Empty;
        
        public List<Node> Nodes { get; set; } = new List<Node>();
        
        public List<Faction> Factions { get; set; } = new List<Faction>();
        
        public string Scale { get; set; } = string.Empty;
        
        public Metadata Metadata { get; set; } = new Metadata();
    }

    public class Node
    {
        public string Name { get; set; } = string.Empty;
        
        public string Type { get; set; } = string.Empty;
        
        public Coordinates Coordinates { get; set; } = new Coordinates();
        
        public string Description { get; set; } = string.Empty;
        
        [JsonPropertyName("distance_from_star")]
        public object DistanceFromStar { get; set; } = 0.0;
        
        public string? Notes { get; set; }
    }

    public class Coordinates
    {
        public double X { get; set; }
        
        public double Y { get; set; }
        
        [JsonPropertyName("x_min")]
        public double? XMin { get; set; }
        
        [JsonPropertyName("y_min")]
        public double? YMin { get; set; }
        
        [JsonPropertyName("x_max")]
        public double? XMax { get; set; }
        
        [JsonPropertyName("y_max")]
        public double? YMax { get; set; }
        
        [JsonPropertyName("radius_inner")]
        public double? RadiusInner { get; set; }
        
        [JsonPropertyName("radius_outer")]
        public double? RadiusOuter { get; set; }
    }

    public class Faction
    {
        public string Name { get; set; } = string.Empty;
        
        public string Headquarters { get; set; } = string.Empty;
        
        public string Description { get; set; } = string.Empty;
        
        public string Leader { get; set; } = string.Empty;
        
        public string Notes { get; set; } = string.Empty;
    }

    public class Metadata
    {
        public string Created { get; set; } = string.Empty;
        
        public string Version { get; set; } = string.Empty;
    }
} 