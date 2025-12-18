using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Write a C# program to swap two numbers.*/
            Console.WriteLine("Enter First Number: ");
            int n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Second Number: ");
            int n2 = int.Parse(Console.ReadLine());
            Console.WriteLine($"Before Swapping:\t First Number = {n1}, Second Number = {n2}");
            int temp = n1;
            n1 = n2;
            n2 = temp;
            Console.WriteLine($"After Swapping:\t First Number = {n1}, Second Number = {n2}");
        }
    }
}
