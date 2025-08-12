using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using ZHJT.ICCSystem.Base.DBAccess.Mysql;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;
using ZHJT.ICCSystem.Base.Log;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.EventArgs;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
    internal class OneDeviceRealPullCrystal
    {
        private DeviceModuleBase _device;

        private DateTime _nextTime;

        private bool _isCalPoly = true;

        private bool _isStartRecord;

        public int DeviceId { get; set; }

        public int ModeId
        {
            get
            {
                return _device.ModeId;
            }
        }

        public OneDeviceRealPullCrystal(int deviceId, DateTime nextTime)
        {
            DeviceId = deviceId;
            _device = DeviceFactory.Instance.GetDevice(deviceId);
            if (_device == null)
            {
                Log4Helper.Error("OneDeviceRealPullCrystal"+string.Format("设备{0}不存在，请配置。", deviceId));
                //throw new Exception(string.Format("设备{0}不存在", deviceId));
                return;
            }
            _nextTime = nextTime;
            _device.ModeChanged += _device_ModeChanged;
            _device.SubModeChanged += _device_SubModeChanged;
            _device.VariableValueChanged += _device_VariableValueChanged;
            Timer timer = new Timer();
            timer.Interval = 30000.0;
            timer.Elapsed += resetTimer_Elapsed;
            timer.Start();
        }

        private void _device_VariableValueChanged(object sender, VariableValueChangedEventArgs e)
        {
            if (e.VarId == 1278 && _device.ModeId == 11 && _isCalPoly)
            {
                float num = DataConvert.ToFloat(e.Value);
                if (num > 1f && num < 60f)
                {
                    SqlSugarHelper.DevicerealPullCrystalDetailClient.InsertAsync(new DevicerealPullCrystalDetailEntity
                    {
                        DeviceId = DeviceId,
                        DetailType = 5,
                        RecordTime = DateTime.Now,
                        CrystalLength = VirtualParam.GetRealDiameterLengthF(DeviceId),
                        PreMode = -1,
                        CurrentMode = 11,
                        ProMode = 11,
                        ExcerptCount = GetCurrentExcerptCount()
                    });
                    _isCalPoly = false;
                }
            }
        }

        private void _device_SubModeChanged(object sender, ModeChangedEventArgs e)
        {
            if (e.ModeId != 11)
            {
                _isCalPoly = true;
            }
            switch (e.OldModeId)
            {
                case 7:
                case 8:
                    if (e.ModeId == 0 || e.ModeId == 33)
                    {
                        SqlSugarHelper.DevicerealPullCrystalDetailClient.InsertAsync(new DevicerealPullCrystalDetailEntity
                        {
                            DeviceId = DeviceId,
                            DetailType = 4,
                            RecordTime = DateTime.Now,
                            CrystalLength = 0f,
                            PreMode = -1,
                            CurrentMode = e.OldModeId,
                            ProMode = e.ModeId,
                            ExcerptCount = GetCurrentExcerptCount()
                        });
                    }
                    break;
                case 9:
                    SqlSugarHelper.DevicerealPullCrystalDetailClient.InsertAsync(new DevicerealPullCrystalDetailEntity
                    {
                        DeviceId = DeviceId,
                        DetailType = 1,
                        RecordTime = DateTime.Now,
                        CrystalLength = 0f,
                        PreMode = -1,
                        CurrentMode = 9,
                        ProMode = e.ModeId,
                        ExcerptCount = GetCurrentExcerptCount()
                    });
                    if (e.ModeId != 10)
                    {
                        SqlSugarHelper.DevicerealPullCrystalDetailClient.InsertAsync(new DevicerealPullCrystalDetailEntity
                        {
                            DeviceId = DeviceId,
                            DetailType = 2,
                            RecordTime = DateTime.Now,
                            CrystalLength = VirtualParam.GetRealCrownLengthF(DeviceId),
                            PreMode = -1,
                            CurrentMode = 9,
                            ProMode = e.ModeId,
                            ExcerptCount = GetCurrentExcerptCount()
                        });
                    }
                    break;
                case 10:
                    if (e.ModeId != 11)
                    {
                        SqlSugarHelper.DevicerealPullCrystalDetailClient.InsertAsync(new DevicerealPullCrystalDetailEntity
                        {
                            DeviceId = DeviceId,
                            DetailType = 2,
                            RecordTime = DateTime.Now,
                            CrystalLength = VirtualParam.GetRealCrownLengthF(DeviceId),
                            PreMode = -1,
                            CurrentMode = 9,
                            ProMode = e.ModeId,
                            ExcerptCount = GetCurrentExcerptCount()
                        });
                    }
                    break;
                case 11:
                    if (e.ModeId == 0 || e.ModeId == 20 || e.ModeId == 23 || e.ModeId == 29 || e.ModeId == 51 || e.ModeId == 55 || e.ModeId == 58 || e.ModeId == 43 || (e.ModeId != 12 && e.ModeId != 52 && e.ModeId != 53 && e.ModeId != 57 && e.ModeId != 13))
                    {
                        SqlSugarHelper.DevicerealPullCrystalDetailClient.InsertAsync(new DevicerealPullCrystalDetailEntity
                        {
                            DeviceId = DeviceId,
                            DetailType = 3,
                            RecordTime = DateTime.Now,
                            CrystalLength = VirtualParam.GetRealDiameterLengthF(DeviceId),
                            PreMode = -1,
                            CurrentMode = 11,
                            ProMode = e.ModeId,
                            ExcerptCount = GetCurrentExcerptCount()
                        });
                    }
                    break;
            }
        }

        private void _device_ModeChanged(object sender, ModeChangedEventArgs e)
        {
            int num = DataConvert.ToInteger(e.Value);
            if (e.OldModeId == 12)
            {
                Log4Helper.Debug(string.Format("{0}:收尾长度:{1}", DeviceId, VirtualParam.GetRealTailLength(DeviceId)));
                if (VirtualParam.GetRealTailLength(DeviceId) <= 50f && num != 13)
                {
                    SqlSugarHelper.DevicerealPullCrystalDetailClient.InsertAsync(new DevicerealPullCrystalDetailEntity
                    {
                        DeviceId = DeviceId,
                        DetailType = 3,
                        RecordTime = DateTime.Now,
                        CrystalLength = VirtualParam.GetRealTailLength(DeviceId),
                        PreMode = -1,
                        CurrentMode = 11,
                        ProMode = num,
                        ExcerptCount = GetCurrentExcerptCount()
                    });
                }
            }
            if (e.ModeId == 11 && e.OldModeId != e.ModeId)
            {
                float num2 = DataConvert.ToFloat(DeviceFactory.Instance.GetValue(DeviceId, 1278));
                if (num2 > 1f && num2 < 60f)
                {
                    SqlSugarHelper.DevicerealPullCrystalDetailClient.InsertAsync(new DevicerealPullCrystalDetailEntity
                    {
                        DeviceId = DeviceId,
                        DetailType = 5,
                        RecordTime = DateTime.Now,
                        CrystalLength = 0f,
                        PreMode = -1,
                        CurrentMode = 11,
                        ProMode = 11,
                        ExcerptCount = GetCurrentExcerptCount()
                    });
                    _isCalPoly = false;
                }
            }
        }

        private void resetTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (DateTime.Now >= _nextTime - new TimeSpan(0, 0, 1, 0) && DateTime.Now <= _nextTime + new TimeSpan(0, 0, 1, 0))
            {
                _nextTime = _nextTime.Add(new TimeSpan(0, 12, 0, 0));
            }
        }

        private int GetCurrentExcerptCount()
        {
            return _device.GetIntegetValue(10410);
        }

        public bool IsOnline()
        {
            return _device.IsOnline;
        }
    }
}
