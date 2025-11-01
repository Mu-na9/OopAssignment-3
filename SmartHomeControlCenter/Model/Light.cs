using SmartHomeControlCenter.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeControlCenter.Model
{
    public class Light : ISmartDevice
    {

        private bool isOn;

        public void TurnOn()
        {
            isOn = true;
            Console.WriteLine("Light ON");
        }
        
        public void TurnOff()
        {
            isOn = false;
            Console.WriteLine("Light OFF");
        }

        public void ShowStatus()
        {
            Console.WriteLine($"Light Status: {(isOn ? "ON" : "OFF")}");
        }

    }
}
