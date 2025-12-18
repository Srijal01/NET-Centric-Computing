/*Use a lambda with List<string> and OrderBy() to sort names alphabetically.*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string>();

            Console.Write("How many names do you want to enter? ");
            int count;
            while (!int.TryParse(Console.ReadLine(), out count) || count <= 0)
            {
                Console.Write("Invalid input. Please enter a positive integer: ");
            }

            for (int i = 0; i < count; i++)
            {
                Console.Write($"Enter name {i + 1}: ");
                string name = Console.ReadLine();
                names.Add(name);
            }

            // Use a lambda with OrderBy to sort names alphabetically
            var sortedNames = names.OrderBy(name => name).ToList();

            Console.WriteLine("\nNames sorted alphabetically:");
            foreach (var name in sortedNames)
            {
                Console.WriteLine(name);
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
