//using System;
//using System.Collections.Generic;
//using System.Linq;
//using ZHJT.ICCSystem.Base.DBAccess.Redis;
//using ZHJT.ICCSystem.Base.Log;
//using ZHJT.ICCSystem.ServiceModule.Base;
//using ZHJT.ICCSystem.ServiceModule.Common;
//using ZHJT.ICCSystem.ServiceModule.Data;
//using ZHJT.ICCSystem.ServiceModule.EventArgs;

//namespace ZHJT.ICCSystem.ServiceModule.Modules
//{
//	internal class RunProcessDataModule : ModuleBase
//	{
//		private Dictionary<int, DeviceRunProcessData> _deviceRunProcessDataDict;

//		public override string EnableConfigName
//		{
//			get
//			{
//				return "EnableRunProcessData";
//			}
//		}

//		public override string DisplayName
//		{
//			get
//			{
//				return "过程数据记录";
//			}
//		}

//		public override void StartWork()
//		{
//			base.StartWork();
//			_deviceRunProcessDataDict = new Dictionary<int, DeviceRunProcessData>();
//			foreach (int deviceId in DeviceFactory.Instance.DeviceIds)
//			{
//				_deviceRunProcessDataDict.Add(deviceId, new DeviceRunProcessData(deviceId));
//			}
//			_deviceRunProcessDataDict.Values.ToList().ForEach(delegate(DeviceRunProcessData p)
//			{
//				p.StartWork();
//			});
//			StartSingleTimer(TimeSpan.FromSeconds(10.0), delegate
//			{
//				_deviceRunProcessDataDict.Values.ToList().ForEach(delegate(DeviceRunProcessData p)
//				{
//					p.RecordProcessData();
//				});
//			});
//		}
//	}
//}
