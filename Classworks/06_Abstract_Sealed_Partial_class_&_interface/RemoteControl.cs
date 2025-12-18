using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _06_Abstract_Sealed_Partial_class___interface
{
    public interface RemoteControl
    {
        void PowerOn();
        void PowerOff();
        void ButtonUp();
        void ButtonDown();
    }
    public class TV : RemoteControl
    {
        public void PowerOn() 
        {
            Console.WriteLine("TV has been powered on!");
        }
        public void PowerOff()
        {
            Console.WriteLine("TV has been powered off!");
        }
        public void ButtonUp()
        {
            Console.WriteLine("Volume up.");
        }
        public void ButtonDown()
        {
            Console.WriteLine("Volume down.");
        }
    }
    public class AC : RemoteControl
    {
        public void PowerOn()
        {
            Console.WriteLine("AC has been powered on!");
        }
        public void PowerOff()
        {
            Console.WriteLine("AC has been powered off!");
        }
        public void ButtonUp()
        {
            Console.WriteLine("Temperature up.");
        }
        public void ButtonDown()
        {
            Console.WriteLine("Temperature down.");
        }
    }
}
