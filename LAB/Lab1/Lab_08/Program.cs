using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Write a C# program to check if one of the first 4 elements in an array of integers is equal to a given element.*/
            int[] numbers = { 3, 8, 15, 6, 9, 12 };
            Console.WriteLine("Enter the element to search: ");
            int target = int.Parse(Console.ReadLine());
            for (int i = 0; i < numbers.Length && i < 4; i++)
            {
                if (numbers[i] == target)
                {
                    Console.WriteLine($"The element {target} is found among the first 4 elements.");
                    return;
                }
            }
            Console.WriteLine($"The element {target} is NOT found among the first 4 elements.");
        }
    }
}
