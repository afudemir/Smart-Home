using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHome.Models
{
    internal class Thermostat
    {
    }
}
using SmartHome.Models;

namespace SmartHome.Models
{
   
    public class Thermostat : SmartDevice
    {
        public double TargetTemperature { get; set; } = 20.0;
        public string Mode { get; set; } = "Heat"; 

        public void SetTemperature(double temp)
        {
            TargetTemperature = temp;
            Console.WriteLine($"{Name} sıcaklığı {temp}°C olarak ayarlandı.");
        }

        public override string GetCurrentStatus()
        {
            return $"Termostat - Durum: {(IsActive ? "AÇIK" : "KAPALI")}, Hedef Sıcaklık: {TargetTemperature}°C, Mod: {Mode}";
        }
    }
}