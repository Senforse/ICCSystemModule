using System;
using System.Collections.Generic;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Data;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	public class RefreshStateVarIdControl : ModuleBase
	{
		private readonly List<RefreshStateVarIdControlDevice> _refreshStateVarIdControlDevices = new List<RefreshStateVarIdControlDevice>();

		public override string EnableConfigName
		{
			get
			{
				return "EnableRefreshStateVarId";
			}
		}

		public override string DisplayName
		{
			get
			{
				return "参数刷新模块";
			}
		}

		public override void StartWork()
		{
			base.StartWork();
			DeviceFactory.Instance.AddAttentionVarId(5024, 8013, 9352);
			foreach (DeviceModuleBase value in DeviceFactory.Instance.DeviceModules.Values)
			{
				_refreshStateVarIdControlDevices.Add(new RefreshStateVarIdControlDevice(value));
			}
			StartSingleTimer(TimeSpan.FromSeconds(20.0), delegate
			{
				foreach (RefreshStateVarIdControlDevice refreshStateVarIdControlDevice in _refreshStateVarIdControlDevices)
				{
					refreshStateVarIdControlDevice.RefreshVariable();
				}
			});
		}

		public override void StopWork()
		{
			foreach (RefreshStateVarIdControlDevice refreshStateVarIdControlDevice in _refreshStateVarIdControlDevices)
			{
				refreshStateVarIdControlDevice.SaveData();
			}
			base.StopWork();
		}
	}
}
