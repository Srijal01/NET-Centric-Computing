using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Write a C# program to create a class Animal with variable Name, Type and Size and a function named 
             CreateAnimal() and DisplayAnimal(). Create a subclass Cat and Dog, access those variables and functions.*/
            Cat cat = new Cat();
            cat.CreateAnimal("Whiskers", "Mammal", "Small");
            cat.DisplayAnimal();
            cat.Meow();
            Console.WriteLine();
            Dog dog = new Dog();
            dog.CreateAnimal("Buddy", "Mammal", "Medium");
            dog.DisplayAnimal();
            dog.Bark();
        }
    }
}
