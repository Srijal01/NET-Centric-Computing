using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Inheritance i = new Inheritance();
            childClass c = new childClass();
            c.getDetail();
            c.getData();
            c.DisplayDetail();
            c.DisplayData();
        }
    }
}
