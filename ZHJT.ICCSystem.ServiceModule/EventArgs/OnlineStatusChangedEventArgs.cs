using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.EventArgs
{
    public class OnlineStatusChangedEventArgs : System.EventArgs
    {
        public int DeviceId { get; }

        public bool State { get; set; }

        public OnlineStatusChangedEventArgs(int deviceId, bool state)
        {
            DeviceId = deviceId;
            State = state;
        }
    }
}
