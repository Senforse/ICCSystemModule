using System;
using System.Collections.Generic;
using ZHJT.ICCSystem.Base.DBAccess.Redis;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.EventArgs;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	public class CrystalParamControlDevice
	{
		private bool _canRefreshExcerptCount;

		private bool _recastFlag = true;

		private int _currentModeId4647 = -1;

		private DateTime? _lastOpenValve;

		private bool _takeToQuarantine;

		private DateTime? _quarantineFinishTime;

		private double _quarantineFinishSensorWeight;

		private DeviceModuleBase _device;

		private int _refreshIntervalIndex;

		public CrystalParamControlDevice(DeviceModuleBase device)
		{
			_device = device;
			LoadData();
			_device.ModeChanged += _device_ModeChanged;
			_device.SubModeChanged += _device_SubModeChanged;
			_device.VariableValueChanged += _device_VariableValueChanged;
		}

		private void _device_VariableValueChanged(object sender, VariableValueChangedEventArgs e)
		{
			if (e.VarId == 160)
			{
				if (Convert.ToBoolean(e.Value) && _takeToQuarantine)
				{
					_quarantineFinishTime = DateTime.Now;
					_quarantineFinishSensorWeight = _device.GetDoubleValue(1235);
				}
				else
				{
					_quarantineFinishTime = null;
				}
			}
			else if (e.VarId == 425)
			{
				if (Convert.ToBoolean(e.Value))
				{
					_lastOpenValve = DateTime.Now;
				}
				else
				{
					_lastOpenValve = null;
				}
			}
		}

		private void _device_SubModeChanged(object sender, ModeChangedEventArgs e)
		{
			_lastOpenValve = null;
			int num = int.Parse(e.Value.ToString());
			if (num == 14)
			{
				if (_currentModeId4647 == 55)
				{
					_takeToQuarantine = true;
					_device.SetValue(10206, true);
				}
				else
				{
					_takeToQuarantine = false;
					_device.SetValue(10206, false);
				}
			}
			_currentModeId4647 = num;
		}

		private void _device_ModeChanged(object sender, ModeChangedEventArgs e)
		{
			_lastOpenValve = null;
			int num = int.Parse(e.Value.ToString());
			if (e.OldModeId == 9)
			{
				VirtualParam.SetCanRecordPoly(_device.DeviceId, true);
			}
			switch (num)
			{
			case 13:
				_device.SetValue(new Dictionary<int, object>
				{
					{
						10404,
						_device.GetDoubleValue(3286)
					},
					{
						10403,
						DateTime.Now.ToString("yyyy-MM-dd HH:mm")
					},
					{ 10406, true }
				});
				RefreshIsStop(true);
				RefreshCanRefreshExcerptCount(false);
				break;
			case 1:
				RefreshIsStop(false);
				_device.SetValue(10410, 0);
				RefreshCanRefreshExcerptCount(true);
				break;
			case 5:
				RefreshRecastFlag(true);
				RefreshIsStop(false);
				break;
			case 7:
				RefreshRecastFlag(true);
				RefreshIsStop(false);
				break;
			case 9:
				RefreshRecastFlag(true);
				RefreshIsStop(false);
				break;
			case 11:
				RefreshRecastFlag(true);
				RefreshIsStop(false);
				VirtualParam.SetRealTailLength(_device.Id, 0.0);
				break;
			case 12:
				RefreshRecastFlag(true);
				RefreshIsStop(false);
				break;
			case 41:
				_device.SetValue(10406, false);
				break;
			case 34:
				_device.SetValue(10406, false);
				break;
			case 20:
				_device.SetValue(10407, DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
				_device.SetValue(10408, true);
				break;
			case 26:
				_device.SetValue(10408, false);
				if (_canRefreshExcerptCount && _recastFlag)
				{
					AddExcerptCount();
					RefreshRecastFlag(false);
				}
				break;
			case 30:
				_device.SetValue(10408, false);
				break;
			case 0:
				_device.SetValue(10408, false);
				break;
			}
		}

		public void RefreshVariable()
		{
			_refreshIntervalIndex++;
			if (_refreshIntervalIndex > 360)
			{
				_refreshIntervalIndex = 1;
			}
			RefreshStopFlag();
			RefreshOpenValveTime();
			if (_device.ModeId == 11)
			{
				_device.SetValue(10409, _device.GetValue(1274));
				VirtualParam.SetRealDiameterLength(_device.Id, DataConvert.ToDouble(_device.GetValue(1274)));
			}
			else if (_device.ModeId == 9)
			{
				_device.SetValue(10412, _device.GetValue(1274));
				VirtualParam.SetRealCrownLength(_device.Id, DataConvert.ToDouble(_device.GetValue(1274)));
			}
			else if (_device.ModeId == 12)
			{
				VirtualParam.SetRealTailLength(_device.Id, DataConvert.ToDouble(_device.GetValue(1274)));
			}
			else if (_device.ModeId == 7 || _device.ModeId == 8)
			{
				VirtualParam.SetRealNeckLength(_device.Id, DataConvert.ToDouble(_device.GetValue(1274)));
			}
		}

		private void RefreshSensorWeight()
		{
			if (!_quarantineFinishTime.HasValue)
			{
				_device.SetValue(10204, 0);
				_device.SetValue(10205, 1);
				return;
			}
			double totalMinutes = (DateTime.Now - Convert.ToDateTime(_quarantineFinishTime)).TotalMinutes;
			double num = _device.GetDoubleValue(1235) - _quarantineFinishSensorWeight;
			_device.SetValue(10204, totalMinutes);
			_device.SetValue(10205, num);
		}

		private void RefreshOpenValveTime()
		{
			if (!_lastOpenValve.HasValue)
			{
				_device.SetValue(10203, 0);
				return;
			}
			double totalMinutes = (DateTime.Now - Convert.ToDateTime(_lastOpenValve)).TotalMinutes;
			_device.SetValue(10203, totalMinutes);
		}

		private void RefreshStopFlag()
		{
			bool booleanValue = _device.GetBooleanValue(320);
			bool booleanValue2 = _device.GetBooleanValue(317);
			if (_device.GetBooleanValue(10401) && !booleanValue && !booleanValue2)
			{
				_device.SetValue(10402, true);
			}
			else
			{
				_device.SetValue(10402, false);
			}
		}

		private void RefreshRecastFlag(bool flag)
		{
			_recastFlag = flag;
			DeviceFactory.Instance.SaveCache("RecastFlag", _device.DeviceId, _recastFlag);
		}

		private void RefreshCanRefreshExcerptCount(bool flag)
		{
			_canRefreshExcerptCount = flag;
			DeviceFactory.Instance.SaveCache("CanRefreshExcerptCount", _device.Id, _canRefreshExcerptCount);
		}

		private void AddExcerptCount()
		{
			int integetValue = _device.GetIntegetValue(10410);
			_device.SetValue(10410, integetValue + 1);
		}

		private void RefreshIsStop(bool isStop)
		{
			_device.SetValue(10401, isStop);
		}

		private void LoadData()
		{
			if (!RedisClient.DefaultClient.Db.HashExists("RecastFlag", _device.Id))
			{
				DeviceFactory.Instance.SaveCache("RecastFlag", _device.Id, DataConvert.ToBoolean(IniHelper.Read("RecastFlag", _device.Id, "true", GlobalVariable.BackupFilePath)));
			}
			if (!RedisClient.DefaultClient.Db.HashExists("CanRefreshExcerptCount", _device.Id))
			{
				DeviceFactory.Instance.SaveCache("CanRefreshExcerptCount", _device.Id, DataConvert.ToBoolean(IniHelper.Read("CanRefreshExcerptCount", _device.Id, "false", GlobalVariable.BackupFilePath)));
			}
			if (!RedisClient.DefaultClient.Db.HashExists("DeviceId" + _device.Id, 10410))
			{
				DeviceFactory.Instance.SetValue(_device.Id, 10410, DataConvert.ToBoolean(IniHelper.Read("ExcerptCount", _device.Id, "0", GlobalVariable.BackupFilePath)));
			}
			_recastFlag = DataConvert.ToBoolean(DeviceFactory.Instance.GetCache("RecastFlag", _device.Id), true);
			_canRefreshExcerptCount = DataConvert.ToBoolean(DeviceFactory.Instance.GetCache("CanRefreshExcerptCount", _device.Id));
		}

		public void SaveData()
		{
		}
	}
}
