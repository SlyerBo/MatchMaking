using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using System.Text.Json;

namespace MatchMaking.Worker;

public class MatchMakingWorker : BackgroundService
{
    private readonly List<string> _queue = new();
    private readonly IConsumer<Null, string> _consumer;
    private readonly IProducer<Null, string> _producer;
    private readonly int _usersPerMatch = 3;

    public MatchMakingWorker()
    {
        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = "kafka:9092",
            GroupId = "matchmaking-worker-group",
            AutoOffsetReset = AutoOffsetReset.Earliest
        };
        _consumer = new ConsumerBuilder<Null, string>(consumerConfig).Build();
        _consumer.Subscribe("matchmaking.request");

        var producerConfig = new ProducerConfig { BootstrapServers = "kafka:9092" };
        _producer = new ProducerBuilder<Null, string>(producerConfig).Build();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var consumeResult = _consumer.Consume(stoppingToken);
            var userId = consumeResult.Message.Value;

            Console.WriteLine($"Received matchmaking request from {userId}");
            _queue.Add(userId);

            if (_queue.Count >= _usersPerMatch)
            {
                var matchId = Guid.NewGuid().ToString();
                var matchInfo = new
                {
                    matchId = matchId,
                    userIds = _queue.ToArray()
                };

                var message = JsonSerializer.Serialize(matchInfo);
                await _producer.ProduceAsync("matchmaking.complete", new Message<Null, string> { Value = message });

                Console.WriteLine($"Match created: {matchId} with users: {string.Join(", ", _queue)}");
                _queue.Clear();
            }
        }
    }

    public override void Dispose()
    {
        _consumer.Close();
        _consumer.Dispose();
        _producer.Dispose();
        base.Dispose();
    }
}