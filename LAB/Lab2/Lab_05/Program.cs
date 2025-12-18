using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Create a partial class Student in two separate files or sections: In one part, define properties like Name and Age. In the second
             * part, define a method ShowDetails() to display the values. Call the method from Main().*/
            Student student = new Student();
            student.Name = "Srijal";
            student.Age = 21;
            student.ShowDetails();
            Console.ReadLine(); // Keeps console window open
         
        }
    }
}

