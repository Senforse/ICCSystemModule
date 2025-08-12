using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.Common
{
    public static class IniHelper
    {
        [DllImport("kernel32", CharSet = CharSet.Ansi)]
        private static extern int GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefault, StringBuilder lpReturnedString, int nSize, string lpFileName);

        [DllImport("kernel32", CharSet = CharSet.Ansi)]
        private static extern int WritePrivateProfileString(string lpApplicationName, string lpKeyName, string lpString, string lpFileName);

        public static string Read(string section, string key, string def, string filePath)
        {
            StringBuilder stringBuilder = new StringBuilder(4096);
            GetPrivateProfileString(section, key, def, stringBuilder, 4096, filePath);
            return stringBuilder.ToString();
        }

        public static string Read(object section, object key, object def, string filePath)
        {
            return Read(section.ToString(), key.ToString(), def.ToString(), filePath);
        }

        public static int Write(string section, string key, string value, string filePath)
        {
            CheckPath(filePath);
            return WritePrivateProfileString(section, key, value, filePath);
        }

        public static int Write(object section, object key, object value, string filePath)
        {
            return Write(section.ToString(), key.ToString(), value.ToString(), filePath);
        }

        private static void CheckPath(string filePath)
        {
            string directoryName = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directoryName))
            {
                Directory.CreateDirectory(directoryName);
            }
            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
            }
        }

        public static int DeleteSection(string section, string filePath)
        {
            return Write(section, null, null, filePath);
        }

        public static int DeleteKey(string section, string key, string filePath)
        {
            return Write(section, key, null, filePath);
        }
    }
}
