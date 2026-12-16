using System;
using System.Diagnostics;          // Stopwatch
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise01
{
    class Program
    {
        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            Task espresso = MakeCoffeeAsync("Espresso", 2000);   // starts now
            Task latte = MakeCoffeeAsync("Latte", 3000);         // starts now too

            await Task.WhenAll(espresso, latte);                 // wait for both

            stopwatch.Stop();
            Console.WriteLine($"Both coffees ready in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }

        static async Task MakeCoffeeAsync(string name, int ms)
        {
            Console.WriteLine($"Making {name}...");
            await Task.Delay(ms);
            Console.WriteLine($"{name} is ready");
        }
    }
}

// Think: Both coffees are made at the same time, so we only wait for the slowest one (3 s).
// One after another it would be 2 s + 3 s = 5 seconds.
