using SmartHomeControlCenter.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeControlCenter.Model
{
    public class Fan : ISmartDevice
    {
        private bool isOn;
        public void TurnOn()
        {
            isOn = true;
            Console.WriteLine("Fan ON");
        }

        public void TurnOff()
        {
            isOn = false;
            Console.WriteLine(" Fan OFF");
        }
        public void ShowStatus()
        {
            Console.WriteLine($"Fan Status: {(isOn ? "ON" : "OFF")}");
        }
    }
}
