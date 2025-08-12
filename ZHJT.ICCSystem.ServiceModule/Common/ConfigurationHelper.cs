using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.ServiceModel.Configuration;

namespace ZHJT.ICCSystem.ServiceModule.Common
{

    public class ConfigurationHelper
    {
        public static string GetValueOfAppSettings(string key, string defaultValue = "")
        {
            if (ConfigurationManager.AppSettings.AllKeys.Contains(key))
            {
                return ConfigurationManager.AppSettings[key];
            }
            return defaultValue;
        }

        public static bool SetValueOfAppSettings(string exePath, string key, string value)
        {
            try
            {
                Configuration configuration = ConfigurationManager.OpenExeConfiguration(AppDomain.CurrentDomain.BaseDirectory + $"\\{exePath}");
                if (!configuration.AppSettings.Settings.AllKeys.Contains(key))
                {
                    configuration.AppSettings.Settings.Add(key, value);
                }
                else
                {
                    configuration.AppSettings.Settings[key].Value = value;
                }
                configuration.Save();
                ConfigurationManager.RefreshSection("appSettings");
            }
            catch
            {
                return false;
            }
            return true;
        }

        public static void UpdateAddress(string startPath, string name, string address)
        {
            Configuration configuration = ConfigurationManager.OpenExeConfiguration(startPath);
            if (!(configuration.GetSection("system.serviceModel/client") is ClientSection clientSection))
            {
                return;
            }
            foreach (ChannelEndpointElement endpoint in clientSection.Endpoints)
            {
                if (endpoint.Name.Equals(name))
                {
                    endpoint.Address = new Uri(address);
                }
            }
            configuration.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("system.serviceModel");
        }
    }
}
