using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_Exception_Handling_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a = new int[5] { 10, 20, 30, 40, 50 };
            for (int i = 0; i < 7; i++)
            {
                try
                {
                    Console.WriteLine($"a[{i}] = {a[i]}");
                }
                catch (IndexOutOfRangeException ex)
                {
                    Console.WriteLine($"Exception: Index {i} is out of bounds.");
                }
            }
        }
    }
}
