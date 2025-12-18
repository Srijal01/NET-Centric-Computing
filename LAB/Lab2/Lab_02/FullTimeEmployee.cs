using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_02
{
    public class FullTimeEmployee : Employee
    {
        public double MonthlySalary;
        public override void CalculateSalary()
        {
            Console.WriteLine($"Full-Time Salary: {MonthlySalary:C}");
        }
    }
}
