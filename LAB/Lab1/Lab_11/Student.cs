using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_11
{
    public class Student
    {
        public string Name;
        public int Age;
        public string Faculty;
        public int Semester;
        public char Grade;
        public void DisplayInfo()
        {
            Console.WriteLine("Student Information:");
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Age: " + Age);
            Console.WriteLine("Faculty: " + Faculty);
            Console.WriteLine("Semester: " + Semester);
            Console.WriteLine("Grade: " + Grade);
        }
    }
}
