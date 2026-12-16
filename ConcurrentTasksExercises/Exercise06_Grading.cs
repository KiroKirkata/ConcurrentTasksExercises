using System;
using System.Collections.Generic;
using System.Diagnostics;          // Stopwatch
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise06
{
    class Program
    {
        static async Task Main()
        {
            string[] students = { "Ana", "Boris", "Maria", "Petar", "Vlad" };
            Stopwatch stopwatch = Stopwatch.StartNew();

            List<Task<int>> tasks = new List<Task<int>>();
            foreach (string student in students)
            {
                tasks.Add(GetPointsAsync(student));     // start - do NOT await here!
            }

            int[] points = await Task.WhenAll(tasks);   // now wait for all of them

            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine($"{students[i]}: {points[i]} points");
            }

            stopwatch.Stop();
            Console.WriteLine($"All tests checked in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }

        static async Task<int> GetPointsAsync(string student)
        {
            await Task.Delay(1000);
            switch (student)
            {
                case "Ana": return 85;
                case "Boris": return 72;
                case "Maria": return 91;
                case "Petar": return 64;
                default: return 58;
            }
        }
    }
}

// Think: An await inside the foreach would wait for every check before the next one
// is started - that is again one by one (5 seconds).
