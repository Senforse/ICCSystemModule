using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;
using ZHJT.ICCSystem.Base.DBAccess.Mysql;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.ServiceModule.Data;
using ZHJT.ICCSystem.ServiceModule.Common.Http;
using ZHJT.ICCSystem.Base.Log;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
    internal class DeviceRealPullCrystalModule : ModuleBase
    {

        private int _startHour = 8;

        private int _startMinute = 30;

        private HttpServic _httpServic;

        private List<DeviceRealPullCrystalGroupManager> _groups;

        public override string EnableConfigName
        {
            get
            {
                return "EnableDeviceRealPullCrystalManager";
            }
        }

        public override string DisplayName
        {
            get
            {
                return "实时断线数据模块";//断苞数据模块
            }
        }

        public List<Dictionary<string, string>> GetDatas()
        {
            return _groups.Select((DeviceRealPullCrystalGroupManager p) => p.GetJsonString()).ToList();
        }

        private DateTime GetCurrentStartTime()
        {
            DateTime now = DateTime.Now;
            DateTime dateTime = DateTime.Today.AddHours(_startHour).AddMinutes(_startMinute);
            if (now < dateTime)
            {
                return dateTime.AddHours(-12.0);
            }
            if (now > dateTime.AddHours(12.0))
            {
                return dateTime.AddHours(12.0);
            }
            return dateTime;
        }

        private void RefreshData()
        {
            DateTime startTime = GetCurrentStartTime();
            List<BrokenInfos> source = SqlSugarHelper.StationClient.AsQueryable().LeftJoin((StationEntity a, DeviceEntity b) => a.Id == b.StationId).LeftJoin((StationEntity a, DeviceEntity b, DevicerealPullCrystalDetailEntity c) => b.Id == c.DeviceId)
                .Where((StationEntity a, DeviceEntity b, DevicerealPullCrystalDetailEntity c) => c.RecordTime > startTime && c.RecordTime < ((DateTime)startTime).AddHours(12.0))
                .Select((StationEntity a, DeviceEntity b, DevicerealPullCrystalDetailEntity c) => new BrokenInfos
                {
                    StationName = a.Name,
                    DetailType = c.DetailType,
                    ProMode = c.ProMode,
                    Length = c.CrystalLength
                })
                .ToList();
            foreach (DeviceRealPullCrystalGroupManager group in _groups)
            {
                group.NeckAmount = source.Count((BrokenInfos p) => p.StationName.Equals(group.StationName) && p.DetailType == 1);
                group.CrownBrokenCount = source.Count((BrokenInfos p) => p.StationName.Equals(group.StationName) && p.DetailType == 2);
                group.DiameterMeltBackCount = source.Count((BrokenInfos p) => p.StationName.Equals(group.StationName) && p.DetailType == 3 && (p.ProMode == 0 || p.ProMode == 29 || p.Length < 300f));
                group.DiameterTakeOutCount = source.Count((BrokenInfos p) => p.StationName.Equals(group.StationName) && p.DetailType == 3 && p.Length >= 300f && (p.ProMode == 20 || p.ProMode == 23 || p.ProMode == 43 || p.ProMode == 51 || p.ProMode == 55 || p.ProMode == 58));
                group.DiameterWindUpCount = source.Count((BrokenInfos p) => p.StationName.Equals(group.StationName) && p.DetailType == 3 && p.ProMode == 12);
                group.NeckToManualCount = source.Count((BrokenInfos p) => p.StationName.Equals(group.StationName) && p.DetailType == 4);
                group.PolycrystallineCount = source.Count((BrokenInfos p) => p.StationName.Equals(group.StationName) && p.DetailType == 5);
                group.HangingMaterialCount = source.Count((BrokenInfos p) => p.StationName.Equals(group.StationName) && p.DetailType == 3 && p.ProMode == 43);
            }
        }

        public override void StartWork()
        {
            base.StartWork();
            Console.WriteLine("DeviceRealPullCrystalGroupManager");
            DeviceFactory.Instance.AddAttentionVarId(1274, 1278);
            _startHour = DataConvert.ToInteger(ConfigurationHelper.GetValueOfAppSettings("StartHour", "8"));
            _startMinute = DataConvert.ToInteger(ConfigurationHelper.GetValueOfAppSettings("StartMinute", "30"));
            _groups = new List<DeviceRealPullCrystalGroupManager>();
            Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
            foreach (DeviceEntity deviceConfig in InitEntity.Instance.DeviceConfigs)
            {
                if (!dictionary.ContainsKey(deviceConfig.StationId))
                {
                    dictionary.Add(deviceConfig.StationId, new List<int>());
                }
                dictionary[deviceConfig.StationId].Add(deviceConfig.Id);
            }
            foreach (KeyValuePair<int, List<int>> kvp in dictionary)
            {
                _groups.Add(new DeviceRealPullCrystalGroupManager(kvp.Value, InitEntity.Instance.StationConfigs.Find((StationEntity p) => p.Id == kvp.Key).DisplayName, _startHour, _startMinute));
            }
            StartSingleTimer(TimeSpan.FromSeconds(10.0), RefreshData);
            _httpServic = new HttpServic(16003, "dataprocess");
            _httpServic.OnGetResponse += _httpServic_OnGetResponse;
        }

        public override void StopWork()
        {
            _httpServic.StopWork();
            base.StopWork();
        }

        private string _httpServic_OnGetResponse(HttpListenerPostValue sender)
        {
            ResponseValue responseValue = new ResponseValue();
            if (string.IsNullOrEmpty(sender.ContentType) || sender.ContentType != "application/json")
            {
                responseValue.IsError = true;
                responseValue.Message = "违规的数据类型";
                return responseValue.ToString();
            }
            if (sender.HttpMethod != "POST")
            {
                responseValue.IsError = true;
                responseValue.Message = "违规的请求类型";
                return responseValue.ToString();
            }
            Dictionary<string, string> dataDict;
            string command = GetCommand(sender.DataString, out dataDict);
            if (string.IsNullOrEmpty(command))
            {
                responseValue.IsError = true;
                responseValue.Message = "command参数未识别";
                return responseValue.ToString();
            }
            if (command == "getrealpullcrystal")
            {
                responseValue.SetResult(_groups.Select((DeviceRealPullCrystalGroupManager p) => p.GetJsonString()));
                return responseValue.ToString();
            }
            return string.Empty;
        }

        private string GetCommand(string dataString, out Dictionary<string, string> dataDict)
        {
            try
            {
                dataDict = JsonConvert.DeserializeObject<Dictionary<string, string>>(dataString);
                return dataDict.ContainsKey("command") ? dataDict["command"] : string.Empty;
            }
            catch (Exception ex)
            {
                Log4Helper.Error("IsMatchCommand", ex);
                dataDict = null;
                return string.Empty;
            }
        }
    }
}
