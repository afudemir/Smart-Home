using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHome.Interfaces
{
    internal class Class1
    {
    }
}

namespace SmartHome.Interfaces
{

    public interface IIoTCommunicationService
    {
        string GetDeviceStatus(string deviceId);

        
        bool SendCommand(string deviceId, string command);

        event Action<string> OnAlertReceived;

        void StartClient();
    }
}