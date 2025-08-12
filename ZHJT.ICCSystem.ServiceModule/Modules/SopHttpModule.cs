using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;
using ZHJT.ICCSystem.Base.Log;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Common;
using ZHJT.ICCSystem.ServiceModule.Common.Http;
using ZHJT.ICCSystem.ServiceModule.Data;
using Newtonsoft.Json;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	public class SopHttpModule : ModuleBase
	{
		private HttpServic _httpServic;

		private SftpHelper _sftpHelper;

		private string _sopip;

		public override string EnableConfigName
		{
			get
			{
				return "EnableSopModule";
			}
		}

		public override string DisplayName
		{
			get
			{
				return "SOP加密模块";
			}
		}

		public override void StartWork()
		{
			base.StartWork();
			_httpServic = new HttpServic(16002, "sop");
			_httpServic.OnGetResponse += _httpServic_OnGetResponse;
			_sopip = ConfigurationHelper.GetValueOfAppSettings("SopIp", "192.168.6.135");
			_sftpHelper = new SftpHelper(_sopip, "23", "admin", "123.com");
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
			switch (command)
			{
			case "upload":
				if (CheckParamExist("path", dataDict, ref responseValue) && CheckParamExist("filename", dataDict, ref responseValue))
				{
					try
					{
						Upload(dataDict["path"], dataDict["filename"], dataDict["data"]);
						responseValue.Message = "上传成功";
					}
					catch (Exception ex6)
					{
						Log4Helper.Error("upload解析失败", ex6);
						responseValue.IsError = true;
						responseValue.Message = "数据解析失败";
					}
				}
				return responseValue.ToString();
			case "download":
				if (CheckParamExist("filename", dataDict, ref responseValue))
				{
					try
					{
						string result = Download(dataDict["filename"]);
						responseValue.Message = "下载成功";
						responseValue.SetResult(result);
					}
					catch (Exception ex2)
					{
						Log4Helper.Error("download解析失败", ex2);
						responseValue.IsError = true;
						responseValue.Message = "数据解析失败";
					}
				}
				return responseValue.ToString();
			case "delete":
				if (CheckParamExist("filename", dataDict, ref responseValue))
				{
					try
					{
						Delete(dataDict["filename"]);
						responseValue.Message = "删除成功";
					}
					catch (Exception ex5)
					{
						Log4Helper.Error("delete解析失败", ex5);
						responseValue.IsError = true;
						responseValue.Message = "数据解析失败";
					}
				}
				return responseValue.ToString();
			case "getfolders":
				if (CheckParamExist("path", dataDict, ref responseValue))
				{
					try
					{
						string folderList = GetFolderList(dataDict["path"]);
						responseValue.Message = "获取文件夹成功";
						responseValue.SetResult(folderList);
					}
					catch (Exception ex3)
					{
						Log4Helper.Error("getfolders解析失败", ex3);
						responseValue.IsError = true;
						responseValue.Message = "数据解析失败";
					}
				}
				return responseValue.ToString();
			case "getfiles":
				if (CheckParamExist("path", dataDict, ref responseValue))
				{
					try
					{
						string fileList = GetFileList(dataDict["path"]);
						responseValue.Message = "获取文件成功";
						responseValue.SetResult(fileList);
					}
					catch (Exception ex4)
					{
						Log4Helper.Error("getfiles解析失败", ex4);
						responseValue.IsError = true;
						responseValue.Message = "数据解析失败";
					}
				}
				return responseValue.ToString();
			case "create":
				if (CheckParamExist("path", dataDict, ref responseValue))
				{
					try
					{
						CreateDirectory(dataDict["path"]);
						responseValue.Message = "创建成功";
					}
					catch (Exception ex)
					{
						Log4Helper.Error("create解析失败", ex);
						responseValue.IsError = true;
						responseValue.Message = "数据解析失败";
					}
				}
				return responseValue.ToString();
			default:
				return string.Empty;
			}
		}

		private void Upload(string path, string fileName, string data)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(data);
			bytes = AES.AESEncrypt(bytes, "JSG316");
			_sftpHelper.PutFileByByte(path + "/" + fileName + ".sop", bytes);
		}

		private string Download(string fileName)
		{
			byte[] fileByByte = _sftpHelper.GetFileByByte(fileName);
			fileByByte = AES.AESDecrypt(fileByByte, "JSG316");
			return DESEncrypt.Encrypt(Encoding.Unicode.GetString(fileByByte), "JSG300");
		}

		private void CreateDirectory(string path)
		{
			_sftpHelper.CreateDirectory(path, 1);
		}

		private void Delete(string fileName)
		{
			if (fileName.EndsWith(".sop"))
			{
				_sftpHelper.DeleteFile(fileName);
			}
			else
			{
				_sftpHelper.DeleteDirectory(fileName);
			}
		}

		private string GetFolderList(string path)
		{
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList folderList = _sftpHelper.GetFolderList(path, "", 1);
			if (folderList.Count > 0)
			{
				foreach (object item in folderList)
				{
					stringBuilder.AppendFormat(((item != null) ? item.ToString() : null) + ";");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return stringBuilder.ToString();
		}

		private string GetFileList(string path)
		{
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList folderList = _sftpHelper.GetFolderList(path, ".sop", 2);
			if (folderList.Count > 0)
			{
				foreach (object item in folderList)
				{
					stringBuilder.AppendFormat(((item != null) ? item.ToString() : null) + ";");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return stringBuilder.ToString();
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

		private bool CheckParamExist(string paramName, Dictionary<string, string> dataDict, ref ResponseValue responseValue)
		{
			if (!dataDict.ContainsKey(paramName))
			{
				responseValue.IsError = true;
				responseValue.Message = paramName + "参数未识别";
				return false;
			}
			return true;
		}
	}
}
