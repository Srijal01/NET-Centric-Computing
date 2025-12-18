/*Define an enum Days { Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday }. Write a program that takes a number (1–7) and 
 * prints the corresponding day.*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_03
{
    internal class Program
    {
        enum Days
        {
            Sunday = 1,
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday
        }

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Enter a number (1-7) to get the day, or 0 to exit: ");
                string input = Console.ReadLine();
                int number;
                if (int.TryParse(input, out number))
                {
                    if (number == 0)
                    {
                        Console.WriteLine("Exiting program.");
                        break;
                    }
                    else if (number >= 1 && number <= 7)
                    {
                        Days day = (Days)number;
                        Console.WriteLine($"Day {number} is {day}.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 7, or 0 to exit.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            }
        }
    }
}
