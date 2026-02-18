using Confluent.Kafka;

namespace AgentBehaviorService.Tests.Integration;

/// <summary>
/// Test implementation of Kafka consumer for integration testing
/// </summary>
public class TestKafkaConsumer : IConsumer<string, string>
{
    private readonly List<string> _subscribedTopics = new();
    private bool _disposed = false;

    public string MemberId => "test-consumer";
    public List<TopicPartition> Assignment => new();
    public List<string> Subscription => _subscribedTopics;
    public IConsumerGroupMetadata ConsumerGroupMetadata => throw new NotImplementedException();
    public Handle Handle => throw new NotImplementedException();
    public string Name => "TestKafkaConsumer";

    public void Subscribe(IEnumerable<string> topics)
    {
        _subscribedTopics.AddRange(topics);
    }

    public void Subscribe(string topic)
    {
        _subscribedTopics.Add(topic);
    }

    public void Unsubscribe()
    {
        _subscribedTopics.Clear();
    }

    public void Assign(TopicPartition partition)
    {
        // No-op for testing
    }

    public void Assign(TopicPartitionOffset partition)
    {
        // No-op for testing
    }

    public void Assign(IEnumerable<TopicPartitionOffset> partitions)
    {
        // No-op for testing
    }

    public void Assign(IEnumerable<TopicPartition> partitions)
    {
        // No-op for testing
    }

    public void IncrementalAssign(IEnumerable<TopicPartitionOffset> partitions)
    {
        // No-op for testing
    }

    public void IncrementalAssign(IEnumerable<TopicPartition> partitions)
    {
        // No-op for testing
    }

    public void IncrementalUnassign(IEnumerable<TopicPartition> partitions)
    {
        // No-op for testing
    }

    public void Unassign()
    {
        // No-op for testing
    }

    public void StoreOffset(ConsumeResult<string, string> result)
    {
        // No-op for testing
    }

    public void StoreOffset(TopicPartitionOffset offset)
    {
        // No-op for testing
    }

    public ConsumeResult<string, string>? Consume(int millisecondsTimeout)
    {
        // Return null to simulate no messages for testing
        return null;
    }

    public ConsumeResult<string, string>? Consume(CancellationToken cancellationToken = default)
    {
        // Return null to simulate no messages for testing
        return null;
    }

    public ConsumeResult<string, string>? Consume(TimeSpan timeout)
    {
        // Return null to simulate no messages for testing
        return null;
    }

    public List<TopicPartitionOffset> Commit()
    {
        // Return empty list for testing
        return new List<TopicPartitionOffset>();
    }

    public void Commit(IEnumerable<TopicPartitionOffset> offsets)
    {
        // No-op for testing
    }

    public void Commit(ConsumeResult<string, string> result)
    {
        // No-op for testing
    }

    public List<TopicPartitionOffset> Committed(TimeSpan timeout)
    {
        return new List<TopicPartitionOffset>();
    }

    public List<TopicPartitionOffset> Committed(IEnumerable<TopicPartition> partitions, TimeSpan timeout)
    {
        return new List<TopicPartitionOffset>();
    }

    public Offset Position(TopicPartition partition)
    {
        return Offset.Unset;
    }

    public List<TopicPartitionOffset> OffsetsForTimes(IEnumerable<TopicPartitionTimestamp> timestampsToSearch, TimeSpan timeout)
    {
        return new List<TopicPartitionOffset>();
    }

    public WatermarkOffsets GetWatermarkOffsets(TopicPartition topicPartition)
    {
        return new WatermarkOffsets(Offset.Beginning, Offset.End);
    }

    public WatermarkOffsets QueryWatermarkOffsets(TopicPartition topicPartition, TimeSpan timeout)
    {
        return new WatermarkOffsets(Offset.Beginning, Offset.End);
    }

    public void Seek(TopicPartitionOffset tpo)
    {
        // No-op for testing
    }

    public void Pause(IEnumerable<TopicPartition> partitions)
    {
        // No-op for testing
    }

    public void Resume(IEnumerable<TopicPartition> partitions)
    {
        // No-op for testing
    }

    public void Close()
    {
        // No-op for testing
    }

    // IClient interface methods
    public int AddBrokers(string brokers)
    {
        return 0; // Return 0 for testing
    }

    public void SetSaslCredentials(string username, string password)
    {
        // No-op for testing
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
        }
    }
} 