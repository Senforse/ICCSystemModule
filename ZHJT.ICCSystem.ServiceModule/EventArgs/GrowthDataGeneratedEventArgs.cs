using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.ServiceModule.Data;

namespace ZHJT.ICCSystem.ServiceModule.EventArgs
{
        public class GrowthDataGeneratedEventArgs:System.EventArgs
    {

        public List<RunRecord> RunRecords { get; }

        public GrowthDataGeneratedEventArgs(List<RunRecord> runRecords)
        {
            RunRecords = runRecords;
        }
    }
}
