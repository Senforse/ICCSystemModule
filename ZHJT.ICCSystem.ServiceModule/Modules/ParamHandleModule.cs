using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.DBAccess.Mysql;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Data;


namespace ZHJT.ICCSystem.ServiceModule.Modules
{
    internal class ParamHandleModule : ModuleBase
    {
        private Dictionary<int, ParamHandleConfigOfOneDevice> _paramHandleConfigDict = new Dictionary<int, ParamHandleConfigOfOneDevice>();

        public override string EnableConfigName
        {
            get
            {
                return "EnableParamHandleManager";
            }
        }

        public override string DisplayName
        {
            get
            {
                return "拉晶数据记录模块";
            }
        }

        public override void StartWork()
        {
            base.StartWork();
            DeviceFactory.Instance.AddAttentionVarId(1274, 8016, 4072, 3283, 1271, 1250, 4737, 1253, 1247, 1276, 3933, 5021, 1041);
            Task.Factory.StartNew(delegate
            {
                InsertColumn();
                Thread.Sleep(500);
                foreach (DeviceModuleBase value2 in DeviceFactory.Instance.DeviceModules.Values)
                {
                    ParamHandleConfigOfOneDevice value = new ParamHandleConfigOfOneDevice(value2);
                    _paramHandleConfigDict.Add(value2.Id, value);
                }
            });
        }

        public void InsertColumn()
        {
            try
            {
                SqlSugarHelper.Db.Ado.UseStoredProcedure().ExecuteCommandAsync("AddParamColumn", new
                {
                    tableName = "crystalsnodeparam"
                });
            }
            catch (Exception value)
            {
                Console.WriteLine(value);
            }
        }
    }
}
