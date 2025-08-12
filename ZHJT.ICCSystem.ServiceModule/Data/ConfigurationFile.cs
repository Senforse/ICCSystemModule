using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.ServiceModule.Common;

namespace ZHJT.ICCSystem.ServiceModule.Data
{
    internal class ConfigurationFile
    {

        public ConfigurationFile()
        {
            cfgBaseInfo();
        }
        public static string[] getIpDevice()
        {
            string settingValue = ConfigurationManager.AppSettings["ServerDevices"];
            if (!string.IsNullOrEmpty(settingValue))
            {
                return settingValue.Split(';').Where(s => !string.IsNullOrEmpty(s)).ToArray();

            }
            else return null;
        }

        private void cfgBaseInfo()
        {
            try
            {
                string[] servers = getIpDevice();
                if (servers != null && servers.Length > 0)
                {
                    ISingleton<DataCenter>.Instance.deviceIds = new int[servers.Length];
                    int idx = 0;
                    foreach (string item in servers)
                    {
                        if (!string.IsNullOrEmpty(item))
                        {
                            string[] info = item.Split(',');
                            int dvid = int.Parse(info[1]);

                            ISingleton<DataCenter>.Instance.deviceIds[idx++] = dvid;

                          
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                //log.Fatal(ex);
            }
        }
    }
}
