/*Create a struct Student with fields Id, Name, and Marks. Write a program to input and display details of 3 students.*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_01
{
    internal class Program
    {
        struct Student
        {
            public int Id;
            public string Name;
            public double Marks;
        }
        static void Main(string[] args)
        {

            Student[] students = new Student[3];

            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine($"Enter details for student {i + 1}:");

                Console.Write("Id: ");
                students[i].Id = int.Parse(Console.ReadLine());

                Console.Write("Name: ");
                students[i].Name = Console.ReadLine();

                Console.Write("Marks: ");
                students[i].Marks = double.Parse(Console.ReadLine());

                Console.WriteLine();
            }

            Console.WriteLine("Student Details:");
            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine($"Student {i + 1}: Id = {students[i].Id}, Name = {students[i].Name}, Marks = {students[i].Marks}");
            }
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
