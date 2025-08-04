using MatchMaking.Service.Services;

namespace MatchMaking.Service
{
    class Program
    {
        static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();
            builder.Services.AddSingleton<KafkaProducerService>();
            builder.Services.AddSingleton<MatchInfoStorage>();
            builder.Services.AddHostedService<KafkaConsumerService>();

            var app = builder.Build();
            app.MapControllers();
            app.Run();
        }
    }
}