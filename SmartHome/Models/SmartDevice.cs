using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHome.Models
{
    internal class SmartDevice
    {
    }
}
namespace SmartHome.Models
{
    
    public abstract class SmartDevice
    {
        public int DeviceId { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; private set; } = false; 

        public void Activate()
        {
            IsActive = true;
            Console.WriteLine($"{Name} aktif edildi.");
        }

        public void Deactivate()
        {
            IsActive = false;
            Console.WriteLine($"{Name} pasifize edildi.");
        }

        
        public abstract string GetCurrentStatus();
    }
}
