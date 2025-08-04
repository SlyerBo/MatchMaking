using Confluent.Kafka;

namespace MatchMaking.Service.Services;

public class KafkaProducerService
{
    private readonly IProducer<Null, string> _producer;

    public KafkaProducerService()
    {
        var config = new ProducerConfig { BootstrapServers = "kafka:9092" };
        _producer = new ProducerBuilder<Null, string>(config).Build();
    }

    public Task SendMatchRequestAsync(string userId)
    {
        return _producer.ProduceAsync("matchmaking.request", new Message<Null, string> { Value = userId });
    }
}
