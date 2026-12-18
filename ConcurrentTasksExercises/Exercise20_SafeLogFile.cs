using System;
using System.Diagnostics;          // Stopwatch
using System.IO;
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise20
{
    class Program
    {
        static SemaphoreSlim fileLock = new SemaphoreSlim(1, 1);

        static async Task Main()
        {
            await File.WriteAllTextAsync("log.txt", "");

            await Task.WhenAll(WorkAsync(1), WorkAsync(2), WorkAsync(3), WorkAsync(4), WorkAsync(5));

            string[] lines = await File.ReadAllLinesAsync("log.txt");
            Console.WriteLine($"Lines in log: {lines.Length}");
        }

        static async Task WorkAsync(int id)
        {
            await Task.Delay(500);            // the work - outside of the lock

            await fileLock.WaitAsync();
            try
            {
                await File.AppendAllTextAsync("log.txt", $"Task {id} finished" + Environment.NewLine);
            }
            finally
            {
                fileLock.Release();
            }
        }
    }
}

// Think: Without the semaphore all five tasks try to open log.txt at the same time.
// Windows does not allow two writers on one file, so we get an IOException, or one
// write overwrites another and we get fewer than 5 lines.
