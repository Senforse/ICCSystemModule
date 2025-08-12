using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ZHJT.ICCSystem.ServiceModule.Base.Interface;
using ZHJT.ICCSystem.ServiceModule.EventArgs;


namespace ZHJT.ICCSystem.ServiceModule.Data
{
    public abstract class DataModuleBase : IDataParamVarId
    {


        private Dictionary<int, DeviceModuleBase> _deviceModules;

        private List<int> _attentionVarIds;

        private Thread _checkVariableThread;

        private Stopwatch _checkVariableSw = new Stopwatch();

        public Dictionary<int, DeviceModuleBase> DeviceModules => _deviceModules;

        public TimeSpan AttentionCheckInterval { get; set; } = TimeSpan.FromSeconds(1.0);


        public virtual int ModeVarId => 101;

        public virtual int SubModeVarId => 4647;

        public virtual int LotNoVarId => 1196;

        public List<int> DeviceIds => DeviceModules.Keys.ToList();

        public int RecipeNameVarId => 1417;

        public event EventHandler<MsgEventArgs> OnCheckMessageGenerated;

        public event EventHandler<GrowthDataGeneratedEventArgs> GrowthDataGenerated;

        public DeviceModuleBase GetDevice(int deviceId)
        {
            if (_deviceModules.ContainsKey(deviceId))
            {
                return _deviceModules[deviceId];
            }
            return null;
        }

        public DataModuleBase()
        {
            _attentionVarIds = new List<int>();
            _deviceModules = new Dictionary<int, DeviceModuleBase>();
            AddAttentionVarId(ModeVarId, SubModeVarId, LotNoVarId);
            //_checkVariableThread = new Thread(CheckVariable);
        }

        private void CheckVariable()
        {
            while (true)
            {
                _checkVariableSw.Restart();
                try
                {
                    foreach (DeviceModuleBase value in DeviceModules.Values)
                    {
                        value.RefreshAttentionVariables(_attentionVarIds);
                    }
                    _checkVariableSw.Stop();
                    this.OnCheckMessageGenerated?.Invoke(this, new MsgEventArgs("用时" + _checkVariableSw.ElapsedMilliseconds));
                }
                catch (Exception ex)
                {
                    _checkVariableSw.Stop();
                    this.OnCheckMessageGenerated?.Invoke(this, new MsgEventArgs("用时{0}\r\n{1}", _checkVariableSw.ElapsedMilliseconds, ex));
                    //Log4Helper.Error("CheckVariable", ex);
                }
                finally
                {
                    Thread.Sleep((int)AttentionCheckInterval.TotalMilliseconds);
                }
            }
        }

        public DataModuleBase(List<DeviceModuleBase> deviceModules)
        {
            foreach (DeviceModuleBase deviceModule in deviceModules)
            {
                AddDeviceModule(deviceModule);
            }
        }

        public void AddDeviceModule(DeviceModuleBase module)
        {
            if (DeviceModules.ContainsKey(module.DeviceId))
            {
                DeviceModules[module.DeviceId] = module;
            }
            else
            {
                DeviceModules.Add(module.DeviceId, module);
            }
        }

        protected abstract void InitAlarmGenerated();

        protected abstract void InitNewLotGenerated();

        protected abstract void InitGrowthDataGenerated();

        protected abstract void InitOnlineStatusChanged();

        public virtual void StartWork()
        {
            InitAlarmGenerated();
            InitNewLotGenerated();
            InitGrowthDataGenerated();
            InitOnlineStatusChanged();
            //_checkVariableThread.Start();
        }

        public virtual void StopWork()
        {
            //_checkVariableThread.Abort();
        }

        protected void OnGrowthDataGenerated(List<RunRecord> records)
        {
            this.GrowthDataGenerated?.Invoke(this, new GrowthDataGeneratedEventArgs(records));
        }

        public void SetValue(int deviceId, int variableId, object value)
        {
            SetValue(deviceId, new Dictionary<int, object> { { variableId, value } });
        }

        public void SetValue(int deviceId, Dictionary<int, object> dataDict)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                DeviceModules[deviceId].SetValue(dataDict);
            }
        }

        public void WriteData(int devceId, int variableId, object value)
        {
            WriteData(devceId, new Dictionary<int, object> { { variableId, value } });
        }

        public void WriteData(int deviceId, Dictionary<int, object> dataDict)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                DeviceModules[deviceId].WriteData(dataDict);
            }
        }

        public void RefreshData(int deviceId, List<int> variableIds)
        {
            RefreshData(deviceId, variableIds.ToArray());
        }

        public void RefreshData(int deviceId, params int[] variableIds)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                DeviceModules[deviceId].RefreshData(variableIds);
            }
        }

        public void AddAttentionVarId(params int[] variableIds)
        {
            AddAttentionVarId(variableIds.ToList());
        }

        public void AddAttentionVarId(List<int> variableIds)
        {
            foreach (int variableId in variableIds)
            {
                if (!_attentionVarIds.Contains(variableId))
                {
                    _attentionVarIds.Add(variableId);
                }
            }
        }

        public List<int> GetDeviceIdByAlarm(int alarmVarId)
        {
            return (from p in DeviceModules
                    where p.Value.ContainAlarm(alarmVarId)
                    select p.Key).ToList();
        }

        public bool GetBooleanValue(int deviceId, int variableId)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                return DeviceModules[deviceId].GetBooleanValue(variableId);
            }
            return false;
        }

        public double GetDoubleValue(int deviceId, int variableId)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                return DeviceModules[deviceId].GetDoubleValue(variableId);
            }
            return 0.0;
        }

        public float GetFloatValue(int deviceId, int variableId)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                return DeviceModules[deviceId].GetFloatValue(variableId);
            }
            return 0f;
        }

        public int GetIntegetValue(int deviceId, int variableId)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                return DeviceModules[deviceId].GetIntegetValue(variableId);
            }
            return 0;
        }

        public string GetLotNo(int deviceId)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                return DeviceModules[deviceId].LotNo;
            }
            return string.Empty;
        }

        public int GetMode(int deviceId)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                return DeviceModules[deviceId].ModeId;
            }
            return -1;
        }

        public string GetRecipeName(int deviceId)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                return DeviceModules[deviceId].RecipeName;
            }
            return string.Empty;
        }

        public string GetStringValue(int deviceId, int variableId)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                return DeviceModules[deviceId].GetStringValue(variableId);
            }
            return string.Empty;
        }

        public Dictionary<int, string> GetStringValues(int deviceId, params int[] varIds)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                return DeviceModules[deviceId].GetStringValues(varIds);
            }
            return null;
        }

        public Dictionary<int, string> GetStringValues(int deviceId, List<int> varIds)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                return DeviceModules[deviceId].GetStringValues(varIds);
            }
            return null;
        }

        public int GetSubMode(int deviceId)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                return DeviceModules[deviceId].SubMode;
            }
            return -1;
        }

        public DateTime? GetTimeValue(int deviceId, int variableId, string format = "")
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                return DeviceModules[deviceId].GetTimeValue(variableId, format);
            }
            return null;
        }

        public object GetValue(int deviceId, int variableId)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                return DeviceModules[deviceId].GetValue(variableId);
            }
            return null;
        }

        public Dictionary<int, object> GetValues(int deviceId, params int[] varIds)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                return DeviceModules[deviceId].GetValues(varIds);
            }
            return null;
        }

        public Dictionary<int, object> GetValues(int deviceId, List<int> varIds)
        {
            if (DeviceModules.ContainsKey(deviceId))
            {
                return DeviceModules[deviceId].GetValues(varIds);
            }
            return null;
        }

        public Dictionary<int, Dictionary<int, object>> GetValues(List<int> deviceIds, List<int> varIds)
        {
            return DeviceModules.Where((KeyValuePair<int, DeviceModuleBase> p) => deviceIds.Contains(p.Key)).ToDictionary((KeyValuePair<int, DeviceModuleBase> k) => k.Key, (KeyValuePair<int, DeviceModuleBase> v) => v.Value.GetValues(varIds));
        }

        public Dictionary<int, Dictionary<int, object>> GetValues(Dictionary<int, List<int>> deviceVarIdsDict)
        {
            return DeviceModules.Where((KeyValuePair<int, DeviceModuleBase> p) => deviceVarIdsDict.ContainsKey(p.Key)).ToDictionary((KeyValuePair<int, DeviceModuleBase> k) => k.Key, (KeyValuePair<int, DeviceModuleBase> v) => v.Value.GetValues(deviceVarIdsDict[v.Key]));
        }

        public abstract void SaveCache(string key, string value);

        public abstract void SaveCache(string key, string field, string value);

        public void SaveCache(string key, int deviceId, string value)
        {
            SaveCache(key, deviceId.ToString(), value);
        }

        public void SaveCache(string key, int deviceId, object value)
        {
            SaveCache(key, deviceId.ToString(), value.ToString());
        }

        public abstract string GetCache(string key);

        public abstract string GetCache(string key, string field);

        public string GetCache(string key, int deviceId)
        {
            return GetCache(key, deviceId.ToString());
        }
    }
}
