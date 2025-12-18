using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _09_Delegates
{
    internal class Program
    {
        public delegate void addsub(int a, int b);
        public void sum(int a, int b)
        {
            Console.WriteLine("Sum is: " + (a + b));
        }
        public void difference(int a, int b) 
        {
            Console.WriteLine("Difference is: " + (a - b));
        }
        public void area(double l, double b)
        {
            Console.WriteLine("Area is: " + (l * b));
        }
        public void perimeter(double l, double b)
        {
            Console.WriteLine("Perimeter is: " + (2 * (l + b)));
        }
        public delegate void rect(double l, double b);

        static void Main(string[] args)
        {
            Program p = new Program();
            /* p.sum(10, 20);
             Console.WriteLine("-------------------------");
             p.difference(20, 10);*/
            addsub a = new addsub(p.sum);
            a += p.difference; // Multicast delegate
            a(10, 20); // Invoking the delegate
            Console.WriteLine("-------------------------");
            a(250, 540); // Invoking the delegate with different values
            Console.WriteLine("--------------------------");
            rect r = new rect(p.area);
            r += p.perimeter; // Multicast delegate
            r.Invoke(10, 20);
            Console.WriteLine("-------------------------");
            r.Invoke(250, 190);
        }
    }
}
