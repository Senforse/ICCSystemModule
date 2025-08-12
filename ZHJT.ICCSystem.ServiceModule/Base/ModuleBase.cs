using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Xml.Schema;
using ZHJT.ICCSystem.ServiceModule.EventArgs;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.Common;

namespace ZHJT.ICCSystem.ServiceModule.Base
{
    public abstract class ModuleBase :IModule
    {
        private readonly List<Timer> _singleTimers = new List<Timer>();

        public abstract string EnableConfigName { get; }

        public abstract string DisplayName { get; }

        public virtual bool Enable
        {
            get
            {
                return DataConvert.ToBoolean(ConfigurationHelper.GetValueOfAppSettings(EnableConfigName, "false"));
            }
        }

        public bool IsRun { get; protected set; }

        protected virtual List<int> CacheVarIds
        {
            get
            {
                return new List<int>();
            }
        }

        public event EventHandler<MsgEventArgs> MsgGenerated;

        public virtual void StartWork()
        {
            LoadCache();
            IsRun = true;
        }

        public virtual void StopWork()
        {
            IsRun = false;
            StopTimer();
            SaveCache();
        }

        protected void StartSingleTimer(TimeSpan interval, Action callback, bool isExecOnce = false)
        {
            Timer timer = new Timer(interval.TotalMilliseconds);
            timer.Elapsed += delegate
            {
                callback();
            };
            timer.AutoReset = !isExecOnce;
            timer.Enabled = true;
            _singleTimers.Add(timer);
        }

        protected void StopTimer()
        {
            foreach (Timer singleTimer in _singleTimers)
            {
                singleTimer.Enabled = false;
            }
        }

        protected virtual void LoadCache()
        {
        }

        protected virtual void SaveCache()
        {
        }

        protected void WriteData(int deviceId, Dictionary<int, object> writeDatas)
        {
            DeviceFactory.Instance.WriteData(deviceId, writeDatas);
        }

        protected void WriteDataAsyn(int deviceId, Dictionary<int, object> writeDatas)
        {
            Task.Run(delegate
            {
                WriteData(deviceId, writeDatas);
            });
        }

        protected void PublishData(int deviceId, Dictionary<int, object> publishDatas)
        {
            DeviceFactory.Instance.SetValue(deviceId, publishDatas);
        }

        protected void PublishDataAsyn(int deviceId, Dictionary<int, object> publishDatas)
        {
            Task.Factory.StartNew(delegate
            {
                PublishData(deviceId, publishDatas);
            });
        }

        protected void OnMsgGenerated(string format, params object[] strParams)
        {
            EventHandler<MsgEventArgs> msgGenerated = this.MsgGenerated;
            if (msgGenerated != null)
            {
                msgGenerated(this, new MsgEventArgs(format, strParams));
            }
        }

        protected virtual void OnTimerElapsed(ElapsedEventArgs e)
        {
        }
    }
}
