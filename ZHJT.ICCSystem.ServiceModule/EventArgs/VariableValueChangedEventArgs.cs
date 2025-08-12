using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.EventArgs
{
    public class VariableValueChangedEventArgs : System.EventArgs
    {
        public int DeviceId { get; }

        public int VarId { get; }

        public object Value { get; }

        public VariableValueChangedEventArgs(int deviceId, int varId, object value)
        {
            DeviceId = deviceId;
            VarId = varId;
            Value = value;
        }
    }
}
