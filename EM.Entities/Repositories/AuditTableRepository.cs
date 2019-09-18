using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Text;
using EM.BusinessLogic.Interfaces.Persistence;
using Oracle.ManagedDataAccess.Client;

namespace EM.Entities.Repositories
{
    public class AuditTableRepository : SessionInfoRepository, IAuditTableRepository
    {
        public AuditTableRepository(IOracleContext databaseContext) : base(databaseContext)
        {

        }

        #region audit table lookups
        public List<dynamic> GetAuditTableLookups(int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false)
        {
            var auditTableLookups = GetData("AH_OBJECT_SOURCE", pageSize, page, filters, string.IsNullOrEmpty(sortColumn) ? "tblparent" : sortColumn, sortDescending).ToList();
            return auditTableLookups;
        }

        public int GetAuditTableLookupsCount(Dictionary<string, List<string>> filters = null)
        {
            var sql = new StringBuilder("select count(1) from AH_OBJECT_SOURCE");
            //filter
            if (filters != null && filters.Any())
            {
                sql.Append(" where ");
                sql.Append(BuildFilters("AH_OBJECT_SOURCE", filters));
            }
            else
            {
                sql.Append(" where tblhist is not null");
            }
            var count = context.Database.SqlQuery<int>(sql.ToString()).FirstOrDefault();
            return count;
        }
        #endregion audit table lookups

        #region audit tables
        public List<dynamic> GetAuditTableRecords(string tableName, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false)
        {
            var auditTableLookups = GetData($"{tableName}@ah1prod.dblink", pageSize, page, filters, string.IsNullOrEmpty(sortColumn) ? "transdate" : sortColumn, sortDescending).ToList();
            return auditTableLookups;
        }

        public int GetAuditTableRecordsCount(string tableName, Dictionary<string, List<string>> filters = null)
        {
            var sql = new StringBuilder($"select count(1) from {tableName}@ah1prod.dblink");
            //filter
            if (filters != null && filters.Any())
            {
                sql.Append(" where ");
                sql.Append(BuildFilters($"{tableName}@ah1prod.dblink", filters));
            }
            var count = context.Database.SqlQuery<int>(sql.ToString()).FirstOrDefault();
            return count;
        }
        #endregion audit tables

        #region audit table detail
        public dynamic GetAuditTableDetail(int auditId)
        {
            var customfilter = new Dictionary<string, List<string>> {{"AUDID", new List<string> {auditId.ToString()}}};
            var detail = GetData("AH_AUDIT@ah1prod.dblink", 1, 1, customfilter, "audid").FirstOrDefault();
            return detail;
        }
        #endregion audit table detail


        #region web site log
        public List<dynamic> GetWebsiteLogRecords(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null,
            bool sortDescending = false)
        {
            var customFilters = new Dictionary<string, List<string>>();
            if (filters != null)
            {
                customFilters = filters;
            }
            customFilters.Add("COMPANYID", new List<string> { companyId.ToString() });
            var log = GetData("u_readonly.ems_web_site_log", pageSize, page, customFilters,
                string.IsNullOrEmpty(sortColumn) ? "timestamp" : sortColumn, sortDescending).ToList();
            return log;
        }

        public int GetWebsiteLogRecordsCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            var sql = new StringBuilder($"select count(1) from u_readonly.ems_web_site_log where companyid = {companyId}");
            //filter
            if (filters != null && filters.Any())
            {
                sql.Append(" where ");
                sql.Append(BuildFilters("u_readonly.ems_web_site_log", filters));
            }
            var count = context.Database.SqlQuery<int>(sql.ToString()).FirstOrDefault();
            return count;
        }

        #endregion web site log

        #region get options
        public IDictionary<int, string> GetCompanies()
        {
            var result = context.BS__EMS_COMPANIES.Where(a => a.COMPANYID > 0 && (a.COMPANYTYPEID == 1 || a.COMPANYTYPEID == 2))
                .Select(a => new {Id = (int) a.COMPANYID, Value = a.COMPANYNAME}).OrderBy(a => a.Value)
                .ToDictionary(a => a.Id, a => a.Value);
            return result;
        }
        #endregion get options

        private IEnumerable<dynamic> GetData(string tableName, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false)
        {
            using (var con = new OracleConnection(context.Database.Connection.ConnectionString))
            {
                //sql query
                var sql = new StringBuilder($"select * from(select a.*, row_number() over(order by {sortColumn} ");
                sql.Append(!sortDescending ? "asc" : "desc");
                sql.Append($") rn from {tableName} a");
                //filter
                if (filters != null && filters.Any())
                {
                    sql.Append(" where ");
                    sql.Append(BuildFilters(tableName, filters));
                }
                else
                {
                    if (tableName.Equals("AH_OBJECT_SOURCE")) sql.Append(" where tblhist is not null");
                }
                var from = pageSize * (page - 1);
                var to = from + pageSize;

                sql.Append($" ) b where b.rn between {from + 1} and {to} order by b.rn");
                using (var command = new OracleCommand(sql.ToString(), con))
                {
                    con.Open();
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

                    con.Close();
                }

            }
        }

        private dynamic GetDynamicData(OracleDataReader reader)
        {
            var expandoObject = new ExpandoObject() as IDictionary<string, object>;
            for (int i = 0; i < reader.FieldCount; i++)
            {
                expandoObject.Add(reader.GetName(i), reader[i]);
            }
            return expandoObject;
        }

        private string BuildFilters(string tableName, Dictionary<string, List<string>> filters)
        {
            var result = new StringBuilder();
            if (tableName.Equals("AH_OBJECT_SOURCE")) result.Append("tblhist is not null");
            foreach (var filter in filters)
            {
                if (filter.Value != null && filter.Value.Any())
                {
                    if (filter.Value.Count == 1)
                    {
                        result.Append(result.Length == 0
                            ? $" {filter.Key} = {filter.Value[0]}"
                            : $" and {filter.Key} = {filter.Value[0]}");
                    }
                    //else
                    //{
                    //    result.Append($"{filter.Key} in(");
                    //    filter.Value.ForEach(a =>
                    //    {
                    //        result.Append($"{a},");
                    //    });
                    //    result = result.Remove(result.Length - 1, 1);
                    //}
                }
            }

            return result.ToString();
        }
    }
}