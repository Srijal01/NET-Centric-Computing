using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Write a C# class 'Rectangle' that has properties for length and width. Implement methods to calculate the 
             rectangle's area and perimeter.*/
           
            Rectangle r = new Rectangle();
            r.ReadData();
            r.DisplayResults();
        }
    }
}
