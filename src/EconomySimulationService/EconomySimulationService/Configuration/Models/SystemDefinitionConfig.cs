using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SpaceTrader.Economy.Configuration.Models
{
    public class SystemDefinitionConfig
    {
        [JsonPropertyName("system_name")]
        public required string SystemName { get; set; }

        [JsonPropertyName("nodes")]
        public List<SystemNode> Nodes { get; set; } = [];

        [JsonPropertyName("convoy_data")]
        public ConvoyData ConvoyData { get; set; } = new ConvoyData 
        {
            Name = "",
            Description = "",
            Composition = ""
        };
    }

    public class SystemNode
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }

        [JsonPropertyName("name")]
        public required string Name { get; set; }

        [JsonPropertyName("type")]
        public required string Type { get; set; }

        [JsonPropertyName("tier")]
        public required string Tier { get; set; }

        [JsonPropertyName("node_type")]
        public required string NodeType { get; set; }

        [JsonPropertyName("coordinates")]
        public Coordinates Coordinates { get; set; } = new Coordinates();

        [JsonPropertyName("description")]
        public required string Description { get; set; }

        [JsonPropertyName("distance_from_star")]
        public required string DistanceFromStar { get; set; }

        [JsonPropertyName("notes")]
        public required string Notes { get; set; }

        [JsonPropertyName("sub_nodes")]
        public List<SubNode> SubNodes { get; set; } = [];

        [JsonPropertyName("market_id")]
        public required string MarketId { get; set; }
    }

    public class Coordinates
    {
        [JsonPropertyName("x")]
        public int X { get; set; }

        [JsonPropertyName("y")]
        public int Y { get; set; }

        [JsonPropertyName("x_min")]
        public int? XMin { get; set; }

        [JsonPropertyName("y_min")]
        public int? YMin { get; set; }

        [JsonPropertyName("x_max")]
        public int? XMax { get; set; }

        [JsonPropertyName("y_max")]
        public int? YMax { get; set; }

        [JsonPropertyName("radius_inner")]
        public int? RadiusInner { get; set; }

        [JsonPropertyName("radius_outer")]
        public int? RadiusOuter { get; set; }
    }

    public class SubNode
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }

        [JsonPropertyName("name")]
        public required string Name { get; set; }

        [JsonPropertyName("type")]
        public required string Type { get; set; }

        [JsonPropertyName("description")]
        public required string Description { get; set; }

        [JsonPropertyName("economic_value")]
        public required string EconomicValue { get; set; }

        [JsonPropertyName("controlling_entity")]
        public required string ControllingEntity { get; set; }

        [JsonPropertyName("resource_production")]
        public Dictionary<string, float> ResourceProduction { get; set; } = [];

        [JsonPropertyName("facility_types")]
        public List<string> FacilityTypes { get; set; } = [];
    }

    public class ConvoyData
    {
        [JsonPropertyName("name")]
        public required string Name { get; set; }

        [JsonPropertyName("description")]
        public required string Description { get; set; }

        [JsonPropertyName("composition")]
        public required string Composition { get; set; }

        [JsonPropertyName("schedule")]
        public ConvoySchedule Schedule { get; set; } = new ConvoySchedule();

        [JsonPropertyName("docking_points")]
        public List<DockingPoint> DockingPoints { get; set; } = [];

        [JsonPropertyName("purchase_priorities")]
        public List<PurchasePriority> PurchasePriorities { get; set; } = [];

        [JsonPropertyName("import_goods")]
        public List<ImportGood> ImportGoods { get; set; } = [];
    }

    public class ConvoySchedule
    {
        [JsonPropertyName("arrival_day")]
        public int ArrivalDay { get; set; }

        [JsonPropertyName("departure_day")]
        public int DepartureDay { get; set; }

        [JsonPropertyName("cycle_days")]
        public int CycleDays { get; set; }
    }

    public class DockingPoint
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }

        [JsonPropertyName("name")]
        public required string Name { get; set; }

        [JsonPropertyName("location")]
        public required string Location { get; set; }

        [JsonPropertyName("importance")]
        public required string Importance { get; set; }

        [JsonPropertyName("resources_handled")]
        public List<string> ResourcesHandled { get; set; } = [];
    }

    public class PurchasePriority
    {
        [JsonPropertyName("resource_id")]
        public required string ResourceId { get; set; }

        [JsonPropertyName("priority")]
        public int Priority { get; set; }
    }

    public class ImportGood
    {
        [JsonPropertyName("resource_id")]
        public required string ResourceId { get; set; }

        [JsonPropertyName("price_modifier")]
        public double PriceModifier { get; set; }

        [JsonPropertyName("available_quantity")]
        public int AvailableQuantity { get; set; }
    }
} 