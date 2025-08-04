using Confluent.Kafka;
using System.Text.Json;

namespace MatchMaking.Service.Services;

public class KafkaConsumerService : BackgroundService
{
    private readonly MatchInfoStorage _storage;
    private readonly IConsumer<Null, string> _consumer;

    public KafkaConsumerService(MatchInfoStorage storage)
    {
        _storage = storage;

        var config = new ConsumerConfig
        {
            BootstrapServers = "kafka:9092",
            GroupId = "matchmaking-service-consumer-group",
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        _consumer = new ConsumerBuilder<Null, string>(config).Build();
        _consumer.Subscribe("matchmaking.complete");
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        return Task.Run(() =>
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var consumeResult = _consumer.Consume(stoppingToken);
                var message = consumeResult.Message.Value;

                try
                {
                    var matchInfo = JsonSerializer.Deserialize<MatchInfoDto>(message);

                    if (matchInfo != null)
                    {
                        var match = new MatchInfo(matchInfo.matchId, matchInfo.userIds);
                        _storage.AddMatch(match);
                        Console.WriteLine($"Match stored: {matchInfo.matchId}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to process message: {ex.Message}");
                }
            }
        }, stoppingToken);
    }

    public override void Dispose()
    {
        _consumer.Close();
        _consumer.Dispose();
        base.Dispose();
    }

    private record MatchInfoDto(string matchId, List<string> userIds);
}