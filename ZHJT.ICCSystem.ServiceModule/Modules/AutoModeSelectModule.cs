using System;
using System.Collections.Generic;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.EventArgs;


namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	public class AutoModeSelectModule : ModuleBase
	{
		// 模块配置名称
        public override string EnableConfigName
		{
			get
			{
				return "EnableAutoModeSelect";
			}
		}

        // 模块显示名称
        public override string DisplayName
		{
			get
			{
				return "抽空勾选自动工艺模块";
			}
		}

		// 开始任务
		public override void StartWork()
		{
			// 开始运行
			base.StartWork();
            Console.WriteLine("AutoModeSelectModule Start");

			// 遍历所有设备
            foreach (KeyValuePair<int, DeviceModuleBase> deviceModule in DeviceFactory.Instance.DeviceModules)
			{
                // 载入数据变化通知事件
                deviceModule.Value.ModeChanged += Value_ModeChanged;

				// 如果当前模式为1
                if (deviceModule.Value.ModeId == 1)
				{
					SelectMode(deviceModule.Key);
				}
			}
		}


        // 停止任务
        public virtual void StopWork()
        {
            Console.WriteLine("AutoModeSelectModule Stop");

            // 遍历所有设备
            foreach (KeyValuePair<int, DeviceModuleBase> deviceModule in DeviceFactory.Instance.DeviceModules)
            {
                // 载入数据变化通知事件
                deviceModule.Value.ModeChanged -= Value_ModeChanged;
            }

			// 停止基类任务
            base.StopWork();
        }


        private void Value_ModeChanged(object sender, ModeChangedEventArgs e)
        {
            if (base.IsRun && e.ModeId == 1)
            {
                SelectMode(e.DeviceId);
            }
        }


		private void SelectMode(int deviceId)
		{
			DeviceFactory.Instance.WriteData(deviceId, new Dictionary<int, object>
			{
				{ 3106, true },
				{ 4599, true },
				{ 3108, true },
				{ 3107, true },
				{ 4694, true }
			});
		}
	}
}
