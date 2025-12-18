using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Create an abstract class Shape. Add an abstract method CalculateArea() and a property length and breadth .Create Square and 
            Rectangle classes that inherit from Shape.*/
            Shape rectangle = new Rectangle(10, 5);
            Shape square = new Square(6);
            Console.WriteLine("Rectangle Area: " + rectangle.CalculateArea());
            Console.WriteLine("Square Area: " + square.CalculateArea());
        }
    }
}
