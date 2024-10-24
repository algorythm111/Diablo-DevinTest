using System;
using System.Data;
using EM.Entities.Results;
using Oracle.ManagedDataAccess.Client;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories
{
    public class ExerciseStatementRepository : IVBRepository
    {
        public void RunProcedure(IOracleContext context, string procedureName, DataTable fillTable,
            decimal? companyId = null, decimal? equityHolderId = null,  DateTime? fromDate = null,  DateTime? toDate = null, decimal? exerciseId = null)
        {

            using (var adapter = new OracleDataAdapter($"pkg_ems_part_stmt_query.{procedureName}", context.Database.Connection as OracleConnection))
            {
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.BindByName = true;

                if (companyId != null)
                    adapter.SelectCommand.Parameters.Add("InCompanyId", OracleDbType.Decimal).Value = companyId;
                if (equityHolderId != null)
                    adapter.SelectCommand.Parameters.Add("InEquityHolderId", OracleDbType.Decimal).Value = equityHolderId;
                if (fromDate != null)
                    adapter.SelectCommand.Parameters.Add("InBegDate", OracleDbType.Date).Value = fromDate;
                if (toDate != null)
                    adapter.SelectCommand.Parameters.Add("InEndDate", OracleDbType.Date).Value = toDate;
                if (exerciseId != null)
                    adapter.SelectCommand.Parameters.Add("InExerciseId", OracleDbType.Decimal).Value = exerciseId;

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
                        if (string.IsNullOrEmpty(row["equityHolderId"].ToString())) row["equityHolderId"] = equityHolderId;
                    }
                }
                if (exerciseId != null)
                {
                    if (!fillTable.Columns.Contains("exerciseId"))
                    {
                        fillTable.Columns.Add("exerciseId");
                    }
                    foreach (DataRow row in fillTable.Rows)
                    {
                        if (string.IsNullOrEmpty(row["exerciseId"].ToString())) row["exerciseId"] = exerciseId;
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

            // Start with the participant, get all exercise 
            var ExercisesTable = new DataTable("GET_EXERCISES");
            var dataSet = new DataSet();
            RunProcedure(context, "GET_EXERCISES", ExercisesTable, companyId: companyId,fromDate :fromDate, toDate:toDate);
            dataSet.Tables.Add(ExercisesTable);
            // Going to populate all these tables with the relevant information
            // Will have to connect them together on the other side
            var genHeaderInfo = new DataTable("GET_HEADER_INFO");
            var genParticipantInfo = new DataTable("GET_PARTICIPANT_INFO");
            var genGrantInfo = new DataTable("GET_OPT_GRANT_INFO");
            var genTransactionInfo = new DataTable("GET_EX_TRANSACTION_INFO");
            var genTaxInfo = new DataTable("GET_EX_TAX_DETAILS");
            var genSettlementInfo = new DataTable("GET_EX_SETTLEMENT");

            var tempOutputTable = new DataTable();
            foreach (DataRow row in ExercisesTable.Rows)
            {
                var equityHolderId = Convert.ToDecimal(row["equityHolderId"]);
                var exerciseId = Convert.ToDecimal(row["exerciseId"]);
                // ------- SUMMARY INFORMATION -------
                RunProcedure(context, "GET_HEADER_INFO", genHeaderInfo, equityHolderId: equityHolderId, toDate: toDate);
                RunProcedure(context, "GET_PARTICIPANT_INFO", genParticipantInfo, equityHolderId: equityHolderId);
                RunProcedure(context, "GET_OPT_GRANT_INFO", genGrantInfo, exerciseId: exerciseId);
                RunProcedure(context, "GET_EX_TRANSACTION_INFO", genTransactionInfo, exerciseId: exerciseId);
                RunProcedure(context, "GET_EX_TAX_DETAILS", genTaxInfo, exerciseId: exerciseId);
                RunProcedure(context, "GET_EX_SETTLEMENT", genSettlementInfo,exerciseId: exerciseId);
               
            }


            dataSet.Tables.Add(genHeaderInfo);
            dataSet.Tables.Add(genParticipantInfo);
            dataSet.Tables.Add(genGrantInfo);
            dataSet.Tables.Add(genTransactionInfo);
            dataSet.Tables.Add(genTaxInfo);
            dataSet.Tables.Add(genSettlementInfo);

            return dataSet;
        }
    }
}
