using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10_Area_Circle_cube_num_sq_num
{
    internal class Program
    {
        public void area(double r)
        {
            Console.WriteLine("Area of Circle is: " + (Math.PI * r * r));
        }
        public void cube(double r)
        {
            Console.WriteLine("Cube of a number is: " + (r * r * r));
        }
        public void square(double r)
        {
            Console.WriteLine("Square of a number is: " + (r * r));
        }
        public delegate void areacubesquare(double r);
        static void Main(string[] args)
        {
            Program p = new Program();
            areacubesquare acs = new areacubesquare(p.area);
            acs += p.cube; // Multicast delegate
            acs += p.square; // Multicast delegate
            acs(10); // Invoking the delegate with a radius of 10
        }
    }
}
