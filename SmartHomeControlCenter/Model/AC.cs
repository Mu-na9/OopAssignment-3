using SmartHomeControlCenter.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeControlCenter.Model
{
    internal class AC : ISmartDevice
    {
        private bool isOn;

        public void TurnOn()
        {
            isOn = true;
            Console.WriteLine("AC ON");
        }

        public void TurnOff()
        {
            isOn = false;
            Console.WriteLine("AC OFF");
        }

        public void ShowStatus()
        {
            Console.WriteLine($"AC Status: {(isOn ? "ON" : "OFF")}");
        }
    }
}
