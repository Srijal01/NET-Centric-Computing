/*Write a lambda expression to compute the square of a number.*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Lambda expression to compute the square of a number
            Func<int, int> square = n => n * n;

            Console.Write("Enter a number: ");
            int num;
            while (!int.TryParse(Console.ReadLine(), out num))
            {
                Console.Write("Invalid input. Please enter a valid integer: ");
            }

            Console.WriteLine($"Square of {num} is {square(num)}");

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
