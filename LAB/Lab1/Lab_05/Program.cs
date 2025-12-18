using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Write a C# program that takes an age (for example 20) as input and prints something like "You look older than 
             20".*/
            Console.WriteLine("Enter your age: ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine($"You look older than {age}!");
        }
    }
}
