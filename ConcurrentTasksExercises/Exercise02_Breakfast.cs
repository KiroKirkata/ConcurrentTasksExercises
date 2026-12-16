using System;
using System.Diagnostics;          // Stopwatch
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise02
{
    class Program
    {
        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            await Task.WhenAll(BoilEggsAsync(), MakeToastAsync(), MakeTeaAsync());
            stopwatch.Stop();
            Console.WriteLine($"Breakfast ready in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }

        static async Task BoilEggsAsync()
        {
            await Task.Delay(3000);
            Console.WriteLine("Eggs are boiled");
        }

        static async Task MakeToastAsync()
        {
            await Task.Delay(2000);
            Console.WriteLine("Toast is ready");
        }

        static async Task MakeTeaAsync()
        {
            await Task.Delay(1000);
            Console.WriteLine("Tea is ready");
        }
    }
}

// Think: Now all three start at the same time, so the lines are printed in the order
// the tasks finish - the shortest (tea, 1 s) first, the longest (eggs, 3 s) last.
