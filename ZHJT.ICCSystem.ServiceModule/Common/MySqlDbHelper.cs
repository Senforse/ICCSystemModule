using MySqlConnector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;

namespace ZHJT.ICCSystem.ServiceModule.Common
{
	public class MySqlDbHelper
	{
		public static int BatchSize = 2000;

		public static int CommandTimeOut = 600;

		private string ConnectionString = string.Empty;

		public MySqlDbHelper(string connectionString)
		{
			ConnectionString = connectionString;
		}

		public MySqlDbHelper()
		{
		}

		public int SaveTable(DataTable dt)
		{
			string selectCommandText = $"select * from {dt.TableName}";
			MySqlConnection connection = new MySqlConnection(ConnectionString);
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(selectCommandText, connection);
			new MySqlCommandBuilder(mySqlDataAdapter);
			return mySqlDataAdapter.Update(dt);
		}

		public int SaveTable(DataTable dt, string tableName)
		{
			string selectCommandText = $"select * from {tableName}";
			MySqlConnection connection = new MySqlConnection(ConnectionString);
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(selectCommandText, connection);
			Console.WriteLine(new MySqlCommandBuilder(mySqlDataAdapter).GetUpdateCommand().CommandText);
			return mySqlDataAdapter.Update(dt);
		}

		public bool ColumnExists(string tableName, string columnName)
		{
			string commandText = "select count(*) from information_schema.columns where table_name = '" + tableName + "' and column_name = '" + columnName + "'";
			object obj = ExecuteScalar(ConnectionString, commandText, (MySqlParameter[])null);
			if (obj == null)
			{
				return false;
			}
			return Convert.ToInt32(obj) > 0;
		}

		public bool ColumnExists(string tableName, string columnName, bool isCreate, string colType)
		{
			bool flag = ColumnExists(tableName, columnName);
			if (isCreate && !flag)
			{
				string commandText = $"ALTER TABLE {tableName} ADD {columnName} {colType}";
				flag = ExecuteNonQuery(ConnectionString, commandText, (MySqlParameter[])null) > 0;
			}
			return flag;
		}

		public int GetMaxID(string FieldName, string TableName)
		{
			string commandText = "select max(" + FieldName + ")+1 from " + TableName;
			object obj = ExecuteScalar(ConnectionString, commandText, (MySqlParameter[])null);
			if (obj == null)
			{
				return 1;
			}
			if (!int.TryParse(obj.ToString(), out var result))
			{
				return 0;
			}
			return result;
		}

		public bool Exists(string strSql)
		{
			object obj = ExecuteScalar(ConnectionString, strSql, (MySqlParameter[])null);
			if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value) || int.Parse(obj.ToString()) == 0)
			{
				return false;
			}
			return true;
		}

		public bool TabExists(string TableName)
		{
			string sQLString = "SELECT count(1) FROM information_schema.TABLES WHERE table_name ='" + TableName + "';";
			object single = GetSingle(sQLString);
			if (object.Equals(single, null) || object.Equals(single, DBNull.Value) || int.Parse(single.ToString()) == 0)
			{
				return false;
			}
			return true;
		}

		public bool Exists(string strSql, params DbParameter[] cmdParms)
		{
			MySqlParameter[] parms = Array.ConvertAll(cmdParms, (DbParameter p) => p as MySqlParameter);
			object obj = ExecuteScalar(ConnectionString, strSql, parms);
			if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value) || int.Parse(obj.ToString()) == 0)
			{
				return false;
			}
			return true;
		}

		public void InsertSqlBulk(DataTable dt, Dictionary<string, string> dicParam = null)
		{
			BulkInsert(ConnectionString, dt, dicParam);
		}

		public int ExecuteSql(string SQLString)
		{
			return ExecuteNonQuery(ConnectionString, CommandType.Text, SQLString, (MySqlParameter[])null);
		}

		public int ExecuteSql(string SQLString, params DbParameter[] cmdParms)
		{
			MySqlParameter[] parms = Array.ConvertAll(cmdParms, (DbParameter p) => p as MySqlParameter);
			return ExecuteNonQuery(ConnectionString, CommandType.Text, SQLString, parms);
		}

		public int ExecuteNonQuery(string commandText, params DbParameter[] parms)
		{
			MySqlParameter[] parms2 = Array.ConvertAll(parms, (DbParameter p) => p as MySqlParameter);
			return ExecuteNonQuery(ConnectionString, CommandType.Text, commandText, parms2);
		}

		public int ExecuteNonQuery(CommandType commandType, string commandText, params DbParameter[] parms)
		{
			MySqlParameter[] parms2 = Array.ConvertAll(parms, (DbParameter p) => p as MySqlParameter);
			return ExecuteNonQuery(ConnectionString, commandType, commandText, parms2);
		}

		public T ExecuteScalar<T>(string commandText, params MySqlParameter[] parms)
		{
			return ExecuteScalar<T>(ConnectionString, commandText, parms);
		}

		public object ExecuteScalar(string commandText, params DbParameter[] parms)
		{
			MySqlParameter[] parms2 = Array.ConvertAll(parms, (DbParameter p) => p as MySqlParameter);
			return ExecuteScalar(ConnectionString, CommandType.Text, commandText, parms2);
		}

		public object ExecuteScalar(CommandType commandType, string commandText, params DbParameter[] parms)
		{
			MySqlParameter[] parms2 = Array.ConvertAll(parms, (DbParameter p) => p as MySqlParameter);
			return ExecuteScalar(ConnectionString, commandType, commandText, parms2);
		}

		private MySqlDataReader ExecuteDataReader(string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataReader(ConnectionString, CommandType.Text, commandText, parms);
		}

		private MySqlDataReader ExecuteDataReader(CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataReader(ConnectionString, commandType, commandText, parms);
		}

		public DataRow ExecuteDataRow(string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataRow(ConnectionString, CommandType.Text, commandText, parms);
		}

		public DataRow ExecuteDataRow(CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataRow(ConnectionString, commandType, commandText, parms);
		}

		public DataSet Query(string SQLString)
		{
			return ExecuteDataSet(ConnectionString, SQLString, (MySqlParameter[])null);
		}

		public T Query<T>(string sql) where T : DataTable, new()
		{
			MySqlConnection mySqlConnection = new MySqlConnection(ConnectionString);
			mySqlConnection.Open();
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(sql, mySqlConnection);
			T val = new T();
			mySqlDataAdapter.Fill(val);
			return val;
		}

		public DataSet Query(string SQLString, params DbParameter[] cmdParms)
		{
			MySqlParameter[] parms = Array.ConvertAll(cmdParms, (DbParameter p) => p as MySqlParameter);
			return ExecuteDataSet(ConnectionString, SQLString, parms);
		}

		public DataTable ExecuteDataTable(string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataTable(ConnectionString, CommandType.Text, commandText, parms);
		}

		public DataTable ExecuteDataTable(CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataSet(ConnectionString, commandType, commandText, parms).Tables[0];
		}

		public DataSet ExecuteDataSet(string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataSet(ConnectionString, CommandType.Text, commandText, parms);
		}

		public DataSet ExecuteDataSet(CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataSet(ConnectionString, commandType, commandText, parms);
		}

		public void BatchUpdate(DataTable table)
		{
			BatchUpdate(ConnectionString, table);
		}

		public int BulkInsert(DataTable table)
		{
			return BulkInsert(ConnectionString, table);
		}

		private static void PrepareCommand(MySqlCommand command, MySqlConnection connection, MySqlTransaction transaction, CommandType commandType, string commandText, MySqlParameter[] parms)
		{
			if (connection.State != ConnectionState.Open)
			{
				connection.Open();
			}
			command.Connection = connection;
			command.CommandTimeout = CommandTimeOut;
			command.CommandText = commandText;
			if (transaction != null)
			{
				command.Transaction = transaction;
			}
			command.CommandType = commandType;
			if (parms == null || parms.Length == 0)
			{
				return;
			}
			foreach (MySqlParameter mySqlParameter in parms)
			{
				if ((mySqlParameter.Direction == ParameterDirection.InputOutput || mySqlParameter.Direction == ParameterDirection.Input) && mySqlParameter.Value == null)
				{
					mySqlParameter.Value = DBNull.Value;
				}
			}
			command.Parameters.AddRange(parms);
		}

		public static int ExecuteNonQuery(string connectionString, string commandText, params MySqlParameter[] parms)
		{
			MySqlConnection connection = new MySqlConnection(connectionString);
			return ExecuteNonQuery(connection, CommandType.Text, commandText, parms);
		}

		public static int ExecuteNonQuery(string connectionString, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			MySqlConnection connection = new MySqlConnection(connectionString);
			return ExecuteNonQuery(connection, commandType, commandText, parms);
		}

		public static int ExecuteNonQuery(MySqlConnection connection, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteNonQuery(connection, null, commandType, commandText, parms);
		}

		public static int ExecuteNonQuery(MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteNonQuery(transaction.Connection, transaction, commandType, commandText, parms);
		}

		private static int ExecuteNonQuery(MySqlConnection connection, MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			MySqlCommand mySqlCommand = new MySqlCommand();
			PrepareCommand(mySqlCommand, connection, transaction, commandType, commandText, parms);
			int result = mySqlCommand.ExecuteNonQuery();
			mySqlCommand.Parameters.Clear();
			return result;
		}

		public static T ExecuteScalar<T>(string connectionString, string commandText, params MySqlParameter[] parms)
		{
			object obj = ExecuteScalar(connectionString, commandText, parms);
			if (obj != null)
			{
				return (T)Convert.ChangeType(obj, typeof(T));
			}
			return default(T);
		}

		public static object ExecuteScalar(string connectionString, string commandText, params MySqlParameter[] parms)
		{
			MySqlConnection connection = new MySqlConnection(connectionString);
			return ExecuteScalar(connection, CommandType.Text, commandText, parms);
		}

		public static object ExecuteScalar(string connectionString, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			MySqlConnection connection = new MySqlConnection(connectionString);
			return ExecuteScalar(connection, commandType, commandText, parms);
		}

		public static object ExecuteScalar(MySqlConnection connection, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteScalar(connection, null, commandType, commandText, parms);
		}

		public static object ExecuteScalar(MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteScalar(transaction.Connection, transaction, commandType, commandText, parms);
		}

		private static object ExecuteScalar(MySqlConnection connection, MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			MySqlCommand mySqlCommand = new MySqlCommand();
			PrepareCommand(mySqlCommand, connection, transaction, commandType, commandText, parms);
			object result = mySqlCommand.ExecuteScalar();
			mySqlCommand.Parameters.Clear();
			return result;
		}

		private static MySqlDataReader ExecuteDataReader(string connectionString, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataReader(new MySqlConnection(connectionString), null, CommandType.Text, commandText, parms);
		}

		private static MySqlDataReader ExecuteDataReader(string connectionString, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataReader(new MySqlConnection(connectionString), null, commandType, commandText, parms);
		}

		private static MySqlDataReader ExecuteDataReader(MySqlConnection connection, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataReader(connection, null, commandType, commandText, parms);
		}

		private static MySqlDataReader ExecuteDataReader(MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataReader(transaction.Connection, transaction, commandType, commandText, parms);
		}

		private static MySqlDataReader ExecuteDataReader(MySqlConnection connection, MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			MySqlCommand mySqlCommand = new MySqlCommand();
			PrepareCommand(mySqlCommand, connection, transaction, commandType, commandText, parms);
			return mySqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
		}

		public static DataRow ExecuteDataRow(string connectionString, string commandText, params MySqlParameter[] parms)
		{
			DataTable dataTable = ExecuteDataTable(connectionString, CommandType.Text, commandText, parms);
			if (dataTable.Rows.Count <= 0)
			{
				return null;
			}
			return dataTable.Rows[0];
		}

		public static DataRow ExecuteDataRow(string connectionString, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			DataTable dataTable = ExecuteDataTable(connectionString, commandType, commandText, parms);
			if (dataTable.Rows.Count <= 0)
			{
				return null;
			}
			return dataTable.Rows[0];
		}

		public static DataRow ExecuteDataRow(MySqlConnection connection, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			DataTable dataTable = ExecuteDataTable(connection, commandType, commandText, parms);
			if (dataTable.Rows.Count <= 0)
			{
				return null;
			}
			return dataTable.Rows[0];
		}

		public static DataRow ExecuteDataRow(MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			DataTable dataTable = ExecuteDataTable(transaction, commandType, commandText, parms);
			if (dataTable.Rows.Count <= 0)
			{
				return null;
			}
			return dataTable.Rows[0];
		}

		public static DataTable ExecuteDataTable(string connectionString, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataSet(connectionString, CommandType.Text, commandText, parms).Tables[0];
		}

		public static DataTable ExecuteDataTable(string connectionString, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataSet(connectionString, commandType, commandText, parms).Tables[0];
		}

		public static DataTable ExecuteDataTable(MySqlConnection connection, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataSet(connection, commandType, commandText, parms).Tables[0];
		}

		public static DataTable ExecuteDataTable(MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataSet(transaction, commandType, commandText, parms).Tables[0];
		}

		public static DataTable ExecuteEmptyDataTable(string connectionString, string tableName)
		{
			return ExecuteDataSet(connectionString, CommandType.Text, $"select * from {tableName} where 1=-1").Tables[0];
		}

		public static DataSet ExecuteDataSet(string connectionString, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataSet(connectionString, CommandType.Text, commandText, parms);
		}

		public static DataSet ExecuteDataSet(string connectionString, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			MySqlConnection connection = new MySqlConnection(connectionString);
			return ExecuteDataSet(connection, commandType, commandText, parms);
		}

		public static DataSet ExecuteDataSet(MySqlConnection connection, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataSet(connection, null, commandType, commandText, parms);
		}

		public static DataSet ExecuteDataSet(MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			return ExecuteDataSet(transaction.Connection, transaction, commandType, commandText, parms);
		}

		private static DataSet ExecuteDataSet(MySqlConnection connection, MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] parms)
		{
			MySqlCommand mySqlCommand = new MySqlCommand();
			PrepareCommand(mySqlCommand, connection, transaction, commandType, commandText, parms);
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
			DataSet dataSet = new DataSet();
			mySqlDataAdapter.Fill(dataSet);
			if (commandText.IndexOf("@") > 0)
			{
				commandText = commandText.ToLower();
				int num = commandText.IndexOf("where ");
				if (num < 0)
				{
					num = commandText.IndexOf("\nwhere");
				}
				if (num > 0)
				{
					dataSet.ExtendedProperties.Add("SQL", commandText.Substring(0, num - 1));
				}
				else
				{
					dataSet.ExtendedProperties.Add("SQL", commandText);
				}
			}
			else
			{
				dataSet.ExtendedProperties.Add("SQL", commandText);
			}
			foreach (DataTable table in dataSet.Tables)
			{
				table.ExtendedProperties.Add("SQL", dataSet.ExtendedProperties["SQL"]);
			}
			mySqlCommand.Parameters.Clear();
			return dataSet;
		}

		public static void BatchUpdate(string connectionString, DataTable table)
		{
			MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
			MySqlCommand mySqlCommand = mySqlConnection.CreateCommand();
			mySqlCommand.CommandTimeout = CommandTimeOut;
			mySqlCommand.CommandType = CommandType.Text;
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
			new MySqlCommandBuilder(mySqlDataAdapter).ConflictOption = ConflictOption.OverwriteChanges;
			MySqlTransaction mySqlTransaction = null;
			try
			{
				mySqlConnection.Open();
				mySqlTransaction = mySqlConnection.BeginTransaction();
				mySqlDataAdapter.UpdateBatchSize = BatchSize;
				mySqlDataAdapter.SelectCommand.Transaction = mySqlTransaction;
				if (table.ExtendedProperties["SQL"] != null)
				{
					mySqlDataAdapter.SelectCommand.CommandText = table.ExtendedProperties["SQL"].ToString();
				}
				mySqlDataAdapter.Update(table);
				mySqlTransaction.Commit();
			}
			catch (MySqlException ex)
			{
				mySqlTransaction?.Rollback();
				throw ex;
			}
			finally
			{
				mySqlConnection.Close();
				mySqlConnection.Dispose();
			}
		}

		public static int BulkInsert(string connectionString, DataTable table, Dictionary<string, string> dicParam = null)
		{
			if (string.IsNullOrEmpty(table.TableName))
			{
				throw new Exception("请给DataTable的TableName属性附上表名称");
			}
			if (table.Rows.Count == 0)
			{
				return 0;
			}
			int result = 0;
			string tempFileName = Path.GetTempFileName();
			string contents = DataTableToCsv(table);
			File.WriteAllText(tempFileName, contents);
			using (MySqlConnection mySqlConnection = new MySqlConnection(connectionString))
			{
				MySqlTransaction mySqlTransaction = null;
				try
				{
					mySqlConnection.Open();
					mySqlTransaction = mySqlConnection.BeginTransaction();
					MySqlBulkLoader mySqlBulkLoader = new MySqlBulkLoader(mySqlConnection)
					{
						Local = true,
						CharacterSet = "UTF8",
						FieldTerminator = ",",
						FieldQuotationCharacter = '"',
						EscapeCharacter = '"',
						LineTerminator = "\r\n",
						FileName = tempFileName,
						NumberOfLinesToSkip = 0,
						TableName = table.TableName
					};
					if (dicParam != null)
					{
						foreach (KeyValuePair<string, string> item in dicParam)
						{
							mySqlBulkLoader.Columns.Add(item.Key);
						}
					}
					else
					{
						mySqlBulkLoader.Columns.AddRange((from DataColumn colum in table.Columns
							select colum.ColumnName).ToArray());
					}
					result = mySqlBulkLoader.Load();
					mySqlTransaction.Commit();
				}
				catch (MySqlException ex)
				{
					mySqlTransaction?.Rollback();
					throw ex;
				}
			}
			File.Delete(tempFileName);
			return result;
		}

		private static string DataTableToCsv(DataTable table)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (DataRow row in table.Rows)
			{
				for (int i = 0; i < table.Columns.Count; i++)
				{
					DataColumn dataColumn = table.Columns[i];
					if (i != 0)
					{
						stringBuilder.Append(",");
					}
					if (dataColumn.DataType == typeof(string) && row[dataColumn].ToString().Contains(","))
					{
						stringBuilder.Append("\"" + row[dataColumn].ToString().Replace("\"", "\"\"") + "\"");
					}
					else
					{
						stringBuilder.Append(row[dataColumn].ToString());
					}
				}
				stringBuilder.AppendLine();
			}
			return stringBuilder.ToString();
		}

		public int ExecuteSqlTran(List<string> SQLStringList)
		{
			MySqlConnection mySqlConnection = new MySqlConnection(ConnectionString);
			mySqlConnection.Open();
			MySqlCommand mySqlCommand = new MySqlCommand();
			mySqlCommand.Connection = mySqlConnection;
			MySqlTransaction mySqlTransaction2 = (mySqlCommand.Transaction = mySqlConnection.BeginTransaction());
			try
			{
				int num = 0;
				for (int i = 0; i < SQLStringList.Count; i++)
				{
					string text = SQLStringList[i];
					if (text.Trim().Length > 1)
					{
						mySqlCommand.CommandText = text;
						num += mySqlCommand.ExecuteNonQuery();
					}
				}
				mySqlTransaction2.Commit();
				return num;
			}
			catch
			{
				mySqlTransaction2.Rollback();
				return 0;
			}
		}

		public int ExecuteSql(string SQLString, string content)
		{
			MySqlConnection mySqlConnection = new MySqlConnection(ConnectionString);
			MySqlCommand mySqlCommand = new MySqlCommand(SQLString, mySqlConnection);
			MySqlParameter mySqlParameter = new MySqlParameter("@content", SqlDbType.NText);
			mySqlParameter.Value = content;
			mySqlCommand.Parameters.Add(mySqlParameter);
			try
			{
				mySqlConnection.Open();
				return mySqlCommand.ExecuteNonQuery();
			}
			catch (MySqlException ex)
			{
				throw ex;
			}
			finally
			{
				mySqlCommand.Dispose();
				mySqlConnection.Close();
			}
		}

		public object GetSingle(string SQLString)
		{
			MySqlConnection mySqlConnection = new MySqlConnection(ConnectionString);
			MySqlCommand mySqlCommand = new MySqlCommand(SQLString, mySqlConnection);
			try
			{
				mySqlConnection.Open();
				object obj = mySqlCommand.ExecuteScalar();
				if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
				{
					return null;
				}
				return obj;
			}
			catch (MySqlException ex)
			{
				mySqlConnection.Close();
				throw ex;
			}
		}

		public object GetSingle(string SQLString, int Times)
		{
			MySqlConnection mySqlConnection = new MySqlConnection(ConnectionString);
			MySqlCommand mySqlCommand = new MySqlCommand(SQLString, mySqlConnection);
			try
			{
				mySqlConnection.Open();
				mySqlCommand.CommandTimeout = Times;
				object obj = mySqlCommand.ExecuteScalar();
				if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
				{
					return null;
				}
				return obj;
			}
			catch (SqlException ex)
			{
				mySqlConnection.Close();
				throw ex;
			}
		}

		public DataSet Query(string SQLString, int Times)
		{
			MySqlConnection mySqlConnection = new MySqlConnection(ConnectionString);
			DataSet dataSet = new DataSet();
			try
			{
				mySqlConnection.Open();
				MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(SQLString, mySqlConnection);
				mySqlDataAdapter.SelectCommand.CommandTimeout = Times;
				mySqlDataAdapter.Fill(dataSet, "ds");
			}
			catch (MySqlException ex)
			{
				throw new Exception(ex.Message);
			}
			return dataSet;
		}

		public int ExecuteSqlTran(Hashtable SQLStringList)
		{
			MySqlConnection mySqlConnection = new MySqlConnection(ConnectionString);
			mySqlConnection.Open();
			MySqlTransaction mySqlTransaction = mySqlConnection.BeginTransaction();
			MySqlCommand mySqlCommand = new MySqlCommand();
			try
			{
				foreach (DictionaryEntry SQLString in SQLStringList)
				{
					string cmdText = SQLString.Key.ToString();
					MySqlParameter[] cmdParms = (MySqlParameter[])SQLString.Value;
					PrepareCommand(mySqlCommand, mySqlConnection, mySqlTransaction, cmdText, cmdParms);
					mySqlCommand.ExecuteNonQuery();
					mySqlCommand.Parameters.Clear();
				}
				mySqlTransaction.Commit();
				return SQLStringList.Count;
			}
			catch
			{
				mySqlTransaction.Rollback();
				throw;
			}
		}

		public void ExecuteSqlTranWithIndentity(Hashtable SQLStringList)
		{
			MySqlConnection mySqlConnection = new MySqlConnection(ConnectionString);
			mySqlConnection.Open();
			MySqlTransaction mySqlTransaction = mySqlConnection.BeginTransaction();
			MySqlCommand mySqlCommand = new MySqlCommand();
			try
			{
				int num = 0;
				foreach (DictionaryEntry SQLString in SQLStringList)
				{
					string cmdText = SQLString.Key.ToString();
					MySqlParameter[] array = (MySqlParameter[])SQLString.Value;
					MySqlParameter[] array2 = array;
					foreach (MySqlParameter mySqlParameter in array2)
					{
						if (mySqlParameter.Direction == ParameterDirection.InputOutput)
						{
							mySqlParameter.Value = num;
						}
					}
					PrepareCommand(mySqlCommand, mySqlConnection, mySqlTransaction, cmdText, array);
					mySqlCommand.ExecuteNonQuery();
					array2 = array;
					foreach (MySqlParameter mySqlParameter2 in array2)
					{
						if (mySqlParameter2.Direction == ParameterDirection.Output)
						{
							num = Convert.ToInt32(mySqlParameter2.Value);
						}
					}
					mySqlCommand.Parameters.Clear();
				}
				mySqlTransaction.Commit();
			}
			catch
			{
				mySqlTransaction.Rollback();
				throw;
			}
		}

		public object GetSingle(string SQLString, params DbParameter[] cmdParms)
		{
			MySqlConnection conn = new MySqlConnection(ConnectionString);
			MySqlCommand mySqlCommand = new MySqlCommand();
			try
			{
				MySqlParameter[] cmdParms2 = Array.ConvertAll(cmdParms, (DbParameter p) => p as MySqlParameter);
				PrepareCommand(mySqlCommand, conn, null, SQLString, cmdParms2);
				mySqlCommand.CommandTimeout = 300;
				object obj = mySqlCommand.ExecuteScalar();
				mySqlCommand.Parameters.Clear();
				if (object.Equals(obj, null) || object.Equals(obj, DBNull.Value))
				{
					return null;
				}
				return obj;
			}
			catch (MySqlException ex)
			{
				throw ex;
			}
		}

		private void PrepareCommand(MySqlCommand cmd, MySqlConnection conn, MySqlTransaction trans, string cmdText, MySqlParameter[] cmdParms)
		{
			if (conn.State != ConnectionState.Open)
			{
				conn.Open();
			}
			cmd.Connection = conn;
			cmd.CommandText = cmdText;
			if (trans != null)
			{
				cmd.Transaction = trans;
			}
			cmd.CommandType = CommandType.Text;
			if (cmdParms == null)
			{
				return;
			}
			foreach (MySqlParameter mySqlParameter in cmdParms)
			{
				if ((mySqlParameter.Direction == ParameterDirection.InputOutput || mySqlParameter.Direction == ParameterDirection.Input) && mySqlParameter.Value == null)
				{
					mySqlParameter.Value = DBNull.Value;
				}
				cmd.Parameters.Add(mySqlParameter);
			}
		}
	}
}