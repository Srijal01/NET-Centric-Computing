using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_16
{
    public class Person
    {
        protected string firstName;
        protected string lastName;
        public Person(string first, string last)
        {
            this.firstName = first;
            this.lastName = last;
        }
        public virtual string getFirstName()
        {
            return firstName;
        }
        public virtual string getLastName()
        {
            return lastName;
        }
    }
}
