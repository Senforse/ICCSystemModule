using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;

namespace ZHJT.ICCSystem.ServiceModule.Common
{
	public class CSVHelper
	{
		public static DataTable OpenCSV(string filePath)
		{
			DataTable dataTable = new DataTable();
			FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
			StreamReader streamReader = new StreamReader(stream, Encoding.Default);
			string text = "";
			int num = 0;
			bool flag = true;
			while ((text = streamReader.ReadLine()) != null)
			{
				string[] array = text.Split(',');
				if (flag)
				{
					flag = false;
					num = array.Length;
					for (int i = 0; i < num; i++)
					{
						DataColumn column = new DataColumn(array[i]);
						dataTable.Columns.Add(column);
					}
				}
				else
				{
					DataRow dataRow = dataTable.NewRow();
					for (int j = 0; j < num; j++)
					{
						dataRow[j] = array[j];
					}
					dataTable.Rows.Add(dataRow);
				}
			}
			return dataTable;
		}

		public static T OpenCSV<T>(string filePath) where T : DataTable, new()
		{
			T val = new T();
			FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
			StreamReader streamReader = new StreamReader(stream, Encoding.Default);
			string text = "";
			int num = 0;
			bool flag = true;
			while ((text = streamReader.ReadLine()) != null)
			{
				string[] array = text.Split(',');
				if (flag)
				{
					flag = false;
					num = array.Length;
					continue;
				}
				DataRow dataRow = val.NewRow();
				for (int i = 0; i < num; i++)
				{
					dataRow[i] = array[i];
				}
				val.Rows.Add(dataRow);
			}
			return val;
		}

		public static void OpCsv(string csvPath, List<string[]> LineDataList)
		{
			FileStream fileStream = new FileStream(csvPath.Trim(), FileMode.Truncate, FileAccess.Write);
			StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.Default);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < LineDataList.Count; i++)
			{
				stringBuilder.Clear();
				for (int j = 0; j < LineDataList[i].Length; j++)
				{
					stringBuilder.Append($"{LineDataList[i][j].ToString()},");
				}
				streamWriter.WriteLine(stringBuilder.ToString().Substring(0, stringBuilder.ToString().Length - 1));
			}
			fileStream.Flush();
		}

		public static bool DataTableWriteToCsvFile(DataTable table, string path, int writeSize = 100)
		{
			StringBuilder sb = new StringBuilder();
			try
			{
				if (table.Rows.Count > writeSize)
				{
					int num = 0;
					foreach (DataRow row3 in table.Rows)
					{
						for (int i = 0; i < table.Columns.Count; i++)
						{
							if (i != 0)
							{
								sb.Append(",");
							}
							DataRowToDataString(row3, table.Columns[i], ref sb);
						}
						sb.AppendLine();
						num++;
						if (num == writeSize)
						{
							File.AppendAllText(path, sb.ToString());
							sb.Clear();
							num = 0;
						}
					}
					if (num > 0)
					{
						File.AppendAllText(path, sb.ToString());
					}
					sb.Clear();
					sb = null;
					return true;
				}
				foreach (DataRow row4 in table.Rows)
				{
					for (int j = 0; j < table.Columns.Count; j++)
					{
						if (j != 0)
						{
							sb.Append(",");
						}
						DataRowToDataString(row4, table.Columns[j], ref sb);
					}
					sb.AppendLine();
				}
				File.WriteAllText(path, sb.ToString());
				sb.Clear();
				sb = null;
				return true;
			}
			catch (Exception)
			{
				return false;
			}
			finally
			{
				sb.Clear();
				sb = null;
			}
		}

		private static void DataRowToDataString(DataRow row, DataColumn column, ref StringBuilder sb)
		{
			if (column.DataType == typeof(string) && row[column].ToString().Contains(","))
			{
				sb.Append("\"" + row[column].ToString().Replace("\"", "\"\"") + "\"");
			}
			else
			{
				sb.Append(row[column]);
			}
		}
	}
}