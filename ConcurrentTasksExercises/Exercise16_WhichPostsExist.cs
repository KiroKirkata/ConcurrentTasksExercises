using System;
using System.Collections.Generic;
using System.Diagnostics;          // Stopwatch
using System.Net.Http;
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise16
{
    class Program
    {
        static async Task Main()
        {
            int[] ids = { 1, 50, 100, 101, 500 };
            HttpClient client = new HttpClient();

            List<Task<HttpResponseMessage>> tasks = new List<Task<HttpResponseMessage>>();
            foreach (int id in ids)
            {
                tasks.Add(client.GetAsync("https://jsonplaceholder.typicode.com/posts/" + id));
            }

            HttpResponseMessage[] responses = await Task.WhenAll(tasks);

            int count = 0;
            for (int i = 0; i < ids.Length; i++)
            {
                Console.WriteLine($"Post {ids[i]}: {(int)responses[i].StatusCode}");

                if (responses[i].IsSuccessStatusCode)
                {
                    count++;
                }
            }

            Console.WriteLine($"Found {count} of {ids.Length} posts.");
        }
    }
}

// Think: GetAsync gives us the response with the status code and does not throw for 404.
// GetStringAsync throws HttpRequestException for 404, so Task.WhenAll would throw too
// and we would not get any of the results.
