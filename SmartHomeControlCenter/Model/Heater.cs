using SmartHomeControlCenter.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeControlCenter.Model
{
    public class Heater : ISmartDevice
    {
        private bool isOn;

        public void TurnOn()
        {
            isOn = true;
            Console.WriteLine("Heater ON");
        }

        public void TurnOff()
        {
            isOn = false;
            Console.WriteLine("Heater OFF");
        }

        public void ShowStatus()
        {
            Console.WriteLine($"Heater Status: {(isOn ? "ON" : "OFF")}");
        }


    }
}
