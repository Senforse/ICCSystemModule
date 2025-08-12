using log4net.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.Service;

namespace ZHJT.ICCSystem.ServiceModule
{
    internal class Program
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        //private RedisService redisService = RedisService.instance;
        static async Task Main(string[] args)
        {

            //服务初始化
    
            Console.WriteLine("ICCSystem Service Module is running...");


            //读取配置信息

            //启动服务
            //订阅redis消息
            ISingleton<ServiceHandler>.Instance.init();


            ISingleton<ServiceHandler>.Instance.Start();



            //处理消息
            // 异步等待，保持程序运行
            await Task.Delay(Timeout.Infinite);
            //while (true) ;
        }


    }
}
