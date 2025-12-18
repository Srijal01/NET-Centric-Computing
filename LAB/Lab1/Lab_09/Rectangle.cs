using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_09
{
    public class Rectangle
    {
        public int Length;
        public int Width;
        public void ReadData()
        {
            Console.Write("Enter the value of length: ");
            Length = int.Parse(Console.ReadLine());
            Console.Write("Enter the value of breadth: ");
            Width = int.Parse(Console.ReadLine());
        }
        public void DisplayResults()
        {
            int area = Length * Width;
            int perimeter = 2 * (Length + Width);
            Console.WriteLine("Area: " + area);
            Console.WriteLine("Perimeter: " + perimeter);
        }
    }
}
