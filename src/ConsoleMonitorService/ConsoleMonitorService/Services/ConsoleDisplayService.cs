using Microsoft.Extensions.Logging;
using Spectre.Console;
using ConsoleMonitorService.Models;
using ConsoleMonitorService.Configuration;
using Microsoft.Extensions.Options;

namespace ConsoleMonitorService.Services;

/// <summary>
/// Service for displaying SpaceTrader messages in a formatted console interface
/// Uses Spectre.Console for rich formatting following CodeAIBehavior patterns
/// </summary>
public interface IConsoleDisplayService
{
    /// <summary>
    /// Displays a SpaceTrader message with appropriate formatting
    /// </summary>
    Task DisplayMessageAsync(SpaceTraderMessage message);
    
    /// <summary>
    /// Displays statistics summary
    /// </summary>
    Task DisplayStatisticsAsync(IEnumerable<MessageStatistics> statistics);
    
    /// <summary>
    /// Displays the application header
    /// </summary>
    Task DisplayHeaderAsync();
    
    /// <summary>
    /// Displays filtering and controls help
    /// </summary>
    Task DisplayHelpAsync();
}

public class ConsoleDisplayService : IConsoleDisplayService
{
    private readonly ILogger<ConsoleDisplayService> _logger;
    private readonly ConsoleMonitorConfiguration _config;
    private readonly object _consoleLock = new();

    public ConsoleDisplayService(ILogger<ConsoleDisplayService> logger, IOptions<ConsoleMonitorConfiguration> config)
    {
        _logger = logger;
        _config = config.Value;
    }

    public async Task DisplayMessageAsync(SpaceTraderMessage message)
    {
        if (!ShouldDisplayMessage(message))
            return;

        await Task.Run(() =>
        {
            lock (_consoleLock)
            {
                try
                {
                    DisplayFormattedMessage(message);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error displaying message from topic {Topic}", message.Topic);
                }
            }
        });
    }

    public async Task DisplayStatisticsAsync(IEnumerable<MessageStatistics> statistics)
    {
        await Task.Run(() =>
        {
            lock (_consoleLock)
            {
                var table = new Table()
                    .AddColumn("[bold]Topic[/]")
                    .AddColumn("[bold]Messages[/]")
                    .AddColumn("[bold]Rate/sec[/]")
                    .AddColumn("[bold]Duration[/]")
                    .AddColumn("[bold]Last Message[/]");

                foreach (var stat in statistics.OrderByDescending(s => s.MessageCount))
                {
                    table.AddRow(
                        $"[cyan]{stat.Topic}[/]",
                        $"[green]{stat.MessageCount:N0}[/]",
                        $"[yellow]{stat.MessagesPerSecond:F1}[/]",
                        $"[blue]{stat.Duration:mm\\:ss}[/]",
                        $"[gray]{stat.LastMessage:HH:mm:ss}[/]"
                    );
                }

                AnsiConsole.Clear();
                AnsiConsole.Write(new Panel(table)
                    .Header("[bold blue]SpaceTrader Message Statistics[/]")
                    .Border(BoxBorder.Rounded));
            }
        });
    }

    public async Task DisplayHeaderAsync()
    {
        await Task.Run(() =>
        {
            lock (_consoleLock)
            {
                var rule = new Rule("[bold blue]SpaceTrader Console Monitor[/]");
                rule.Justification = Justify.Center;
                AnsiConsole.Write(rule);
                
                AnsiConsole.MarkupLine($"[gray]Monitoring {_config.Topics.Count} topics • " +
                                     $"Filters: {(_config.Display.EnableFiltering ? "ON" : "OFF")} • " +
                                     $"Press [bold]Ctrl+C[/] to exit[/]");
                AnsiConsole.WriteLine();
            }
        });
    }

    public async Task DisplayHelpAsync()
    {
        await Task.Run(() =>
        {
            lock (_consoleLock)
            {
                var helpTable = new Table()
                    .AddColumn("[bold]Feature[/]")
                    .AddColumn("[bold]Description[/]");

                helpTable.AddRow("[cyan]Message Types[/]", "Position updates, ticks, market data, agent decisions");
                helpTable.AddRow("[green]Color Coding[/]", "Cyan=Universe, Green=Economy, Yellow=Agents, Blue=Time");
                helpTable.AddRow("[red]Error Handling[/]", "Failed parsing shows as generic messages");
                helpTable.AddRow("[purple]Statistics[/]", "Real-time message rates and counts");

                AnsiConsole.Write(new Panel(helpTable)
                    .Header("[bold]Console Monitor Help[/]")
                    .Border(BoxBorder.Double));
            }
        });
    }

    private void DisplayFormattedMessage(SpaceTraderMessage message)
    {
        var timestamp = message.Timestamp.ToString("HH:mm:ss.fff");
        
        switch (message)
        {
            case PositionUpdateMessage pos:
                DisplayPositionUpdate(pos, timestamp);
                break;
            case SimulationTickMessage tick:
                DisplaySimulationTick(tick, timestamp);
                break;
            case MarketUpdateMessage market:
                DisplayMarketUpdate(market, timestamp);
                break;
            case AgentDecisionMessage agent:
                DisplayAgentDecision(agent, timestamp);
                break;
            case TimeControlMessage timeControl:
                DisplayTimeControl(timeControl, timestamp);
                break;
            case GenericMessage generic:
                DisplayGenericMessage(generic, timestamp);
                break;
            default:
                DisplayUnknownMessage(message, timestamp);
                break;
        }
    }

    private void DisplayPositionUpdate(PositionUpdateMessage message, string timestamp)
    {
        if (!_config.Display.ShowPositionUpdates) return;

        // Prioritize grid coordinates if available
        string position, velocity;
        
        if (message.GridPosition != null)
        {
            position = message.GridPosition.ToString();
            velocity = message.GridVelocity?.X != 0 || message.GridVelocity?.Y != 0 
                ? $" →{message.GridVelocity}" 
                : "";
        }
        else
        {
            // Fallback to legacy coordinates
            position = message.Position.ToString();
            velocity = message.Velocity.X != 0 || message.Velocity.Y != 0 
                ? $" →{message.Velocity}" 
                : "";
        }

        var displayText = $"[gray]{timestamp}[/] [cyan]POS[/] " +
                         $"[bold]{message.AssetName}[/] ([italic]{message.AssetType}[/]) " +
                         $"@ {position}{velocity} " +
                         $"[gray]tick:{message.SimulationTick}[/]";

        // Add ship information if available
        if (message.ShipInfo != null)
        {
            var fuelStatus = message.ShipInfo.Fuel > 0 
                ? $"⛽{message.ShipInfo.Fuel}/{message.ShipInfo.MaxFuel}"
                : "[red]⛽EMPTY[/]";
                
            var modeColor = message.ShipInfo.MovementMode == "Autopilot" ? "green" : "yellow";
            
            displayText += $" [{modeColor}]{message.ShipInfo.MovementMode}[/] {fuelStatus}";
            
            if (message.ShipInfo.Destination != null)
            {
                displayText += $" →{message.ShipInfo.Destination}";
            }
        }

        AnsiConsole.MarkupLine(displayText);
    }

    private void DisplaySimulationTick(SimulationTickMessage message, string timestamp)
    {
        if (!_config.Display.ShowSimulationTicks) return;

        var scaleIndicator = message.TimeScale switch
        {
            > 1.0 => $"[red]⚡{message.TimeScale:F1}x[/]",
            < 1.0 => $"[yellow]🐌{message.TimeScale:F1}x[/]",
            _ => "[green]⏱️1.0x[/]"
        };

        var latency = message.ProcessingLatency.TotalMilliseconds;
        var latencyColor = latency > 50 ? "red" : latency > 20 ? "yellow" : "green";

        AnsiConsole.MarkupLine(
            $"[gray]{timestamp}[/] [blue]TICK[/] " +
            $"#{message.TickNumber} {scaleIndicator} " +
            $"[{latencyColor}]{latency:F1}ms[/] " +
            $"[gray]{message.SimulationTime:HH:mm:ss}[/]");

        if (message.ScheduledEvents.Any())
        {
            AnsiConsole.MarkupLine($"     [purple]Events: {string.Join(", ", message.ScheduledEvents)}[/]");
        }
    }

    private void DisplayMarketUpdate(MarketUpdateMessage message, string timestamp)
    {
        if (!_config.Display.ShowMarketUpdates) return;

        var movementIcon = message.PriceMovement switch
        {
            "UP" => "[green]↗[/]",
            "DOWN" => "[red]↘[/]",
            "STABLE" => "[gray]→[/]",
            _ => "[blue]★[/]"
        };

        AnsiConsole.MarkupLine(
            $"[gray]{timestamp}[/] [green]MKT[/] " +
            $"{movementIcon} [bold]{message.Commodity}[/] " +
            $"@ [italic]{message.MarketName}[/] " +
            $"${message.Price:F2} " +
            $"[gray]S:{message.Supply} D:{message.Demand}[/]");
    }

    private void DisplayAgentDecision(AgentDecisionMessage message, string timestamp)
    {
        if (!_config.Display.ShowAgentDecisions) return;

        var confidenceColor = message.Confidence switch
        {
            > 0.8 => "green",
            > 0.5 => "yellow",
            _ => "red"
        };

        AnsiConsole.MarkupLine(
            $"[gray]{timestamp}[/] [yellow]AGT[/] " +
            $"[bold]{message.AgentName}[/] → [italic]{message.Decision}[/] " +
            $"[{confidenceColor}]({message.Confidence:P0})[/] " +
            $"[gray]{message.DecisionTime.TotalMilliseconds:F0}ms[/]");

        if (!string.IsNullOrEmpty(message.Reasoning) && _config.Display.ShowDetailedReasons)
        {
            AnsiConsole.MarkupLine($"     [dim]{message.Reasoning}[/]");
        }
    }

    private void DisplayTimeControl(TimeControlMessage message, string timestamp)
    {
        if (!_config.Display.ShowTimeControl) return;

        var actionColor = message.Action switch
        {
            "start" => "green",
            "stop" => "red",
            "pause" => "yellow",
            "resume" => "blue",
            _ => "gray"
        };

        AnsiConsole.MarkupLine(
            $"[gray]{timestamp}[/] [{actionColor}]TME[/] " +
            $"[bold]{message.Action.ToUpper()}[/] " +
            $"by {message.RequestedBy} " +
            $"[gray]({message.Reason})[/]");

        if (message.Action == "scale_change" || message.Action == "resume")
        {
            AnsiConsole.MarkupLine($"     [dim]Scale: {message.PreviousTimeScale:F1}x → {message.NewTimeScale:F1}x[/]");
        }
    }

    private void DisplayGenericMessage(GenericMessage message, string timestamp)
    {
        if (!_config.Display.ShowGenericMessages) return;

        var maxLength = 80;
        var content = message.RawValue.Length > maxLength 
            ? message.RawValue[..maxLength] + "..." 
            : message.RawValue;

        AnsiConsole.MarkupLine(
            $"[gray]{timestamp}[/] [purple]GEN[/] " +
            $"[italic]{message.Topic}[/] " +
            $"[dim]{content.Replace("[", "[[").Replace("]", "]]")}[/]");
    }

    private void DisplayUnknownMessage(SpaceTraderMessage message, string timestamp)
    {
        AnsiConsole.MarkupLine(
            $"[gray]{timestamp}[/] [red]UNK[/] " +
            $"[italic]{message.Topic}[/] " +
            $"[dim]Key: {message.Key}[/]");
    }

    private bool ShouldDisplayMessage(SpaceTraderMessage message)
    {
        if (!_config.Display.EnableFiltering)
            return true;

        // Apply topic filters
        if (_config.Display.TopicFilters.Any() && 
            !_config.Display.TopicFilters.Contains(message.Topic))
            return false;

        // Apply message type filters
        return message switch
        {
            PositionUpdateMessage => _config.Display.ShowPositionUpdates,
            SimulationTickMessage => _config.Display.ShowSimulationTicks,
            MarketUpdateMessage => _config.Display.ShowMarketUpdates,
            AgentDecisionMessage => _config.Display.ShowAgentDecisions,
            TimeControlMessage => _config.Display.ShowTimeControl,
            GenericMessage => _config.Display.ShowGenericMessages,
            _ => true
        };
    }
} 