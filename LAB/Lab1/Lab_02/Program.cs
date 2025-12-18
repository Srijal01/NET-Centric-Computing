using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Write a C# program to print on screen the output of adding, subtracting, multiplying and dividing two numbers 
             entered by the user.*/
            Console.WriteLine("Enter First Number: ");
            int n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Second NUmber: ");
            int n2 = int.Parse(Console.ReadLine());
            int sum = n1 + n2;
            int difference = n1 - n2;
            int product = n1 * n2;
            int division = n1 / n2;
            Console.WriteLine("Results:");
            Console.WriteLine("Addition: " + sum);
            Console.WriteLine("Subtraction: " + difference);
            Console.WriteLine( "Multiplication: " + product);
            if (n2 != 0)
            {
                Console.WriteLine("Division: " + division);
            }
            else
            {
                Console.WriteLine("ERROR! Cannot divide by zero.");
            }
        }
    }
}
