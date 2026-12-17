using System;
using System.Diagnostics;          // Stopwatch
using System.IO;
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise08
{
    class Program
    {
        static async Task Main()
        {
            Task monday = File.WriteAllTextAsync("monday.txt", "Math, Programming");
            Task tuesday = File.WriteAllTextAsync("tuesday.txt", "English, History");
            Task wednesday = File.WriteAllTextAsync("wednesday.txt", "PE, Physics");

            await Task.WhenAll(monday, tuesday, wednesday);
            Console.WriteLine("3 files saved.");

            Task<string> readMonday = File.ReadAllTextAsync("monday.txt");
            Task<string> readTuesday = File.ReadAllTextAsync("tuesday.txt");
            Task<string> readWednesday = File.ReadAllTextAsync("wednesday.txt");

            string[] days = await Task.WhenAll(readMonday, readTuesday, readWednesday);

            Console.WriteLine($"Monday: {days[0]}");
            Console.WriteLine($"Tuesday: {days[1]}");
            Console.WriteLine($"Wednesday: {days[2]}");
        }
    }
}

// Think: If three tasks write to the same file at the same time, one of them can get an
// IOException (the file is used by another process) or some lines can be lost.
