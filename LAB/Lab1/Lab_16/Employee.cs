using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_16
{
    public class Employee : Person
    {
        private string employeeId;
        private string jobTitle;
        public Employee(string first, string last, string id, string title) : base(first, last)
        {
            employeeId = id;
            jobTitle = title;
        }
        public string getEmployeeId()
        {
            return employeeId;
        }
        public override string getLastName()
        {
            return $"{lastName} ({jobTitle})";
        }
    }
}
