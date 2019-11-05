using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Text;
using EM.BusinessLogic.Audits;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.Connectors;
using Oracle.ManagedDataAccess.Client;

namespace EM.Entities.Repositories
{
    public class AuditTableRepository : SessionInfoRepository, IAuditTableRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;
        public AuditTableRepository(IOracleContext databaseContext, ISchemaPropertiesRepository schemaPropertiesRepository) : base(databaseContext)
        {
            _schemaPropertiesRepository = schemaPropertiesRepository;
        }

        #region audit table lookups
        public List<dynamic> GetAuditTableLookups(int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false)
        {
            var auditTableLookups = GetDeveloperOptionsData("AH_OBJECT_SOURCE", pageSize, page, filters, string.IsNullOrEmpty(sortColumn) ? "tblparent" : sortColumn, sortDescending).ToList();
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
            var auditTableLookups = GetDeveloperOptionsData($"{tableName}@ah1prod.dblink", pageSize, page, filters, string.IsNullOrEmpty(sortColumn) ? "transdate" : sortColumn, sortDescending).ToList();
            return auditTableLookups;
        }

        public List<dynamic> GetAuditTableRecords(string tableName, string[] columns, int pageSize, int page,
            int companyId, bool includeUserInfo = false, Dictionary<string, List<string>> filters = null,
            Dictionary<string, string> dataTypes = null, string sortColumn = null, bool sortDescending = false)
        {
            var auditTableLookups = GetData($"{tableName}", columns, pageSize, page, companyId, includeUserInfo, filters,
                dataTypes, string.IsNullOrEmpty(sortColumn) ? "transdate" : sortColumn, sortDescending).ToList();
            return auditTableLookups;
        }

        public List<dynamic> GetAuditTableRecords(int pageSize, int page, int companyId, AuditParam auditParam, string sortColumn = null,
            bool sortDescending = false)
        {
            var auditTableRecords = GetData(pageSize, page, companyId, auditParam, true, sortColumn, sortDescending).ToList();
            return auditTableRecords;
        }

        public List<dynamic> GetAuditTableRecords(string tableName, string joins, string[] columns, int pageSize, int page, int companyId,
            bool includeUserInfo = false, Dictionary<string, List<string>> filters = null, Dictionary<string, string> dataTypes = null, string sortColumn = null,
            bool sortDescending = false)
        {
            var auditTableLookups = GetData($"{tableName}", columns, pageSize, page, companyId, includeUserInfo, filters,
                dataTypes, string.IsNullOrEmpty(sortColumn) ? "transdate" : sortColumn, sortDescending).ToList();
            return auditTableLookups;
        }

        public int GetDeveloperOptionsAuditTableRecordsCount(string tableName, Dictionary<string, List<string>> filters = null)
        {
            var sql = new StringBuilder($"select count(1) from {tableName}@ah1.dblink");

            //filter
            if (filters != null && filters.Any())
            {
                sql.Append(" where ");
                sql.Append(BuildFilters($"{tableName}@ah1prod.dblink", filters));
            }
            var count = context.Database.SqlQuery<int>(sql.ToString()).FirstOrDefault();
            return count;
        }

        public int GetAuditRecordsCount(string tableName, string[] columns, int companyId, bool includeUserInfo = false, Dictionary<string, List<string>> filters = null, Dictionary<string, string> dataTypes = null)
        {
            //var dbLink = _schemaPropertiesRepository.GetSchemaPropertyValueByName("AUDIT_TABLE_DB_LINK", "ah1.dblink");
            var dbLink = "ah1.dblink";
            var columnName = "COMPANYID";
            var p1 = new OracleParameter("tableName", tableName.ToUpper());
            var p2 = new OracleParameter("columnName", columnName);
            var parameters = new object[] { p1, p2 };

            var companyCount = context.Database
                                   .SqlQuery<int?>(
                                       $"select count(1) from all_tab_cols@{dbLink} where owner = 'AH1PROD' and table_name = :tableName and column_name = :columnName",
                                       parameters).FirstOrDefault() ?? 0;

            if (companyCount > 0)
            {
                if (filters == null) filters = new Dictionary<string, List<string>>();
                if (dataTypes == null) dataTypes = new Dictionary<string, string>();
                if (!filters.ContainsKey("companyid"))
                {
                    filters.Add("companyid", new List<string> { companyId.ToString() });
                    dataTypes.Add("companyid", "number");
                }
                else
                {
                    filters["companyid"] = new List<string> { companyId.ToString() };
                }
            }

            var sql = new StringBuilder($"select count(1) from {tableName}@{dbLink} a");
            if(includeUserInfo) sql.Append($", ah_audit@{dbLink} ah");
            //filter
            if (filters != null && filters.Any())
            {
                if (!includeUserInfo) sql.Append(" where ");
                sql.Append(BuildFilters(includeUserInfo, filters, dataTypes));
            }

            var count = context.Database.SqlQuery<int?>(sql.ToString()).FirstOrDefault() ?? 0;

            return count;
        }

        #endregion audit tables

        #region audit table detail
        public dynamic GetAuditTableDetail(int auditId)
        {
            var customfilter = new Dictionary<string, List<string>> {{"AUDID", new List<string> {auditId.ToString()}}};
            var detail = GetDeveloperOptionsData("AH_AUDIT@ah1prod.dblink", 1, 1, customfilter, "audid").FirstOrDefault();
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
            var log = GetDeveloperOptionsData("u_readonly.ems_web_site_log", pageSize, page, customFilters,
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

        public List<dynamic> GetColumns(string tableName)
        {
            var auditParam = new AuditParam
            {
                TableName = "all_tab_cols",
                Columns = new []{"all_tab_cols"},
                Filters = new Dictionary<string, List<string>>(),
                DataTypes = new Dictionary<string, string>()
            };

            auditParam.Filters.Add("owner", new List<string>{ "AH1PROD" });
            auditParam.Filters.Add("table_name", new List<string> { tableName.ToUpper() });

            auditParam.DataTypes.Add("owner", "varchar2");
            auditParam.DataTypes.Add("table_name", "string");

            var columns = GetData(5000, 1,  0, auditParam, false, "column_id").ToList();
            return columns;



            //var cols = new[] {"column_id", "column_name", "data_type"};

            //var filters = new Dictionary<string, List<string>>();
            //var dataTypes = new Dictionary<string, string>();

            //filters.Add("owner", new List<string>{ "AH1PROD" });
            //filters.Add("table_name", new List<string> { tableName.ToUpper() });

            //dataTypes.Add("owner", "varchar2");
            //dataTypes.Add("table_name", "string");

            //var columns = GetData("all_tab_cols", cols, 5000, 1, 0, false, filters, dataTypes, "column_id").ToList();

            //return columns;
        }

        public List<dynamic> GetColumns1(string tableName)
        {
            var cols = new[] {"column_id", "column_name", "data_type"};

            var filters = new Dictionary<string, List<string>>();
            var dataTypes = new Dictionary<string, string>();

            filters.Add("owner", new List<string>{ "AH1PROD" });
            filters.Add("table_name", new List<string> { tableName.ToUpper() });

            dataTypes.Add("owner", "varchar2");
            dataTypes.Add("table_name", "string");

            var columns = GetData("all_tab_cols", cols, 5000, 1, 0, false, filters, dataTypes, "column_id").ToList();

            return columns;
        }



        #endregion get options

        private IEnumerable<dynamic> GetDeveloperOptionsData(string tableName, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false)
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

        private IEnumerable<dynamic> GetData(string tableName, string[] columns, int pageSize, int page, int companyId, bool includeUserInfo = false, Dictionary<string, List<string>> filters = null, Dictionary<string, string> dataTypes = null, string sortColumn = null, bool sortDescending = false)
        {
            //var dbLink = _schemaPropertiesRepository.GetSchemaPropertyValueByName("AUDIT_TABLE_DB_LINK", "ah1.dblink");
            var dbLink = "ah1.dblink";
            var companyCount = context.Database
                                  .SqlQuery<int?>(
                                      $"select count(1) from all_tab_cols@{dbLink} where owner = 'AH1PROD' and table_name = '{tableName}' and column_name = 'COMPANYID'")
                                  .FirstOrDefault() ?? 0;


            if (companyCount > 0)
            {
                if (filters == null) filters = new Dictionary<string, List<string>>();
                if (dataTypes == null) dataTypes = new Dictionary<string, string>();
                if (!filters.ContainsKey("companyid"))
                {
                    filters.Add("companyid", new List<string> { companyId.ToString() });
                    dataTypes.Add("companyid", "number");
                }
                else
                {
                    filters["companyid"] = new List<string> { companyId.ToString() };
                }
            }

            using (var con = new OracleConnection(context.Database.Connection.ConnectionString))
            {

                var colsWithAlias = columns.Select(a => $"a.{a}").ToList();
                var cols = string.Join(", ", colsWithAlias);
                //sql query
                var sql = includeUserInfo
                    ? new StringBuilder(
                        $"select * from(select ah.userid ahuserid, ah.companyid ahcompanid, ah.roleid ahroleid, {cols}, row_number() over(order by a.{sortColumn} ")
                    : new StringBuilder($"select * from(select {cols}, row_number() over(order by a.{sortColumn} ");
                sql.Append(!sortDescending ? "asc" : "desc");
                sql.Append($") rn from {tableName}@{dbLink} a");
                if (includeUserInfo)
                {
                    sql.Append($", ah_audit@{dbLink} ah");
                }
                //filter
                if (filters != null && filters.Any())
                {
                    if (!includeUserInfo) sql.Append(" where ");
                    sql.Append(BuildFilters(includeUserInfo, filters, dataTypes));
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

        private IEnumerable<dynamic> GetData(int pageSize, int page, int companyId, AuditParam auditParam, bool includeUserInfo = true, string sortColumn = null, bool sortDescending = false)
        {


            //var dbLink = _schemaPropertiesRepository.GetSchemaPropertyValueByName("AUDIT_TABLE_DB_LINK", "ah1.dblink");
            var dbLink = "ah1.dblink";
            var colsWithAlias = auditParam.Columns.Select(a => $"a.{a}").ToList();
            var cols = string.Join(", ", colsWithAlias);

            var sql = new StringBuilder();
            if (includeUserInfo)
            {
                sql.AppendLine($"select * ");
                sql.AppendLine($"  from ( ");
                sql.AppendLine($"    select ah.audid, ah.transtype, ah.transdate, ah.userid ahuserid,  ");
                sql.AppendLine($"           case  ");
                sql.AppendLine($"             when ah.userid is not null then ( ");
                sql.AppendLine($"               select max(u.loginid)  ");
                sql.AppendLine($"                 from ( ");
                sql.AppendLine($"                      select userid, loginid from bs__ems_user  ");
                sql.AppendLine($"                       union all ");
                sql.AppendLine($"                      select userid, loginid from ah_user@{dbLink} ");
                sql.AppendLine($"                    ) u where u.userid = ah.userid)  ");
                sql.AppendLine($"             else null  ");
                sql.AppendLine($"           end ahloginid, ");
                sql.AppendLine($"           ah.roleid ahroleid,  ");
                sql.AppendLine($"           case  ");
                sql.AppendLine($"             when ah.roleid is not null then ( ");
                sql.AppendLine($"               select max(r.rolename)  ");
                sql.AppendLine($"                 from ( ");
                sql.AppendLine($"                      select roleid, rolename from bs__ems_role  ");
                sql.AppendLine($"                       union all  ");
                sql.AppendLine($"                      select roleid, rolename from ah_role@{dbLink} ");
                sql.AppendLine($"                    ) r where r.roleid = ah.roleid)  ");
                sql.AppendLine($"             else null  ");
                sql.AppendLine($"           end ahrolename, ");
                sql.AppendLine($"           ah.companyid ahcompanyid,  ");
                sql.AppendLine($"           case  ");
                sql.AppendLine($"             when ah.companyid is not null then ( ");
                sql.AppendLine($"               select max(c.companyname)  ");
                sql.AppendLine($"                 from ( ");
                sql.AppendLine($"                      select companyid, companyname from bs__ems_company ");
                sql.AppendLine($"                       union all select companyid, companyname from ah_company@{dbLink} ");
                sql.AppendLine($"                    ) c where c.companyid = ah.companyid)  ");
                sql.AppendLine($"             else null  ");
                sql.AppendLine($"           end ahcompanyname, ");
                sql.AppendLine($"           {cols}, row_number() over(order by a.transdate asc) rn ");
                sql.AppendLine($"      from {auditParam.TableName}@{dbLink} a, ah_audit@{dbLink} ah");
                if (!string.IsNullOrEmpty(auditParam.DefaultParent))
                {
                    var parentCols = string.Join(", ",  auditParam.ParentColumns);
                
                    sql.AppendLine($"      , ( ");
                    sql.AppendLine($"          select distinct {parentCols} ");
                    sql.AppendLine($"            from ( ");
                    sql.AppendLine($"                    select {parentCols} from ems_rs_award ");
                    sql.AppendLine($"                     union all ");
                    sql.AppendLine($"                    select {parentCols} from ah_rs_award@{dbLink} ");
                    sql.AppendLine($"               ) ");
                    sql.AppendLine($"         ) b ");
                }
                sql.AppendLine($"     where a.audid = ah.audid ");
                if(auditParam.ParentJoins != null && auditParam.ParentJoins.Length > 0) sql.AppendLine($"       and {string.Join(" and ", auditParam.ParentJoins)} ");
                if (auditParam?.DefaultParentWhere?.Length > 0) sql.AppendLine($"       and {auditParam.DefaultParentWhere} ");
                //sql.AppendLine($"     ) ");
            }
            else
            {
                sql.AppendLine($"select * from(select {cols}, row_number() over(order by a.{sortColumn}) rn from {auditParam.TableName}@{dbLink} a where 1 = 1");
            }

            //filter
            if (auditParam.Filters != null && auditParam.Filters.Any())
            {
                sql.AppendLine(BuildFilters(auditParam.Filters, auditParam.DataTypes));
            }

            var from = pageSize * (page - 1);
            var to = from + pageSize;

            sql.AppendLine($" ) b where b.rn between {from + 1} and {to} order by b.rn");

            using (var con = new OracleConnection(context.Database.Connection.ConnectionString))
            {
                using (var command = new OracleCommand(sql.ToString(), con))
                {
                    con.Open();

                    if (auditParam?.DefaultParentWhere?.Length > 0)
                    {
                        var param = new OracleParameter();
                        param.ParameterName = "defaultCompanyId";
                        param.DbType = DbType.Int16;
                        param.Direction = ParameterDirection.Input;
                        param.Value = companyId;

                        command.Parameters.Add(param);
                    }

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

        public List<dynamic> GetAuditTypes()
        {
            List<dynamic> dataTree = new List<dynamic>();
            var types = GetAuditTypesRequest().ToList();
            foreach (var type in types)
            { 
                dataTree.Add(new { name = type.TYPENAME, value = GetTypeTree(type.TYPENAME) });
            }
            return types;
        }

        private IEnumerable<dynamic> GetTypeTree(string treeName)
        {
            using (var con = new OracleConnection(context.Database.Connection.ConnectionString))
            {
                var sql = new StringBuilder($"select * from AH_AUDIT_TYPE where ISVISIBLE = 'Y'");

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

        private IEnumerable<dynamic> GetAuditTypesRequest()
        {
            using (var con = new OracleConnection(context.Database.Connection.ConnectionString))
            {
                var sql = new StringBuilder($"select * from AH_AUDIT_TYPE where ISVISIBLE = 'Y'");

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
                }
            }

            return result.ToString();
        }

        private string BuildFilters(bool includeUserInfo, Dictionary<string, List<string>> filters, Dictionary<string, string> dataTypes)
        {
            var result = new StringBuilder();
            if(includeUserInfo) result.Append(" where a.audid = ah.audid");
            foreach (var filter in filters)
            {
                if (filter.Value != null && filter.Value.Any())
                {
                    result.Append(result.Length == 0 ? string.Empty : " and ");
                    if (filter.Value.Count == 1)
                    {
                        result.Append(new[] {"ahuserid", "ahcompanyid", "ahroleid"}.Contains(filter.Key)
                            ? " ah."
                            : " a.");
                        switch (dataTypes[filter.Key].ToLower())
                        {
                            case "varchar":
                            case "string":
                            case "char":
                            case "varchar2":
                            case "nvarchar":
                            case "nvarchar2":
                            case "clob":
                            case "raw":
                                result.Append($"{filter.Key} = '{filter.Value[0]}'");
                                break;
                            case "date":
                                result.Append($"{filter.Key} = to_date('{filter.Value[0]}', 'dd/mm/yyyy')");
                                break;
                            case "datetime":
                                result.Append($"{filter.Key} = to_date('{filter.Value[0]}', 'dd/mm/yyyy hh:mi:ss am/pm')");
                                break;
                            default:
                                result.Append($"{filter.Key} = {filter.Value[0]}");
                                break;

                        }
                    }
                    else
                    {
                        result.Append(new[] { "ahuserid", "ahcompanyid", "ahroleid" }.Contains(filter.Key)
                            ? " ah."
                            : " a.");
                        result.Append($"{filter.Key} in(");
                        filter.Value.ForEach(a =>
                        {
                            switch (dataTypes[filter.Key].ToLower())
                            {
                                case "varchar":
                                case "string":
                                case "char":
                                case "varchar2":
                                case "nvarchar":
                                case "nvarchar2":
                                case "clob":
                                case "raw":
                                    result.Append($"'{a}',");
                                    break;
                                case "date":
                                    result.Append($"to_date('{a}', 'dd/mm/yyyy'),");
                                    break;
                                case "datetime":
                                    result.Append($"to_date('{a}', 'dd/mm/yyyy hh:mi:ss am/pm'),");
                                    break;
                                default:
                                    result.Append($"{a},");
                                    break;

                            }
                        });
                        result = result.Replace(",", ") ", result.Length - 1, 1);
                    }
                }
            }

            return result.ToString();
        }

        private string BuildFilters(Dictionary<string, List<string>> filters, Dictionary<string, string> dataTypes)
        {
            var result = new StringBuilder();
            foreach (var filter in filters)
            {
                if (filter.Value != null && filter.Value.Any())
                {
                    result.AppendLine(" and ");
                    if (filter.Value.Count == 1)
                    {
                        result.Append(new[] {"ahuserid", "ahloginid", "ahcompanyid", "ahcompanyname", "ahroleid", "ahroleid"}.Contains(filter.Key)
                            ? " ah."
                            : " a.");
                        switch (dataTypes[filter.Key].ToLower())
                        {
                            case "varchar":
                            case "string":
                            case "char":
                            case "varchar2":
                            case "nvarchar":
                            case "nvarchar2":
                            case "clob":
                            case "raw":
                                result.Append($"{filter.Key} = '{filter.Value[0]}'");
                                break;
                            case "date":
                                result.Append($"{filter.Key} = to_date('{filter.Value[0]}', 'dd/mm/yyyy')");
                                break;
                            case "datetime":
                                result.Append($"{filter.Key} = to_date('{filter.Value[0]}', 'dd/mm/yyyy hh:mi:ss am/pm')");
                                break;
                            default:
                                result.Append($"{filter.Key} = {filter.Value[0]}");
                                break;

                        }
                    }
                    else
                    {
                        result.Append(new[] {"ahuserid", "ahloginid", "ahcompanyid", "ahcompanyname", "ahroleid", "ahroleid"}.Contains(filter.Key)
                            ? " ah."
                            : " a.");
                        result.Append($"{filter.Key} in(");
                        filter.Value.ForEach(a =>
                        {
                            switch (dataTypes[filter.Key].ToLower())
                            {
                                case "varchar":
                                case "string":
                                case "char":
                                case "varchar2":
                                case "nvarchar":
                                case "nvarchar2":
                                case "clob":
                                case "raw":
                                    result.Append($"'{a}',");
                                    break;
                                case "date":
                                    result.Append($"to_date('{a}', 'dd/mm/yyyy'),");
                                    break;
                                case "datetime":
                                    result.Append($"to_date('{a}', 'dd/mm/yyyy hh:mi:ss am/pm'),");
                                    break;
                                default:
                                    result.Append($"{a},");
                                    break;

                            }
                        });
                        result = result.Replace(",", ") ", result.Length - 1, 1);
                    }
                }
            }

            return result.ToString();
        }
    }
}