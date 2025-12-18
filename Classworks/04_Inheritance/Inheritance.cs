using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_Inheritance
{
    public class Inheritance
    {
        int bookID;
        String bookName, bookAuthor;
        float bookPrice;

        public void getDetail()
        {
            Console.WriteLine("Enter the Book ID: ");
            bookID = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the Book Name: ");
            bookName = Console.ReadLine();
            Console.WriteLine("Enter the name of Book Author: ");
            bookAuthor = Console.ReadLine();
            Console.WriteLine("Enter the price of the Book: ");
            bookPrice = float.Parse(Console.ReadLine());
        }

        public void DisplayDetail()
        {
            Console.WriteLine("Book ID = " + bookID);
            Console.WriteLine("Book Name = " + bookName);
            Console.WriteLine("Book Author = " + bookAuthor);
            Console.WriteLine("Book Price = Rs." + bookPrice);
        }
    }
    public class childClass : Inheritance
    {
        public String bookFaculty;
        public void getData()
        {
            Console.WriteLine("Enter the Faculty of the Book: ");
            bookFaculty = Console.ReadLine();
        }
        public void DisplayData()
        {
            Console.WriteLine("Book Faculty = " + bookFaculty);
        }
    }
}
