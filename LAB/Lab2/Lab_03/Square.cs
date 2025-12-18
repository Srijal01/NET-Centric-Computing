using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_03
{
    public class Square : Shape
    {
        public Square(double side)
        {
            Length = side;
            Breadth = side;
        }
        public override double CalculateArea()
        {
            return Length * Breadth;
        }
    }

}
