using ConsoleMonitorService.Models;

namespace ConsoleMonitorService.Services;

public interface IStatisticsService
{
    void RecordMessage(string topic, SpaceTraderMessage message);
    IEnumerable<MessageStatistics> GetStatistics();
    void Reset();
}

public class StatisticsService : IStatisticsService
{
    private readonly Dictionary<string, TopicStatistics> _topicStats = new();
    private readonly object _lock = new();

    public void RecordMessage(string topic, SpaceTraderMessage message)
    {
        lock (_lock)
        {
            if (!_topicStats.ContainsKey(topic))
            {
                _topicStats[topic] = new TopicStatistics(topic);
            }

            _topicStats[topic].RecordMessage(message);
        }
    }

    public IEnumerable<MessageStatistics> GetStatistics()
    {
        lock (_lock)
        {
            return _topicStats.Values.Select(ts => new MessageStatistics
            {
                Topic = ts.TopicName,
                MessageCount = (int)ts.MessageCount,
                FirstMessage = ts.FirstMessageTime,
                LastMessage = ts.LastMessageTime
            }).ToList();
        }
    }

    public void Reset()
    {
        lock (_lock)
        {
            _topicStats.Clear();
        }
    }
}

public class TopicStatistics
{
    public string TopicName { get; }
    public long MessageCount { get; private set; }
    public long TotalBytes { get; private set; }
    public DateTime FirstMessageTime { get; private set; }
    public DateTime LastMessageTime { get; private set; }
    public double MessagesPerSecond => 
        (LastMessageTime - FirstMessageTime).TotalSeconds > 0 
            ? MessageCount / (LastMessageTime - FirstMessageTime).TotalSeconds 
            : 0;

    public TopicStatistics(string topicName)
    {
        TopicName = topicName;
        FirstMessageTime = DateTime.UtcNow;
        LastMessageTime = DateTime.UtcNow;
    }

    public void RecordMessage(SpaceTraderMessage message)
    {
        MessageCount++;
        TotalBytes += message.RawValue?.Length ?? 0;
        LastMessageTime = DateTime.UtcNow;
        
        if (MessageCount == 1)
        {
            FirstMessageTime = message.Timestamp;
        }
    }
} 