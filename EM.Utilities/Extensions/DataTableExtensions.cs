using Oracle.ManagedDataAccess.Client;
using NewRelic.Api.Agent;

namespace EM.Utilities.Extensions
{
    using System;
    using System.Data;
    using System.Data.SqlClient;

    public static class DataTableExtensions
    {
        [Transaction]
        public static void SafeLoad(this DataTable dt, string sql, OracleConnection conn)
        {
            using (var cmd = new OracleCommand(sql, conn))
            {
                dt.CmdSafeLoad(cmd);
            }
        }

        [Transaction]
        public static void CmdSafeLoad(this DataTable dt, OracleCommand cmd)
        {
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var row = dt.NewRow();
                        foreach (DataColumn col in dt.Columns)
                        {
                            row[col.ColumnName] = reader[col.ColumnName] == DBNull.Value ? "" : reader[col.ColumnName].ToString();
                        }
                        dt.Rows.Add(row);
                    }
                }
                reader.Close();
            }
        }
    }
}
