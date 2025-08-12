using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ZHJT.ICCSystem.ServiceModule.Base.Interface;
using ZHJT.ICCSystem.ServiceModule.EventArgs;
using ZHJT.ICCSystem.ServiceModule.Common;
using Google.Protobuf.WellKnownTypes;


namespace ZHJT.ICCSystem.ServiceModule.Data
{
    public abstract class DeviceModuleBase
    {
        public IDataParamVarId _paramVarId;

        public int DeviceId { get; }

        public int Id => DeviceId;

        public abstract bool IsOnline { get; }

        public IFormatProvider DateTimeFormatProvider { get; set; }

        public int ModeId => GetIntegetValue(_paramVarId.ModeVarId);

        public int SubMode => GetIntegetValue(_paramVarId.SubModeVarId);

        public string LotNo => GetStringValue(_paramVarId.LotNoVarId);

        public string RecipeName => GetStringValue(_paramVarId.RecipeNameVarId);

        public event EventHandler<AlarmGeneratedEventArgs> AlarmGenerated;

        public event EventHandler<VariableValueChangedEventArgs> VariableValueChanged;

        public event EventHandler<ModeChangedEventArgs> ModeChanged;

        public event EventHandler<ModeChangedEventArgs> SubModeChanged;

        public event EventHandler<LotNoChangedEventArgs> LotNoChanged;

        public event EventHandler<LotNoChangedEventArgs> NewLotGenerated;

        public event EventHandler<OnlineStatusChangedEventArgs> OnlineStatusChanged;

        public DeviceModuleBase(int deviceId, IDataParamVarId paramVarId)
        {
            DeviceId = deviceId;
            _paramVarId = paramVarId;
            DateTimeFormatProvider = CultureInfo.InvariantCulture;
        }

        public void RefreshAttentionVariables(List<int> attentionVarIds)
        {
            foreach (KeyValuePair<int, string> stringValue in GetStringValues(attentionVarIds))
            {
                string attentionVariableValue = GetAttentionVariableValue(stringValue.Key);
                string value = stringValue.Value;
                if (!attentionVariableValue.Equals(value))
                {
                    SetAttentionVariableValue(stringValue.Key, value);
                    if (stringValue.Key == _paramVarId.ModeVarId)
                    {
                        OnModeChanged(DataConvert.ToInteger(attentionVariableValue), DataConvert.ToInteger(value));
                    }
                    else if (stringValue.Key == _paramVarId.SubModeVarId)
                    {
                        OnSubModeChanged(DataConvert.ToInteger(attentionVariableValue), DataConvert.ToInteger(value));
                    }
                    else if (stringValue.Key == _paramVarId.LotNoVarId)
                    {
                        OnLotNoChanged(value);
                    }
                    OnVariableValueChanged(stringValue.Key, stringValue.Value);
                }
            }
        }

        /// <summary>
        /// 处理变量值变更事件，作用类似RefreshAttentionVariables(List<int> attentionVarIds)
        /// </summary>
        /// <param name="varId"></param>
        /// <param name="oldValue"></param>
        /// <param name="newValue"></param>
        public void PublishVariables(int varId, string oldValue, string newValue)
        {
           
            if (varId == _paramVarId.ModeVarId)
            {
                OnModeChanged(DataConvert.ToInteger(oldValue), DataConvert.ToInteger(newValue));
            }
            else if (varId == _paramVarId.SubModeVarId)
            {
                OnSubModeChanged(DataConvert.ToInteger(oldValue), DataConvert.ToInteger(newValue));
            }
            else if (varId == _paramVarId.LotNoVarId)
            {
                OnLotNoChanged(newValue);
            }
            OnVariableValueChanged(varId, newValue);
        }




        private void OnVariableValueChanged(int varId, object value)
        {
            Task.Factory.StartNew(delegate
            {
                this.VariableValueChanged?.Invoke(this, new VariableValueChangedEventArgs(DeviceId, varId, value));
            });
        }

        public void OnAlarmGenerated(int alarmId, bool state)
        {
            this.AlarmGenerated?.Invoke(this, new AlarmGeneratedEventArgs(DeviceId, alarmId, state));
        }

        public void OnOnlineStatusChanged(bool state)
        {
            this.OnlineStatusChanged?.Invoke(this, new OnlineStatusChangedEventArgs(DeviceId, state));
        }

        private void OnModeChanged(int oldMode, int mode)
        {
            this.ModeChanged?.Invoke(this, new ModeChangedEventArgs(DeviceId, oldMode, mode));
        }

        private void OnSubModeChanged(int oldMode, int mode)
        {
            Task.Factory.StartNew(delegate
            {
                this.SubModeChanged?.Invoke(this, new ModeChangedEventArgs(DeviceId, oldMode, mode));
            });
        }

        private void OnLotNoChanged(string lotNo)
        {
            Task.Factory.StartNew(delegate
            {
                this.LotNoChanged?.Invoke(this, new LotNoChangedEventArgs(DeviceId, lotNo));
            });
        }

        public void OnNewLotGenerated()
        {
            Task.Factory.StartNew(delegate
            {
                this.NewLotGenerated?.Invoke(this, new LotNoChangedEventArgs(DeviceId, LotNo));
            });
        }

        public abstract bool ContainAlarm(int alarmVarId);

        public abstract Dictionary<int, DateTime> GetCurrentAlarms();

        public double GetDoubleValue(int variableId)
        {
            return DataConvert.ToDouble(GetStringValue(variableId));
        }

        public float GetFloatValue(int variableId)
        {
            return DataConvert.ToFloat(GetStringValue(variableId));
        }

        public int GetIntegetValue(int variableId)
        {
            return DataConvert.ToInteger(GetStringValue(variableId));
        }

        public abstract string GetStringValue(int variableId);

        public abstract string GetOtherValue(string fieldName);

        public bool GetBooleanValue(int variableId)
        {
            return DataConvert.ToBoolean(GetStringValue(variableId));
        }

        public abstract Dictionary<int, string> GetStringValues(params int[] varIds);

        public Dictionary<int, string> GetStringValues(List<int> varIds)
        {
            return GetStringValues(varIds.ToArray());
        }

        public DateTime? GetTimeValue(int variableId, string format = "")
        {
            if (string.IsNullOrEmpty(format))
            {
                return DataConvert.ToDateTime(GetStringValue(variableId));
            }
            if (DateTime.TryParseExact(GetStringValue(variableId), format, DateTimeFormatProvider, DateTimeStyles.None, out var result))
            {
                return result;
            }
            return null;
        }

        public object GetValue(int variableId)
        {
            return GetStringValue(variableId);
        }

        public abstract Dictionary<int, object> GetValues(params int[] varIds);

        public Dictionary<int, object> GetValues(List<int> varIds)
        {
            return GetValues(varIds.ToArray());
        }

        public void SetValue(int variableId, object value)
        {
            SetValue(new Dictionary<int, object> { { variableId, value } });
        }

        public abstract void SetValue(Dictionary<int, object> dataDict);

        public void WriteData(int variableId, object value)
        {
            WriteData(new Dictionary<int, object> { { variableId, value } });
        }

        public abstract void WriteData(Dictionary<int, object> dataDict);

        public abstract void RefreshData(List<int> variableIds);

        public void RefreshData(params int[] variableIds)
        {
            RefreshData(variableIds.ToList());
        }

        public abstract void SetAttentionVariableValue(int variableId, object value);

        public abstract string GetAttentionVariableValue(int variableId);

        public Dictionary<int, string> GetAttentionVariableValues(List<int> variableIds)
        {
            return variableIds.ToDictionary((int k) => k, (int v) => GetAttentionVariableValue(v));
        }
    }
}


