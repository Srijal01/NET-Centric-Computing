using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_02
{
    public class PartTimeEmployee : Employee
    {
        public double HourlyRate;
        public int HoursWorked;

        public override void CalculateSalary()
        {
            double salary = HourlyRate * HoursWorked;
            Console.WriteLine($"Part-Time Salary: {salary:C}");
        }
    }
}
