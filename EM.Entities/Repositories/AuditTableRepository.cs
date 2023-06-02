using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Certent.EM.Logging;
using EM.BusinessLogic.Audits;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Audits;
using EM.Utilities.Extensions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class AuditTableRepository : SessionInfoRepository, IAuditTableRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<AuditTableRepository>();

        public AuditTableRepository(IOracleContext databaseContext) : base(databaseContext)
        {
        }

        #region audit table lookups
        [Transaction]
        public List<dynamic> GetDeveloperOperationsAuditTableLookups(int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false)
        {
            var auditTableLookups = GetDeveloperOptionsData("AH_OBJECT_SOURCE", pageSize, page, filters, string.IsNullOrEmpty(sortColumn) ? "tblparent" : sortColumn, sortDescending).ToList();
            return auditTableLookups;
        }

        [Transaction]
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
        [Transaction]
        public List<dynamic> GetDeveloperOperationsAuditTableRecords(string tableName, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false)
        {
            tableName = SanitizeTableName(tableName);
            tableName = $"{tableName}@ah1prod.dblink";
            sortColumn = string.IsNullOrEmpty(sortColumn) ? "transdate" : SanitizeColumnName(sortColumn);
            var auditTableLookups = GetDeveloperOptionsData(tableName, pageSize, page, filters, sortColumn, sortDescending).ToList();
            return auditTableLookups;
        }

        [Transaction]
        public List<dynamic> GetAuditTableRecords(int pageSize, int page, int rootNodeId, int nodeId, int companyId, Dictionary<string, List<string>> filters = null, string sortColumn = null,
            bool sortDescending = false)
        {
            var auditTableRecords = GetData(pageSize, page, rootNodeId, nodeId, companyId, filters, sortColumn, sortDescending)?.ToList();
            return auditTableRecords;
        }

        [Transaction]
        public int GetDeveloperOperationsAuditTableRecordsCount(string tableName, Dictionary<string, List<string>> filters = null)
        {
            int count;

            using (var con = new OracleConnection(context.Database.Connection.ConnectionString))
            {
                tableName = SanitizeTableName(tableName);
                tableName = $"{tableName}@ah1prod.dblink";
                var sql = new StringBuilder($"select count(1) from {tableName}");

                //filter
                var parameters = new List<OracleParameter>();
                if (filters != null && filters.Any())
                {
                    sql.Append(" where ");
                    sql.Append(BuildDeveloperOperationsFilters(tableName, filters, parameters));
                }

                using (var command = new OracleCommand(sql.ToString(), con))
                {
                    command.Parameters.AddRange(parameters.ToArray());

                    con.Open();
                    count = Convert.ToInt32(command.ExecuteScalar());
                    con.Close();
                }

            }
            return count;
        }

        [Transaction]
        public int GetAuditTableRecordsCount(int rootNodeId, int nodeId, int companyId, Dictionary<string, List<string>> filters = null)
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
                        Join = join.JOINSTRING,
                        OverrideAuditJoin = join.OVERRIDEAUDITJOIN
                    });
                });
            }

            var columns = GetColumns(auditParam.AuditTableName);

            var buildFilters = filters == null
                ? null
                : columns.ToList().Where(a => filters.ContainsKey(a.COLUMN_NAME.ToLower()))
                    .Select(a => new
                    {
                        Key = (string) a.COLUMN_NAME.ToLower(), Value = (List<string>) filters[a.COLUMN_NAME.ToLower()]
                    }).ToDictionary(pair => pair.Key, pair => pair.Value);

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
                if (buildFilters != null && buildFilters.ContainsKey(col.COLUMN_NAME.ToLower()))
                {
                    if (dataTypes == null) dataTypes = new Dictionary<string, string>();
                    if (!dataTypes.ContainsKey(col.COLUMN_NAME.ToLower())) dataTypes.Add(col.COLUMN_NAME.ToLower(), col.DATA_TYPE.ToLower());
                }
            });

            List<object> p = new List<object>();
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
            var sqlJoin = new StringBuilder();
            if (auditParam.JoinInfoList != null && auditParam.JoinInfoList.Any() && (rootNodeId == nodeId || rootNodeId != nodeId && (filters == null  || filters.Count == 0)))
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
                        string auditJoin = ReplaceLinkString(join.OverrideAuditJoin, join.TableName, join.AuditTableName, join.DefaultSelect, dbLink);

                        sql.AppendLine($"                select distinct {join.DefaultSelect} ");
                        sql.AppendLine($"                  from ( ");
                        sql.AppendLine(auditJoin);
                        sql.AppendLine($"                     ) ");
                        sql.AppendLine($"               ) {join.Alias} ");

                    }
                });
            }
            else
            {
                if (filters != null && filters.Any())
                {
                    var parentNode = nodeInfo.PARENTNODE;
                    var currentNode = nodeInfo;
                    var defaultFilters = new[] {"ahloginid", "ahfirstname", "ahlastname", "transdate"};

                    if (rootNodeId != nodeId && parentNode != null)
                    {
                        var firstPass = true;
                        do
                        {
                            var sqlWhere = new StringBuilder();
                            var sqlInlineColumns = new List<string>();
                            //var sqlInlineColumns = new StringBuilder();
                            var parentColumns = GetColumns(parentNode.AUDITTABLENAME);
                            filters.Where(a=>!defaultFilters.Any(b=>a.Key.Equals(b))).ToList().ForEach(a =>
                            {
                                if (parentColumns.Any(b => b.COLUMN_NAME.ToLower().Equals(a.Key)))
                                {
                                    var parentColumn =
                                        parentColumns.FirstOrDefault(b => b.COLUMN_NAME.ToLower().Equals(a.Key));
                                    var filterDictionary = new Dictionary<string, List<string>>();
                                    var dataTypeDictionary = new Dictionary<string, string>();
                                    if (parentColumn != null)
                                    {
                                        filterDictionary.Add(a.Key, a.Value);
                                        dataTypeDictionary.Add(a.Key, parentColumn.DATA_TYPE.ToLower());
                                        var filterString = BuildFilters(filterDictionary, dataTypeDictionary,
                                            out List<object> parms, false, parentNode.TABLENAME);
                                        p.AddRange(parms);
                                        if(!sqlInlineColumns.Contains(parentColumn.COLUMN_NAME.ToLower())) sqlInlineColumns.Add(parentColumn.COLUMN_NAME.ToLower());
                                        sqlWhere.AppendLine($"    {filterString}");
                                    }
                                }
                            });

                            var foundJoinColumn = false;
                            var arrJoin = currentNode.PARENTJOIN.Split(new[] { ",", ", " },
                                StringSplitOptions.RemoveEmptyEntries);
                            arrJoin.ToList().ForEach(col =>
                            {
                                var joinColumn = currentNode.TABLENAME.Equals("ems_transaction_tax_list")
                                    ? "transactionid"
                                    : col;

                                if(!sqlInlineColumns.Contains(col.ToLower())) sqlInlineColumns.Add(col.ToLower());

                                sqlJoin.AppendLine(firstPass
                                    ? $"             and a.{joinColumn} = {parentNode.TABLENAME}.{col}"
                                    : $"             and {currentNode.TABLENAME}.{joinColumn} = {parentNode.TABLENAME}.{col}");
                                firstPass = false;

                                if (!foundJoinColumn && parentNode.PARENTNODE != null &&
                                    !string.IsNullOrEmpty(parentNode.PARENTNODE.KEYS) &&
                                    parentNode.PARENTNODE.KEYS.IndexOf(col,
                                        StringComparison.InvariantCultureIgnoreCase) >= 0)
                                {
                                    foundJoinColumn = true;
                                }
                            });

                            if (!foundJoinColumn && parentNode.PARENTNODE != null && !string.IsNullOrEmpty(parentNode.PARENTNODE.KEYS))
                            {
                                var keys = parentNode.PARENTNODE.KEYS.Split(new[] { ",", ", " },
                                    StringSplitOptions.RemoveEmptyEntries);

                                foreach (var key in keys)
                                {
                                    if (parentColumns.Any(a => a.COLUMN_NAME.ToLower().Equals(key)) && !sqlInlineColumns.Contains(key))
                                    {
                                        sqlInlineColumns.Add(key);
                                    }
                                }
                            }

                            if (!sqlInlineColumns.Contains("companyid") && parentNode.ISCOMPANYFILTER.Equals("Y") &&
                                parentNode.FILTERS.IndexOf("companyid", StringComparison.InvariantCultureIgnoreCase) < 0
                            ) sqlInlineColumns.Add("companyid");

                            var defaultSelect = string.Join(", ", sqlInlineColumns);
                            if (currentNode.TABLENAME.ToUpper() == "BS__EMS_USER_ROLE")
                            {
                                sql.AppendLine($"             , (");
                                sql.AppendLine($"                select distinct userid ");
                                sql.AppendLine($"                  from ( ");
                                sql.AppendLine($"                  select userAuditTable.userid from ");
                                sql.AppendLine($"                          (select userid from bs__ems_user user_outer where not exists ");
                                sql.AppendLine($"                               (select userid from bs__ems_user_role user_inner where user_outer.userid = user_inner.userid and user_inner.roleid in (1, 3, 5, 9, 110))) userTable ");
                                sql.AppendLine($"                           right outer join  ");
                                sql.AppendLine($"                          (select userid from ah_user@{dbLink} user_outer where not exists  ");
                                sql.AppendLine($"                               (select userid from ah_user_role@{dbLink} user_inner where user_outer.userid = user_inner.userid and user_inner.roleid in (1, 3, 5, 9, 110))) userAuditTable ");
                                sql.AppendLine($"                           on userTable.userid = userAuditTable.userid ");
                                sql.AppendLine($"                     ) ");
                                sql.AppendLine($"               )  {parentNode.TABLENAME}  ");
                                sql.AppendLine($"             , (");
                                sql.AppendLine($"                select distinct userid, companyid ");
                                sql.AppendLine($"                  from ( ");
                                sql.AppendLine($"                  select userid, companyid from bs__ems_company_role_user ");
                                sql.AppendLine($"                          union all ");
                                sql.AppendLine($"                  select userid, companyid from ah_company_role_user@{dbLink} ");
                                sql.AppendLine($"                  ) ");
                                sql.AppendLine($"               ) bs__ems_company_role_user ");
                            }
                            else if (currentNode.TABLENAME.ToUpper() == "BS__EMS_CONTACT_INFO")
                            {
                                sql.AppendLine($"             , (");
                                sql.AppendLine($"                select distinct contactinfoid ");
                                sql.AppendLine($"                  from ( ");
                                sql.AppendLine($"                  select userAuditTable.contactinfoid from ");
                                sql.AppendLine($"                          (select userid, contactinfoid from bs__ems_user user_outer where not exists ");
                                sql.AppendLine($"                               (select userid from bs__ems_user_role user_inner where user_outer.userid = user_inner.userid and user_inner.roleid in (1, 3, 5, 9, 110))) userTable ");
                                sql.AppendLine($"                           right outer join  ");
                                sql.AppendLine($"                          (select userid, contactinfoid from ah_user@{dbLink} user_outer where not exists  ");
                                sql.AppendLine($"                               (select userid from ah_user_role@{dbLink} user_inner where user_outer.userid = user_inner.userid and user_inner.roleid in (1, 3, 5, 9, 110))) userAuditTable ");
                                sql.AppendLine($"                           on userTable.userid = userAuditTable.userid ");
                                sql.AppendLine($"                     ) ");
                                sql.AppendLine($"               )  {parentNode.TABLENAME}   ");
                            }
                            else
                            {
                                sql.AppendLine($"             , (");
                                sql.AppendLine($"                select distinct {defaultSelect} ");
                                sql.AppendLine($"                  from ( ");
                                sql.AppendLine($"                          select {defaultSelect} from {parentNode.TABLENAME} ");
                                sql.AppendLine($"                           union all ");
                                sql.AppendLine($"                          select {defaultSelect} from {parentNode.AUDITTABLENAME}@{dbLink} ");
                                sql.AppendLine($"                     ) ");
                                sql.AppendLine($"               ) {parentNode.TABLENAME} ");
                            }

                            if (currentNode.TABLENAME.ToUpper() == "BS__EMS_USER_ROLE")
                            {
                                sqlWhere.Append($"             and a.userid = bs__ems_company_role_user.userid and bs__ems_company_role_user.companyid = :companyId ");
                                p.Add(new OracleParameter("companyId", companyId));
                            }

                            if (parentNode.ISCOMPANYFILTER.Equals("Y"))
                            {
                                sqlWhere.Append($"             and {parentNode.TABLENAME}.companyId = :companyId");
                                p.Add(new OracleParameter("companyId", companyId));
                            }

                            sqlJoin.AppendLine(sqlWhere.ToString());

                            if (parentNode.PARENTNODE != null && parentNode.NODEID == rootNodeId && parentNode.AH_AUDIT_JOIN_INFO_LIST != null && parentNode.AH_AUDIT_JOIN_INFO_LIST.Any())
                            {
                                sqlWhere = new StringBuilder();
                                sqlInlineColumns = new List<string>();
                                //var sqlInlineColumns = new StringBuilder();

                                parentNode.AH_AUDIT_JOIN_INFO_LIST.ToList().ForEach(join =>
                                {
                                    var tmpArray = new List<object>();
                                    parentColumns = GetColumns(join.AUDITTABLENAME);
                                    filters.Where(a=>!defaultFilters.Any(b=>a.Key.Equals(b))).ToList().ForEach(a =>
                                    {
                                        if (parentColumns.Any(b => b.COLUMN_NAME.ToLower().Equals(a.Key)))
                                        {
                                            var parentColumn =
                                                parentColumns.FirstOrDefault(b => b.COLUMN_NAME.ToLower().Equals(a.Key));
                                            var filterDictionary = new Dictionary<string, List<string>>();
                                            var dataTypeDictionary = new Dictionary<string, string>();
                                            if (parentColumn != null)
                                            {
                                                filterDictionary.Add(a.Key, a.Value);
                                                dataTypeDictionary.Add(a.Key, parentColumn.DATA_TYPE.ToLower());
                                                var filterString = BuildFilters(filterDictionary, dataTypeDictionary,
                                                    out List<object> parms, false, join.TABLENAME);
                                                tmpArray.AddRange(parms);
                                                if(!sqlInlineColumns.Contains(parentColumn.COLUMN_NAME.ToLower())) sqlInlineColumns.Add(parentColumn.COLUMN_NAME.ToLower());
                                                sqlWhere.AppendLine($"    {filterString}");
                                            }
                                        }
                                    });

                                    var defaultCols = join.DEFAULTSELECT.Split(new[] {",", ", "},
                                        StringSplitOptions.RemoveEmptyEntries);

                                    defaultCols.ToList().ForEach(col =>
                                    {
                                        if(!sqlInlineColumns.Contains(col)) sqlInlineColumns.Add(col);
                                    });

                                    defaultSelect = string.Join(", ", sqlInlineColumns);
                                    sql.AppendLine($"             , (");
                                    if (string.IsNullOrEmpty(join.AUDITTABLENAME))
                                    {
                                        sql.AppendLine($"                select distinct {defaultSelect} ");
                                        sql.AppendLine($"                  from {join.TABLENAME} ");
                                    }
                                    else
                                    {
                                        string auditJoin = ReplaceLinkString(join.OVERRIDEAUDITJOIN, join.TABLENAME, join.AUDITTABLENAME, defaultSelect, dbLink);

                                        sql.AppendLine($"                select distinct {defaultSelect} ");
                                        sql.AppendLine($"                  from ( ");
                                        sql.AppendLine(auditJoin);
                                        sql.AppendLine($"                     ) ");
                                        sql.AppendLine($"               ) {join.ALIAS} ");

                                    }

                                    sqlJoin.AppendLine(firstPass
                                        ? $"             and {join.JOINSTRING}"
                                        : $"             and {join.JOINSTRING.Replace("a.", $"{parentNode.TABLENAME}.")}");



                                    if (join.JOINSTRING.IndexOf(":companyid",
                                            StringComparison.InvariantCultureIgnoreCase) >= 0)
                                    {
                                        p.Add(new OracleParameter("companyId", companyId));
                                    }


                                    if (defaultSelect.IndexOf(":companyid", StringComparison.InvariantCultureIgnoreCase) >= 0)
                                    {
                                        sqlWhere.Append($"             and {join.TABLENAME}.companyId = :companyId");
                                        tmpArray.Add(new OracleParameter("companyId", companyId));
                                    }

                                    sqlJoin.AppendLine(sqlWhere.ToString());
                                    p.AddRange(tmpArray);

                                    firstPass = false;

                                });
                            }

                            currentNode = parentNode;
                            parentNode = parentNode.PARENTNODE;
                            firstPass = false;
                        } while (parentNode != null && parentNode.NODEID >= rootNodeId);
                    }
                }
            }

            sql.AppendLine($"           where a.audid = ah.audid ");

            if (auditParam.JoinInfoList != null && auditParam.JoinInfoList.Any() && (rootNodeId == nodeId || rootNodeId != nodeId && (filters == null  || filters.Count == 0)))
            {
                auditParam.JoinInfoList.ForEach(join =>
                {
                    sql.AppendLine($"             and {string.Join(" and ", join.Join)} ");
                    if(join.Join.IndexOf(":companyId", StringComparison.InvariantCultureIgnoreCase) >= 0) p.Add(new OracleParameter("companyId", companyId));
                });
            }

            if (sqlJoin.Length > 0)
            {
                sql.AppendLine(sqlJoin.ToString());
            }


            if (auditParam.IsCompnayfilter)
            {
                sql.AppendLine($"             and a.companyId = :companyId");
                p.Add(new OracleParameter("companyId", companyId));
            }

            sql.AppendLine($"           ) a");


            //filter
            if (buildFilters != null && buildFilters.Any() && dataTypes != null)
            {
                sql.Append(BuildFilters(buildFilters, dataTypes, out List<object> parms));
                p.AddRange(parms);
            }
            sql.AppendLine($"       ) a");

            Log.Information("getauditrecordcount-start");
            using (Log.CreateContext(cb=> cb.WithPii()))
            {
                Log.Information("{OracleParameters}", string.Join(" - ", p.Select(a => $"{((OracleParameter)a).ParameterName} - {((OracleParameter)a).Value}")));
            }

            var list = SplitIntoChunks(sql.ToString(), 3000);

            using (Log.CreateContext(cb=> cb.WithPii()))
            {
                list.ForEach(Log.Information);
            }

            Log.Information("getauditrecordcount-end");

            var data = context.Database.DynamicAuditSqlQuery(sql.ToString(), p.ToArray()).FirstOrDefault();
            return data == null ? 0 : (int)data.COUNT;
        }

        [Transaction]
        public List<AuditTabCount> GetOpenTabCount(int nodeId, int companyId, Dictionary<string, List<string>> filters = null)
        {
            var nodeInfo = context.AH_AUDIT_TYPE_NODE.FirstOrDefault(a => a.NODEID == nodeId);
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

            Log.Information("getnodeinfo-start");

            using (Log.CreateContext(cb=> cb.WithPii()))
            {
                Log.Information("{OracleParameters}", string.Join(" - ", p.Select(a => $"{((OracleParameter)a).ParameterName} - {((OracleParameter)a).Value}")));    
            }

            var list = SplitIntoChunks(sql.ToString(), 3000);

            using (Log.CreateContext(cb=> cb.WithPii()))
            {
                list.ForEach(Log.Information);
            }
            
            Log.Information("getnodeinfo-end");

            var data = context.Database.DynamicSqlQuery(sql.ToString(), p).ToList();
            var nodes = data.Select(a => new AuditTabCount
            {
                NodeId = Convert.ToInt32(a.NODEID),
                Count = 0,
                Name = a.NAME,
                TableName = a.TABLENAME,
                AuditTableName = a.AUDITTABLENAME
            }).ToList();

            nodes.ForEach(node =>
            {
                using (Log.CreateContext(cb=> cb.WithPii()))
                {
                    Log.Information("GetOpenTabCount - start counting for rootnodeid - {RootNodeId}, nodeid - {NodeId}", nodeId, node.NodeId);
                    node.Count = GetAuditTableRecordsCount(nodeId, node.NodeId, companyId, filters); 
                    Log.Information("GetOpenTabCount - table name - {NodeTableName}, count - {NodeCount}", node.TableName, node.Count);
                    Log.Information("GetOpenTabCount - end counting for rootnodeid - {RootNodeId}, nodeid - {NodeId}", nodeId, node.NodeId);
                }
            });

            var result = nodes.Where(a => a.Count > 0).ToList();
            return result;
        }

        #endregion audit tables

        #region audit table detail
        [Transaction]
        public dynamic GetDeveloperOperationsAuditTableDetail(int auditId)
        {
            var customfilter = new Dictionary<string, List<string>> { { "AUDID", new List<string> { auditId.ToString() } } };
            var detail = GetDeveloperOptionsData("AH_AUDIT@ah1prod.dblink", 1, 1, customfilter, "audid").FirstOrDefault();
            return detail;
        }
        #endregion audit table detail

        #region web site log
        [Transaction]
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

        [Transaction]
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
        [Transaction]
        public IDictionary<int, string> GetCompanies()
        {
            var result = context.BS__EMS_COMPANIES.Where(a => a.COMPANYID > 0 && (a.COMPANYTYPEID == 1 || a.COMPANYTYPEID == 2))
                .Select(a => new { Id = (int)a.COMPANYID, Value = a.COMPANYNAME }).OrderBy(a => a.Value)
                .ToDictionary(a => a.Id, a => a.Value);
            return result;
        }

        [Transaction]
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

        [Trace]
        private IEnumerable<dynamic> GetDeveloperOptionsData(string tableName, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false)
        {
            using (var con = new OracleConnection(context.Database.Connection.ConnectionString))
            {
                //sql query
                var sql = new StringBuilder($"select * from(select a.*, row_number() over(order by {sortColumn} ");
                sql.Append(!sortDescending ? "asc" : "desc");
                sql.Append($") rn from {tableName} a");

                var parameters = new List<OracleParameter>();
                //filter
                if (filters != null && filters.Any())
                {
                    sql.Append(" where ");
                    sql.Append(BuildDeveloperOperationsFilters(tableName, filters, parameters));
                }
                else
                {
                    if (tableName.Equals("AH_OBJECT_SOURCE")) sql.Append(" where tblhist is not null");
                }
                
                var from = pageSize * (page - 1);
                var to = from + pageSize;

                sql.Append($" ) b where b.rn between :fromRowNumber and :toRowNumber order by b.rn");
                using (var command = new OracleCommand(sql.ToString(), con))
                {
                    command.Parameters.Add(new OracleParameter("fromRowNumber", (from + 1).ToString()));
                    command.Parameters.Add(new OracleParameter("toRowNumber", to.ToString()));
                    command.Parameters.AddRange(parameters.ToArray());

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

        [Trace]
        private IEnumerable<dynamic> GetData(int pageSize, int page, int rootNodeId, int nodeId, int companyId, Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = false)
        {
            //var dbLink = _schemaPropertiesRepository.GetSchemaPropertyValueByName("AUDIT_TABLE_DB_LINK", "ah1.dblink");
            var dbLink = "ah1.dblink";

            var nodeInfo = context.AH_AUDIT_TYPE_NODE.FirstOrDefault(a => a.NODEID == nodeId);
            if (nodeInfo == null) return null;

            var auditParam = new AuditParam
            {
                TableName = nodeInfo.TABLENAME,
                AuditTableName = nodeInfo.AUDITTABLENAME,
                ParentJoin = nodeInfo.PARENTJOIN,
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
                        Join = join.JOINSTRING,
                        OverrideAuditJoin = join.OVERRIDEAUDITJOIN
                    });
                });
            }

            var columns = GetColumns(auditParam.AuditTableName);


            var buildFilters = filters == null
                ? null
                : columns.ToList().Where(a => filters.ContainsKey(a.COLUMN_NAME.ToLower()))
                    .Select(a => new
                    {
                        Key = (string) a.COLUMN_NAME.ToLower(), Value = (List<string>) filters[a.COLUMN_NAME.ToLower()]
                    }).ToDictionary(pair => pair.Key, pair => pair.Value);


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
                if (buildFilters != null && buildFilters.ContainsKey(col.COLUMN_NAME.ToLower()))
                {
                    if (dataTypes == null) dataTypes = new Dictionary<string, string>();
                    if (!dataTypes.ContainsKey(col.COLUMN_NAME.ToLower())) dataTypes.Add(col.COLUMN_NAME.ToLower(), col.DATA_TYPE.ToLower());
                }
            });

            // Filters
            List<object> p = new List<object>();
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

            var sqlJoin = new StringBuilder();
            if (auditParam.JoinInfoList != null && auditParam.JoinInfoList.Any() && (rootNodeId == nodeId || rootNodeId != nodeId && (filters == null  || filters.Count == 0)))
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
                        string auditJoin = ReplaceLinkString(join.OverrideAuditJoin, join.TableName, join.AuditTableName, join.DefaultSelect, dbLink);

                        sql.AppendLine($"                select distinct {join.DefaultSelect} ");
                        sql.AppendLine($"                  from ( ");
                        sql.AppendLine(auditJoin);
                        sql.AppendLine($"                     ) ");
                        sql.AppendLine($"               ) {join.Alias} ");

                    }
                });
            }
            else
            {
                if (filters != null && filters.Count > 0)
                {
                    var parentNode = nodeInfo.PARENTNODE;
                    var currentNode = nodeInfo;
                    var defaultFilters = new[] {"ahloginid", "ahfirstname", "ahlastname", "transdate"};

                    if (rootNodeId != nodeId && parentNode != null)
                    {
                        var firstPass = true;
                        do
                        {
                            var sqlWhere = new StringBuilder();
                            var sqlInlineColumns = new List<string>();
                            //var sqlInlineColumns = new StringBuilder();
                            var parentColumns = GetColumns(parentNode.AUDITTABLENAME);
                            filters.Where(a=>!defaultFilters.Any(b=>a.Key.Equals(b))).ToList().ForEach(a =>
                            {
                                if (parentColumns.Any(b => b.COLUMN_NAME.ToLower().Equals(a.Key)))
                                {
                                    var parentColumn =
                                        parentColumns.FirstOrDefault(b => b.COLUMN_NAME.ToLower().Equals(a.Key));
                                    var filterDictionary = new Dictionary<string, List<string>>();
                                    var dataTypeDictionary = new Dictionary<string, string>();
                                    if (parentColumn != null)
                                    {
                                        filterDictionary.Add(a.Key, a.Value);
                                        dataTypeDictionary.Add(a.Key, parentColumn.DATA_TYPE.ToLower());
                                        var filterString = BuildFilters(filterDictionary, dataTypeDictionary,
                                            out List<object> parms, false, parentNode.TABLENAME);
                                        p.AddRange(parms);
                                        if(!sqlInlineColumns.Contains(parentColumn.COLUMN_NAME.ToLower())) sqlInlineColumns.Add(parentColumn.COLUMN_NAME.ToLower());
                                        sqlWhere.AppendLine($"    {filterString}");
                                    }
                                }
                            });


                            var foundJoinColumn = false;
                            var arrJoin = currentNode.PARENTJOIN.Split(new[] { ",", ", " },
                                StringSplitOptions.RemoveEmptyEntries);
                            arrJoin.ToList().ForEach(col =>
                            {
                                var joinColumn = currentNode.TABLENAME.Equals("ems_transaction_tax_list")
                                    ? "transactionid"
                                    : col;

                                if (!sqlInlineColumns.Contains(col.ToLower())) sqlInlineColumns.Add(col.ToLower());

                                sqlJoin.AppendLine(firstPass
                                    ? $"             and a.{joinColumn} = {parentNode.TABLENAME}.{col}"
                                    : $"             and {currentNode.TABLENAME}.{joinColumn} = {parentNode.TABLENAME}.{col}");
                                firstPass = false;

                                if (!foundJoinColumn && parentNode.PARENTNODE != null &&
                                    !string.IsNullOrEmpty(parentNode.PARENTNODE.KEYS) &&
                                    parentNode.PARENTNODE.KEYS.IndexOf(col,
                                        StringComparison.InvariantCultureIgnoreCase) >= 0)
                                {
                                    foundJoinColumn = true;
                                }
                            });

                            if (!foundJoinColumn && parentNode.PARENTNODE != null && !string.IsNullOrEmpty(parentNode.PARENTNODE.KEYS))
                            {
                                var keys = parentNode.PARENTNODE.KEYS.Split(new[] { ",", ", " },
                                    StringSplitOptions.RemoveEmptyEntries);

                                keys.ToList().ForEach(key =>
                                {
                                    if (parentColumns.Any(a => a.COLUMN_NAME.ToLower().Equals(key)) && !sqlInlineColumns.Contains(key))
                                    {
                                        sqlInlineColumns.Add(key);
                                    }
                                });

                            }

                            if (!sqlInlineColumns.Contains("companyid") && parentNode.ISCOMPANYFILTER.Equals("Y") &&
                                parentNode.FILTERS.IndexOf("companyid", StringComparison.InvariantCultureIgnoreCase) < 0
                            ) sqlInlineColumns.Add("companyid");

                            var defaultSelect = string.Join(", ", sqlInlineColumns);

                            if (currentNode.TABLENAME.ToUpper() == "BS__EMS_USER_ROLE")
                            {
                                sql.AppendLine($"             , (");
                                sql.AppendLine($"                select distinct userid ");
                                sql.AppendLine($"                  from ( ");
                                sql.AppendLine($"                  select userAuditTable.userid from ");
                                sql.AppendLine($"                          (select userid from bs__ems_user user_outer where not exists ");
                                sql.AppendLine($"                               (select userid from bs__ems_user_role user_inner where user_outer.userid = user_inner.userid and user_inner.roleid in (1, 3, 5, 9, 110))) userTable ");
                                sql.AppendLine($"                           right outer join  ");
                                sql.AppendLine($"                          (select userid from ah_user@{dbLink} user_outer where not exists  ");
                                sql.AppendLine($"                               (select userid from ah_user_role@{dbLink} user_inner where user_outer.userid = user_inner.userid and user_inner.roleid in (1, 3, 5, 9, 110))) userAuditTable ");
                                sql.AppendLine($"                           on userTable.userid = userAuditTable.userid ");
                                sql.AppendLine($"                     ) ");
                                sql.AppendLine($"               )  {parentNode.TABLENAME}  ");
                                sql.AppendLine($"             , (");
                                sql.AppendLine($"                select distinct userid, companyid ");
                                sql.AppendLine($"                  from ( ");
                                sql.AppendLine($"                  select userid, companyid from bs__ems_company_role_user ");
                                sql.AppendLine($"                          union all ");
                                sql.AppendLine($"                  select userid, companyid from ah_company_role_user@{dbLink} ");
                                sql.AppendLine($"                  ) ");
                                sql.AppendLine($"               ) bs__ems_company_role_user ");
                            }
                            else if (currentNode.TABLENAME.ToUpper() == "BS__EMS_CONTACT_INFO")
                            {
                                sql.AppendLine($"             , (");
                                sql.AppendLine($"                select distinct contactinfoid ");
                                sql.AppendLine($"                  from ( ");
                                sql.AppendLine($"                  select userAuditTable.contactinfoid from ");
                                sql.AppendLine($"                          (select userid, contactinfoid from bs__ems_user user_outer where not exists ");
                                sql.AppendLine($"                               (select userid from bs__ems_user_role user_inner where user_outer.userid = user_inner.userid and user_inner.roleid in (1, 3, 5, 9, 110))) userTable ");
                                sql.AppendLine($"                           right outer join  ");
                                sql.AppendLine($"                          (select userid, contactinfoid from ah_user@{dbLink} user_outer where not exists  ");
                                sql.AppendLine($"                               (select userid from ah_user_role@{dbLink} user_inner where user_outer.userid = user_inner.userid and user_inner.roleid in (1, 3, 5, 9, 110))) userAuditTable ");
                                sql.AppendLine($"                           on userTable.userid = userAuditTable.userid ");
                                sql.AppendLine($"                     ) ");
                                sql.AppendLine($"               )  {parentNode.TABLENAME}   ");
                            }
                            else
                            {
                                sql.AppendLine($"             , (");
                                sql.AppendLine($"                select distinct {defaultSelect} ");
                                sql.AppendLine($"                  from ( ");
                                sql.AppendLine($"                          select {defaultSelect} from {parentNode.TABLENAME} ");
                                sql.AppendLine($"                           union all ");
                                sql.AppendLine($"                          select {defaultSelect} from {parentNode.AUDITTABLENAME}@{dbLink} ");
                                sql.AppendLine($"                     ) ");
                                sql.AppendLine($"               ) {parentNode.TABLENAME} ");
                            }

                            if (currentNode.TABLENAME.ToUpper() == "BS__EMS_USER_ROLE")
                            {
                                sqlWhere.Append($"             and a.userid = bs__ems_company_role_user.userid and bs__ems_company_role_user.companyid = :companyId ");
                                p.Add(new OracleParameter("companyId", companyId));
                            }

                            if (parentNode.ISCOMPANYFILTER.Equals("Y"))
                            {
                                sqlWhere.Append($"             and {parentNode.TABLENAME}.companyId = :companyId");
                                p.Add(new OracleParameter("companyId", companyId));
                            }

                            sqlJoin.AppendLine(sqlWhere.ToString());

                            if (parentNode.PARENTNODE != null && parentNode.NODEID == rootNodeId && parentNode.AH_AUDIT_JOIN_INFO_LIST != null && parentNode.AH_AUDIT_JOIN_INFO_LIST.Any())
                            {
                                sqlWhere = new StringBuilder();
                                sqlInlineColumns = new List<string>();
                                //var sqlInlineColumns = new StringBuilder();

                                parentNode.AH_AUDIT_JOIN_INFO_LIST.ToList().ForEach(join =>
                                {
                                    var tmpArray = new List<object>();
                                    parentColumns = GetColumns(join.AUDITTABLENAME);
                                    filters.Where(a=>!defaultFilters.Any(b=>a.Key.Equals(b))).ToList().ForEach(a =>
                                    {
                                        if (parentColumns.Any(b => b.COLUMN_NAME.ToLower().Equals(a.Key)))
                                        {
                                            var parentColumn =
                                                parentColumns.FirstOrDefault(b => b.COLUMN_NAME.ToLower().Equals(a.Key));
                                            var filterDictionary = new Dictionary<string, List<string>>();
                                            var dataTypeDictionary = new Dictionary<string, string>();
                                            if (parentColumn != null)
                                            {
                                                filterDictionary.Add(a.Key, a.Value);
                                                dataTypeDictionary.Add(a.Key, parentColumn.DATA_TYPE.ToLower());
                                                var filterString = BuildFilters(filterDictionary, dataTypeDictionary,
                                                    out List<object> parms, false, join.TABLENAME);
                                                tmpArray.AddRange(parms);
                                                if(!sqlInlineColumns.Contains(parentColumn.COLUMN_NAME.ToLower())) sqlInlineColumns.Add(parentColumn.COLUMN_NAME.ToLower());
                                                sqlWhere.AppendLine($"    {filterString}");
                                            }
                                        }
                                    });

                                    var defaultCols = join.DEFAULTSELECT.Split(new[] {",", ", "},
                                        StringSplitOptions.RemoveEmptyEntries);

                                    defaultCols.ToList().ForEach(col =>
                                    {
                                        if(!sqlInlineColumns.Contains(col)) sqlInlineColumns.Add(col);
                                    });

                                    defaultSelect = string.Join(", ", sqlInlineColumns);
                                    sql.AppendLine($"             , (");
                                    if (string.IsNullOrEmpty(join.AUDITTABLENAME))
                                    {
                                        sql.AppendLine($"                select distinct {defaultSelect} ");
                                        sql.AppendLine($"                  from {join.TABLENAME} ");
                                    }
                                    else
                                    {
                                        string auditJoin = ReplaceLinkString(join.OVERRIDEAUDITJOIN, join.TABLENAME, join.AUDITTABLENAME, defaultSelect, dbLink);

                                        sql.AppendLine($"                select distinct {defaultSelect} ");
                                        sql.AppendLine($"                  from ( ");
                                        sql.AppendLine(auditJoin);
                                        sql.AppendLine($"                     ) ");
                                        sql.AppendLine($"               ) {join.ALIAS} ");

                                    }

                                    sqlJoin.AppendLine(firstPass
                                        ? $"             and {join.JOINSTRING}"
                                        : $"             and {join.JOINSTRING.Replace("a.", $"{parentNode.TABLENAME}.")}");



                                    if (join.JOINSTRING.IndexOf(":companyid",
                                            StringComparison.InvariantCultureIgnoreCase) >= 0)
                                    {
                                        p.Add(new OracleParameter("companyId", companyId));
                                    }


                                    if (defaultSelect.IndexOf(":companyid", StringComparison.InvariantCultureIgnoreCase) >= 0)
                                    {
                                        sqlWhere.Append($"             and {join.TABLENAME}.companyId = :companyId");
                                        tmpArray.Add(new OracleParameter("companyId", companyId));
                                    }

                                    sqlJoin.AppendLine(sqlWhere.ToString());
                                    p.AddRange(tmpArray);

                                    firstPass = false;

                                });
                            }

                            currentNode = parentNode;
                            parentNode = parentNode.PARENTNODE;
                            firstPass = false;
                        } while (parentNode != null && parentNode.NODEID >= rootNodeId);
                    }
                }

            }

            sql.AppendLine($"           where a.audid = ah.audid ");
            if (auditParam.JoinInfoList != null && auditParam.JoinInfoList.Any() && (rootNodeId == nodeId || rootNodeId != nodeId && (filters == null  || filters.Count == 0)))
            {
                auditParam.JoinInfoList.ForEach(join =>
                {
                    sql.AppendLine($"             and {string.Join(" and ", join.Join)} ");
                    if(join.Join.IndexOf(":companyId", StringComparison.InvariantCultureIgnoreCase) >= 0) p.Add(new OracleParameter("companyId", companyId));
                });
            }

            if (sqlJoin.Length > 0)
            {
                sql.AppendLine(sqlJoin.ToString());
            }


            if (auditParam.IsCompnayfilter)
            {
                sql.AppendLine($"             and a.companyId = :companyId");
                p.Add(new OracleParameter("companyId", companyId));
            }

            var from = pageSize * (page - 1);
            var to = from + pageSize;

            sql.AppendLine($"           ) a");

            //filter
            if (buildFilters != null && buildFilters.Any())
            {
                var filterString = BuildFilters(buildFilters, dataTypes, out List<object> parms);
                sql.Append(filterString);
                p.AddRange(parms);
            }

            sql.AppendLine($"       ) a");
            sql.AppendLine($"   where a.row_number between {from + 1} and {to}");
            sql.AppendLine($"    order by a.row_number");

            Log.Information("getdata-start");

            using (Log.CreateContext(cb=> cb.WithPii()))
            {
                Log.Information("{OracleParameters}", string.Join(" - ", p.Select(a => $"{((OracleParameter)a).ParameterName} - {((OracleParameter)a).Value}")));    
            }

            var list = SplitIntoChunks(sql.ToString(), 3000);

            using (Log.CreateContext(cb=> cb.WithPii()))
            {
                list.ForEach(Log.Information);
            }
            
            Log.Information("getdata-end");

            var data = context.Database.DynamicAuditSqlQuery(sql.ToString(), p.ToArray());

            return data;
        }

        [Transaction]
        public List<AuditSection> GetAuditTypes()
        {
            var auditTypes = QueryAuditTypes() ?? new List<AuditSection>();
            return auditTypes;
        }

        [Transaction]
        public AuditSection GetAuditType(int? auditTypeId)
        {
            var auditType = QueryAuditTypes(auditTypeId).FirstOrDefault() ?? new AuditSection();
            return auditType;
        }

        [Transaction]
        public List<dynamic> GetCurrentRecord(int nodeId, int companyId, Dictionary<string, string> filters)
        {
            var entity = context.AH_AUDIT_TYPE_NODE.FirstOrDefault(x => x.NODEID == nodeId);
            string tableName;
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
            var parameters = new List<object>();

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

        [Trace]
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

        [Trace]
        private dynamic GetDynamicData(OracleDataReader reader)
        {
            var expandoObject = new ExpandoObject() as IDictionary<string, object>;
            for (int i = 0; i < reader.FieldCount; i++)
            {
                expandoObject.Add(reader.GetName(i), reader[i]);
            }
            return expandoObject;
        }

        [Trace]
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

        [Trace]
        private string BuildDeveloperOperationsFilters(string tableName, Dictionary<string, List<string>> filters, List<OracleParameter> parameters)
        {
            var filterClauses = new List<string>();
            if (tableName.Equals("AH_OBJECT_SOURCE")) filterClauses.Add("tblhist is not null");
            foreach (var filter in filters)
            {
                if (filter.Value != null && filter.Value.Any() && filter.Value.Count == 1)
                {
                    var filterKey = SanitizeFilterKey(filter.Key);
                    var parameterName = "filter_" + filterKey;
                    filterClauses.Add($"{filterKey} = :{parameterName}");
                    parameters.Add(new OracleParameter(parameterName, filter.Value[0]));
                }
            }

            return string.Join(" and ", filterClauses);
        }


        [Trace]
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

        [Trace]
        private string BuildFilters(Dictionary<string, List<string>> filters, Dictionary<string, string> dataTypes, out List<object> parms, bool isWhere=true, string alias="")
        {
            var result = new StringBuilder();
            var actualAlias = string.IsNullOrEmpty(alias) ? string.Empty : $"{alias}.";
            parms = new List<object>();
            foreach (var filter in filters)
            {
                if (filter.Value != null && filter.Value.Any())
                {
                    result.Append(isWhere ? "       where " : "         and ");
                    isWhere = false;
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
                                result.Append($"lower({actualAlias}{filter.Key}) like lower('%' || :{filter.Key} || '%')");
                                parms.Add(new OracleParameter(filter.Key, filter.Value[0]));
                                break;
                            case "date":
                            case "datetime":
                                result.Append($"{actualAlias}{filter.Key} = :{filter.Key}");
                                var dt = ToDateTimeFromFilters(filter.Value[0]);
                                parms.Add(new OracleParameter(filter.Key, dt));
                                break;
                            case "number":
                                result.Append($"{actualAlias}{filter.Key} = :{filter.Key}");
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
                                result.Append($"{actualAlias}{filter.Key}  = :{filter.Key}");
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
                                result.Append($"{actualAlias}{filter.Key} <= :{filter.Key}");
                                var endDate = ToDateTimeFromFilters(filter.Value[1], true);
                                parms.Add(new OracleParameter(filter.Key, endDate));
                            }
                            else if (!string.IsNullOrEmpty(filter.Value[0]) && string.IsNullOrEmpty(filter.Value[1]))
                            {
                                result.Append($"{actualAlias}{filter.Key} >= :{filter.Key}");
                                var startDate = ToDateTimeFromFilters(filter.Value[0]);
                                parms.Add(new OracleParameter(filter.Key, startDate));
                            }
                            else
                            {
                                result.Append($"{actualAlias}{filter.Key} between :{filter.Key}0 and :{filter.Key}1");

                                var startDate = ToDateTimeFromFilters(filter.Value[0]);
                                var endDate = ToDateTimeFromFilters(filter.Value[1], true);

                                parms.Add(new OracleParameter($"{filter.Key}0", startDate));
                                parms.Add(new OracleParameter($"{filter.Key}1", endDate));
                            }
                        }
                        result.AppendLine();
                    }
                }
            }

            return result.ToString();
        }

        [Trace]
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

        [Trace]
        private string ReplaceLinkString(string overrideJoin, string tableName, string auditTableName, string defaultSelect, string dbLink)
        {
            string auditJoin;

            if (!string.IsNullOrEmpty(overrideJoin) && overrideJoin.Contains("@REPLACE_ME"))
            {
                auditJoin = $"                          {overrideJoin.Replace("@REPLACE_ME", $"@{dbLink}")} ";
            }
            else
            {
                auditJoin = $"                          select {defaultSelect} from {tableName} ";
                auditJoin += $"                           union all ";
                auditJoin += $"                          select {defaultSelect} from {auditTableName}@{dbLink} ";
            }

            return auditJoin;
        }

        [Trace]
        private DateTime ToDateTimeFromFilters(string source, bool addEodtimeIfEodIsNull = false)
        {
            try
            {
                var dt = addEodtimeIfEodIsNull
                    ? new[] {"T", "t", "Z", "z"}.Any(source.Contains)
                        ? DateTime.ParseExact(
                            source.Contains("T00:00:00.000Z")
                                ? source.Replace("T00:00:00.000Z", "T23:59:59:000Z")
                                : source, "yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture,
                            DateTimeStyles.AdjustToUniversal)
                        : DateTime.Parse(source.Contains(":") ? $"{source} 23:59:59" : source)
                    : new[] {"T", "t", "Z", "z"}.Any(source.Contains)
                        ? DateTime.ParseExact(source, "yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture,
                            DateTimeStyles.AdjustToUniversal)
                        : DateTime.Parse(source);
                return dt;
            }
            catch (Exception)
            {
                return DateTime.Now;
            }

        }

        [Trace]
        private string SanitizeTableName(string tableName)
        {
            return SanitizeSql(tableName);
        }

        [Trace]
        private string SanitizeColumnName(string columnName)
        {
            return SanitizeSql(columnName);
        }

        [Trace]
        private string SanitizeFilterKey(string filterKey)
        {
            return SanitizeSql(filterKey);
        }

        private static string SanitizeSql(string filterKey, string pattern = "[^a-zA-Z0-9_]+", string replacement = "")
        {
            // Remove leading and trailing whitespaces
            filterKey = filterKey.Trim();

            // Remove invalid characters
            filterKey = Regex.Replace(filterKey, pattern, replacement);

            return filterKey;
        }
    }
}