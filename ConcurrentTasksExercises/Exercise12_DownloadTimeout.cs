using System;
using System.Diagnostics;          // Stopwatch
using System.Net.Http;
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise12
{
    class Program
    {
        static readonly HttpClient client = new HttpClient();

        static async Task Main()
        {
            Console.Write("Timeout (ms): ");
            int ms = int.Parse(Console.ReadLine());

            string url = "https://jsonplaceholder.typicode.com/photos";

            Task<string> download = client.GetStringAsync(url);   // starts the download
            Task timeout = Task.Delay(ms);

            Task finished = await Task.WhenAny(download, timeout);

            if (finished == timeout)
            {
                Console.WriteLine($"Timeout! No answer in {ms} ms.");
            }
            else
            {
                await download;
                Console.WriteLine("Download finished in time.");
            }
        }
    }
}

// Think: The smallest timeout depends on the internet connection, the speed of the
// computer and the distance to the server, so it is different on every computer.
