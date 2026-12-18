using System;
using System.Diagnostics;          // Stopwatch
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise15
{
    class Program
    {
        static async Task Main()
        {
            Task photos = LoadAsync("photos", 1000);
            Task music = LoadAsync("music", 500);
            Task videos = LoadAsync("videos", 1500);

            try
            {
                await Task.WhenAll(photos, music, videos);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine($"photos: {(photos.IsFaulted ? "FAILED" : "OK")}");
            Console.WriteLine($"music: {(music.IsFaulted ? "FAILED" : "OK")}");
            Console.WriteLine($"videos: {(videos.IsFaulted ? "FAILED" : "OK")}");
        }

        static async Task LoadAsync(string folder, int ms)
        {
            await Task.Delay(ms);

            if (folder == "music")
            {
                throw new Exception("music folder is corrupted");
            }

            Console.WriteLine($"{folder} loaded");
        }
    }
}

// Think: WhenAll waits for ALL tasks, even if one of them fails. It throws the exception
// only after the last task (videos, 1.5 s) is finished.
