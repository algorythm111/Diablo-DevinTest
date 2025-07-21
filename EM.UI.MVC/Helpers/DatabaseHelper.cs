using System;
using System.Configuration;
using System.Threading;
using System.Threading.Tasks;
using Datadog.Trace.Annotations;
using EM.Utilities.Extensions;
using Oracle.ManagedDataAccess.Client;

namespace EM.UI.MVC.Helpers
{
    public static class DatabaseHelper
    {
        [Trace]
        public static async Task<int> CountInvalidDatabaseObjectsAsync(CancellationToken ct = default)
        {
            const string sql = @"
  select COUNT(1)
    from DBA_OBJECTS
   where OWNER = sys_context('userenv', 'current_schema')
     and STATUS = 'INVALID'
";

            var result = await ExecuteScalarAsync(sql, null, ct);
            return result.ToInt();
        }

        [Trace]
        public static async Task<string> GetBackendVersionAsync(CancellationToken ct = default)
        {
            const string sql = @"
  select RELEASE_VERSION
    from EMS_APP_VERSION
   where RECTYPE = 'B'
     and upper(RELEASE_VERSION) not like '%AHMODS%'
     and ROWNUM = 1
order by INSTALL_DATE DESC
";

            var releaseVersion = await ExecuteScalarAsync(sql, null, ct);
            return releaseVersion?.ToString();
        }

        [Trace]
        public static async Task<bool> IsNewLoginEnabledAsync(CancellationToken ct = default)
        {
            const string sql = "select upper(KEYVALUE) from EMS_APP_DEPLOYMENT where upper(KEYNAME) = 'UXLOGIN'";
            var uxLogin = await ExecuteScalarAsync(sql, null, ct);
            return uxLogin?.ToString() == "Y";
        }

        [Trace]
        public static async Task<string> GetSchemaPropertyAsync(string schemaPropName, CancellationToken ct = default)
        {
            const string sql = "select VALUE from EMS_SCHEMA_PROPERTY where NAME = :name";
            var p0 = new OracleParameter("name", schemaPropName);
            var schemaPropValue = await ExecuteScalarAsync(sql, new[] { p0 }, ct);
            return schemaPropValue?.ToString();
        }

        public static async Task<string> GetDbaBrand(CancellationToken ct = default)
        {
            const string sql = "select F_DBA_GET_EMENVIRONMENT from dual";
            var dbEnvironment = await ExecuteScalarAsync(sql, null, ct);
            return dbEnvironment?.ToString();
        }

        [Trace]
        private static async Task<object> ExecuteScalarAsync(string sql, Array paramArray, CancellationToken ct)
        {
            if (sql == null) throw new ArgumentNullException(nameof(sql));

            string connectionString = ConfigurationManager.ConnectionStrings["OracleContext"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(connectionString)) throw new InvalidOperationException("ConnectionString is missing.");

            using (var con = new OracleConnection(connectionString))
            {
                con.Open();
                using (var cmd = new OracleCommand(sql, con))
                {
                    if (paramArray != null)
                    {
                        cmd.Parameters.AddRange(paramArray);
                    }
                    return await cmd.ExecuteScalarAsync(ct);
                }
            }
        }
    }
}
