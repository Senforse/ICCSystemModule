using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;
using ZHJT.ICCSystem.Base.DBAccess.Redis;
using ZHJT.ICCSystem.Base.Log;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.Base;
using StackExchange.Redis;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	internal class RealDataOfCoreModule : ModuleBase
	{
		private Thread _refreshDataThread;

		private List<int> _coreVariableIds = new List<int>();

		public override string EnableConfigName
		{
			get
			{
				return "EnableCoreData";
			}
		}

		public override string DisplayName
		{
			get
			{
				return "核心数据模块";
			}
		}

		public string CoreDataString  = string.Empty;
		public string GetCoreDataString() { return CoreDataString; }
		private void SetCoreDataString(string value) { CoreDataString = value; }


		public override void StartWork()
		{
			base.StartWork();
			foreach (KeyValuePair<int, string> item in BizDict.SmartParamDict)
			{
				_coreVariableIds.Add(item.Key);
			}
			foreach (AlarmEntity alarmConfig in InitEntity.Instance.AlarmConfigs)
			{
				if (!_coreVariableIds.Contains(alarmConfig.AlarmVarId))
				{
					_coreVariableIds.Add(alarmConfig.AlarmVarId);
				}
			}
			_refreshDataThread = new Thread(CheckVariable);
			_refreshDataThread.Start();
		}

		public override void StopWork()
		{
			base.StopWork();
			_refreshDataThread.Abort();
		}

		private void CheckVariable()
		{
			while (true)
			{
				try
				{
					CoreDataString = JsonConvert.SerializeObject(GetCoreData());
				}
				catch (Exception ex)
				{
					Log4Helper.Error("CheckCoreVariable", ex);
				}
				finally
				{
					Thread.Sleep(2000);
				}
			}
		}

		private List<int> GetCoreVariableIds()
		{
			if (!RedisClient.DefaultClient.Db.KeyExists("CoreVariables"))
			{
				foreach (int coreVariableId in _coreVariableIds)
				{
					RedisClient.DefaultClient.Db.SetAdd("CoreVariables", coreVariableId);
				}
			}
			return RedisClient.DefaultClient.Db.SetMembers("CoreVariables").ToList().ConvertAll((RedisValue p) => (int)p);
		}

		public Dictionary<string, Dictionary<string, string>> GetCoreData()
		{
			Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
			List<int> coreVariableIds = GetCoreVariableIds();
			foreach (KeyValuePair<int, DeviceModuleBase> deviceModule in DeviceFactory.Instance.DeviceModules)
			{
				Dictionary<int, object> values = deviceModule.Value.GetValues(coreVariableIds);
				dictionary.Add(deviceModule.Key.ToString(), values.ToDictionary((KeyValuePair<int, object> p) => p.Key.ToString(), (KeyValuePair<int, object> p) => ConvertCoreData(p.Value.ToString())));
			}
			return dictionary;
		}

		private string ConvertCoreData(string value)
		{
			if (value.Equals("False"))
			{
				return "false";
			}
			if (value.Equals("True"))
			{
				return "true";
			}
			return value;
		}
	}
}
