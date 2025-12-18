using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_Class_Object_Constructor_Distructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student std = new Student();
            Student std1 = new Student(16, "ShreeJal", "KTM");
            Student std2 = new Student(std);
            //std.getDetail();
            std.DisplayData();
            std1.DisplayData();
            Console.WriteLine("Copy Constructor:");
            std2.DisplayData();
        }
    }
}
