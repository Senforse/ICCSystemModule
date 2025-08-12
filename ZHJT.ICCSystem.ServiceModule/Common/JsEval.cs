using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.JScript;
using Microsoft.JScript.Vsa;

namespace ZHJT.ICCSystem.ServiceModule.Common
{
    public class JsEval
    {
        private static readonly object EvalLock = new object();

        public static VsaEngine Engine = VsaEngine.CreateEngine();

        public static int EvalToInteger(string statement)
        {
            return int.Parse(EvalToString(statement));
        }

        public static double EvalToDouble(string statement)
        {
            return double.Parse(EvalToString(statement));
        }

        public static string EvalToString(string statement)
        {
            return EvalToObject(statement).ToString();
        }

        public static bool EvalToBoolean(string statement)
        {
            return DataConvert.ToBoolean(EvalToObject(statement));
        }

        public static object EvalToObject(string jScript)
        {
            lock (EvalLock)
            {
                try
                {
                    return Eval.JScriptEvaluate(jScript, Engine);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("表达式错误：" + jScript + "\r\n" + ex.Message);
                    return null;
                }
            }
        }
    }
}
