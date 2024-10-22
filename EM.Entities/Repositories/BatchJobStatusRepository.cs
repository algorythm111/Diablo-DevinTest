using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.BusinessLogic.Interfaces.Persistence;
using NewRelic.Api.Agent;
using EM.DTO.BatchStatus;
using Oracle.ManagedDataAccess.Client;
using System.Text;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Merge;
using EM.BusinessLogic.Companies.Enums;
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
                    planDetails = context.BS__EMS_STOCK_OPTION_PLANS.Where(y=> y.STOCKOPTIONPLANID == x.PLANID)
                                    .Select(z => new { name = z.STOCKOPTIONPLANNAME, id = z.SEQUENCENUM })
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
                batchStatusDTO.PlanDetails = $"{batch.planDetails.name} ({batch.planDetails.id})";

                batchStatusLogsDTOs.Add(batchStatusDTO);
            }
            return batchStatusLogsDTOs;
        }

        [Transaction]
        public string GetBatchReportStringData(decimal batchNo, int companyID)
        {
            List<RetirementEligibilityBatchReportData > reportDataList = new List<RetirementEligibilityBatchReportData>();           

                var parameters = new object[] {
                     new OracleParameter("P_BATCHNO", OracleDbType.Decimal) { Value = batchNo },
                     new OracleParameter("P_COMPANYID", OracleDbType.Decimal) { Value = companyID }
                };

                try
                {
                     context.Database.ExecuteSqlCommand("BEGIN " +
                    "PKG_RETIREMENT_ELIGIBILITY_BATCH_REPORT.SP_EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT(" +
                    "P_BATCHNO => :P_BATCHNO," +
                    "P_COMPANYID => :P_COMPANYID);" +
                    "END;", parameters);
               
                var reports = context.EMS_RE_BATCH_RPT.Where(x => x.BATCHNO == batchNo)
                    .Select(t => new
                    {
                        BatchNO = t.BATCHNO,
                        ParticipantID = t.PARTICIPANTID,
                        ParticipantName = t.PARTICIPANTNAME,
                        GrantNo = t.GRANTNUMBER,
                        GrantType = t.GRANTTYPE,
                        PlanName = t.PLANNAME,
                        REDate = t.REDATE,
                        RuleID = t.RULEID,
                        RuleLastModDateTime = t.RULELASTMODDATETIME,
                        TaxationREDate = t.TAXATIONREDATE,
                        TaxationRuleID = t.TAXATIONRULEID,
                        TaxationLastModDateTime = t.TAXATIONLASTMODDATETIME,
                        GrantDate = t.GRANTDATE,
                        GrantHolding = t.GRANTHOLDING,
                        BirthDate = t.BIRTHDATE,
                        Age = t.AGE,
                        HireDate = t.HIREDATE,
                        Experience = t.EXPERIENCE,
                        ParticipantREDate = t.PARTICIPANTREDATE,
                        ParticipantTaxationREDate = t.PARTICIPANTTAXATIONREDATE,
                        ParticipantAttribute1 = t.PARTICIPANTATTRIBUTE1,
                        ParticipantAttribute2 = t.PARTICIPANTATTRIBUTE2,
                        ParticipantAttribute3 = t.PARTICIPANTATTRIBUTE3,
                        ParticipantAttribute4 = t.PARTICIPANTATTRIBUTE4,
                        ParticipantAttribute5 = t.PARTICIPANTATTRIBUTE5,
                        ParticipantAttribute6 = t.PARTICIPANTATTRIBUTE6,
                        ParticipantAttribute7 = t.PARTICIPANTATTRIBUTE7,
                        ParticipantAttribute8 = t.PARTICIPANTATTRIBUTE8,
                        ParticipantAttribute9 = t.PARTICIPANTATTRIBUTE9,
                        ParticipantAttribute10 = t.PARTICIPANTATTRIBUTE10,
                        MoreParticipantAttributes = t.MOREPARTICIPANTATTRIBUTES
                    })
                    .ToList();

                foreach (var data in reports)
                {
                    RetirementEligibilityBatchReportData reportData = new RetirementEligibilityBatchReportData();

                    reportData.BatchNO = data.BatchNO;
                    reportData.ParticipantID = data.ParticipantID;
                    reportData.ParticipantName = data.ParticipantName;
                    reportData.GrantNo = data.GrantNo;
                    reportData.GrantType = data.GrantType;
                    reportData.PlanName = data.PlanName;

                    // Format dates to show only date part
                    reportData.REDate = data.REDate?.ToString(DateFormatEnum.Mmddyyyy.ToString());
                    reportData.RuleID = data.RuleID;
                    reportData.RuleLastModDateTime = data.RuleLastModDateTime;
                    reportData.TaxationREDate = data.TaxationREDate?.ToString(DateFormatEnum.Mmddyyyy.ToString());
                    reportData.TaxationRuleID = data.TaxationRuleID;
                    reportData.TaxationLastModDateTime = data.TaxationLastModDateTime;
                    reportData.GrantDate = data.GrantDate?.ToString(DateFormatEnum.Mmddyyyy.ToString());
                    reportData.GrantHolding = data.GrantHolding;
                    reportData.BirthDate = data.BirthDate?.ToString(DateFormatEnum.Mmddyyyy.ToString());
                    reportData.Age = data.Age;
                    reportData.HireDate = data.HireDate?.ToString(DateFormatEnum.Mmddyyyy.ToString());
                    reportData.Experience = data.Experience;
                    reportData.ParticipantREDate = data.ParticipantREDate?.ToString(DateFormatEnum.Mmddyyyy.ToString());
                    reportData.ParticipantTaxationREDate = data.ParticipantTaxationREDate?.ToString(DateFormatEnum.Mmddyyyy.ToString());

                    reportData.ParticipantAttribute1 = data.ParticipantAttribute1;
                    reportData.ParticipantAttribute2 = data.ParticipantAttribute2;
                    reportData.ParticipantAttribute3 = data.ParticipantAttribute3;
                    reportData.ParticipantAttribute4 = data.ParticipantAttribute4;
                    reportData.ParticipantAttribute5 = data.ParticipantAttribute5;
                    reportData.ParticipantAttribute6 = data.ParticipantAttribute6;
                    reportData.ParticipantAttribute7 = data.ParticipantAttribute7;
                    reportData.ParticipantAttribute8 = data.ParticipantAttribute8;
                    reportData.ParticipantAttribute9 = data.ParticipantAttribute9;
                    reportData.ParticipantAttribute10 = data.ParticipantAttribute10;
                    reportData.MoreParticipantAttributes = data.MoreParticipantAttributes;

                    reportDataList.Add(reportData);
                }

            }
            catch (Exception ex)
                {
                    Log.Error(ex, "Error in getting report data.");
                    throw;
            }
            var companyName = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyID).Select(x => x.COMPANYNAME).FirstOrDefault();

            var csvString = ConvertToCsv(batchNo, companyName, reportDataList);

            return csvString;
        }

        [Trace]
        public string ConvertToCsv(decimal batchNo, string companyName, List<RetirementEligibilityBatchReportData> reportDataList)
        {
            var csv = new StringBuilder();

            csv.AppendLine("Report Company : " + companyName);
            csv.AppendLine("Report Name : " + "Grant RE Batch Report");
            csv.AppendLine("Report Run Date : " + DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss tt"));
            csv.AppendLine("Batch No : " + batchNo);
            csv.AppendLine();

            if(reportDataList.Count > 0)
            {
                // Write column headers
                csv.AppendLine("Participant ID, Participant Name, Grant Number, Grant Type, Plan Name, RE Date, Rule ID, Last Update Date, " +
                    "Taxation RE Date, Taxation Rule ID, Last Update Date, Grant Date, Grant Holding (Years,Months,Days),  Birth Date, Age (Years,Months,Days)," +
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
            }
            else
            {
                csv.AppendLine("No Data Found!");
            }

            return csv.ToString();
        }
    }
}