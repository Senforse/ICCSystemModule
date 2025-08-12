using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using ZHJT.ICCSystem.ServiceModule.Common;

// 运行字典
public static class BizDict
{
	private static Dictionary<bool, string> _boolDict;

	private static Dictionary<int, string> _meikeParamDict;

	private static Dictionary<int, string> _smartParamDict;

	private static Dictionary<int, string> _variableDescriptionDict;

	private static Dictionary<DataType, string> _dataDefaultValueMap;

	private static Dictionary<int, List<int>> _stepDataDict;

	public static Dictionary<bool, string> BoolDict
	{
		get
		{
			if (_boolDict == null)
			{
				_boolDict = new Dictionary<bool, string>
				{
					{ true, "是" },
					{ false, "否" }
				};
			}
			return _boolDict;
		}
	}

	public static Dictionary<int, string> MeiKeParamDict
	{
		get
		{
			if (_meikeParamDict == null)
			{
				_meikeParamDict = new Dictionary<int, string>();
				_meikeParamDict.Add(101, "");
				_meikeParamDict.Add(3286, "");
				_meikeParamDict.Add(1038, "");
				_meikeParamDict.Add(1037, "");
				_meikeParamDict.Add(1036, "");
			}
			return _meikeParamDict;
		}
	}

	// 智能参数字典
	public static Dictionary<int, string> SmartParamDict
	{
		get
		{
			if (_smartParamDict == null)
			{
				_smartParamDict = new Dictionary<int, string>
				{
					{ 101, "工艺步骤" },
					{ 3286, "剩料重量" },
					{ 1274, "晶体长度" },
					{ 1271, "晶体直径" },
					{ 4073, "液位距离" },
					{ 1247, "主加热器功率" },
					{ 1417, "设备使用工艺参数版本(工艺参数名称)" },
					{ 103, "已经出现报警的统一标签参数(设备报警标志（红灯亮变量）)" },
					{ 1258, "晶体拉速" },
					{ 1251, "晶转" },
					{ 1252, "埚转" },
					{ 1250, "晶升" },
					{ 3303, "埚升" },
					{ 4551, "液面温度" },
					{ 1273, "埚跟比" },
					{ 1148, "炉压（主室压力）" },
					{ 1403, "节流阀开度" },
					{ 1275, "晶体位置" },
					{ 1276, "坩埚位置" },
					{ 599, "导流筒位置" },
					{ 1256, "传感器重量值" },
					{ 3088, "液面像素值" },
					{ 1244, "氩气流量" },
					{ 1410, "水冷套水流量" },
					{ 3284, "主加热器电阻" },
					{ 3276, "底部加热器电阻" },
					{ 1246, "主加热器电流" },
					{ 1254, "底部加热器电流" },
					{ 3287, "晶体重量" },
					{ 1043, "时" },
					{ 1042, "分" },
					{ 1041, "秒" },
					{ 1038, "时" },
					{ 1037, "分" },
					{ 1036, "秒" },
					{ 1253, "底部加热器功率" },
					{ 1146, "主室低压值" },
					{ 3302, "炉体泄露率" },
					{ 9000, "水冷套二出水温度" },
					{ 8982, "埚转电机扭矩" },
					{ 1233, "晶体拉速" },
					{ 3092, "液口距设定值" },
					{ 491, "是否顶埚" },
					{ 4737, "断苞拉料" },
					{ 4217, "坩埚偏差" },
					{ 4519, "引晶功率" },
					{ 3933, "导流筒位置" },
					{ 175, "晶体脱离液面信号" },
					{ 3099, "plc版本" },
					{ 1341, "投料重量" },
					{ 335, "翻板阀状态" },
					{ 1231, "液面接触电压(V)" },
					{ 1263, "主加热器功率设定" },
					{ 1265, "底加热器功率设定" },
					{ 3291, "直径测量值" },
					{ 4600, "" },
					{ 4611, "" },
					{ 1272, "" },
					{ 596, "" },
					{ 4102, "" },
					{ 5029, "" },
					{ 111, "" },
					{ 4647, "" },
					{ 4603, "" },
					{ 4585, "" },
					{ 588, "" },
					{ 11022, "液位控制环处于手动状态" },
					{ 8031, "" },
					{ 11101, "离线1" },
					{ 11102, "离线2" },
					{ 11030, "重量计算直径偏差大" },
					{ 10202, "断苞拉料超过500" },
					{ 11027, "副室旋回超时" },
					{ 11031, "副室净化超时" },
					{ 11019, "取肩超时" },
					{ 11020, "取渣超时" },
					{ 11016, "查看埚位是否需要手动干预" },
					{ 1344, "液面温度校正系数" },
					{ 1419, "配方名称" },
					{ 4720, "最后一同料筒提出标志" },
					{ 1303, "引晶增益值" },
					{ 1305, "放肩增益值" },
					{ 1306, "等径增益值" },
					{ 9007, "界面版本" },
					{ 4694, "自动进入取段收尾" },
					{ 4581, "自动进入取段快速收尾" }
				};
			}
			return _smartParamDict;
		}
	}

	// 变量描述字典
	public static Dictionary<int, string> VariableDescriptionDict
	{
		get
		{
			if (_variableDescriptionDict == null)
			{
				_variableDescriptionDict = new Dictionary<int, string>
				{
					{ 3291, "直径测量值(units)" },
					{ 3292, "热场温度值(units)" },
					{ 1244, "实际氩气流量(slpm)" },
					{ 3290, "主室低压值(mTorr)" },
					{ 3271, "副室压力值(Torr)" },
					{ 1245, "主室压力值(Torr)" },
					{ 1246, "主加热器电流(Amps)" },
					{ 1247, "主加热器功率测量(KW)" },
					{ 1248, "晶体行程(mm)" },
					{ 1249, "坩埚行程(mm)" },
					{ 1250, "实际晶体拉速(mm/hr)" },
					{ 1251, "实际晶体转速(rpm)" },
					{ 3303, "实际坩埚拉速(mm/hr)" },
					{ 1252, "实际坩埚转速(rpm)" },
					{ 1253, "底部加热器功率测量(KW)" },
					{ 1254, "底部加热电流(Amps)" },
					{ 3289, "氧化气体流量(slpm)" },
					{ 1255, "液面温度测量值(units)" },
					{ 1256, "传感器重量值(Kg)" },
					{ 1257, "节流阀开度测量(%)" },
					{ 1258, "晶体速度输出(mm/hr)" },
					{ 1259, "晶体转速输出(rpm)" },
					{ 1260, "坩埚速度输出(mm/hr)" },
					{ 1261, "坩埚转速输出(rpm)" },
					{ 1262, "氩气流量控制(slpm)" },
					{ 1263, "主加热器功率输出(KW)" },
					{ 1264, "节流阀输出(%)" },
					{ 1265, "底部加热器功率输出(KW)" },
					{ 1266, "上磁场电流控制(A)" },
					{ 1267, "下磁场电流控制(A)" },
					{ 3288, "氧化气体流量控制(slpm)" },
					{ 3093, "坩埚补偿(mm/hr)" },
					{ 1268, "热场SP值(sp)" },
					{ 1269, "热场SP设定值(sp)" },
					{ 1270, "直径设定值(mm)" },
					{ 1271, "直径值(mm)" },
					{ 1272, "晶体生长速率(mm/hr)" },
					{ 1273, "晶升埚升比" },
					{ 1274, "晶体长度(mm)" },
					{ 3287, "晶体重量(Kg)" },
					{ 3286, "剩料重量(Kg)" },
					{ 3285, "炉体泄露率(mT/hr)" },
					{ 3284, "主热场电阻(mOhm)" },
					{ 1275, "晶体位置(mm)" },
					{ 1276, "坩埚位置(mm)" },
					{ 3283, "液面温度(degC)" },
					{ 1277, "热场温升(sp/hr)" },
					{ 1278, "生长速率设定(mm/hr)" },
					{ 1279, "压力设定值(Torr)" },
					{ 3282, "液面温度偏差(DegC)" },
					{ 3281, "平均液面温度(DegC)" },
					{ 3280, "平均炉内压力(Torr)" },
					{ 3279, "细颈长度/肩部角度" },
					{ 3278, "液面像素(Pixel)" },
					{ 3277, "重量改变(kg/hr)" },
					{ 3276, "底部热场电阻(mOhm)" },
					{ 1280, "水流量(l/min)" },
					{ 1281, "系统水流量(l/min)" },
					{ 3275, "平均功率(kw)" },
					{ 3274, "液面位置(mm)" },
					{ 3088, "液面像素值(unit)" },
					{ 3089, "液面测量值(mm)" },
					{ 1283, "上磁场电流测量(A)" },
					{ 1284, "下磁场电流测量(A)" },
					{ 3273, "上磁场电压测量(V)" },
					{ 3272, "下磁场电压测量(V)" },
					{ 3985, "高斯1(Gs)" },
					{ 3986, "高斯2(Gs)" },
					{ 1285, "磁场行程(mm)" },
					{ 1286, "磁场位置(mm)" },
					{ 4073, "测量液口距值(mm)" },
					{ 13001, "引晶平均拉速" },
					{ 13002, "引晶完成平均拉速" },
					{ 13010, "等径传感器重量偏差" },
					{ 1344, "液面温度校正系数" },
					{ 1419, "配方名称" },
					{ 4720, "最后一同料筒提出标志" }
				};
			}
			return _variableDescriptionDict;
		}
	}

	public static Dictionary<DataType, string> DataDefaultValueMap
	{
		get
		{
			if (_dataDefaultValueMap == null)
			{
				_dataDefaultValueMap = new Dictionary<DataType, string>();
				FieldInfo[] fields = typeof(DataType).GetFields(BindingFlags.Static | BindingFlags.Public);
				foreach (FieldInfo fieldInfo in fields)
				{
					if (fieldInfo.IsDefined(typeof(DefaultValueAttribute)))
					{
						DefaultValueAttribute customAttribute = fieldInfo.GetCustomAttribute<DefaultValueAttribute>();
						_dataDefaultValueMap.Add((DataType)fieldInfo.GetValue(null), customAttribute.Value.ToString());
					}
				}
			}
			return _dataDefaultValueMap;
		}
	}

	// 工作模式下监控变量
	public static Dictionary<int, List<int>> StepDataDict
	{
		get
		{
			if (_stepDataDict == null)
			{
				_stepDataDict = new Dictionary<int, List<int>>();
				_stepDataDict.Add(5, new List<int>
				{
					1043, 1042, 1041, 1247, 1253, 1276, 3286, 1252, 3283, 3281,
					4217
				});
				_stepDataDict.Add(7, new List<int>
				{
					1043, 1042, 1041, 1250, 1272, 1274, 812, 3274, 3281, 1271,
					3286, 1244, 1247, 1278, 1246, 3284, 1270
				});
				_stepDataDict.Add(8, new List<int>
				{
					1043, 1042, 1041, 1250, 1272, 1274, 812, 3274, 3281, 1271,
					3286, 1244, 1247, 1278, 1246, 3284, 1270
				});
				_stepDataDict.Add(9, new List<int>
				{
					1043, 1042, 1041, 1250, 1260, 1274, 812, 1271, 1247, 1270,
					3286, 1272, 4217
				});
				_stepDataDict.Add(10, new List<int>
				{
					1043, 1042, 1041, 1250, 1260, 1274, 812, 1271, 1247, 1270,
					3286
				});
				_stepDataDict.Add(11, new List<int>
				{
					1043, 1042, 1041, 1244, 1245, 1276, 3274, 1250, 1271, 1272,
					1274, 3286, 1247, 1246, 1278, 1270, 812
				});
			}
			return _stepDataDict;
		}
	}
}
