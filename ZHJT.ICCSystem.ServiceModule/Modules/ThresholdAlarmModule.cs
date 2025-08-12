using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ZHJT.ICCSystem.Base.DBAccess.Mysql;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;
using ZHJT.ICCSystem.Base.DBAccess.Redis;
using ZHJT.ICCSystem.Base.Log;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.EventArgs;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	public class ThresholdAlarmModule : ModuleBase
    {
                     
        private List<ThresholdalarmEntity> _thresholdAlarmEntities;

		private readonly object _checkLock = new object();

		private int _refreshCount;

		private Dictionary<string, DateTime> _stayTimeDic = new Dictionary<string, DateTime>();

		public override string EnableConfigName
		{
			get
			{
				return "EnableThresholAlarm";
			}
		}

		public override string DisplayName
		{
			get
			{
				return "阈值报警模块";
			}
		}

		public static event EventHandler<AlarmGeneratedEventArgs> ThresholdAlarmGenerated;

		private static void OnThresholdAlarmGenerated(int deviceId, int alarmId, bool state)
		{
			EventHandler<AlarmGeneratedEventArgs> thresholdAlarmGenerated = ThresholdAlarmModule.ThresholdAlarmGenerated;
			if (thresholdAlarmGenerated != null)
			{
				thresholdAlarmGenerated(null, new AlarmGeneratedEventArgs(deviceId, alarmId, state));
			}

            RedisClient.DefaultClient.Subscriber.Publish("ThresholdAlarmGenerated", string.Format("{0}-{1}-{2}", deviceId, alarmId, state));
        }

		public override void StartWork()
		{
			base.StartWork();
			LoadConfig();
			StartSingleTimer(TimeSpan.FromSeconds(10.0), TimerElapsed);
		}

		private void TimerElapsed()
		{
			lock (_checkLock)
			{
				_refreshCount++;
				if (_refreshCount > 6)
				{
					LoadConfig();
					_refreshCount = 0;
				}
				foreach (ThresholdalarmEntity thresholdAlarmEntity in _thresholdAlarmEntities)
				{
					Check(thresholdAlarmEntity);
				}
			}
		}

		public void Check(ThresholdalarmEntity config)
		{
			try
			{
				if (string.IsNullOrEmpty(config.Expression))
				{
					return;
				}
				foreach (DeviceModuleBase value in DeviceFactory.Instance.DeviceModules.Values)
				{
					if (config.Modes == null || config.ModeList.Count <= 0 || config.ModeList.Contains(value.SubMode))
					{
						string text = CreateJsExps(config.Expression, value.Id);
						if (string.IsNullOrEmpty(text))
						{
							continue;
						}
						bool flag = JsEval.EvalToBoolean(text);
						if (config.StayTime > 0)
						{
							if (flag)
							{
								if (!_stayTimeDic.ContainsKey(value.Id + "," + config.Id))
								{
									_stayTimeDic.Add(value.Id + "," + config.Id, DateTime.Now);
								}
							}
							else if (_stayTimeDic.ContainsKey(value.Id + "," + config.Id))
							{
								_stayTimeDic.Remove(value.Id + "," + config.Id);
							}
							RefreshAlarm(value, config.AlarmVarId, _stayTimeDic.ContainsKey(value.Id + "," + config.Id) && (DateTime.Now - _stayTimeDic[value.Id + "," + config.Id]).TotalMinutes > (double)config.StayTime);
						}
						else
						{
							RefreshAlarm(value, config.AlarmVarId, flag);
						}
					}
					else
					{
						if (_stayTimeDic.ContainsKey(value.Id + "," + config.Id))
						{
							_stayTimeDic.Remove(value.Id + "," + config.Id);
						}
						RefreshAlarm(value, config.AlarmVarId, false);
					}
				}
			}
			catch (Exception ex)
			{
				Log4Helper.Error("Check出错:" + config.Expression, ex);
			}
		}

		private void RefreshAlarm(DeviceModuleBase device, int alarmVarId, bool state)
		{
			if (DataConvert.ToBoolean(device.GetValue(alarmVarId)) != state)
			{
				OnThresholdAlarmGenerated(device.Id, alarmVarId, state);
			}
			device.SetValue(alarmVarId, state);
		}

		private string CreateJsExps(string expression, int deviceId)
		{
			string text = expression;
			Regex regex = new Regex("@VarId\\((\\d+)\\)");
			Match match;
			do
			{
				match = regex.Match(text);
				if (match.Success)
				{
					int variableId = int.Parse(match.Groups[1].Value);
					string text2 = DeviceFactory.Instance.GetStringValue(deviceId, variableId);
					if (string.IsNullOrEmpty(text2))
					{
						return string.Empty;
					}
					if (DataConvert.IsBoolean(text2))
					{
						text2 = text2.ToLower();
					}
					text = text.Replace(match.Value, text2);
				}
			}
			while (match.Success);
			return text;
		}

		private void LoadConfig()
		{
			_thresholdAlarmEntities = (from p in SqlSugarHelper.ThresholdAlarmClient.AsQueryable()
				where p.Enable==1
				select p).ToList();
		}
	}
}
