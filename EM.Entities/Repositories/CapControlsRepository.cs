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

namespace EM.Entities.Repositories
{
    public class CapControlsRepository : SessionInfoRepository, ICapControlsRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private int _commandTimeout;

        private Dictionary<string, Func<int, IList<ReportFilter>, object>> reportExecutors = new Dictionary<string, Func<int, IList<ReportFilter>, object>>();
        public const string ReturnValueParameterName = "@returnValue";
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
                .Join(context.BS__EMS_USERS, company => new {A = company.LASTCAPANALYTICSUSERID},
                    user => new {A = (decimal?) user.USERID}, (company, user) => new {company, user})
                .Where(c => c.company.COMPANYID == companyId)
                .Select(a => new {LastRunTime = a.company.LASTCAPANALYTICSRUNTIME, LastRunLoginId = a.user.LOGINID})).FirstOrDefault();

            if (entity == null) return new CapTableInfo{LastRunTime = new DateTime(1900, 1, 1) };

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
                Log.Error("Failure updating last cap analytics run date time and user", ex);
                result.AddError("Unable to update last cap analytics run date time and user");
#if DEBUG
                Console.WriteLine("Failed to update Cap Table Analytics run Date Time and user for companyId: " + companyId, ex);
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
                    Log.Error("Failed to delete validation data for companyId: " + companyId, ex);
#if DEBUG
                    Console.WriteLine("Failed to delete validation data for companyId: " + companyId, ex);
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
                Log.Error("error", ex);
#if DEBUG
                Console.WriteLine("Failed to get investors objects for companyId: " + companyId, ex);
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
                Log.Error("error", ex);
#if DEBUG
                Console.WriteLine("Failed to get common series objects for companyId: " + companyId, ex);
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
                Log.Error("error", ex);
#if DEBUG
                Console.WriteLine("Failed to get common ownership for companyId: " + companyId, ex);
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
                Log.Error("error", ex);
#if DEBUG
                Console.WriteLine("Failed to get warrant series for companyId: " + companyId, ex);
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
                Log.Error("error", ex);
#if DEBUG
                Console.WriteLine("Failed to get warrant ownership for companyId: " + companyId, ex);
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
                Log.Error("error", ex);
#if DEBUG
                Console.WriteLine("Failed to get warrant exercises for companyId: " + companyId, ex);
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
                Log.Error("error", ex);
#if DEBUG
                Console.WriteLine("Failed to get option plan series for companyId: " + companyId, ex);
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
              Log.Error("error", ex);
#if DEBUG
                Console.WriteLine("Failed to get option plan ownership for companyId: " + companyId, ex);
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
                Log.Error("error", ex);
#if DEBUG
                Console.WriteLine("Failed to get option plan exercises for companyId: " + companyId, ex);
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
                Log.Error("error", ex);
#if DEBUG
                Console.WriteLine("Failed to get preferred convertible series for companyId: " + companyId, ex);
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
                Log.Error("error", ex);
#if DEBUG
                Console.WriteLine("Failed to get preferred non convertible series for companyId: " + companyId, ex);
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
                Log.Error("error", ex);
#if DEBUG
                Console.WriteLine("Failed to get preferred ownership for companyId: " + companyId, ex);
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
                Log.Error("error", ex);
#if DEBUG
                Console.WriteLine("Failed to get vesting schedules for companyId: " + companyId, ex);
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
                Log.Error("error", ex);
#if DEBUG
                Console.WriteLine("Failed to get shares not sent for companyId: " + companyId, ex);
#endif
            }

            return result;
        }

        #endregion

        #region "Cap Analytics Reports"
        [Transaction]
        public List<BreakpointReport> GetBreakpointReport(int clientID, DateTime exitDate)
        {


            //BreakPointsParams bpp = new BreakPointsParams();
            //bpp.ClientID = clientID;
            //bpp.ExitDate = exitDate;

            //BreakPointsData bpd = new BreakPointsData(bpp, true);
            //List<BreakpointReport> brList = (from rw in bpd.Results.AsEnumerable()
            //                                select new BreakpointReport()
            //                                {
            //                                    EnterpriseValue = Convert.ToDecimal(rw["EV"]),
            //                                    PricePerShare = Convert.ToDecimal(rw["PPS"]),
            //                                    SeriesName = rw["SeriesName"].ToString(),
            //                                    Description = rw["Description"].ToString()
            //                                }).ToList();

            //ClientInfo.ClientName   client.clientname
            //ClientInfo.ClientLogo  clientlogo.logoPath
            //ClientInfo.CopyrightText  null
            //ClientInfo.ClientCurrencyInfo  ClientCurrency
            //                                  currency.currencyid
            //                                  currency.isocode
            //                                  currency.currencyname
            //                                  currency.symbol
            //                                  currency.friendlyname
            //                                  currency.showFxRateWarning
            //DetailFilter
            //DetailSort

            List<BreakpointReport> brList = new List<BreakpointReport>();
            brList.Add(new BreakpointReport(8516195, 0.000000000000000000000000m, "Series B Preferred Stock", "Start of Pro - Rata allocation"));
            brList.Add(new BreakpointReport(8516195, 0.000000000000000000000000m, "Test Debt - Term Loan", "Principal and and interest paid in full"));
            brList.Add(new BreakpointReport(10578695, 0.000000000000000000000000m, "Series A Preferred Stock", "Start of Pro-Rata allocation"));
            brList.Add(new BreakpointReport(10578695, 0.000000000000000000000000m, "Series B Preferred Stock", "Liquidation: Receives full preference plus dividends if declared"));
            brList.Add(new BreakpointReport(13311934, 0.010000000262016200000000m, "Common Warrants @ $0.01", "Warrants convert into common stock"));
            brList.Add(new BreakpointReport(13211934, 0.000000000263326275471011m, "Series A Preferred Stock", "Liquidation: Receives full preference plus dividends if declared"));
            brList.Add(new BreakpointReport(15723934, 0.250000000038613000000000m, "Series C Bridge - 8% @ $0.25", "Debt convert into common stock"));
            brList.Add(new BreakpointReport(15723934, 0.250000000038613000000000m, "2015 LTIP @ $0.25", "Options convert into common stock"));
            brList.Add(new BreakpointReport(27172507, 0.750000000035019000000000m, "Series A Preferred Stock", "Converts into common stock"));
            brList.Add(new BreakpointReport(27172507, 0.750000000035019000000000m, "Series A Preferred Stock 0.75 Warrants", "Warrants previously converted into preferred stock convert into common stock"));
            brList.Add(new BreakpointReport(27172507, 0.750000000035019000000000m, "Series A Preferred Stock Warrants @ $0.75", "Warrants converts into preferred stock"));
            brList.Add(new BreakpointReport(46107866, 1.500000000033210000000000m, "Series B Preferred Stock", "Converts into common stock"));

            return brList;
        }

        [Transaction]
        public PersonalOutcome GetPersonalOutcomeReport(int clientID)
        {

            PersonalOutcome po = new PersonalOutcome();
            po.CompanyName = "CapCo Training";
            po.ScenarioName = "Kelly's Scenario";
            List<PersonalOutcome.InvestorDTO> invList = new List<PersonalOutcome.InvestorDTO>();

            PersonalOutcome.ClosingInformation closingInfo= new PersonalOutcome.ClosingInformation(Convert.ToDateTime("10/10/2022"), 100000000, 111287351, Convert.ToDecimal(51.992620));

            //////////////////////////////////////////////////////////////////////////////////////

            PersonalOutcome.InvestorDTO inv1 = new PersonalOutcome.InvestorDTO();
            inv1.closingInfo = closingInfo;
            inv1.investorInfo = new PersonalOutcome.InvestorInformation("Eric Deen", "123 Certent", "Product Team", "Desk 456", "VWBerg", "Roseville", "CA", "95630", "USA");

            List<PersonalOutcome.SummaryDTO> summList1 = new List<PersonalOutcome.SummaryDTO>();
            summList1.Add(new PersonalOutcome.SummaryDTO("Carve-Out Test", null, 100000, null, "nm"));
            summList1.Add(new PersonalOutcome.SummaryDTO("Preferred Stock Convertible Series B", 111361, 5789950, 139201, "41.6x"));
            summList1.Add(new PersonalOutcome.SummaryDTO("Preferred Stock Convertible Series A", 60000, 3179557, 60000, "53.0x"));
            summList1.Add(new PersonalOutcome.SummaryDTO("2017", 750000, 38994465, 11250000, "3.5x"));
            summList1.Add(new PersonalOutcome.SummaryDTO("Totals", 921361, 48063972, 11449201, "4.2x"));
            inv1.SummaryList = summList1;

            List<PersonalOutcome.CarveOutDTO> coList1 = new List<PersonalOutcome.CarveOutDTO>();
            coList1.Add(new PersonalOutcome.CarveOutDTO("Carve-Out Test", "Fixed Carve-Out", 100000));
            coList1.Add(new PersonalOutcome.CarveOutDTO("Totals", "", 100000));
            inv1.CarveOutList = coList1;

            List<PersonalOutcome.PreferredStockDTO> prList1 = new List<PersonalOutcome.PreferredStockDTO>();
            prList1.Add(new PersonalOutcome.PreferredStockDTO("Preferred Stock Convertible Series A", Convert.ToDateTime("12/31/2021"), 60000, Convert.ToDecimal(1.00), "Convert and Participate", 60000, 3179557, "53.0x"));
            prList1.Add(new PersonalOutcome.PreferredStockDTO("TOTAL", null, 60000, null, "", 60000, 3179557, "53X"));
            prList1.Add(new PersonalOutcome.PreferredStockDTO("Preferred Stock Convertible Series B", Convert.ToDateTime("12/31/2021"), 250, Convert.ToDecimal(1.00), "Convert", 313, 12998, "41.5x"));
            prList1.Add(new PersonalOutcome.PreferredStockDTO("", Convert.ToDateTime("12/31/2021"), 111111, Convert.ToDecimal(1.00), "Convert", 138889, 5776952, "41.6x"));
            prList1.Add(new PersonalOutcome.PreferredStockDTO("Totals", null, 111361, null, "", 139201, 5789950, "41.6x"));
            inv1.PreferredStockList = prList1;

            List<PersonalOutcome.OptionPlanDTO> opList1 = new List<PersonalOutcome.OptionPlanDTO>();
            opList1.Add(new PersonalOutcome.OptionPlanDTO("2017", Convert.ToDateTime("3/15/18"), 750000, Convert.ToDecimal(1.50), 750000, 750000, 11250000, 38994465, "3.5x"));
            opList1.Add(new PersonalOutcome.OptionPlanDTO("Totals", null, 750000, null, 750000, 750000, 11250000, 38994465, "34.7x"));
            inv1.OptionPlanList = opList1;

            invList.Add(inv1);

            //////////////////////////////////////////////////////////////////////////////////////

            PersonalOutcome.InvestorDTO inv2 = new PersonalOutcome.InvestorDTO();
            inv2.closingInfo = closingInfo;
            inv2.investorInfo = new PersonalOutcome.InvestorInformation("Dmytro Lazariev", "456 Certent", "Worldwide Team", "Desk 123", "East York", "Toronto", "ON", "M", "USA");

            List<PersonalOutcome.SummaryDTO> summList2 = new List<PersonalOutcome.SummaryDTO>();
            summList2.Add(new PersonalOutcome.SummaryDTO("Carve-Out 1", null, 3500000, null, "nm"));
            summList2.Add(new PersonalOutcome.SummaryDTO("Carve-Out Test", null, 100000, null, "nm"));
            summList2.Add(new PersonalOutcome.SummaryDTO("Preferred Stock Convertible Series B", 8700, 452336, 10875, "41.6x"));
            summList2.Add(new PersonalOutcome.SummaryDTO("Totals", 6000, 7206965, 1500, "4804.6x"));
            inv2.SummaryList = summList2;

            List<PersonalOutcome.CarveOutDTO> coList2 = new List<PersonalOutcome.CarveOutDTO>();
            coList2.Add(new PersonalOutcome.CarveOutDTO("Carve-Out 1", "Fixed Carve-Out", 350000));
            coList2.Add(new PersonalOutcome.CarveOutDTO("Carve-Out Test", "Fixed Carve-Out", 250000));
            coList2.Add(new PersonalOutcome.CarveOutDTO("Totals", "", 600000));
            inv2.CarveOutList = coList2;

            List<PersonalOutcome.PreferredStockDTO> prList2 = new List<PersonalOutcome.PreferredStockDTO>();
            prList2.Add(new PersonalOutcome.PreferredStockDTO("Preferred Stock Convertible Series B", Convert.ToDateTime("12/31/2021"), 250, Convert.ToDecimal(1.00), "Convert", 250, 10399, "41.6x"));
            prList2.Add(new PersonalOutcome.PreferredStockDTO("", Convert.ToDateTime("12/31/2021"), 8500, Convert.ToDecimal(1.00), "Convert", 10875, 441937, "41.6x"));
            prList2.Add(new PersonalOutcome.PreferredStockDTO("Totals", null, 8700, null, "", 10875, 452336, "41.6x"));
            inv2.PreferredStockList = prList2;

            invList.Add(inv2);

            //////////////////////////////////////////////////////////////////////////////////////

            PersonalOutcome.InvestorDTO inv3 = new PersonalOutcome.InvestorDTO();
            inv3.closingInfo = closingInfo;
            inv3.investorInfo = new PersonalOutcome.InvestorInformation("Sujatha Selvaraj", "789 Certent", "A-Team Team", "Desk 789", "Pleasanton", "Dublin", "CA", "95822", "USA");

            List<PersonalOutcome.SummaryDTO> summList3 = new List<PersonalOutcome.SummaryDTO>();
            summList3.Add(new PersonalOutcome.SummaryDTO("Carve-Out 2", null, 6895000, null, "nm"));
            summList3.Add(new PersonalOutcome.SummaryDTO("Common", 5000, 259963, 0, "nm"));
            summList3.Add(new PersonalOutcome.SummaryDTO("2020 Option Plan", 8700, 452336, 10875, "41.6x"));
            summList3.Add(new PersonalOutcome.SummaryDTO("Totals", 8700, 1052471, 11010, "95.6x"));
            inv3.SummaryList = summList3;

            List<PersonalOutcome.CarveOutDTO> coList3 = new List<PersonalOutcome.CarveOutDTO>();
            coList3.Add(new PersonalOutcome.CarveOutDTO("Carve-Out 2", "Fixed Rate %", 6895000));
            coList3.Add(new PersonalOutcome.CarveOutDTO("Totals", "", 6895000));
            inv3.CarveOutList = coList3;

            List<PersonalOutcome.OptionPlanDTO> opList3 = new List<PersonalOutcome.OptionPlanDTO>();
            opList3.Add(new PersonalOutcome.OptionPlanDTO("2020 Option Plan", Convert.ToDateTime("1/1/2020"), 1000, Convert.ToDecimal(1.50), 1000, 1000, 1500, 51993, "34.7x"));
            opList3.Add(new PersonalOutcome.OptionPlanDTO("Totals", null, 1000, null, 1000, 1000, 1500, 51993, "34.7x"));
            inv3.OptionPlanList = opList3;

            List<PersonalOutcome.CommonStockDTO> csList3 = new List<PersonalOutcome.CommonStockDTO>();
            csList3.Add(new PersonalOutcome.CommonStockDTO("Common", Convert.ToDateTime("1/1/2017"), 5000, Convert.ToDecimal(1.00), Convert.ToDecimal(51.9926), 259963, 0, "" ));
            csList3.Add(new PersonalOutcome.CommonStockDTO("Totals", null, 5000, null, null, 259963, 0, ""));
            inv3.CommonStockList = csList3;

            invList.Add(inv3);

            //////////////////////////////////////////////////////////////////////////////////////

            PersonalOutcome.InvestorDTO inv4 = new PersonalOutcome.InvestorDTO();
            inv4.closingInfo = closingInfo;
            inv4.investorInfo = new PersonalOutcome.InvestorInformation("Nils Hedglin", "ABC Certent", "A-Team Team", "Desk ABC", "Sacramento", "Roseville", "CA", "95822", "USA");

            List<PersonalOutcome.SummaryDTO> summList4 = new List<PersonalOutcome.SummaryDTO>();
            summList4.Add(new PersonalOutcome.SummaryDTO("Carve-Out 1", null, 150000, null, "nm"));
            summList4.Add(new PersonalOutcome.SummaryDTO("Carve-Out 2", null, 12500, null, "nm"));
            summList4.Add(new PersonalOutcome.SummaryDTO("Carve-Out Variable $", null, 150000, null, "nm"));
            summList4.Add(new PersonalOutcome.SummaryDTO("Common", 20000, 1039852, 200000, "5.2x"));
            summList4.Add(new PersonalOutcome.SummaryDTO("Preferred Stock Convertible Series A", 520250, 2662879, 50250, "53.0x"));
            summList4.Add(new PersonalOutcome.SummaryDTO("Convertible Debt 1", 139696, 7263161, 235000, "30.9x"));
            summList4.Add(new PersonalOutcome.SummaryDTO("Totals", 139696, 12628393, 485250, "26.0x"));
            inv4.SummaryList = summList4;

            List<PersonalOutcome.CarveOutDTO> coList4 = new List<PersonalOutcome.CarveOutDTO>();
            coList4.Add(new PersonalOutcome.CarveOutDTO("Carve-Out 1", "Fixed Carve-Out", 150000));
            coList4.Add(new PersonalOutcome.CarveOutDTO("Carve-Out 2", "Fixed Rate %", 12500));
            coList4.Add(new PersonalOutcome.CarveOutDTO("Carve-Out Variable %", "Variable %", 1500000));
            coList4.Add(new PersonalOutcome.CarveOutDTO("Totals", "", 1662500));
            inv4.CarveOutList = coList4;

            List<PersonalOutcome.PreferredStockDTO> prList4 = new List<PersonalOutcome.PreferredStockDTO>();
            prList4.Add(new PersonalOutcome.PreferredStockDTO("Preferred Stock Convertible Series A", Convert.ToDateTime("12/31/2021"), 250, Convert.ToDecimal(1.00), "Convert and Participate", 250, 13248, "53.0x"));
            prList4.Add(new PersonalOutcome.PreferredStockDTO("", Convert.ToDateTime("12/31/2021"), 50000, Convert.ToDecimal(1.00), "Convert and Participate", 50000, 2649631, "52.0x"));
            prList4.Add(new PersonalOutcome.PreferredStockDTO("Totals", null, 50250, null, "", 50250, 2662879, "41.6x"));
            inv4.PreferredStockList = prList4;

            List<PersonalOutcome.ConvertibleDebtDTO> cdList4 = new List<PersonalOutcome.ConvertibleDebtDTO>();
            cdList4.Add(new PersonalOutcome.ConvertibleDebtDTO("Convertible Debt 1", Convert.ToDateTime("1/1/2019"), 235000, Convert.ToDecimal(2.00), 44392, "Debt to be Converted", 139696, 763161, "30.9x"));
            cdList4.Add(new PersonalOutcome.ConvertibleDebtDTO("Totals", null, 235000, null, 44392, "", 139696, 763161, "30.9x"));
            inv4.ConvertableDebtList = cdList4;

            invList.Add(inv4);

            //////////////////////////////////////////////////////////////////////////////////////

            PersonalOutcome.InvestorDTO inv5 = new PersonalOutcome.InvestorDTO();
            inv5.closingInfo = closingInfo;
            inv5.investorInfo = new PersonalOutcome.InvestorInformation("Ramya Swaminathan", "DEF Certent", "A-Team Team", "", "", "Pleasanton", "CA", "95822", "USA");

            List<PersonalOutcome.SummaryDTO> summList5 = new List<PersonalOutcome.SummaryDTO>();
            summList5.Add(new PersonalOutcome.SummaryDTO("Carve-Out 2", null, 2500000, null, "nm"));
            summList5.Add(new PersonalOutcome.SummaryDTO("Totals", 0, 2500000, 0, "nm"));
            inv5.SummaryList = summList4;

            List<PersonalOutcome.CarveOutDTO> coList5 = new List<PersonalOutcome.CarveOutDTO>();
            coList5.Add(new PersonalOutcome.CarveOutDTO("Carve-Out 2", "Fixed Rate %", 2500000));
            coList5.Add(new PersonalOutcome.CarveOutDTO("Totals", "", 2500000));
            inv5.CarveOutList = coList5;

            invList.Add(inv5);

            //////////////////////////////////////////////////////////////////////////////////////

            PersonalOutcome.InvestorDTO inv6 = new PersonalOutcome.InvestorDTO();
            inv6.closingInfo = closingInfo;
            inv6.investorInfo = new PersonalOutcome.InvestorInformation("Arpana Mansfield", "1A2 Certent", "A-Team Team", "", "", "Dublin", "CA", "95822", "USA");

            List<PersonalOutcome.SummaryDTO> summList6 = new List<PersonalOutcome.SummaryDTO>();
            summList6.Add(new PersonalOutcome.SummaryDTO("Carve-Out 1", null, 275000, null, "nm"));
            summList6.Add(new PersonalOutcome.SummaryDTO("Carve-Out 2", null, 3750000, null, "nm"));
            summList6.Add(new PersonalOutcome.SummaryDTO("2020 Option Plan", null, 57192, null, "nm"));
            summList6.Add(new PersonalOutcome.SummaryDTO("Totals", 0, 4082192, 0, "nm"));
            inv6.SummaryList = summList6;

            List<PersonalOutcome.CarveOutDTO> coList6 = new List<PersonalOutcome.CarveOutDTO>();
            coList6.Add(new PersonalOutcome.CarveOutDTO("Carve-Out 1", "Fixed Carve-Out", 275000));
            coList6.Add(new PersonalOutcome.CarveOutDTO("Carve-Out 2", "Fixed Rate %", 3750000));
            coList6.Add(new PersonalOutcome.CarveOutDTO("Totals", "", 4025000));
            inv6.CarveOutList = coList6;

            List<PersonalOutcome.OptionPlanDTO> opList6 = new List<PersonalOutcome.OptionPlanDTO>();
            opList6.Add(new PersonalOutcome.OptionPlanDTO("2020 Option Plan", Convert.ToDateTime("12/31/2020"), 1000, Convert.ToDecimal(3.00), 1000, 1000, 3000, 51993, "17.3x"));
            opList6.Add(new PersonalOutcome.OptionPlanDTO("", Convert.ToDateTime("6/30/2020"), 100, Convert.ToDecimal(3.50), 100, 100, 350, 5199, "14.9x"));
            opList6.Add(new PersonalOutcome.OptionPlanDTO("Totals", null, 1100, null, 1100, 1100, 3350, 57192, "17.1x"));
            inv6.OptionPlanList = opList6;


            invList.Add(inv6);

            //////////////////////////////////////////////////////////////////////////////////////

            PersonalOutcome.InvestorDTO inv7 = new PersonalOutcome.InvestorDTO();
            inv7.closingInfo = closingInfo;
            inv7.investorInfo = new PersonalOutcome.InvestorInformation("Matthew Lee", "B2C Certent", "Product Team", "", "", "Somewhere in the Mountain Time Zone", "CA", "95822", "USA");

            List<PersonalOutcome.SummaryDTO> summList7 = new List<PersonalOutcome.SummaryDTO>();
            summList7.Add(new PersonalOutcome.SummaryDTO("Carve-Out 1", null, 100000, null, "nm"));
            summList7.Add(new PersonalOutcome.SummaryDTO("Carve-Out Variable $", null, 450000, null, "nm"));
            summList7.Add(new PersonalOutcome.SummaryDTO("Carve-Out Test", null, 50000, null, "nm"));
            summList7.Add(new PersonalOutcome.SummaryDTO("Common", 11001, 571971, 100002, "5.7x"));
            summList7.Add(new PersonalOutcome.SummaryDTO("Preferred Stock Convertible Seares A", 1000, 52993, 1000, "53.0x"));
            summList7.Add(new PersonalOutcome.SummaryDTO("Common Warrants", 100, 5199, 1, "5,199.3x"));
            summList7.Add(new PersonalOutcome.SummaryDTO("Convertible Debt 1", 148613, 7726779, 250000, "30.9x"));
            summList7.Add(new PersonalOutcome.SummaryDTO("Totals", 169714, 8956942, 351003, "25.5x"));
            inv7.SummaryList = summList7;

            List<PersonalOutcome.CarveOutDTO> coList7 = new List<PersonalOutcome.CarveOutDTO>();
            coList7.Add(new PersonalOutcome.CarveOutDTO("Carve-Out 1", "Fixed Carve-Out", 100000));
            coList7.Add(new PersonalOutcome.CarveOutDTO("Carve-Out Variable $", "Variable $", 450000));
            coList7.Add(new PersonalOutcome.CarveOutDTO("Carve-Out Test", "Fixed Carve-Out", 50000));
            coList7.Add(new PersonalOutcome.CarveOutDTO("Totals", "", 600000));
            inv7.CarveOutList = coList7;

            List<PersonalOutcome.CommonStockDTO> csList7 = new List<PersonalOutcome.CommonStockDTO>();
            csList7.Add(new PersonalOutcome.CommonStockDTO("Common", Convert.ToDateTime("1/1/2019"), 10000, Convert.ToDecimal(1.00), Convert.ToDecimal(51.9926), 100000, 519926, "5.2x"));
            csList7.Add(new PersonalOutcome.CommonStockDTO("", Convert.ToDateTime("1/1/2017"), 5000, Convert.ToDecimal(1.00), Convert.ToDecimal(51.9926), 2, 52045, "26,022.5x"));
            csList7.Add(new PersonalOutcome.CommonStockDTO("Totals", null, 5000, null, null, 259963, 0, "5.7x"));
            inv7.CommonStockList = csList7;


            List<PersonalOutcome.OptionPlanDTO> opList7 = new List<PersonalOutcome.OptionPlanDTO>();
            opList7.Add(new PersonalOutcome.OptionPlanDTO("2020 Option Plan", Convert.ToDateTime("12/31/2020"), 1000, Convert.ToDecimal(3.00), 1000, 1000, 3000, 51993, "17.3x"));
            opList7.Add(new PersonalOutcome.OptionPlanDTO("", Convert.ToDateTime("6/30/2020"), 100, Convert.ToDecimal(3.50), 100, 100, 350, 5199, "14.9x"));
            opList7.Add(new PersonalOutcome.OptionPlanDTO("Totals", null, 1100, null, 1100, 1100, 3350, 57192, "17.1x"));
            inv6.OptionPlanList = opList7;

            List<PersonalOutcome.PreferredStockDTO> prList7 = new List<PersonalOutcome.PreferredStockDTO>();
            prList7.Add(new PersonalOutcome.PreferredStockDTO("Preferred Stock Convertible Series A", Convert.ToDateTime("12/31/2021"), 1000, Convert.ToDecimal(1.00), "Convert and Participate", 1000, 52993, "53.0x"));
            prList7.Add(new PersonalOutcome.PreferredStockDTO("Totals", null, 1000, null, "", 1000, 52993, "53.0"));
            inv7.PreferredStockList = prList7;

            List<PersonalOutcome.WarrantDTO> wList7 = new List<PersonalOutcome.WarrantDTO>();
            wList7.Add(new PersonalOutcome.WarrantDTO("Common Warrants", Convert.ToDateTime("10/28/2020"), 100, Convert.ToDecimal(0.1), Convert.ToDecimal(51.9926), Convert.ToDecimal(1.00), 5199, "5,199.3x"));
            wList7.Add(new PersonalOutcome.WarrantDTO("Totals", null, 100, null, null, Convert.ToDecimal(1.00), 5199, "5,199.3x"));
            inv7.WarrantList = wList7;

            List<PersonalOutcome.ConvertibleDebtDTO> cdList7 = new List<PersonalOutcome.ConvertibleDebtDTO>();
            cdList7.Add(new PersonalOutcome.ConvertibleDebtDTO("Convertible Debt 1", Convert.ToDateTime("1/1/2019"), 250000, Convert.ToDecimal(2.00), 47226, "Debt to be Converted", 148613, 7726779, "30.9x"));
            cdList7.Add(new PersonalOutcome.ConvertibleDebtDTO("Totals", null, 250000, null, 47226, "", 148613, 7726779, "30.9x"));
            inv7.ConvertableDebtList = cdList7;

            invList.Add(inv7);

            //////////////////////////////////////////////////////////////////////////////////////

            po.InvestorList = invList;
            return po;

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

            string filePath = Directory.GetCurrentDirectory();

            string wfString = File.ReadAllText(filePath + @"/waterfalanalysis.json");
            string wfString = File.ReadAllText(filePath + @"/waterfallanalysis.json");

            wfAnalysis = JsonConvert.DeserializeObject<List<WaterfallAnalysis>>(wfString);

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
            reportExecutors["PIU_EXIT_TABLE_SUMMARY"] = (companyId, filters) => GetPIUExitReport(companyId, DateTime.Parse(filters.First(x => x.FilterCode == "ReportDateRange").ReportFilterItems.Last().Value), true);
            reportExecutors["PIU_EXIT_TABLE_DETAIL"] = (companyId, filters) => GetPIUExitReport(companyId, DateTime.Parse(filters.First(x => x.FilterCode == "ReportDateRange").ReportFilterItems.Last().Value), false);
            reportExecutors["Break_Point_Analyzer"] = (companyId, filters) => GetBreakpointReport(1, System.DateTime.Now);
            reportExecutors["Personal_Outcome_Analysis"] = (companyId, filters) => GetPersonalOutcomeReport(1);
            reportExecutors["Outcome_Scenarios"] = (companyId, filters) => GetOutcomeScenarioReport(companyId, 1000044);
            reportExecutors["Waterfall_Analysis"] = ExecuteWaterfalAnalysisReport;
        }

        [Transaction]
        public PIUExitReport GetPIUExitReport(int companyId, DateTime exitDate, bool summary)
        {

            var piuExitRaw = context.Database.SqlQuery<PIUExitRaw>(
                @"begin SP_EMS_RPT_PIU_EXIT(p_companyid => :COMPANYID, p_rptenddate =>:REPORTTODATE, p_includePIU => :IncludePIU, p_isSummary =>:IsSummary, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("REPORTTODATE", exitDate.Date),
                    new OracleParameter("IncludePIU", "Y"),
                    new OracleParameter("IsSummary", summary?"Y":"N"),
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
                string totaltext = totals.GetType().GetProperty("COL" + i).GetValue(totals, null)?.ToString();

                if (headertext.Contains("Common_"))
                    headerKey.Add(headertext.Replace("Common_", "Common"), "Common");
                else if (headertext.Contains("Preferred_"))
                    headerKey.Add(headertext.Replace("Preferred_", "Preferred"), "Preferred");
                else if (headertext.Contains("VestTrigger_"))
                    headerKey.Add(headertext.Replace("VestTrigger_", ""), "VestTrigger");
                else if (headertext.Contains("OwnershipAtTrigger_"))
                    headerKey.Add(headertext.Replace("OwnershipAtTrigger_", "Ownership At Trigger"), "OwnershipAtTrigger");
                else if (headertext == "PricePerShare") headerKey.Add("Price Per Share", "PricePerShare");
                else if (headertext == "TimeBasedPIU") headerKey.Add("Time-Based PIU", "TimeBasedPIU");
                else if (headertext == "PerformancePIU") headerKey.Add("Performance-Based PIUs", "PerformancePIU");
                else if (headertext == "TotalIssued") headerKey.Add("Total Issued", "TotalIssued");
                else if (headertext == "CommonOwnership") headerKey.Add("Common Ownership", "CommonOwnership");
                else if (headertext == "CommonWithConvertible") headerKey.Add("Common With Convertible", "CommonWithConvertible");
                else if (headertext == "OwnershipWithPerformancePIU")
                    headerKey.Add("Ownership With Performance PIUs", "OwnershipWithPerformancePIU");
                else
                    headerKey.Add(headertext, headertext);
                ;
                report.ColumnHeaders.Add(headerKey.ElementAt(i - 1).Value);
                report.ColumnTotals.Add(headerKey.ElementAt(i - 1).Value, ConversionExtensions.ToDouble(totaltext));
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
            CO.carveOutName  = "Test Carve-Out 1";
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
        public List<WaterfallAnalysis> GetWaterfallAnalysisReport(int companyId, decimal startEV, decimal endEV, DateTime exitDate, int scenarioId, int[] securityIds, int[] equityHolderIds, bool showProceeds, int numberOfNodes)
        {
            WFAChartData chartData = new WFAChartData();
            List<WaterfallAnalysis> WFACalc = chartData.GetChartData(companyId, scenarioId, exitDate, startEV, endEV, showProceeds, 0, 0, numberOfNodes, this);
            return WFACalc;
        }

        [Transaction]
        public DataSet ReturnCompanyData(int companyId, string tableNames)
        {
            DataSet resultset = new DataSet();
            using (var dataCon = new OracleConnection(context.Database.Connection.ConnectionString))
            using (var command = new OracleCommand())
            {
                dataCon.Open();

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
                var p7 = new OracleParameter("p_outcomeScenario", OracleDbType.RefCursor, ParameterDirection.Output);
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
                var p30 = new OracleParameter("p_seriesIssLedge", OracleDbType.RefCursor, ParameterDirection.Output);
                var p31 = new OracleParameter("p_seriesIssSched", OracleDbType.RefCursor, ParameterDirection.Output);
                var p32 = new OracleParameter("p_seriesIssTrans", OracleDbType.RefCursor, ParameterDirection.Output);
                var p33 = new OracleParameter("p_SAR", OracleDbType.RefCursor, ParameterDirection.Output);
                var p34 = new OracleParameter("p_COA", OracleDbType.RefCursor, ParameterDirection.Output);
                var p35 = new OracleParameter("p_coRangesWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p36 = new OracleParameter("p_coWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p37 = new OracleParameter("p_COSSeniorWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p38 = new OracleParameter("p_conWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p39 = new OracleParameter("p_debtWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p40 = new OracleParameter("p_divWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p41 = new OracleParameter("p_planWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p42 = new OracleParameter("p_liqWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p43 = new OracleParameter("p_prefWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p44 = new OracleParameter("p_redWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p45 = new OracleParameter("p_ssCertWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);                
                var p46 = new OracleParameter("p_ssSchedWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p47 = new OracleParameter("p_ssWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p48 = new OracleParameter("p_SARWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p49 = new OracleParameter("p_warrantsWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p50 = new OracleParameter("p_warrant", OracleDbType.RefCursor, ParameterDirection.Output);
                var p51 = new OracleParameter("p_SARFMV", OracleDbType.RefCursor, ParameterDirection.Output);
                var p52 = new OracleParameter("p_optionGrantType", OracleDbType.RefCursor, ParameterDirection.Output);
                var p53 = new OracleParameter("p_seriesIssueStatus", OracleDbType.RefCursor, ParameterDirection.Output);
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
                    dataCon.Close();

                }
                catch (Exception ex)
                {
                    Log.Error("Unable to get the company data for Analytics reports", ex);
                }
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

            var participantsIds = filters.FirstOrDefault(x => x.FilterCode == "Participants")?.ReportFilterItems.Select(x => int.Parse(x.Id)); 

            var securitiesIds = filters.FirstOrDefault(x => x.FilterCode == "Securities")?.ReportFilterItems.Select(x => int.Parse(x.Id));

            var outcomeScenarioIdStr = filters.FirstOrDefault(x => x.FilterCode == "OutcomeScenarios")?.ReportFilterItems.FirstOrDefault()?.Id;
            int outcomeScenarioId = string.IsNullOrEmpty(outcomeScenarioIdStr) ? 0 : int.Parse(outcomeScenarioIdStr);

            return GetWaterfalAnalysis();
            return GetWaterfallAnalysisReport(
                companyId,
                enterpriseValueFrom,
                enterpriseValueTo,
                exitDate,
                outcomeScenarioId,
                securitiesIds.ToArray(),
                participantsIds.ToArray(),
                showGrossProceeds,
                1
            );
        }

        #endregion
    }
}