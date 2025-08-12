
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.Collections.Concurrent;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.Base.DBAccess.Mysql;
using ZHJT.ICCSystem.Base.Log;
//using MongoDB.Bson.IO;
using Newtonsoft.Json;
using SqlSugar;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	internal class LotRealDataModule : ModuleBase
	{
		private ConcurrentDictionary<int, LotDataModel> _deviceLotDataDict = new ConcurrentDictionary<int, LotDataModel>();

		public override string EnableConfigName
		{
			get
			{
				return "EnableLotRealData";
			}
		}

		public override string DisplayName
		{
			get
			{
				return "批次实时数据";
			}
		}

		public override void StartWork()
		{
			base.StartWork();
			RefreshLotData();
			StartSingleTimer(TimeSpan.FromSeconds(1.0), RefreshLotData);
		}

		public string GetDeviceDataJson(int deviceId)
		{
			LotDataModel value;
			if (_deviceLotDataDict.TryGetValue(deviceId, out value))
			{
				return JsonConvert.SerializeObject(value);
			}
			return string.Empty;
		}

		private void RefreshLotData()
		{
			try
			{
				foreach (int deviceId in DeviceFactory.Instance.DeviceIds)
				{
					_deviceLotDataDict.AddOrUpdate(deviceId, GetDeviceData(deviceId), (int k, LotDataModel v) => GetDeviceData(deviceId));
				}
			}
			catch (Exception ex)
			{
				Log4Helper.Error("LotRealDataModule", ex);
			}
		}

		private LotDataModel GetDeviceData(int deviceId)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_039e: Expected O, but got Unknown
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Expected O, but got Unknown
			LotDataModel val = new LotDataModel();
			DeviceModuleBase device = DeviceFactory.Instance.GetDevice(deviceId);
			string lotNo = device.LotNo;
			LotInfoEntity first = SqlSugarHelper.LotInfoClient.GetFirst((LotInfoEntity p) => p.LotNo == lotNo);
			if (first != null)
			{
				val.LotNo = first.LotNo;
				val.StartTime = first.StartDateTime;
				val.EndTime = DateTime.Now;
			}
			List<FeedItemInfo> list = (from p in SqlSugarHelper.Db.Queryable<FeedItemInfo>()
				where p.LotNo == lotNo
				select p).ToList();
			val.RecastDatas = new List<RecastDatas>();
			if (list != null && list.Count > 0)
			{
				Dictionary<int, List<FeedItemInfo>> dictionary = new Dictionary<int, List<FeedItemInfo>>();
				foreach (FeedItemInfo item in list)
				{
					if (!dictionary.ContainsKey(item.FeedIndex))
					{
						dictionary.Add(item.FeedIndex, new List<FeedItemInfo>());
					}
					dictionary[item.FeedIndex].Add(item);
				}
				foreach (KeyValuePair<int, List<FeedItemInfo>> item2 in dictionary)
				{
					val.RecastDatas.Add(new RecastDatas
					{
						StartTime = item2.Value[0].FeedStartTime,
						FeedDatas = item2.Value.Select((FeedItemInfo p) => Math.Round(p.FeedWeight, 1)).ToList()
					});
				}
			}
			List<LotParam1> list2 = SqlSugarHelper.Db.Queryable<LotParam1>().Where((Expression<Func<LotParam1, bool>>)((LotParam1 p) => p.LotNo == lotNo)).OrderBy((Expression<Func<LotParam1, object>>)((LotParam1 p) => p.WeldStartTime), OrderByType.Asc)
				.ToList();
			val.SeedLengthDatas = new List<SeedLengthDatas>();
			for (int i = 0; i < list2.Count; i++)
			{
				LotParam1 val2 = list2[i];
				val.WeldCount += 1;
				if (val2.NeckStartTime.HasValue)
				{
					val.NeckCount += 1;
				}
				if (val2.CrownStartTime.HasValue)
				{
					val.CrownCount += 1;
				}
				if (!val2.DiameterStartTime.HasValue)
				{
					continue;
				}
				val.DiameterCount += 1;
				SeedLengthDatas val3 = new SeedLengthDatas();
				((ProcessDataBase)val3).StartTime = val2.DiameterStartTime.Value;
				val3.SeedLength = Math.Round(val2.DiameterLength, 1);
				val3.Diameter = ((val2.DiameterSetOfSop > 1.0) ? val2.DiameterSetOfSop : val2.DiameterStartDiameter);
				val3.IsBorken = CrystalDataHelper.IsDiameterBroken(val2.DiameterProMode);
				if (val2.DiameterEndMaterialWeight > 1.0)
				{
					val3.Weight = Math.Round(val2.DiameterMaterialWeight - val2.DiameterEndMaterialWeight, 1);
				}
				else if (i + 1 < list2.Count)
				{
					LotParam1 val4 = list2[i + 1];
					if (val4.WeldPutCount > 0)
					{
						val3.Weight = Math.Round(val2.DiameterMaterialWeight - val4.WeldFeedWeight, 1);
					}
					else
					{
						val3.Weight = Math.Round(val2.DiameterMaterialWeight - val4.WeldMaterialWeight, 1);
					}
				}
				val3.Output = CaclWeight2(val3.SeedLength, val3.Diameter, val3.IsBorken);
				val.SeedLengthDatas.Add(val3);
			}
			val.WeldTime = (int)list2.Sum((LotParam1 p) => p.WeldTime);
			val.NeckTime = (int)list2.Sum((LotParam1 p) => p.NeckTime);
			val.CrownTime = (int)list2.Sum((LotParam1 p) => p.CrownTime);
			val.DiameterTime = (int)list2.Sum((LotParam1 p) => p.DiameterTime);
			return val;
		}

		private double CaclWeight1(double length, double diameter, bool isBroken)
		{
			if (Math.Abs(diameter - 228.0) < 1.0)
			{
				return Math.Round(length / 10.99, 1);
			}
			if (Math.Abs(diameter - 252.0) < 1.0)
			{
				return Math.Round(length / 8.96, 1);
			}
			if (Math.Abs(diameter - 277.0) < 1.0)
			{
				return Math.Round(length / 7.39, 1);
			}
			if (Math.Abs(diameter - 300.0) < 1.0)
			{
				return Math.Round(length / 6.28, 1);
			}
			if (Math.Abs(diameter - 312.0) < 1.0)
			{
				return Math.Round(length / 5.81, 1);
			}
			return Math.Round(length / 8.61, 1);
		}

		private double CaclWeight2(double length, double diameter, bool isBroken)
		{
			if (length < 400.0)
			{
				return 0.0;
			}
			if (Math.Abs(diameter - 251.0) < 10.0)
			{
				if (isBroken)
				{
					length -= 220.0;
					length = ((length > 0.0) ? length : 0.0);
				}
				return Math.Round(length / 8.61, 1);
			}
			if (Math.Abs(diameter - 300.0) < 10.0)
			{
				if (isBroken)
				{
					length -= 260.0;
					length = ((length > 0.0) ? length : 0.0);
				}
				return Math.Round(length / 6.01, 1);
			}
			if (isBroken)
			{
				length -= 220.0;
				length = ((length > 0.0) ? length : 0.0);
			}
			return Math.Round(length / 8.61, 1);
		}
	}
}
