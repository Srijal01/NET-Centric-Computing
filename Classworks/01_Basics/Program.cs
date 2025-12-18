using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_Basics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            int a = 12;
            String name = "Srijal Dangol";

            Console.WriteLine("The number you passed is: " + a);

            Console.WriteLine("Your name is: " + name);

            Console.WriteLine("Enter your address: ");
            String address = Console.ReadLine();
            Console.WriteLine("Your address is: " + address);

            //Arithmetic Operations
            int x, y;
            Console.WriteLine("Enter first number: ");
            x = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter second number: ");
            y = int.Parse(Console.ReadLine());
            int z = x + y;
            Console.WriteLine("The sum of " + x + " and " + y + " is: " + z);

            //Conditional Statements
            Console.WriteLine("Enter your name and age: ");
            string Name = Console.ReadLine();
            int age = int.Parse(Console.ReadLine());
            if (age < 18)
            {
                Console.WriteLine("You are not eligible to vote.");
            }
            else
            {
                Console.WriteLine("You are eligible to vote.");
            }
        }
    }
}
