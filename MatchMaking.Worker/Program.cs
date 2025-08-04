using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace MatchMaking.Worker
{

    class Program
    {
        static void Main(string[] args)
        {
            MainAsync(args).GetAwaiter().GetResult();
        }

        private static async Task MainAsync(string[] args)
        {
            var builder = Host.CreateDefaultBuilder(args);
            builder.ConfigureServices(services => { services.AddHostedService<MatchMakingWorker>(); });
            await builder.Build().RunAsync();
        }
    }
}