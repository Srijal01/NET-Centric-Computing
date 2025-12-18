/*Write a program to divide two numbers. Handle DivideByZeroException gracefully.*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                try
                {
                    Console.Write("Enter the numerator: ");
                    double numerator = double.Parse(Console.ReadLine());

                    Console.Write("Enter the denominator: ");
                    double denominator = double.Parse(Console.ReadLine());

                    if (denominator == 0)
                    {
                        Console.WriteLine("Error: Division by zero is not allowed.");
                    }
                    else
                    {
                        double result = numerator / denominator;
                        Console.WriteLine($"Result: {numerator} / {denominator} = {result}");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Please enter valid numeric values.");
                }

                Console.Write("Do you want to perform another division? (y/n): ");
                string choice = Console.ReadLine();
                if (choice.Equals("n", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }
                Console.WriteLine();
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
