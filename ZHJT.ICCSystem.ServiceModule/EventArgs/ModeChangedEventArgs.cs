using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.EventArgs
{
    public class ModeChangedEventArgs : OldCommonChangedEventArgs<int>
    {
        public int DeviceId { get; private set; }

        public int OldModeId { get; private set; }

        public int ModeId { get; private set; }

        public ModeChangedEventArgs(int deviceId, int oldMode, int modeId)
            : base(oldMode, modeId)
        {
            DeviceId = deviceId;
            OldModeId = oldMode;
            ModeId = modeId;
        }
    }
}
