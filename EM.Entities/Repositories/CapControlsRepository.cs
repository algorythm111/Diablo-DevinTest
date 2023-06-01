using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.BusinessLogic.CapControls;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Helpers;
using EM.Entities.Results;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using Z.EntityFramework.Plus;
using System.IO;
using NewRelic.Api.Agent;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.CapControls.OutcomeAnalysis;
using EM.BusinessLogic.CapControls.WaterfallAnalysis;
using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.Enum;
using static EM.BusinessLogic.CapControls.OutcomeAnalysis.OutcomeScenarioReportResult;
using EM.Utilities.Extensions;
using static EM.BusinessLogic.CapControls.PersonalOutcome;

namespace EM.Entities.Repositories
{
    public class CapControlsRepository : SessionInfoRepository, ICapControlsRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<CapControlsRepository>();
        private int _commandTimeout;
        private ReportScenarioDetail reportScenarioDetail = new ReportScenarioDetail();

        private Dictionary<string, Func<int, IList<ReportFilter>, object>> reportExecutors = new Dictionary<string, Func<int, IList<ReportFilter>, object>>();
        public const string ReturnValueParameterName = "@returnValue";

        private class ReportScenarioDetail
        {
            public DateTime exitDateForReport { get; set; }
            public char includePIUFilterValue { get; set; }
            public int scenarioIdForReport { get; set; }
            public decimal? investorBuyInValuePerShare { get; set; }
        }

        public CapControlsRepository(IOracleContext dbContext) : base(dbContext)
        {
            RegisterReportExecutors();
        }

        [Transaction]
        public string GetDeploymentContext(string keyName)
        {
            var result = context.EMS_APP_DEPLOYMENTS.FirstOrDefault(a => a.KEYNAME == keyName);
            return result == null ? string.Empty : result.KEYVALUE;
        }

        #region "Cap Controls Data Transfer"
        /// <summary>
        /// get the last update info
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public CapTableInfo GetLastUpdateInfo(int companyId)
        {
            var entity = (context.EMS_COMPANY_EXTENDED
                .Join(context.BS__EMS_USERS, company => new { A = company.LASTCAPANALYTICSUSERID },
                    user => new { A = (decimal?)user.USERID }, (company, user) => new { company, user })
                .Where(c => c.company.COMPANYID == companyId)
                .Select(a => new { LastRunTime = a.company.LASTCAPANALYTICSRUNTIME, LastRunLoginId = a.user.LOGINID })).FirstOrDefault();

            if (entity == null) return new CapTableInfo { LastRunTime = new DateTime(1900, 1, 1) };

            var capTableInfo = new CapTableInfo
            {
                LastRunTime = entity.LastRunTime ?? new DateTime(1900, 1, 1),
                LastRunLoginId = entity.LastRunLoginId
            };
            return capTableInfo;
        }

        /// <summary>
        /// update last date/user transfer
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        [Transaction]
        public ISaveResult UpdateCapAnalyticsRunDateTime(int companyId, int userId)
        {
            var result = new SaveResult();
            try
            {
                var entity = context.EMS_COMPANY_EXTENDED.First(x => x.COMPANYID == companyId);
                entity.LASTCAPANALYTICSRUNTIME = DateTime.Now;
                entity.LASTCAPANALYTICSUSERID = userId;
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating last cap analytics run date time and user");
                result.AddError("Unable to update last cap analytics run date time and user");
#if DEBUG
                Console.WriteLine("Failed to update Cap Table Analytics run Date Time and user for companyId: " + companyId);
#endif
            }
            return result;
        }

        [Transaction]
        public void ClearValidationData(int companyId)
        {
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    context.Database.ExecuteSqlCommand(
                        "delete from ems_data_validation_report where companyid=:companyid", companyId);
                    trans.Commit();

                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    Log.Error(ex, "Failed to delete validation data for companyId: {CompanyId}", companyId);
#if DEBUG
                    Console.WriteLine("Failed to delete validation data for companyId: " + companyId);
#endif
                }
            }
        }

        [Transaction]
        public List<InvestorDataObject> GetInvestorObjects(int companyId)
        {
            string inOpsCode = "equityholderlist";
            string inNVPString = "";
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inOpsCode", inOpsCode);
            var p3 = new OracleParameter("inNVPString", inNVPString);
            var p4 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_si_interface.getrequesteddata(incompanyid => :incompanyid,
                                                                inopscode => :inopscode,
                                                                innvpstring => :innvpstring,
                                                                outcursor => :outcursor);
                        end;";

            var result = new List<InvestorDataObject>();

            try
            {
                result = context.Database.SqlQuery<InvestorDataObject>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
#if DEBUG
                Console.WriteLine("Failed to get investors objects for companyId: " + companyId);
#endif
            }

            return result;
        }

        [Transaction]
        public List<CommonSeriesData> GetCommonSeries(int companyId)
        {
            string inOpsCode = "commonsecuritylist";
            string inNVPString = "";
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inOpsCode", inOpsCode);
            var p3 = new OracleParameter("inNVPString", inNVPString);
            var p4 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_si_interface.getrequesteddata(incompanyid => :incompanyid,
                                                                inopscode => :inopscode,
                                                                innvpstring => :innvpstring,
                                                                outcursor => :outcursor);
                        end;";

            var result = new List<CommonSeriesData>();

            try
            {
                result = context.Database.SqlQuery<CommonSeriesData>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
#if DEBUG
                Console.WriteLine("Failed to get common series objects for companyId: " + companyId);
#endif
            }

            return result;
        }

        [Transaction]
        public List<CommonOwnershipData> GetCommonOwnership(int companyId)
        {
            string inOpsCode = "securityownership";
            string inNVPString = "securitytype=c";
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inOpsCode", inOpsCode);
            var p3 = new OracleParameter("inNVPString", inNVPString);
            var p4 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_si_interface.getrequesteddata(incompanyid => :incompanyid,
                                                                inopscode => :inopscode,
                                                                innvpstring => :innvpstring,
                                                                outcursor => :outcursor);
                        end;";

            var result = new List<CommonOwnershipData>();

            try
            {
                result = context.Database.SqlQuery<CommonOwnershipData>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
#if DEBUG
                Console.WriteLine("Failed to get common ownership for companyId: " + companyId);
#endif
            }

            return result;
        }

        [Transaction]
        public List<WarrantPlanSeriesData> GetWarrantSeries(int companyId)
        {
            string inOpsCode = "warrantplanseries";
            string inNVPString = "";
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inOpsCode", inOpsCode);
            var p3 = new OracleParameter("inNVPString", inNVPString);
            var p4 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_si_interface.getrequesteddata(incompanyid => :incompanyid,
                                                                inopscode => :inopscode,
                                                                innvpstring => :innvpstring,
                                                                outcursor => :outcursor);
                        end;";

            var result = new List<WarrantPlanSeriesData>();

            try
            {
                result = context.Database.SqlQuery<WarrantPlanSeriesData>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
#if DEBUG
                Console.WriteLine("Failed to get warrant series for companyId: " + companyId);
#endif
            }

            return result;
        }

        [Transaction]
        public List<WarrantPlanOwnershipData> GetWarrantOwnership(int companyId)
        {
            string inOpsCode = "warrantplanownership";
            string inNVPString = "";
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inOpsCode", inOpsCode);
            var p3 = new OracleParameter("inNVPString", inNVPString);
            var p4 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_si_interface.getrequesteddata(incompanyid => :incompanyid,
                                                                inopscode => :inopscode,
                                                                innvpstring => :innvpstring,
                                                                outcursor => :outcursor);
                        end;";

            var result = new List<WarrantPlanOwnershipData>();

            try
            {
                result = context.Database.SqlQuery<WarrantPlanOwnershipData>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
#if DEBUG
                Console.WriteLine("Failed to get warrant ownership for companyId: " + companyId);
#endif
            }

            return result;
        }

        [Transaction]
        public List<WarrantPlanExerciseData> GetWarrantExercise(int companyId)
        {
            string inOpsCode = "warrantplanexercise";
            string inNVPString = "";
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inOpsCode", inOpsCode);
            var p3 = new OracleParameter("inNVPString", inNVPString);
            var p4 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_si_interface.getrequesteddata(incompanyid => :incompanyid,
                                                                inopscode => :inopscode,
                                                                innvpstring => :innvpstring,
                                                                outcursor => :outcursor);
                        end;";

            var result = new List<WarrantPlanExerciseData>();

            try
            {
                result = context.Database.SqlQuery<WarrantPlanExerciseData>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
#if DEBUG
                Console.WriteLine("Failed to get warrant exercises for companyId: " + companyId);
#endif
            }

            return result;
        }

        [Transaction]
        public List<OptionPlanSeriesData> GetOptionPlanSeries(int companyId)
        {
            string inOpsCode = "optionplanseries";
            string inNVPString = "";
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inOpsCode", inOpsCode);
            var p3 = new OracleParameter("inNVPString", inNVPString);
            var p4 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_si_interface.getrequesteddata(incompanyid => :incompanyid,
                                                                inopscode => :inopscode,
                                                                innvpstring => :innvpstring,
                                                                outcursor => :outcursor);
                        end;";

            var result = new List<OptionPlanSeriesData>();

            try
            {
                result = context.Database.SqlQuery<OptionPlanSeriesData>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
#if DEBUG
                Console.WriteLine("Failed to get option plan series for companyId: " + companyId);
#endif
            }

            return result;
        }

        [Transaction]
        public List<OptionPlanOwnershipData> GetOptionPlanOwnership(int companyId)
        {
            string inOpsCode = "optionplanownership";
            string inNVPString = "";
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inOpsCode", inOpsCode);
            var p3 = new OracleParameter("inNVPString", inNVPString);
            var p4 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_si_interface.getrequesteddata(incompanyid => :incompanyid,
                                                                inopscode => :inopscode,
                                                                innvpstring => :innvpstring,
                                                                outcursor => :outcursor);
                        end;";

            var result = new List<OptionPlanOwnershipData>();

            try
            {
                result = context.Database.SqlQuery<OptionPlanOwnershipData>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
#if DEBUG
                Console.WriteLine("Failed to get option plan ownership for companyId: " + companyId);
#endif
            }

            return result;
        }

        [Transaction]
        public List<OptionPlanExerciseData> GetOptionPlanExercises(int companyId)
        {
            string inOpsCode = "optionplanexercises";
            string inNVPString = "";
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inOpsCode", inOpsCode);
            var p3 = new OracleParameter("inNVPString", inNVPString);
            var p4 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_si_interface.getrequesteddata(incompanyid => :incompanyid,
                                                                inopscode => :inopscode,
                                                                innvpstring => :innvpstring,
                                                                outcursor => :outcursor);
                        end;";

            var result = new List<OptionPlanExerciseData>();

            try
            {
                result = context.Database.SqlQuery<OptionPlanExerciseData>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
#if DEBUG
                Console.WriteLine("Failed to get option plan exercises for companyId: " + companyId);
#endif
            }

            return result;
        }

        [Transaction]
        public List<PreferredConvertibleSeriesData> GetPreferredConvertibleSeries(int companyId)
        {
            string inOpsCode = "preferredsecuritylist";
            string inNVPString = "convertible=y";
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inOpsCode", inOpsCode);
            var p3 = new OracleParameter("inNVPString", inNVPString);
            var p4 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_si_interface.getrequesteddata(incompanyid => :incompanyid,
                                                                inopscode => :inopscode,
                                                                innvpstring => :innvpstring,
                                                                outcursor => :outcursor);
                        end;";

            var result = new List<PreferredConvertibleSeriesData>();

            try
            {
                result = context.Database.SqlQuery<PreferredConvertibleSeriesData>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
#if DEBUG
                Console.WriteLine("Failed to get preferred convertible series for companyId: " + companyId);
#endif
            }

            return result;
        }

        [Transaction]
        public List<PreferredNonConvertibleSeriesData> GetPreferredNonConvertibleSeries(int companyId)
        {
            string inOpsCode = "preferredsecuritylist";
            string inNVPString = "convertible=n";
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inOpsCode", inOpsCode);
            var p3 = new OracleParameter("inNVPString", inNVPString);
            var p4 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_si_interface.getrequesteddata(incompanyid => :incompanyid,
                                                                inopscode => :inopscode,
                                                                innvpstring => :innvpstring,
                                                                outcursor => :outcursor);
                        end;";

            var result = new List<PreferredNonConvertibleSeriesData>();

            try
            {
                result = context.Database.SqlQuery<PreferredNonConvertibleSeriesData>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
#if DEBUG
                Console.WriteLine("Failed to get preferred non convertible series for companyId: " + companyId);
#endif
            }

            return result;
        }

        [Transaction]
        public List<PreferredOwnershipData> GetPreferredOwnership(int companyId)
        {
            string inOpsCode = "securityownership";
            string inNVPString = "securitytype=p";
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inOpsCode", inOpsCode);
            var p3 = new OracleParameter("inNVPString", inNVPString);
            var p4 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_si_interface.getrequesteddata(incompanyid => :incompanyid,
                                                                inopscode => :inopscode,
                                                                innvpstring => :innvpstring,
                                                                outcursor => :outcursor);
                        end;";

            var result = new List<PreferredOwnershipData>();

            try
            {
                result = context.Database.SqlQuery<PreferredOwnershipData>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
#if DEBUG
                Console.WriteLine("Failed to get preferred ownership for companyId: " + companyId);
#endif
            }

            return result;
        }

        [Transaction]
        public List<VestingScheduleObjectData> GetVestingScheduleObjects(int companyId)
        {
            string inOpsCode = "vestingschedules";
            string inNVPString = "";
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inOpsCode", inOpsCode);
            var p3 = new OracleParameter("inNVPString", inNVPString);
            var p4 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_si_interface.getrequesteddata(incompanyid => :incompanyid,
                                                                inopscode => :inopscode,
                                                                innvpstring => :innvpstring,
                                                                outcursor => :outcursor);
                        end;";

            var result = new List<VestingScheduleObjectData>();

            try
            {
                result = context.Database.SqlQuery<VestingScheduleObjectData>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
#if DEBUG
                Console.WriteLine("Failed to get vesting schedules for companyId: " + companyId);
#endif
            }

            return result;
        }

        [Transaction]
        public List<SharesNotSent> GetSharesNotSent(int companyId)
        {
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_si_interface.GetDataDiscrepancies(incompanyid => :incompanyid,
                                                                outcursor => :outcursor);
                        end;";

            var result = new List<SharesNotSent>();

            try
            {
                result = context.Database.SqlQuery<SharesNotSent>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to get shares not sent for companyId: {CompanyId}", companyId);
#if DEBUG
                Console.WriteLine("Failed to get shares not sent for companyId: " + companyId, ex);
#endif
            }

            return result;
        }

        #endregion

        #region "Cap Analytics Reports"
        [Transaction]
        public List<BreakpointReport> GetBreakpointReport(int clientID, DateTime exitDate, string incProfitInterest, decimal? investorBuyInValue)
        {
            
            BreakPointsParams bpp = new BreakPointsParams();
            bpp.ClientID = clientID;
            bpp.ExitDate = exitDate;

            //New report parameters 
            reportScenarioDetail.exitDateForReport = exitDate;
            reportScenarioDetail.scenarioIdForReport = 0;
            reportScenarioDetail.includePIUFilterValue = string.IsNullOrEmpty(incProfitInterest) ? 'A' : Convert.ToChar(incProfitInterest);
            reportScenarioDetail.investorBuyInValuePerShare = investorBuyInValue;

            BreakPointsData bpd = new BreakPointsData(bpp, true, false, this);
            List<BreakpointReport> brList = (from rw in bpd.Results.AsEnumerable()
                                             select new BreakpointReport()
                                             {
                                                 EnterpriseValue = Convert.ToDecimal(rw["EV"]),
                                                 PricePerShare = Convert.ToDecimal(rw["PPS"]),
                                                 SeriesName = rw["SeriesName"].ToString(),
                                                 Description = rw["Description"].ToString(),
                                                 IsAPFApplied = rw["IsAPFApplied"] == DBNull.Value ? false : Convert.ToBoolean(rw["IsAPFApplied"]),
                                                 IsVestMultipleApplied = rw["IsVestMultipleApplied"] == DBNull.Value ? false : Convert.ToBoolean(rw["IsVestMultipleApplied"])
                                             }).ToList();

            return brList;
        }

        [Transaction]
        public PersonalOutcome GetPersonalOutcomeReport(int clientID, int scenarioId, bool showAll = false, List<string> investor = null, string incProfitInterest = "A")
        {
            List<int> investorList = new List<int>();
            if (investor != null && investor.Count > 0 && investor[0].ToLower() == "all")
            {
                var participantEntities = context.EMS_EQUITYHOLDERS.Where(x => x.COMPANYID == clientID).Select(x => new { participantId = x.EQUITYHOLDERID });
                foreach (var participant in participantEntities)
                {
                    investorList.Add(participant.participantId.ToInt());
                }
            }
            else if (investor != null && investor.Count > 0 && investor[0].ToLower() != "none")
            {
                investorList = investor.Select(x => Int32.Parse(x)).ToList();
            }

            //New report parameters 
            reportScenarioDetail.scenarioIdForReport = scenarioId;
            reportScenarioDetail.includePIUFilterValue = string.IsNullOrEmpty(incProfitInterest) == true? 'A' : incProfitInterest.ToCharArray()[0];

            PersonalOutcomeParentParams ppo = new PersonalOutcomeParentParams();

            ppo.ClientID = clientID;
            ppo.ScenarioID = scenarioId;
            ppo.ShowAll = showAll;
            ppo.AffiliateID = 0;

            ppo.LoadParams();

            PersonalOutcomeData data = new PersonalOutcomeData(ppo, false, this);

            var po = MapRawToBusinessObject(data, showAll, investorList);

            return po;
        }

        private PersonalOutcome MapRawToBusinessObject(PersonalOutcomeData raw, bool showAll, List<int> selectedInvestors)
        {
            PersonalOutcome report = new PersonalOutcome();

            report.CompanyName = raw.wiCalc.ClientData.v_cc_clientData?.First().Name;
            report.ScenarioName = raw.wiCalc.ScenarioName;

            raw.ParentList.ForEach(i =>
            {
                if ((selectedInvestors == null || selectedInvestors.Count == 0 ||
                     selectedInvestors.FindAll(k => k == i.AffiliateID).Count > 0)
                    && (showAll == true || i.ControlSummary.Count > 0))
                {
                    InvestorDTO investor = new InvestorDTO();

                    investor.investorInfo =
                        new PersonalOutcome.InvestorInformation(i.InvestorName, "", "", "", "", "", "", "", "");
                    investor.closingInfo = new ClosingInformation(raw.wiCalc.ExitDate, raw.wiCalc.EnterpriseValue,
                        raw.wiCalc.DistE, raw.wiCalc.PricePerCommonShare);

                    foreach (var c in i.ControlSummary)
                    {
                        SummaryDTO summary = new SummaryDTO(c.SeriesName, c.Shares, c.Proceeds, c.CostBasis);
                        investor.SummaryList.Add(summary);
                    }

                    if (i.ControlSummary.Count > 0)
                    {
                        SummaryDTO summary = new SummaryDTO("Totals", i.InvShares, i.InvProceeds, i.InvCostBasis);
                        investor.SummaryList.Add(summary);
                    }

                    foreach (var d in i.lstAffList)
                    {

                        if (d.Carveout.Count > 0)
                        {
                            CarveOutDTO closingtotal = new CarveOutDTO(d.Carveout.First().SeriesID, "Total", "", 0);
                            foreach (var e in d.Carveout)
                            {
                                CarveOutDTO f = new CarveOutDTO(e.SeriesID, e.Name, e.Method, e.Proceeds);
                                investor.CarveOutList.Add(f);
                                closingtotal.Proceeds += e.Proceeds;
                            }

                            investor.TotalList.AddRange(investor.CarveOutList
                                .GroupBy(l => l.CarveOutName)
                                .Select(cl => new TotalDTO(cl.First().CarveOutName, 0, cl.Sum(p => p.Proceeds), 0))
                                .ToList());

                            investor.CarveOutList.Add(closingtotal);
                        }

                        if (d.CommonDetail.Count > 0)
                        {
                            CommonDTO commonTotal = new CommonDTO();
                            commonTotal.Name = "Totals";
                            commonTotal.Id = PersonalOutcome.GetNumbers(d.CommonDetail.First().SeriesID).ToInt();

                            foreach (var e in d.CommonDetail)
                            {
                                CommonDTO f = new CommonDTO(e);
                                investor.CommonList.Add(f);

                                commonTotal.Proceeds += f.Proceeds;
                                commonTotal.CostBasis += f.CostBasis;
                                commonTotal.SharesIssued += f.SharesIssued;
                            }

                            //Need to exclude this currently because it is causing duplicate records in TotalDTO
                            //History-  it would be better to change the DTO's to return multiple lists for each section with their own totals; however, it will 
                            //          require the UI for the report to be changed to display multiple lists of each DTO rather than the single DTO.  If it is
                            //          decided to separate all the sections into individual tables, it might be better to fix the DTO and removed the use of this
                            //          TotalDTO
                            /*investor.TotalList.AddRange(investor.CommonList
                                .GroupBy(l => l.Name)
                                .Select(cl => new TotalDTO(cl.First().Name, cl.Sum(s => s.SharesIssued), cl.Sum(p => p.Proceeds), cl.Sum(cb => cb.CostBasis)))
                                .ToList());
                            */
                            commonTotal.CalcedReturn =
                                PersonalOutcome.CalcReturn(commonTotal.CostBasis, commonTotal.Proceeds);
                            investor.CommonList.Add(commonTotal);
                        }

                        if (d.RestrictDetail.Count > 0)
                        {
                            RestrictDTO restrictTotal = new RestrictDTO();
                            restrictTotal.Name = "Totals";
                            restrictTotal.Id = PersonalOutcome.GetNumbers(d.RestrictDetail.First().SeriesID).ToInt();

                            foreach (var e in d.RestrictDetail)
                            {
                                RestrictDTO f = new RestrictDTO(e);
                                investor.RestrictList.Add(f);

                                restrictTotal.Proceeds += f.Proceeds;
                                restrictTotal.CostBasis += f.CostBasis;
                                restrictTotal.SharesIssued += f.SharesIssued;
                            }

                            investor.TotalList.AddRange(investor.RestrictList
                                .GroupBy(l => l.Name)
                                .Select(cl => new TotalDTO(cl.First().Name, cl.Sum(s => s.SharesIssued), cl.Sum(p => p.Proceeds), cl.Sum(cb => cb.CostBasis)))
                                .ToList());

                            restrictTotal.CalcedReturn =
                                PersonalOutcome.CalcReturn(restrictTotal.CostBasis, restrictTotal.Proceeds);
                            investor.RestrictList.Add(restrictTotal);
                        }

                        if (d.ExDetail.Count > 0)
                        {
                            ExerciseDTO exercisetotal = new ExerciseDTO();
                            exercisetotal.Name = "Totals";
                            exercisetotal.Id = PersonalOutcome.GetNumbers(d.ExDetail.First().SeriesID).ToInt();

                            foreach (var e in d.ExDetail)
                            {
                                ExerciseDTO f = new ExerciseDTO(e);
                                investor.ExerciseList.Add(f);

                                exercisetotal.Proceeds += e.Proceeds;
                                exercisetotal.CostBasis += e.CostBasis;
                                exercisetotal.ExercisedCurrently += e.ExCurrently;
                                exercisetotal.ExercisedPreviously += e.ExPrevious;
                                exercisetotal.Issued += e.Issued;
                                exercisetotal.Vested += e.Available;
                                if (e.IsAPFApplied && !investor.IsAPFAppliedOnAnyExercise) investor.IsAPFAppliedOnAnyExercise = true;
                            }

                            investor.TotalList.AddRange(investor.ExerciseList
                                .GroupBy(l => l.Name)
                                .Select(cl => new TotalDTO(cl.First().Name, cl.Sum(s => s.Issued), cl.Sum(p => p.Proceeds), cl.Sum(cb => cb.CostBasis))
                                {
                                    ExercisedCurrently = cl.Sum(ec => ec.ExercisedCurrently),
                                    ExercisedPreviously = cl.Sum(ep => ep.ExercisedPreviously),
                                    Vested = cl.Sum(cb => cb.CostBasis)
                                })
                                .ToList());

                            exercisetotal.CalcedReturn =
                                PersonalOutcome.CalcReturn(exercisetotal.CostBasis, exercisetotal.Proceeds);
                            investor.ExerciseList.Add(exercisetotal);
                        }

                        if (d.ExConDetail.Count > 0)
                        {
                            ConvertibleDTO convertibleTotal = new ConvertibleDTO();
                            convertibleTotal.Name = "Totals";
                            convertibleTotal.Id = PersonalOutcome.GetNumbers(d.ExConDetail.First().SeriesID).ToInt();

                            foreach (var e in d.ExConDetail)
                            {
                                ConvertibleDTO f = new ConvertibleDTO(e);
                                investor.ConvertableList.Add(f);

                                convertibleTotal.Issued += e.Issued;
                                convertibleTotal.Principal += e.Principal;
                                convertibleTotal.AccruedInterest += e.Interest;
                                convertibleTotal.AsConvertedShares += e.AsConvert;
                                convertibleTotal.Proceeds += e.Proceeds;
                                convertibleTotal.CostBasis += e.CostBasis;
                            }

                            investor.TotalList.AddRange(investor.ConvertableList
                                .GroupBy(l => l.Name)
                                .Select(cl => new TotalDTO(cl.First().Name, cl.Sum(s => s.Issued), cl.Sum(p => p.Proceeds), cl.Sum(cb => cb.CostBasis))
                                {
                                    Principal = cl.Sum(pr => pr.Principal),
                                    AccruedInterest = cl.Sum(ai => ai.AccruedInterest),
                                    AsConvertedShares = cl.Sum(ac => ac.AsConvertedShares)
                                })
                                .ToList());

                            convertibleTotal.CalcedReturn =
                                PersonalOutcome.CalcReturn(convertibleTotal.CostBasis, convertibleTotal.Proceeds);
                            investor.ConvertableList.Add(convertibleTotal);
                        }

                        if (d.PrefDetail.Count > 0)
                        {
                            PreferredDTO preferredTotal = new PreferredDTO();
                            preferredTotal.Name = "Totals";
                            preferredTotal.Id = PersonalOutcome.GetNumbers(d.PrefDetail.First().SeriesID).ToInt();

                            foreach (var e in d.PrefDetail)
                            {
                                PreferredDTO f = new PreferredDTO(e);
                                investor.PreferredList.Add(f);

                                preferredTotal.Issued += e.OptCommonShares;
                                preferredTotal.Proceeds += e.OptTotal;
                                preferredTotal.CostBasis += e.CostBasis;
                            }

                            investor.TotalList.AddRange(investor.PreferredList
                                .GroupBy(l => l.Name)
                                .Select(cl => new TotalDTO(cl.First().Name, cl.Sum(s => s.Issued), cl.Sum(p => p.Proceeds), cl.Sum(cb => cb.CostBasis)))
                                .ToList());

                            preferredTotal.CalcedReturn =
                                PersonalOutcome.CalcReturn(preferredTotal.CostBasis, preferredTotal.Proceeds);
                            investor.PreferredList.Add(preferredTotal);
                        }

                        if (d.SarsDetail.Count > 0)
                        {
                            SARDTO sarTotal = new SARDTO();
                            sarTotal.Name = "Totals";
                            sarTotal.Id = PersonalOutcome.GetNumbers(d.SarsDetail.First().SeriesID).ToInt();

                            foreach (var e in d.SarsDetail)
                            {
                                SARDTO f = new SARDTO(e);
                                investor.SARList.Add(f);

                                sarTotal.SharesGranted = e.Issued;
                                sarTotal.Vested = e.Available;
                                sarTotal.Exercisable = e.Available;
                                sarTotal.CostBasis = e.CostBasis;
                                sarTotal.Proceeds = e.Proceeds;
                            }

                            investor.TotalList.AddRange(investor.SARList
                                .GroupBy(l => l.Name)
                                .Select(cl => new TotalDTO(cl.First().Name, cl.Sum(s => s.SharesGranted), cl.Sum(p => p.Proceeds), cl.Sum(cb => cb.CostBasis)))
                                .ToList());

                            sarTotal.CalcedReturn =
                                PersonalOutcome.CalcReturn(sarTotal.CostBasis, sarTotal.Proceeds);
                            investor.SARList.Add(sarTotal);
                        }



                        //foreach (var e in d.RestrictDetail)
                        //{
                        //    OptionPlanDTO f = new OptionPlanDTO(e.SeriesDisplayName, e.IssueDate, e.Common, e.BasePrefPrice, e.PricePerUnit, e.CcpCommonShares, e.CostBasis, "Y");
                        //    investorList.OptionPlanList.Add(f);
                        //}

                        //foreach (var e in d.ExConDetail)
                        //{
                        //    SAFEDTO f = new SAFEDTO(e.SeriesDisplayName, e.IssueDate, e.Common, e.BasePrefPrice, e.PricePerUnit, e.CcpCommonShares, e.CostBasis, "Y");
                        //    investorList.SAFEList.Add(f);
                        //}
                    }


                    ////ADDING DUMMY DATA FOR QA-ARRT 1
                    //if (raw.wiCalc.ClientData.ClientId == 154308)
                    //{
                    //    SARDTO e = new SARDTO("Dummy SAR", Convert.ToDateTime("1 /1/2021"), 100, 2, 50, 50, 1000,
                    //        2000,
                    //        "2x");
                    //    e.Id = 999998;
                    //    investor.SARList.Add(e);

                    //    SummaryDTO summary = new SummaryDTO(e.Name, e.SharesGranted, e.Proceeds, e.CostBasis);
                    //    investor.SummaryList.Add(summary);

                    //    e.Name = "Totals";
                    //    investor.SARList.Add(e);



                    //    PreferredDTO f = new PreferredDTO("Dummy Preferred Stock Convertible Series A",
                    //        Convert.ToDateTime("12/31/2021"), 1000, Convert.ToDecimal("1.25"),
                    //        "Convert and Participate",
                    //        52993, 1000, "53x");
                    //    f.Id = 9999999;
                    //    investor.PreferredList.Add(f);

                    //    summary = new SummaryDTO(f.Name, f.Issued, f.Proceeds, f.CostBasis);
                    //    investor.SummaryList.Add(summary);

                    //    f.Name = "Totals";
                    //    investor.PreferredList.Add(f);
                    //}

                    report.InvestorList.Add(investor);
                }
            });

            return report;
        }


        [Transaction]
        public List<OutcomeAnalysisSelection> GetOutcomeAnalysisSelection(int clientID, Guid userID)
        {

            List<OutcomeAnalysisSelection> oaList = new List<OutcomeAnalysisSelection>();
            oaList.Add(new OutcomeAnalysisSelection(25008, 18549, Guid.Parse("5604a4ee-3172-43a8-b9e7-ddb5f729db10"), "$100MM Exit", DateTime.Parse("4/1/2020 13:24"), DateTime.Parse("04/01/2020 1:24PM"),
                                                    DateTime.Parse("9/16/2020 8:19"), DateTime.Parse("09 / 16 / 2020 8:19AM"), -1, 0, "j000505", "j000505", "Private", true, false, false,
                                                    100000000, DateTime.Parse("4/1/2020 0:00"), DateTime.Parse("4/1/2020"), "No", "No", true));
            oaList.Add(new OutcomeAnalysisSelection(25008, 18583, Guid.Parse("6a274f06-f686-4750-8123-feae55eda3bb"), "$10MM value", DateTime.Parse("9/22/2020 8:16"), DateTime.Parse("09/22/2020 8:16AM"),
                                                    DateTime.Parse("9/22/2020 8:16"), DateTime.Parse("09 / 22 / 2020 8:16AM"), -1, 0, "j000505", "j000505", "Private", true, false, false,
                                                    10000000, DateTime.Parse("4/1/2020 0:00"), DateTime.Parse("4 / 1 / 2020"), "No", "No", true));
            oaList.Add(new OutcomeAnalysisSelection(25008, 18578, Guid.Parse("c78235cc-c9b6-4389-ae29-39e5ab69441e"), "$40 MM", DateTime.Parse("9/16/2020 12:21"), DateTime.Parse("09/16/2020 12:21PM"),
                                                    DateTime.Parse("9/16/2020 12:21"), DateTime.Parse("09 / 16 / 2020 12:21PM"), -1, 0, "j000505", "j000505", "Private", true, false, false,
                                                    40000000, DateTime.Parse("4/1/2020 0:00"), DateTime.Parse("4 / 1 / 2020"), "No", "No", true));
            oaList.Add(new OutcomeAnalysisSelection(25008, 18579, Guid.Parse("5b0ffa04-31c6-4552-877d-e30d89136544"), "41948980", DateTime.Parse("9/16/2020 12:43"), DateTime.Parse("09/16/2020 12:43PM"),
                                                    DateTime.Parse("9/16/2020 12:44"), DateTime.Parse("09 / 16 / 2020 12:44PM"), -1, 0, "j000505", "j000505", "Private", true, false, false,
                                                    41948981, DateTime.Parse("4/1/2020 0:00"), DateTime.Parse("4 / 1 / 2020"), "No", "No", true));
            oaList.Add(new OutcomeAnalysisSelection(25008, 18576, Guid.Parse("24fc1f2d-a223-4556-9b3f-7a79ed1d3cd5"), "Example scenario", DateTime.Parse("9/8/2020 9:15"), DateTime.Parse("09/08/2020 9:15AM"),
                                                    DateTime.Parse("9/8/2020 9:15"), DateTime.Parse("09 / 08 / 2020 9:15AM"), -1, 0, "j000505", "j000505", "User Defined", false, false, false,
                                                    125000000, DateTime.Parse("12/31/2020 0:00"), DateTime.Parse("12 / 31 / 2020"), "No", "No", false));


            return oaList;
        }


        [Transaction]
        public List<WaterfallAnalysis> GetWaterfalAnalysis()
        {

            List<WaterfallAnalysis> wfAnalysis = new List<WaterfallAnalysis>();

            //string filePath = Directory.GetCurrentDirectory();

            //string wfString = File.ReadAllText(filePath + @"/waterfallanalysis.json");

            //wfAnalysis = JsonConvert.DeserializeObject<List<WaterfallAnalysis>>(wfString);

            var seriesNames = new[]
            {
                "Common Stock",
                "Series A",
                "Series B",
                "Series C"
            };

            wfAnalysis = seriesNames.Select(name => new WaterfallAnalysis()
            {
                SeriesName = name,
                SeriesData = new List<SeriesData>()
            }).ToList();

            var rnd = new Random();
            foreach (var item in wfAnalysis)
            {
                for (var i = 0; i < 50; i++)
                {
                    var enterpriseValue = rnd.Next() + rnd.NextDouble();
                    item.SeriesData.Add(new SeriesData()
                    {
                        Outcome = i * 1000000,
                        EnterpriseValue = enterpriseValue.ToDecimal()
                    });
                }
            }

            return wfAnalysis;
        }

        [Transaction]
        public string GetReportJsonData(string reportCode, int companyId, List<ReportFilter> filters)
        {
            string reportJsonData = null;
            if (reportExecutors.ContainsKey(reportCode))
            {
                var reportData = reportExecutors[reportCode](companyId, filters);
                    reportJsonData = JsonConvert.SerializeObject(reportData);
            }
            return reportJsonData;
        }

        [Trace]
        private void RegisterReportExecutors()
        {
            reportExecutors["PIU_EXIT_TABLE_SUMMARY"] = (companyId, filters) => GetPIUExitReport(companyId, DateTime.Parse(filters.First(x => x.FilterCode == "ReportDateRange").ReportFilterItems.Last().Value),
                filters.FirstOrDefault(item => item.FilterCode == "IncProfitInterest")?.ReportFilterItems[0].Id, filters.FirstOrDefault(item => item.FilterCode == "IncludeSeedCapitalIssuances" && item.ReportFilterItems.Count > 0)?.ReportFilterItems[0].Id, true);
            reportExecutors["PIU_EXIT_TABLE_DETAIL"] = (companyId, filters) => GetPIUExitReport(companyId, DateTime.Parse(filters.First(x => x.FilterCode == "ReportDateRange").ReportFilterItems.Last().Value),
                filters.FirstOrDefault(item => item.FilterCode == "IncProfitInterest")?.ReportFilterItems[0].Id, filters.FirstOrDefault(item => item.FilterCode == "IncludeSeedCapitalIssuances" && item.ReportFilterItems.Count > 0)?.ReportFilterItems[0].Id, false);
            reportExecutors["Break_Point_Analyzer"] = (companyId, filters) => GetBreakpointReport(companyId, 
                DateTime.Parse(filters.First(x => x.FilterCode == "ReportDateRange").ReportFilterItems.Last().Value),
                filters.FirstOrDefault(item => item.FilterCode == "IncProfitInterest")?.ReportFilterItems[0].Id,
                filters.FirstOrDefault(item => item.FilterCode == "ApplyInvestorBuyInValue")?.ReportFilterItems[0].Value.ToDecimal());
            reportExecutors["Personal_Outcome_Analysis"] = (companyId, filters) => GetPersonalOutcomeReport(companyId,
                Int32.Parse(filters.FirstOrDefault(item => item.FilterCode == "OutcomeScenario").ReportFilterItems[0].Id),
                filters.FirstOrDefault(item => item.FilterCode == "ShowOwnershipWithZeroProceeds").ReportFilterItems[0].Value == "true",
                filters.FirstOrDefault(item => item.FilterCode == "Participants").ReportFilterItems.Select(x => x.Id).ToList(),
                filters.FirstOrDefault(item => item.FilterCode == "IncProfitInterest")?.ReportFilterItems[0].Id);
            reportExecutors["Outcome_Scenarios"] = (companyId, filters) => GetOutcomeScenario(companyId, filters);
            reportExecutors["Waterfall_Analysis"] = ExecuteWaterfalAnalysisReport;
        }

        [Transaction]
        public PIUExitReport GetPIUExitReport(int companyId, DateTime exitDate, string incProfitInterest = "Y", string incSeedCapital = "Y", bool summary = false)
        {
            var piuExitRaw = context.Database.SqlQuery<PIUExitRaw>(
                @"begin SP_EMS_RPT_PIU_EXIT(p_companyid => :COMPANYID, p_rptenddate =>:REPORTTODATE, p_includePIU => :IncludePIU, p_isSummary =>:IsSummary, p_includeSeed => :IncludeSeed, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("REPORTTODATE", exitDate.Date),
                    new OracleParameter("IncludePIU", incProfitInterest),
                    new OracleParameter("IsSummary", summary?"Y":"N"),
                    new OracleParameter("IncludeSeed", incSeedCapital == null?"Y":incSeedCapital),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();

            var piuExit = MapRawToBusinessObject(piuExitRaw);
            return piuExit;
        }

        private PIUExitReport MapRawToBusinessObject(List<PIUExitRaw> raw)
        {
            PIUExitReport report = new PIUExitReport();

            PIUExitRaw header = raw.Find(x => x.report_row == 18);
            PIUExitRaw totals = raw.Find(x => x.report_row == 19);
            var reportdata = raw.FindAll(x => x.report_row >= 20);

            Dictionary<string, string> headerKey = new Dictionary<string, string>();

            decimal max = header.max_col;

            for (int i = 1; i <= max; i++)
            {
                string headertext = header.GetType().GetProperty("COL" + i).GetValue(header, null).ToString();
                string totaltext = totals != null ? totals.GetType().GetProperty("COL" + i).GetValue(totals, null)?.ToString() : "";

                if (headertext.Contains("Common_"))
                {
                    string newheadertext = headertext.Replace("Common_", "Common");
                    int c = headerKey.Where(x => x.Key == newheadertext || x.Key.StartsWith(newheadertext + " (")).Count();
                    headerKey.Add(headertext.Replace("Common_", "Common") + (c > 0 ? " (" + (c + 1) + ")" : "").ToString(), "Common");
                }
                else if (headertext.Contains("Preferred_"))
                {
                    string newheadertext = headertext.Replace("Preferred_", "Preferred");
                    int c = headerKey.Where(x => x.Key == newheadertext || x.Key.StartsWith(newheadertext + " (")).Count();

                    headerKey.Add(newheadertext + (c > 0 ? " (" + (c + 1) + ")" : "").ToString(), "Preferred");
                }
                else if (headertext.Contains("OwnershipAtTrigger_"))
                    headerKey.Add(headertext.Replace("OwnershipAtTrigger_ VestTrigger_", "Ownership At "), "OwnershipAtTrigger");
                else if (headertext.Contains("VestTrigger_"))
                    headerKey.Add(headertext.Replace("VestTrigger_", ""), "VestTrigger");
                else if (headertext == "PricePerShare") headerKey.Add("Price Per Share", "PricePerShare");
                else if (headertext == "TimeBasedPIU") headerKey.Add("Time-Based PIUs", "TimeBasedPIU");
                else if (headertext == "PerformancePIU") headerKey.Add("Performance-Based PIUs", "PerformancePIU");
                else if (headertext == "SeedCapital") headerKey.Add("Seed Capital", "SeedCapital");
                else if (headertext == "TotalIssued") headerKey.Add("Total Issued", "TotalIssued");
                else if (headertext == "CommonOwnership") headerKey.Add("Common Ownership", "CommonOwnership");
                else if (headertext == "CommonWithConvertible") headerKey.Add("Common With Convertible", "CommonWithConvertible");
                else if (headertext == "OwnershipWithPerformancePIU")
                    headerKey.Add("Ownership With Performance PIUs", "OwnershipWithPerformancePIU");
                else
                    headerKey.Add(headertext, headertext);
                ;
                report.ColumnHeaders.Add(headerKey.ElementAt(i - 1).Key);
                report.ColumnTotals.Add(headerKey.ElementAt(i - 1).Key, ConversionExtensions.ToDouble(totaltext));
            }

            reportdata.ForEach(
                delegate (PIUExitRaw dataRow)
                {
                    PIUExitDataRow person = new PIUExitDataRow();

                    for (int i = 1; i <= headerKey.Count; i++)
                    {
                        string celldata = dataRow.GetType().GetProperty("COL" + i).GetValue(dataRow, null)?.ToString();

                        switch (headerKey.ElementAt(i - 1).Value)
                        {
                            case "Name":
                                person.FinancialSponsor = celldata.Contains(" (*)");
                                person.Name = celldata.Replace(" (*)", "");
                                break;
                            case "Common":
                                person.Common.Add(headerKey.ElementAt(i - 1).Key, ConversionExtensions.ToDouble(celldata));
                                break;
                            case "Preferred":
                                person.Preferred.Add(headerKey.ElementAt(i - 1).Key, ConversionExtensions.ToDouble(celldata));
                                break;
                            case "VestTrigger":
                                person.VestTrigger.Add(headerKey.ElementAt(i - 1).Key, ConversionExtensions.ToDouble(celldata));
                                break;
                            case "OwnershipAtTrigger":
                                person.OwnershipAtTrigger.Add(headerKey.ElementAt(i - 1).Key, ConversionExtensions.ToDouble(celldata));
                                break;
                            //case "PricePerShare":
                            //    person.PricePerShare = ConversionExtensions.ToDouble(celldata);
                            //    break;
                            //case "TimeBasedPIU":
                            //    person.TimeBasedPIU = ConversionExtensions.ToDouble(celldata);
                            //    break;
                            //case "PerformancePIU":
                            //    person.PerformancePIU = ConversionExtensions.ToDouble(celldata);
                            //    break;
                            //case "TotalIssued":
                            //    person.TotalIssued = ConversionExtensions.ToDouble(celldata);
                            //    break;
                            //case "CommonOwnership":
                            //    person.CommonOwnership = ConversionExtensions.ToDouble(celldata);
                            //    break;
                            //case "CommonWithConvertible":
                            //    person.CommonWithConvertible = ConversionExtensions.ToDouble(celldata);
                            //    break;
                            //case "OwnershipWithPerformancePIU":
                            //    person.OwnershipWithPerformancePIU = ConversionExtensions.ToDouble(celldata);
                            //    break;
                            default:
                                if (celldata.IsNumeric())
                                    person.GetType().GetProperty(headerKey.ElementAt(i - 1).Value).SetValue(person, ConversionExtensions.ToDouble(celldata));
                                else
                                    person.GetType().GetProperty(headerKey.ElementAt(i - 1).Value).SetValue(person, celldata);
                                break;
                        }
                    }

                    report.ReportData.Add(person);
                });

            return report;
        }

        [Transaction]
        public OutcomeScenarioReportResult GetOutcomeScenario(int companyId, IList<ReportFilter> filters)
        {
            var outcomeScenario = filters.FirstOrDefault(item => item.FilterCode == "OutcomeScenarios");
            var includeProfitInterestUnits = filters.FirstOrDefault(item => item.FilterCode == "IncProfitInterest")?.ReportFilterItems[0].Id;
            reportScenarioDetail.includePIUFilterValue = includeProfitInterestUnits == null ? 'A' : Convert.ToChar(includeProfitInterestUnits);
            if (outcomeScenario.ReportFilterItems.Count() > 0)
            {
                reportScenarioDetail.scenarioIdForReport = Int32.Parse(outcomeScenario.ReportFilterItems[0].Value);                
                return new OutcomeScenarioReportResult(companyId,Int32.Parse(outcomeScenario.ReportFilterItems[0].Value), this);
            }
            else
            {
                var enterpriseValue = filters.FirstOrDefault(item => item.FilterCode == "EnterpriseValue").ReportFilterItems[0].Value;
                var exitDate = filters.FirstOrDefault(item => item.FilterCode == "ExitDate").ReportFilterItems[0].Value;
                reportScenarioDetail.exitDateForReport = DateTimeOffset.Parse(exitDate).UtcDateTime;
                return new OutcomeScenarioReportResult(companyId, decimal.Parse(enterpriseValue), DateTimeOffset.Parse(exitDate).UtcDateTime, this);
            }
        }

        [Transaction]
        public OutcomeScenarioReportResult GetOutcomeScenarioReport_HardcodedData()
        {
            var osCalc = new OutcomeScenarioReportResult();
            var scenario = new OutcomeScenarioForReports();
            scenario.Description = "Test Outcome Scenario";
            scenario.EnterpriseValue = 10000000M;
            scenario.CloseDate = Convert.ToDateTime("12/12/2025");
            osCalc.Scenario = scenario;

            var posAdjs = new List<Adjustment>();
            var posAdj = new Adjustment();
            posAdj.Description = "Cash in Bank";
            posAdj.AdjustmentAmount = 200000M;
            posAdjs.Add(posAdj);

            var posAdj1 = new Adjustment();
            posAdj1.Description = "Repayment to loan";
            posAdj1.AdjustmentAmount = 0;
            posAdjs.Add(posAdj1);

            var posAdjT = new Adjustment();
            posAdjT.Description = "Total";
            posAdjT.AdjustmentAmount = 200000M;
            posAdjs.Add(posAdjT);
            osCalc.PositiveAdjustments = posAdjs;

            var negAdjs = new List<Adjustment>();
            var negAdj = new Adjustment();
            negAdj.Description = "Attorney fees";
            negAdj.AdjustmentAmount = 50000M;
            negAdjs.Add(negAdj);

            var negAdj1 = new Adjustment();
            negAdj1.Description = "Broker Fees";
            negAdj1.AdjustmentAmount = 0;
            negAdjs.Add(negAdj1);

            var negAdjT = new Adjustment();
            negAdjT.Description = "Total";
            negAdjT.AdjustmentAmount = 50000M;
            negAdjs.Add(negAdjT);
            osCalc.NegativeAdjustments = negAdjs;
            osCalc.TotalPositiveAdjuments = 200000M;
            osCalc.TotalNegativeAdjuments = 50000M;

            var distEq = new Dictionary<string, decimal>();
            distEq.Add("Enterprise Value", 10000000M);
            distEq.Add("Plus Positive Adjustments", 200000M);
            distEq.Add("Less Negative Adjustments", -50000M);
            distEq.Add("Plus Proceeds from Common Option Exercise", 250000M);
            distEq.Add("Plus Proceeds from Common Warrant Exercise", 500M);
            distEq.Add("Total", 10000000M + 200000M - 50000M + 250000M + 500M);
            osCalc.DistributableEquityTable = distEq;

            var COs = new List<CarveOutAdjustment>();
            var CO = new CarveOutAdjustment();
            CO.carveOutName = "Test Carve-Out 1";
            CO.carveOutDescription = "Fixed Carve-Out";
            CO.carveOutAmount = 2510000M;
            CO.carveOutAllocation = 0;
            COs.Add(CO);

            var COT = new CarveOutAdjustment();
            COT.carveOutName = "Total";
            COT.carveOutDescription = "";
            COT.carveOutAmount = 2510000M;
            COT.carveOutAllocation = 0;
            COs.Add(COT);
            osCalc.CarveOutAdjustmentsToEVTable = COs;

            var PSAs = new List<PreferredStockAnalysis>();
            var PSA = new PreferredStockAnalysis();
            PSA.SeriesDisplayName = "Series B Preferred Stock (2 Issuances)";
            PSA.RedemptionDividend = 0;
            PSA.RedemptionBasePreference = 0;
            PSA.RedemptionTotal = 0;
            PSA.LpDividends = 0;
            PSA.LpBasePreference = 2062500M;
            PSA.LpTotal = 2062500M;
            PSA.CcpCommonProrata = 1794888M;
            PSA.CcpDividends = 0;
            PSA.CcpBasePreference = 0;
            PSA.CcpTotal = 1794888M;
            PSAs.Add(PSA);
            osCalc.PreferredStockAnalysisTable = PSAs;

            var PSA1 = new PreferredStockAnalysis();
            PSA1.SeriesDisplayName = "Series A Preferred Stock  (3 issuances)";
            PSA1.RedemptionDividend = 0;
            PSA1.RedemptionBasePreference = 0;
            PSA1.RedemptionTotal = 0;
            PSA1.LpDividends = 844397M;
            PSA1.LpBasePreference = 1687500M;
            PSA1.LpTotal = 2531897M;
            PSA1.CcpCommonProrata = 2937090M;
            PSA1.CcpDividends = 844397M;
            PSA1.CcpBasePreference = 0;
            PSA1.CcpTotal = 3781487M;
            PSAs.Add(PSA1);
            osCalc.PreferredStockAnalysisTable = PSAs;

            var PSDs = new List<PreferredStockDecisionResults>();
            var PSD = new PreferredStockDecisionResults();
            PSD.SeriesName = "Series B Preferred Stock";
            PSD.OptimalDecision = "Liquidation";
            PSD.CommonShares = 0;
            PSD.Outcome = 2062000M;
            PSDs.Add(PSD);

            var PSD1 = new PreferredStockDecisionResults();
            PSD1.SeriesName = "Series A Preferred Stock";
            PSD1.OptimalDecision = "Convert";
            PSD1.CommonShares = 2250000M;
            PSD1.Outcome = 3781487M;
            PSDs.Add(PSD1);

            var PSDT = new PreferredStockDecisionResults();
            PSDT.SeriesName = "TOTAL PREFERRED PAYOUTS";
            PSDT.OptimalDecision = "";
            PSDT.CommonShares = 2250000M;
            PSDT.Outcome = 5974524M;
            PSDs.Add(PSDT);
            osCalc.PreferredStockDecisionResultsTable = PSDs;

            var optProceeds = new List<ProceedSecurities>();
            var opt = new ProceedSecurities();
            opt.ProceedsName = ".25 Options";
            opt.Exercisable = 1000000M;
            opt.Exercised = 1000000M;
            opt.ExerciseProceeds = 250000M;
            optProceeds.Add(opt);

            var optT = new ProceedSecurities();
            optT.ProceedsName = "TOTAL PROCEEDS";
            optT.Exercisable = 1000000M;
            optT.Exercised = 1000000M;
            optT.ExerciseProceeds = 250000M;
            optProceeds.Add(optT);
            osCalc.ProceedsFromOptions = optProceeds;

            var warProceeds = new List<ProceedSecurities>();
            var war = new ProceedSecurities();
            war.ProceedsName = ".01";
            war.Exercisable = 50000M; //This is Warrants Available Column
            war.Exercised = 50000M;
            war.ExerciseProceeds = 500M;
            warProceeds.Add(war);

            var warT = new ProceedSecurities();
            warT.ProceedsName = "TOTAL PROCEEDS";
            warT.Exercisable = 50000M;
            warT.Exercised = 50000M;
            warT.ExerciseProceeds = 500M;
            warProceeds.Add(warT);
            osCalc.ProceedsFromWarrants = warProceeds;

            var prefwarProceeds = new List<ProceedSecurities>();
            var prefwar = new ProceedSecurities();
            prefwar.ProceedsName = ".01";
            prefwar.Exercisable = 10000M; //This is Warrants Available Column
            prefwar.Exercised = 10000M;
            prefwar.ExerciseProceeds = 75000M;
            prefwarProceeds.Add(prefwar);

            var prefwarT = new ProceedSecurities();
            prefwarT.ProceedsName = "TOTAL PROCEEDS";
            prefwarT.Exercisable = 10000M;
            prefwarT.Exercised = 10000M;
            prefwarT.ExerciseProceeds = 75000M;
            prefwarProceeds.Add(prefwarT);
            osCalc.ProceedsFromPreferredWarrants = prefwarProceeds;

            var SARProceeds = new List<ProceedSAR>();
            var SAR = new ProceedSAR();
            SAR.ProceedsName = "0.05";
            SAR.RightsAvailable = 100000M;
            SAR.RightsAmount = 500M;
            SAR.RightsExercised = 100000M;
            SAR.PayoutsForStockRights = 5000M;
            SARProceeds.Add(SAR);

            var SART = new ProceedSAR();
            SART.ProceedsName = "TOTAL PROCEEDS";
            SART.RightsAvailable = 100000M;
            SART.RightsAmount = 500M;
            SART.RightsExercised = 100000M;
            SART.PayoutsForStockRights = 5000M;
            SARProceeds.Add(SART);
            osCalc.ProceedsFromSAR = SARProceeds;

            var DebtProceeds = new List<ProceedConvertibleDebt>();
            var Debt = new ProceedConvertibleDebt();
            Debt.ProceedsName = ".25 Price";
            Debt.OutstandingConvDebt = 2792931M;
            Debt.DebtAvailabletoConvert = 2792931M;
            Debt.SharesToConvert = 11171722M;
            Debt.ConversionProceeds = 14583267M;
            Debt.RemainingDebt = 0;
            DebtProceeds.Add(Debt);

            var DebtT = new ProceedConvertibleDebt();
            DebtT.ProceedsName = "TOTAL PAYOUTS";
            DebtT.OutstandingConvDebt = 2792931M;
            DebtT.DebtAvailabletoConvert = 2792931M;
            DebtT.SharesToConvert = 11171722M;
            DebtT.ConversionProceeds = 14583267M;
            DebtT.RemainingDebt = 0;
            DebtProceeds.Add(DebtT);
            osCalc.ProceedsFromDebt = DebtProceeds;

            var CSAAfter = new List<TotalCommonAfterConversion>();
            var CSA = new TotalCommonAfterConversion();
            CSA.Description = "Common Shares (Before any conversions)";
            CSA.Shares = 10000000M;
            CSA.Amount = 13053733M;
            CSAAfter.Add(CSA);

            var CSA1 = new TotalCommonAfterConversion();
            CSA1.Description = "Total Options Exercised into Common";
            CSA1.Shares = 1000000M;
            CSA1.Amount = 1305373M;
            CSAAfter.Add(CSA1);

            var CSAT = new TotalCommonAfterConversion();
            CSAT.Description = "TOTAL COMMON AFTER ALL CONVERSIONS";
            CSAT.Shares = 10000000M + 1000000M;
            CSAT.Amount = 13053733M + 1305373M;
            CSAAfter.Add(CSAT);
            osCalc.CSATotalCommonAfterConversions = CSAAfter;

            var CSAAvailable = new List<TotalAmountAvailableToCommon>();
            var CSAa = new TotalAmountAvailableToCommon();
            CSAa.Description = "Total Distributable Equity";
            CSAa.Amount = 34982166M;
            CSAAvailable.Add(CSAa);

            var CSAa1 = new TotalAmountAvailableToCommon();
            CSAa1.Description = "Less Total Dividend and Preference Payouts";
            CSAa1.Amount = -2906897M;
            CSAAvailable.Add(CSAa1);

            var CSAaT = new TotalAmountAvailableToCommon();
            CSAaT.Description = "TOTAL AVAILABLE TO COMMON";
            CSAaT.Amount = 34982166M - 2906897M;
            CSAAvailable.Add(CSAaT);
            osCalc.CSATotalAmountAvailableToCommon = CSAAvailable;
            osCalc.PricePerCommonShare = 1.305373M;

            return osCalc;
        }

        [Transaction]
        public OutcomeScenarioReportResult GetOutcomeScenarioReport(int companyId, int scenarioId)
        {
            var osCalc = new OutcomeScenarioReportResult(companyId, scenarioId, this);
            return osCalc;
        }

        [Transaction]
        public OutcomeScenarioReportResult GetOutcomeScenarioForEVReport(int companyId, decimal enterpriseValue, DateTime exitDate)
        {
            var osCalc = new OutcomeScenarioReportResult(companyId, enterpriseValue, exitDate, this);
            return osCalc;
        }

        [Transaction]
        public List<WaterfallAnalysis> GetWaterfallAnalysisReport(int companyId, decimal startEV, decimal endEV, DateTime exitDate, int scenarioId, string[] securityIds, string[] equityHolderIds, bool showProceeds, int numberOfNodes)
        {
            WFAChartData chartData = new WFAChartData();
            List<WaterfallAnalysis> WFACalc = chartData.GetChartData(companyId, scenarioId, exitDate, startEV, endEV, showProceeds, 0, 0, numberOfNodes, securityIds, equityHolderIds, this);
            return WFACalc;
        }

        [Transaction]
        public DataSet ReturnCompanyData(int companyId, string tableNames, int? scenarioId, DateTime exitDateForReport)
        {

            if (reportScenarioDetail.exitDateForReport == DateTime.MinValue && scenarioId != null && scenarioId>0)
            {
                var exitDate = context.Database.SqlQuery<DateTime>("select s.exitdate from ems_outcome_scenario s where s.scenarioid = :in_scenarioId", scenarioId).FirstOrDefault();
                reportScenarioDetail.exitDateForReport = exitDate;
                reportScenarioDetail.scenarioIdForReport = scenarioId.Value;                
            }

            DataSet resultset = new DataSet();
            using (var dataCon = new OracleConnection(context.Database.Connection.ConnectionString))           
            {
                dataCon.Open();
                string sql;
                if (reportScenarioDetail.investorBuyInValuePerShare > 0)
                {
                    sql = @"BEGIN
                                delete from EMS_CAPCONTROLS_REPORT_PARAMS p where p.paramcode = 'ExitDateForReport';
                                delete from EMS_CAPCONTROLS_REPORT_PARAMS p where p.paramcode = 'PIUInclusionForReport';
                                delete from EMS_CAPCONTROLS_REPORT_PARAMS p where p.paramcode = 'InvestorBuyInValuePerShare';
                                insert into EMS_CAPCONTROLS_REPORT_PARAMS(paramcode, paramvalue) values ('ExitDateForReport', :exitDate);
                                insert into EMS_CAPCONTROLS_REPORT_PARAMS(paramcode, paramvalue) values ('PIUInclusionForReport', :includePIU);
                                insert into EMS_CAPCONTROLS_REPORT_PARAMS(paramcode, paramvalue) values ('InvestorBuyInValuePerShare', :investorBuyInValuePerShare);
                        end;";
                }
                else
                {
                    sql = @"BEGIN
                                delete from EMS_CAPCONTROLS_REPORT_PARAMS p where p.paramcode = 'ExitDateForReport';
                                delete from EMS_CAPCONTROLS_REPORT_PARAMS p where p.paramcode = 'PIUInclusionForReport';
                                delete from EMS_CAPCONTROLS_REPORT_PARAMS p where p.paramcode = 'OutcomeScenarioId';
                                insert into EMS_CAPCONTROLS_REPORT_PARAMS(paramcode, paramvalue) values ('ExitDateForReport', :exitDate);
                                insert into EMS_CAPCONTROLS_REPORT_PARAMS(paramcode, paramvalue) values ('PIUInclusionForReport', :includePIU);
                                insert into EMS_CAPCONTROLS_REPORT_PARAMS(paramcode, paramvalue) values ('OutcomeScenarioId', :outcomeScenarioId);
                        end;";
                }
                

                using (var command2 = new OracleCommand(sql, dataCon))
                {
                    command2.Parameters.Add("exitDate", OracleDbType.Date).Value = reportScenarioDetail.exitDateForReport;
                    command2.Parameters.Add("includePIU", OracleDbType.Char).Value = reportScenarioDetail.includePIUFilterValue;
                    if (reportScenarioDetail.investorBuyInValuePerShare > 0)
                    {
                        command2.Parameters.Add("investorBuyInValuePerShare", OracleDbType.Decimal).Value = reportScenarioDetail.investorBuyInValuePerShare;
                    }
                    else
                    {
                        command2.Parameters.Add("outcomeScenarioId", OracleDbType.Char).Value = reportScenarioDetail.scenarioIdForReport;
                    }
                        
                    command2.BindByName = true;
                    command2.ExecuteNonQuery();
                }

                using (var command = new OracleCommand())
                {
                    command.CommandText = "PKG_EMS_CAPCONTROLS.sp_GetCompanyData";
                    command.CommandType = CommandType.StoredProcedure;
                    command.Connection = dataCon;
                    command.BindByName = true;

                    var p1 = new OracleParameter("in_companyId", companyId);
                    var p2 = new OracleParameter("in_TableNames", tableNames);
                    var p3 = new OracleParameter("p_CarveOut", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p4 = new OracleParameter("p_CertIssue", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p5 = new OracleParameter("p_Client", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p6 = new OracleParameter("p_ClientAff", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p7 = new OracleParameter("p_outcomeScenario", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p8 = new OracleParameter("p_osOverrides", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p9 = new OracleParameter("p_OSSched", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p10 = new OracleParameter("p_OSSeries", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p11 = new OracleParameter("p_CSAdj", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p12 = new OracleParameter("p_debt", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p13 = new OracleParameter("p_debtIssue", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p14 = new OracleParameter("p_employee", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p15 = new OracleParameter("p_exTransLed", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p16 = new OracleParameter("p_grIssue", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p17 = new OracleParameter("p_optionPlan", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p18 = new OracleParameter("p_preferred", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p19 = new OracleParameter("p_propOptPlan", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p20 = new OracleParameter("p_propPref", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p21 = new OracleParameter("p_propSecSeries", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p22 = new OracleParameter("p_propSAR", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p23 = new OracleParameter("p_propWarrant", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p24 = new OracleParameter("p_SARIssue", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p25 = new OracleParameter("p_schedule", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p26 = new OracleParameter("p_schedDefn", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p27 = new OracleParameter("p_ss", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p28 = new OracleParameter("p_ssched", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p29 = new OracleParameter("p_seriesIssue", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p30 = new OracleParameter("p_seriesIssLedge", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p31 = new OracleParameter("p_seriesIssSched", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p32 = new OracleParameter("p_seriesIssTrans", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p33 = new OracleParameter("p_SAR", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p34 = new OracleParameter("p_COA", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p35 = new OracleParameter("p_coRangesWithProposed", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p36 = new OracleParameter("p_coWithProposed", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p37 = new OracleParameter("p_COSSeniorWithProposed", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p38 = new OracleParameter("p_conWithProposed", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p39 = new OracleParameter("p_debtWithProposed", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p40 = new OracleParameter("p_divWithProposed", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p41 = new OracleParameter("p_planWithProposed", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p42 = new OracleParameter("p_liqWithProposed", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p43 = new OracleParameter("p_prefWithProposed", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p44 = new OracleParameter("p_redWithProposed", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p45 = new OracleParameter("p_ssCertWithProposed", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p46 = new OracleParameter("p_ssSchedWithProposed", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p47 = new OracleParameter("p_ssWithProposed", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p48 = new OracleParameter("p_SARWithProposed", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p49 = new OracleParameter("p_warrantsWithProposed", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p50 = new OracleParameter("p_warrant", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p51 = new OracleParameter("p_SARFMV", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p52 = new OracleParameter("p_optionGrantType", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p53 = new OracleParameter("p_seriesIssueStatus", OracleDbType.RefCursor,
                        ParameterDirection.Output);
                    var p54 = new OracleParameter("p_secIssueType", OracleDbType.RefCursor, ParameterDirection.Output);
                    var p55 = new OracleParameter("p_freq", OracleDbType.RefCursor, ParameterDirection.Output);

                    command.Parameters.Add(p1);
                    command.Parameters.Add(p2);
                    command.Parameters.Add(p3);
                    command.Parameters.Add(p4);
                    command.Parameters.Add(p5);
                    command.Parameters.Add(p6);
                    command.Parameters.Add(p7);
                    command.Parameters.Add(p8);
                    command.Parameters.Add(p9);
                    command.Parameters.Add(p10);
                    command.Parameters.Add(p11);
                    command.Parameters.Add(p12);
                    command.Parameters.Add(p13);
                    command.Parameters.Add(p14);
                    command.Parameters.Add(p15);
                    command.Parameters.Add(p16);
                    command.Parameters.Add(p17);
                    command.Parameters.Add(p18);
                    command.Parameters.Add(p19);
                    command.Parameters.Add(p20);
                    command.Parameters.Add(p21);
                    command.Parameters.Add(p22);
                    command.Parameters.Add(p23);
                    command.Parameters.Add(p24);
                    command.Parameters.Add(p25);
                    command.Parameters.Add(p26);
                    command.Parameters.Add(p27);
                    command.Parameters.Add(p28);
                    command.Parameters.Add(p29);
                    command.Parameters.Add(p30);
                    command.Parameters.Add(p31);
                    command.Parameters.Add(p32);
                    command.Parameters.Add(p33);
                    command.Parameters.Add(p34);
                    command.Parameters.Add(p35);
                    command.Parameters.Add(p36);
                    command.Parameters.Add(p37);
                    command.Parameters.Add(p38);
                    command.Parameters.Add(p39);
                    command.Parameters.Add(p40);
                    command.Parameters.Add(p41);
                    command.Parameters.Add(p42);
                    command.Parameters.Add(p43);
                    command.Parameters.Add(p44);
                    command.Parameters.Add(p45);
                    command.Parameters.Add(p46);
                    command.Parameters.Add(p47);
                    command.Parameters.Add(p48);
                    command.Parameters.Add(p49);
                    command.Parameters.Add(p50);
                    command.Parameters.Add(p51);
                    command.Parameters.Add(p52);
                    command.Parameters.Add(p53);
                    command.Parameters.Add(p54);
                    command.Parameters.Add(p55);

                    try
                    {
                        var da = new OracleDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(resultset);
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Unable to get the company data for Analytics reports");
                    }
                }
                dataCon.Close();
            }

            return resultset;
        }

        [Trace]
        private object ExecuteWaterfalAnalysisReport(int companyId, IList<ReportFilter> filters)
        {
            var exitDateStr = filters.FirstOrDefault(x => x.FilterCode == "ExitDate")?.ReportFilterItems.First().Value;
            DateTime exitDate = string.IsNullOrEmpty(exitDateStr) ? DateTime.MinValue : DateTime.Parse(exitDateStr);

            var enterpriseValueParam = filters.FirstOrDefault(x => x.FilterCode == "EnterpriseValue");
            var enterpriseValueFromStr = enterpriseValueParam?.ReportFilterItems.FirstOrDefault(x => x.Id == "enterpriseValueFrom")?.Value;
            var enterpriseValueToStr = enterpriseValueParam?.ReportFilterItems.FirstOrDefault(x => x.Id == "enterpriseValueTo")?.Value;
            decimal enterpriseValueFrom = string.IsNullOrEmpty(enterpriseValueFromStr) ? 0m : decimal.Parse(enterpriseValueFromStr);
            decimal enterpriseValueTo = string.IsNullOrEmpty(enterpriseValueToStr) ? 0m : decimal.Parse(enterpriseValueToStr);

            var showGrossProceeds = filters.FirstOrDefault(x => x.FilterCode == "ShowGrossProceeds")?.ReportFilterItems.First().Value == "true";

            var participantsIds = filters.FirstOrDefault(x => x.FilterCode == "Participants")?.ReportFilterItems.Select(x => x.Id);

            var securitiesIds = filters.FirstOrDefault(x => x.FilterCode == "Securities")?.ReportFilterItems.Select(x => x.Id);
            var includeProfitInterestUnits = filters.FirstOrDefault(item => item.FilterCode == "IncProfitInterest")?.ReportFilterItems[0].Id;
            var outcomeScenarioIdStr = filters.FirstOrDefault(x => x.FilterCode == "OutcomeScenarios")?.ReportFilterItems.FirstOrDefault()?.Id;
            int outcomeScenarioId = string.IsNullOrEmpty(outcomeScenarioIdStr) ? 0 : int.Parse(outcomeScenarioIdStr);

            //New report parameters 
            reportScenarioDetail.exitDateForReport = exitDate;
            reportScenarioDetail.scenarioIdForReport = outcomeScenarioId;
            reportScenarioDetail.includePIUFilterValue = includeProfitInterestUnits == null ? 'A' : Convert.ToChar(includeProfitInterestUnits);

            return GetWaterfallAnalysisReport(
                companyId,
                enterpriseValueFrom,
                enterpriseValueTo,
                exitDate,
                outcomeScenarioId,
                securitiesIds.ToArray(),
                participantsIds.ToArray(),
                showGrossProceeds,
                50
            );
        }

        #endregion
    }
}