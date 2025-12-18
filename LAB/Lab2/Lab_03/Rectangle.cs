using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_03
{
    public class Rectangle : Shape
    {
        public Rectangle(double length, double breadth)
        {
            Length = length;
            Breadth = breadth;
        }
        public override double CalculateArea()
        {
            return Length * Breadth;
        }
    }
}
