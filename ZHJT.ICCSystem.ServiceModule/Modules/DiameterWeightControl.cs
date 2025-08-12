using System;
using System.Collections.Generic;
using ZHJT.ICCSystem.Base.DBAccess.Redis;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.EventArgs;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;
namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	public class DiameterWeightControl : ModuleBase
	{
		public override string EnableConfigName
		{
			get
			{
				return "EnableDiameterWeight";
			}
		}

		public override string DisplayName
		{
			get
			{
				return "重量计算直径";
			}
		}

		public override bool Enable
		{
			get
			{
				return true;
			}
		}

		public override void StartWork()
		{
			base.StartWork();
			StartSingleTimer(TimeSpan.FromSeconds(10.0), delegate
			{
				foreach (KeyValuePair<int, DeviceModuleBase> deviceModule in DeviceFactory.Instance.DeviceModules)
				{
					RefreshWeight(deviceModule.Value);
				}
			});
		}

		private void RefreshWeight(DeviceModuleBase device)
		{
			if (device.ModeId == 11)
			{
				double doubleValue = device.GetDoubleValue(1274);
				if (doubleValue <= 300.0)
				{
					double doubleValue2 = device.GetDoubleValue(1256);
					device.SetValue(13008, doubleValue2);
					return;
				}
				if (doubleValue <= 600.0)
				{
					double doubleValue3 = device.GetDoubleValue(1256);
					device.SetValue(13009, doubleValue3);
					return;
				}
				if (doubleValue < 700.0)
				{
					double num = device.GetDoubleValue(13009) - device.GetDoubleValue(13008);
					device.SetValue(13010, num);
					double doubleValue4 = device.GetDoubleValue(1270);
					{
						foreach (DiameterWeightEntity diameterWeightConfig in InitEntity.Instance.DiameterWeightConfigs)
						{
							if (Math.Abs(doubleValue4 - (double)diameterWeightConfig.DiameterSet) <= (double)GlobalVariable.Zero && (num < (double)diameterWeightConfig.MinValue || num > (double)diameterWeightConfig.MaxValue))
							{
								device.SetValue(11030, true);
							}
						}
						return;
					}
				}
				if (doubleValue > 700.0)
				{
					device.SetValue(new Dictionary<int, object> { { 11030, false } });
				}
			}
			else
			{
				device.SetValue(new Dictionary<int, object> { { 11030, false } });
			}
		}
	}
}
