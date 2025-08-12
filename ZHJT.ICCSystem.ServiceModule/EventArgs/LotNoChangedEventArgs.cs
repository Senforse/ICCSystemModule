using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.EventArgs
{
    public class LotNoChangedEventArgs : OldCommonChangedEventArgs<string>
    {
        public string OldLotNo { get; private set; }

        public int DeviceId { get; private set; }

        public string LotNo { get; private set; }

        public LotNoChangedEventArgs(int deviceId, string lotNo)
            : base(lotNo)
        {
            DeviceId = deviceId;
            LotNo = lotNo;
        }

        public LotNoChangedEventArgs(int deviceId, string oldLotNo, string lotNo)
            : base(oldLotNo, lotNo)
        {
            DeviceId = deviceId;
            OldLotNo = oldLotNo;
            LotNo = lotNo;
        }
    }
}
