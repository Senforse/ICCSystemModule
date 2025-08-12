using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.DBAccess.Redis;
using ZHJT.ICCSystem.ServiceModule.Base.Interface;
using ZHJT.ICCSystem.ServiceModule.Common;
using Newtonsoft.Json;

namespace ZHJT.ICCSystem.ServiceModule.Data
{
    internal class RedisDeviceModule : DeviceModuleBase
    {

        private string _deviceKey;

        public override bool IsOnline
        {
            get
            {
                RedisValue redisValue = RedisClient.DefaultClient.Db.HashGet("OnlineStatus", base.DeviceId);
                if (!redisValue.IsNullOrEmpty)
                {
                    return (bool)redisValue;
                }
                return false;
            }
        }

        public RedisDeviceModule(int deviceId, IDataParamVarId paramVarId)
            : base(deviceId, paramVarId)
        {
            //_deviceKey = "Device" + deviceId;
            _deviceKey =  deviceId.ToString();
        }

        public override bool ContainAlarm(int alarmVarId)
        {
            //return RedisClient.DefaultClient.Db.HashExists(string.Format("Alarm{0}", base.DeviceId), alarmVarId);
            return RedisClient.DefaultClient.Db.HashExists(string.Format("AlarmPoints{0}", base.DeviceId), alarmVarId);
        }

        public override void SetAttentionVariableValue(int variableId, object value)
        {
            RedisClient.DefaultClient.Db.HashSet("ServerAttentionVariable" + base.DeviceId, variableId, value.ToString());
        }

        public override string GetAttentionVariableValue(int variableId)
        {
            RedisValue redisValue = RedisClient.DefaultClient.Db.HashGet("ServerAttentionVariable" + base.DeviceId, variableId);
            if (redisValue.IsNullOrEmpty)
            {
                return string.Empty;
            }
            return redisValue;
        }

        public override Dictionary<int, DateTime> GetCurrentAlarms()
        {
            //HashEntry[] array = RedisClient.DefaultClient.Db.HashGetAll("Alarm" + base.DeviceId);
            HashEntry[] array = RedisClient.DefaultClient.Db.HashGetAll("AlarmPoints" + base.DeviceId);
            if (array != null)
            {
                return array.ToDictionary((HashEntry k) => DataConvert.ToInteger(k.Name), (HashEntry v) => DataConvert.ToDateTime(v.Value));
            }
            return null;
        }

        public override string GetStringValue(int variableId)
        {
            RedisValue redisValue = RedisClient.DefaultClient.Db.HashGet(_deviceKey, variableId);
            if (redisValue.IsNullOrEmpty)
            {
                return string.Empty;
            }
            return redisValue;
        }

        public override Dictionary<int, string> GetStringValues(params int[] varIds)
        {
            Dictionary<int, string> dictionary = new Dictionary<int, string>();
            if (varIds == null || varIds.Length == 0)
            {
                return dictionary;
            }
            RedisValue[] array = new RedisValue[varIds.Length];
            for (int i = 0; i < varIds.Length; i++)
            {
                array[i] = varIds[i];
            }
            RedisValue[] array2 = RedisClient.DefaultClient.Db.HashGet(_deviceKey, array);
            for (int j = 0; j < varIds.Length; j++)
            {
                if (!dictionary.ContainsKey(varIds[j]))
                {
                    dictionary.Add(varIds[j], array2[j].HasValue ? array2[j].ToString() : string.Empty);
                }
            }
            return dictionary;
        }

        public override Dictionary<int, object> GetValues(params int[] varIds)
        {
            Dictionary<int, object> dictionary = new Dictionary<int, object>();
            if (varIds == null || varIds.Length == 0)
            {
                return dictionary;
            }
            RedisValue[] array = new RedisValue[varIds.Length];
            for (int i = 0; i < varIds.Length; i++)
            {
                array[i] = varIds[i];
            }
            RedisValue[] array2 = RedisClient.DefaultClient.Db.HashGet(_deviceKey, array);
            for (int j = 0; j < varIds.Length; j++)
            {
                if (!dictionary.ContainsKey(varIds[j]))
                {
                    dictionary.Add(varIds[j], array2[j].HasValue ? array2[j].ToString() : string.Empty);
                }
            }
            return dictionary;
        }

        public List<string> GetValueList(List<int> varIds)
        {
            List<string> list = new List<string>();
            if (varIds == null || varIds.Count == 0)
            {
                return list;
            }
            RedisValue[] array = new RedisValue[varIds.Count];
            for (int i = 0; i < varIds.Count; i++)
            {
                array[i] = varIds[i];
            }
            RedisValue[] array2 = RedisClient.DefaultClient.Db.HashGet(_deviceKey, array);
            for (int j = 0; j < varIds.Count; j++)
            {
                list.Add(array2[j].HasValue ? array2[j].ToString() : string.Empty);
            }
            return list;
        }

        public override void RefreshData(List<int> variableIds)
        {
            RefreshDataModel value = new RefreshDataModel
            {
                deviceid = base.DeviceId,
                data = variableIds
            };
            RedisClient.DefaultClient.Db.Publish("RequestRefreshData", JsonConvert.SerializeObject(value));
        }

        public override void SetValue(Dictionary<int, object> dataDict)
        {
            RedisClient.DefaultClient.Db.HashSet(_deviceKey, dataDict.Select((KeyValuePair<int, object> p) => new HashEntry(p.Key, (p.Value == null) ? "" : p.Value.ToString())).ToArray());
        }

        public void SetCache(RedisValue field, RedisValue value)
        {
            RedisClient.DefaultClient.Db.HashSet(_deviceKey, field, value);
        }

        public string GetCache(RedisValue field)
        {
            return RedisClient.DefaultClient.Db.HashGet(_deviceKey, field);
        }

        public override void WriteData(Dictionary<int, object> dataDict)
        {
            WriteDataModel value = new WriteDataModel
            {
                deviceid = base.DeviceId,
                data = dataDict
            };
            RedisClient.DefaultClient.Db.PublishAsync("RequestWriteData", JsonConvert.SerializeObject(value));
        }

        public override string GetOtherValue(string fieldName)
        {
            RedisValue redisValue = RedisClient.DefaultClient.Db.HashGet(_deviceKey, fieldName);
            if (redisValue.IsNullOrEmpty)
            {
                return null;
            }
            return redisValue;
        }
    }
}
