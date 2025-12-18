/*Create a program that reads an integer from the user. Handle FormatException if the input is not an integer.*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number;
            while (true)
            {
                try
                {
                    Console.Write("Enter an integer: ");
                    number = int.Parse(Console.ReadLine());
                    Console.WriteLine($"You entered: {number}");
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Input is not a valid integer. Please try again.");
                }
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
