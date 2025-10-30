using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartHome.Interfaces;

namespace SmartHome.Services
{
    internal class Class1
    {
    }
}
using SmartHome.Interfaces;

namespace SmartHome.Services
{
    
    public class MqttSimulatorService : IIoTCommunicationService
    {
       
        public event Action<string> OnAlertReceived;

        public void StartClient()
        {
            
            Console.WriteLine("MQTT İstemcisi simülasyonu başlatıldı. Bağlantı bekleniyor...");
        }

        public string GetDeviceStatus(string deviceId)
        {
            
            if (deviceId == "THERMO_001")
            {
                return "Sıcaklık: 22.5°C";
            }
            return "Durum: OK";
        }

        public bool SendCommand(string deviceId, string command)
        {
            
            Console.WriteLine($"-> [{deviceId}]: Komut gönderildi: {command}");

            
            return true;
        }

        
        public void SimulateAlert(string alertMessage)
        {
           
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"!!! ALARM: {alertMessage} !!!");
            Console.ResetColor();

           
            OnAlertReceived?.Invoke(alertMessage);
        }
    }
}
