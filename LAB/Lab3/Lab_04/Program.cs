/*Create an enum Department { HR, IT, Finance, Marketing }. Ask the user to choose a department and display a welcome message accordingly.*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_04
{
    internal class Program
    {
        enum Department
        {
            HR = 1,
            IT,
            Finance,
            Marketing
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Choose a department:");
            Console.WriteLine("1. HR");
            Console.WriteLine("2. IT");
            Console.WriteLine("3. Finance");
            Console.WriteLine("4. Marketing");
            Console.Write("Enter the number of your choice: ");

            string input = Console.ReadLine();
            int choice;
            if (int.TryParse(input, out choice) && choice >= 1 && choice <= 4)
            {
                Department dept = (Department)choice;
                Console.WriteLine($"Welcome to the {dept} department!");
            }
            else
            {
                Console.WriteLine("Invalid choice. Please enter a number between 1 and 4.");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
