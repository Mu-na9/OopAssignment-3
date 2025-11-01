using SmartHomeControlCenter.Enum;
using SmartHomeControlCenter.Model;

namespace SmartHomeControlCenter
{
    internal class Program
    {
        static void Main()
        {
            SmartHome home = new SmartHome();

            home[DeviceType.Light].TurnOn();
            home[DeviceType.Fan].TurnOn();
            home[DeviceType.AC].TurnOn();

            Console.WriteLine();

            home[DeviceType.Light].ShowStatus();
            home[DeviceType.Fan].ShowStatus();
            home[DeviceType.AC].ShowStatus();
            home[DeviceType.Heater].ShowStatus();

            Console.WriteLine();

            home[DeviceType.Fan].TurnOff();
            home[DeviceType.Fan].ShowStatus();
        }
    }
}
