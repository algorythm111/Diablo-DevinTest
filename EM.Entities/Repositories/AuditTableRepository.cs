using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Text;
using EM.BusinessLogic.Audits;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Audits;
using EM.Utilities.Extensions;
using LinqKit;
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
        public List<dynamic> GetDeveloperOperationsAuditTableLookups(int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false)
        {
            var auditTableLookups = GetDeveloperOptionsData("AH_OBJECT_SOURCE", pageSize, page, filters, string.IsNullOrEmpty(sortColumn) ? "tblparent" : sortColumn, sortDescending).ToList();
            return auditTableLookups;
        }

        public int GetDeveloperOperationsAuditTableLookupsCount(Dictionary<string, List<string>> filters = null)
        {
            var sql = new StringBuilder("select count(1) from AH_OBJECT_SOURCE");
            //filter
            if (filters != null && filters.Any())
            {
                sql.Append(" where ");
                sql.Append(BuildDeveloperOperationsFilters("AH_OBJECT_SOURCE", filters));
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
        public List<dynamic> GetDeveloperOperationsAuditTableRecords(string tableName, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false)
        {
            var auditTableLookups = GetDeveloperOptionsData($"{tableName}@ah1prod.dblink", pageSize, page, filters, string.IsNullOrEmpty(sortColumn) ? "transdate" : sortColumn, sortDescending).ToList();
            return auditTableLookups;
        }


        public List<dynamic> GetAuditTableRecords(int pageSize, int page, AuditParam auditParam, int companyId, string sortColumn = null,
            bool sortDescending = false)
        {
            var auditTableRecords = GetData(pageSize, page, auditParam, companyId, sortColumn, sortDescending).ToList();
            return auditTableRecords;
        }

        public List<dynamic> GetAuditTableRecords(int pageSize, int page, int nodeId, int companyId, Dictionary<string, List<string>> filters = null, string sortColumn = null,
            bool sortDescending = false)
        {
            var auditTableRecords = GetData(pageSize, page, nodeId, companyId, filters, sortColumn, sortDescending)?.ToList();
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

        public int GetDeveloperOperationsAuditTableRecordsCount(string tableName, Dictionary<string, List<string>> filters = null)
        {
            var sql = new StringBuilder($"select count(1) from {tableName}@ah1.dblink");

            //filter
            if (filters != null && filters.Any())
            {
                sql.Append(" where ");
                sql.Append(BuildDeveloperOperationsFilters($"{tableName}@ah1prod.dblink", filters));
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
        public dynamic GetDeveloperOperationsAuditTableDetail(int auditId)
        {
            var customfilter = new Dictionary<string, List<string>> {{"AUDID", new List<string> {auditId.ToString()}}};
            var detail = GetDeveloperOptionsData("AH_AUDIT@ah1prod.dblink", 1, 1, customfilter, "audid").FirstOrDefault();
            return detail;
        }
        #endregion audit table detail

        #region web site log
        public List<dynamic> GetDeveloperOperationsWebsiteLogRecords(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null,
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

        public int GetDeveloperOperationsWebsiteLogRecordsCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            var sql = new StringBuilder($"select count(1) from u_readonly.ems_web_site_log where companyid = {companyId}");
            //filter
            if (filters != null && filters.Any())
            {
                sql.Append(" where ");
                sql.Append(BuildDeveloperOperationsFilters("u_readonly.ems_web_site_log", filters));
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
            var sql = new StringBuilder();
            sql.AppendLine("select column_name, data_type");
            sql.AppendLine("  from (");
            sql.AppendLine("    select 'AUDID' column_name, 'NUMBER' data_type, -999 column_id from dual");
            sql.AppendLine("     union all");
            sql.AppendLine("    select 'TRANSTYPE' column_name, 'CHAR' data_type, -998 column_id from dual");
            sql.AppendLine("     union all");
            sql.AppendLine("    select 'TRANSDATE' column_name, 'DATETIME' data_type, -997 column_id from dual");
            sql.AppendLine("     union all");
            sql.AppendLine("    select 'AHUSERID' column_name, 'NUMBER' data_type, -996 column_id from dual");
            sql.AppendLine("     union all");
            sql.AppendLine("    select 'AHLOGINID' column_name, 'VARCHAR' data_type, -995 column_id from dual");
            sql.AppendLine("     union all");
            sql.AppendLine("    select 'AHROLEID' column_name, 'NUMBER' data_type, -994 column_id from dual");
            sql.AppendLine("     union all");
            sql.AppendLine("    select 'AHROLENAME' column_name, 'VARCHAR' data_type, -993 column_id from dual");
            sql.AppendLine("     union all");
            sql.AppendLine("    select 'AHCOMPANYID' column_name, 'NUMBER' data_type, -992 column_id from dual");
            sql.AppendLine("     union all");
            sql.AppendLine("    select 'AHCOMPANYNAME' column_name, 'VARCHAR' data_type, -991 column_id from dual");
            sql.AppendLine("     union all");
            sql.AppendLine("    select column_name, data_type, column_id from all_tab_cols@ah1.dblink where owner = 'AH1PROD' and table_name = :tableName and column_name not in ('AUDID', 'TRANSTYPE', 'TRANSDATE')");
            sql.AppendLine("     )  ");
            sql.AppendLine(" order by column_id");

            var p1 = new OracleParameter("tableName", tableName.ToUpper());
            var p = new object[] {p1};

            var columns = context.Database.DynamicAuditSqlQuery(sql.ToString(), p).ToList();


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
                    sql.Append(BuildDeveloperOperationsFilters(tableName, filters));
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

        private IEnumerable<dynamic> GetData(int pageSize, int page, AuditParam auditParam, int companyId, string sortColumn = null, bool sortDescending = false)
        {

            //var dbLink = _schemaPropertiesRepository.GetSchemaPropertyValueByName("AUDIT_TABLE_DB_LINK", "ah1.dblink");
            var dbLink = "ah1.dblink";


            var columns = GetColumns(auditParam.TableName);
            var colsWithAlias = columns
                .Where(a => !new[]
                {
                    "AUDID", "TRANSTYPE", "TRANSDATE", "AHUSERID", "AHLOGINID", "AHROLEID", "AHROLENAME", "AHCOMPANYID",
                    "AHCOMPANYNAME"
                }.ToList().Contains(a.COLUMN_NAME.ToString())).Select(a => $"a.{a.COLUMN_NAME}").ToList();

            var cols = string.Join(", ", colsWithAlias);

            Dictionary<string, string> dataTypes = null;

            columns.ForEach(col =>
            {
                if (auditParam.Filters != null && auditParam.Filters.ContainsKey(col.COLUMN_NAME.ToUpper()))
                {
                    if (dataTypes == null) dataTypes = new Dictionary<string, string>();
                    if (!dataTypes.ContainsKey(col.COLUMN_NAME.ToLower())) dataTypes.Add(col.COLUMN_NAME.ToLower(), col.DATA_TYPE.ToLower());
                }
            });

            var sql = new StringBuilder();
            var sortOrder = sortDescending ? "desc" : "asc";
            var sortColumnParameter = string.IsNullOrEmpty(sortColumn) ? "a.transtype" : $"a.{sortColumn}";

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
            sql.AppendLine($"           {cols}, row_number() over(order by {sortColumnParameter} {sortOrder}) rn ");
            sql.AppendLine($"      from {auditParam.TableName}@{dbLink} a, ah_audit@{dbLink} ah");
            if (auditParam.JoinInfoList != null && auditParam.JoinInfoList.Any())
            {
                auditParam.JoinInfoList.ForEach(join =>
                {
                    sql.AppendLine($"      , ( ");
                    if (string.IsNullOrEmpty(join.AuditTableName))
                    {
                        sql.AppendLine($"          select distinct {join.DefaultSelect} ");
                        sql.AppendLine($"            from {join.TableName} ");
                    }
                    else
                    {
                        sql.AppendLine($"          select distinct {join.DefaultSelect} ");
                        sql.AppendLine($"            from ( ");
                        sql.AppendLine($"                    select {join.DefaultSelect} from {join.TableName} ");
                        sql.AppendLine($"                     union all ");
                        sql.AppendLine($"                    select {join.DefaultSelect} from {join.AuditTableName}@{dbLink} ");
                        sql.AppendLine($"               ) ");
                        sql.AppendLine($"         ) {join.Alias} ");

                    }
                });
            }
            sql.AppendLine($"     where a.audid = ah.audid ");
            if (auditParam.JoinInfoList != null && auditParam.JoinInfoList.Any())
            {
                auditParam.JoinInfoList.ForEach(join =>
                {
                    sql.AppendLine($"       and {string.Join(" and ", join.Join)} ");
                });

            }


            //filter
            if (auditParam.Filters != null && auditParam.Filters.Any())
            {
                sql.AppendLine(BuildFilters(auditParam.Filters, dataTypes));
            }

            if (auditParam.IsCompnayfilter)
            {
                sql.AppendLine("and a.companyId = :companyId");
            }


            var from = pageSize * (page - 1);
            var to = from + pageSize;

            sql.AppendLine($" ) b where b.rn between {from + 1} and {to} order by b.rn");

            var p1 = new OracleParameter("companyId", companyId);
            var p = new object[] {p1};

            var data = context.Database.DynamicAuditSqlQuery(sql.ToString(), p);
            return data;

        }

        private IEnumerable<dynamic> GetData(int pageSize, int page, int nodeId, int companyId, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false)
        {
            //var dbLink = _schemaPropertiesRepository.GetSchemaPropertyValueByName("AUDIT_TABLE_DB_LINK", "ah1.dblink");
            var dbLink = "ah1.dblink";

            var nodeInfo = context.AH_AUDIT_TYPE_NODE.FirstOrDefault(a => a.NODEID == nodeId);
            if (nodeInfo == null) return null;

            var auditParam = new AuditParam
            {
                TableName = nodeInfo.TABLENAME,
                Filters = filters,
                IsCompnayfilter = !string.IsNullOrEmpty(nodeInfo.ISCOMPANYFILTER) &&
                                  nodeInfo.ISCOMPANYFILTER.Equals("Y"),
            };

            if (nodeInfo.AH_AUDIT_JOIN_INFO_LIST.Any())
            {
                nodeInfo.AH_AUDIT_JOIN_INFO_LIST.ToList().ForEach(join =>
                {
                    auditParam.JoinInfoList.Add(new AuditJoinInfo
                    {
                        Alias = join.ALIAS,
                        TableName = join.TABLENAME,
                        AuditTableName = join.AUDITTABLENAME,
                        DefaultSelect = join.DEFAULTSELECT,
                        Join = join.JOINSTRING
                    });
                });
            }

            var columns = GetColumns(auditParam.TableName);
            var colsWithAlias = columns
                .Where(a => !new[]
                {
                    "AUDID", "TRANSTYPE", "TRANSDATE", "AHUSERID", "AHLOGINID", "AHROLEID", "AHROLENAME", "AHCOMPANYID",
                    "AHCOMPANYNAME"
                }.ToList().Contains(a.COLUMN_NAME.ToString())).Select(a => $"a.{a.COLUMN_NAME.ToLower()}").ToList();

            var cols = string.Join(", ", colsWithAlias);

            Dictionary<string, string> dataTypes = null;

            columns.ForEach(col =>
            {
                if (auditParam.Filters != null && auditParam.Filters.ContainsKey(col.COLUMN_NAME.ToLower()))
                {
                    if (dataTypes == null) dataTypes = new Dictionary<string, string>();
                    if (!dataTypes.ContainsKey(col.COLUMN_NAME.ToLower())) dataTypes.Add(col.COLUMN_NAME.ToLower(), col.DATA_TYPE.ToLower());
                }
            });

            var sql = new StringBuilder();
            var sortOrder = sortDescending ? "desc" : "asc";
            var sortColumnParameter = string.IsNullOrEmpty(sortColumn) ? "a.transdate" : $"a.{sortColumn}";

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
            sql.AppendLine($"           {cols}, row_number() over(order by {sortColumnParameter} {sortOrder}) rn ");
            sql.AppendLine($"      from {auditParam.TableName}@{dbLink} a, ah_audit@{dbLink} ah");
            if (auditParam.JoinInfoList != null && auditParam.JoinInfoList.Any())
            {
                auditParam.JoinInfoList.ForEach(join =>
                {
                    sql.AppendLine($"      , ( ");
                    if (string.IsNullOrEmpty(join.AuditTableName))
                    {
                        sql.AppendLine($"          select distinct {join.DefaultSelect} ");
                        sql.AppendLine($"            from {join.TableName} ");
                    }
                    else
                    {
                        sql.AppendLine($"          select distinct {join.DefaultSelect} ");
                        sql.AppendLine($"            from ( ");
                        sql.AppendLine($"                    select {join.DefaultSelect} from {join.TableName} ");
                        sql.AppendLine($"                     union all ");
                        sql.AppendLine($"                    select {join.DefaultSelect} from {join.AuditTableName}@{dbLink} ");
                        sql.AppendLine($"               ) ");
                        sql.AppendLine($"         ) {join.Alias} ");

                    }
                });
            }
            sql.AppendLine($"     where a.audid = ah.audid ");
            if (auditParam.JoinInfoList != null && auditParam.JoinInfoList.Any())
            {
                auditParam.JoinInfoList.ForEach(join =>
                {
                    sql.AppendLine($"       and {string.Join(" and ", join.Join)} ");
                });

            }


            //filter
            if (auditParam.Filters != null && auditParam.Filters.Any())
            {
                sql.AppendLine(BuildFilters(auditParam.Filters, dataTypes));
            }

            if (auditParam.IsCompnayfilter)
            {
                sql.AppendLine("       and a.companyId = :companyId");
            }


            var from = pageSize * (page - 1);
            var to = from + pageSize;

            sql.AppendLine($" ) b where b.rn between {from + 1} and {to} order by b.rn");

            var p1 = new OracleParameter("companyId", companyId);
            var p = new object[] {p1};

            var data = context.Database.DynamicAuditSqlQuery(sql.ToString(), p);
            return data;
        }

        public List<AuditSection> GetAuditTypes()
        {
            var auditTypes = QueryAuditTypes() ?? new List<AuditSection>();
            return auditTypes;
        }

        public AuditSection GetAuditType(int? auditTypeId)
        {
            var auditType = QueryAuditTypes(auditTypeId).FirstOrDefault() ?? new AuditSection();
            return auditType;
        }

        private List<AuditSection> QueryAuditTypes(int? auditTypeId = null)
        {
            var predicate = PredicateBuilder.True<AH_AUDIT_TYPE>();
            predicate = predicate.And(a => a.ISVISIBLE == "Y");
            if (auditTypeId.HasValue) predicate = predicate.And(a => a.TYPEID == auditTypeId);

            var types = context.AH_AUDIT_TYPE.AsExpandable().Where(predicate).ToList();

            List<AuditSection> sectionList = new List<AuditSection>();
            types.ForEach(type =>
            {
                List<AuditNode> nodeList = new List<AuditNode>();
                nodeList.AddRange(context.AH_AUDIT_TYPE_NODE.Where(x => x.TYPEID == type.TYPEID).Select(node => new AuditNode
                {
                    Filters = node.FILTERS,
                    Name = node.NAME,
                    NodeId = node.NODEID,
                    ParentNodeId = node.PARENTNODEID,
                    TableName = node.TABLENAME,
                    TypeId = node.TYPEID
                }));
                sectionList.Add(new AuditSection
                {
                    Type = new AuditType
                    {
                        TypeName = type.TYPENAME,
                        TypeOrder = type.TYPEORDER,
                        TypeId = type.TYPEID
                    },
                    NodeList = nodeList
                });
            });
            return sectionList;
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

        private string BuildDeveloperOperationsFilters(string tableName, Dictionary<string, List<string>> filters)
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

                        if (filter.Key.Equals("companyId"))
                        {
                            result.Append($"{filter.Key} = :comapanyId");
                        }
                        else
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
                    result.Append("       and");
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