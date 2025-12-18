using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Write a C# program to check if a given positive number is a multiple of 3 or 7.*/
            Console.WriteLine("Enter a positive number: ");
            int n = int.Parse(Console.ReadLine());
            if (n <= 0)
            {
                Console.WriteLine("Please enter a positive number.");
            }
            else
            {
                if (n % 3 == 0 && n % 7 == 0)
                {
                    Console.WriteLine($"{n} is a multiple of both 3 and 7.");
                }
                else if (n % 3 == 0)
                {
                    Console.WriteLine($"{n} is a multiple of 3.");
                }
                else if (n % 7 == 0)
                {
                    Console.WriteLine($"{n} is a multiple of 7.");
                }
                else
                {
                    Console.WriteLine($"{n} is not a multiple of 3 or 7.");
                }
            }
        }
    }
}
