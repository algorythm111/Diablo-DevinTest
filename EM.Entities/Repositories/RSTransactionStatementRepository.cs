using System;
using System.Data;
using EM.Entities.Results;
using Oracle.ManagedDataAccess.Client;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    class RSTransactionStatementRepository : IVBRepository
    {
        [Transaction]
        public void RunProcedure(IOracleContext context, string procedureName, DataTable fillTable,
            decimal? companyId = null, decimal? equityHolderId = null, decimal? grantId = null, char? awardTable = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            decimal? rsTaxableEventId = null)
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
                if (awardTable != null)
                    adapter.SelectCommand.Parameters.Add("InAwardType", OracleDbType.Char).Value = awardTable;
                if (fromDate != null)
                    adapter.SelectCommand.Parameters.Add("InBegDate", OracleDbType.Date).Value = fromDate;
                if (toDate != null)
                    adapter.SelectCommand.Parameters.Add("InEndDate", OracleDbType.Date).Value = toDate;
                if(rsTaxableEventId != null)
                    adapter.SelectCommand.Parameters.Add("InRSTaxableEventID", OracleDbType.Decimal).Value = rsTaxableEventId;            

                var outData = new OracleParameter("out_data", OracleDbType.RefCursor)
                {
                    Direction = ParameterDirection.Output
                };
                
                adapter.SelectCommand.Parameters.Add(outData);

                // add the columns manually to restrict the types
                if (!fillTable.Columns.Contains("TARGETQTYGRANTED"))
                {
                    fillTable.Columns.Add("TARGETQTYGRANTED", typeof(string));
                }
                if (!fillTable.Columns.Contains("INCREQTYEARNED"))
                {
                    fillTable.Columns.Add("INCREQTYEARNED", typeof(string));
                }
                if (!fillTable.Columns.Contains("PERFCANCELLEDQTY"))
                {
                    fillTable.Columns.Add("PERFCANCELLEDQTY", typeof(string));
                }
                if (!fillTable.Columns.Contains("TOTALEARNEDPERFQTY"))
                {
                    fillTable.Columns.Add("TOTALEARNEDPERFQTY", typeof(string));
                }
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
                if (rsTaxableEventId != null)
                {
                    if (!fillTable.Columns.Contains("rsTaxableEventId"))
                    {
                        fillTable.Columns.Add("rsTaxableEventId");
                    }
                    foreach (DataRow row in fillTable.Rows)
                    {
                        if (string.IsNullOrEmpty(row["rsTaxableEventId"].ToString()))
                            row["rsTaxableEventId"] = rsTaxableEventId;
                    }
                }
            }
        }

        [Transaction]
        public DataSet GetReportData(IOracleContext context, ReportResult result)
        {
            var companyId = result.Report.CompanyId ?? 0;
            var toDate = Convert.ToDateTime(result.Report.ReportToDate);
            var fromDate = Convert.ToDateTime(result.Report.ReportFromDate);

            var taxEvents = new DataTable("GET_RS_TAXABLE_EVENTS");
            RunProcedure(context, "GET_RS_TAXABLE_EVENTS", taxEvents, companyId: companyId, toDate: toDate,
                fromDate: fromDate);

            var headerInfo = new DataTable("GET_HEADER_INFO");
            var participantInfo = new DataTable("GET_PARTICIPANT_INFO");
            var rsAwardInfo = new DataTable("GET_RS_AWARD_INFO");
            var rsTransactionInfo = new DataTable("GET_RS_TRANSACTION_INFO");
            var rsTaxDetails = new DataTable("GET_RS_TAX_DETAILS");
            var rsSettlement = new DataTable("GET_RS_SETTLEMENT");

            foreach (DataRow eventRow in taxEvents.Rows)
            {
                var equityHolderId = Convert.ToDecimal(eventRow["equityHolderId"]);
                var taxableEventId = Convert.ToDecimal(eventRow["rsTaxableEventId"]);
                RunProcedure(context, "GET_HEADER_INFO", headerInfo, equityHolderId: equityHolderId, toDate: toDate);
                RunProcedure(context, "GET_PARTICIPANT_INFO", participantInfo, equityHolderId: equityHolderId);
                RunProcedure(context, "GET_RS_AWARD_INFO", rsAwardInfo, rsTaxableEventId: taxableEventId, toDate: toDate);
                RunProcedure(context, "GET_RS_TRANSACTION_INFO", rsTransactionInfo, rsTaxableEventId: taxableEventId);
                RunProcedure(context, "GET_RS_TAX_DETAILS", rsTaxDetails, rsTaxableEventId: taxableEventId);
                RunProcedure(context, "GET_RS_SETTLEMENT", rsSettlement, rsTaxableEventId: taxableEventId);
            }

            // Return the dataset
            var dataSet = new DataSet();
            dataSet.Tables.Add(taxEvents);
            dataSet.Tables.Add(headerInfo);
            dataSet.Tables.Add(participantInfo);
            dataSet.Tables.Add(rsAwardInfo);
            dataSet.Tables.Add(rsTransactionInfo);
            dataSet.Tables.Add(rsTaxDetails);
            dataSet.Tables.Add(rsSettlement);

            return dataSet;
        }
    }
}