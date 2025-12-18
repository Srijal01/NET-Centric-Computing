using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08_Interest_Calc_Lambda_exp
{
    internal class Program
    {
        Func<int, int, int, double> Interest=(int P, int T, int R) => (P*T*R)/100;
        static void Main(string[] args)
        {
            Program p = new Program();
            Console.WriteLine(p.Interest(10000,3,13));
        }
    }
}
