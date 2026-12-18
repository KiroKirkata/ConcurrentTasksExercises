using System;
using System.Diagnostics;          // Stopwatch
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise14
{
    class Program
    {
        static async Task Main()
        {
            try
            {
                await SaveGameAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            Console.WriteLine("Program finished.");
        }

        static async Task SaveGameAsync()
        {
            await Task.Delay(500);
            throw new InvalidOperationException("Disk is full");
        }
    }
}

// Bug: SaveGameAsync() was called without await, so the exception never came out in Main.
// Think: The exception was stored inside the returned Task. Nobody awaited this task,
// so nobody saw the exception and the program ended before the task even failed.
