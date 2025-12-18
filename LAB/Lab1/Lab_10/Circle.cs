using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_10
{
    public class Circle
    {
        public int r;
        public void ReadRadius()
        {
            Console.WriteLine("Enter the value of radius: ");
            r = int.Parse(Console.ReadLine());
        }
        public void DisplayResults()
        {
            double area = Math.PI * r * r;
            double circumference = 2 * Math.PI * r;
            Console.WriteLine("Area: " + area);
            Console.WriteLine("Circumference: " + circumference);
        }
    }
}
