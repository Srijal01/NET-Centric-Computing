using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _06_Abstract_Sealed_Partial_class___interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Washing Machine Value: ");
            WashingMachine machine = new WashingMachine();
            machine.TurnOn();
            machine.Works();
            Console.WriteLine("Microwave Class: ");
            Microwave microwave = new Microwave();
            microwave.TurnOn();
            microwave.Works();
            Student student = new Student();
            student.getDetail();
            student.displayDetail();
            TV tv = new TV();
            tv.PowerOn();
            tv.PowerOff();
            tv.ButtonUp();
            tv.ButtonDown();
            AC ac = new AC();
            ac.PowerOn();
            ac.PowerOff();
            ac.ButtonUp();
            ac.ButtonDown();
        }
    }
}
