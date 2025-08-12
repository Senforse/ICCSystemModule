using System;
using ZHJT.ICCSystem.Base.Log;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Common;


namespace ZHJT.ICCSystem.ServiceModule.Modules
{
    public class PlcOnlineCheckModule : ModuleBase
    {
        private int _checkInterval;
        private readonly string ONLINE_CHECK_CHANNEL="DeviceOnlineStatus";

        private readonly string luaScript_checkUpdateTime =
            @"
            local key = KEYS[1]
            local field = ARGV[1]
            local new_value = ARGV[2]
            local channel = ARGV[3]

            local old_value = redis.call('HGET', key, field)

            if old_value ~= new_value then
                redis.call('HSET', key, field, new_value)
                redis.call('PUBLISH', channel, key .. '|' .. field .. '|' .. (old_value or 'nil') .. '|' .. new_value)
                return 1
            end
            return 0";

        public override string EnableConfigName
        {
            get
            {
                return "EnablePlcOnlineCheck";
            }
        }

        public override string DisplayName
        {
            get
            {
                return "plc在线状态检测";
            }
        }

        public override bool Enable
        {
            get
            {
                return true;
            }
        }

        public override void StartWork()
        {
            base.StartWork();
            _checkInterval = DataConvert.ToInteger(ConfigurationHelper.GetValueOfAppSettings("PlcOnlineCheckInterval", "10"));
            Log4Helper.Debug("PlcOnlineCheckInterval=" + _checkInterval);

            StartSingleTimer(TimeSpan.FromSeconds(10.0), delegate
            {
                //HashEntry[] array = RedisClient.DefaultClient.Db.HashGetAll("PLCOnlineStatus");
                
                //for (int i = 0; i < array.Length; i++)
                //{
                //    HashEntry hashEntry = array[i];
                //    int deviceId = (int)hashEntry.Name;
                //    bool status  = bool.Parse(hashEntry.Value.ToString().ToLower());

                //    //var result = (int)RedisClient.DefaultClient.Db.ScriptEvaluate(luaScript_checkUpdateTime,
                //    //             new RedisKey[] { deviceId.ToString() },
                //    //             new RedisValue[] { "80000", DateTime.Now.ToString("YYYY-MM-dd HH:mm:ss"), _checkInterval });
                //    string lasttimestr = RedisClient.DefaultClient.Db.HashGet(deviceId.ToString(),"80000");
                //    DateTime lastTime = DateTime.Parse(lasttimestr);
                //    DateTime nowTime = DateTime.Now;
                //    int diff = (int)(nowTime - lastTime).TotalSeconds;
                //    bool Offline = diff > _checkInterval;
                 
                //    if (Offline || !status)
                //    {
                //        DeviceFactory.Instance.SetValue(deviceId, 11102, Offline);
                //        //RedisClient.DefaultClient.Db.HashSet("DeviceOnline" , deviceId, "false");

                //        RedisClient.DefaultClient.Db.ScriptEvaluate(luaScript_checkUpdateTime,
                //                 new RedisKey[] { "DeviceOnline" },
                //                 new RedisValue[] { deviceId.ToString(), "false",  ONLINE_CHECK_CHANNEL });

                       

                //    }
                //    else
                //    {
                //        DeviceFactory.Instance.SetValue(deviceId, 11102, !Offline);
                //        //RedisClient.DefaultClient.Db.HashSet("DeviceOnline" , deviceId, "true");

                //        RedisClient.DefaultClient.Db.ScriptEvaluate(luaScript_checkUpdateTime,
                //                new RedisKey[] { "DeviceOnline" },
                //                new RedisValue[] { deviceId.ToString(), "true", ONLINE_CHECK_CHANNEL });
                //    }
                
                //}
            });
        }
    }
}
