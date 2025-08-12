using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.Common
{
    internal class DataConvert
    {


        public static uint ToUInteger(object obj, uint defaultValue = 0u)
        {
            if (obj == null)
            {
                return defaultValue;
            }
            if (!uint.TryParse(obj.ToString(), out var result))
            {
                return defaultValue;
            }
            return result;
        }

        public static long ToLong(object obj, long defaultValue = 0L)
        {
            if (obj == null)
            {
                return defaultValue;
            }
            float result;
            if (obj.ToString().Contains("."))
            {
                return (long)(float.TryParse(obj.ToString(), out result) ? result : ((float)defaultValue));
            }
            if (!long.TryParse(obj.ToString(), out var result2))
            {
                return defaultValue;
            }
            return result2;
        }

        public static int ToInteger(object obj, int defaultValue = 0)
        {
            if (obj == null)
            {
                return defaultValue;
            }
            float result;
            if (obj.ToString().Contains("."))
            {
                return (int)(float.TryParse(obj.ToString(), out result) ? result : ((float)defaultValue));
            }
            if (!int.TryParse(obj.ToString(), out var result2))
            {
                return defaultValue;
            }
            return result2;
        }

        public static bool ToBoolean(object obj, bool defaultValue = false)
        {
            if (obj == null)
            {
                return defaultValue;
            }
            if (bool.TryParse(obj.ToString(), out var result))
            {
                return result;
            }
            if (obj.ToString().Equals("1"))
            {
                return true;
            }
            return !result.ToString().Equals("0") && defaultValue;
        }

        public static float ToFloat(object obj, float defaultValue = 0f)
        {
            if (obj == null)
            {
                return defaultValue;
            }
            if (!float.TryParse(obj.ToString(), out var result))
            {
                return defaultValue;
            }
            return result;
        }

        public static double ToDouble(object obj, double defaultValue = 0.0)
        {
            if (obj == null)
            {
                return defaultValue;
            }
            if (!double.TryParse(obj.ToString(), out var result))
            {
                return defaultValue;
            }
            return result;
        }

        public static double ToDouble(object obj, int accuarcy, double defaultValue = 0.0)
        {
            if (obj == null)
            {
                return defaultValue;
            }
            double result = (double.TryParse(obj.ToString(), out result) ? result : defaultValue);
            return Math.Round(result, accuarcy);
        }

        public static DateTime ToDateTime(object obj, DateTime defaultValue = default(DateTime))
        {
            if (obj == null)
            {
                return defaultValue;
            }
            if (!DateTime.TryParse(obj.ToString(), out var result))
            {
                return defaultValue;
            }
            return result;
        }

        public static string ToString(object obj, string defaultValue = "")
        {
            if (obj == null)
            {
                return defaultValue;
            }
            return obj.ToString();
        }

        public static string ListToString<T>(IEnumerable<T> lst, string joinStr)
        {
            if (lst == null)
            {
                return string.Empty;
            }
            return string.Join(joinStr, lst);
        }

        public static string ToString<T, V>(Dictionary<T, V> dict)
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (KeyValuePair<T, V> item in dict)
            {
                stringBuilder.AppendFormat("[{0}]:[{1}];", item.Key, item.Value);
            }
            stringBuilder.AppendLine();
            return stringBuilder.ToString();
        }

        //public static object ChangedType(object obj, Type type)
        //{
        //    return Type.GetTypeCode(type) switch
        //    {
        //        TypeCode.Int32 => ToInteger(obj),
        //        TypeCode.Single => ToFloat(obj),
        //        TypeCode.Double => ToDouble(obj),
        //        TypeCode.String => ToString(obj),
        //        TypeCode.Boolean => ToBoolean(obj),
        //        TypeCode.DateTime => ToDateTime(obj),
        //        _ => null,
        //    };
        //}

        public static bool IsBoolean(string value)
        {
            bool result;
            return bool.TryParse(value, out result);
        }
    }
}
