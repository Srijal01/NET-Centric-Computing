using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _06_Abstract_Sealed_Partial_class___interface
{
    public partial class Student
    {
        int id;
        string name;
    }
    public partial class Student
    {
        public void getDetail()
        {
            Console.WriteLine("Enter the ID: ");
            id = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the Name: ");
            name = Console.ReadLine();
        }
    }
    public partial class Student
    {
        public void displayDetail()
        {
            Console.WriteLine("ID: " + id);
            Console.WriteLine("Name: " + name);
        }
    }
}
