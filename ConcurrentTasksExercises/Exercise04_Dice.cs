using System;
using System.Diagnostics;          // Stopwatch
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise04
{
    class Program
    {
        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            Task<int> player1 = RollDiceAsync();
            Task<int> player2 = RollDiceAsync();
            Task<int> player3 = RollDiceAsync();

            int[] rolls = await Task.WhenAll(player1, player2, player3);
            stopwatch.Stop();

            int total = 0;
            for (int i = 0; i < rolls.Length; i++)
            {
                Console.WriteLine($"Player {i + 1}: {rolls[i]}");
                total += rolls[i];
            }

            Console.WriteLine($"Total: {total}");
            Console.WriteLine($"Took {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }

        static async Task<int> RollDiceAsync()
        {
            await Task.Delay(1000);
            return new Random().Next(1, 7);
        }
    }
}

// Think: Task.WhenAll returns the results in the same order we passed the tasks,
// not in the order they finished. So rolls[0] is always the roll of player 1.
