using System;
using System.Data;
using EM.Entities.Results;
using Oracle.ManagedDataAccess.Client;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories
{
    public class PortfolioStatementRepository : IVBRepository
    {
        public void RunProcedure(IOracleContext context, string procedureName, DataTable fillTable,
            decimal? companyId = null, decimal? equityHolderId = null, decimal? grantId = null, char? awardTable = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            decimal? exerciseId = null,
            char? seedCapitalType = null)
        {
            using (
                var adapter = new OracleDataAdapter($"pkg_ems_part_stmt_query.{procedureName}",
                    context.Database.Connection as OracleConnection))
            {
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.BindByName = true;

                if (companyId != null)
                    adapter.SelectCommand.Parameters.Add("InCompanyId", OracleDbType.Decimal).Value = companyId;
                if (equityHolderId != null)
                    adapter.SelectCommand.Parameters.Add("InEquityHolderId", OracleDbType.Decimal).Value = equityHolderId;
                if (grantId != null)
                    adapter.SelectCommand.Parameters.Add("InGrantId", OracleDbType.Decimal).Value = grantId;
                if (exerciseId != null)
                    adapter.SelectCommand.Parameters.Add("InExerciseId", OracleDbType.Decimal).Value = exerciseId;
                if (awardTable != null)
                    adapter.SelectCommand.Parameters.Add("InAwardType", OracleDbType.Char).Value = awardTable;
                if (fromDate != null)
                    adapter.SelectCommand.Parameters.Add("InBegDate", OracleDbType.Date).Value = fromDate;
                if (toDate != null)
                    adapter.SelectCommand.Parameters.Add("InEndDate", OracleDbType.Date).Value = toDate;
                if (seedCapitalType != null)
                    adapter.SelectCommand.Parameters.Add("InSeedCapitalType", OracleDbType.Char).Value = seedCapitalType;


                var outData = new OracleParameter("out_data", OracleDbType.RefCursor)
                {
                    Direction = ParameterDirection.Output
                };
                adapter.SelectCommand.Parameters.Add(outData);

                adapter.Fill(fillTable);
                if (equityHolderId != null)
                {
                    if (!fillTable.Columns.Contains("equityHolderId"))
                    {
                        fillTable.Columns.Add("equityHolderId");
                    }
                    foreach (DataRow row in fillTable.Rows)
                    {
                        if (string.IsNullOrEmpty(row["equityHolderId"].ToString()))
                            row["equityHolderId"] = equityHolderId;
                    }
                }
                if (grantId != null)
                {
                    if (!fillTable.Columns.Contains("grantId"))
                    {
                        fillTable.Columns.Add("grantId");
                    }
                    foreach (DataRow row in fillTable.Rows)
                    {
                        if (string.IsNullOrEmpty(row["grantId"].ToString()))
                            row["grantId"] = grantId;
                    }

                }
            }
        }

        [Trace]
        public DataSet GetReportData(IOracleContext context, ReportResult result)
        {
            var companyId = result.Report.CompanyId ?? 0;
            var toDate = Convert.ToDateTime(result.Report.ReportToDate);
            var fromDate = Convert.ToDateTime(result.Report.ReportFromDate);

            // Start with the participant, get them all and then later fill parallel tables with the relevant information
            var participantTable = new DataTable("GET_EQH_FOR_PORTFOLIO");
            RunProcedure(context, "GET_EQH_FOR_PORTFOLIO", participantTable, companyId: companyId);

            // Going to populate all these tables with the relevant information
            // Will have to connect them together on the other side
            var headerRs = new DataTable("GET_HEADER_INFO");
            var genPortfolioSummary = new DataTable("GET_EQH_PORTFOLIO_AWARDS");
            var genDistOptExSummary = new DataTable("GET_EQH_DIST_OPTEX_SUMMARY");
            var genDistDivAndDivEqSummary = new DataTable("GET_EQH_DIST_DIV_DIVEQ_SUM");
            var genDistRsVestRelSummary = new DataTable("GET_EQH_DIST_RS_EVENT_SUMMARY");

            // Option
            var optionTable = new DataTable("GET_EQH_OPTION");
            var genOptionVestDetails = new DataTable("GET_OPTION_VEST_DETAIL");
            var genOptionPeriodActivity = new DataTable("GET_EX_PER_ACTIVITY");
            var genVestingScheduleOpt = new DataTable("GET_VESTING_SCHEDULE_OPT");
            var genPerformanceEarningsOpt = new DataTable("GET_PERFORMANCE_EARNING_OPT");

            // RS
            var rsTable = new DataTable("GET_EQH_RS_AWARD_DETAIL");
            var genDivPeriodActivity = new DataTable("GET_DIV_PERIOD_ACTIVITY");
            var genRsPeriodActivity = new DataTable("GET_RS_PERIOD_ACTIVITY");
            var genVestingScheduleRs = new DataTable("GET_VESTING_SCHEDULE_RS");
            var genPerformanceEarningsRs = new DataTable("GET_PERFORMANCE_EARNING_RS");
        
            // Convertible Debt
            var convertibleDebtTable = new DataTable("GET_CD_DETAILS");

            // SAFE
            var safeTable = new DataTable("GET_SAFE_DETAILS");

            foreach (DataRow row in participantTable.Rows)
            {
                var equityHolderId = Convert.ToDecimal(row["equityHolderId"]);
                // ------- SUMMARY INFORMATION -------
                RunProcedure(context, "GET_HEADER_INFO", headerRs, equityHolderId: equityHolderId, toDate: toDate);
                RunProcedure(context, "GET_EQH_PORTFOLIO_AWARDS", genPortfolioSummary,
                    equityHolderId: equityHolderId,
                    fromDate: fromDate, toDate: toDate);
                RunProcedure(context, "GET_EQH_DIST_OPTEX_SUMMARY", genDistOptExSummary,
                    equityHolderId: equityHolderId,
                    fromDate: fromDate, toDate: toDate);
                RunProcedure(context, "GET_EQH_DIST_DIV_DIVEQ_SUM", genDistDivAndDivEqSummary,
                    equityHolderId: equityHolderId, fromDate: fromDate, toDate: toDate);
                RunProcedure(context, "GET_EQH_DIST_RS_EVENT_SUMMARY", genDistRsVestRelSummary,
                    equityHolderId: equityHolderId, fromDate: fromDate, toDate: toDate);

                // ------- OPTIONS -------
                var tempOptionTable = new DataTable();
                RunProcedure(context, "GET_EQH_OPTION", tempOptionTable,
                    equityHolderId: equityHolderId, fromDate: fromDate, toDate: toDate);
                foreach (DataRow optionRow in tempOptionTable.Rows)
                {
                    var grantId = Convert.ToDecimal(optionRow["grantId"]);
                    var exerciseId = Convert.ToDecimal(optionRow["exerciseId"]);

                    RunProcedure(context, "GET_OPTION_VEST_DETAIL", genOptionVestDetails, grantId: grantId,
                        fromDate: fromDate, toDate: toDate);
                    RunProcedure(context, "GET_VESTING_SCHEDULE", genVestingScheduleOpt, grantId: grantId,
                        awardTable: 'O', fromDate: fromDate, toDate: toDate);
                    RunProcedure(context, "GET_PERFORMANCE_EARNING_OPT", genPerformanceEarningsOpt, grantId: grantId,
                        fromDate: fromDate, toDate: toDate);
                    RunProcedure(context, "GET_EX_PER_ACTIVITY", genOptionPeriodActivity, grantId: grantId,
                                                                    fromDate: fromDate, toDate: toDate, exerciseId: exerciseId);
                }
                optionTable.Merge(tempOptionTable);

                // ------- RS AWARDS -------
                var tempRsTable = new DataTable();
                RunProcedure(context, "GET_EQH_RS_AWARD_DETAIL", tempRsTable,
                    equityHolderId: equityHolderId, fromDate: fromDate, toDate: toDate);
                foreach (DataRow rsRow in tempRsTable.Rows)
                {
                    var awardId = Convert.ToDecimal(rsRow["rsAwardId"]);
                    RunProcedure(context, "GET_VESTING_SCHEDULE", genVestingScheduleRs, grantId: awardId,
                        awardTable: 'R', fromDate: fromDate, toDate: toDate);
                    RunProcedure(context, "GET_PERFORMANCE_EARNING", genPerformanceEarningsRs, grantId: awardId,
                        fromDate: fromDate, toDate: toDate);
                    RunProcedure(context, "GET_DIV_PERIOD_ACTIVITY", genDivPeriodActivity, grantId: awardId,
                        fromDate: fromDate, toDate: toDate);
                    RunProcedure(context, "GET_RS_PERIOD_ACTIVITY", genRsPeriodActivity, grantId: awardId,
                        fromDate: fromDate, toDate: toDate);
                }
                rsTable.Merge(tempRsTable);

                // ------- Convertible Debt -------
                RunProcedure(context, "GET_CD_SAFE_DETAILS", convertibleDebtTable,
                    equityHolderId: equityHolderId, fromDate: fromDate, toDate: toDate, seedCapitalType: 'C');

                // ------- SAFE -------
                RunProcedure(context, "GET_CD_SAFE_DETAILS", safeTable,
                    equityHolderId: equityHolderId, fromDate: fromDate, toDate: toDate, seedCapitalType: 'F');

            }

            var dataSet = new DataSet();
            dataSet.Tables.Add(participantTable);
            dataSet.Tables.Add(headerRs);
            dataSet.Tables.Add(genPortfolioSummary);
            dataSet.Tables.Add(genDistOptExSummary);
            dataSet.Tables.Add(genDistDivAndDivEqSummary);
            dataSet.Tables.Add(genDistRsVestRelSummary);

            dataSet.Tables.Add(optionTable);
            dataSet.Tables.Add(genOptionVestDetails);
            dataSet.Tables.Add(genOptionPeriodActivity);
            dataSet.Tables.Add(genVestingScheduleOpt);
            dataSet.Tables.Add(genPerformanceEarningsOpt);

            dataSet.Tables.Add(rsTable);
            dataSet.Tables.Add(genDivPeriodActivity);
            dataSet.Tables.Add(genRsPeriodActivity);
            dataSet.Tables.Add(genVestingScheduleRs);
            dataSet.Tables.Add(genPerformanceEarningsRs);

            dataSet.Tables.Add(convertibleDebtTable);
            dataSet.Tables.Add(safeTable);

            return dataSet;
        }
    }
}