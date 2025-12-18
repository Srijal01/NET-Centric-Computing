using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Write a C# program to create a class known as Person with methods called getFirstName() and getLastName(). Create 
            a subclass called Employee that adds a new method named getEmployeeId() and overrides the getLastName() method to 
            include the employee's job title.*/
            Employee emp = new Employee("Srijal", "Dangol", "EMP101", "CEO");
            Console.WriteLine("First Name: " + emp.getFirstName());
            Console.WriteLine("Last Name (with Job Title): " + emp.getLastName());
            Console.WriteLine("Employee ID: " + emp.getEmployeeId());
        }
    }
}
