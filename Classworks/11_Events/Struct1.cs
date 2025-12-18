using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_Events
{
    public struct Struct1
    {
        int a, b;
        public void addnum()
        {
            Console.WriteLine("Enter the value of a: ");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the value of b: ");
            b = int.Parse(Console.ReadLine());
            Console.WriteLine($"{a} + {b} = " + (a + b));
        }
    }
}
