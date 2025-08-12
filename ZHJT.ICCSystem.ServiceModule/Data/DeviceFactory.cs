using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;
using ZHJT.ICCSystem.Base.DBAccess.Redis;
using ZHJT.ICCSystem.ServiceModule.Common;
using Newtonsoft.Json;

namespace ZHJT.ICCSystem.ServiceModule.Data
{
    internal class DeviceFactory: DataModuleBase
    {

        private static DeviceFactory _instance;

        public static DeviceFactory Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new DeviceFactory();
                }
                return _instance;
            }
        }

        public DeviceFactory()
        {
            foreach (var deviceId in ISingleton<DataCenter>.Instance.deviceIds)
            {
                AddDeviceModule(new RedisDeviceModule(deviceId, this));
            }
        }

        public DeviceFactory(List<DeviceModuleBase> deviceModules)
            : base(deviceModules)
        {
        }

        protected override void InitAlarmGenerated()
        {
            RedisClient.DefaultClient.Subscriber.SubscribeAsync("AlarmGenerated", delegate (RedisChannel channel, RedisValue message)
            {
                string[] array = message.ToString().Split('-');
                int num = DataConvert.ToInteger(array[0]);
                int alarmId = DataConvert.ToInteger(array[1]);
                bool state = DataConvert.ToBoolean(array[2]);
                if (base.DeviceModules.ContainsKey(num))
                {
                    GetDevice(num).OnAlarmGenerated(alarmId, state);
                }
            });
        }

        protected override void InitGrowthDataGenerated()
        {
            RedisClient.DefaultClient.Subscriber.SubscribeAsync("GrowthData", delegate (RedisChannel channel, RedisValue message)
            {
                OnGrowthDataGenerated(JsonConvert.DeserializeObject<List<RunRecord>>(message));
            });
        }

        protected override void InitNewLotGenerated()
        {
            RedisClient.DefaultClient.Subscriber.SubscribeAsync("StartNewLot", delegate (RedisChannel channel, RedisValue message)
            {
                int num = DataConvert.ToInteger(message);
                if (base.DeviceModules.ContainsKey(num))
                {
                    GetDevice(num).OnNewLotGenerated();
                }
            });
        }

        protected override void InitOnlineStatusChanged()
        {
            RedisClient.DefaultClient.Subscriber.SubscribeAsync("OnlineChanged", delegate (RedisChannel channel, RedisValue message)
            {
                string[] array = message.ToString().Split('-');
                int num = DataConvert.ToInteger(array[0]);
                bool state = DataConvert.ToBoolean(array[1]);
                if (base.DeviceModules.ContainsKey(num))
                {
                    GetDevice(num).OnOnlineStatusChanged(state);
                }
            });
        }

        public override void SaveCache(string key, string value)
        {
            RedisClient.DefaultClient.Db.StringSet(key, value);
        }

        public override void SaveCache(string key, string field, string value)
        {
            RedisClient.DefaultClient.Db.HashSet(key, field, value);
        }

        public override string GetCache(string key)
        {
            return RedisClient.DefaultClient.Db.StringGet(key);
        }

        public override string GetCache(string key, string field)
        {
            return RedisClient.DefaultClient.Db.HashGet(key, field);
        }
    }
}
