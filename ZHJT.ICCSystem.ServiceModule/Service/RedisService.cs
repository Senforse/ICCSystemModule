using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.DBAccess.Redis;
using log4net;
using StackExchange.Redis;

namespace ZHJT.ICCSystem.ServiceModule.Service
{
    internal class RedisService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(RedisService));
        private static readonly string UI_POINTS_KEY_PREFIX = "UIPoints";
        private RedisManager redisManager;


        private static RedisService _instance;
        private static readonly object lockobj = new object();
        public static RedisService instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (lockobj)
                    {
                        if (_instance == null)
                        {

                            _instance = new RedisService();
                        }
                    }
                }

                return _instance;
            }
        }
        private RedisService()
        {
            redisManager = RedisManager.instance;
        }

        public Dictionary<int, object> GetUIPointsDataFromRedis(int deviceId)
        {


            Dictionary<int, object> keyValuePairs =

            redisManager._redisClient.dbClient.HashGetAll(UI_POINTS_KEY_PREFIX + deviceId.ToString()).ToDictionary(x => int.Parse(x.Name), x => (object)x.Value);

            return keyValuePairs;
        }
        public void RegisterSubscriberEvent(RedisChannel channel, Action<RedisChannel, RedisValue> handler)
        {
            redisManager._redisClient.subScriber.Subscribe(channel, handler);

        }
    }
}
