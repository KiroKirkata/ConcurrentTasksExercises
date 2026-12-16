using System;
using System.Diagnostics;          // Stopwatch
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise03
{
    class Program
    {
        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Task first = UploadAsync("photo.jpg", 1500);
            Task second = UploadAsync("video.mp4", 2000);
            await first;
            await second;
            stopwatch.Stop();
            Console.WriteLine($"Uploaded in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }

        static async Task UploadAsync(string file, int ms)
        {
            await Task.Delay(ms);
            Console.WriteLine($"{file} uploaded");
        }
    }
}

// Bug: "await first;" was before the second upload was started, so the second upload
// started only after the first one was finished. Moving the line down starts both first.
// Think: WhenAll waits for many tasks with one line (also a list of tasks), gives us all
// results as an array, and collects the exceptions of all tasks.
