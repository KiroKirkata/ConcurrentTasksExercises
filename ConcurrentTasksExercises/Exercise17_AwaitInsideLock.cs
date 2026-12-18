using System;
using System.Diagnostics;          // Stopwatch
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise17
{
    class Program
    {
        static SemaphoreSlim gate = new SemaphoreSlim(1, 1);   // 1 task at a time
        static int visitors = 0;

        static async Task Main()
        {
            await Task.WhenAll(AddVisitorAsync(), AddVisitorAsync(), AddVisitorAsync());
            Console.WriteLine($"Visitors: {visitors}");
        }

        static async Task AddVisitorAsync()
        {
            await gate.WaitAsync();
            try
            {
                int current = visitors;
                await Task.Delay(100);
                visitors = current + 1;
            }
            finally
            {
                gate.Release();
            }
        }
    }
}

// Think: Without protection we get "Visitors: 1". All three tasks read visitors = 0
// before any of them writes, then every one of them writes 0 + 1 = 1.
