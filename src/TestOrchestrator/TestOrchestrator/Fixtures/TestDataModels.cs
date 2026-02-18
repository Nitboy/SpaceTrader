namespace TestOrchestrator.Fixtures;

/// <summary>
/// Simple data models for test scenarios
/// </summary>
public record TestUniverseSetup
{
    public TestSystem[] Systems { get; init; } = Array.Empty<TestSystem>();
}

public record TestSystem
{
    public string Name { get; init; } = string.Empty;
    public TestCelestialBody[] CelestialBodies { get; init; } = Array.Empty<TestCelestialBody>();
}

public record TestCelestialBody
{
    public string Name { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public int X { get; init; }
    public int Y { get; init; }
    public string[] Resources { get; init; } = Array.Empty<string>();
    public string? Abundance { get; init; }
}

public record TestAgentSetup
{
    public string Name { get; init; } = string.Empty;
    public string Faction { get; init; } = string.Empty;
    public int Credits { get; init; }
    public string HomeBase { get; init; } = string.Empty;
    public TestShip[] Ships { get; init; } = Array.Empty<TestShip>();
}

public record TestShip
{
    public string Type { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Location { get; init; } = string.Empty;
    public string[]? Equipment { get; init; }
}

public record TestMarketSetup
{
    public TestMarket[] Markets { get; init; } = Array.Empty<TestMarket>();
}

public record TestMarket
{
    public string Location { get; init; } = string.Empty;
    public TestGood[] Goods { get; init; } = Array.Empty<TestGood>();
}

public record TestGood
{
    public string Type { get; init; } = string.Empty;
    public int Supply { get; init; }
    public int Demand { get; init; }
    public int Price { get; init; }
}

public record TestMission
{
    public string AgentId { get; init; } = string.Empty;
    public string? ShipId { get; init; }
    public string MissionType { get; init; } = string.Empty;
    public string? Origin { get; init; }
    public string? Destination { get; init; }
    public string? TargetLocation { get; init; }
    public string? Cargo { get; init; }
    public string? ResourceType { get; init; }
    public int Quantity { get; init; }
    public string? Priority { get; init; }
    public string? Objective { get; init; }
    public string? TargetArea { get; init; }
} 