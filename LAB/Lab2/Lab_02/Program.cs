using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Create an abstract class Employee with an abstract method CalculateSalary() and a concrete method ShowDetails(). Derive two 
             * classes FullTimeEmployee and PartTimeEmployee from it. Implement the abstract method in each.*/
            FullTimeEmployee fullTime = new FullTimeEmployee
            {
                ID = 1,
                Name = "Alice",
                MonthlySalary = 4000
            };

            PartTimeEmployee partTime = new PartTimeEmployee
            {
                ID = 2,
                Name = "Bob",
                HourlyRate = 20,
                HoursWorked = 80
            };
            fullTime.ShowDetails();
            fullTime.CalculateSalary();
            Console.WriteLine();
            partTime.ShowDetails();
            partTime.CalculateSalary();
        }
    }
}
