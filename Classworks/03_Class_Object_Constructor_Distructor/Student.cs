using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_Class_Object_Constructor_Distructor
{
    public class Student
    {
        int Roll;
        String Name, Address, Semester, Faculty, College;
        //Default constructor
        public Student()
        {
            this.Roll = 15;
            this.Name = "Srijal Dangol";
        }

        //parameterized constructor
        public Student(int Roll, String Name, String Address)
        {
            this.Roll = Roll;
            this.Name = Name;
            this.Address = Address;
        }

        //copy constructor
        public Student(Student s)
        {
            Roll = s.Roll;
            Name = s.Name;
            Address = s.Address;
        }

        //Destructor
        ~Student()
        {
            Console.WriteLine("Destructor called");
        }
        public void getDetail()
        {
            Console.WriteLine("Enter your Roll Number: ");
            Roll = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter your Name: ");
            Name = Console.ReadLine();
            Console.WriteLine("Enter your Address: ");
            Address = Console.ReadLine();
            Console.WriteLine("Enter your Semester: ");
            Semester = Console.ReadLine();
            Console.WriteLine("Enter your Faculty: ");
            Faculty = Console.ReadLine();
            Console.WriteLine("Enter your College: ");
            College = Console.ReadLine();
        }
        public void DisplayData()
        {
            Console.WriteLine("Roll Number: " + Roll);
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Address: " + Address);
            Console.WriteLine("Semester: " + Semester);
            Console.WriteLine("Faculty: " + Faculty);
            Console.WriteLine("College: " + College);
        }
    }
}
