using System;
using System.Diagnostics;          // Stopwatch
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise11
{
    class Program
    {
        static async Task Main()
        {
            Console.Write("Server delay (ms): ");
            int delay = int.Parse(Console.ReadLine());

            Task<string> answerTask = AskServerAsync(delay);
            Task timeout = Task.Delay(2000);

            Task finished = await Task.WhenAny(answerTask, timeout);

            if (finished == timeout)
            {
                Console.WriteLine("Timeout! The server did not answer in 2 seconds.");
            }
            else
            {
                string answer = await answerTask;
                Console.WriteLine($"Answer: {answer}");
            }
        }

        static async Task<string> AskServerAsync(int ms)
        {
            await Task.Delay(ms);
            return "Hello from the server";
        }
    }
}

// Think: With exactly 2000 both tasks finish at almost the same time. Which one wins
// depends on the timer, so the result is not always the same.
