using System;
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


        public List<dynamic> GetAuditTableRecords(int pageSize, int page, int nodeId, int companyId, Dictionary<string, List<string>> filters = null, string sortColumn = null,
            bool sortDescending = false)
        {
            var auditTableRecords = GetData(pageSize, page, nodeId, companyId, filters, sortColumn, sortDescending)?.ToList();
            return auditTableRecords;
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

        public int GetAuditTableRecordsCount(int nodeId, int companyId, Dictionary<string, List<string>> filters = null)
        {
            //var dbLink = _schemaPropertiesRepository.GetSchemaPropertyValueByName("AUDIT_TABLE_DB_LINK", "ah1.dblink");
            var dbLink = "ah1.dblink";

            var nodeInfo = context.AH_AUDIT_TYPE_NODE.FirstOrDefault(a => a.NODEID == nodeId);
            if (nodeInfo == null) return 0;

            var auditParam = new AuditParam
            {
                TableName = nodeInfo.TABLENAME,
                AuditTableName = nodeInfo.AUDITTABLENAME,
                Filters = filters,
                IsCompnayfilter = !string.IsNullOrEmpty(nodeInfo.ISCOMPANYFILTER) &&
                                  nodeInfo.ISCOMPANYFILTER.Equals("Y"),
            };

            if (nodeInfo.AH_AUDIT_JOIN_INFO_LIST.Any())
            {
                auditParam.JoinInfoList = new List<AuditJoinInfo>();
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

            var columns = GetColumns(auditParam.AuditTableName);
            var colsWithAlias = columns
                .Where(a => !new[]
                {
                    "AUDID", "TRANSTYPE", "TRANSDATE", "AHUSERID", "AHLOGINID", "AHFIRSTNAME", "AHLASTNAME", "AHROLEID", "AHROLENAME", "AHCOMPANYID",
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

            sql.AppendLine($"  select count(1) count");
            sql.AppendLine($"    from (");
            sql.AppendLine($"      select a.*");
            sql.AppendLine($"        from ( ");
            sql.AppendLine($"          select ah.audid, ah.transtype, ah.transdate, ah.userid ahuserid,  ");
            sql.AppendLine($"                 case  ");
            sql.AppendLine($"                   when ah.userid is not null then ( ");
            sql.AppendLine($"                     select max(u.loginid)  ");
            sql.AppendLine($"                       from ( ");
            sql.AppendLine($"                            select userid, loginid from bs__ems_user  ");
            sql.AppendLine($"                             union all ");
            sql.AppendLine($"                            select userid, loginid from ah_user@{dbLink} ");
            sql.AppendLine($"                          ) u where u.userid = ah.userid)  ");
            sql.AppendLine($"                   else null  ");
            sql.AppendLine($"                 end ahloginid,");
            sql.AppendLine($"                 case");
            sql.AppendLine($"                   when ah.userid is not null then (");
            sql.AppendLine($"                     select max(ci.firstname)");
            sql.AppendLine($"                       from (");
            sql.AppendLine($"                             select contactinfoid, firstname from bs__ems_contact_info");
            sql.AppendLine($"                              union all");
            sql.AppendLine($"                             select contactinfoid, firstname from ah_contact_info@ah1.dblink ");
            sql.AppendLine($"                            ) ci, (");
            sql.AppendLine($"                             select userid, contactinfoid from bs__ems_user  ");
            sql.AppendLine($"                              union all ");
            sql.AppendLine($"                             select userid, contactinfoid from ah_user@ah1.dblink ");
            sql.AppendLine($"                            ) u where ci.contactinfoid = u.contactinfoid and u.userid = ah.userid)");
            sql.AppendLine($"                   else null");
            sql.AppendLine($"                 end ahfirstname,");
            sql.AppendLine($"                 case");
            sql.AppendLine($"                   when ah.userid is not null then (");
            sql.AppendLine($"                     select max(ci.lastname)");
            sql.AppendLine($"                       from (");
            sql.AppendLine($"                             select contactinfoid, lastname from bs__ems_contact_info");
            sql.AppendLine($"                              union all");
            sql.AppendLine($"                             select contactinfoid, lastname from ah_contact_info@ah1.dblink ");
            sql.AppendLine($"                            ) ci, (");
            sql.AppendLine($"                             select userid, contactinfoid from bs__ems_user  ");
            sql.AppendLine($"                              union all ");
            sql.AppendLine($"                             select userid, contactinfoid from ah_user@ah1.dblink ");
            sql.AppendLine($"                            ) u where ci.contactinfoid = u.contactinfoid and u.userid = ah.userid)");
            sql.AppendLine($"                   else null");
            sql.AppendLine($"                 end ahlastname,");
            sql.AppendLine($"                 ah.roleid ahroleid,  ");
            sql.AppendLine($"                 case  ");
            sql.AppendLine($"                   when ah.roleid is not null then ( ");
            sql.AppendLine($"                     select max(r.rolename)  ");
            sql.AppendLine($"                       from ( ");
            sql.AppendLine($"                            select roleid, rolename from bs__ems_role  ");
            sql.AppendLine($"                             union all  ");
            sql.AppendLine($"                            select roleid, rolename from ah_role@{dbLink} ");
            sql.AppendLine($"                          ) r where r.roleid = ah.roleid)  ");
            sql.AppendLine($"                   else null  ");
            sql.AppendLine($"                 end ahrolename, ah.companyid ahcompanyid,  ");
            sql.AppendLine($"                 case  ");
            sql.AppendLine($"                   when ah.companyid is not null then ( ");
            sql.AppendLine($"                     select max(c.companyname)  ");
            sql.AppendLine($"                       from ( ");
            sql.AppendLine($"                            select companyid, companyname from bs__ems_company ");
            sql.AppendLine($"                             union all ");
            sql.AppendLine($"                            select companyid, companyname from ah_company@{dbLink} ");
            sql.AppendLine($"                          ) c where c.companyid = ah.companyid)  ");
            sql.AppendLine($"                   else null  ");
            sql.AppendLine($"                 end ahcompanyname, ");
            sql.AppendLine($"                 {cols}");
            sql.AppendLine($"            from {auditParam.AuditTableName}@{dbLink} a, ah_audit@{dbLink} ah");
            if (auditParam.JoinInfoList != null && auditParam.JoinInfoList.Any())
            {
                auditParam.JoinInfoList.ForEach(join =>
                {
                    sql.AppendLine($"             , (");
                    if (string.IsNullOrEmpty(join.AuditTableName))
                    {
                        sql.AppendLine($"                select distinct {join.DefaultSelect} ");
                        sql.AppendLine($"                  from {join.TableName} ");
                    }
                    else
                    {
                        sql.AppendLine($"                select distinct {join.DefaultSelect} ");
                        sql.AppendLine($"                  from ( ");
                        sql.AppendLine($"                          select {join.DefaultSelect} from {join.TableName} ");
                        sql.AppendLine($"                           union all ");
                        sql.AppendLine($"                          select {join.DefaultSelect} from {join.AuditTableName}@{dbLink} ");
                        sql.AppendLine($"                     ) ");
                        sql.AppendLine($"               ) {join.Alias} ");

                    }
                });
            }
            sql.AppendLine($"           where a.audid = ah.audid ");
            int countCompanyIds = 0;
            if (auditParam.JoinInfoList != null && auditParam.JoinInfoList.Any())
            {
                auditParam.JoinInfoList.ForEach(join =>
                {
                    sql.AppendLine($"             and {string.Join(" and ", join.Join)} ");
                    if (join.Join.IndexOf(":companyId") > 0)
                    {
                        countCompanyIds++;
                    }
                });

            }

            if (auditParam.IsCompnayfilter)
            {
                sql.AppendLine("             and a.companyId = :companyId");
                countCompanyIds++;
            }

            sql.AppendLine($"           ) a");

            // Filters
            List<object> p = new List<object>();
            for (int i = 0; i < countCompanyIds; i++)
            {
                p.Add(new OracleParameter("companyId", companyId));
            }

            if (auditParam.Filters != null && auditParam.Filters.Any() && dataTypes != null)
            {
                sql.Append(BuildFilters(auditParam.Filters, dataTypes, out List<object> parms));
                parms.ForEach(x => p.Add(x));
            }
            sql.AppendLine($"       ) a");

            Log.Info($"getauditrecordcount-start");
            Log.Info(string.Join(" - ", p.Select(a => $"{((OracleParameter)a).ParameterName} - {((OracleParameter)a).Value}")));
            var list = SplitIntoChunks(sql.ToString(), 3000);
            list.ForEach(Log.Info);
            Log.Info($"getauditrecordcount-end");

            var data = context.Database.DynamicAuditSqlQuery(sql.ToString(), p.ToArray()).FirstOrDefault();
            return data == null ? 0 : (int)data.COUNT;
        }

        public List<AuditTabCount> GetOpenTabCount(int nodeId, int companyId, Dictionary<string, List<string>> filters = null)
        {
            var nodeInfo = context.AH_AUDIT_TYPE_NODE.FirstOrDefault(a => a.NODEID == nodeId);
            var defaultFilters = new string[] {"ahloginid", "ahfirstname", "ahlastname", "transdate"};
            if (nodeInfo == null) return new List<AuditTabCount>();

            var sql = new StringBuilder();

            sql.AppendLine($"  with cte(nodeid, parentnodeid, name, tablename, audittablename, filters, typeid, rank) as (");
            sql.AppendLine($"       select n.nodeid, n.parentnodeid, n.name, n.tablename, n.audittablename, n.filters, n.typeid, 1 rank");
            sql.AppendLine($"         from ah_audit_type_node n");
            sql.AppendLine($"        where nodeid = :nodeId and typeid = :typeId");
            sql.AppendLine($"        union all");
            sql.AppendLine($"       select n.nodeid, n.parentnodeid, n.name, n.tablename, n.audittablename, n.filters, n.typeid, t.rank + 1 rank");
            sql.AppendLine($"         from cte t, ah_audit_type_node n");
            sql.AppendLine($"        where t.nodeid = n.parentnodeid");
            sql.AppendLine($"        and t.typeid = n.typeid");
            sql.AppendLine($"     )");
            sql.AppendLine($"select t.nodeid, t.parentnodeid, t.name, t.tablename, t.audittablename, t.filters, t.typeid, t.rank");
            sql.AppendLine($"  from cte t");
            sql.AppendLine($" order by t.nodeid, t.rank");


            var p1 = new OracleParameter("nodeId", nodeId);
            var p2 = new OracleParameter("typeId", nodeInfo.TYPEID);
            var p = new object[] { p1, p2 };

            Log.Info($"getnodeinfo-start");
            Log.Info(string.Join(" - ", p.Select(a => $"{((OracleParameter)a).ParameterName} - {((OracleParameter)a).Value}")));
            var list = SplitIntoChunks(sql.ToString(), 3000);
            list.ForEach(Log.Info);
            Log.Info($"getnodeinfo-end");

            var data = context.Database.DynamicSqlQuery(sql.ToString(), p).ToList();
            var nodes = data.Select(a => new AuditTabCount
            {
                NodeId = Convert.ToInt16(a.NODEID),
                Count = GetAuditTableRecordsCount(Convert.ToInt16(a.NODEID), companyId, filters?.Where(b => a.FILTERS.Contains(b.Key) || defaultFilters.Contains(b.Key)).ToDictionary(pair => pair.Key, pair => pair.Value)),
                Name = a.NAME,
                TableName = a.TABLENAME,
                AuditTableName = a.AUDITTABLENAME
            }).Where(a => a.Count > 0).ToList();

            return nodes;
        }

        #endregion audit tables

        #region audit table detail
        public dynamic GetDeveloperOperationsAuditTableDetail(int auditId)
        {
            var customfilter = new Dictionary<string, List<string>> { { "AUDID", new List<string> { auditId.ToString() } } };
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
                .Select(a => new { Id = (int)a.COMPANYID, Value = a.COMPANYNAME }).OrderBy(a => a.Value)
                .ToDictionary(a => a.Id, a => a.Value);
            return result;
        }


        public List<dynamic> GetColumns(string auditTableName)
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
            sql.AppendLine("    select 'AHFIRSTNAME' column_name, 'VARCHAR' data_type, -994 column_id from dual");
            sql.AppendLine("     union all");
            sql.AppendLine("    select 'AHLASTNAME' column_name, 'VARCHAR' data_type, -993 column_id from dual");
            sql.AppendLine("     union all");
            sql.AppendLine("    select 'AHROLEID' column_name, 'NUMBER' data_type, -992 column_id from dual");
            sql.AppendLine("     union all");
            sql.AppendLine("    select 'AHROLENAME' column_name, 'VARCHAR' data_type, -991 column_id from dual");
            sql.AppendLine("     union all");
            sql.AppendLine("    select 'AHCOMPANYID' column_name, 'NUMBER' data_type, -990 column_id from dual");
            sql.AppendLine("     union all");
            sql.AppendLine("    select 'AHCOMPANYNAME' column_name, 'VARCHAR' data_type, -989 column_id from dual");
            sql.AppendLine("     union all");
            sql.AppendLine("    select column_name, data_type, column_id from all_tab_cols@ah1.dblink where (owner = 'AH1PROD' OR owner = 'AH1') and table_name = :auditTableName and column_name not in ('AUDID', 'TRANSTYPE', 'TRANSDATE', 'PASSWORD')");
            sql.AppendLine("     )  ");
            sql.AppendLine(" order by column_id");

            var p1 = new OracleParameter("auditTableName", auditTableName.ToUpper());
            var p = new object[] { p1 };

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

        private IEnumerable<dynamic> GetData(int pageSize, int page, int nodeId, int companyId, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false)
        {
            //var dbLink = _schemaPropertiesRepository.GetSchemaPropertyValueByName("AUDIT_TABLE_DB_LINK", "ah1.dblink");
            var dbLink = "ah1.dblink";

            var nodeInfo = context.AH_AUDIT_TYPE_NODE.FirstOrDefault(a => a.NODEID == nodeId);
            if (nodeInfo == null) return null;

            var auditParam = new AuditParam
            {
                TableName = nodeInfo.TABLENAME,
                AuditTableName = nodeInfo.AUDITTABLENAME,
                Filters = filters,
                IsCompnayfilter = !string.IsNullOrEmpty(nodeInfo.ISCOMPANYFILTER) &&
                                  nodeInfo.ISCOMPANYFILTER.Equals("Y"),
            };

            if (nodeInfo.AH_AUDIT_JOIN_INFO_LIST.Any())
            {
                auditParam.JoinInfoList = new List<AuditJoinInfo>();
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

            var columns = GetColumns(auditParam.AuditTableName);
            var colsWithAlias = columns
                .Where(a => !new[]
                {
                    "AUDID", "TRANSTYPE", "TRANSDATE", "AHUSERID", "AHLOGINID", "AHFIRSTNAME", "AHLASTNAME", "AHROLEID", "AHROLENAME", "AHCOMPANYID",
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

            sql.AppendLine($"  select a.*");
            sql.AppendLine($"    from (");
            sql.AppendLine($"      select a.*, row_number() over(order by {sortColumnParameter} {sortOrder}) row_number");
            sql.AppendLine($"        from ( ");
            sql.AppendLine($"          select ah.audid, ah.transtype, ah.transdate, ah.userid ahuserid,  ");
            sql.AppendLine($"                 case  ");
            sql.AppendLine($"                   when ah.userid is not null then ( ");
            sql.AppendLine($"                     select max(u.loginid)  ");
            sql.AppendLine($"                       from ( ");
            sql.AppendLine($"                            select userid, loginid from bs__ems_user  ");
            sql.AppendLine($"                             union all ");
            sql.AppendLine($"                            select userid, loginid from ah_user@{dbLink} ");
            sql.AppendLine($"                          ) u where u.userid = ah.userid)  ");
            sql.AppendLine($"                   else null  ");
            sql.AppendLine($"                 end ahloginid,");
            sql.AppendLine($"                 case");
            sql.AppendLine($"                   when ah.userid is not null then (");
            sql.AppendLine($"                     select max(ci.firstname)");
            sql.AppendLine($"                       from (");
            sql.AppendLine($"                             select contactinfoid, firstname from bs__ems_contact_info");
            sql.AppendLine($"                              union all");
            sql.AppendLine($"                             select contactinfoid, firstname from ah_contact_info@ah1.dblink ");
            sql.AppendLine($"                            ) ci, (");
            sql.AppendLine($"                             select userid, contactinfoid from bs__ems_user  ");
            sql.AppendLine($"                              union all ");
            sql.AppendLine($"                             select userid, contactinfoid from ah_user@ah1.dblink ");
            sql.AppendLine($"                            ) u where ci.contactinfoid = u.contactinfoid and u.userid = ah.userid)");
            sql.AppendLine($"                   else null");
            sql.AppendLine($"                 end ahfirstname,");
            sql.AppendLine($"                 case");
            sql.AppendLine($"                   when ah.userid is not null then (");
            sql.AppendLine($"                     select max(ci.lastname)");
            sql.AppendLine($"                       from (");
            sql.AppendLine($"                             select contactinfoid, lastname from bs__ems_contact_info");
            sql.AppendLine($"                              union all");
            sql.AppendLine($"                             select contactinfoid, lastname from ah_contact_info@ah1.dblink ");
            sql.AppendLine($"                            ) ci, (");
            sql.AppendLine($"                             select userid, contactinfoid from bs__ems_user  ");
            sql.AppendLine($"                              union all ");
            sql.AppendLine($"                             select userid, contactinfoid from ah_user@ah1.dblink ");
            sql.AppendLine($"                            ) u where ci.contactinfoid = u.contactinfoid and u.userid = ah.userid)");
            sql.AppendLine($"                   else null");
            sql.AppendLine($"                 end ahlastname,");
            sql.AppendLine($"                 ah.roleid ahroleid,  ");
            sql.AppendLine($"                 case  ");
            sql.AppendLine($"                   when ah.roleid is not null then ( ");
            sql.AppendLine($"                     select max(r.rolename)  ");
            sql.AppendLine($"                       from ( ");
            sql.AppendLine($"                            select roleid, rolename from bs__ems_role  ");
            sql.AppendLine($"                             union all  ");
            sql.AppendLine($"                            select roleid, rolename from ah_role@{dbLink} ");
            sql.AppendLine($"                          ) r where r.roleid = ah.roleid)  ");
            sql.AppendLine($"                   else null  ");
            sql.AppendLine($"                 end ahrolename, ah.companyid ahcompanyid,  ");
            sql.AppendLine($"                 case  ");
            sql.AppendLine($"                   when ah.companyid is not null then ( ");
            sql.AppendLine($"                     select max(c.companyname)  ");
            sql.AppendLine($"                       from ( ");
            sql.AppendLine($"                            select companyid, companyname from bs__ems_company ");
            sql.AppendLine($"                             union all ");
            sql.AppendLine($"                            select companyid, companyname from ah_company@{dbLink} ");
            sql.AppendLine($"                          ) c where c.companyid = ah.companyid)  ");
            sql.AppendLine($"                   else null  ");
            sql.AppendLine($"                 end ahcompanyname, ");
            sql.AppendLine($"                 {cols}");
            sql.AppendLine($"            from {auditParam.AuditTableName}@{dbLink} a, ah_audit@{dbLink} ah");
            if (auditParam.JoinInfoList != null && auditParam.JoinInfoList.Any())
            {
                auditParam.JoinInfoList.ForEach(join =>
                {
                    sql.AppendLine($"             , (");
                    if (string.IsNullOrEmpty(join.AuditTableName))
                    {
                        sql.AppendLine($"                select distinct {join.DefaultSelect} ");
                        sql.AppendLine($"                  from {join.TableName} ");
                    }
                    else
                    {
                        sql.AppendLine($"                select distinct {join.DefaultSelect} ");
                        sql.AppendLine($"                  from ( ");
                        sql.AppendLine($"                          select {join.DefaultSelect} from {join.TableName} ");
                        sql.AppendLine($"                           union all ");
                        sql.AppendLine($"                          select {join.DefaultSelect} from {join.AuditTableName}@{dbLink} ");
                        sql.AppendLine($"                     ) ");
                        sql.AppendLine($"               ) {join.Alias} ");

                    }
                });
            }
            sql.AppendLine($"           where a.audid = ah.audid ");
            int countCompanyIds = 0;
            if (auditParam.JoinInfoList != null && auditParam.JoinInfoList.Any())
            {
                auditParam.JoinInfoList.ForEach(join =>
                {
                    sql.AppendLine($"             and {string.Join(" and ", join.Join)} ");
                    if (join.Join.IndexOf(":companyId") > 0)
                    {
                        countCompanyIds++;
                    }
                });

            }

            if (auditParam.IsCompnayfilter)
            {
                sql.AppendLine("             and a.companyId = :companyId");
                countCompanyIds++;
            }

            var from = pageSize * (page - 1);
            var to = from + pageSize;

            sql.AppendLine($"           ) a");

            // Filters
            List<object> p = new List<object>();
            for (int i = 0; i < countCompanyIds; i++)
            {
                p.Add(new OracleParameter("companyId", companyId));
            }

            if (auditParam.Filters != null && auditParam.Filters.Any())
            {
                sql.Append(BuildFilters(auditParam.Filters, dataTypes, out List<object> parms));
                parms.ForEach(x => p.Add(x));
            }

            sql.AppendLine($"       ) a");
            sql.AppendLine($"   where a.row_number between {from + 1} and {to}");
            sql.AppendLine($"    order by a.row_number");

            Log.Info($"getdata-start");
            Log.Info(string.Join(" - ", p.Select(a => $"{((OracleParameter)a).ParameterName} - {((OracleParameter)a).Value}")));
            var list = SplitIntoChunks(sql.ToString(), 3000);
            list.ForEach(Log.Info);
            Log.Info($"getdata-end");

            var data = context.Database.DynamicAuditSqlQuery(sql.ToString(), p.ToArray());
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

        public List<dynamic> GetCurrentRecord(int nodeId, int companyId, Dictionary<string, string> filters)
        {
            var entity = context.AH_AUDIT_TYPE_NODE.FirstOrDefault(x => x.NODEID == nodeId);
            var tableName = "";
            bool isCompanyFilter;
            string[] keys;
            List<string> keysValidate = new List<string>();

            if (entity != null)
            {
                tableName = entity.TABLENAME;
                keys = entity.KEYS.Replace(" ", "").ToLower().Split(',');
                isCompanyFilter = entity.ISCOMPANYFILTER.ToUpper() == "Y";
            }
            else
            {
                return new List<dynamic>();
            }

            var sql = new StringBuilder($"select * from {tableName}");
            var parameters = new List<OracleParameter>();

            if (filters != null && filters.Any())
            {
                OracleParameter parm;
                var result = new StringBuilder();
                sql.Append(" where ");
                foreach (var filter in filters)
                {
                    if (filter.Value != null && filter.Value.Any() && keys.Contains(filter.Key.ToLower()))
                    {
                        var filterValue = filter.Value;
                        result.Append(result.Length == 0
                            ? $" {filter.Key} = :{filter.Key}"
                            : $" and {filter.Key} = :{filter.Key}");
                        keysValidate.Add(filter.Key.ToLower());

                        if (filter.Key.ToUpper().Contains("DATE"))
                        {
                            parm = new OracleParameter(filter.Key, OracleDbType.Date);
                            parm.Value = filterValue.ToDateTime();
                            parameters.Add(parm);
                        }
                        else if (int.TryParse(filter.Value, out int intCheck))
                        {
                            parm = new OracleParameter(filter.Key, OracleDbType.Int32);
                            parm.Value = intCheck;
                            parameters.Add(parm);
                        }
                        else if (decimal.TryParse(filter.Value, out decimal decCheck))
                        {
                            parm = new OracleParameter(filter.Key, OracleDbType.Decimal);
                            parm.Value = decCheck;
                            parameters.Add(parm);
                        }
                        else
                        {
                            parm = new OracleParameter(filter.Key, OracleDbType.Varchar2);
                            parm.Value = filterValue;
                            parameters.Add(parm);
                        }
                    }
                }

                if (isCompanyFilter)
                {
                    result.Append(result.Length == 0
                        ? $" companyId = :companyId"
                        : $" and companyId = :companyId");
                    parm = new OracleParameter("companyId", OracleDbType.Int32);
                    parm.Value = companyId;
                    parameters.Add(parm);
                }

                sql.Append(result);
            }

            // Validates that all required keys are given 
            foreach (var key in keys)
            {
                if (!keysValidate.Contains(key))
                {
                    return new List<dynamic>();
                }
            }

            // Current record should only be one
            var records = context.Database.DynamicSqlQuery(sql.ToString(), parameters.ToArray()).ToList();
            if (records.Count > 1)
            {
                records = records.GetRange(0, 1);
            }

            // Need to remove any passoword data
            foreach (var record in records)
            {
                foreach (var keyVal in record)
                {
                    if (keyVal.Key.Equals("PASSWORD"))
                    {
                        ((IDictionary<String, Object>)record)[keyVal.Key] = "";
                    }
                }
            }

            return records;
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
                    AuditTableName = node.AUDITTABLENAME,
                    TypeId = node.TYPEID,
                    Keys = node.KEYS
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

        private List<string> SplitIntoChunks(string text, int chunkSize)
        {
            List<string> chunks = new List<string>();
            int offset = 0;
            while (offset < text.Length)
            {
                int size = Math.Min(chunkSize, text.Length - offset);
                chunks.Add(text.Substring(offset, size));
                offset += size;
            }
            return chunks;
        }

        private string BuildFilters(Dictionary<string, List<string>> filters, Dictionary<string, string> dataTypes, out List<object> parms)
        {
            var result = new StringBuilder();
            parms = new List<object>();
            foreach (var filter in filters)
            {
                if (filter.Value != null && filter.Value.Any())
                {
                    result.Append(result.Length == 0 ? "       where " : "         and ");
                    if (filter.Value.Count == 1)
                    {
                        filter.Value[0] = TranslateFilterValue(filter);
                        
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
                                result.Append($"lower({filter.Key}) like lower('%' || :{filter.Key} || '%')");
                                parms.Add(new OracleParameter(filter.Key, filter.Value[0]));
                                break;
                            case "date":
                                result.Append($"{filter.Key} = to_date(:{filter.Key}, 'MM/dd/yyyy')");
                                parms.Add(new OracleParameter(filter.Key, filter.Value[0]));
                                break;
                            case "datetime":
                                var format = new[] { "am", "pm" }.Any(a => filter.Value[0].ToLower().IndexOf(a, StringComparison.Ordinal) >= 0) ? "MM/dd/yyyy, hh:mi:ss pm" : "MM/dd/yyyy, hh24:mi:ss";
                                result.Append($"{filter.Key} = to_date(:{filter.Key}, '{format}')");
                                parms.Add(new OracleParameter(filter.Key, filter.Value[0]));
                                break;
                            case "number":
                                result.Append($"{filter.Key} = :{filter.Key}");
                                if (int.TryParse(filter.Value[0], out int intCheck))
                                {
                                    parms.Add(new OracleParameter
                                    {
                                        ParameterName = filter.Key,
                                        OracleDbType = OracleDbType.Int32,
                                        Value = intCheck
                                    });
                                }
                                else if (decimal.TryParse(filter.Value[0], out decimal decCheck))
                                {
                                    parms.Add(new OracleParameter
                                    {
                                        ParameterName = filter.Key,
                                        OracleDbType = OracleDbType.Decimal,
                                        Value = decCheck
                                    });
                                }
                                break;
                            default:
                                result.Append($"{filter.Key} = :{filter.Key}");
                                parms.Add(new OracleParameter(filter.Key, filter.Value[0]));
                                break;

                        }

                        result.AppendLine();
                    }
                    else
                    {

                        if (new[] { "date", "datetime" }.Contains(dataTypes[filter.Key].ToLower()))
                        {
                            var arr = new[] { "am", "pm" };
                            if (string.IsNullOrEmpty(filter.Value[0]) && !string.IsNullOrEmpty(filter.Value[1]))
                            {
                                var format = arr.Any(a => filter.Value[1].ToLower().IndexOf(a, StringComparison.Ordinal) >= 0) ? "MM/dd/yyyy, hh:mi:ss pm" : "MM/dd/yyyy, hh24:mi:ss";
                                result.Append(dataTypes[filter.Key].Equals("date") ? $"{filter.Key} <= to_date(:{filter.Key}, 'MM/dd/yyyy')" : $"{filter.Key} <= to_date(:{filter.Key}, '{format}')");
                                parms.Add(new OracleParameter(filter.Key, filter.Value[1]));
                            }
                            else if (!string.IsNullOrEmpty(filter.Value[0]) && string.IsNullOrEmpty(filter.Value[1]))
                            {
                                var format = arr.Any(a => filter.Value[0].ToLower().IndexOf(a, StringComparison.Ordinal) >= 0) ? "MM/dd/yyyy, hh:mi:ss pm" : "MM/dd/yyyy, hh24:mi:ss";
                                result.Append(dataTypes[filter.Key].Equals("date") ? $"{filter.Key} >= to_date(:{filter.Key}, 'MM/dd/yyyy')" : $"{filter.Key} >= to_date({filter.Key}, '{format}')");
                                parms.Add(new OracleParameter(filter.Key, filter.Value[0]));
                            }
                            else
                            {
                                var format0 = arr.Any(a => filter.Value[0].ToLower().IndexOf(a, StringComparison.Ordinal) >= 0) ? "MM/dd/yyyy, hh:mi:ss pm" : "MM/dd/yyyy, hh24:mi:ss";
                                var format1 = arr.Any(a => filter.Value[1].ToLower().IndexOf(a, StringComparison.Ordinal) >= 0) ? "MM/dd/yyyy, hh:mi:ss pm" : "MM/dd/yyyy, hh24:mi:ss";
                                result.Append(dataTypes[filter.Key].Equals("date") ? $"{filter.Key} between to_date(:{filter.Key + "0"}, 'MM/dd/yyyy') and to_date(:{filter.Key + "1"}, 'MM/dd/yyyy')" : $"{filter.Key} between to_date(:{filter.Key + "0"}, '{format0}') and to_date(:{filter.Key + "1"}, '{format1}')");
                                parms.Add(new OracleParameter(filter.Key + "0", filter.Value[0]));
                                parms.Add(new OracleParameter(filter.Key + "1", filter.Value[1]));
                            }
                        }
                        else
                        {
                            /* CURRENTLY NOT SUPPORTED BY UI 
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
                                        result.Append($"to_date('{a}', 'MM/dd/yyyy'),");
                                        break;
                                    case "datetime":
                                        var format = new[] { "am", "pm" }.Any(b => filter.Value[1].ToLower().IndexOf(b, StringComparison.Ordinal) >= 0) ? "MM/dd/yyyy, hh:mi:ss pm" : "MM/dd/yyyy, hh24:mi:ss";
                                        result.Append($"to_date('{a}', '{format}'),");
                                        break;
                                    default:
                                        result.Append($"{a},");
                                        break;

                                }
                            });
                            result = result.Replace(",", ") ", result.Length - 1, 1); */
                        }
                        result.AppendLine();
                    }
                }
            }

            return result.ToString();
        }

        private string TranslateFilterValue(KeyValuePair<string, List<string>> filter)
        {
            if (string.Equals(filter.Key, "transtype", StringComparison.OrdinalIgnoreCase))
            {
                if ("DELETE".IndexOf(filter.Value[0], StringComparison.InvariantCultureIgnoreCase) != -1)
                {
                    filter.Value[0] = "D";
                }
                else if ("UPDATE".IndexOf(filter.Value[0], StringComparison.InvariantCultureIgnoreCase) != -1)
                {
                    filter.Value[0] = "U";
                }
                else if ("INSERT".IndexOf(filter.Value[0], StringComparison.InvariantCultureIgnoreCase) != -1)
                {
                    filter.Value[0] = "I";
                }
            }

            return filter.Value[0];
        }
    }
}