using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using ZHJT.ICCSystem.Base.DBAccess.Mysql;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;
using ZHJT.ICCSystem.Base.Log;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.EventArgs;
using MySql.Data.MySqlClient;
using SqlSugar;


namespace ZHJT.ICCSystem.ServiceModule.Modules
{
    internal class ParamHandleConfigOfOneDevice
    {

        private List<ParamConfigGroupHeaderEntity> _allParamConfigList;

        private string _filePath = AppDomain.CurrentDomain.BaseDirectory + "\\Config\\ParamConfigBackup.ini";
        //private string _filePath = Application.StartupPath + "\\Config\\ParamConfigBackup.ini";

        private string _firstVacuumTime = "";

        private int _vacuumFlam;

        private string _firstFeedTime = "";

        private float _firstFeedWeight;

        private string _endPutTime = "";

        private float _endPutWeight;

        private int _feedPutCount;

        private TimeSpan _currentVacuumRunTime = new TimeSpan(0, 0, 0);

        private string _lastVacuumTime = "";

        private string _visionFilePath = AppDomain.CurrentDomain.BaseDirectory + "\\Config\\VisionBackup.ini";
        //private string _visionFilePath = Application.StartupPath + "\\Config\\VisionBackup.ini";

        private int _fixedCrucibleSuccessCount;

        private int _fixedCrucibleFailCount;

        private string _fixedCrucibleFailReason = "";

        private int _calibration4SuccessCount;

        private int _calibration4FailCount;

        private string _calibration4FailReason = "";

        private int _check1SuccessCount;

        private int _check1FailCount;

        private string _check1FailReason = "";

        private string _liquidTempFrontCheck = "";

        private string _liquidTempBehindCheck = "";

        private float _liquidTempFront;

        private float _mainLowPressure;

        private float _startLeakage;

        private string _startLeakageTime = "";

        private float _leakageRate;

        private string _meltStartTime = "";

        private float _minimumCruciblePosition;

        private float _maximumMainHeaterPower;

        private float _maximumBottomHeaterPower;

        private string _volatilizationStartTime = "";

        private string _volatilizationEndTime = "";

        private float _diameter600ThrottleValve;

        private bool _takeThrottleValve;

        private bool _takeUpperCurren;

        private float _diameter300rUpperCurren;

        private bool _takePower;

        private float _diameter5rPower;

        private bool _takeLowCurrent;

        private float _crownCycle10msLowCurrent;

        private RedisDeviceModule _device;

        private System.Timers.Timer _timer = new System.Timers.Timer();

        private readonly List<float> _liquidPixelLst = new List<float>();

        private readonly List<float> _brightnesslLst = new List<float>();

        private readonly List<float> _diamaterspeedLst = new List<float>();

        private float _diamaterSpeedLst100;

        private readonly List<float> _diamaterAllSpeedLst = new List<float>();

        private float _liquidMaxTemp;

        private readonly List<float> _brightspeedLst = new List<float>();

        private float _shoulderMaxSpeed;

        private bool _diameterBodyBreak;

        private float _diameterLiquidPixelOfHundredFive;

        private bool _diameterHundredFiveFlam = true;

        private float _diameterPowerOfHundredFive;

        private float _lastBottomHeaterPower;

        private string _firstBottomHeaterPower = "";

        private float _lastDraftTubeSite;

        private string _firstDraftTubeSite0 = "";

        private string _firstDraftTubeSite100 = "";

        private bool _isRecord;

        private float _brightAvgTemp;

        private string _tableName = "crystalsnodeparam";

        private float _crownDiameterOfSixty;

        private float _crownLengthOfSixty;
        private double _smallCorner;
        private double _bigCorner;

        private float lengthOfAllMode;

        private int _lengthCount;

        public ParamHandleConfigOfOneDevice(DeviceModuleBase device)
        {
            _device = device as RedisDeviceModule;
           _allParamConfigList = InitEntity.Instance.ParamConfigGroupHeaderConfigs;
            Load(_filePath);
            _device.SubModeChanged += SubModeChanged;
            _device.ModeChanged += ModeChanged;
            _device.VariableValueChanged += _device_VariableValueChanged;
            _timer.Interval = 600000.0;
            _timer.Elapsed += _timer_Elapsed;
            _timer.Start();
        }

        private void _timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_device.SubMode == 11 && !string.IsNullOrEmpty(_device.LotNo))
            {
                UpdateDiameterLength(_device.Id, _device.LotNo, GetValueOfVariable(1274));
            }
        }

        private void _device_VariableValueChanged(object sender, VariableValueChangedEventArgs e)
        {
            switch (e.VarId)
            {
                case 1274:
                    switch (_device.ModeId)
                    {
                        case 7:
                            _lengthCount++;
                            if (DataConvert.ToFloat(e.Value) > lengthOfAllMode && _lengthCount > 30)
                            {
                                lengthOfAllMode = DataConvert.ToFloat(e.Value);
                                _device.SetValue(10253, lengthOfAllMode);
                            }
                            break;
                        case 9:
                            {
                                float num2 = DataConvert.ToFloat(e.Value);
                                _lengthCount++;
                                if (num2 > lengthOfAllMode && _lengthCount > 30)
                                {
                                    lengthOfAllMode = num2;
                                    _device.SetValue(10259, lengthOfAllMode);
                                }
                                if (num2 >= 160f && !_takeLowCurrent)
                                {
                                    _crownCycle10msLowCurrent = GetValueOfVariable(1284);
                                    _takeLowCurrent = true;
                                    _device.SetValue(10292, _crownCycle10msLowCurrent);
                                    SavePowerDraft(_filePath);
                                }
                                if (num2 <= 60f && num2 >= 10f)
                                {
                                    _smallCorner = Math.Round(Math.Atan((_crownDiameterOfSixty = GetValueOfVariable(ParamVarId.CrystalsDiameterVarid)) / 2f / num2) / Math.PI * 180.0 * 2.0, 1);
                                    _bigCorner = 0.0;
                                    _device.SetValue(new Dictionary<int, object>
                        {
                            { 10257, _smallCorner },
                            { 10258, _bigCorner },
                            { 10260, _crownDiameterOfSixty }
                        });
                                }
                                else if (num2 > 60f)
                                {
                                    float valueOfVariable = GetValueOfVariable(ParamVarId.CrystalsDiameterVarid);
                                    _bigCorner = Math.Round(Math.Atan(valueOfVariable / 2f / (num2 - 60f)) / Math.PI * 180.0 * 2.0, 1);
                                    _device.SetValue(10258, _bigCorner);
                                }
                                break;
                            }
                        case 11:
                            {
                                float num = DataConvert.ToFloat(e.Value);
                                _lengthCount++;
                                if (num > lengthOfAllMode && _lengthCount > 30)
                                {
                                    lengthOfAllMode = num;
                                    _device.SetValue(10265, lengthOfAllMode);
                                }
                                if (num <= 100f)
                                {
                                    _diamaterspeedLst.Add(GetValueOfVariable(ParamVarId.CrystalsSpeedVarId));
                                    _diamaterSpeedLst100 = GetValueOfVariable(ParamVarId.CrystalsAvgSpeedVarId);
                                    _device.SetValue(10264, _diamaterSpeedLst100);
                                }
                                if (num >= 600f && !_takeThrottleValve)
                                {
                                    _diameter600ThrottleValve = GetValueOfVariable(1257);
                                    _takeThrottleValve = true;
                                    _device.SetValue(10291, _diameter600ThrottleValve);
                                    SavePowerDraft(_filePath);
                                }
                                if (num >= 300f && !_takeUpperCurren)
                                {
                                    _diameter300rUpperCurren = GetValueOfVariable(3273);
                                    _takeUpperCurren = true;
                                    _device.SetValue(10293, _diameter300rUpperCurren);
                                    SavePowerDraft(_filePath);
                                }
                                if (num >= 5f && !_takePower)
                                {
                                    _diameter5rPower = GetValueOfVariable(1247);
                                    _takePower = true;
                                    _device.SetValue(10294, _diameter5rPower);
                                    SavePowerDraft(_filePath);
                                }
                                if (num <= 1500f)
                                {
                                    _diameterLiquidPixelOfHundredFive = GetValueOfVariable(ParamVarId.LiquidPixelVarId);
                                    _diameterPowerOfHundredFive = GetValueOfVariable(ParamVarId.MHTRPowerMntrvVarId);
                                }
                                else if (_diameterHundredFiveFlam)
                                {
                                    _device.SetValue(new Dictionary<int, object>
                        {
                            { 10266, _diameterLiquidPixelOfHundredFive },
                            { 10267, _diameterPowerOfHundredFive }
                        });
                                    _diameterHundredFiveFlam = false;
                                }
                                break;
                            }
                        case 8:
                        case 10:
                            break;
                    }
                    break;
                case 8016:
                    if (_device.ModeId == 7)
                    {
                        _brightnesslLst.Add(DataConvert.ToFloat(e.Value));
                        _device.SetValue(10254, MathHelper.Average(_brightnesslLst));
                    }
                    break;
                case 4072:
                    if (_device.ModeId == 7)
                    {
                        _liquidPixelLst.Add(DataConvert.ToFloat(e.Value));
                        _device.SetValue(10255, MathHelper.Average(_liquidPixelLst));
                    }
                    break;
                case 3283:
                    if (_device.ModeId == 5 && DataConvert.ToFloat(e.Value) > _liquidMaxTemp)
                    {
                        _liquidMaxTemp = DataConvert.ToFloat(e.Value);
                        _device.SetValue(10251, _liquidMaxTemp);
                    }
                    break;
                case 1271:
                    if (_device.ModeId == 9 && DataConvert.ToFloat(e.Value) < 60f)
                    {
                        float valueOfVariable2 = GetValueOfVariable(ParamVarId.CrystalsLengthVarid);
                        _crownLengthOfSixty = valueOfVariable2;
                        _device.SetValue(10261, _crownLengthOfSixty);
                    }
                    break;
                case 1250:
                    switch (_device.ModeId)
                    {
                        case 7:
                            _brightspeedLst.Add(GetValueOfVariable(ParamVarId.CrystalsSpeedVarId));
                            break;
                        case 10:
                            if (DataConvert.ToFloat(e.Value) > _shoulderMaxSpeed)
                            {
                                _shoulderMaxSpeed = DataConvert.ToFloat(e.Value);
                                _device.SetValue(10262, _shoulderMaxSpeed);
                            }
                            break;
                        case 11:
                            _diamaterAllSpeedLst.Add(GetValueOfVariable(ParamVarId.CrystalsSpeedVarId));
                            break;
                        case 8:
                        case 9:
                            break;
                    }
                    break;
                case 4737:
                    if (_device.ModeId == 11 && DataConvert.ToBoolean(e.Value))
                    {
                        _diameterBodyBreak = DataConvert.ToBoolean(e.Value);
                        _device.SetValue(10274, GetValueOfVariable(1274));
                        Save(_filePath);
                    }
                    break;
                case 1253:
                    if (_isRecord)
                    {
                        if (_lastBottomHeaterPower != 0f && DataConvert.ToFloat(e.Value) == 0f && string.IsNullOrEmpty(GetValueOfVariableToString(10275)) && string.IsNullOrEmpty(_firstBottomHeaterPower))
                        {
                            _firstBottomHeaterPower = DateTime.Now.ToString();
                            _device.SetValue(10275, _firstBottomHeaterPower);
                        }
                        SavePowerDraft(_filePath);
                        _lastBottomHeaterPower = DataConvert.ToFloat(e.Value);
                    }
                    if (_device.ModeId == 4 && DataConvert.ToFloat(e.Value) > _maximumBottomHeaterPower)
                    {
                        _maximumBottomHeaterPower = DataConvert.ToFloat(e.Value);
                        SaveNewDataBy5(_filePath);
                    }
                    break;
                case 1247:
                    if (_device.ModeId == 4 && DataConvert.ToFloat(e.Value) > _maximumMainHeaterPower)
                    {
                        _maximumMainHeaterPower = DataConvert.ToFloat(e.Value);
                        SaveNewDataBy5(_filePath);
                    }
                    break;
                case 1276:
                    if (_device.ModeId == 4 && DataConvert.ToFloat(e.Value) < _minimumCruciblePosition)
                    {
                        _minimumCruciblePosition = DataConvert.ToFloat(e.Value);
                        SaveNewDataBy5(_filePath);
                    }
                    break;
                case 3933:
                    if (_isRecord)
                    {
                        if (_lastDraftTubeSite != 0f && Math.Abs(DataConvert.ToFloat(e.Value)) <= 3f && string.IsNullOrEmpty(GetValueOfVariableToString(10276)) && string.IsNullOrEmpty(_firstDraftTubeSite0))
                        {
                            _firstDraftTubeSite0 = DateTime.Now.ToString();
                            _device.SetValue(10276, _firstDraftTubeSite0);
                        }
                        if (Math.Abs(DataConvert.ToFloat(e.Value) - 150f) <= 10f && string.IsNullOrEmpty(GetValueOfVariableToString(10277)) && string.IsNullOrEmpty(_firstDraftTubeSite100))
                        {
                            _firstDraftTubeSite100 = DateTime.Now.ToString();
                            _device.SetValue(10277, _firstDraftTubeSite100);
                        }
                        SavePowerDraft(_filePath);
                        _lastDraftTubeSite = DataConvert.ToFloat(e.Value);
                    }
                    break;
                case 5021:
                    if (!DataConvert.ToBoolean(e.Value) && _device.ModeId == 5)
                    {
                        Task.Factory.StartNew(delegate
                        {
                            Thread.Sleep(180000);
                            _brightAvgTemp = GetValueOfVariable(ParamVarId.BrightAvgTemp);
                            _device.SetValue(10278, _brightAvgTemp);
                            SavePowerDraft(_filePath);
                        });
                    }
                    break;
                case 1041:
                    if (_device.ModeId == 1)
                    {
                        TimeSpan timeSpan = new TimeSpan((int)GetValueOfVariable(1043), (int)GetValueOfVariable(1042), (int)GetValueOfVariable(1041));
                        if (timeSpan > _currentVacuumRunTime)
                        {
                            _currentVacuumRunTime = timeSpan;
                            _lastVacuumTime = DateTime.Now.Add(-timeSpan).ToString("yyyy-MM-dd HH:mm:ss");
                            _device.SetValue(10279, _lastVacuumTime);
                            SavePowerDraft(_filePath);
                        }
                    }
                    break;
                case 4141:
                    if (DataConvert.ToBoolean(e.Value))
                    {
                        _fixedCrucibleSuccessCount++;
                        _device.SetValue(10280, _fixedCrucibleSuccessCount);
                        SaveVision(_filePath);
                    }
                    break;
                case 235:
                    if (DataConvert.ToBoolean(e.Value) && GetValueOfVariableToInt(8071) > 0 && GetValueOfVariableToInt(8071) < 11)
                    {
                        _fixedCrucibleFailCount++;
                        if (string.IsNullOrEmpty(_fixedCrucibleFailReason))
                        {
                            _fixedCrucibleFailReason += GetValueOfVariableToString(8071);
                        }
                        else
                        {
                            _fixedCrucibleFailReason = _fixedCrucibleFailReason + "," + GetValueOfVariableToString(8071);
                        }
                        _device.SetValue(10281, _fixedCrucibleFailCount);
                        _device.SetValue(10282, _fixedCrucibleFailReason);
                        SaveVision(_filePath);
                    }
                    break;
                case 8067:
                    if (DataConvert.ToInteger(e.Value) == 1)
                    {
                        _calibration4SuccessCount++;
                    }
                    else if (DataConvert.ToInteger(e.Value) == 2)
                    {
                        _calibration4FailCount++;
                        if (string.IsNullOrEmpty(_calibration4FailReason))
                        {
                            _calibration4FailReason += GetValueOfVariableToString(8074);
                        }
                        else
                        {
                            _calibration4FailReason = _calibration4FailReason + "," + GetValueOfVariableToString(8074);
                        }
                    }
                    _device.SetValue(10283, _calibration4SuccessCount);
                    _device.SetValue(10284, _calibration4FailCount);
                    _device.SetValue(10285, _calibration4FailReason);
                    SaveVision(_filePath);
                    break;
                case 8075:
                    if (DataConvert.ToInteger(e.Value) == 1)
                    {
                        _check1SuccessCount++;
                    }
                    else if (DataConvert.ToInteger(e.Value) == 2)
                    {
                        _check1FailCount++;
                        if (string.IsNullOrEmpty(_check1FailReason))
                        {
                            _check1FailReason += GetValueOfVariableToString(8076);
                        }
                        else
                        {
                            _check1FailReason = _check1FailReason + "," + GetValueOfVariableToString(8076);
                        }
                    }
                    _device.SetValue(10286, _check1SuccessCount);
                    _device.SetValue(10287, _check1FailCount);
                    _device.SetValue(10288, _check1FailReason);
                    SaveVision(_filePath);
                    break;
                case 1344:
                    if (DataConvert.ToFloat(e.Value) != _liquidTempFront && _liquidTempFront != 0f && _device.ModeId == 10)
                    {
                        if (string.IsNullOrEmpty(_liquidTempFrontCheck) || string.IsNullOrEmpty(_liquidTempBehindCheck))
                        {
                            _liquidTempFrontCheck += _liquidTempFront;
                            _liquidTempBehindCheck += DataConvert.ToFloat(e.Value);
                        }
                        else
                        {
                            _liquidTempFrontCheck = _liquidTempFrontCheck + "," + _liquidTempFront;
                            _liquidTempBehindCheck = _liquidTempBehindCheck + "," + DataConvert.ToFloat(e.Value);
                        }
                        _device.SetValue(10289, _liquidTempFrontCheck);
                        _device.SetValue(10290, _liquidTempBehindCheck);
                        _liquidTempFront = DataConvert.ToFloat(e.Value);
                        SaveVision(_filePath);
                    }
                    break;
            }
        }

        private void SubModeChanged(object sender, ModeChangedEventArgs e)
        {
            int modeId4647 = e.ModeId;
            switch (e.OldModeId)
            {
                case 11:
                    Task.Factory.StartNew(delegate
                    {
                        List<ParamConfigGroupHeaderEntity> list = _allParamConfigList.FindAll((ParamConfigGroupHeaderEntity t) => t.RecordType == 10 && t.DataVarId > 0);
                        for (int i = 0; i < list.Count; i++)
                        {
                            if (list[i].DataType == 13)
                            {
                                list[i].DataObj = GetValueOfVariable(list[i].DataVarId);
                            }
                            else if (list[i].DataType == 18)
                            {
                                list[i].DataObj = GetValueOfVariableToString(list[i].DataVarId);
                            }
                            else if (list[i].DataType == 16)
                            {
                                list[i].DataObj = GetValueOfVariableToString(list[i].DataVarId);
                            }
                            else if (list[i].DataType == 9)
                            {
                                list[i].DataObj = GetValueOfVariableToInt(list[i].DataVarId);
                            }
                        }
                        InsertDiameterEndDataCustom(_device.Id, _device.LotNo, DateTime.Now, GlobalVariable.DiameterToBrokenLst.Contains(modeId4647), modeId4647, _diameterBodyBreak, list);
                        _diamaterspeedLst.Clear();
                        _diamaterSpeedLst100 = 0f;
                        _diamaterAllSpeedLst.Clear();
                        _diameterBodyBreak = false;
                        lengthOfAllMode = 0f;
                        _diameterLiquidPixelOfHundredFive = 0f;
                        _diameterHundredFiveFlam = true;
                        _diameterPowerOfHundredFive = 0f;
                    });
                    break;
                case 1:
                    Task.Factory.StartNew(delegate
                    {
                        _mainLowPressure = GetValueOfVariable(ParamVarId.MainRoomLowPressure);
                        _device.SetValue(new Dictionary<int, object> { { 10295, _mainLowPressure } });
                        SaveNewDataBy5(_filePath);
                    });
                    break;
                case 2:
                    Task.Factory.StartNew(delegate
                    {
                        if (!string.IsNullOrEmpty(_startLeakageTime))
                        {
                            double totalHours = (DateTime.Now - DataConvert.ToDateTime(_startLeakageTime)).TotalHours;
                            float num = GetValueOfVariable(ParamVarId.MainRoomLowPressure) - _startLeakage;
                            if (totalHours != 0.0)
                            {
                                _leakageRate = num / (float)totalHours;
                            }
                            else
                            {
                                _leakageRate = 0f;
                            }
                            _device.SetValue(new Dictionary<int, object> { { 10296, _leakageRate } });
                            SaveNewDataBy5(_filePath);
                        }
                    });
                    break;
                case 4:
                    Task.Factory.StartNew(delegate
                    {
                        _device.SetValue(new Dictionary<int, object>
                    {
                        { 10297, _meltStartTime },
                        { 10298, _minimumCruciblePosition },
                        { 10299, _maximumMainHeaterPower },
                        { 10250, _maximumBottomHeaterPower }
                    });
                    });
                    break;
                case 18:
                    Task.Factory.StartNew(delegate
                    {
                        _volatilizationEndTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        SaveNewDataBy5(_filePath);
                        _device.SetValue(new Dictionary<int, object>
                    {
                        { 10249, _volatilizationStartTime },
                        { 10248, _volatilizationEndTime }
                    });
                    });
                    break;
            }
            switch (modeId4647)
            {
                case 1:
                    Task.Factory.StartNew(delegate
                    {
                        _mainLowPressure = 0f;
                        _device.SetValue(new Dictionary<int, object> { { 10295, _mainLowPressure } });
                        SaveNewDataBy5(_filePath);
                    });
                    break;
                case 2:
                    Task.Factory.StartNew(delegate
                    {
                        _startLeakageTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        _startLeakage = GetValueOfVariable(ParamVarId.MainRoomLowPressure);
                        _leakageRate = 0f;
                        SaveNewDataBy5(_filePath);
                    });
                    break;
                case 4:
                    Task.Factory.StartNew(delegate
                    {
                        _meltStartTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        _maximumMainHeaterPower = GetValueOfVariable(ParamVarId.MHTRPowerMntrvVarId);
                        _maximumBottomHeaterPower = GetValueOfVariable(ParamVarId.BottomHeaterPower);
                        _minimumCruciblePosition = GetValueOfVariable(ParamVarId.CrucPositionVarId);
                        SaveNewDataBy5(_filePath);
                    });
                    break;
                case 18:
                    Task.Factory.StartNew(delegate
                    {
                        _volatilizationStartTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        SaveNewDataBy5(_filePath);
                    });
                    break;
            }
        }

        private void ModeChanged(object sender, ModeChangedEventArgs e)
        {
            Console.WriteLine("ModeChanged to : " + e.ModeId);
            int modeId = e.ModeId;
            _lengthCount = 0;
            switch (e.OldModeId)
            {
                case 5:
                    Task.Factory.StartNew(delegate
                    {
                        List<ParamConfigGroupHeaderEntity> list2 = _allParamConfigList.FindAll((ParamConfigGroupHeaderEntity t) => t.RecordType == 2 && t.DataVarId > 0);
                        for (int n = 0; n < list2.Count; n++)
                        {
                            if (list2[n].DataType == 13)
                            {
                                list2[n].DataObj = GetValueOfVariable(list2[n].DataVarId);
                            }
                            else if (list2[n].DataType == 18)
                            {
                                list2[n].DataObj = GetValueOfVariableToString(list2[n].DataVarId);
                            }
                            else if (list2[n].DataType == 16)
                            {
                                list2[n].DataObj = GetValueOfVariableToString(list2[n].DataVarId);
                            }
                            else if (list2[n].DataType == 9)
                            {
                                list2[n].DataObj = GetValueOfVariableToInt(list2[n].DataVarId);
                            }
                        }
                        if (modeId != 7)
                        {
                            InsertWeldEndDataCustom(_device.Id, _device.LotNo, DateTime.Now, modeId != 7 && modeId != 8, list2);
                            _liquidMaxTemp = 0f;
                            _device.SetValue(10251, 0);
                        }
                    });
                    break;
                case 7:
                    Task.Factory.StartNew(delegate
                    {
                        List<ParamConfigGroupHeaderEntity> list3 = _allParamConfigList.FindAll((ParamConfigGroupHeaderEntity t) => t.RecordType == 4 && t.DataVarId > 0);
                        for (int num = 0; num < list3.Count; num++)
                        {
                            if (list3[num].DataType == 13)
                            {
                                list3[num].DataObj = GetValueOfVariable(list3[num].DataVarId);
                            }
                            else if (list3[num].DataType == 18)
                            {
                                list3[num].DataObj = GetValueOfVariableToString(list3[num].DataVarId);
                            }
                            else if (list3[num].DataType == 16)
                            {
                                list3[num].DataObj = GetValueOfVariableToString(list3[num].DataVarId);
                            }
                            else if (list3[num].DataType == 9)
                            {
                                list3[num].DataObj = GetValueOfVariableToInt(list3[num].DataVarId);
                            }
                        }
                        if (modeId != 9)
                        {
                            InsertNeckEndDataCustom(_device.Id, _device.LotNo, DateTime.Now, modeId != 9, modeId == 8, list3);
                            _brightspeedLst.Clear();
                            _liquidPixelLst.Clear();
                            _brightnesslLst.Clear();
                            lengthOfAllMode = 0f;
                            _check1FailCount = 0;
                            _check1SuccessCount = 0;
                            _check1FailReason = "";
                            _device.SetValue(new Dictionary<int, object>
                        {
                            { 10286, 0 },
                            { 10287, 0 },
                            { 10288, "" }
                        });
                        }
                    });
                    break;
                case 9:
                    Task.Factory.StartNew(delegate
                    {
                        List<ParamConfigGroupHeaderEntity> list4 = _allParamConfigList.FindAll((ParamConfigGroupHeaderEntity t) => t.RecordType == 6 && t.DataVarId > 0);
                        for (int num2 = 0; num2 < list4.Count; num2++)
                        {
                            if (list4[num2].DataType == 13)
                            {
                                list4[num2].DataObj = GetValueOfVariable(list4[num2].DataVarId);
                            }
                            else if (list4[num2].DataType == 18)
                            {
                                list4[num2].DataObj = GetValueOfVariableToString(list4[num2].DataVarId);
                            }
                            else if (list4[num2].DataType == 16)
                            {
                                list4[num2].DataObj = GetValueOfVariableToString(list4[num2].DataVarId);
                            }
                            else if (list4[num2].DataType == 9)
                            {
                                list4[num2].DataObj = GetValueOfVariableToInt(list4[num2].DataVarId);
                            }
                        }
                        if (modeId != 10)
                        {
                            InsertCrownEndDataCustom(_device.Id, _device.LotNo, DateTime.Now, modeId != 10, list4);
                            _crownLengthOfSixty = 0f;
                            _crownDiameterOfSixty = 0f;
                            _smallCorner = 0.0;
                            _bigCorner = 0.0;
                            lengthOfAllMode = 0f;
                        }
                    });
                    break;
                case 10:
                    Task.Factory.StartNew(delegate
                    {
                        List<ParamConfigGroupHeaderEntity> list5 = _allParamConfigList.FindAll((ParamConfigGroupHeaderEntity t) => t.RecordType == 8 && t.DataVarId > 0);
                        for (int num3 = 0; num3 < list5.Count; num3++)
                        {
                            if (list5[num3].DataType == 13)
                            {
                                list5[num3].DataObj = GetValueOfVariable(list5[num3].DataVarId);
                            }
                            else if (list5[num3].DataType == 18)
                            {
                                list5[num3].DataObj = GetValueOfVariableToString(list5[num3].DataVarId);
                            }
                            else if (list5[num3].DataType == 16)
                            {
                                list5[num3].DataObj = GetValueOfVariableToString(list5[num3].DataVarId);
                            }
                            else if (list5[num3].DataType == 9)
                            {
                                list5[num3].DataObj = GetValueOfVariableToInt(list5[num3].DataVarId);
                            }
                        }
                        if (modeId != 11)
                        {
                            InsertShoulderEndDataCustom(_device.Id, _device.LotNo, DateTime.Now, modeId != 11, list5);
                            _shoulderMaxSpeed = 0f;
                            _liquidTempFront = 0f;
                            _liquidTempFrontCheck = "";
                            _liquidTempBehindCheck = "";
                            _device.SetValue(new Dictionary<int, object>
                        {
                            { 10289, "" },
                            { 10290, "" }
                        });
                        }
                    });
                    break;
                case 25:
                    Task.Factory.StartNew(delegate
                    {
                        _endPutWeight = GetValueOfVariable(ParamVarId.MaterialWeightVarId);
                        _device.SetValue(10272, _endPutWeight);
                        Save(_filePath);
                        SavePowerDraft(_filePath);
                    });
                    break;
            }
            switch (modeId)
            {
                case 5:
                    Task.Factory.StartNew(delegate
                    {
                        List<ParamConfigGroupHeaderEntity> list = _allParamConfigList.FindAll((ParamConfigGroupHeaderEntity t) => t.RecordType == 1 && t.DataVarId > 0);
                        for (int m = 0; m < list.Count; m++)
                        {
                            if (list[m].DataType == 13)
                            {
                                list[m].DataObj = GetValueOfVariable(list[m].DataVarId);
                            }
                            else if (list[m].DataType == 18)
                            {
                                list[m].DataObj = GetValueOfVariableToString(list[m].DataVarId);
                            }
                            else if (list[m].DataType == 16)
                            {
                                list[m].DataObj = GetValueOfVariableToString(list[m].DataVarId);
                            }
                            else if (list[m].DataType == 9)
                            {
                                list[m].DataObj = GetValueOfVariableToInt(list[m].DataVarId);
                            }
                        }
                        if (!string.IsNullOrEmpty(_device.LotNo))
                        {
                            InsertWeldStartDataCustom(_device.Id, _device.LotNo, _device.RecipeName, DateTime.Now, list);
                            Console.WriteLine("InsertWeldStartDataCustom:" + _device.LotNo + "," + _device.RecipeName);
                            _vacuumFlam = 0;
                            _firstVacuumTime = "";
                            _firstFeedTime = "";
                            _firstFeedWeight = 0f;
                            _endPutTime = "";
                            _endPutWeight = 0f;
                            _feedPutCount = 0;
                            _liquidMaxTemp = 0f;
                            _isRecord = false;
                            _firstBottomHeaterPower = "";
                            _lastBottomHeaterPower = 0f;
                            _firstDraftTubeSite0 = "";
                            _firstDraftTubeSite100 = "";
                            _lastDraftTubeSite = 0f;
                            _brightAvgTemp = 0f;
                            _currentVacuumRunTime = new TimeSpan(0, 0, 0);
                            _lastVacuumTime = "";
                            _device.SetValue(new Dictionary<int, object>
                        {
                            { 10251, 0 },
                            { 10268, "" },
                            { 10269, "" },
                            { 10270, 0 },
                            { 10271, "" },
                            { 10272, 0 },
                            { 10273, 0 },
                            { 10275, "" },
                            { 10276, "" },
                            { 10277, "" },
                            { 10278, 0 },
                            { 10279, "" }
                        });
                            Save(_filePath);
                            SavePowerDraft(_filePath);
                        }
                    });
                    break;
                case 7:
                    {
                        _device.SetValue(10252, "0,0");
                        List<ParamConfigGroupHeaderEntity> configList12 = new List<ParamConfigGroupHeaderEntity>();
                        if (e.OldModeId == 5)
                        {
                            configList12 = _allParamConfigList.FindAll((ParamConfigGroupHeaderEntity t) => (t.RecordType == 3 || t.RecordType == 2) && t.DataVarId > 0);
                        }
                        else
                        {
                            configList12 = _allParamConfigList.FindAll((ParamConfigGroupHeaderEntity t) => t.RecordType == 3 && t.DataVarId > 0);
                        }
                        for (int j = 0; j < configList12.Count; j++)
                        {
                            if (configList12[j].DataType == 13)
                            {
                                configList12[j].DataObj = GetValueOfVariable(configList12[j].DataVarId);
                            }
                            else if (configList12[j].DataType == 18)
                            {
                                configList12[j].DataObj = GetValueOfVariableToString(configList12[j].DataVarId);
                            }
                            else if (configList12[j].DataType == 16)
                            {
                                configList12[j].DataObj = GetValueOfVariableToString(configList12[j].DataVarId);
                            }
                            else if (configList12[j].DataType == 9)
                            {
                                configList12[j].DataObj = GetValueOfVariableToInt(configList12[j].DataVarId);
                            }
                        }
                        if (e.OldModeId == 5)
                        {
                            Task.Factory.StartNew(delegate
                            {
                                InsertWeldEndNeckStartDataCustom(_device.Id, _device.LotNo, DateTime.Now, modeId != 7 && modeId != 8, configList12);
                            });
                        }
                        else
                        {
                            Task.Factory.StartNew(delegate
                            {
                                InsertNeckStartDataCustom(_device.Id, _device.LotNo, DateTime.Now, configList12);
                            });
                        }
                        _liquidMaxTemp = 0f;
                        _device.SetValue(10251, 0);
                        _brightnesslLst.Clear();
                        _liquidPixelLst.Clear();
                        _brightspeedLst.Clear();
                        lengthOfAllMode = 0f;
                        _device.SetValue(new Dictionary<int, object>
                {
                    { 10253, 0 },
                    { 10254, 0 },
                    { 10255, 0 }
                });
                        _fixedCrucibleSuccessCount = 0;
                        _fixedCrucibleFailCount = 0;
                        _fixedCrucibleFailReason = "";
                        _calibration4SuccessCount = 0;
                        _calibration4FailCount = 0;
                        _calibration4FailReason = "";
                        _device.SetValue(new Dictionary<int, object>
                {
                    { 10280, 0 },
                    { 10281, 0 },
                    { 10282, "" },
                    { 10283, 0 },
                    { 10284, 0 },
                    { 10285, "" }
                });
                        break;
                    }
                case 9:
                    {
                        _device.SetValue(10256, GetValueOfVariableToString(8035) + "," + GetValueOfVariableToString(8032));
                        List<ParamConfigGroupHeaderEntity> configList13 = new List<ParamConfigGroupHeaderEntity>();
                        if (e.OldModeId == 7)
                        {
                            configList13 = _allParamConfigList.FindAll((ParamConfigGroupHeaderEntity t) => (t.RecordType == 5 || t.RecordType == 4) && t.DataVarId > 0);
                        }
                        else
                        {
                            configList13 = _allParamConfigList.FindAll((ParamConfigGroupHeaderEntity t) => t.RecordType == 5 && t.DataVarId > 0);
                        }
                        for (int l = 0; l < configList13.Count; l++)
                        {
                            if (configList13[l].DataType == 13)
                            {
                                configList13[l].DataObj = GetValueOfVariable(configList13[l].DataVarId);
                            }
                            else if (configList13[l].DataType == 18)
                            {
                                configList13[l].DataObj = GetValueOfVariableToString(configList13[l].DataVarId);
                            }
                            else if (configList13[l].DataType == 16)
                            {
                                configList13[l].DataObj = GetValueOfVariableToString(configList13[l].DataVarId);
                            }
                            else if (configList13[l].DataType == 9)
                            {
                                configList13[l].DataObj = GetValueOfVariableToInt(configList13[l].DataVarId);
                            }
                        }
                        if (e.OldModeId == 7)
                        {
                            Task.Factory.StartNew(delegate
                            {
                                InsertNeckEndCrownStartDataCustom(_device.Id, _device.LotNo, DateTime.Now, modeId != 9, modeId == 8, configList13);
                            });
                            _check1FailCount = 0;
                            _check1SuccessCount = 0;
                            _check1FailReason = "";
                            _device.SetValue(new Dictionary<int, object>
                    {
                        { 10286, 0 },
                        { 10287, 0 },
                        { 10288, "" }
                    });
                        }
                        else
                        {
                            Task.Factory.StartNew(delegate
                            {
                                InsertCrownStartDataCustom(_device.Id, _device.LotNo, DateTime.Now, configList13);
                            });
                        }
                        _brightnesslLst.Clear();
                        _liquidPixelLst.Clear();
                        _brightspeedLst.Clear();
                        lengthOfAllMode = 0f;
                        _device.SetValue(new Dictionary<int, object>
                {
                    { 10253, 0 },
                    { 10254, 0 },
                    { 10255, 0 }
                });
                        _crownLengthOfSixty = 0f;
                        _crownDiameterOfSixty = 0f;
                        _smallCorner = 0.0;
                        _bigCorner = 0.0;
                        lengthOfAllMode = 0f;
                        _takeLowCurrent = false;
                        _crownCycle10msLowCurrent = 0f;
                        _device.SetValue(new Dictionary<int, object>
                {
                    { 10257, 0 },
                    { 10258, 0 },
                    { 10259, 0 },
                    { 10260, 0 },
                    { 10261, 0 },
                    { 10292, 0 }
                });
                        break;
                    }
                case 10:
                    {
                        List<ParamConfigGroupHeaderEntity> configList10 = new List<ParamConfigGroupHeaderEntity>();
                        if (e.OldModeId == 9)
                        {
                            configList10 = _allParamConfigList.FindAll((ParamConfigGroupHeaderEntity t) => (t.RecordType == 7 || t.RecordType == 6) && t.DataVarId > 0);
                        }
                        else
                        {
                            configList10 = _allParamConfigList.FindAll((ParamConfigGroupHeaderEntity t) => t.RecordType == 7 && t.DataVarId > 0);
                        }
                        for (int k = 0; k < configList10.Count; k++)
                        {
                            if (configList10[k].DataType == 13)
                            {
                                configList10[k].DataObj = GetValueOfVariable(configList10[k].DataVarId);
                            }
                            else if (configList10[k].DataType == 18)
                            {
                                configList10[k].DataObj = GetValueOfVariableToString(configList10[k].DataVarId);
                            }
                            else if (configList10[k].DataType == 16)
                            {
                                configList10[k].DataObj = GetValueOfVariableToString(configList10[k].DataVarId);
                            }
                            else if (configList10[k].DataType == 9)
                            {
                                configList10[k].DataObj = GetValueOfVariableToInt(configList10[k].DataVarId);
                            }
                        }
                        if (e.OldModeId == 9)
                        {
                            Task.Factory.StartNew(delegate
                            {
                                InsertCrownEndShoulderStartDataCustom(_device.Id, _device.LotNo, DateTime.Now, modeId != 10, configList10);
                            });
                        }
                        else
                        {
                            Task.Factory.StartNew(delegate
                            {
                                InsertShoulderStartDataCustom(_device.Id, _device.LotNo, DateTime.Now, configList10);
                            });
                        }
                        _crownLengthOfSixty = 0f;
                        _crownDiameterOfSixty = 0f;
                        _smallCorner = 0.0;
                        _bigCorner = 0.0;
                        lengthOfAllMode = 0f;
                        _device.SetValue(new Dictionary<int, object>
                {
                    { 10257, 0 },
                    { 10258, 0 },
                    { 10259, 0 },
                    { 10260, 0 },
                    { 10261, 0 }
                });
                        _shoulderMaxSpeed = 0f;
                        _device.SetValue(10262, 0);
                        break;
                    }
                case 11:
                    {
                        _device.SetValue(10263, "0,0");
                        float power = GetValueOfVariable(ParamVarId.MHTRPowerMntrvVarId);
                        List<ParamConfigGroupHeaderEntity> configList11 = new List<ParamConfigGroupHeaderEntity>();
                        if (e.OldModeId == 10)
                        {
                            configList11 = _allParamConfigList.FindAll((ParamConfigGroupHeaderEntity t) => (t.RecordType == 9 || t.RecordType == 8) && t.DataVarId > 0);
                        }
                        else
                        {
                            configList11 = _allParamConfigList.FindAll((ParamConfigGroupHeaderEntity t) => t.RecordType == 9 && t.DataVarId > 0);
                        }
                        for (int i = 0; i < configList11.Count; i++)
                        {
                            if (configList11[i].DataType == 13)
                            {
                                configList11[i].DataObj = GetValueOfVariable(configList11[i].DataVarId);
                            }
                            else if (configList11[i].DataType == 18)
                            {
                                configList11[i].DataObj = GetValueOfVariableToString(configList11[i].DataVarId);
                            }
                            else if (configList11[i].DataType == 16)
                            {
                                configList11[i].DataObj = GetValueOfVariableToString(configList11[i].DataVarId);
                            }
                            else if (configList11[i].DataType == 9)
                            {
                                configList11[i].DataObj = GetValueOfVariableToInt(configList11[i].DataVarId);
                            }
                        }
                        if (e.OldModeId == 10)
                        {
                            Task.Factory.StartNew(delegate
                            {
                                InsertShoulderEndDiameterStartDataCustom(_device.Id, _device.LotNo, DateTime.Now, modeId != 11, power, configList11);
                            });
                            _liquidTempFront = 0f;
                            _liquidTempFrontCheck = "";
                            _liquidTempBehindCheck = "";
                            _device.SetValue(new Dictionary<int, object>
                    {
                        { 10289, "" },
                        { 10290, "" }
                    });
                        }
                        else
                        {
                            Task.Factory.StartNew(delegate
                            {
                                InsertDiameterStartDataCustom(_device.Id, _device.LotNo, DateTime.Now, power, configList11);
                            });
                        }
                        _shoulderMaxSpeed = 0f;
                        _device.SetValue(10262, 0);
                        _diamaterspeedLst.Clear();
                        _diamaterSpeedLst100 = 0f;
                        _diamaterAllSpeedLst.Clear();
                        _diameterBodyBreak = false;
                        lengthOfAllMode = 0f;
                        _diameterLiquidPixelOfHundredFive = 0f;
                        _diameterHundredFiveFlam = true;
                        _diameterPowerOfHundredFive = 0f;
                        _takeThrottleValve = false;
                        _diameter600ThrottleValve = 0f;
                        _takeUpperCurren = false;
                        _diameter300rUpperCurren = 0f;
                        _takePower = false;
                        _diameter5rPower = 0f;
                        _device.SetValue(new Dictionary<int, object>
                {
                    { 10264, 0 },
                    { 10265, 0 },
                    { 10266, 0 },
                    { 10267, 0 },
                    { 10274, 0 },
                    { 10291, 0 },
                    { 10293, 0 },
                    { 10294, 0 }
                });
                        Save(_filePath);
                        break;
                    }
                case 26:
                    Task.Factory.StartNew(delegate
                    {
                        if (_feedPutCount == 0)
                        {
                            _firstFeedTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            _firstFeedWeight = GetValueOfVariable(ParamVarId.MaterialWeightVarId);
                            _device.SetValue(new Dictionary<int, object>
                        {
                            { 10269, _firstFeedTime },
                            { 10270, _firstFeedWeight }
                        });
                        }
                        _feedPutCount++;
                        _device.SetValue(10273, _feedPutCount);
                        Save(_filePath);
                        UpdateStateDataCustom(_device.Id, _device.LotNo, true, 1, DateTime.Now, "");
                        Console.WriteLine(string.Format("26:{0}:{1}:{2}", _feedPutCount, _firstFeedTime, _firstFeedWeight));
                    });
                    break;
                case 25:
                    Task.Factory.StartNew(delegate
                    {
                        _endPutTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        _device.SetValue(10271, _endPutTime);
                        _isRecord = true;
                        _firstBottomHeaterPower = "";
                        _lastBottomHeaterPower = 0f;
                        _firstDraftTubeSite0 = "";
                        _firstDraftTubeSite100 = "";
                        _lastDraftTubeSite = 0f;
                        _device.SetValue(new Dictionary<int, object>
                    {
                        { 10275, "" },
                        { 10276, "" },
                        { 10277, "" }
                    });
                        Save(_filePath);
                        SavePowerDraft(_filePath);
                    });
                    break;
                case 1:
                    Task.Factory.StartNew(delegate
                    {
                        if (_vacuumFlam == 0)
                        {
                            _firstVacuumTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            _device.SetValue(10268, _firstVacuumTime);
                        }
                        _vacuumFlam++;
                        _currentVacuumRunTime = new TimeSpan(0, 0, 0);
                        _mainLowPressure = 0f;
                        _device.SetValue(new Dictionary<int, object> { { 10295, _mainLowPressure } });
                        Save(_filePath);
                    });
                    break;
                case 13:
                    {
                        string runTime = GetValueOfVariable(1038) + ":" + GetValueOfVariable(1037) + ":" + GetValueOfVariable(1036);
                        TimeSpan runT = new TimeSpan((int)GetValueOfVariable(1038), (int)GetValueOfVariable(1037), (int)GetValueOfVariable(1036));
                        Task.Factory.StartNew(delegate
                        {
                            UpdateStateDataCustom(_device.Id, _device.LotNo, true, 2, DateTime.Now, runTime);
                            UpdateLotNoState(_device.Id, _device.LotNo, DateTime.Now, runT.TotalHours);
                        });
                        break;
                    }
            }
        }

        private void Save(string filepath)
        {
            IniHelper.Write("Device" + _device.Id, "VacuumTime", _firstVacuumTime, filepath);
            IniHelper.Write("Device" + _device.Id, "VacuumFlam", _vacuumFlam.ToString(), filepath);
            IniHelper.Write("Device" + _device.Id, "FeedTime", _firstFeedTime, filepath);
            IniHelper.Write("Device" + _device.Id, "FeedWeight", _firstFeedWeight.ToString(), filepath);
            IniHelper.Write("Device" + _device.Id, "PutTime", _endPutTime, filepath);
            IniHelper.Write("Device" + _device.Id, "PutWeight", _endPutWeight.ToString(), filepath);
            IniHelper.Write("Device" + _device.Id, "FeedPutCount", _feedPutCount.ToString(), filepath);
            IniHelper.Write("Device" + _device.Id, "DiameterBodyBreak", _diameterBodyBreak, filepath);
            IniHelper.Write("Device" + _device.Id, "DiameterBodyBreakLength", GetValueOfVariable(10274).ToString(), filepath);
            _device.SetCache("VacuumTime", _firstVacuumTime);
            _device.SetCache("VacuumFlam", _vacuumFlam);
            _device.SetCache("FeedTime", _firstFeedTime);
            _device.SetCache("FeedWeight", _firstFeedWeight);
            _device.SetCache("PutTime", _endPutTime);
            _device.SetCache("PutWeight", _endPutWeight);
            _device.SetCache("FeedPutCount", _feedPutCount);
            _device.SetCache("DiameterBodyBreak", _diameterBodyBreak);
            _device.SetCache("DiameterBodyBreakLength", GetValueOfVariable(10274));
        }

        private void SavePowerDraft(string filepath)
        {
            IniHelper.Write("Device" + _device.Id, "BottomHeaterPower", _firstBottomHeaterPower, filepath);
            IniHelper.Write("Device" + _device.Id, "DraftTubeSite0", _firstDraftTubeSite0, filepath);
            IniHelper.Write("Device" + _device.Id, "DraftTubeSite100", _firstDraftTubeSite100, filepath);
            IniHelper.Write("Device" + _device.Id, "BrightAvgTemp", _brightAvgTemp, filepath);
            IniHelper.Write("Device" + _device.Id, "IsRecord", _isRecord, filepath);
            IniHelper.Write("Device" + _device.Id, "VacuumRunTime", _currentVacuumRunTime, filepath);
            IniHelper.Write("Device" + _device.Id, "LastVacuumTime", _lastVacuumTime, filepath);
            IniHelper.Write("Device" + _device.Id, "Diameter600ThrottleValve", _diameter600ThrottleValve, filepath);
            IniHelper.Write("Device" + _device.Id, "TakeThrottleValve", _takeThrottleValve, filepath);
            IniHelper.Write("Device" + _device.Id, "Diameter300rUpperCurren", _diameter300rUpperCurren, filepath);
            IniHelper.Write("Device" + _device.Id, "TakeUpperCurren", _takeUpperCurren, filepath);
            IniHelper.Write("Device" + _device.Id, "Diameter5rPower", _diameter5rPower, filepath);
            IniHelper.Write("Device" + _device.Id, "TakePower", _takePower, filepath);
            IniHelper.Write("Device" + _device.Id, "CrownCycle10msLowCurrent", _crownCycle10msLowCurrent, filepath);
            IniHelper.Write("Device" + _device.Id, "TakeLowCurrent", _takeLowCurrent, filepath);
            _device.SetCache("BottomHeaterPower", _firstBottomHeaterPower);
            _device.SetCache("DraftTubeSite0", _firstDraftTubeSite0);
            _device.SetCache("DraftTubeSite100", _firstDraftTubeSite100);
            _device.SetCache("BrightAvgTemp", _brightAvgTemp);
            _device.SetCache("IsRecord", _isRecord);
            _device.SetCache("VacuumRunTime", _currentVacuumRunTime.ToString());
            _device.SetCache("LastVacuumTime", _lastVacuumTime);
            _device.SetCache("Diameter600ThrottleValve", _diameter600ThrottleValve);
            _device.SetCache("TakeThrottleValve", _takeThrottleValve);
            _device.SetCache("Diameter300rUpperCurren", _diameter300rUpperCurren);
            _device.SetCache("TakeUpperCurren", _takeUpperCurren);
            _device.SetCache("Diameter5rPower", _diameter5rPower);
            _device.SetCache("TakePower", _takePower);
            _device.SetCache("CrownCycle10msLowCurrent", _crownCycle10msLowCurrent);
            _device.SetCache("TakeLowCurrent", _takeLowCurrent);
        }

        private void SaveVision(string filepath)
        {
            IniHelper.Write("Device" + _device.Id, "FixedCrucibleSuccessCount", _fixedCrucibleSuccessCount, filepath);
            IniHelper.Write("Device" + _device.Id, "FixedCrucibleFailCount", _fixedCrucibleFailCount, filepath);
            IniHelper.Write("Device" + _device.Id, "FixedCrucibleFailReason", _fixedCrucibleFailReason, filepath);
            IniHelper.Write("Device" + _device.Id, "Calibration4SuccessCount", _calibration4SuccessCount, filepath);
            IniHelper.Write("Device" + _device.Id, "Calibration4FailCount", _calibration4FailCount, filepath);
            IniHelper.Write("Device" + _device.Id, "Calibration4FailReason", _calibration4FailReason, filepath);
            IniHelper.Write("Device" + _device.Id, "Check1SuccessCount", _check1SuccessCount, filepath);
            IniHelper.Write("Device" + _device.Id, "Check1FailCount", _check1FailCount, filepath);
            IniHelper.Write("Device" + _device.Id, "Check1FailReason", _check1FailReason, filepath);
            IniHelper.Write("Device" + _device.Id, "LiquidTempFrontCheck", _liquidTempFrontCheck, filepath);
            IniHelper.Write("Device" + _device.Id, "LiquidTempBehindCheck", _liquidTempBehindCheck, filepath);
            IniHelper.Write("Device" + _device.Id, "LiquidTempFront", _liquidTempFront, filepath);
            _device.SetCache("FixedCrucibleSuccessCount", _fixedCrucibleSuccessCount);
            _device.SetCache("FixedCrucibleFailCount", _fixedCrucibleFailCount);
            _device.SetCache("FixedCrucibleFailReason", _fixedCrucibleFailReason);
            _device.SetCache("Calibration4SuccessCount", _calibration4SuccessCount);
            _device.SetCache("Calibration4FailCount", _calibration4FailCount);
            _device.SetCache("Calibration4FailReason", _calibration4FailReason);
            _device.SetCache("Check1SuccessCount", _check1SuccessCount);
            _device.SetCache("Check1FailCount", _check1FailCount);
            _device.SetCache("Check1FailReason", _check1FailReason);
            _device.SetCache("LiquidTempFrontCheck", _liquidTempFrontCheck);
            _device.SetCache("LiquidTempBehindCheck", _liquidTempBehindCheck);
            _device.SetCache("LiquidTempFront", _liquidTempFront);
        }

        private void SaveNewDataBy5(string filepath)
        {
            IniHelper.Write("Device" + _device.Id, "MainLowPressure", _mainLowPressure, filepath);
            IniHelper.Write("Device" + _device.Id, "StartLeakage", _startLeakage, filepath);
            IniHelper.Write("Device" + _device.Id, "StartLeakageTime", _startLeakageTime, filepath);
            IniHelper.Write("Device" + _device.Id, "LeakageRate", _leakageRate, filepath);
            IniHelper.Write("Device" + _device.Id, "MeltStartTime", _meltStartTime, filepath);
            IniHelper.Write("Device" + _device.Id, "MinimumCruciblePosition", _minimumCruciblePosition, filepath);
            IniHelper.Write("Device" + _device.Id, "MaximumMainHeaterPower", _maximumMainHeaterPower, filepath);
            IniHelper.Write("Device" + _device.Id, "MaximumBottomHeaterPower", _maximumBottomHeaterPower, filepath);
            IniHelper.Write("Device" + _device.Id, "VolatilizationStartTime", _volatilizationStartTime, filepath);
            IniHelper.Write("Device" + _device.Id, "VolatilizationEndTime", _volatilizationEndTime, filepath);
            _device.SetCache("MainLowPressure", _mainLowPressure);
            _device.SetCache("StartLeakage", _startLeakage);
            _device.SetCache("StartLeakageTime", _startLeakageTime);
            _device.SetCache("LeakageRate", _leakageRate);
            _device.SetCache("MeltStartTime", _meltStartTime);
            _device.SetCache("MinimumCruciblePosition", _minimumCruciblePosition);
            _device.SetCache("MaximumMainHeaterPower", _maximumMainHeaterPower);
            _device.SetCache("MaximumBottomHeaterPower", _maximumBottomHeaterPower);
            _device.SetCache("VolatilizationStartTime", _volatilizationStartTime);
            _device.SetCache("VolatilizationEndTime", _volatilizationEndTime);
        }

        private void Load(string filepath)
        {
            string text = IniHelper.Read("Device" + _device.Id, "FeedPutCount", "", filepath);
            if (!string.IsNullOrEmpty(text) && DataConvert.ToInteger(text) > 0)
            {
                _firstFeedTime = IniHelper.Read("Device" + _device.Id, "FeedTime", "", filepath);
                _firstFeedWeight = DataConvert.ToFloat(IniHelper.Read("Device" + _device.Id, "FeedWeight", "0", filepath));
                _endPutTime = IniHelper.Read("Device" + _device.Id, "PutTime", "", filepath);
                _endPutWeight = DataConvert.ToFloat(IniHelper.Read("Device" + _device.Id, "PutWeight", "0", filepath));
                _feedPutCount = DataConvert.ToInteger(text);
            }
            string text2 = IniHelper.Read("Device" + _device.Id, "VacuumFlam", "", filepath);
            if (!string.IsNullOrEmpty(text2) && DataConvert.ToInteger(text2) > 0)
            {
                _firstVacuumTime = IniHelper.Read("Device" + _device.Id, "VacuumTime", "", filepath);
                _vacuumFlam = DataConvert.ToInteger(text2);
            }
            string text3 = IniHelper.Read("Device" + _device.Id, "VacuumRunTime", "", filepath);
            if (!string.IsNullOrEmpty(text3))
            {
                _currentVacuumRunTime = TimeSpan.Parse(text3);
                _lastVacuumTime = IniHelper.Read("Device" + _device.Id, "LastVacuumTime", "", filepath);
            }
            _diameterBodyBreak = DataConvert.ToBoolean(IniHelper.Read("Device" + _device.Id, "DiameterBodyBreak", "false", filepath));
            float num = DataConvert.ToFloat(IniHelper.Read("Device" + _device.Id, "DiameterBodyBreakLength", "0", filepath));
            string text4 = IniHelper.Read("Device" + _device.Id, "IsRecord", "", filepath);
            if (!string.IsNullOrEmpty(text4) && DataConvert.ToBoolean(text4))
            {
                _firstBottomHeaterPower = IniHelper.Read("Device" + _device.Id, "BottomHeaterPower", "", filepath);
                _firstDraftTubeSite0 = IniHelper.Read("Device" + _device.Id, "DraftTubeSite0", "", filepath);
                _firstDraftTubeSite100 = IniHelper.Read("Device" + _device.Id, "DraftTubeSite100", "", filepath);
            }
            _brightAvgTemp = DataConvert.ToFloat(IniHelper.Read("Device" + _device.Id, "BrightAvgTemp", "0", filepath));
            string text5 = IniHelper.Read("Device" + _device.Id, "TakeThrottleValve", "", filepath);
            if (!string.IsNullOrEmpty(text5) && DataConvert.ToBoolean(text5))
            {
                _takeThrottleValve = DataConvert.ToBoolean(text5);
                _diameter600ThrottleValve = DataConvert.ToFloat(IniHelper.Read("Device" + _device.Id, "Diameter600ThrottleValve", "0", filepath));
            }
            string text6 = IniHelper.Read("Device" + _device.Id, "TakeUpperCurren", "", filepath);
            if (!string.IsNullOrEmpty(text6) && DataConvert.ToBoolean(text6))
            {
                _takeUpperCurren = DataConvert.ToBoolean(text6);
                _diameter300rUpperCurren = DataConvert.ToFloat(IniHelper.Read("Device" + _device.Id, "Diameter300rUpperCurren", "0", filepath));
            }
            string text7 = IniHelper.Read("Device" + _device.Id, "TakePower", "", filepath);
            if (!string.IsNullOrEmpty(text7) && DataConvert.ToBoolean(text7))
            {
                _takePower = DataConvert.ToBoolean(text7);
                _diameter5rPower = DataConvert.ToFloat(IniHelper.Read("Device" + _device.Id, "Diameter5rPower", "0", filepath));
            }
            string text8 = IniHelper.Read("Device" + _device.Id, "TakeLowCurrent", "", filepath);
            if (!string.IsNullOrEmpty(text8) && DataConvert.ToBoolean(text8))
            {
                _takeLowCurrent = DataConvert.ToBoolean(text8);
                _crownCycle10msLowCurrent = DataConvert.ToFloat(IniHelper.Read("Device" + _device.Id, "CrownCycle10msLowCurrent", "0", filepath));
            }
            _mainLowPressure = DataConvert.ToFloat(IniHelper.Read("Device" + _device.Id, "MainLowPressure", "0", filepath));
            _leakageRate = DataConvert.ToFloat(IniHelper.Read("Device" + _device.Id, "LeakageRate", "0", filepath));
            _startLeakage = DataConvert.ToFloat(IniHelper.Read("Device" + _device.Id, "StartLeakage", "0", filepath));
            _startLeakageTime = DataConvert.ToString(IniHelper.Read("Device" + _device.Id, "StartLeakageTime", "", filepath));
            _meltStartTime = DataConvert.ToString(IniHelper.Read("Device" + _device.Id, "MeltStartTime", "", filepath));
            _minimumCruciblePosition = DataConvert.ToFloat(IniHelper.Read("Device" + _device.Id, "MinimumCruciblePosition", "0", filepath));
            _maximumMainHeaterPower = DataConvert.ToFloat(IniHelper.Read("Device" + _device.Id, "MaximumMainHeaterPower", "0", filepath));
            _maximumBottomHeaterPower = DataConvert.ToFloat(IniHelper.Read("Device" + _device.Id, "MaximumBottomHeaterPower", "0", filepath));
            _volatilizationStartTime = DataConvert.ToString(IniHelper.Read("Device" + _device.Id, "VolatilizationStartTime", "", filepath));
            _volatilizationEndTime = DataConvert.ToString(IniHelper.Read("Device" + _device.Id, "VolatilizationEndTime", "", filepath));
            _device.SetValue(new Dictionary<int, object>
            {
                { 10295, _mainLowPressure },
                { 10296, _leakageRate },
                { 10297, _meltStartTime },
                { 10298, _minimumCruciblePosition },
                { 10299, _maximumMainHeaterPower },
                { 10250, _maximumBottomHeaterPower },
                { 10249, _volatilizationStartTime },
                { 10248, _volatilizationEndTime }
            });
            _device.SetValue(new Dictionary<int, object>
            {
                { 10268, _firstVacuumTime },
                { 10269, _firstFeedTime },
                { 10270, _firstFeedWeight },
                { 10271, _endPutTime },
                { 10272, _endPutWeight },
                { 10273, _feedPutCount },
                { 10274, num },
                { 10275, _firstBottomHeaterPower },
                { 10276, _firstDraftTubeSite0 },
                { 10277, _firstDraftTubeSite100 },
                { 10278, _brightAvgTemp },
                { 10279, _lastVacuumTime },
                { 10291, _diameter600ThrottleValve },
                { 10292, _crownCycle10msLowCurrent },
                { 10293, _diameter300rUpperCurren },
                { 10294, _diameter5rPower }
            });
            if (!string.IsNullOrEmpty(_visionFilePath))
            {
                _fixedCrucibleSuccessCount = DataConvert.ToInteger(IniHelper.Read("Device" + _device.Id, "FixedCrucibleSuccessCount", "0", _visionFilePath));
                _fixedCrucibleFailCount = DataConvert.ToInteger(IniHelper.Read("Device" + _device.Id, "FixedCrucibleFailCount", "0", _visionFilePath));
                _fixedCrucibleFailReason = IniHelper.Read("Device" + _device.Id, "FixedCrucibleFailReason", "", _visionFilePath);
                _calibration4SuccessCount = DataConvert.ToInteger(IniHelper.Read("Device" + _device.Id, "Calibration4SuccessCount", "0", _visionFilePath));
                _calibration4FailCount = DataConvert.ToInteger(IniHelper.Read("Device" + _device.Id, "Calibration4FailCount", "0", _visionFilePath));
                _calibration4FailReason = IniHelper.Read("Device" + _device.Id, "Calibration4FailReason", "", _visionFilePath);
                _check1SuccessCount = DataConvert.ToInteger(IniHelper.Read("Device" + _device.Id, "Check1SuccessCount", "0", _visionFilePath));
                _check1FailCount = DataConvert.ToInteger(IniHelper.Read("Device" + _device.Id, "Check1FailCount", "0", _visionFilePath));
                _check1FailReason = IniHelper.Read("Device" + _device.Id, "Check1FailReason", "", _visionFilePath);
                _liquidTempFrontCheck = IniHelper.Read("Device" + _device.Id, "LiquidTempFrontCheck", "", _visionFilePath);
                _liquidTempBehindCheck = IniHelper.Read("Device" + _device.Id, "LiquidTempBehindCheck", "", _visionFilePath);
                _liquidTempFront = DataConvert.ToFloat(IniHelper.Read("Device" + _device.Id, "LiquidTempFront", "0", _visionFilePath));
                _device.SetValue(new Dictionary<int, object>
                {
                    { 10280, _fixedCrucibleSuccessCount },
                    { 10281, _fixedCrucibleFailCount },
                    { 10282, _fixedCrucibleFailReason },
                    { 10283, _calibration4SuccessCount },
                    { 10284, _calibration4FailCount },
                    { 10285, _calibration4FailReason },
                    { 10286, _check1SuccessCount },
                    { 10287, _check1FailCount },
                    { 10288, _check1FailReason },
                    { 10289, _liquidTempFrontCheck },
                    { 10290, _liquidTempBehindCheck }
                });
            }
        }

        private float GetValueOfVariable(int varId)
        {
            return _device.GetFloatValue(varId);
        }

        private int GetValueOfVariableToInt(int varId)
        {
            return _device.GetIntegetValue(varId);
        }

        private string GetValueOfVariableToString(int varId)
        {
            return _device.GetStringValue(varId);
        }

        private float GetValueOfVariable(ParamVarId varId)
        {
            return _device.GetFloatValue((int)varId);
        }

        private string GetValueOfVariableToString(ParamVarId varId)
        {
            return _device.GetStringValue((int)varId);
        }

        public DataTable GetLastDataByDevLot(int deviceId, string lotNo)
        {
            string sql = string.Format("select DeviceId, LotNo,CrystalsIndex,WeldStartTime,WeldEndTime,NeckStartTime,NeckEndTime,CrownEndTime,ShoulderEndTime,NeckMHTRPowerMntrv from {0} where DeviceId={1} and LotNo='{2}' order by CrystalsIndex DESC limit 1", _tableName, deviceId, lotNo);
            return SqlSugarHelper.Db.Ado.GetDataTable(sql);
        }

        public DataTable GetLastDiameterEndTimeByDevLot(int deviceId, string lotNo)
        {
            string sql = string.Format("select DiameterEndTime from {0} where DeviceId={1} and LotNo='{2}' order by DiameterEndTime DESC limit 1", _tableName, deviceId, lotNo);
            return SqlSugarHelper.Db.Ado.GetDataTable(sql);
        }

        public DataTable GetLotSTimeByDevLot(int deviceId, string lotNo)
        {
            string sql = string.Format("select StartDateTime from {0} where DeviceId={1} and LotNo='{2}' order by StartDateTime DESC limit 1", "lotinfo", deviceId, lotNo);
            return SqlSugarHelper.Db.Ado.GetDataTable(sql);
        }

        public DataTable GetDevDataByDev(int deviceId)
        {
            string sql = string.Format("select * from {0} where Id={1} ", "t_jk_device", deviceId);
            return SqlSugarHelper.Db.Ado.GetDataTable(sql);
        }

        public int InsertWeldStartDataCustom(int deviceId, string lotNo,string recipeName, DateTime time, List<ParamConfigGroupHeaderEntity> paramList)
        {
            //Console.WriteLine("InsertWeldStartDataCustom");
            Log4Helper.Info($"InsertWeldStartDataCustom deviceId {deviceId} lotNo {lotNo}");
            DataTable lastDataByDevLot = GetLastDataByDevLot(deviceId, lotNo);
            int num = 0;
            int num2 = 0;
            DataTable devDataByDev = GetDevDataByDev(deviceId);
            if (devDataByDev != null && devDataByDev.Rows.Count > 0)
            {
                if (devDataByDev.Columns.Contains("DiameterConfigId") && devDataByDev.Rows[0]["DiameterConfigId"] != null && !string.IsNullOrEmpty(devDataByDev.Rows[0]["DiameterConfigId"].ToString()))
                {
                    num = Convert.ToInt32(devDataByDev.Rows[0]["DiameterConfigId"]);
                }
                if (devDataByDev.Columns.Contains("HotSpotConfigId") && devDataByDev.Rows[0]["HotSpotConfigId"] != null && !string.IsNullOrEmpty(devDataByDev.Rows[0]["HotSpotConfigId"].ToString()))
                {
                    num2 = Convert.ToInt32(devDataByDev.Rows[0]["HotSpotConfigId"]);
                }
            }
            if (lastDataByDevLot != null && lastDataByDevLot.Rows.Count > 0)
            {
                if ((lastDataByDevLot.Rows[0]["WeldEndTime"] != null && !string.IsNullOrEmpty(lastDataByDevLot.Rows[0]["WeldEndTime"].ToString())) || (lastDataByDevLot.Rows[0]["NeckStartTime"] != null && !string.IsNullOrEmpty(lastDataByDevLot.Rows[0]["NeckStartTime"].ToString())))
                {
                    DateTime? dateTime = null;
                    DataTable lastDiameterEndTimeByDevLot = GetLastDiameterEndTimeByDevLot(deviceId, lotNo);
                    if (lastDiameterEndTimeByDevLot != null && lastDiameterEndTimeByDevLot.Rows.Count > 0 && lastDiameterEndTimeByDevLot.Columns.Contains("DiameterEndTime") && lastDiameterEndTimeByDevLot.Rows[0]["DiameterEndTime"] != null && !string.IsNullOrEmpty(lastDiameterEndTimeByDevLot.Rows[0]["DiameterEndTime"].ToString()))
                    {
                        dateTime = Convert.ToDateTime(lastDiameterEndTimeByDevLot.Rows[0]["DiameterEndTime"]);
                    }
                    if (!dateTime.HasValue)
                    {
                        DataTable lotSTimeByDevLot = GetLotSTimeByDevLot(deviceId, lotNo);
                        if (lotSTimeByDevLot != null && lotSTimeByDevLot.Rows.Count > 0 && lotSTimeByDevLot.Columns.Contains("StartDateTime") && lotSTimeByDevLot.Rows[0]["StartDateTime"] != null && !string.IsNullOrEmpty(lotSTimeByDevLot.Rows[0]["StartDateTime"].ToString()))
                        {
                            dateTime = Convert.ToDateTime(lotSTimeByDevLot.Rows[0]["StartDateTime"]);
                        }
                    }
                    StringBuilder stringBuilder = new StringBuilder();
                    stringBuilder.AppendFormat("INSERT INTO {0}(`DeviceId`, `LotNo`,`RecipeName`, `CrystalsIndex`,  `WeldStartTime`,  `LastDiameterEndTime`,  `DiameterConfigId`,  `HotSpotConfigId`", _tableName);
                    if (paramList != null && paramList.Count > 0)
                    {
                        for (int i = 0; i < paramList.Count; i++)
                        {
                            stringBuilder.AppendFormat(",{0}", paramList[i].HeaderName);
                        }
                    }
                    if (dateTime.HasValue)
                    {
                        stringBuilder.AppendFormat(") VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}'", deviceId, lotNo, recipeName, Convert.ToInt32(lastDataByDevLot.Rows[0]["CrystalsIndex"]) + 1, time, dateTime, num, num2);
                    }
                    else
                    {
                        stringBuilder.AppendFormat(") VALUES ('{0}','{1}','{2}','{3}','{4}',null,{5},{6}", deviceId, lotNo, recipeName, Convert.ToInt32(lastDataByDevLot.Rows[0]["CrystalsIndex"]) + 1, time, num, num2);
                    }
                    if (paramList != null && paramList.Count > 0)
                    {
                        for (int j = 0; j < paramList.Count; j++)
                        {
                            if (paramList[j].HeaderName == "WeldVacuumTime" || paramList[j].HeaderName == "WeldFeedTime" || paramList[j].HeaderName == "WeldPutTime" || paramList[j].HeaderName == "WeldLastVacuumTime")
                            {
                                if (paramList[j].DataObj != null && !string.IsNullOrEmpty(paramList[j].DataObj.ToString()))
                                {
                                    stringBuilder.AppendFormat(",'{0}'", paramList[j].DataObj);
                                }
                                else
                                {
                                    stringBuilder.AppendFormat(",null");
                                }
                            }
                            else
                            {
                                stringBuilder.AppendFormat(",'{0}'", paramList[j].DataObj);
                            }
                        }
                    }
                    stringBuilder.Append(")");
                    try
                    {
                        Log4Helper.Info($"InsertWeldStartDataCustom deviceId {deviceId} lotNo {lotNo} sql {stringBuilder.ToString()}");

                        return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString());
                    }
                    catch (Exception ex)
                    {
                        Log4Helper.Error("插入熔接开始数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                        return -1;
                    }
                }
                return 1;
            }
            DataTable lotSTimeByDevLot2 = GetLotSTimeByDevLot(deviceId, lotNo);
            DateTime? dateTime2 = null;
            if (lotSTimeByDevLot2 != null && lotSTimeByDevLot2.Rows.Count > 0 && lotSTimeByDevLot2.Columns.Contains("StartDateTime") && lotSTimeByDevLot2.Rows[0]["StartDateTime"] != null && !string.IsNullOrEmpty(lotSTimeByDevLot2.Rows[0]["StartDateTime"].ToString()))
            {
                dateTime2 = Convert.ToDateTime(lotSTimeByDevLot2.Rows[0]["StartDateTime"]);
            }
            StringBuilder stringBuilder2 = new StringBuilder();
            stringBuilder2.AppendFormat("INSERT INTO {0}(`DeviceId`, `LotNo`,`RecipeName`, `CrystalsIndex`,  `WeldStartTime`,  `LastDiameterEndTime`,  `DiameterConfigId`,  `HotSpotConfigId`", _tableName);
            if (paramList != null && paramList.Count > 0)
            {
                for (int k = 0; k < paramList.Count; k++)
                {
                    stringBuilder2.AppendFormat(",{0}", paramList[k].HeaderName);
                }
            }
            if (dateTime2.HasValue)
            {
                stringBuilder2.AppendFormat(") VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}'", deviceId, lotNo, recipeName, 1, time, dateTime2, num, num2);
            }
            else
            {
                stringBuilder2.AppendFormat(") VALUES ('{0}','{1}','{2}','{3}','{4}',null,{5},{6}", deviceId, lotNo, recipeName, 1, time, num, num2);
            }
            if (paramList != null && paramList.Count > 0)
            {
                for (int l = 0; l < paramList.Count; l++)
                {
                    if (paramList[l].HeaderName == "WeldVacuumTime" || paramList[l].HeaderName == "WeldFeedTime" || paramList[l].HeaderName == "WeldPutTime" || paramList[l].HeaderName == "WeldLastVacuumTime")
                    {
                        if (paramList[l].DataObj != null && !string.IsNullOrEmpty(paramList[l].DataObj.ToString()))
                        {
                            stringBuilder2.AppendFormat(",'{0}'", paramList[l].DataObj);
                        }
                        else
                        {
                            stringBuilder2.AppendFormat(",null");
                        }
                    }
                    else
                    {
                        stringBuilder2.AppendFormat(",'{0}'", paramList[l].DataObj);
                    }
                }
            }
            stringBuilder2.Append(")");
            try
            {
                Log4Helper.Info($"InsertWeldStartDataCustom deviceId {deviceId} lotNo {lotNo} sql {stringBuilder2.ToString()}");

                return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder2.ToString());
            }
            catch (Exception ex2)
            {
                Log4Helper.Error("插入熔接开始数据失败：" + ex2.Message + ";" + stringBuilder2.ToString());
                return -1;
            }
        }

        public void UpdateBasicsData(int deviceId, string lotNo, DateTime? _lastDiameterEndTime, int _diameterConfigId, int _hotSpotConfigId)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendFormat("update {0} ", _tableName);
            stringBuilder.Append(" set LastDiameterEndTime=@LastDiameterEndTime,DiameterConfigId=@DiameterConfigId,HotSpotConfigId=@HotSpotConfigId");
            stringBuilder.Append(" where ");
            stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
            stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a)", _tableName);
            try
            {
                SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), new
                {
                    DeviceId = deviceId,
                    LotNo = lotNo,
                    LastDiameterEndTime = _lastDiameterEndTime,
                    DiameterConfigId = _diameterConfigId,
                    HotSpotConfigId = _hotSpotConfigId
                });
            }
            catch (Exception ex)
            {
                Log4Helper.Error("修改拉晶基础数据失败：" + ex.Message + ";" + stringBuilder.ToString());
            }
        }

        public int InsertWeldEndDataCustom(int deviceId, string lotNo, DateTime time, bool isBroken, List<ParamConfigGroupHeaderEntity> paramList)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendFormat("update {0} ", _tableName);
            stringBuilder.Append(" set WeldEndTime=@WeldEndTime,WeldBroken=@WeldBroken");
            if (paramList != null && paramList.Count > 0)
            {
                for (int i = 0; i < paramList.Count; i++)
                {
                    stringBuilder.AppendFormat(",{0} = '{1}'", paramList[i].HeaderName, paramList[i].DataObj);
                }
            }
            stringBuilder.Append(" where ");
            stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
            stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a)", _tableName);
            try
            {
                return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), new
                {
                    DeviceId = deviceId,
                    LotNo = lotNo,
                    WeldEndTime = time,
                    WeldBroken = isBroken
                });
            }
            catch (Exception ex)
            {
                Log4Helper.Error("插入熔接结束数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                return -1;
            }
        }

        public int InsertWeldEndNeckStartDataCustom(int deviceId, string lotNo, DateTime time, bool isBroken, List<ParamConfigGroupHeaderEntity> paramList)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendFormat("update {0} ", _tableName);
            stringBuilder.Append(" set WeldEndTime=@WeldEndTime,WeldBroken=@WeldBroken,NeckStartTime=@NeckStartTime ");
            if (paramList != null && paramList.Count > 0)
            {
                for (int i = 0; i < paramList.Count; i++)
                {
                    stringBuilder.AppendFormat(",{0} = '{1}'", paramList[i].HeaderName, paramList[i].DataObj);
                }
            }
            stringBuilder.Append(" where ");
            stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
            stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a)", _tableName);
            try
            {
                return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), new
                {
                    DeviceId = deviceId,
                    LotNo = lotNo,
                    WeldEndTime = time,
                    WeldBroken = isBroken,
                    NeckStartTime = time
                });
            }
            catch (Exception ex)
            {
                Log4Helper.Error("插入熔接结束引晶开始的数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                return -1;
            }
        }

        public int InsertNeckStartDataCustom(int deviceId, string lotNo, DateTime time, List<ParamConfigGroupHeaderEntity> paramList)
        {
            DataTable lastDataByDevLot = GetLastDataByDevLot(deviceId, lotNo);
            if (lastDataByDevLot != null && lastDataByDevLot.Rows.Count > 0)
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.AppendFormat("update {0} ", _tableName);
                if (lastDataByDevLot.Rows[0]["WeldEndTime"] == null || string.IsNullOrEmpty(lastDataByDevLot.Rows[0]["WeldEndTime"].ToString()))
                {
                    stringBuilder.Append(" set NeckStartTime=@NeckStartTime,WeldEndTime=@NeckStartTime ");
                }
                else
                {
                    stringBuilder.Append(" set NeckStartTime=@NeckStartTime ");
                }
                if (paramList != null && paramList.Count > 0)
                {
                    for (int i = 0; i < paramList.Count; i++)
                    {
                        stringBuilder.AppendFormat(",{0} = '{1}'", paramList[i].HeaderName, paramList[i].DataObj);
                    }
                }
                stringBuilder.Append(" where ");
                stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
                stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a) and NeckStartTime is null", _tableName);
                try
                {
                    Log4Helper.Info("插入引晶开始数据语句：" + stringBuilder.ToString());
                    return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), new
                    {
                        DeviceId = deviceId,
                        LotNo = lotNo,
                        NeckStartTime = time
                    });
                }
                catch (Exception ex)
                {
                    Log4Helper.Error("插入引晶开始数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                    return -1;
                }
            }
            return 1;
        }

        public int InsertNeckEndDataCustom(int deviceId, string lotNo, DateTime time, bool isBroken, bool neckManual, List<ParamConfigGroupHeaderEntity> paramList)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendFormat("update {0} ", _tableName);
            stringBuilder.Append(" set NeckEndTime=@NeckEndTime, NeckBroken=@NeckBroken,NeckManual=@NeckManual ");
            if (paramList != null && paramList.Count > 0)
            {
                for (int i = 0; i < paramList.Count; i++)
                {
                    stringBuilder.AppendFormat(",{0} = '{1}'", paramList[i].HeaderName, paramList[i].DataObj);
                }
            }
            stringBuilder.Append(" where ");
            stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
            stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a)", _tableName);
            try
            {
                Log4Helper.Info("插入引晶结束语句：" + stringBuilder.ToString());
                return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), new
                {
                    DeviceId = deviceId,
                    LotNo = lotNo,
                    NeckEndTime = time,
                    NeckBroken = isBroken,
                    NeckManual = neckManual
                });
            }
            catch (Exception ex)
            {
                Log4Helper.Error("插入引晶结束数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                return -1;
            }
        }

        public int InsertNeckEndCrownStartDataCustom(int deviceId, string lotNo, DateTime time, bool isBroken, bool neckManual, List<ParamConfigGroupHeaderEntity> paramList)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendFormat("update {0} ", _tableName);
            stringBuilder.Append(" set NeckEndTime=@NeckEndTime, NeckBroken=@NeckBroken,NeckManual=@NeckManual,CrownStartTime=@CrownStartTime ");
            if (paramList != null && paramList.Count > 0)
            {
                for (int i = 0; i < paramList.Count; i++)
                {
                    stringBuilder.AppendFormat(",{0} = '{1}'", paramList[i].HeaderName, paramList[i].DataObj);
                }
            }
            stringBuilder.Append(" where ");
            stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
            stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a)", _tableName);
            DbParameter[] array = new DbParameter[6]
            {
                new MySqlParameter("@DeviceId", MySqlDbType.Int32),
                new MySqlParameter("@LotNo", MySqlDbType.VarChar, 255),
                new MySqlParameter("@NeckEndTime", MySqlDbType.DateTime),
                new MySqlParameter("@NeckBroken", MySqlDbType.Bit),
                new MySqlParameter("@NeckManual", MySqlDbType.Bit),
                new MySqlParameter("@CrownStartTime", MySqlDbType.DateTime)
            };
            array[0].Value = deviceId;
            array[1].Value = lotNo;
            array[2].Value = time;
            array[3].Value = isBroken;
            array[4].Value = neckManual;
            array[5].Value = time;
            try
            {
                Log4Helper.Info("插入引晶结束放肩开始数据语句：" + stringBuilder.ToString());
                return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), array.Select((DbParameter p) => new SugarParameter(p.ParameterName, p.Value)).ToArray());
            }
            catch (Exception ex)
            {
                Log4Helper.Error("插入引晶结束放肩开始数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                return -1;
            }
        }

        public int InsertCrownStartDataCustom(int deviceId, string lotNo, DateTime time, List<ParamConfigGroupHeaderEntity> paramList)
        {
            DataTable lastDataByDevLot = GetLastDataByDevLot(deviceId, lotNo);
            if (lastDataByDevLot != null && lastDataByDevLot.Rows.Count > 0)
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.AppendFormat("update {0} ", _tableName);
                if (lastDataByDevLot.Rows[0]["NeckEndTime"] == null || string.IsNullOrEmpty(lastDataByDevLot.Rows[0]["NeckEndTime"].ToString()))
                {
                    stringBuilder.Append(" set CrownStartTime=@CrownStartTime,NeckEndTime=@CrownStartTime ");
                }
                else
                {
                    stringBuilder.Append(" set CrownStartTime=@CrownStartTime ");
                }
                if (paramList != null && paramList.Count > 0)
                {
                    for (int i = 0; i < paramList.Count; i++)
                    {
                        stringBuilder.AppendFormat(",{0} = '{1}'", paramList[i].HeaderName, paramList[i].DataObj);
                    }
                }
                stringBuilder.Append(" where ");
                stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
                stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a) and CrownStartTime is null", _tableName);
                DbParameter[] array = new DbParameter[3]
                {
                    new MySqlParameter("@DeviceId", MySqlDbType.Int32),
                    new MySqlParameter("@LotNo", MySqlDbType.VarChar, 255),
                    new MySqlParameter("@CrownStartTime", MySqlDbType.DateTime)
                };
                array[0].Value = deviceId;
                array[1].Value = lotNo;
                array[2].Value = time;
                try
                {
                    return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), array.Select((DbParameter p) => new SugarParameter(p.ParameterName, p.Value)).ToArray());
                }
                catch (Exception ex)
                {
                    Log4Helper.Error("插入放肩开始数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                    return -1;
                }
            }
            return 1;
        }

        public int InsertCrownEndDataCustom(int deviceId, string lotNo, DateTime time, bool isBroken, List<ParamConfigGroupHeaderEntity> paramList)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendFormat("update {0} ", _tableName);
            stringBuilder.Append(" set CrownEndTime=@CrownEndTime,CrownBroken=@CrownBroken");
            if (paramList != null && paramList.Count > 0)
            {
                for (int i = 0; i < paramList.Count; i++)
                {
                    stringBuilder.AppendFormat(",{0} = '{1}'", paramList[i].HeaderName, paramList[i].DataObj);
                }
            }
            stringBuilder.Append(" where ");
            stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
            stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a)", _tableName);
            DbParameter[] array = new DbParameter[4]
            {
                new MySqlParameter("@DeviceId", MySqlDbType.Int32),
                new MySqlParameter("@LotNo", MySqlDbType.VarChar, 255),
                new MySqlParameter("@CrownEndTime", MySqlDbType.DateTime),
                new MySqlParameter("@CrownBroken", MySqlDbType.Bit)
            };
            array[0].Value = deviceId;
            array[1].Value = lotNo;
            array[2].Value = time;
            array[3].Value = isBroken;
            try
            {
                return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), array.Select((DbParameter p) => new SugarParameter(p.ParameterName, p.Value)).ToArray());
            }
            catch (Exception ex)
            {
                Log4Helper.Error("插入放肩结束数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                return -1;
            }
        }

        public int InsertCrownEndShoulderStartDataCustom(int deviceId, string lotNo, DateTime time, bool isBroken, List<ParamConfigGroupHeaderEntity> paramList)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendFormat("update {0} ", _tableName);
            stringBuilder.Append(" set CrownEndTime=@CrownEndTime,CrownBroken=@CrownBroken,ShoulderStartTime=@ShoulderStartTime");
            if (paramList != null && paramList.Count > 0)
            {
                for (int i = 0; i < paramList.Count; i++)
                {
                    stringBuilder.AppendFormat(",{0} = '{1}'", paramList[i].HeaderName, paramList[i].DataObj);
                }
            }
            stringBuilder.Append(" where ");
            stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
            stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a)", _tableName);
            DbParameter[] array = new DbParameter[5]
            {
                new MySqlParameter("@DeviceId", MySqlDbType.Int32),
                new MySqlParameter("@LotNo", MySqlDbType.VarChar, 255),
                new MySqlParameter("@CrownEndTime", MySqlDbType.DateTime),
                new MySqlParameter("@CrownBroken", MySqlDbType.Bit),
                new MySqlParameter("@ShoulderStartTime", MySqlDbType.DateTime)
            };
            array[0].Value = deviceId;
            array[1].Value = lotNo;
            array[2].Value = time;
            array[3].Value = isBroken;
            array[4].Value = time;
            try
            {
                return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), array.Select((DbParameter p) => new SugarParameter(p.ParameterName, p.Value)).ToArray());
            }
            catch (Exception ex)
            {
                Log4Helper.Error("插入放肩结束转肩开始数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                return -1;
            }
        }

        public int InsertShoulderStartDataCustom(int deviceId, string lotNo, DateTime time, List<ParamConfigGroupHeaderEntity> paramList)
        {
            DataTable lastDataByDevLot = GetLastDataByDevLot(deviceId, lotNo);
            if (lastDataByDevLot != null && lastDataByDevLot.Rows.Count > 0)
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.AppendFormat("update {0} ", _tableName);
                if (lastDataByDevLot.Rows[0]["CrownEndTime"] == null || string.IsNullOrEmpty(lastDataByDevLot.Rows[0]["CrownEndTime"].ToString()))
                {
                    stringBuilder.Append(" set ShoulderStartTime=@ShoulderStartTime,CrownEndTime=@ShoulderStartTime ");
                }
                else
                {
                    stringBuilder.Append(" set ShoulderStartTime=@ShoulderStartTime ");
                }
                if (paramList != null && paramList.Count > 0)
                {
                    for (int i = 0; i < paramList.Count; i++)
                    {
                        stringBuilder.AppendFormat(",{0} = '{1}'", paramList[i].HeaderName, paramList[i].DataObj);
                    }
                }
                stringBuilder.Append(" where ");
                stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
                stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a) and ShoulderStartTime is null", _tableName);
                DbParameter[] array = new DbParameter[3]
                {
                    new MySqlParameter("@DeviceId", MySqlDbType.Int32),
                    new MySqlParameter("@LotNo", MySqlDbType.VarChar, 255),
                    new MySqlParameter("@ShoulderStartTime", MySqlDbType.DateTime)
                };
                array[0].Value = deviceId;
                array[1].Value = lotNo;
                array[2].Value = time;
                try
                {
                    return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), array.Select((DbParameter p) => new SugarParameter(p.ParameterName, p.Value)).ToArray());
                }
                catch (Exception ex)
                {
                    Log4Helper.Error("插入转肩开始数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                    return -1;
                }
            }
            return 1;
        }

        public int InsertShoulderEndDataCustom(int deviceId, string lotNo, DateTime time, bool isBroken, List<ParamConfigGroupHeaderEntity> paramList)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendFormat("update {0} ", _tableName);
            stringBuilder.Append(" set ShoulderEndTime=@ShoulderEndTime,ShoulderBroken=@ShoulderBroken");
            if (paramList != null && paramList.Count > 0)
            {
                for (int i = 0; i < paramList.Count; i++)
                {
                    stringBuilder.AppendFormat(",{0} = '{1}'", paramList[i].HeaderName, paramList[i].DataObj);
                }
            }
            stringBuilder.Append(" where ");
            stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
            stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a)", _tableName);
            DbParameter[] array = new DbParameter[4]
            {
                new MySqlParameter("@DeviceId", MySqlDbType.Int32),
                new MySqlParameter("@LotNo", MySqlDbType.VarChar, 255),
                new MySqlParameter("@ShoulderEndTime", MySqlDbType.DateTime),
                new MySqlParameter("@ShoulderBroken", MySqlDbType.Bit)
            };
            array[0].Value = deviceId;
            array[1].Value = lotNo;
            array[2].Value = time;
            array[3].Value = isBroken;
            try
            {
                return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), array.Select((DbParameter p) => new SugarParameter(p.ParameterName, p.Value)).ToArray());
            }
            catch (Exception ex)
            {
                Log4Helper.Error("插入转肩结束数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                return -1;
            }
        }

        public int InsertShoulderEndDiameterStartDataCustom(int deviceId, string lotNo, DateTime time, bool isBroken, float power, List<ParamConfigGroupHeaderEntity> paramList)
        {
            DataTable lastDataByDevLot = GetLastDataByDevLot(deviceId, lotNo);
            if (lastDataByDevLot != null && lastDataByDevLot.Rows.Count > 0)
            {
                float num = 0f;
                if (lastDataByDevLot.Rows[0]["NeckMHTRPowerMntrv"] != null && !string.IsNullOrEmpty(lastDataByDevLot.Rows[0]["NeckMHTRPowerMntrv"].ToString()))
                {
                    num = float.Parse(lastDataByDevLot.Rows[0]["NeckMHTRPowerMntrv"].ToString()) - power;
                }
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.AppendFormat("update {0} ", _tableName);
                stringBuilder.Append(" set ShoulderEndTime=@ShoulderEndTime,ShoulderBroken=@ShoulderBroken, DiameterStartTime=@DiameterStartTime,DiameterTemperatureDifference=@DiameterTemperatureDifference ");
                if (paramList != null && paramList.Count > 0)
                {
                    for (int i = 0; i < paramList.Count; i++)
                    {
                        stringBuilder.AppendFormat(",{0} = '{1}'", paramList[i].HeaderName, paramList[i].DataObj);
                    }
                }
                stringBuilder.Append(" where ");
                stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
                stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a)", _tableName);
                DbParameter[] array = new DbParameter[6]
                {
                    new MySqlParameter("@DeviceId", MySqlDbType.Int32),
                    new MySqlParameter("@LotNo", MySqlDbType.VarChar, 255),
                    new MySqlParameter("@ShoulderEndTime", MySqlDbType.DateTime),
                    new MySqlParameter("@ShoulderBroken", MySqlDbType.Bit),
                    new MySqlParameter("@DiameterStartTime", MySqlDbType.DateTime),
                    new MySqlParameter("@DiameterTemperatureDifference", MySqlDbType.Float)
                };
                array[0].Value = deviceId;
                array[1].Value = lotNo;
                array[2].Value = time;
                array[3].Value = isBroken;
                array[4].Value = time;
                array[5].Value = num;
                try
                {
                    return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), array.Select((DbParameter p) => new SugarParameter(p.ParameterName, p.Value)).ToArray());
                }
                catch (Exception ex)
                {
                    Log4Helper.Error("插入转肩结束等径开始数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                    return -1;
                }
            }
            return 1;
        }

        public int InsertDiameterStartDataCustom(int deviceId, string lotNo, DateTime time, float power, List<ParamConfigGroupHeaderEntity> paramList)
        {
            DataTable lastDataByDevLot = GetLastDataByDevLot(deviceId, lotNo);
            if (lastDataByDevLot != null && lastDataByDevLot.Rows.Count > 0)
            {
                float num = 0f;
                if (lastDataByDevLot.Rows[0]["NeckMHTRPowerMntrv"] != null && !string.IsNullOrEmpty(lastDataByDevLot.Rows[0]["NeckMHTRPowerMntrv"].ToString()))
                {
                    num = float.Parse(lastDataByDevLot.Rows[0]["NeckMHTRPowerMntrv"].ToString()) - power;
                }
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.AppendFormat("update {0} ", _tableName);
                if (lastDataByDevLot.Rows[0]["ShoulderEndTime"] == null || string.IsNullOrEmpty(lastDataByDevLot.Rows[0]["ShoulderEndTime"].ToString()))
                {
                    stringBuilder.Append(" set DiameterStartTime=@DiameterStartTime,ShoulderEndTime=@DiameterStartTime,DiameterTemperatureDifference=@DiameterTemperatureDifference ");
                }
                else
                {
                    stringBuilder.Append(" set DiameterStartTime=@DiameterStartTime,DiameterTemperatureDifference=@DiameterTemperatureDifference ");
                }
                if (paramList != null && paramList.Count > 0)
                {
                    for (int i = 0; i < paramList.Count; i++)
                    {
                        stringBuilder.AppendFormat(",{0} = '{1}'", paramList[i].HeaderName, paramList[i].DataObj);
                    }
                }
                stringBuilder.Append(" where ");
                stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
                stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a) and DiameterStartTime is null", _tableName);
                DbParameter[] array = new DbParameter[4]
                {
                    new MySqlParameter("@DeviceId", MySqlDbType.Int32),
                    new MySqlParameter("@LotNo", MySqlDbType.VarChar, 255),
                    new MySqlParameter("@DiameterStartTime", MySqlDbType.DateTime),
                    new MySqlParameter("@DiameterTemperatureDifference", MySqlDbType.Float)
                };
                array[0].Value = deviceId;
                array[1].Value = lotNo;
                array[2].Value = time;
                array[3].Value = num;
                try
                {
                    return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), array.Select((DbParameter p) => new SugarParameter(p.ParameterName, p.Value)).ToArray());
                }
                catch (Exception ex)
                {
                    Log4Helper.Error("插入等径开始数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                    return -1;
                }
            }
            return 1;
        }

        public int InsertDiameterEndDataCustom(int deviceId, string lotNo, DateTime time, bool isBroken, int proMode, bool bobyBroken, List<ParamConfigGroupHeaderEntity> paramList)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendFormat("update {0} ", _tableName);
            stringBuilder.Append(" set DiameterEndTime=@DiameterEndTime,DiameterBroken=@DiameterBroken,DiameterProMode=@DiameterProMode,DiameterBodyBreak=@DiameterBodyBreak,DiameterFinish=@DiameterFinish ");
            if (paramList != null && paramList.Count > 0)
            {
                for (int i = 0; i < paramList.Count; i++)
                {
                    stringBuilder.AppendFormat(",{0} = '{1}'", paramList[i].HeaderName, paramList[i].DataObj);
                }
            }
            stringBuilder.Append(" where ");
            stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
            stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a)", _tableName);
            DbParameter[] array = new DbParameter[7]
            {
                new MySqlParameter("@DeviceId", MySqlDbType.Int32),
                new MySqlParameter("@LotNo", MySqlDbType.VarChar, 255),
                new MySqlParameter("@DiameterEndTime", MySqlDbType.DateTime),
                new MySqlParameter("@DiameterBroken", MySqlDbType.Bit),
                new MySqlParameter("@DiameterProMode", MySqlDbType.Int32),
                new MySqlParameter("@DiameterBodyBreak", MySqlDbType.Bit),
                new MySqlParameter("@DiameterFinish", MySqlDbType.Bit)
            };
            array[0].Value = deviceId;
            array[1].Value = lotNo;
            array[2].Value = time;
            array[3].Value = isBroken;
            array[4].Value = proMode;
            array[5].Value = bobyBroken;
            array[6].Value = true;
            try
            {
                return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), array.Select((DbParameter p) => new SugarParameter(p.ParameterName, p.Value)).ToArray());
            }
            catch (Exception ex)
            {
                Log4Helper.Error("插入等径结束数据失败：" + ex.Message + ";" + proMode + ";" + deviceId + ";" + lotNo + ";" + stringBuilder.ToString());
                return -1;
            }
        }

        public int UpdateStateDataCustom(int deviceId, string lotNo, bool state, int modeType, DateTime time, string runTime)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendFormat("update {0} ", _tableName);
            if (modeType == 1)
            {
                stringBuilder.Append(" set IntoRecast=@in_state ");
            }
            else
            {
                stringBuilder.Append(" set IntoStop=@in_state,StopTime=@StopTime, StopRunTime=@StopRunTime  ");
            }
            stringBuilder.Append(" where ");
            stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
            stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a)", _tableName);
            DbParameter[] array = new DbParameter[5]
            {
                new MySqlParameter("@DeviceId", MySqlDbType.Int32),
                new MySqlParameter("@LotNo", MySqlDbType.VarChar, 255),
                new MySqlParameter("@in_state", MySqlDbType.Bit),
                new MySqlParameter("@StopTime", MySqlDbType.DateTime),
                new MySqlParameter("@StopRunTime", MySqlDbType.VarChar, 255)
            };
            array[0].Value = deviceId;
            array[1].Value = lotNo;
            array[2].Value = state;
            array[3].Value = time;
            array[4].Value = runTime;
            try
            {
                return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), array.Select((DbParameter p) => new SugarParameter(p.ParameterName, p.Value)).ToArray());
            }
            catch (Exception ex)
            {
                Log4Helper.Error("修改复投停炉数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                return -1;
            }
        }

        public int UpdateLotNoState(int deviceId, string lotNo, DateTime time, double runTime)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendFormat("update {0} ", "lotInfo");
            stringBuilder.Append(" set IsStop=1,StopTime=@StopTime, StopRunTime=@StopRunTime  ");
            stringBuilder.Append(" where IsStop=0 and ");
            stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
            DbParameter[] array = new DbParameter[4]
            {
                new MySqlParameter("@DeviceId", MySqlDbType.Int32),
                new MySqlParameter("@LotNo", MySqlDbType.VarChar, 255),
                new MySqlParameter("@StopTime", MySqlDbType.DateTime),
                new MySqlParameter("@StopRunTime", MySqlDbType.Float)
            };
            array[0].Value = deviceId;
            array[1].Value = lotNo;
            array[2].Value = time;
            array[3].Value = runTime;
            try
            {
                return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), array.Select((DbParameter p) => new SugarParameter(p.ParameterName, p.Value)).ToArray());
            }
            catch (Exception ex)
            {
                Log4Helper.Error("修改批次数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                return -1;
            }
        }

        public int UpdateDiameterLength(int deviceId, string lotNo, float length)
        {
            if (!SqlSugarHelper.Db.DbMaintenance.IsAnyColumn(_tableName, "DiameterRealLength"))
            {
                return -1;
            }
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendFormat("update {0} ", _tableName);
            stringBuilder.Append(" set DiameterRealLength=@DiameterRealLength ");
            stringBuilder.Append(" where ");
            stringBuilder.Append(" DeviceId=@DeviceId and LotNo=@LotNo ");
            stringBuilder.AppendFormat(" and CrystalsIndex=(select a.did from (select count(DeviceId) as did from {0} where DeviceId=@DeviceId and LotNo=@LotNo) a)", _tableName);
            DbParameter[] array = new DbParameter[3]
            {
                new MySqlParameter("@DeviceId", MySqlDbType.Int32),
                new MySqlParameter("@LotNo", MySqlDbType.VarChar, 255),
                new MySqlParameter("@DiameterRealLength", MySqlDbType.Float)
            };
            array[0].Value = deviceId;
            array[1].Value = lotNo;
            array[2].Value = length;
            try
            {
                return SqlSugarHelper.Db.Ado.ExecuteCommand(stringBuilder.ToString(), array.Select((DbParameter p) => new SugarParameter(p.ParameterName, p.Value)).ToArray());
            }
            catch (Exception ex)
            {
                Log4Helper.Error("修改等径长度数据失败：" + ex.Message + ";" + stringBuilder.ToString());
                return -1;
            }
        }

    }
}
