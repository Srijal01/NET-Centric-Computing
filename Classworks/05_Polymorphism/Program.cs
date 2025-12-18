using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05_Polymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Class1 c = new Class1();
            // Console.WriteLine(c.Add(1, 2));
            Class2 c = new Class2();
            Console.WriteLine(c.Add(1, 2));
        }
    }
}
