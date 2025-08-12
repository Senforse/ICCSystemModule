using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.EventArgs
{
    public class CommonChangedEventArgs<T> : System.EventArgs
    {
        public T Value { get; private set; }

        public CommonChangedEventArgs(T value)
        {
            Value = value;
        }
    }
}
