using System;
using System.Collections.Generic;
using System.Data;
using ZHJT.ICCSystem.Base.DBAccess.Mysql;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Data;

namespace JS.Server.Module
{
	internal class BrokenStatisticsModule : ModuleBase
	{
		private Dictionary<int, double> devStartBrokenLen = new Dictionary<int, double>();

		private Dictionary<int, int> _devBrokenNumNoTop = new Dictionary<int, int>();

		private Dictionary<int, int> _devBrokenNumTop = new Dictionary<int, int>();

		public override string EnableConfigName
		{
			get
			{
				return "EnableBrokenStatistics";
			}
		}

		public override string DisplayName
		{
			get
			{
				return "断苞统计模块";
			}
		}

		public override void StartWork()
		{
			base.StartWork();
			StartSingleTimer(TimeSpan.FromSeconds(60.0), StatisticsBrokenAmount);
			StartSingleTimer(TimeSpan.FromSeconds(10.0), StatisticsBrokenAlarm);
		}

		private void StatisticsBrokenAmount()
		{
			_devBrokenNumNoTop.Clear();
			_devBrokenNumNoTop = GetBrokenBudNumNoTop();
			_devBrokenNumTop.Clear();
			_devBrokenNumTop = GetBrokenBudNumTop();
			foreach (DeviceModuleBase value in DeviceFactory.Instance.DeviceModules.Values)
			{
				int modeId = value.ModeId;
				if (modeId == 5 || modeId == 7 || modeId == 9 || modeId == 10 || modeId == 11)
				{
					if (_devBrokenNumNoTop.ContainsKey(value.DeviceId))
					{
						value.SetValue(10201, _devBrokenNumNoTop[value.DeviceId]);
					}
					else
					{
						value.SetValue(10201, 0);
					}
				}
				else if (_devBrokenNumTop.ContainsKey(value.DeviceId))
				{
					value.SetValue(10201, _devBrokenNumNoTop[value.DeviceId]);
				}
				else
				{
					value.SetValue(10201, 0);
				}
			}
		}

		private Dictionary<int, int> GetBrokenBudNumNoTop()
		{
			string sql = string.Format("SELECT b.deviceId,COUNT(*)-1 count from  crystalsnodeparam b LEFT JOIN (\r\n    SELECT a.deviceId,MAX(a.WeldStartTime) as maxTime from crystalsnodeparam a \r\n    where (((a.DiameterLength >= 1000 and a.DiameterStartTime is not null)) and \r\n\t\ta.WeldStartTime !=(SELECT MAX(d.WeldStartTime) from crystalsnodeparam d where d.deviceId = a.deviceId)) GROUP BY a.deviceId ) c\r\non b.deviceId = c.deviceId where ((b.WeldStartTime > c.maxTime || c.maxTime is null) and b.CrownStartTime is not null) GROUP BY b.deviceId");
			try
			{
				DataTable dataTable = SqlSugarHelper.Db.Ado.GetDataTable(sql);
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				if (dataTable != null)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						dictionary.Add(Convert.ToInt32(row["deviceId"].ToString()), Convert.ToInt32(row["count"].ToString()));
					}
				}
				return dictionary;
			}
			catch (Exception ex)
			{
				Console.WriteLine("GetBrokenBudNumNoTop:" + ex.Message);
				return null;
			}
		}

		private Dictionary<int, int> GetBrokenBudNumTop()
		{
			string sql = string.Format("SELECT b.deviceId,COUNT(*) count from  crystalsnodeparam b LEFT JOIN (\r\n    SELECT a.deviceId,MAX(a.WeldStartTime) as maxTime from crystalsnodeparam a \r\n    where ((a.DiameterLength >= 1000 and a.DiameterStartTime is not null)) GROUP BY a.deviceId ) c\r\non b.deviceId = c.deviceId where ((b.WeldStartTime > c.maxTime || c.maxTime is null) and b.CrownStartTime is not null) GROUP BY b.deviceId");
			try
			{
				DataTable dataTable = SqlSugarHelper.Db.Ado.GetDataTable(sql);
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				if (dataTable != null)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						dictionary.Add(Convert.ToInt32(row["deviceId"].ToString()), Convert.ToInt32(row["count"].ToString()));
					}
				}
				return dictionary;
			}
			catch (Exception ex)
			{
				Console.WriteLine("GetBrokenBudNumTop:" + ex.Message);
				return null;
			}
		}

		private void StatisticsBrokenAlarm()
		{
			foreach (DeviceModuleBase value in DeviceFactory.Instance.DeviceModules.Values)
			{
				if (value.ModeId == 11 && value.GetBooleanValue(4737))
				{
					if (devStartBrokenLen.ContainsKey(value.Id))
					{
						if (value.GetDoubleValue(1274) - devStartBrokenLen[value.Id] >= 500.0 && value.GetDoubleValue(3286) > 250.0)
						{
							value.SetValue(10202, true);
						}
						else
						{
							value.SetValue(10202, false);
						}
					}
					else
					{
						devStartBrokenLen.Add(value.Id, value.GetDoubleValue(1274));
						value.SetValue(10202, false);
					}
				}
				else
				{
					if (devStartBrokenLen.ContainsKey(value.Id))
					{
						devStartBrokenLen.Remove(value.Id);
					}
					value.SetValue(10202, false);
				}
			}
		}
	}
}
