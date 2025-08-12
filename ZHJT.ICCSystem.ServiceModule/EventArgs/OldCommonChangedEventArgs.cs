using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.EventArgs
{
    public class OldCommonChangedEventArgs<T> : System.EventArgs
    {
        public T OldValue { get; private set; }

        public T Value { get; private set; }

        public OldCommonChangedEventArgs(T value)
        {
            Value = value;
        }

        public OldCommonChangedEventArgs(T oldValue, T value)
        {
            OldValue = oldValue;
            Value = value;
        }
    }

}
