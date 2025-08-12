using System;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Common;
using TouchSocket.Sockets;
using TouchSocket.Core;
using TouchSocket.Http;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
    internal class RealDataModule2 : ModuleBase
    {
        private HttpService _service;

        public override string EnableConfigName
        {
            get
            {
                return "EnableRealData2";
            }
        }

        public override string DisplayName
        {
            get
            {
                return "实时数据模块2";
            }
        }

        public override void StartWork()
        {
            base.StartWork();
            IPHost iPHost = new IPHost(string.Format("0.0.0.0:{0}", ConfigurationHelper.GetValueOfAppSettings("RealDataPort", "16001")));
            _service = new HttpService();
            _service.Setup(new TouchSocketConfig().SetListenIPHosts(iPHost).ConfigureContainer(delegate (IContainer a)
            {
                a.AddFileLogger();
            }).ConfigurePlugins(delegate (IPluginsManager a)
            {
                a.Add<RealDataPlugin>();
            })).Start();
        }

        public override void StopWork()
        {
            base.StopWork();
            _service.Stop();
        }
    }
}
