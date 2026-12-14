using TAM.Core;
using TAM.Services;

namespace TAM.ConsoleApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            ITeamsService teamsService = new TeamsService();

            UI ui = new UI(teamsService);

            using CancellationTokenSource cts = new();

            Console.CancelKeyPress += (sender, e) =>
            {
                e.Cancel = true;
                cts.Cancel();
            };

            try
            {
                await ui.RunAsync(cts.Token);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Application stopped.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}