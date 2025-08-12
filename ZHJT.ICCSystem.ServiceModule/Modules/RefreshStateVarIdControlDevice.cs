using System;
using System.Collections.Generic;
using System.Linq;
using ZHJT.ICCSystem.Base.DBAccess.Redis;
using ZHJT.ICCSystem.Base.Log;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.EventArgs;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	public class RefreshStateVarIdControlDevice
	{
		private int _currentModeId4647 = -1;

		private bool _isFirstBucket;

		private bool _canFirstBucket;

		private bool _isLastBucket;

		private bool _isHeatOver;

		private bool _isSplice;

		private int _minLevel = 45;

		private int _maxLevel = 48;

		private int _minDiameter;

		private int _maxDiameter = 600;

		private int _minMaterialWeight = 160;

		private DeviceModuleBase _device;

		public RefreshStateVarIdControlDevice(DeviceModuleBase device)
		{
			_device = device;
			if (!string.IsNullOrEmpty(GlobalVariable.RefreshStateStr))
			{
				List<int> list = GlobalVariable.RefreshStateStr.Split(',').ToList().ConvertAll<int>(int.Parse);
				if (list.Count > 0)
				{
					_minLevel = list[0];
				}
				if (list.Count > 1)
				{
					_maxLevel = list[1];
				}
				if (list.Count > 2)
				{
					_minDiameter = list[2];
				}
				if (list.Count > 3)
				{
					_maxDiameter = list[3];
				}
				if (list.Count > 4)
				{
					_minMaterialWeight = list[4];
				}
			}
			LoadData();
			_device.SubModeChanged += _device_SubModeChanged;
			_device.VariableValueChanged += _device_VariableValueChanged;
		}

		public void RefreshVariable()
		{
			try
			{
				if (_isHeatOver && _currentModeId4647 == 5 && (_device.GetFloatValue(8013) < (float)_minLevel || _device.GetFloatValue(8013) > (float)_maxLevel))
				{
					_device.SetValue(10210, true);
				}
				else
				{
					_device.SetValue(10210, false);
				}
				if (_isSplice && _currentModeId4647 == 11 && _device.GetFloatValue(1274) >= (float)_minDiameter && _device.GetFloatValue(1274) <= (float)_maxDiameter)
				{
					_device.SetValue(10211, true);
				}
				else
				{
					_device.SetValue(10211, false);
				}
			}
			catch
			{
			}
		}

		private void _device_VariableValueChanged(object sender, VariableValueChangedEventArgs e)
		{
			if (e.VarId == 5024)
			{
				try
				{
					if (DataConvert.ToBoolean(e.Value) && _currentModeId4647 == 5)
					{
						_isHeatOver = true;
						Save();
					}
					return;
				}
				catch (Exception ex)
				{
					Log4Helper.Error("是否过热完成判定失败" + ex.Message);
					return;
				}
			}
			if (e.VarId == 8013)
			{
				try
				{
					if ((DataConvert.ToFloat(e.Value) < (float)_minLevel || DataConvert.ToFloat(e.Value) > (float)_maxLevel) && _isHeatOver)
					{
						_isSplice = true;
						Save();
					}
					return;
				}
				catch (Exception ex2)
				{
					Log4Helper.Error("是否经历熔接2判定失败" + ex2.Message);
					return;
				}
			}
			if (e.VarId != 9352)
			{
				return;
			}
			try
			{
				if (_currentModeId4647 == 56 && DataConvert.ToBoolean(e.Value) && !_isLastBucket)
				{
					_isLastBucket = true;
					_device.SetValue(10212, true);
				}
				if (DataConvert.ToBoolean(e.Value))
				{
					_canFirstBucket = true;
				}
				Save();
			}
			catch (Exception ex3)
			{
				Log4Helper.Error("是否最后一桶判定失败" + ex3.Message);
			}
		}

		private void _device_SubModeChanged(object sender, ModeChangedEventArgs e)
		{
			int num = DataConvert.ToInteger(e.Value);
			if (num == _currentModeId4647)
			{
				return;
			}
			if (_currentModeId4647 == 11)
			{
				_isHeatOver = false;
				_isSplice = false;
			}
			switch (num)
			{
			case 5:
				_isHeatOver = false;
				_isSplice = false;
				_canFirstBucket = true;
				break;
			case 26:
				if (_canFirstBucket)
				{
					_isFirstBucket = true;
					_canFirstBucket = false;
					_device.SetValue(10214, true);
				}
				else
				{
					_isFirstBucket = false;
					_device.SetValue(10214, false);
				}
				break;
			case 1:
			case 56:
			{
				float floatValue2 = _device.GetFloatValue(1341);
				if (_device.GetFloatValue(4604) - (float)_minMaterialWeight <= floatValue2)
				{
					_isLastBucket = true;
					_device.SetValue(10212, true);
				}
				else
				{
					_isLastBucket = false;
					_device.SetValue(10212, false);
				}
				break;
			}
			case 20:
			case 23:
			{
				float floatValue = _device.GetFloatValue(1276);
				_device.SetValue(10213, floatValue);
				break;
			}
			}
			_currentModeId4647 = num;
			Save();
		}

		private void Save()
		{
			DeviceFactory.Instance.SaveCache("CurrentModeId", _device.Id, _currentModeId4647);
			DeviceFactory.Instance.SaveCache("IsHeatOver", _device.Id, _isHeatOver);
			DeviceFactory.Instance.SaveCache("IsSplice", _device.Id, _isSplice);
			DeviceFactory.Instance.SaveCache("IsLastBucket", _device.Id, _isLastBucket);
			DeviceFactory.Instance.SaveCache("IsFirstBucket", _device.Id, _isFirstBucket);
			DeviceFactory.Instance.SaveCache("CanFirstBucket", _device.Id, _canFirstBucket);
		}

		private void LoadData()
		{
			if (!RedisClient.DefaultClient.Db.HashExists("CurrentModeId", _device.Id))
			{
				DeviceFactory.Instance.SaveCache("CurrentModeId", _device.Id, DataConvert.ToInteger(IniHelper.Read("Device" + _device.Id, "CurrentModeId", "0", GlobalVariable.RefreshStateBackupFilePath)));
			}
			if (!RedisClient.DefaultClient.Db.HashExists("IsHeatOver", _device.Id))
			{
				DeviceFactory.Instance.SaveCache("IsHeatOver", _device.Id, DataConvert.ToBoolean(IniHelper.Read("Device" + _device.Id, "IsHeatOver", "false", GlobalVariable.RefreshStateBackupFilePath)));
			}
			if (!RedisClient.DefaultClient.Db.HashExists("IsSplice", _device.Id))
			{
				DeviceFactory.Instance.SaveCache("IsSplice", _device.Id, DataConvert.ToBoolean(IniHelper.Read("Device" + _device.Id, "IsSplice", "false", GlobalVariable.RefreshStateBackupFilePath)));
			}
			if (!RedisClient.DefaultClient.Db.HashExists("IsLastBucket", _device.Id))
			{
				DeviceFactory.Instance.SaveCache("IsLastBucket", _device.Id, DataConvert.ToBoolean(IniHelper.Read("Device" + _device.Id, "IsLastBucket", "false", GlobalVariable.RefreshStateBackupFilePath)));
			}
			if (!RedisClient.DefaultClient.Db.HashExists("IsFirstBucket", _device.Id))
			{
				DeviceFactory.Instance.SaveCache("IsFirstBucket", _device.Id, DataConvert.ToBoolean(IniHelper.Read("Device" + _device.Id, "IsFirstBucket", "false", GlobalVariable.RefreshStateBackupFilePath)));
			}
			if (!RedisClient.DefaultClient.Db.HashExists("CanFirstBucket", _device.Id))
			{
				DeviceFactory.Instance.SaveCache("CanFirstBucket", _device.Id, DataConvert.ToBoolean(IniHelper.Read("Device" + _device.Id, "CanFirstBucket", "false", GlobalVariable.RefreshStateBackupFilePath)));
			}
			_currentModeId4647 = DataConvert.ToInteger(DeviceFactory.Instance.GetCache("CurrentModeId", _device.Id));
			_isHeatOver = DataConvert.ToBoolean(DeviceFactory.Instance.GetCache("IsHeatOver", _device.Id));
			_isSplice = DataConvert.ToBoolean(DeviceFactory.Instance.GetCache("IsSplice", _device.Id));
			_isLastBucket = DataConvert.ToBoolean(DeviceFactory.Instance.GetCache("IsLastBucket", _device.Id));
			_isFirstBucket = DataConvert.ToBoolean(DeviceFactory.Instance.GetCache("IsFirstBucket", _device.Id));
			_canFirstBucket = DataConvert.ToBoolean(DeviceFactory.Instance.GetCache("CanFirstBucket", _device.Id));
		}

		public void SaveData()
		{
		}
	}
}
