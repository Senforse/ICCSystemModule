//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Linq;
//using System.Text;
//using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;
//using ZHJT.ICCSystem.Base.Log;
//using ZHJT.ICCSystem.ServiceModule.Base;
//using ZHJT.ICCSystem.ServiceModule.Common;
//using ZHJT.ICCSystem.ServiceModule.Data;

//namespace ZHJT.ICCSystem.ServiceModule.Modules
//{
//	public class SopAutomationModule : ModuleBase
//	{
//		private Encoding gb2312 = Encoding.GetEncoding("ISO8859-1");

//		private List<SopGroup> _sopGroup = new List<SopGroup>();

//		private List<SopItem> _sopItems = new List<SopItem>();

//		private List<SopToDevice> _sopToDevices = new List<SopToDevice>();

//		private string _sopIp = "";

//		private string _connectionString = "";

//		private MySqlDbHelper _mySqlDbHelper;

//		private readonly object _checkLock = new object();

//		private int _refreshCount;

//		private Dictionary<string, DateTime> _stayTimeDic = new Dictionary<string, DateTime>();

//		public override string EnableConfigName
//		{
//			get
//			{
//				return "EnableSopAutomation";
//			}
//		}

//		public override string DisplayName
//		{
//			get
//			{
//				return "sop自动上传下载模块";
//			}
//		}

//		public override void StartWork()
//		{
//			base.StartWork();
//			LoadConfig();
//			ReadConfig();
//			StartSingleTimer(TimeSpan.FromSeconds(30.0), TimerElapsed);
//		}

//		private void TimerElapsed()
//		{
//			lock (_checkLock)
//			{
//				_refreshCount++;
//				if (_refreshCount > 15)
//				{
//					ReadConfig();
//					_refreshCount = 0;
//				}
//				foreach (SopToDevice sopToDevice in _sopToDevices)
//				{
//					if (!CheckSop(sopToDevice))
//					{
//						continue;
//					}
//					List<SopItem> list = _sopItems.FindAll((SopItem t) => t.GroupName == sopToDevice.GroupName);
//					if (list == null || list.Count <= 0)
//					{
//						continue;
//					}
//					foreach (SopItem item in list)
//					{
//						SendSop(item, sopToDevice.DeviceId);
//					}
//				}
//			}
//		}

//		private bool CheckSop(SopToDevice sopToDevice)
//		{
//			try
//			{
//				Dictionary<string, string> postDataDict = new Dictionary<string, string>
//				{
//					{
//						"deviceid",
//						sopToDevice.DeviceId.ToString()
//					},
//					{ "command", "matchversion" },
//					{ "version", sopToDevice.PlcVersion },
//					{ "groupname", sopToDevice.GroupName }
//				};
//				Dictionary<string, string> dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(HttpPostHelper.HttpPost(string.Format("http://{0}:16001/dataprocess", InitEntity.Instance.DeviceConfigs.Find((DeviceEntity t) => t.Id == sopToDevice.DeviceId).IPCAddress), postDataDict));
//				if (dictionary != null && dictionary.ContainsKey("code") && !dictionary["code"].Equals("100") && dictionary["message"].Equals("plc版本校验成功"))
//				{
//					return true;
//				}
//			}
//			catch (Exception ex)
//			{
//				Log4Helper.Error("sop验证失败！", ex);
//			}
//			return false;
//		}

//		private bool SendSop(SopItem sopItem, int id)
//		{
//			try
//			{
//				Dictionary<string, string> dictionary = new Dictionary<string, string>
//				{
//					{
//						"deviceid",
//						id.ToString()
//					},
//					{ "command", "downloadsopfile" },
//					{
//						"filename",
//						sopItem.FileName + ".csv"
//					},
//					{
//						"weightrange",
//						sopItem.MinWeight + ";" + sopItem.MaxWeight
//					}
//				};
//				dictionary.Add("data", gb2312.GetString(sopItem.Content));
//				Dictionary<string, string> dictionary2 = JsonConvert.DeserializeObject<Dictionary<string, string>>(HttpPostHelper.HttpPost(string.Format("http://{0}:16001/dataprocess", InitEntity.Instance.DeviceConfigs.Find((DeviceEntity t) => t.Id == id).IPCAddress), dictionary));
//				if (dictionary2 != null && dictionary2.ContainsKey("code") && dictionary2["code"].Equals("100"))
//				{
//					return true;
//				}
//			}
//			catch (Exception ex)
//			{
//				Log4Helper.Error("sop自动下载失败！", ex);
//			}
//			return false;
//		}

//		private void LoadConfig()
//		{
//			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
//			//IL_0072: Expected O, but got Unknown
//			_sopIp = ConfigurationHelper.GetValueOfAppSettings("SopAutomationIp");
//			if (!string.IsNullOrWhiteSpace(_sopIp))
//			{
//				_connectionString = string.Format("server={0};port={1};user={2};password={3}; database={4};Allow User Variables=true;", _sopIp, "3306", "jcDbAdmin", "Admin404@jsjd", "db_mcsgf");
//				_mySqlDbHelper = new MySqlDbHelper(_connectionString);
//			}
//		}

//		private void ReadConfig()
//		{
//			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
//			//IL_0088: Expected O, but got Unknown
//			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
//			//IL_01ca: Expected O, but got Unknown
//			if (_mySqlDbHelper == null)
//			{
//				return;
//			}
//			_sopToDevices.Clear();
//			_sopItems.Clear();
//			string text = "select c.*,d.PlcVersion from soptodevice c\r\n                            left JOIN sopgroup d on c.GroupName = d.Name\r\n                            where c.deviceId in (\r\n                            select b.Id from device b \r\n                            where b.DeviceGroupId in \r\n                            (select a.id from devicegroup a where a.Enable= 1))";
//			DataSet dataSet = _mySqlDbHelper.Query(text);
//			if (dataSet != null && dataSet.Tables != null && dataSet.Tables.Count > 0)
//			{
//				DataTable dataTable = dataSet.Tables[0];
//				if (dataTable != null && dataTable.Rows.Count > 0)
//				{
//					for (int i = 0; i < dataTable.Rows.Count; i++)
//					{
//						SopToDevice val = new SopToDevice();
//						val.DeviceId = DataConvert.ToInteger(dataTable.Rows[i]["DeviceId"]);
//						val.PlcVersion = DataConvert.ToString(dataTable.Rows[i]["PlcVersion"]);
//						val.GroupName = DataConvert.ToString(dataTable.Rows[i]["GroupName"]);
//						val.CreateTime = DataConvert.ToDateTime(dataTable.Rows[i]["CreateTime"]);
//						_sopToDevices.Add(val);
//					}
//				}
//			}
//			if (_sopToDevices.Count <= 0)
//			{
//				return;
//			}
//			string text2 = "select d.* from sopitem d\r\n                            where d.GroupName in (\r\n                            select c.GroupName from soptodevice c\r\n                            where c.deviceId in (\r\n                            select b.Id from device b \r\n                            where b.DeviceGroupId in \r\n                            (select a.id from devicegroup a where a.Enable= 1)))";
//			DataSet dataSet2 = _mySqlDbHelper.Query(text2);
//			if (dataSet2 == null || dataSet2.Tables == null || dataSet2.Tables.Count <= 0)
//			{
//				return;
//			}
//			DataTable dataTable2 = dataSet2.Tables[0];
//			if (dataTable2 != null && dataTable2.Rows.Count > 0)
//			{
//				for (int j = 0; j < dataTable2.Rows.Count; j++)
//				{
//					SopItem val2 = new SopItem();
//					val2.GroupName = DataConvert.ToString(dataTable2.Rows[j]["GroupName"]);
//					val2.FileName = DataConvert.ToString(dataTable2.Rows[j]["FileName"]);
//					val2.Content = (byte[])dataTable2.Rows[j]["Content"];
//					val2.MinWeight = DataConvert.ToDouble(dataTable2.Rows[j]["MinWeight"]);
//					val2.MaxWeight = DataConvert.ToDouble(dataTable2.Rows[j]["MaxWeight"]);
//					_sopItems.Add(val2);
//				}
//			}
//		}
//	}
//}
