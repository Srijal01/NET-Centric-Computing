using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _06_Abstract_Sealed_Partial_class___interface
{
    public abstract class Appliance
    {
        public void TurnOn()
        {
            Console.WriteLine("Device has been powered on!");
        }
        public abstract void Works();
    }
    public class WashingMachine : Appliance
    {
        public override void Works()
        {
            Console.WriteLine("Washing clothes...");
        }
    }
    public class Microwave : Appliance
    {
        public override void Works()
        {
            Console.WriteLine("Heating food...");
        }
    }
}
