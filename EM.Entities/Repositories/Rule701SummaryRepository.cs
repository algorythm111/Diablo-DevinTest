using System;
using System.Data;
using System.Linq;
using EM.Entities.Results;
using Oracle.ManagedDataAccess.Client;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories
{
    public class Rule701SummaryRepository : IVBRepository
    {
        [Trace]
        public DataSet GetReportData(IOracleContext context, ReportResult result)
        {
            // Get the actual report data
            var section = result.ReportParameters.FirstOrDefault(x => x.ParamCode == "section")?.ParamValue ??
                          "-- All --";
            var awardLabel = result.ReportParameters.FirstOrDefault(x => x.ParamCode == "awardLabel")?.ParamValue ??
                             "-- All --";
            var companyId = result.Report.CompanyId ?? 0;
            var asofdate = Convert.ToDateTime(result.Report.ReportToDate);
            var sql = $@"select 0 as secgroup,
                       nvl(sum(sharesgranted), 0) as sharesgranted,
                       nvl(sum(LimitTestValue), 0) as LimitTestValue,
                       nvl(sum(SplitAdjShares), 0) as SplitAdjShares
                  from (select o.*, F_EMS_GRANT_ITEM(grantid, :asofdate, 'SG') as SplitAdjShares
                          from v_Rule_701_Options o
                         where companyid = :companyId
                           and (status in ('A', 'R', 'C') or sharesforfeiteddate >= :asofdate + 1)
                           and grantdate >= add_months(:asofdate + 1, -12)
                           and grantdate < :asofdate + 1
                           and (F_EMS_EQH_LOOKUP_VALUE(equityholderid, :asofdate + 1, 3) = :section or :section = '-- All --')
                           and (grantid in (select grantorawardid
                                              from ems_award_label al, bs__lookup_value lv
                                             where (lv.companyid = :companyId)
                                               and lv.value = :section
                                               and lv.lookupid = al.lookupid) or :section = '-- All --'))
                union all
                select secgroup, nvl(sum(FullyDilutedShares), 0) as sharesgranted, 0 as LimitTestValue, 0 as SplitAdjShares
                  from (select v.*,
                               decode(grantid,
                                      null,
                                      decode(securityid,
                                             null,
                                             0,
                                             F_EMS_GET_SPLIT_FACTOR(securityid,
                                                                    issuedate,
                                                                    F_EMS_PRIOR_FYE_DATE(:companyId, :asofdate)) *
                                             FullyDilutedIssues),
                                      F_BS__EMS_GRANT_SHARE_BALANCE(grantid, add_months(:asofdate, -12))) as FullyDilutedShares
                          from v_Rule_701_Securities v
                         where (issuedate is not null and issuedate < F_EMS_PRIOR_FYE_DATE(:companyId, :asofdate) + 1 or
                               grantdate is not null and grantdate < add_months(trunc(:asofdate + 1), -12))
                           and companyid = :companyId
                           and (F_EMS_EQH_LOOKUP_VALUE(equityholderid, :asofdate + 1, 3) = :section or :section = '-- All --')
                           and (status = 'A' or cancellationdate >= F_EMS_PRIOR_FYE_DATE(:companyId, :asofdate) + 1)
                           and (exerciseid is null or
                               exerciseid not in (select exerciseid
                                                     from bs__ems_stock_option_exercise ex, bs__ems_option_grant g
                                                    where ex.grantid = g.grantid
                                                      and nvl(transcode, 'EXER') = 'EXER'
                                                      and not (ex.approvedate is not null and ex.approved = 'N')
                                                      and g.grantdate > add_months(:asofdate + 1, -12)))
                           and securityid in (select securityid
                                                from v_Rule_701_Options o
                                               where companyid = :companyId
                                                 and (status in ('A', 'R', 'C') or sharesforfeiteddate >= sysdate + 1)
                                                 and grantdate >= add_months(:asofdate + 1, -12)
                                                 and grantdate < :asofdate + 1))
                 group by secgroup";



            // First we do this weird check to see if we should even run
            var ds = new DataSet();
            using (var cmd = new OracleCommand(sql, context.Database.Connection as OracleConnection))
            {
                cmd.BindByName = true;
                cmd.Parameters.Add("asofdate", OracleDbType.Date).Value = asofdate;
                cmd.Parameters.Add("companyId", OracleDbType.Decimal).Value = companyId;
                cmd.Parameters.Add("section", OracleDbType.Varchar2).Value = section;
                cmd.Parameters.Add("awardLabel", OracleDbType.Varchar2).Value = awardLabel;
                new OracleDataAdapter(cmd).Fill(ds);
            }


            // Get the fiscal year end date to start
            using (
                var cmd = new OracleCommand(
                    "select F_EMS_PRIOR_FYE_DATE(:companyid, :asofdate) fiscalyearend from dual",
                    context.Database.Connection as OracleConnection))
            {
                cmd.BindByName = true;
                cmd.Parameters.Add("companyId", OracleDbType.Decimal).Value = companyId;
                cmd.Parameters.Add("asofdate", OracleDbType.Date).Value = asofdate;
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.HasRows)
                    {
                        dr.Read();
                        result.SelectedParameters += dr["fiscalyearend"] == DBNull.Value ? "" : dr["fiscalyearend"].ToString();
                    }
                }
            }

            return ds;
        }
    }
}