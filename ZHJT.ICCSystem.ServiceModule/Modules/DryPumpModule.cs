using System.Collections.Generic;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.EventArgs;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	public class DryPumpModule : ModuleBase
	{
		private readonly int _bEMEModePUMPFlagVarId = 4799;

		private readonly int _bEmeModePumpVarId = 4800;

		public override string EnableConfigName
		{
			get
			{
				return "PumpEnable";
			}
		}

		public override string DisplayName
		{
			get
			{
				return "干泵分组联动报警";
			}
		}

		public override void StartWork()
		{
			base.StartWork();
			foreach (KeyValuePair<int, DeviceModuleBase> deviceModule in DeviceFactory.Instance.DeviceModules)
			{
				deviceModule.Value.VariableValueChanged += Instance_VariableValueChanged1;
				if (deviceModule.Value.GetBooleanValue(_bEmeModePumpVarId))
				{
					WritebEmeModePumpFlag(deviceModule.Key);
				}
			}
		}

		private void Instance_VariableValueChanged1(object sender, VariableValueChangedEventArgs e)
		{
			if (base.IsRun && e.VarId == _bEmeModePumpVarId && DataConvert.ToBoolean(e.Value))
			{
				WritebEmeModePumpFlag(e.DeviceId);
			}
		}

		private void WritebEmeModePumpFlag(int deviceId)
		{
			DeviceEntity device = InitEntity.Instance.DeviceConfigs.Find((DeviceEntity p) => p.Id == deviceId);
			if (device == null)
			{
				return;
			}
			foreach (DeviceEntity item in InitEntity.Instance.DeviceConfigs.FindAll((DeviceEntity p) => p.PumpGroupId > 0 && p.PumpGroupId == device.PumpGroupId))
			{
				DeviceFactory.Instance.WriteData(item.Id, new Dictionary<int, object> { { _bEMEModePUMPFlagVarId, true } });
			}
		}
	}
}
