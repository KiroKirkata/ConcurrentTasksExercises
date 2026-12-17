using System;
using System.Diagnostics;          // Stopwatch
using System.Threading;            // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise13
{
    class Program
    {
        static async Task Main()
        {
            Console.Write("Ticket number: ");
            int number = int.Parse(Console.ReadLine());

            try
            {
                string result = await CheckTicketAsync(number);   // the exception comes out HERE
                Console.WriteLine(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Next, please!");
            }
        }

        static async Task<string> CheckTicketAsync(int number)
        {
            await Task.Delay(500);

            if (number <= 0)
            {
                throw new ArgumentException("Invalid ticket number");
            }

            return $"Ticket {number} is valid";
        }
    }
}

// Think: The exception comes out on the line with "await CheckTicketAsync(number)".
