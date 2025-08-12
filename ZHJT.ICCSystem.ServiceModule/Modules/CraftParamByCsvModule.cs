using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using ZHJT.ICCSystem.Base.Log;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.ServiceModule.Data;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	public class CraftParamByCsvModule : ModuleBase
	{
		private List<CraftParam> _craftParamLst = new List<CraftParam>();

		private int _craftParamType;

        private string _currentPath;

        public override string EnableConfigName
		{
			get
			{
				return "EnableCraftParamMatch";
			}
		}

		public override string DisplayName
		{
			get
			{
				return "参数匹配模块";
			}
		}

		public override void StartWork()
		{
			base.StartWork();

            // 获取运行路径
            _currentPath = System.AppDomain.CurrentDomain.BaseDirectory;

			// 运行定时器
            LoadConfig();
			StartSingleTimer(TimeSpan.FromSeconds(30.0), delegate
			{
				foreach (DeviceModuleBase value in DeviceFactory.Instance.DeviceModules.Values)
				{
					if (value.ModeId != 5)
					{
						value.SetValue(11001, false);
					}
					else
					{
						value.SetValue(11001, !IsMatch(value));
					}
				}
			});
		}

        

        private void LoadConfig()
		{
			try
			{
				if (File.Exists(_currentPath + "/Config/热场参数配置.csv"))
				{
					_craftParamType = 0;
					DataTable dataTable = CSVHelper.OpenCSV(_currentPath + "/Config/热场参数配置.csv");
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						_craftParamLst.Clear();
						for (int i = 0; i < dataTable.Rows.Count; i++)
						{
							string text = dataTable.Rows[i]["热场值"].ToString();
							string text2 = dataTable.Rows[i]["参数集合"].ToString();
							if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
							{
								continue;
							}
							if (text == "S7")
							{
								text = "750";
							}
							List<int> source = text2.Split(';').ToList().ConvertAll<int>(int.Parse);
							source = source.OrderByDescending((int t) => t).ToList();
							if (source.Count > 0)
							{
								for (int j = 0; j < source.Count - 1; j++)
								{
									_craftParamLst.Add(new CraftParam
									{
										HotType = text,
										MaxValue = source[j],
										MinValue = source[j + 1],
										PoliceValue = source[j],
										DevSize = 0
									});
								}
								_craftParamLst.Add(new CraftParam
								{
									HotType = text,
									MaxValue = source[source.Count - 1],
									MinValue = 0,
									PoliceValue = source[source.Count - 1],
									DevSize = 0
								});
							}
						}
					}
					else
					{
						Log4Helper.Info("热场参数配置有误！");
					}
				}
				else if (File.Exists(_currentPath + "/Config/热场参数配置(四期).csv"))
				{
					_craftParamType = 1;
					DataTable dataTable2 = CSVHelper.OpenCSV(_currentPath + "/Config/热场参数配置(四期).csv");
					if (dataTable2 != null && dataTable2.Rows.Count > 0)
					{
						_craftParamLst.Clear();
						for (int k = 0; k < dataTable2.Rows.Count; k++)
						{
							string text3 = dataTable2.Rows[k]["热场值"].ToString();
							string text4 = dataTable2.Rows[k]["参数集合"].ToString();
							if (string.IsNullOrEmpty(text3) || string.IsNullOrEmpty(text4))
							{
								continue;
							}
							List<string> list = text3.Split(';').ToList();
							List<string> list2 = text4.Split(';').ToList();
							if (list2.Count > 0)
							{
								for (int l = 0; l < list2.Count; l++)
								{
									List<int> list3 = list2[l].Split(':').ToList().ConvertAll<int>(int.Parse);
									_craftParamLst.Add(new CraftParam
									{
										DevSize = int.Parse(list[0]),
										HotType = list[1],
										PoliceValue = list3[0],
										MaxValue = list3[2],
										MinValue = list3[1]
									});
								}
							}
						}
					}
					else
					{
						Log4Helper.Info("热场参数配置有误！");
					}
				}
				else
				{
					Log4Helper.Info("热场参数配置文件不存在！");
				}
			}
			catch (Exception ex)
			{
				Log4Helper.Info(ex.ToString());
			}
		}

		private bool IsMatch(DeviceModuleBase device)
		{
			double weight = device.GetDoubleValue(1341);
			if (Math.Abs(weight) < 1E-06)
			{
				return true;
			}
			string stringValue = device.GetStringValue(1417);
			if (string.IsNullOrEmpty(stringValue))
			{
				return true;
			}
			string crucHeight = device.GetStringValue(1328);
			if (crucHeight == null)
			{
				return true;
			}
			CraftParam craftParam = null;
			if (_craftParamType == 0)
			{
				craftParam = _craftParamLst.Find((CraftParam p) => p.HotType == DataConvert.ToString(crucHeight) && (double)p.MinValue <= weight && (double)p.MaxValue > weight);
			}
			else if (_craftParamType == 1)
			{
				string stringValue2 = device.GetStringValue(1322);
				string stringValue3 = device.GetStringValue(1323);
				if (!string.IsNullOrEmpty(stringValue2) && !string.IsNullOrEmpty(stringValue3))
				{
					int size = (int)Math.Round((DataConvert.ToDouble(stringValue2) - 2.0 * DataConvert.ToDouble(stringValue3)) / 25.4);
					craftParam = _craftParamLst.Find((CraftParam p) => p.DevSize == size && p.HotType == DataConvert.ToString(crucHeight) && (double)p.MinValue <= weight && (double)p.MaxValue > weight);
				}
			}
			if (craftParam == null)
			{
				return true;
			}
			return craftParam.IsMacth(weight, stringValue);
		}
	}
}
