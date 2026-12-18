using System;
using System.Diagnostics;          // Stopwatch
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise19
{
    class Program
    {
        static SemaphoreSlim printer = new SemaphoreSlim(1, 1);

        static async Task Main()
        {
            await Task.WhenAll(PrintAsync("Ana"), PrintAsync("Boris"), PrintAsync("Maria"));
            Console.WriteLine("All pages printed.");
        }

        static async Task PrintAsync(string name)
        {
            await printer.WaitAsync();
            try
            {
                await Task.Delay(500);
                Console.WriteLine($"{name}'s page printed");
            }
            finally
            {
                printer.Release();
            }
        }
    }
}

// Bug: WaitAsync() was never followed by Release(), so after Ana the printer was never free.
// Think: finally runs even if printing throws an exception. A Release() after
// Console.WriteLine would be skipped and the other students would wait forever.
