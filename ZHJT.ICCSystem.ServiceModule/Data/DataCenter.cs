using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ZHJT.ICCSystem.ServiceModule.Common;

namespace ZHJT.ICCSystem.ServiceModule.Data
{


    internal class DataCenter :ISingleton<DataCenter>
    {
        public int[] deviceIds;
        public ConcurrentQueue<string> attentionIdsQueue = new ConcurrentQueue<string>();

        public static  AutoResetEvent attentionIdsChangedEvent = new AutoResetEvent(false);
        //public  ConfigurationFile configurationFile= new ConfigurationFile();
        //public DataCenter()
        //{
        //    //configurationFile = new ConfigurationFile();
        //}
    }
}

