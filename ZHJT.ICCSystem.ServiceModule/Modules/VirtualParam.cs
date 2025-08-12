using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.DBAccess.Redis;
using ZHJT.ICCSystem.ServiceModule.Common;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
    public class VirtualParam
    {
        public const string RealDiameterLength = "RealDiameterLength";

        public const string RealCrownLength = "RealCrownLength";

        public const string RealTailLength = "RealTailLength";

        public const string RealNeckLength = "RealNeckLength";

        public const string CanRecordPoly = "CanRecordPoly";

        private static string GetDeviceKey(int deviceId)
        {
            return "Device" + deviceId;
        }

        public static double GetRealDiameterLength(int deviceId)
        {
            return DataConvert.ToDouble(RedisClient.DefaultClient.Db.HashGet(GetDeviceKey(deviceId), "RealDiameterLength"));
        }

        public static float GetRealDiameterLengthF(int deviceId)
        {
            return DataConvert.ToFloat(RedisClient.DefaultClient.Db.HashGet(GetDeviceKey(deviceId), "RealDiameterLength"));
        }

        public static void SetRealDiameterLength(int deviceId, double value)
        {
            RedisClient.DefaultClient.Db.HashSet(GetDeviceKey(deviceId), "RealDiameterLength", value);
        }

        public static double GetRealCrownLength(int deviceId)
        {
            return DataConvert.ToDouble(RedisClient.DefaultClient.Db.HashGet(GetDeviceKey(deviceId), "RealCrownLength"));
        }

        public static float GetRealCrownLengthF(int deviceId)
        {
            return DataConvert.ToFloat(RedisClient.DefaultClient.Db.HashGet(GetDeviceKey(deviceId), "RealCrownLength"));
        }

        public static void SetRealCrownLength(int deviceId, double value)
        {
            RedisClient.DefaultClient.Db.HashSet(GetDeviceKey(deviceId), "RealCrownLength", value);
        }

        public static float GetRealTailLength(int deviceId)
        {
            return DataConvert.ToFloat(RedisClient.DefaultClient.Db.HashGet(GetDeviceKey(deviceId), "RealTailLength"));
        }

        public static void SetRealTailLength(int deviceId, double value)
        {
            RedisClient.DefaultClient.Db.HashSet(GetDeviceKey(deviceId), "RealTailLength", value);
        }

        public static double GetRealNeckLength(int deviceId)
        {
            return DataConvert.ToDouble(RedisClient.DefaultClient.Db.HashGet(GetDeviceKey(deviceId), "RealNeckLength"));
        }

        public static double GetRealNeckLengthF(int deviceId)
        {
            return DataConvert.ToFloat(RedisClient.DefaultClient.Db.HashGet(GetDeviceKey(deviceId), "RealNeckLength"));
        }

        public static void SetRealNeckLength(int deviceId, double value)
        {
            RedisClient.DefaultClient.Db.HashSet(GetDeviceKey(deviceId), "RealNeckLength", value);
        }

        public static bool GetCanRecordPoly(int deviceId)
        {
            return DataConvert.ToBoolean(RedisClient.DefaultClient.Db.HashGet(GetDeviceKey(deviceId), "CanRecordPoly"), true);
        }

        public static void SetCanRecordPoly(int deviceId, bool value)
        {
            RedisClient.DefaultClient.Db.HashSet(GetDeviceKey(deviceId), "CanRecordPoly", value);
        }
    }
}
