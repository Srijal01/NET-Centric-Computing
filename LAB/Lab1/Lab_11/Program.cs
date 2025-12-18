using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*11.Write a C# class called 'Student' with properties like 'name', 'age', faculty, semester and 'grade'. 
             Implement a method to display student information.*/
            Student student = new Student();
            student.Name = "Srijal";
            student.Age = 21;
            student.Faculty = "BSc. CSIT";
            student.Semester = 6;
            student.Grade = 'A';
            student.DisplayInfo();
        }
    }
}
