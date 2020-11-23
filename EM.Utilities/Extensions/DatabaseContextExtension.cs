using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Dynamic;
using System.Linq;
using Oracle.ManagedDataAccess.Client;
using NewRelic.Api.Agent;

namespace EM.Utilities.Extensions
{
    public static class DatabaseContextExtension
    {
        /// <summary>
        /// Extension method for truncating a table in the DB Context
        /// </summary>
        /// <param name="database"></param>
        /// <param name="tableName"></param>
        [Transaction]
        public static void Truncate(this Database database, string tableName)
        {
            database.ExecuteSqlCommand($"TRUNCATE TABLE {tableName}");
        }

        [Transaction]
        public static IEnumerable<dynamic> DynamicSqlQuery(this Database database, string sql, params object[] parameters)
        {
            using (var con = new OracleConnection(database.Connection.ConnectionString))
            {
                using (var command = new OracleCommand(sql, con))
                {
                    con.Open();
                    command.CommandText = sql;
                    parameters.ToList().ForEach(param=>command.Parameters.Add(param));
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            yield return GetDynamicData(reader);
                        }
                    }
                }
                con.Close();
            }
        }

        [Transaction]
        public static IEnumerable<dynamic> DynamicAuditSqlQuery(this Database database, string sql, params object[] parameters)
        {
            using (var con = new OracleConnection(database.Connection.ConnectionString))
            {
                using (var command = new OracleCommand(sql, con))
                {
                    con.Open();
                    command.CommandText = sql;
                    parameters.ToList().ForEach(param=>command.Parameters.Add(param));
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            yield return GetDynamicData(reader);
                        }
                    }
                    //commit after select
                    command.CommandText = "commit";
                    command.CommandType = CommandType.Text;
                    command.ExecuteNonQuery();
                }
                con.Close();
            }
        }

        [Trace]
        private static dynamic GetDynamicData(OracleDataReader reader)
        {
            var expandoObject = new ExpandoObject() as IDictionary<string, object>;
            for (int i = 0; i < reader.FieldCount; i++)
            {
                expandoObject.Add(reader.GetName(i), reader.GetDataTypeName(i).Equals("Decimal") ? reader.IsDBNull(i) ? reader.GetValue(i) : reader.GetDouble(i) :  reader.GetValue(i));
            }
            return expandoObject;
        }

    }
}
