using System;
using System.Diagnostics;          // Stopwatch
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise09
{
    class Program
    {
        static async Task Main()
        {
            Console.WriteLine("Ordering from 3 pizzerias...");

            Task<string> mario = DeliverAsync("Mario", 3000);
            Task<string> luigi = DeliverAsync("Luigi", 1500);
            Task<string> roma = DeliverAsync("Roma", 2500);

            Task<string> first = await Task.WhenAny(mario, luigi, roma);
            string name = await first;

            Console.WriteLine($"First pizza from: {name}");
        }

        static async Task<string> DeliverAsync(string pizzeria, int ms)
        {
            await Task.Delay(ms);
            return pizzeria;
        }
    }
}

// Think: WhenAny does not stop the other tasks. They were still running, but the program
// ended, so nobody waited for the pizzas from Mario and Roma.
