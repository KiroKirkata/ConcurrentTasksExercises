using System;
using System.Diagnostics;          // Stopwatch
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise05
{
    class Program
    {
        static async Task Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;   // so that ° is shown correctly

            Stopwatch stopwatch = Stopwatch.StartNew();
            Task<int> sofiaTask = GetTemperatureAsync("Sofia");
            Task<int> pernikTask = GetTemperatureAsync("Pernik");
            Task<int> varnaTask = GetTemperatureAsync("Varna");
            int[] temps = await Task.WhenAll(sofiaTask, pernikTask, varnaTask);
            stopwatch.Stop();
            Console.WriteLine($"Sofia: {temps[0]}°C");
            Console.WriteLine($"Pernik: {temps[1]}°C");
            Console.WriteLine($"Varna: {temps[2]}°C");
            Console.WriteLine($"Took {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }

        static async Task<int> GetTemperatureAsync(string city)
        {
            await Task.Delay(1000);
            switch (city)
            {
                case "Sofia": return 12;
                case "Pernik": return 9;
                case "Varna": return 17;
                default: return 0;
            }
        }
    }
}

// Think: 100 cities one by one = 100 seconds. Together = about 1 second.
