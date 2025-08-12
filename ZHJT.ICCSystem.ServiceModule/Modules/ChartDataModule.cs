using System;
using System.Collections.Generic;
using System.Data;
using ZHJT.ICCSystem.Base.DBAccess.Mysql;
using ZHJT.ICCSystem.Base.DBAccess.Redis;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.EventArgs;
using Newtonsoft.Json;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	public class ChartDataModule : ModuleBase
	{
		private object _removeLock = new object();

		public override string EnableConfigName
		{
			get
			{
				return "EnableChartDataModule";
			}
		}

		public override string DisplayName
		{
			get
			{
				return "实时曲线数据";
			}
		}

		public override void StartWork()
		{
			base.StartWork();
			DeviceFactory.Instance.AddAttentionVarId(1041);
			foreach (DeviceModuleBase value in DeviceFactory.Instance.DeviceModules.Values)
			{
                value.VariableValueChanged += Device_VariableValueChanged;
				value.ModeChanged += Device_ModeChanged;
			}
		}


        private void Device_ModeChanged(object sender, ModeChangedEventArgs e)
		{
			string dataKey = GetDataKey(e.DeviceId, e.ModeId);
			if (!string.IsNullOrEmpty(dataKey) && RedisClient.DefaultClient.Db.KeyExists(dataKey))
			{
				RedisClient.DefaultClient.Db.KeyDelete(GetDataKey(e.DeviceId, e.ModeId));
			}
		}

		private void Device_VariableValueChanged(object sender, VariableValueChangedEventArgs e)
		{
			if (e.VarId != 1041)
			{
				return;
			}
			DeviceModuleBase deviceModuleBase = sender as DeviceModuleBase;
			if (deviceModuleBase == null)
			{
				return;
			}
			lock (_removeLock)
			{
				int modeId = deviceModuleBase.ModeId;
				if (BizDict.StepDataDict.ContainsKey(modeId))
				{
					RedisClient.DefaultClient.Db.ListRightPush(GetDataKey(deviceModuleBase.Id, modeId), JsonConvert.SerializeObject(deviceModuleBase.GetValues(BizDict.StepDataDict[modeId])));
				}
			}
		}

		private string GetDataKey(int deviceId, int modeId)
		{
			switch (modeId)
			{
			case 5:
				return "WeldData" + deviceId;
			case 7:
				return "NeckAutoData" + deviceId;
			case 8:
				return "NeckManualData" + deviceId;
			case 9:
				return "CrownData" + deviceId;
			case 10:
				return "ShoulderData" + deviceId;
			case 11:
				return "DiameterData" + deviceId;
			default:
				return string.Empty;
			}
		}
	}
}
