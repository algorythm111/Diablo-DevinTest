using System;
using System.Data;
using System.Linq;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using Oracle.ManagedDataAccess.Client;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories
{
    public  class CapitalizationSummaryRepository : IVBRepository
    {
        [Trace]
        public DataSet GetReportData(IOracleContext context, ReportResult result)
        {
            var companyId = result.Report.CompanyId ?? 0;
            var securityId = result.ReportParameters.FirstOrDefault(x => x.ParamCode == "Security")?.ParamId;
            var asOfDate = Convert.ToDateTime(result.Report.ReportToDate);
            
            var ds = new DataSet();
            var dt = new DataTable("Capitalization Summary");
            dt.Columns.Add("cs_auth", typeof(string));
            dt.Columns.Add("cs_os", typeof(string));
            dt.Columns.Add("cs_rp", typeof(string));
            dt.Columns.Add("cp_os", typeof(string));
            dt.Columns.Add("wc_os", typeof(string));
            dt.Columns.Add("wp_os", typeof(string));
            dt.Columns.Add("cdc_os", typeof(string));
            dt.Columns.Add("cdp_os", typeof(string));
            dt.Columns.Add("o_os", typeof(string));
            dt.Columns.Add("o_grt", typeof(string));
            dt.Columns.Add("pl_res", typeof(string));
            dt.Columns.Add("o_sf", typeof(string));

            var conn = context.Database.Connection as OracleConnection;
            var sql = GetSelectSql(companyId, asOfDate);
            using (var cmd = new OracleCommand(sql, conn))
            {
                cmd.Parameters.Add("asofdate", OracleDbType.Date).Value = asOfDate;
                cmd.Parameters.Add("companyid", OracleDbType.Int32).Value = companyId;
                cmd.Parameters.Add("securityid", OracleDbType.Int32).Value = securityId;
                cmd.BindByName = true;
                dt.CmdSafeLoad(cmd);
            }
            
            ds.Tables.Add(dt);

            var dt2 = new DataTable("Series");
            dt2.Columns.Add("series", typeof(string));
            dt2.Columns.Add("cs_auth", typeof(string));
            var sql2 =
                "select series, sum(F_BS__EMS_GET_AUTHSHRS(securityid,:asofdate)) as cs_auth from bs__ems_securities where companyid = :companyid and securityid = nvl(:securityid, securityid) and securitytypelookupid = 12 group by series order by series";
            using (var cmd = new OracleCommand(sql2, conn))
            {
                cmd.Parameters.Add("asofdate", OracleDbType.Date).Value = asOfDate;
                cmd.Parameters.Add("companyid", OracleDbType.Int32).Value = companyId;
                cmd.Parameters.Add("securityid", OracleDbType.Int32).Value = securityId;
                cmd.BindByName = true;
                dt2.CmdSafeLoad(cmd);
            }
            ds.Tables.Add(dt2);

            return ds;
        }

        [Trace]
        private string GetSelectSql(int companyId, DateTime asOfDate)
        {
            return 
                $"select nvl(cs_auth,0) as cs_auth, nvl(cs_os,0)+nvl(cs_ospub,0) as cs_os, " +
                $"nvl(cs_rp,0) as cs_rp," +
                $"nvl(cp_os,0) as cp_os, nvl(wc_os,0) as wc_os," +
                $"nvl(wp_os,0) as wp_os, nvl(cdc_os,0) as cdc_os,nvl(o_grt,0) as o_grt, " +
                $"nvl(cdp_os,0) as cdp_os, nvl(o_os,0) as o_os, nvl(o_sf,0) as o_sf, nvl(pl_res,0) as pl_res " +
                $"from " +
                //---- get common stock: authorized and outstanding public shares as of report date --------------
                $"(select sum(F_BS__EMS_GET_AUTHSHRS(securityid,:asofdate)) as cs_auth," +
                $"        sum(F_BS__EMS_GET_OS_PUBLICSHRS(securityid,:asofdate)) as cs_ospub" +
                $" from bs__ems_securities " +
                $" where companyid = :companyid " +
                $"   and securityid = nvl(:securityid, securityid) " +
                $"   and securitytypelookupid=12" +
                $")a," +
                //---- get common stock: outstanding -----------------------------------
                $"(select sum(F_EMS_GET_FACTORED_ISSUES(securityissueid,:asofdate)) as cs_os" +
                $" from bs__ems_securities s, bs__ems_security_issue si" +
                $"  where s.companyid = :companyid " +
                $"   and s.securityid=si.securityid" +
                $"   and s.securitytypelookupid=12" +
                $"   and s.securityid = nvl(:securityid, s.securityid) " +
                $"   and issuedate<=:asofdate" +
                $"   and issuetypecode not in ('O')" +
                $"   and (status='A' or trunc(cancellationdate)>:asofdate)" +
                $") b," +
                //---- get common stock: repurchases -----------------------------------
                $"(select sum(F_EMS_GET_REPURCHASED_SHARES(securityid,:asofdate)) as cs_rp " +
                $" from bs__ems_securities s " +
                $" where s.companyid=:companyid " +
                $"   and s.securityid = nvl(:securityid, s.securityid) " +
                $"   and s.securitytypelookupid=12" +
                $") b," +
                //---- get convertible preferred shares as if converted ---------------------
                $"(select sum(case when issuetypecode in ('P','O') then -1 else 1 end * " +
                $"   F_EMS_GET_FACTORED_ISSUES(securityissueid,:asofdate)*conversionratio) as cp_os " +
                $" from bs__ems_securities s, bs__ems_security_issue si " +
                $" where s.securityid = si.securityid" +
                $"   and s.companyid=:companyid" +
                $"   and s.securityid = nvl(:securityid, s.securityid) " +
                $"   and s.securitytypelookupid=13" +
                $"   and (si.status='A' or cancellationdate>=:asofdate+1)" +
                $"   and trunc(si.issuedate)<:asofdate+1" +
                $") c," +
                //---- get warrants - shares of common ----------------------------------------
                $"(select sum(F_EMS_GET_FACTORED_WARRANTS(warrantid,:asofdate)) as wc_os " +
                $" from bs__ems_securities s, bs__ems_warrant w " +
                $" where s.securityid = w.securityid" +
                $"   and s.companyid=:companyid" +
                $"   and s.securityid = nvl(:securityid, s.securityid) " +
                $"   and s.securitytypelookupid=12" +
                $"   and w.status='A' and (w.expirationdate is null or (w.expirationdate is not null and w.expirationdate > :asofdate))" +
                $"   and (w.exercisedate is null or (w.exercisedate is not null and w.exercisedate > :asofdate))" +
                $"   and trunc(w.issuedate)<=:asofdate" +
                $") d," +
                //---- get warrants - shares of convertible preferred ----------------------------------------
                $"(select sum(F_EMS_GET_FACTORED_WARRANTS(warrantid,:asofdate)*conversionratio) as wp_os " +
                $" from bs__ems_securities s, bs__ems_warrant w " +
                $" where s.securityid = w.securityid" +
                $"   and s.companyid=:companyid" +
                $"   and s.securityid = nvl(:securityid, s.securityid) " +
                $"   and s.securitytypelookupid=13" +
                $"   and w.status='A' and (w.expirationdate is null or (w.expirationdate is not null and w.expirationdate > :asofdate))" +
                $"   and (w.exercisedate is null or (w.exercisedate is not null and w.exercisedate > :asofdate))" +
                $"   and trunc(w.issuedate)<=:asofdate   " +
                $") e," +
                //---- get convertible debt - converted to common -----------------------------------------
                $"(select sum(F_EMS_GET_FACTORED_ISSUES(securityissueid,:asofdate)*s.conversionratio) as cdc_os " +
                $" from bs__ems_securities s, bs__ems_security_issue si,bs__ems_securities sp " +
                $" where s.securityid = si.securityid " +
                $"   and s.companyid=:companyid" +
                $"   and s.securityid = nvl(:securityid, s.securityid) " +
                $"   and s.securitytypelookupid=184" +
                $"   and s.conversionsecurityid=sp.securityid" +
                $"   and sp.securitytypelookupid=12" +
                $"   and si.status='A'" +
                $"   and trunc(si.issuedate)<=:asofdate" +
                $") f," +
                //---- get convertible debt - converted to preferred -----------------------------------------
                $"(select sum(F_EMS_GET_FACTORED_ISSUES(securityissueid,:asofdate)*s.conversionratio*sp.conversionratio) as cdp_os " +
                $" from bs__ems_securities s, bs__ems_security_issue si,bs__ems_securities sp " +
                $" where s.securityid = si.securityid" +
                $"   and s.companyid=:companyid" +
                $"   and s.securityid = nvl(:securityid, s.securityid) " +
                $"   and s.securitytypelookupid=184" +
                $"   and s.conversionsecurityid=sp.securityid" +
                $"   and sp.securitytypelookupid=13" +
                $"   and si.status='A'" +
                $"   and trunc(si.issuedate)<=:asofdate" +
                $") g," +
                //---- get options outstanding -----------------------------------------
                $"(select nvl(sum(f_bs__ems_grant_share_balance(grantid,:asofdate)),0) as o_os " +
                $" from bs__ems_option_grant g, bs__ems_stock_option_plan p " +
                $" where status in ('A', 'C', 'R') " +
                $"   and companyid=:companyid " +
                $"   and g.stockoptionplanid = p.stockoptionplanid and p.securityid = nvl(:securityid, p.securityid) " +
                $"   and trunc(grantdate) <= :asofdate " +
                $") h," +
                //---- get shares granted --------------------------------------------------------------
                $"(select nvl(sum(sharesgranted),0) as o_grt " +
                $" from bs__ems_option_grant g, bs__ems_stock_option_plan p " +
                $" where companyid = :companyid" +
                $"   and g.stockoptionplanid = p.stockoptionplanid and p.securityid = nvl(:securityid, p.securityid) " +
                $"   and status in ('A','R','C')" +
                $"   and trunc(grantdate) <= :asofdate" +
                $") i," +
                //---- get options forfeited -----------------------------------------
                $"(select sum(case when trunc(PKG_EMS_OPTION_CANCELLATION.f_date_cancelled(g.grantid, sysdate, 'CANT', 'T'))<=:asofdate+1 " +
                $"            then PKG_EMS_OPTION_CANCELLATION.f_shares_cancelled(g.grantid, :asofdate, 'CANT') else 0 end)+" +
                $"        sum(case when trunc(g.sharesexpireddate)<=:asofdate+1" +
                $"            then PKG_EMS_OPTION_CANCELLATION.f_shares_cancelled(g.grantid, :asofdate, 'EXP') else 0 end) as o_sf" +
                $" from bs__ems_option_grant g, bs__ems_stock_option_plan p " +
                $" where companyid = :companyid" +
                $"   and g.stockoptionplanid = p.stockoptionplanid and p.securityid = nvl(:securityid, p.securityid) " +
                $"   and status in ('A','R','C')" +
                $"   and trunc(grantdate) <= :asofdate" +
                $") j, " +
                //---- get option plan reserves --------------------------------------------------------------" +
                $"(select sum(F_BS__EMS_GET_PLAN_RESERVES(stockoptionplanid,:asofdate)) as pl_res " +
                $" from bs__ems_securities s, bs__ems_stock_option_plan p " +
                $" where companyid = :companyid" +
                $"   and s.securityid = nvl(:securityid, s.securityid) " +
                $"   and s.securityid=p.securityid" +
                $") k";
        }
    }
}
