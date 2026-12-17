using System;
using System.Diagnostics;          // Stopwatch
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise10
{
    class Program
    {
        static async Task Main()
        {
            Task<string> bus = ArriveAsync("Bus 12", 2000);
            Task<string> tram = ArriveAsync("Tram 5", 1000);
            Task<string> firstTask = await Task.WhenAny(bus, tram);
            string first = await firstTask;
            Console.WriteLine($"Get on the {first}!");
        }

        static async Task<string> ArriveAsync(string vehicle, int ms)
        {
            await Task.Delay(ms);
            return vehicle;
        }
    }
}

// Bug: await Task.WhenAny(...) gives us the first finished TASK (Task<string>), not a string.
// We must await it one more time to get the value.
// Think: WhenAll waits until all tasks are done, so all values are ready and it can give
// us string[]. WhenAny gives back the task itself, so we know WHICH task finished first.
