using System;


namespace ZHJT.ICCSystem.ServiceModule.EventArgs
{
    public class MsgEventArgs: System.EventArgs
    {
        public string Msg { get; private set; }

        public MsgEventArgs(string format, params object[] strParams)
        {
            if (strParams != null && strParams.Length != 0)
            {
                Msg = string.Format(format, strParams);
            }
            else
            {
                Msg = format;
            }
        }
    }
}
