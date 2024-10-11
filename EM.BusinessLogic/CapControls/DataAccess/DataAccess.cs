//namespace EM.BusinessLogic.CapControls
//using CapControls.Common;
//using CapControls.Common.Auditing;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
//using System.Runtime.Caching;
using System.Text;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls
{

    ///// <summary>
    ///// Used by DataAccess.CreateDataTableColumns() and DataAccess.CreateBcpMappings()
    ///// </summary>
    //public class ColumnInfo
    //{
    //	public string Name { get; set; }
    //	public Type DataType { get; set; }
    //	/// <summary>
    //	/// Used for strings to limit the MaxLength. Don't set for non-string types. If not set for strings, "max" will be used
    //	/// </summary>
    //	public int? Size { get; set; }
    //	private ColumnInfo(string name, Type dataType, int? size)
    //	{ Name = name; DataType = dataType; Size = size; }
    //	public ColumnInfo(string name, Type dataType)
    //		: this(name, dataType, null)
    //	{ }
    //	public ColumnInfo(string name, Type dataType, int size)
    //		: this(name, dataType, (int?)size)
    //	{ }
    //}

    ///// <summary>
    ///// Used for batches of queries that either need the same connection or will be run asynchronously
    ///// </summary>
    //public class Query
    //{
    //	public CommandType CommandType { get; set; }
    //	public string CommandText { get; set; }
    //	public bool CanBeAsynchronous { get; set; }
    //	public Dictionary<string, object> Parameters { get; set; }
    //	public bool ExpectsResults { get; set; }

    //	public Query(string commandText) : this(commandText, null, CommandType.StoredProcedure, false) { }
    //	public Query(string commandText, Dictionary<string, object> parameters) : this(commandText, parameters, CommandType.StoredProcedure, false) { }
    //	public Query(string commandText, Dictionary<string, object> parameters, CommandType commandType) : this(commandText, parameters, commandType, false) { }
    //	public Query(string commandText, Dictionary<string, object> parameters, CommandType commandType, bool canBeAsynchronous)
    //	{
    //		ExpectsResults = true;
    //		CommandText = commandText;
    //		Parameters = parameters;
    //		CommandType = commandType;
    //		CanBeAsynchronous = canBeAsynchronous;
    //	}

    //}

    //public class DatabaseAccessLogParams
    //{
    //	public DatabaseAccessLogParams() { }

    //	public string UserName { get; set; }
    //	public int ClientId { get; set; }
    //}

    public class DataAccess
    {
        private string _sqlConnectionString;

        public const string ReturnValueParameterName = "@returnValue";
        //	public const string MemoryCacheCheckpointUnloaded = nameof(MemoryCacheCheckpointUnloaded);

        //	private const string MarsSuffix = "MultipleActiveResultSets=True";

        private int _commandTimeout;

        private bool _logDatabaseAccess;
        //	public string UserName { get; set; }
        //	public int ClientID { get; set; }

        //	public DatabaseAccessLogParams AccessParams { get; set; }

        //	//  The constructors all need to do the same thing with slight variations, so they all pass through the
        //	//  DataAccess(string connString, bool logAccess = true) version
        //	#region Constructors
        //	Default constructor: Calls full constructor with default values
        public DataAccess(bool logAccess = true) : this("LocalSqlServer", logAccess) { }
        //	//  Override timeout: calls default constructor which calls full constructor. Timeout is set afterward
        //	public DataAccess(int commandTimeout, bool logAccess = true) : this(logAccess) { _commandTimeout = commandTimeout; }
        //	//	Full constructor
        public DataAccess(string connString, bool logAccess = true)
        {
            _logDatabaseAccess = logAccess;
            _sqlConnectionString = connString;
            _commandTimeout = -1;
            string setting = ConfigurationManager.AppSettings["SqlCommandTimeout"];
            int timeout;
            if (setting != null && int.TryParse(setting, out timeout))
                _commandTimeout = timeout;
        }
        //#endregion

        //	/// <summary>
        //	/// Set to True to use Multiple Active RecordSets (false by default)
        //	/// </summary>
        //	public bool UseMars { get; set; }

        //	public static string GetFormattedQuery(SqlCommand command)
        //	{
        //		const string DateFormat = "yyyy-MM-dd";
        //		const string TimeFormat = DateFormat + " HH:mm:ss.fff";

        //		string exec = command.CommandType == CommandType.StoredProcedure ? "EXEC " : "";
        //		var r = command.Parameters.Cast<SqlParameter>().Where(x => x.Direction == ParameterDirection.ReturnValue).FirstOrDefault();
        //		string rv = "";
        //		if (r != null)
        //			rv = " -- " + r.ParameterName + "=" + (r.Value == null || r.Value == DBNull.Value ? "null" : r.Value.ToString());
        //		return exec + command.CommandText + " " +
        //			// Omit return value (if any)
        //			string.Join(", ", command.Parameters.Cast<SqlParameter>().Where(x => x.Direction != ParameterDirection.ReturnValue).Select(x =>
        //			{
        //				string val = x.Value == null || x.Value == DBNull.Value ? "null" : x.Value.ToString();
        //				if (x.Value != null)
        //				{
        //					Type t = x.Value.GetType();
        //					//	Format DateTime
        //					if (t == typeof(DateTime) || (t == typeof(DateTime?) && ((DateTime?)x.Value).HasValue))
        //					{
        //						DateTime dt = (DateTime)x.Value;
        //						//	If the time is midnight, use date format only
        //						string format = dt.TimeOfDay == new TimeSpan(0) ? DateFormat : TimeFormat;
        //						val = "'" + dt.ToString(format) + "'";
        //					}
        //					else if (t == typeof(string) || t == typeof(Guid))
        //						//	Quote strings and GUIDs
        //						val = "'" + val + "'";
        //				}
        //				return x.ParameterName + "=" + val;
        //			})) + rv;
        //	}

        //	public static void PrintQuery(string procedure, Dictionary<string, object> paramList = null, Dictionary<string, object> outParams = null)
        //	{
        //		// Create a new command

        //		using (var command = new SqlCommand(procedure) { CommandType = CommandType.StoredProcedure })
        //		{
        //			AddParametersToCommand(command, paramList, outParams, true);
        //			PrintQuery(command);
        //		}
        //	}
        //	public static void PrintQuery(SqlCommand command, TimeSpan? elapsed = null)
        //	{
        //		if (Debugger.IsAttached)
        //		{
        //			string time = elapsed.HasValue ? string.Format(@"  -- Time:{0:mm\:ss\.ffff}", elapsed) : "";
        //			Debug.WriteLine(GetFormattedQuery(command) + time);
        //		}
        //	}

        [Trace]
        private static string GetConnectionStringByName(string conName)
        {
            // Assume failure.
            string returnValue = null;

            // Look for the name in the connectionStrings section.
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[conName];

            // If found, return the connection string.
            if (settings != null)
                returnValue = settings.ConnectionString;

            return returnValue;
        }

        [Trace]
        private string GetConnectionString()
        {
            string connect = GetConnectionStringByName(_sqlConnectionString);
            //if (UseMars)
            //{
            //    if (!connect.EndsWith(";")) connect += ";";
            //    connect += MarsSuffix;
            //}
            return connect;
        }

        [Trace]
        private SqlConnection GetConnection()
        {
            var newCon = new SqlConnection(GetConnectionString());
            newCon.Open();
            return newCon;
        }

        //	//	Make sure every public DataAccess method that access the database calls this (or calls AddParametersToCommand--which calls this)
        //	public static void CheckMemoryCache()
        //	{
        //		//	We ONLY care when running the website (not the apps that use CapControls.dll)
        //		if (HttpContext.Current == null) return;
        //		if (MemoryCacheCheckPoint == null)
        //			throw new AppDomainUnloadedException(MemoryCacheCheckpointUnloaded);
        //	}
        //	public static DateTime? MemoryCacheCheckPoint
        //	{
        //		get { return MemoryCache.Default[nameof(MemoryCacheCheckPoint)] as DateTime?; }
        //		set { MemoryCache.Default[nameof(MemoryCacheCheckPoint)] = value; }
        //	}

        [Transaction]
        public DataTable ReturnRecordset(string procName, Dictionary<string, object> paramList, Dictionary<string, object> outParams = null)
        {
            DataTable dataTable = null;

            using (var dataCon = GetConnection())
            using (var command = new SqlCommand(procName, dataCon))
            using (var dataAdapt = new SqlDataAdapter(command))
            {
                //if (_logDatabaseAccess)
                //    LogDatabaseAccess(procName, paramList);

                command.CommandType = CommandType.StoredProcedure;
                if (_commandTimeout > 0)
                    command.CommandTimeout = _commandTimeout;

                AddParametersToCommand(command, paramList, outParams, false);

                // Get the data reader
                dataTable = new DataTable();

                var qStart = DateTime.Now;
                dataAdapt.Fill(dataTable);
                //PrintQuery(command, DateTime.Now - qStart);
                SetOutputParameters(command, outParams);
                dataTable.CaseSensitive = false;
            }

            return dataTable;

        }

        [Transaction]
        public DataSet ReturnDataset(string procName, Dictionary<string, object> paramList, Dictionary<string, object> outParams = null)
        {
            //if (_logDatabaseAccess)
            //    LogDatabaseAccess(procName, paramList);

            DataSet results = null;

            using (var dataCon = GetConnection())
            using (var command = new SqlCommand(procName, dataCon))
            using (var dataAdapt = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                if (_commandTimeout > 0)
                    command.CommandTimeout = _commandTimeout;
                AddParametersToCommand(command, paramList, outParams, false);

                results = new DataSet();

                var qStart = DateTime.Now;
                dataAdapt.Fill(results);
                //PrintQuery(command, DateTime.Now - qStart);
                SetOutputParameters(command, outParams);
                results.CaseSensitive = false;
            }

            return results;
        }

        [Transaction]
        public DataSet BulkCopyData(DataTable tableToBulkCopy, string destinationTable, bool isDestinationTempTable, Dictionary<string, string> columnMappings,
            string procName, Dictionary<string, object> paramList, Dictionary<string, object> outParams = null, int bcpTimeoutSeconds = 120)
        {
            //CheckMemoryCache();
            if (tableToBulkCopy == null)
                throw new ArgumentNullException("tableToBulkCopy");
            if (string.IsNullOrEmpty(destinationTable))
                throw new ArgumentException("destinationTable");

            DataSet result = null;

            using (var dataCon = GetConnection())
            using (var bulkCopy = new SqlBulkCopy(dataCon))
            using (var command = dataCon.CreateCommand())
            {
                if (isDestinationTempTable)
                {
                    if (!destinationTable.StartsWith("#"))
                        destinationTable = "#" + destinationTable;
                    command.CommandType = CommandType.Text;
                    command.CommandText = BuildBulkImportTableScript(tableToBulkCopy, destinationTable);
                    var qStart = DateTime.Now;
                    command.ExecuteNonQuery();
                    //PrintQuery(command, DateTime.Now - qStart);
                }

                bulkCopy.BulkCopyTimeout = bcpTimeoutSeconds;
                bulkCopy.DestinationTableName = destinationTable;
                if (columnMappings != null && columnMappings.Count > 0)
                {
                    foreach (KeyValuePair<string, string> item in columnMappings)
                        bulkCopy.ColumnMappings.Add(item.Key, item.Value);
                }
                bulkCopy.WriteToServer(tableToBulkCopy);

                if (!string.IsNullOrEmpty(procName))
                {
                    //if (_logDatabaseAccess)
                    //    LogDatabaseAccess(procName, paramList);

                    command.CommandTimeout = 120;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = procName;
                    AddParametersToCommand(command, paramList, outParams, true);
                    using (var da = new SqlDataAdapter(command))
                    {
                        result = new DataSet();
                        var qStart = DateTime.Now;
                        da.Fill(result);
                        //PrintQuery(command, DateTime.Now - qStart);
                        result.CaseSensitive = false;
                    }
                    //	Add return value to paramList (if we have one that doesn't already have the return value name)
                    if (paramList != null && !GetParamKeys(paramList).ContainsKey(ReturnValueParameterName))
                        paramList.Add(ReturnValueParameterName, command.Parameters[ReturnValueParameterName].Value);
                    SetOutputParameters(command, outParams);
                }

                return result;

            }
        }

        //	/// <summary>
        //	/// Execute several queries on one connection (either because they need the same connection or running asynchronously)
        //	/// NOTE: If using asynchronous, you must set UseMars = true
        //	/// </summary>
        //	/// <param name="queries">List of Query objects to be run</param>
        //	/// <param name="useAsync">If true, any queries marked CanBeAsynchronous = true will be run asynchronously</param>
        //	/// <returns>List of DataTables with results</returns>
        //	public List<DataTable> ExecuteBatch(List<Query> queries, bool useAsync = false)
        //	{
        //		CheckMemoryCache();
        //		if (useAsync && !UseMars) throw new ArgumentException("Do not set useAsync = True without setting UseMars = true on the DataAccess instance.");

        //		Dictionary<SqlCommand, DataTable> tableDict = null; // Results will be placed in a dictionary keyed by command (since async could return out of order)
        //		var batches = new List<List<Tuple<SqlCommand, bool>>>();
        //		var batchFlag = new List<bool>();   // Async flag by batch
        //		List<Tuple<SqlCommand, bool>> batch = null; // Used for current batch
        //		bool async = false; // Is my current batch asynchronous?

        //		using (var cn = GetConnection())
        //		{
        //			//	Divide queries into batches (in order... when async flag changes, add a new batch)
        //			queries.ForEach(q =>
        //			{
        //				var cmd = cn.CreateCommand();
        //				cmd.CommandText = q.CommandText;
        //				cmd.CommandType = q.CommandType;
        //				if (_commandTimeout > 0)
        //					cmd.CommandTimeout = _commandTimeout;
        //				//	Add parameters
        //				if (q.Parameters != null)
        //					q.Parameters.Keys.ToList().ForEach(k => cmd.Parameters.AddWithValue(k, q.Parameters[k]));

        //				//	canAsync is false if useAsync is false or query must be synchronous
        //				bool canAsync = q.CanBeAsynchronous && useAsync;

        //				//	Do we need a new batch?
        //				if (batches.Count == 0 || canAsync != async)
        //				{
        //					batchFlag.Add(canAsync);
        //					batches.Add(batch = new List<Tuple<SqlCommand, bool>>());
        //					async = canAsync;
        //				}
        //				batch.Add(new Tuple<SqlCommand, bool>(cmd, q.ExpectsResults));
        //			});

        //			//	Create the result dictionary (only for commands that expect results)
        //			tableDict = batches.SelectMany(b => b.Where(q => q.Item2).Select(q => q.Item1)).ToDictionary(k => k, v => (DataTable)null);

        //			//	Local Function for running the query
        //			Func<Tuple<SqlCommand, bool>, bool> runQuery = c =>
        //			{
        //				var cmd = c.Item1;
        //				bool hasResults = c.Item2;
        //				using (cmd)
        //				{
        //					if (hasResults)
        //						using (var da = new SqlDataAdapter(cmd))
        //						{
        //							DataTable table = new DataTable();
        //							//	Putting the name of the stored-procedure in the TableName is helpful for debugging
        //							if (cmd.CommandType == CommandType.StoredProcedure) table.TableName = cmd.CommandText;
        //							var qStart = DateTime.Now;
        //							da.Fill(table);
        //							PrintQuery(cmd, DateTime.Now - qStart);
        //							tableDict[cmd] = table;
        //						}
        //					else
        //					{
        //						var qStart = DateTime.Now;
        //						cmd.ExecuteNonQuery();
        //						PrintQuery(cmd, DateTime.Now - qStart);
        //					}
        //				}
        //				return true;
        //			};

        //			int i = 0;
        //			batches.ForEach(b =>
        //			{
        //				async = batchFlag[i++];
        //				if (async)
        //					Parallel.ForEach(b, q => runQuery(q));
        //				else
        //					b.ForEach(q => runQuery(q));
        //			});

        //		}
        //		return tableDict.Values.ToList();
        //	}

        [Transaction]
        public int ExecuteQuery(string procName, Dictionary<string, object> paramList, bool hasReturn, Dictionary<string, object> outParams = null)
        {
            //if (_logDatabaseAccess)
            //    LogDatabaseAccess(procName, paramList);

            int retVal = 0;
            // Get a new database connection
            using (var dataCon = GetConnection())
            using (var command = new SqlCommand(procName, dataCon))
            {
                command.CommandType = CommandType.StoredProcedure;
                if (_commandTimeout > 0)
                    command.CommandTimeout = _commandTimeout;

                AddParametersToCommand(command, paramList, outParams, hasReturn);
                // Execute
                var qStart = DateTime.Now;
                command.ExecuteNonQuery();
                //PrintQuery(command, DateTime.Now - qStart);

                if (hasReturn)
                    retVal = (int)command.Parameters[ReturnValueParameterName].Value;
                SetOutputParameters(command, outParams);
            }
            return retVal;
        }

        [Trace]
        private static string BuildBulkImportTableScript(DataTable table, string tableName)
        {
            StringBuilder script = new StringBuilder();
            script.Append("CREATE TABLE " + tableName + " ( ");
            foreach (DataColumn column in table.Columns)
            {
                script.AppendFormat(CultureInfo.InvariantCulture, "[{0}] {1} NULL,", column.ColumnName, GetColumnType(column));
            }

            return script.ToString().TrimEnd(new char[] { ',' }) + " )";
        }

        [Trace]
        private static string GetColumnType(DataColumn column)
        {
            string columnType = "nvarchar(max)";
            if (column.DataType == typeof(int))
                columnType = "int";
            else if (column.DataType == typeof(string) && column.MaxLength > 0)
                columnType = "nvarchar(" + column.MaxLength.ToString(CultureInfo.InvariantCulture) + ")";
            else if (column.DataType == typeof(DateTime))
                columnType = "smalldatetime";
            else if (column.DataType == typeof(bool))
                columnType = "bit";
            else if (column.DataType == typeof(Guid))
                columnType = "uniqueidentifier";
            else if (column.DataType == typeof(double))
                columnType = "float";
            else if (column.DataType == typeof(decimal))
                columnType = "decimal(38, 12)";
            return columnType;
        }

        [Transaction]
        public static T IfDbNull<T>(object value)
        {
            return IfDbNull<T>(value, default(T));
        }

        [Transaction]
        public static T IfDbNull<T>(object value, T defaultValue)
        {
            return value != DBNull.Value ? (T)Convert.ChangeType(value, Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T) /*typeof(T)*/) : defaultValue;
        }

        [Transaction]
        public static bool IsColumnAvailable(DataRow row, string columnName, bool checkNullValue)
        {
            return (row.Table.Columns.Contains(columnName) && (!checkNullValue || !row.IsNull(columnName)));
        }
        //	public static void CreateDataTableColumns(DataTable table, List<ColumnInfo> colData)
        //	{
        //		colData.ForEach(c =>
        //		{
        //			table.Columns.Add(c.Name, c.DataType);
        //			if (c.Size.HasValue && c.Size.Value > 0)
        //				table.Columns[c.Name].MaxLength = c.Size.Value;
        //		});
        //	}

        //	public static string DataTableToText(DataTable table)
        //	{
        //		return string.Join("\r\n", table.GetRows().Select(r => string.Join("\t", r.ItemArray.Select(c => c.ToString()))));
        //	}

        //	public static Dictionary<string, string> CreateBcpMappings(List<ColumnInfo> colData)
        //	{
        //		return colData.ToDictionary(k => k.Name, v => v.Name);
        //	}

        //	private void LogDatabaseAccess(string procedureName, Dictionary<string, object> paramList)
        //	{
        //		try
        //		{
        //			if (HttpContext.Current != null && HttpContext.Current.Session != null && CapControlsState.CurrentUser != null)
        //			{
        //				UserName = CapControlsState.CurrentUser.UserName;
        //				ClientID = CapControlsState.ClientId;
        //			}
        //			if (!string.IsNullOrEmpty(UserName))
        //			{
        //				DatabaseAccessLog log = new DatabaseAccessLog()
        //				{
        //					ClientId = ClientID,
        //					UserName = UserName,
        //					Parameters = ConvertParamListToString(paramList),
        //					ProcedureName = procedureName
        //				};
        //				new Thread(new ThreadStart(log.ThreadRunner)).Start();
        //			}

        //		}
        //		catch (Exception ex)
        //		{
        //			CapWebHelper.SendExceptionEmail(ex);
        //		}
        //	}

        //	/// <summary>
        //	/// Create a paramList dictionary by passing names and values
        //	/// </summary>
        //	/// <param name="namesAndValues">(e.g. "@id", clientId, "@date", DateTime.Now, etc.)</param>
        //	public static Dictionary<string, object> CreateParams(params object[] namesAndValues)
        //	{
        //		if (namesAndValues.Length == 0)
        //			return null;

        //		if (namesAndValues.Length % 2 != 0)
        //			throw new ArgumentException(@"namesAndValues must be pairs (e.g. ""@id"", 5, ""@date"", DateTime.Now).");

        //		//  Make sure all the keys are strings
        //		var keys = namesAndValues.Where((nv, i) => i % 2 == 0).ToList();
        //		if (keys.Any(k => k.GetType() != typeof(string)))
        //			throw new ArgumentException("First of each pair must be a string.");

        //		//  Merge keys and values
        //		return keys.Zip(namesAndValues.Where((nv, i) => i % 2 == 1), (key, value) => new { key, value })
        //			.ToDictionary(k => (string)k.key, v => v.value, StringComparer.OrdinalIgnoreCase);
        //	}

        //	private static string ConvertParamListToString(Dictionary<string, object> paramList)
        //	{
        //		return paramList == null || !paramList.Any() ? "" : string.Join("\r\n", paramList.Select(kv => $"{kv.Key}  |  {ConvertParamValue(kv.Value)}"));
        //	}

        //	private static string ConvertParamValue(object paramValue)
        //	{
        //		if (paramValue == null)
        //			return "<none>";
        //		else if (paramValue.GetType().Name.Equals("Byte[]", StringComparison.InvariantCultureIgnoreCase))
        //			return string.Format("<file bytes {0}>", ((byte[])paramValue).Length);
        //		else
        //			return paramValue.ToString();
        //	}

        //	Get a case-insensitive dictionary of keys
        private static Dictionary<string, string> GetParamKeys(Dictionary<string, object> paramList) =>
            paramList?.ToDictionary(k => k.Key, v => v.Key, StringComparer.OrdinalIgnoreCase);

        [Trace]
        private static void AddParametersToCommand(SqlCommand command, Dictionary<string, object> paramList, Dictionary<string, object> outParams, bool hasReturn)
        {
            //CheckMemoryCache();
            //	Add input parameters
            if (paramList?.Any() ?? false)
                paramList.ToList().ForEach(kv => command.Parameters.AddWithValue(kv.Key, kv.Value));

            //	Add output parameters
            if (outParams?.Any() ?? false)
            {
                outParams.ToList().ForEach(kv =>
                {
                    var isInput = command.Parameters.Contains(kv.Key);
                    var p = isInput ? command.Parameters[kv.Key] : command.Parameters.AddWithValue(kv.Key, kv.Value);
                    p.Direction = isInput ? ParameterDirection.InputOutput : ParameterDirection.Output;
                    //	Convert null to DBNull or it will fail in most cases
                    if (p.Value == null) p.Value = DBNull.Value;
                });
            }

            //	Add return parameters
            if (hasReturn)
            {
                command.Parameters.Add(ReturnValueParameterName, SqlDbType.Int);
                command.Parameters[ReturnValueParameterName].Direction = ParameterDirection.ReturnValue;
            }

            //	Set all variable lengths to max
            command.Parameters.Cast<SqlParameter>().ToList().ForEach(p =>
            {
                if (p.SqlDbType.In(SqlDbType.VarChar, SqlDbType.NVarChar, SqlDbType.VarBinary))
                    p.Size = -1;
            });

        }

        [Trace]
        private static void SetOutputParameters(SqlCommand command, Dictionary<string, object> outParams)
        {
            //	Set output values if requested
            if (outParams?.Any() ?? false)
                outParams.Keys.ToList().ForEach(o => outParams[o] = command.Parameters[o].Value);
        }

    }
}