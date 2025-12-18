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
            /*Write a C# program to check if a specified number is present in a given array of integers.*/
            int[] numbers = {10, 20, 30, 40, 50};
            Console.WriteLine("Enter a number to search: ");
            int num = int.Parse(Console.ReadLine());
            int index = -1;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == num)
                {
                    index = i;
                    break;
                }
            }
            if (index != -1)
            {
                Console.WriteLine($"{num} is present in the array at index {index}");
            }
            else
            {
                Console.WriteLine($"{num} is not present in the array.");
            }
        }
    }
}
