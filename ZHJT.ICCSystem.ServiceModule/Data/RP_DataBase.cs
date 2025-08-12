using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.Data
{
    public class RP_DataBase
    {

        public int DeviceId { get; set; }

        [SugarColumn(IsPrimaryKey = true)]
        public string LotNo { get; set; }

        public string RecipeName { get; set; }

        [SugarColumn(IsPrimaryKey = true)]
        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public bool IsFinish { get; set; }

        public int ProMode { get; set; }
    }
}
