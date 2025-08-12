using System;
using System.Collections.Generic;
using ZHJT.ICCSystem.ServiceModule.Common;

namespace ZHJT.ICCSystem.ServiceModule.Data
{
    public static class GlobalVariable
    {
        //public static SocketType SocketType = SocketType.WCF;

        public static int CheckPlcOfflineInterval = 10;

        public static string BackupFilePath = AppDomain.CurrentDomain.BaseDirectory + "\\Config\\Backup.ini";

        public static string RefreshStateBackupFilePath = AppDomain.CurrentDomain.BaseDirectory + "\\Config\\RefreshStateBackup.ini";

        public static string RefreshStateStr = ConfigurationHelper.GetValueOfAppSettings("RefreshStateStr", "45,48,0,600,900");

        public static float Zero = 1E-11f;

        public static List<int> DiameterToBrokenLst { get; set; } = new List<int> { 0, 23, 29, 43, 51, 55, 58 };


        //public static UserInfo LogonUserInfo { get; set; }

        public static List<int> CurrentDeviceIds { get; set; }
    }
}
