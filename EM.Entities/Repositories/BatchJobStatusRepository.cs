using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;
using EM.DTO.BatchStatus;
using Oracle.ManagedDataAccess.Client;
using System.Text;

namespace EM.Entities.Repositories
{
    public class BatchJobStatusRepository : SessionInfoRepository, IBatchJobStatusRepository
    {
        private const string BatchTypeforREBatchLogs = "RE Date Calculation";
        private const string SystemTriggeredREBatch = "System";

        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<BatchJobStatusRepository>();

        public BatchJobStatusRepository(IOracleContext databaseContext)
            : base(databaseContext)
        {
        }

        [Transaction]
        public List<BatchStatusLogsDTO> GetBatchStatusLogs(int companyId, int pageSize, int pageNum, out int totalCount)
        {

            var batchStatusLogs =
                context.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS.Where(y => y.COMPANYID == companyId).Select(x => new
                {
                    batchNumber = x.BATCHNO,
                    batchType = BatchTypeforREBatchLogs,
                    Triggeredby = x.TRIGGEREDBY == 0 ? SystemTriggeredREBatch : context.BS__EMS_USERS.Where(y => y.USERID == x.TRIGGEREDBY)
                                    .Select(z => z.LOGINID)
                                    .FirstOrDefault(),
                    StartTime = x.STARTTIME,
                    EndTime = x.ENDTIME,
                    StatusRemarks = x.STATUSREMARKS,
                    Status = (BatchJobStatusEnum)x.STATUS,
                    planId = x.PLANID,
                    planName = context.BS__EMS_STOCK_OPTION_PLANS.Where(y=> y.STOCKOPTIONPLANID == x.PLANID)
                                    .Select(z => z.STOCKOPTIONPLANNAME)
                                    .FirstOrDefault()
                }).ToList();
            totalCount = batchStatusLogs.Count();

            var page = batchStatusLogs
                .OrderByDescending(x => x.batchNumber)
                .Skip(pageSize * (pageNum - 1))
                .Take(pageSize)
                .ToList();

            List<BatchStatusLogsDTO> batchStatusLogsDTOs = new List<BatchStatusLogsDTO>();

            foreach (var batch in page)
            {
                BatchStatusLogsDTO batchStatusDTO = new BatchStatusLogsDTO();
                batchStatusDTO.BatchNumber = (int)batch.batchNumber;
                batchStatusDTO.BatchType = batch.batchType;
                batchStatusDTO.StartTime = batch.StartTime;
                batchStatusDTO.EndTime = batch.EndTime;
                batchStatusDTO.StatusRemarks = batch.StatusRemarks;
                batchStatusDTO.Status = batch.Status.ToString();
                batchStatusDTO.TriggeredBy = batch.Triggeredby;
                batchStatusDTO.PlanId = (int)batch.planId;
                batchStatusDTO.PlanName = batch.planName;

                batchStatusLogsDTOs.Add(batchStatusDTO);
            }
            return batchStatusLogsDTOs;
        }

        [Transaction]
        public string GetBatchReportStringData(int batchNo, int companyID)
        {
            REBatchReportData reportData = new REBatchReportData();
            List<REBatchReportData> reportDataList = new List<REBatchReportData>();

            using (var conn = new OracleConnection(context.Database.Connection.ConnectionString))
            {
                conn.Open();

                var RESULT = new OracleParameter("RESULT", OracleDbType.RefCursor, ParameterDirection.Output);
                
                var parameters = new object[] {
                     new OracleParameter("P_BATCHNO", OracleDbType.Decimal) { Value = batchNo },
                     new OracleParameter("P_COMPANYID", OracleDbType.Decimal) { Value = companyID }                      
                };                

                try
                {
                    var queryTask = context.Database.ExecuteSqlCommand("BEGIN " +
                    "PKG_RETIREMENT_ELIGIBILITY_BATCH_REPORT.SP_EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT(" +
                    "P_BATCHNO => :P_BATCHNO," +
                    "P_COMPANYID => :P_COMPANYID);"
                     +
                    "END;", parameters);

                    var command = "SELECT * FROM EMS_TEMP_RE_BATCH_RPT";

                    using (var cmd = new OracleCommand(command, conn))
                    {

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    reportDataList.Add(new REBatchReportData
                                    {                                             
                                        ParticipantID = reader["PARTICIPANTID"].ToString(),
                                        ParticipantName = reader["PARTICIPANTNAME"].ToString(),
                                        GrantNo = reader["GRANTNUMBER"].ToString(),
                                        GrantType = reader["GRANTTYPE"].ToString(),
                                        PlanName = reader["PLANNAME"].ToString(),
                                        REDate = reader["REDATE"].ToDateTime(),
                                        RuleID = reader["RULEID"].ToString(),
                                        RuleLastModDateTime = reader["RULELASTMODDATETIME"].ToDateTime(),
                                        TaxationREDate = reader["TAXATIONREDATE"].ToDateTime(),
                                        TaxationRuleID = reader["TAXATIONRULEID"].ToString(),
                                        TaxationLastModDateTime = reader["TAXATIONLASTMODDATETIME"].ToDateTime(),
                                        GrantDate = reader["GRANTDATE"].ToDateTime(),
                                        GrantHolding = reader["GRANTHOLDING"].ToString(),
                                        BirthDate = reader["BIRTHDATE"].ToDateTime(),
                                        Age = reader["AGE"].ToString(),
                                        HireDate = reader["HIREDATE"].ToDateTime(),
                                        Experience = reader["EXPERIENCE"].ToString(),
                                        ParticipantREDate = reader["PARTICIPANTREDATE"].ToDateTime(),
                                        ParticipantTaxationREDate = reader["PARTICIPANTTAXATIONREDATE"].ToDateTime(),
                                        ParticipantAttribute1 = reader["PARTICIPANTATTRIBUTE1"].ToString(),
                                        ParticipantAttribute2 = reader["PARTICIPANTATTRIBUTE2"].ToString(),
                                        ParticipantAttribute3 = reader["PARTICIPANTATTRIBUTE3"].ToString(),
                                        ParticipantAttribute4 = reader["PARTICIPANTATTRIBUTE4"].ToString(),
                                        ParticipantAttribute5 = reader["PARTICIPANTATTRIBUTE5"].ToString(),
                                        ParticipantAttribute6 = reader["PARTICIPANTATTRIBUTE6"].ToString(),
                                        ParticipantAttribute7 = reader["PARTICIPANTATTRIBUTE7"].ToString(),
                                        ParticipantAttribute8 = reader["PARTICIPANTATTRIBUTE8"].ToString(),
                                        ParticipantAttribute9 = reader["PARTICIPANTATTRIBUTE9"].ToString(),
                                        ParticipantAttribute10 = reader["PARTICIPANTATTRIBUTE10"].ToString(),
                                        MoreParticipantAttributes = reader["MOREPARTICIPANTATTRIBUTES"].ToString()
                                    });                                   
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error calculation statistical value.");
                }

                conn.Close();
            }
            var companyName = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyID).Select(x => x.COMPANYNAME).FirstOrDefault();

            var csvString = ConvertToCsv(batchNo, companyName, reportDataList);

            return csvString;
        }

        [Trace]
        public string ConvertToCsv(int batchNo, string companyName, List<REBatchReportData> reportDataList)
        {
            var csv = new StringBuilder();

            csv.AppendLine("Report Company : " + companyName);
            csv.AppendLine("Report Name : " + "Grant RE Batch Report");
            csv.AppendLine("Report Run Date : " + System.DateTime.UtcNow);
            csv.AppendLine("Batch No : " + batchNo);
            csv.AppendLine();

            // Write column headers
            csv.AppendLine("Participant ID, Participant Name, Grant Number, Grant Type, Plan Name, RE Date, Rule ID, Last Update Date, " +
                "Taxation RE Date, Taxation Rule ID, Last Update Date, Grant Date, Grant Holding (Years,Months,Days),  Birth Date, Age (Years,Months,Days)" +
                " Hire Date, Period Of Service (Years,Months,Days), Participant RE Date, Participant Taxation RE Date, Participant Attribute 1, " +
                "Participant Attribute 2, Participant Attribute 3, Participant Attribute 4, Participant Attribute 5, Participant Attribute 6," +
                " Participant Attribute 7,Participant Attribute 8, Participant Attribute 9, Participant Attribute 10, More Participant Attributes");

            // Write data rows
            foreach (var data in reportDataList)
            {
                csv.AppendLine($"{data.ParticipantID},{data.ParticipantName},{data.GrantNo},{data.GrantType},{data.PlanName},{data.REDate},{data.RuleID}," +
                    $"{data.RuleLastModDateTime},{data.TaxationREDate},{data.TaxationRuleID},{data.TaxationLastModDateTime},{data.GrantDate},{data.GrantHolding}," +
                    $"{data.BirthDate},{data.Age},{data.HireDate},{data.Experience},{data.ParticipantREDate},{data.ParticipantTaxationREDate},{data.ParticipantAttribute1}," +
                    $"{data.ParticipantAttribute2},{data.ParticipantAttribute3},{data.ParticipantAttribute4},{data.ParticipantAttribute5},{data.ParticipantAttribute6}," +
                    $"{data.ParticipantAttribute7},{data.ParticipantAttribute8},{data.ParticipantAttribute9},{data.ParticipantAttribute10},{data.MoreParticipantAttributes}");
            }           

            return csv.ToString();
        }
    }
}