using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.Base.Log;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
    internal class ModuleManager : ISingleton<ModuleManager>

    {



        private readonly Dictionary<Type, ModuleBase> _modules;

        private Stopwatch _sw = new Stopwatch();

        public ModuleManager()
        {
            _modules = new Dictionary<Type, ModuleBase>();
        }

        public void AddModule(ModuleBase module)
        {
            _modules.Add(module.GetType(), module);
        }

        public T GetModule<T>() where T : ModuleBase
        {
            if (_modules.ContainsKey(typeof(T)))
            {
                return (T)_modules[typeof(T)];
            }
            return null;
        }

        public void Start()
        {
            foreach (ModuleBase value in _modules.Values)
            {
                //if (value is DeviceRealPullCrystalModule)
                //{
                //    Console.WriteLine("DeviceRealPullCrystalModule:" + value.Enable);
                //}
                if (value.Enable)
                {
                    _sw.Restart();
                    try
                    {
                        value.StartWork();
                        _sw.Stop();
                        Log4Helper.Debug(string.Format("正常启动{0}用时：{1}ms", value.DisplayName, _sw.ElapsedMilliseconds));
                    }
                    catch (Exception ex)
                    {
                        _sw.Stop();
                        Log4Helper.Debug(string.Format("异常启动{0}用时：{1}ms", value.DisplayName, _sw.ElapsedMilliseconds));
                        Log4Helper.Error(value.DisplayName ?? "", ex);
                    }
                }
            }
        }

        public void Stop()
        {
            foreach (ModuleBase value in _modules.Values)
            {
                if (value.IsRun)
                {
                    Console.WriteLine(value.DisplayName);
                    value.StopWork();
                }
            }
        }
    }
}
