using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Write a C# program to compute the sum of the two numerical values. If the two values are the same, return 
             triple their sum.*/
            Console.Write("Enter First Number: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("Enter Second Number: ");
            int num2 = int.Parse(Console.ReadLine());
            int Sum = ComputeSum(num1, num2);
            Console.WriteLine("Sum: " + Sum);
        }
        static int ComputeSum(int a, int b)
        {
            if (a == b)
            {
                return 3 * (a + b);
            }
            else
            {
                return a + b;
            }
        }
    }
}
