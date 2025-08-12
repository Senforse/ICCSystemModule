using System;
using System.Collections.Generic;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Data;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	public class CrystalParamControl : ModuleBase
	{
		private readonly List<CrystalParamControlDevice> _crystalParamControlDevices = new List<CrystalParamControlDevice>();

		public override string EnableConfigName
		{
			get
			{
				return "EnableCrystalParam";
			}
		}

		public override string DisplayName
		{
			get
			{
				return "参数控制模块";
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
			DeviceFactory.Instance.AddAttentionVarId(160, 425, 1274);
			foreach (DeviceModuleBase value in DeviceFactory.Instance.DeviceModules.Values)
			{
				_crystalParamControlDevices.Add(new CrystalParamControlDevice(value));
			}
			StartSingleTimer(TimeSpan.FromSeconds(10.0), delegate
			{
				foreach (CrystalParamControlDevice crystalParamControlDevice in _crystalParamControlDevices)
				{
					crystalParamControlDevice.RefreshVariable();
				}
			});
		}

		public override void StopWork()
		{
			foreach (CrystalParamControlDevice crystalParamControlDevice in _crystalParamControlDevices)
			{
				crystalParamControlDevice.SaveData();
			}
			base.StopWork();
		}
	}
}
