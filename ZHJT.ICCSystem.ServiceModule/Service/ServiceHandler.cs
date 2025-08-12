using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Compilation;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.Modules;


namespace ZHJT.ICCSystem.ServiceModule.Service
{
    internal class ServiceHandler : ISingleton<ServiceHandler>
    {
        protected static bool isConsumeing_AttentionIds = false;
        private RedisService redisService = RedisService.instance;
        private DataCenter dataCenter;

        public void init()
        {
            //配置数据初始化
            dataCenter = ISingleton<DataCenter>.Instance;
            ConfigurationFile configurationFile = new ConfigurationFile();
            //初始化模块
        }

        public void Start()
        {
            //RefreshCacheData();
            DeviceFactory.Instance.StartWork();
            LoadModule();
            ISingleton<ModuleManager>.Instance.Start();
            //ISingleton<ServerManager>.Instance.StartWork();

            StartConsumer();

            StartSubscriber();
        }

        private void StartConsumer()
        {
            Thread thread = new Thread(AttentionIdsQueueconsumer);
            thread.IsBackground = true;
            thread.Start();
        }
        private void StartSubscriber()
        {

            redisService.RegisterSubscriberEvent("VarianalChanged", (channel, message) =>
            {

                //加入队列
                ISingleton<DataCenter>.Instance.attentionIdsQueue.Enqueue(message);
                //通知主线程
                if (!isConsumeing_AttentionIds)
                {
                    DataCenter.attentionIdsChangedEvent.Set();
                }

            });
        }


        public void Stop()
        {
            //取消订阅
            //redisService.UnRegisterSubscriberEvent("VarianalChanged");
            //停止消费

            //停止模块
            ISingleton<ModuleManager>.Instance.Stop();
            //释放设备资源
        }

        protected void AttentionIdsQueueconsumer()
        {
            while (true)
            {
                try
                {
                    if (ISingleton<DataCenter>.Instance.attentionIdsQueue.Count == 0)
                    {
                        isConsumeing_AttentionIds = false;
                        DataCenter.attentionIdsChangedEvent.WaitOne();
                        continue;
                    }


                    while (ISingleton<DataCenter>.Instance.attentionIdsQueue.TryDequeue(out string changeInfo))
                    {


                        isConsumeing_AttentionIds = true;

                        Console.WriteLine(changeInfo);

                        Span<string> data = changeInfo.Split('|');

                        if (data.Length == 4)
                        {
                            //string deviceId = data[0];
                            if (int.TryParse(data[0], out int deviceId))
                            {
                                //获取到对应的设备对象
                                DeviceModuleBase d = DeviceFactory.Instance.GetDevice(deviceId);
                                if (d != null)
                                {
                                    int.TryParse(data[1], out int varId);

                                    d.PublishVariables(varId, data[2], data[3]);
                                }
                                else
                                {
                                    Console.WriteLine($"{deviceId}设备不存在");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"{data[0]}不是数字");
                            }

                        }





                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }



        private void LoadModule()
        {
            //ISingleton<ModuleManager>.Instance.AddModule(new AutoModeSelectModule());
            ISingleton<ModuleManager>.Instance.AddModule(new CraftParamByCsvModule());
            ISingleton<ModuleManager>.Instance.AddModule(new CrystalParamControl());
            ISingleton<ModuleManager>.Instance.AddModule(new DiameterWeightControl());
            //ISingleton<ModuleManager>.Instance.AddModule(new DryPumpModule());//写报警值，订阅接口
            //ISingleton<ModuleManager>.Instance.AddModule(new HistoryDataModule());//时序库实现
            ISingleton<ModuleManager>.Instance.AddModule(new LotModule());
            //ISingleton<ModuleManager>.Instance.AddModule(new PlcOnlineCheckModule());//已在主程序中实现 ys
            //ISingleton<ModuleManager>.Instance.AddModule(new SopHttpModule());
            ISingleton<ModuleManager>.Instance.AddModule(new ThresholdAlarmModule());
            //ISingleton<ModuleManager>.Instance.AddModule(new BrokenStatisticsModule());
            ISingleton<ModuleManager>.Instance.AddModule(new DeviceRealPullCrystalModule());
            //ISingleton<ModuleManager>.Instance.AddModule(new WorkTimeModul());
            //ISingleton<ModuleManager>.Instance.AddModule(new RealDataModule());
            ISingleton<ModuleManager>.Instance.AddModule(new RealDataModule2());
            //ISingleton<ModuleManager>.Instance.AddModule(new RealDataOfClientModule());
            //ISingleton<ModuleManager>.Instance.AddModule(new RealDataOfCoreModule());
            //ISingleton<ModuleManager>.Instance.AddModule(new AlarmLogModule());//已在主程序中实现 ys
            //ISingleton<ModuleManager>.Instance.AddModule(new GrowthDataModule());//已在主程序中实现 ys
            //ISingleton<ModuleManager>.Instance.AddModule(new ChartDataModule());
            ISingleton<ModuleManager>.Instance.AddModule(new ParamHandleModule());//拉晶数据记录模块
            //ISingleton<ModuleManager>.Instance.AddModule(new ManualSetSubModeModule());
            //ISingleton<ModuleManager>.Instance.AddModule(new OutputModule());
            //ISingleton<ModuleManager>.Instance.AddModule(new RunProcessDataModule());
            //ISingleton<ModuleManager>.Instance.AddModule(new SopAutomationModule());
            //ISingleton<ModuleManager>.Instance.AddModule(new RefreshStateVarIdControl());
            //ISingleton<ModuleManager>.Instance.AddModule(new LotRealDataModule());
        }
    }
}
