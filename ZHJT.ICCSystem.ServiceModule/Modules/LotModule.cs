using System;
using System.Collections.Generic;
using ZHJT.ICCSystem.Base.DBAccess.Mysql;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.EventArgs;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	public class LotModule : ModuleBase
	{
		public override string EnableConfigName
		{
			get
			{
				return "EnableLotRecord";
			}
		}

		public override string DisplayName
		{
			get
			{
				return "批次记录模块";
			}
		}

		public override void StartWork()
		{
			base.StartWork();
			foreach (DeviceModuleBase value in DeviceFactory.Instance.DeviceModules.Values)
			{
				value.LotNoChanged += DeviceModule_LotNoChanged;
			}
			StartSingleTimer(TimeSpan.FromMinutes(3.0), delegate
			{
				foreach (DeviceModuleBase device in DeviceFactory.Instance.DeviceModules.Values)
				{
					(from p in SqlSugarHelper.LotInfoClient.AsUpdateable().SetColumns((LotInfoEntity p) => new LotInfoEntity
						{
							EndDateTime = DateTime.Now
						})
						where p.DeviceId == device.Id && p.LotNo.Equals(device.LotNo)
						select p).ExecuteCommandAsync();
				}
			});
		}

		private void DeviceModule_LotNoChanged(object sender, LotNoChangedEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.Value) && SqlSugarHelper.LotInfoClient.GetSingle((LotInfoEntity p) => p.DeviceId == e.DeviceId && p.LotNo.Equals(e.Value)) == null)
			{
				LotInfoEntity lotInfoEntity = new LotInfoEntity();
				lotInfoEntity.DeviceId = e.DeviceId;
				lotInfoEntity.LotNo = e.Value;
				lotInfoEntity.StartDateTime = DateTime.Now;
				lotInfoEntity.FinishFlag = 0u;
				lotInfoEntity.EndDateTime = DateTime.Now;
				DeviceModuleBase device = DeviceFactory.Instance.GetDevice(e.DeviceId);
				if (device != null)
				{
					lotInfoEntity.CrucHeight = device.GetFloatValue(1328);
					lotInfoEntity.CrucOuter = device.GetFloatValue(1322);
					lotInfoEntity.CrucWall = device.GetFloatValue(1323);
				}
				SqlSugarHelper.LotInfoClient.InsertAsync(lotInfoEntity);
				(from p in SqlSugarHelper.LotInfoClient.AsUpdateable().SetColumns((LotInfoEntity p) => new LotInfoEntity
					{
						FinishFlag = 1u
					})
					where p.LotNo.Equals(e.OldLotNo)
					select p).ExecuteCommandAsync();
			}
		}
	}
}
