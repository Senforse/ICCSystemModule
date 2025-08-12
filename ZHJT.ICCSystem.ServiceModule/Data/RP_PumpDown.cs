using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.EventArgs;

namespace ZHJT.ICCSystem.ServiceModule.Data
{
    [SugarTable("rp_pumpdown")]
    [SugarIndex("index_rp_pumpdown_deviceid", "DeviceId", OrderByType.Asc, false)]
    [SugarIndex("index_rp_pumpdown_lotno", "LotNo", OrderByType.Asc, false)]
    [SugarIndex("index_rp_pumpdown_time", "StartTime", OrderByType.Asc, false)]
    public class RP_PumpDown : RP_DataBase
    {
        [RPRecord(ParamVarId.MainRoomPressure, RPRecordType.Start)]
        public double StartPressure { get; set; }

        [RPRecord(ParamVarId.MainRoomPressure, RPRecordType.End)]
        public double EndPressure { get; set; }
    }
}
