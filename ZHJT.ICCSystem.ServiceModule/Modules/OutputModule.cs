//using MongoDB.Bson.IO;
using Newtonsoft.Json;
using System;
using System.Linq;
using ZHJT.ICCSystem.Base.DBAccess.Mysql;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.EventArgs;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	internal class OutputModule : ModuleBase
	{
		private const string OutputDeviceKey = "OP";

		public override string EnableConfigName
		{
			get
			{
				return "EnableOutput";
			}
		}

		public override string DisplayName
		{
			get
			{
				return "产量统计模块";
			}
		}

		public override void StartWork()
		{
			base.StartWork();
			DeviceFactory.Instance.AddAttentionVarId(4737);
			foreach (DeviceModuleBase value in DeviceFactory.Instance.DeviceModules.Values)
			{
				value.VariableValueChanged += Instance_VariableValueChanged;
				value.ModeChanged += Device_ModeChanged;
				value.SubModeChanged += Device_SubModeChanged;
			}
			StartSingleTimer(TimeSpan.FromSeconds(10.0), RefreshDiameterData);
		}

		private void Instance_VariableValueChanged(object sender, VariableValueChangedEventArgs e)
		{
			if (e.VarId == 4737 && DataConvert.ToBoolean(e.Value) && !DataConvert.ToBoolean(DeviceFactory.Instance.GetCache("OP" + e.DeviceId, "IsBreak")))
			{
				DeviceModuleBase device = DeviceFactory.Instance.GetDevice(e.DeviceId);
				if (device.ModeId == 11)
				{
					DeviceFactory.Instance.SaveCache("OP" + device.Id, "IsBreak", true.ToString());
					DeviceFactory.Instance.SaveCache("OP" + device.Id, "BreakStartLength", device.GetDoubleValue(1274).ToString());
				}
			}
		}

		private void RefreshDiameterData()
		{
			foreach (DeviceModuleBase value in DeviceFactory.Instance.DeviceModules.Values)
			{
				if (value.ModeId == 11)
				{
					double num = DataConvert.ToDouble(DeviceFactory.Instance.GetCache("OP" + value.Id, "MinSpeedSet"));
					double doubleValue = value.GetDoubleValue(1278);
					if (num <= 0.01)
					{
						DeviceFactory.Instance.SaveCache("OP" + value.Id, "MinSpeedSet", doubleValue.ToString());
					}
					else if (num > doubleValue)
					{
						DeviceFactory.Instance.SaveCache("OP" + value.Id, "MinSpeedSet", doubleValue.ToString());
						DeviceFactory.Instance.SaveCache("OP" + value.Id, "LengthOfMinSpeedSet", value.GetDoubleValue(1274).ToString());
					}
					DeviceFactory.Instance.SaveCache("OP" + value.Id, "DiameterLength", value.GetDoubleValue(1274).ToString());
				}
			}
		}

		private void Device_SubModeChanged(object sender, ModeChangedEventArgs e)
		{
			if (e.OldModeId == 11)
			{
				SetDiameterEndData(e.DeviceId, e.ModeId);
			}
		}

		private void Device_ModeChanged(object sender, ModeChangedEventArgs e)
		{
			int deviceId = e.DeviceId;
			switch (e.OldModeId)
			{
			case 5:
				SetWeldEndData(deviceId);
				break;
			case 9:
				SetCrownEndData(deviceId);
				break;
			case 12:
				SetTailGrowthEndData(deviceId);
				break;
			case 26:
				SetRecastEndData(deviceId);
				break;
			case 25:
				SetPutForwardEndData(deviceId);
				break;
			}
			switch (e.ModeId)
			{
			case 1:
				SetFeedIndex(deviceId, 0);
				SetFeedItemIndex(deviceId, 0);
				SetIsFirstFeed(deviceId, true);
				SetIsFirstRecast(deviceId, true);
				break;
			case 5:
				if (!GetIsFirstRecast(deviceId))
				{
					SetWeldStartData(deviceId);
				}
				SetIsFirstRecast(deviceId, true);
				SetFeedItemIndex(deviceId, 0);
				break;
			case 7:
			case 8:
			case 9:
			case 10:
				SetIsFirstRecast(deviceId, true);
				SetFeedItemIndex(deviceId, 0);
				DeviceFactory.Instance.SaveCache("OP" + deviceId, "DiameterLength", "0");
				break;
			case 11:
				SetIsFirstRecast(deviceId, true);
				SetFeedItemIndex(deviceId, 0);
				SetDiameterStartData(deviceId);
				break;
			case 12:
				SetTailGrowthStartData(deviceId);
				break;
			case 26:
				SetRecastStartData(deviceId);
				break;
			}
		}

		private void SetRecastStartData(int deviceId)
		{
			string stringValue = DeviceFactory.Instance.GetStringValue(deviceId, 1196);
			double doubleValue = DeviceFactory.Instance.GetDoubleValue(deviceId, 3286);
			DateTime now = DateTime.Now;
			FeedItemInfo feedItemInfo = new FeedItemInfo();
			feedItemInfo.DeviceId = deviceId;
			feedItemInfo.LotNo = stringValue;
			feedItemInfo.FeedStartTime = now;
			feedItemInfo.WeightBefore = doubleValue;
			if (GetIsFirstRecast(deviceId))
			{
				SetIsFirstRecast(deviceId, false);
				FeedInfo feedInfo = new FeedInfo();
				feedInfo.DeviceId = deviceId;
				feedInfo.LotNo = stringValue;
				feedInfo.FeedIndex = 1;
				feedInfo.StartTime = now;
				feedInfo.WeightBefore = doubleValue;
				if (GetIsFirstFeed(deviceId))
				{
					SetIsFirstFeed(deviceId, false);
				}
				feedInfo.FeedIndex = (GetIsFirstFeed(deviceId) ? 1 : (GetFeedIndex(deviceId) + 1));
				SetFeedIndex(deviceId, feedInfo.FeedIndex);
				SqlSugarHelper.FeedInfoClient.InsertAsync(feedInfo);
				Console.WriteLine("insert:" + JsonConvert.SerializeObject(feedInfo));
				feedItemInfo.FeedIndex = feedInfo.FeedIndex;
				feedItemInfo.FeedItemIndex = 1;
				SetFeedItemIndex(deviceId, 1);
			}
			else
			{
				int feedItemIndex = GetFeedItemIndex(deviceId) + 1;
				feedItemInfo.FeedIndex = GetFeedIndex(deviceId);
				feedItemInfo.FeedItemIndex = feedItemIndex;
				SetFeedItemIndex(deviceId, feedItemIndex);
			}
			SqlSugarHelper.FeedItemInfoClient.InsertAsync(feedItemInfo);
			Console.WriteLine("insertitem:" + JsonConvert.SerializeObject(feedItemInfo));
		}

		private void SetRecastEndData(int deviceId)
		{
		}

		private void SetPutForwardEndData(int deviceId)
		{
			string lotNo = DeviceFactory.Instance.GetStringValue(deviceId, 1196);
			double weight = DeviceFactory.Instance.GetDoubleValue(deviceId, 3286);
			DateTime endTime = DateTime.Now;
			int feedIndex = GetFeedIndex(deviceId);
			int feedItemIndex = GetFeedItemIndex(deviceId);
			(from p in SqlSugarHelper.FeedItemInfoClient.AsUpdateable().SetColumns((FeedItemInfo p) => p.WeightAfter == weight).SetColumns((FeedItemInfo p) => p.FeedEndTime == endTime)
				where p.LotNo == lotNo && ((p.FeedIndex == feedIndex) & (p.FeedItemIndex == feedItemIndex))
				select p).ExecuteCommandAsync();
			(from p in SqlSugarHelper.FeedInfoClient.AsUpdateable().SetColumns((FeedInfo p) => p.EndTime == endTime).SetColumns((FeedInfo p) => p.WeightAfter == weight)
					.SetColumns((FeedInfo p) => p.FeedCount == feedItemIndex)
					.SetColumns((FeedInfo p) => p.IsFeedFinish == true)
				where p.LotNo == lotNo && p.FeedIndex == feedIndex
				select p).ExecuteCommandAsync();
		}

		private void SetWeldStartData(int deviceId)
		{
			BodyGrowthInfo bodyGrowthInfo = new BodyGrowthInfo();
			bodyGrowthInfo.DeviceId = deviceId;
			bodyGrowthInfo.LotNo = DeviceFactory.Instance.GetStringValue(deviceId, 1196);
			bodyGrowthInfo.FeedIndex = GetFeedIndex(deviceId);
			bodyGrowthInfo.WeldStartTime = DateTime.Now;
			SqlSugarHelper.BodyGrowthInfoClient.InsertAsync(bodyGrowthInfo);
		}

		private void SetCrownEndData(int deviceId)
		{
			string lotno = DeviceFactory.Instance.GetStringValue(deviceId, 1196);
			int feedIndex = GetFeedIndex(deviceId);
			(from p in SqlSugarHelper.BodyGrowthInfoClient.AsUpdateable().SetColumns((BodyGrowthInfo p) => p.CrownCount == p.CrownCount + 1)
				where p.LotNo == lotno && p.FeedIndex == feedIndex
				select p).ExecuteCommandAsync();
		}

		private void SetWeldEndData(int deviceId)
		{
			string lotno = DeviceFactory.Instance.GetStringValue(deviceId, 1196);
			int feedIndex = GetFeedIndex(deviceId);
			(from p in SqlSugarHelper.BodyGrowthInfoClient.AsUpdateable().SetColumns((BodyGrowthInfo p) => p.WeldCount == p.WeldCount + 1)
				where p.LotNo == lotno && p.FeedIndex == feedIndex
				select p).ExecuteCommandAsync();
		}

		private void SetDiameterStartData(int deviceId)
		{
			string lotno = DeviceFactory.Instance.GetStringValue(deviceId, 1196);
			int feedIndex = GetFeedIndex(deviceId);
			BodyGrowthInfo.InsertBodyGrowthItem(deviceId, lotno, feedIndex);
			(from p in SqlSugarHelper.BodyGrowthInfoClient.AsUpdateable().SetColumns((BodyGrowthInfo p) => p.DiameterStartTime == DateTime.Now).SetColumns((BodyGrowthInfo p) => p.DiameterEndTime == default(DateTime))
					.SetColumns((BodyGrowthInfo p) => p.DiameterLength == 0.0)
					.SetColumns((BodyGrowthInfo p) => p.MinSpeedSet == 0.0)
					.SetColumns((BodyGrowthInfo p) => p.LengthOfMinSpeedSet == 0.0)
					.SetColumns((BodyGrowthInfo p) => p.BreakStartLength == 0.0)
					.SetColumns((BodyGrowthInfo p) => p.IsBreakBorken == false)
					.SetColumns((BodyGrowthInfo p) => p.IsBroken == false)
					.SetColumns((BodyGrowthInfo p) => (int)p.BrokenType == 0)
					.SetColumns((BodyGrowthInfo p) => p.ModeAfterDiameter == 0)
					.SetColumns((BodyGrowthInfo p) => p.TailGrowthStartTime == default(DateTime))
					.SetColumns((BodyGrowthInfo p) => p.TailGrowthEndTime == default(DateTime))
				where p.LotNo == lotno && p.FeedIndex == feedIndex
				select p).ExecuteCommandAsync();
		}

		private void SetDiameterEndData(int deviceId, int proMode)
		{
			string lotno = DeviceFactory.Instance.GetStringValue(deviceId, 1196);
			int feedIndex = GetFeedIndex(deviceId);
			DeviceFactory.Instance.GetDevice(deviceId);
			double minSpeedSet = DataConvert.ToDouble(DeviceFactory.Instance.GetCache("OP" + deviceId, "MinSpeedSet"));
			double speedlLength = DataConvert.ToDouble(DeviceFactory.Instance.GetCache("OP" + deviceId, "LengthOfMinSpeedSet"));
			double length = DataConvert.ToDouble(DeviceFactory.Instance.GetCache("OP" + deviceId, "DiameterLength"));
			bool isBreak = DataConvert.ToBoolean(DeviceFactory.Instance.GetCache("OP" + deviceId, "IsBreak"));
			double breakLength = DataConvert.ToDouble(DeviceFactory.Instance.GetCache("OP" + deviceId, "BreakStartLength"));
			BrokenTypeEnum brokenType = BrokenTypeEnum.None;
			bool isBroken = false;
			if (!isBreak)
			{
				isBreak = minSpeedSet <= 60.0 && minSpeedSet > 0.01;
				breakLength = (isBreak ? speedlLength : 0.0);
			}
			if (isBreak)
			{
				isBroken = true;
				brokenType = BrokenTypeEnum.BodyBreak;
			}
			else
			{
				switch (proMode)
				{
				case 0:
				case 29:
					isBroken = true;
					brokenType = BrokenTypeEnum.MeltBack;
					break;
				case 20:
				case 23:
				case 43:
				case 51:
				case 55:
				case 58:
					isBroken = true;
					brokenType = BrokenTypeEnum.TakeOut;
					break;
				}
			}
			(from p in SqlSugarHelper.BodyGrowthInfoClient.AsUpdateable().SetColumns((BodyGrowthInfo p) => p.DiameterEndTime == DateTime.Now).SetColumns((BodyGrowthInfo p) => p.ModeAfterDiameter == proMode)
					.SetColumns((BodyGrowthInfo p) => p.MinSpeedSet == minSpeedSet)
					.SetColumns((BodyGrowthInfo p) => p.LengthOfMinSpeedSet == speedlLength)
					.SetColumns((BodyGrowthInfo p) => p.IsBreakBorken == isBreak)
					.SetColumns((BodyGrowthInfo p) => p.BreakStartLength == breakLength)
					.SetColumns((BodyGrowthInfo p) => p.IsBroken == isBroken)
					.SetColumns((BodyGrowthInfo p) => (int)p.BrokenType == (int)brokenType)
					.SetColumns((BodyGrowthInfo p) => p.DiameterLength == length)
				where p.LotNo == lotno && p.FeedIndex == feedIndex
				select p).ExecuteCommandAsync();
			DeviceFactory.Instance.SaveCache("OP" + deviceId, "MinSpeedSet", "0");
			DeviceFactory.Instance.SaveCache("OP" + deviceId, "LengthOfMinSpeedSet", "0");
			DeviceFactory.Instance.SaveCache("OP" + deviceId, "IsBreak", false.ToString());
			DeviceFactory.Instance.SaveCache("OP" + deviceId, "BreakStartLength", "0");
		}

		private void SetTailGrowthStartData(int deviceId)
		{
			string lotno = DeviceFactory.Instance.GetStringValue(deviceId, 1196);
			int feedIndex = GetFeedIndex(deviceId);
			(from p in SqlSugarHelper.BodyGrowthInfoClient.AsUpdateable().SetColumns((BodyGrowthInfo p) => p.TailGrowthStartTime == DateTime.Now)
				where p.LotNo == lotno && p.FeedIndex == feedIndex
				select p).ExecuteCommandAsync();
		}

		private void SetTailGrowthEndData(int deviceId)
		{
			string lotno = DeviceFactory.Instance.GetStringValue(deviceId, 1196);
			int feedIndex = GetFeedIndex(deviceId);
			(from p in SqlSugarHelper.BodyGrowthInfoClient.AsUpdateable().SetColumns((BodyGrowthInfo p) => p.TailGrowthEndTime == DateTime.Now).SetColumns((BodyGrowthInfo p) => p.IsBroken == (DateTime.Now - p.TailGrowthStartTime).TotalMinutes < 20.0)
					.SetColumns((BodyGrowthInfo p) => (int)p.BrokenType == (int)(((DateTime.Now - p.TailGrowthStartTime).TotalMinutes < 20.0) ? BrokenTypeEnum.TailGrowthBroken : BrokenTypeEnum.None))
				where p.LotNo == lotno && p.FeedIndex == feedIndex
				select p).ExecuteCommandAsync();
		}

		private void SetFeedIndex(int deviceId, int feedIndex)
		{
			DeviceFactory.Instance.SaveCache("OP" + deviceId, "FeedIndex", feedIndex.ToString());
		}

		private void SetFeedItemIndex(int deviceId, int feedItemIndex)
		{
			DeviceFactory.Instance.SaveCache("OP" + deviceId, "FeedItemIndex", feedItemIndex.ToString());
		}

		private int GetFeedIndex(int deviceId)
		{
			return DataConvert.ToInteger(DeviceFactory.Instance.GetCache("OP" + deviceId, "FeedIndex"));
		}

		private int GetFeedItemIndex(int deviceId)
		{
			return DataConvert.ToInteger(DeviceFactory.Instance.GetCache("OP" + deviceId, "FeedItemIndex"));
		}

		private bool GetIsFirstFeed(int deviceId)
		{
			return DataConvert.ToBoolean(DeviceFactory.Instance.GetCache("OP" + deviceId, "IsFirstFeed"));
		}

		private void SetIsFirstFeed(int deviceId, bool isFirstFeed)
		{
			DeviceFactory.Instance.SaveCache("OP" + deviceId, "IsFirstFeed", isFirstFeed.ToString());
		}

		private bool GetIsFirstRecast(int deviceId)
		{
			return DataConvert.ToBoolean(DeviceFactory.Instance.GetCache("OP" + deviceId, "IsFirstRecast"));
		}

		private void SetIsFirstRecast(int deviceId, bool isFirstRecast)
		{
			DeviceFactory.Instance.SaveCache("OP" + deviceId, "IsFirstRecast", isFirstRecast.ToString());
		}

		private void SetCache(int deviceId, string field, object value)
		{
			DeviceFactory.Instance.SaveCache("OP" + deviceId, field, value.ToString());
		}

		private bool GetBooleanCache(int deviceId, string field)
		{
			return DataConvert.ToBoolean(DeviceFactory.Instance.GetCache("OP" + deviceId, field));
		}

		private double GetDoubleCache(int deviceId, string field)
		{
			return DataConvert.ToDouble(DeviceFactory.Instance.GetCache("OP" + deviceId, field));
		}

		private string GetStringCache(int deviceId, string field)
		{
			return DataConvert.ToString(DeviceFactory.Instance.GetCache("OP" + deviceId, field));
		}

		public override void StopWork()
		{
			base.StopWork();
			foreach (DeviceModuleBase value in DeviceFactory.Instance.DeviceModules.Values)
			{
				value.VariableValueChanged -= Instance_VariableValueChanged;
			}
		}
	}
}
