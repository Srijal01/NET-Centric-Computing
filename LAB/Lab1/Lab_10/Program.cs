using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Write a C# class called 'Circle' that has a radius property. Implement methods to calculate the circle's area 
             and circumference.*/
            Circle c = new Circle();
            c.ReadRadius();
            c.DisplayResults();
        }
    }
}
