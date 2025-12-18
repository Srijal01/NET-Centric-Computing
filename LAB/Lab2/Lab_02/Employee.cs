using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_02
{
    public abstract class Employee
    {
        public string Name;
        public int ID;
        public void ShowDetails()
        {
            Console.WriteLine($"Employee ID: {ID}, Name: {Name}");
        }
        public abstract void CalculateSalary();
    }

}
