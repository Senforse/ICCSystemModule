using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.EventArgs
{
    public class AlarmGeneratedEventArgs : CommonChangedEventArgs<bool>
    {
        public int DeviceId { get; }

        public int AlarmVarId { get; }

        public bool State { get; set; }

        public AlarmGeneratedEventArgs(int deviceId, int alarmVarId, bool state)
            : base(state)
        {
            DeviceId = deviceId;
            AlarmVarId = alarmVarId;
            State = state;
        }
    }
}
