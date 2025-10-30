using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartHome.Models;

namespace SmartHome
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}

Console.WriteLine("\n--- Cihaz Modeli Yönetimi ---");


var salonTermostat = new Thermostat { DeviceId = 201, Name = "Salon Termostatı" };


salonTermostat.Activate();
salonTermostat.SetTemperature(24.5);
Console.WriteLine(salonTermostat.GetCurrentStatus());


Console.WriteLine($"Termostatın mevcut durumu: {salonTermostat.GetCurrentStatus()}");



Console.WriteLine("\nHub Çalışması Sonlandı.");
Console.ReadLine();
