using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_Events
{
    internal class Program
    {
        public delegate string mydel(string s);
        event mydel myevent;
        public Program()
        {
            myevent += new mydel(this.welcomeuser);
        }
        public string welcomeuser(string username)
        {
            return "Welcome " + username;
        }
        static void Main(string[] args)
        {
            Program p = new Program();
            Console.WriteLine(p.myevent("Srijal"));
            Struct1 c = new Struct1();
            //c.addnum();
            ArrayList arraylist = new ArrayList();
            arraylist.Add("Srijal");
            arraylist.Add("Dangol");
            arraylist.Add("Vedas");
            arraylist.Add("Lalitpur");
            arraylist.Add("Nepal");
            arraylist.Add("12345");
            foreach(string str in arraylist)
            {
                Console.WriteLine(str);
            }
            Queue q = new Queue();
            q.Enqueue("Srijal");
            q.Enqueue("Dangol");
            while (q.Count > 0)
            {
                Console.WriteLine(q.Dequeue());
            }
            Stack s = new Stack();
            s.Push("Srijal");
            s.Push("Dangol");
            while (s.Count > 0)
            {
                Console.WriteLine(s.Pop());
            }
            Hashtable ht = new Hashtable();
            ht.Add("ID", 101);
            ht.Add("Name", "Srijal");
            ht.Add("Address", "Lalitpur");
            Console.WriteLine($"ID: {ht["ID"]}"); 
            Console.WriteLine($"Name: {ht["Name"]}");
            Console.WriteLine($"Address: {ht["Address"]}");
        }
    }
}
