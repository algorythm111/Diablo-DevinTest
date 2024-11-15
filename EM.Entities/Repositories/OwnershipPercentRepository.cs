using System;
using System.Data;
using System.Linq;
using EM.Entities.Results;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories
{
    public class OwnershipPercentRepository : IVBRepository
    {
        [Trace]
        public DataSet GetReportData(IOracleContext context, ReportResult result)
        {
            // Start by grabbing a bunch of info from the context/result
            var companyId = result.Report.CompanyId ?? 0;
            var asOfDate = Convert.ToDateTime(result.Report.ReportToDate);
            var iopValue = result.ReportParameters.FirstOrDefault(x => x.ParamCode == "StockOptions")?.ParamValue;
            var sortType = result.ReportParameters.FirstOrDefault(x => x.ParamCode == "SummaryLevel")?.ParamValue ?? "name";
            var showOutstandingFlag = ((iopValue != null) && (iopValue.ToLower() == "true")) ? "Y" : "N";

            if ((iopValue != null) && (iopValue.ToLower() == "true"))
                result.SelectedParameters += $" Include Grants=Yes;";

            // This function must be called first as it sets up the temp table for the later procedure
            var sql =
                @"DECLARE
                  l_outTotalShares number;
                BEGIN
                  pkg_ems_rpt_ownership_pct.sp_ownership_pct(InCompanyId           => :p_companyId,
                                                             InAsOfDate            => :p_asofdate,
                                                             InShowOutstandingFlag => :p_showOutstandingFlag,
                                                             OutTotalShares        => l_outTotalShares);
                  :out_totalShares := l_outTotalShares;
                END;";
            double totalShares = 0;
            using (var cmd = new OracleCommand(sql, context.Database.Connection as OracleConnection))
            {
                cmd.BindByName = true;
                cmd.Parameters.Add("out_totalShares", OracleDbType.Int32, ParameterDirection.ReturnValue);
                cmd.Parameters.Add("p_companyId", OracleDbType.Int32, ParameterDirection.Input).Value = companyId;
                cmd.Parameters.Add("p_asofdate", OracleDbType.Date, ParameterDirection.Input).Value = asOfDate;
                cmd.Parameters.Add("p_showOutstandingFlag", OracleDbType.Char, ParameterDirection.Input).Value =
                    showOutstandingFlag;

                cmd.ExecuteNonQuery();
                totalShares = double.Parse(cmd.Parameters["out_totalShares"].Value.ToString());
            }

            // Now we setup the call to the actual procedure that returns a ref_cursor to iterate over
            string functionName;
            switch (sortType)
            {
                case "name":
                    functionName = "pkg_ems_rpt_ownership_pct.f_SummarizeByOwner";
                    break;
                case "category":
                    functionName = "pkg_ems_rpt_ownership_pct.f_SummarizeBySecHolderCateg";
                    break;
                case "group":
                    functionName = "pkg_ems_rpt_ownership_pct.f_SummarizeBySecHolderGroup";
                    break;
                //case "groupdetail":
                default:
                    functionName = "pkg_ems_rpt_ownership_pct.f_SummarizeBySecHolderGroupDet";
                    break;
            }

            functionName += $"(InTotalShares => {totalShares}";
            if (sortType != "groupdetail")
            {
                var threshold = result.ReportParameters.FirstOrDefault(x => x.ParamCode == "pt" || x.ParamCode == "PercentageThreshold")?.ParamValue ?? "0";
                functionName += $", InThreshholdPct => {threshold}";
            }
            if (sortType == "name")
            {
                string asOf = asOfDate.ToString().Substring(0, asOfDate.ToString().Length - 3);
                functionName += $", InAsOfDate => to_date('{asOf}', 'mm/dd/yyyy hh:mi:ss')";
            }

            functionName += ")";
            functionName = $"begin :out_refCursor := {functionName}; end;";

            // Finally collect the data from the ref cursor we got back
            var ds = new DataSet();
            using (var cmd = new OracleCommand(functionName, context.Database.Connection as OracleConnection))
            {
                cmd.BindByName = true;
                cmd.Parameters.Add("out_refCursor", OracleDbType.RefCursor, ParameterDirection.ReturnValue);

                cmd.ExecuteNonQuery();
                var da = new OracleDataAdapter(cmd);
                da.Fill(ds, "Ownership Percent", (OracleRefCursor) (cmd.Parameters["out_refCursor"].Value));
            }

            var dtCols = new DataTable();
            var sqlCols = "select distinct securityorder,securityname from EMS_TEMP_OWNERSHIP_PCT order by securityorder, securityname";
            var cmdCols = new OracleCommand(sqlCols, context.Database.Connection as OracleConnection);
            var daCols = new OracleDataAdapter(cmdCols);
            daCols.Fill(dtCols);
            ds.Tables.Add(dtCols);

            return ds;
        }
    }
}
