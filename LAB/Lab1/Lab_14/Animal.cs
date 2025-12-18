using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_14
{
    public class Animal
    {
        public string Name;
        public string Type;
        public string Size;
        public void CreateAnimal(string name, string type, string size)
        {
            this.Name = name;
            this.Type = type;
            this.Size = size;
        }
        public void DisplayAnimal()
        {
            Console.WriteLine("Animal Details:");
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Type: " + Type);
            Console.WriteLine("Size: " + Size);
        }
    }
    // Subclass Cat
    public class Cat : Animal
    {
        public void Meow()
        {
            Console.WriteLine(Name + " says Meow!");
        }
    }
    // Subclass Dog
    public class Dog : Animal
    {
        public void Bark()
        {
            Console.WriteLine(Name + " says Woof!");
        }
    }
}
