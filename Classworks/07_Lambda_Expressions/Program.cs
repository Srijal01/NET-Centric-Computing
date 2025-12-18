using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _07_Lambda_Expressions
{
    internal class Program
    {
        Func<int, int> sq=(int a) => a*a;
        static void Main(string[] args)
        {
            Program p = new Program();
            Console.WriteLine(p.sq(20));
        }
    }
}
