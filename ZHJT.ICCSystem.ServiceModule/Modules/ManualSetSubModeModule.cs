using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.EventArgs;


namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	public class ManualSetSubModeModule : ModuleBase
	{
		public override string EnableConfigName
		{
			get
			{
				return "EnableManualSetSubMode";
			}
		}

		public override string DisplayName
		{
			get
			{
				return "手动设置子工艺";
			}
		}

		public override void StartWork()
		{
			base.StartWork();
			foreach (DeviceModuleBase value in DeviceFactory.Instance.DeviceModules.Values)
			{
				value.ModeChanged += Device_ModeChanged;
				value.SetValue(4647, value.ModeId);
			}
		}

		private void Device_ModeChanged(object sender, ModeChangedEventArgs e)
		{
			DeviceFactory.Instance.GetDevice(e.DeviceId).SetValue(4647, e.ModeId);
		}

		public override void StopWork()
		{
			base.StopWork();
		}
	}
}
