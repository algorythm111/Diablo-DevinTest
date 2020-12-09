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
        
        [Transaction]
        public List<BreakpointReport> GetBreakpointReport(int clientID, int capTableVersionID, DateTime exitDate)
        {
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
            brList.Add(new BreakpointReport(15723934, 0.250000000038613000000000m, "2015 LTIP @ $0.25", "Options convert into common stock"));
            brList.Add(new BreakpointReport(13311934, 0.010000000262016200000000m, "Common Warrants @ $0.01", "Warrants convert into common stock"));
            brList.Add(new BreakpointReport(27172507, 0.750000000035019000000000m, "Series A Preferred Stock Warrants @ $0.75", "Warrants converts into preferred stock"));
            brList.Add(new BreakpointReport(15723934, 0.250000000038613000000000m, "Series C Bridge - 8% @ $0.25", "Debt convert into common stock"));
            brList.Add(new BreakpointReport(46107866, 1.500000000033210000000000m, "Series B Preferred Stock", "Converts into common stock"));
            brList.Add(new BreakpointReport(27172507, 0.750000000035019000000000m, "Series A Preferred Stock", "Converts into common stock"));
            brList.Add(new BreakpointReport(27172507, 0.750000000035019000000000m, "Series A Preferred Stock 0.75 Warrants", "Warrants previously converted into preferred stock convert into common stock"));
            brList.Add(new BreakpointReport(10578695, 0.000000000000000000000000m, "Series B Preferred Stock", "Liquidation: Receives full preference plus dividends if declared"));
            brList.Add(new BreakpointReport(8516195, 0.000000000000000000000000m, "Series B Preferred Stock", "Start of Pro - Rata allocation"));
            brList.Add(new BreakpointReport(13211934, 0.000000000263326275471011m, "Series A Preferred Stock", "Liquidation: Receives full preference plus dividends if declared"));
            brList.Add(new BreakpointReport(10578695, 0.000000000000000000000000m, "Series A Preferred Stock", "Start of Pro-Rata allocation"));
            brList.Add(new BreakpointReport(8516195, 0.000000000000000000000000m, "Test Debt - Term Loan", "Principal and and interest paid in full"));

            return brList;
        }

        [Transaction]
        public List<PersonalOutcome> GetPersonalOutcomeReport(int clientID)
        {

            List<PersonalOutcome> poList = new List<PersonalOutcome>();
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
            summList1.Add(new PersonalOutcome.SummaryDTO("Carve-Out Test", -1, 100000, 0, "nm"));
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
            prList1.Add(new PersonalOutcome.PreferredStockDTO("TOTAL", Convert.ToDateTime("1/1/1900"), 60000, -1, "", 60000, 3179557, "53X"));
            prList1.Add(new PersonalOutcome.PreferredStockDTO("Preferred Stock Convertible Series B", Convert.ToDateTime("12/31/2021"), 250, Convert.ToDecimal(1.00), "Convert", 313, 12998, "41.5x"));
            prList1.Add(new PersonalOutcome.PreferredStockDTO("", Convert.ToDateTime("12/31/2021"), 111111, Convert.ToDecimal(1.00), "Convert", 138889, 5776952, "41.6x"));
            prList1.Add(new PersonalOutcome.PreferredStockDTO("Totals", Convert.ToDateTime("1/1/1900"), 111361, -1, "", 139201, 5789950, "41.6x"));
            inv1.PreferredStockList = prList1;

            List<PersonalOutcome.OptionPlanDTO> opList1 = new List<PersonalOutcome.OptionPlanDTO>();
            opList1.Add(new PersonalOutcome.OptionPlanDTO("2017", Convert.ToDateTime("3/15/18"), 750000, Convert.ToDecimal(1.50), 750000, 750000, 11250000, 38994465, "3.5x"));
            opList1.Add(new PersonalOutcome.OptionPlanDTO("Totals", Convert.ToDateTime("1/1/1900"), 750000, -1, 750000, 750000, 11250000, 38994465, "34.7x"));
            inv1.OptionPlanList = opList1;

            invList.Add(inv1);

            //////////////////////////////////////////////////////////////////////////////////////

            PersonalOutcome.InvestorDTO inv2 = new PersonalOutcome.InvestorDTO();
            inv1.closingInfo = closingInfo;
            inv1.investorInfo = new PersonalOutcome.InvestorInformation("Dmytro Lazariev", "456 Certent", "Worldwide Team", "Desk 123", "East York", "Toronto", "ON", "M", "USA");

            List<PersonalOutcome.SummaryDTO> summList2 = new List<PersonalOutcome.SummaryDTO>();
            summList2.Add(new PersonalOutcome.SummaryDTO("Carve-Out 1", -1, 3500000, 0, "nm"));
            summList2.Add(new PersonalOutcome.SummaryDTO("Carve-Out Test", -1, 100000, 0, "nm"));
            summList2.Add(new PersonalOutcome.SummaryDTO("Preferred Stock Convertible Series B", 8700, 452336, 10875, "41.6x"));
            summList2.Add(new PersonalOutcome.SummaryDTO("Totals", 6000, 7206965, 1500, "4804.6x"));
            inv2.SummaryList = summList2;

            List<PersonalOutcome.CarveOutDTO> coList2 = new List<PersonalOutcome.CarveOutDTO>();
            coList2.Add(new PersonalOutcome.CarveOutDTO("Carve-Out 2", "Fixed Carve-Out", 350000));
            coList2.Add(new PersonalOutcome.CarveOutDTO("Totals", "", 600000));
            inv2.CarveOutList = coList2;

            List<PersonalOutcome.PreferredStockDTO> prList2 = new List<PersonalOutcome.PreferredStockDTO>();
            prList2.Add(new PersonalOutcome.PreferredStockDTO("Preferred Stock Convertible Series B", Convert.ToDateTime("12/31/2021"), 250, Convert.ToDecimal(1.00), "Convert", 250, 10399, "41.6x"));
            prList2.Add(new PersonalOutcome.PreferredStockDTO("", Convert.ToDateTime("12/31/2021"), 8500, Convert.ToDecimal(1.00), "Convert", 10875, 441937, "41.6x"));
            prList2.Add(new PersonalOutcome.PreferredStockDTO("Totals", Convert.ToDateTime("1/1/1900"), 8700, -1, "", 10875, 452336, "41.6x"));
            inv2.PreferredStockList = prList2;

            invList.Add(inv2);

            //////////////////////////////////////////////////////////////////////////////////////

            PersonalOutcome.InvestorDTO inv3 = new PersonalOutcome.InvestorDTO();
            inv1.closingInfo = closingInfo;
            inv1.investorInfo = new PersonalOutcome.InvestorInformation("Sujatja Selvaraj", "789 Certent", "A-Team Team", "Desk 789", "Pleasanton", "Dublin", "CA", "95822", "USA");

            List<PersonalOutcome.SummaryDTO> summList3 = new List<PersonalOutcome.SummaryDTO>();
            summList3.Add(new PersonalOutcome.SummaryDTO("Carve-Out 2", -1, 6895000, 0, "nm"));
            summList3.Add(new PersonalOutcome.SummaryDTO("Common", 5000, 259963, 0, "nm"));
            summList3.Add(new PersonalOutcome.SummaryDTO("2020 Option Plan", 8700, 452336, 10875, "41.6x"));
            summList3.Add(new PersonalOutcome.SummaryDTO("Totals", 8700, 1052471, 11010, "95.6x"));
            inv3.SummaryList = summList3;

            List<PersonalOutcome.CarveOutDTO> coList3 = new List<PersonalOutcome.CarveOutDTO>();
            coList3.Add(new PersonalOutcome.CarveOutDTO("Carve-Out 1", "Fixed Rate %", 6895000));
            coList3.Add(new PersonalOutcome.CarveOutDTO("Totals", "", 6895000));
            inv3.CarveOutList = coList3;

            List<PersonalOutcome.OptionPlanDTO> opList3 = new List<PersonalOutcome.OptionPlanDTO>();
            opList3.Add(new PersonalOutcome.OptionPlanDTO("2020 Option Plan", Convert.ToDateTime("1/1/2020"), 1000, Convert.ToDecimal(1.50), 1000, 1000, 1500, 51993, "34.7x"));
            opList3.Add(new PersonalOutcome.OptionPlanDTO("Totals", Convert.ToDateTime("1/1/1900"), 1000, -1, 1000, 1000, 1500, 51993, "34.7x"));
            inv3.OptionPlanList = opList3;

            List<PersonalOutcome.CommonStockDTO> csList3 = new List<PersonalOutcome.CommonStockDTO>();
            csList3.Add(new PersonalOutcome.CommonStockDTO("Common", Convert.ToDateTime("1/1/2017"), 5000, Convert.ToDecimal(1.00), Convert.ToDecimal(51.9926), 259963, 0, "" ));
            csList3.Add(new PersonalOutcome.CommonStockDTO("Totals", Convert.ToDateTime("1/1/1900"), 5000, -1, -1, 259963, 0, ""));
            inv3.CommonStockList = csList3;

            invList.Add(inv3);

            //////////////////////////////////////////////////////////////////////////////////////

            PersonalOutcome.InvestorDTO inv4 = new PersonalOutcome.InvestorDTO();
            inv1.closingInfo = closingInfo;
            inv1.investorInfo = new PersonalOutcome.InvestorInformation("Nils Hedglin", "ABC Certent", "A-Team Team", "Desk ABC", "Sacramento", "Roseville", "CA", "95822", "USA");

            List<PersonalOutcome.SummaryDTO> summList4 = new List<PersonalOutcome.SummaryDTO>();
            summList4.Add(new PersonalOutcome.SummaryDTO("Carve-Out 1", -1, 150000, 0, "nm"));
            summList4.Add(new PersonalOutcome.SummaryDTO("Carve-Out 2", -1, 12500, 0, "nm"));
            summList4.Add(new PersonalOutcome.SummaryDTO("Carve-Out Varialbe $", -1, 150000, 0, "nm"));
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
            prList4.Add(new PersonalOutcome.PreferredStockDTO("Totals", Convert.ToDateTime("1/1/1900"), 50250, -1, "", 50250, 2662879, "41.6x"));
            inv4.PreferredStockList = prList4;

            List<PersonalOutcome.ConvertibleDebtDTO> cdList4 = new List<PersonalOutcome.ConvertibleDebtDTO>();
            cdList4.Add(new PersonalOutcome.ConvertibleDebtDTO("Convertible Debt 1", Convert.ToDateTime("1/1/2019"), 235000, Convert.ToDecimal(2.00), 44392, "Debt to be Converted", 139696, 763161, "30.9x"));
            cdList4.Add(new PersonalOutcome.ConvertibleDebtDTO("Totals", Convert.ToDateTime("1/1/1900"), 235000, -1, 44392, "", 139696, 763161, "30.9x"));
            inv4.ConvertableDebtList = cdList4;

            invList.Add(inv4);

            //////////////////////////////////////////////////////////////////////////////////////

            PersonalOutcome.InvestorDTO inv5 = new PersonalOutcome.InvestorDTO();
            inv1.closingInfo = closingInfo;
            inv1.investorInfo = new PersonalOutcome.InvestorInformation("Ramya Swaminathan", "DEF Certent", "A-Team Team", "", "", "Pleasanton", "CA", "95822", "USA");

            List<PersonalOutcome.SummaryDTO> summList5 = new List<PersonalOutcome.SummaryDTO>();
            summList5.Add(new PersonalOutcome.SummaryDTO("Carve-Out 2", -1, 2500000, 0, "nm"));
            summList5.Add(new PersonalOutcome.SummaryDTO("Totals", 0, 2500000, 0, "nm"));
            inv5.SummaryList = summList4;

            List<PersonalOutcome.CarveOutDTO> coList5 = new List<PersonalOutcome.CarveOutDTO>();
            coList5.Add(new PersonalOutcome.CarveOutDTO("Carve-Out 2", "Fixed Rate %", 2500000));
            coList5.Add(new PersonalOutcome.CarveOutDTO("Totals", "", 2500000));
            inv5.CarveOutList = coList5;

            invList.Add(inv5);

            //////////////////////////////////////////////////////////////////////////////////////

            PersonalOutcome.InvestorDTO inv6 = new PersonalOutcome.InvestorDTO();
            inv1.closingInfo = closingInfo;
            inv1.investorInfo = new PersonalOutcome.InvestorInformation("Arpana Mansfield", "1A2 Certent", "A-Team Team", "", "", "Dublin", "CA", "95822", "USA");

            List<PersonalOutcome.SummaryDTO> summList6 = new List<PersonalOutcome.SummaryDTO>();
            summList6.Add(new PersonalOutcome.SummaryDTO("Carve-Out 1", -1, 275000, 0, "nm"));
            summList6.Add(new PersonalOutcome.SummaryDTO("Carve-Out 2", -1, 3750000, 0, "nm"));
            summList6.Add(new PersonalOutcome.SummaryDTO("2020 Option Plan", -1, 57192, 0, "nm"));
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
            opList6.Add(new PersonalOutcome.OptionPlanDTO("Totals", Convert.ToDateTime("1/1/1900"), 1100, -1, 1100, 1100, 3350, 57192, "17.1x"));
            inv6.OptionPlanList = opList6;


            invList.Add(inv6);

            //////////////////////////////////////////////////////////////////////////////////////

            PersonalOutcome.InvestorDTO inv7 = new PersonalOutcome.InvestorDTO();
            inv1.closingInfo = closingInfo;
            inv1.investorInfo = new PersonalOutcome.InvestorInformation("Matthew Lee", "B2C Certent", "Product Team", "", "", "Somewhere in the Mountain Time Zone", "CA", "95822", "USA");

            List<PersonalOutcome.SummaryDTO> summList7 = new List<PersonalOutcome.SummaryDTO>();
            summList7.Add(new PersonalOutcome.SummaryDTO("Carve-Out 1", -1, 100000, 0, "nm"));
            summList7.Add(new PersonalOutcome.SummaryDTO("Carve-Out Variable $", -1, 450000, 0, "nm"));
            summList7.Add(new PersonalOutcome.SummaryDTO("Carve-Out Test", -1, 50000, 0, "nm"));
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
            csList7.Add(new PersonalOutcome.CommonStockDTO("Totals", Convert.ToDateTime("1/1/1900"), 5000, -1, -1, 259963, 0, ""));
            inv7.CommonStockList = csList7;


            List<PersonalOutcome.OptionPlanDTO> opList7 = new List<PersonalOutcome.OptionPlanDTO>();
            opList7.Add(new PersonalOutcome.OptionPlanDTO("2020 Option Plan", Convert.ToDateTime("12/31/2020"), 1000, Convert.ToDecimal(3.00), 1000, 1000, 3000, 51993, "17.3x"));
            opList7.Add(new PersonalOutcome.OptionPlanDTO("", Convert.ToDateTime("6/30/2020"), 100, Convert.ToDecimal(3.50), 100, 100, 350, 5199, "14.9x"));
            opList7.Add(new PersonalOutcome.OptionPlanDTO("Totals", Convert.ToDateTime("1/1/1900"), 1100, -1, 1100, 1100, 3350, 57192, "17.1x"));
            inv6.OptionPlanList = opList7;

            List<PersonalOutcome.PreferredStockDTO> prList7 = new List<PersonalOutcome.PreferredStockDTO>();
            prList7.Add(new PersonalOutcome.PreferredStockDTO("Preferred Stock Convertible Series A", Convert.ToDateTime("12/31/2021"), 1000, Convert.ToDecimal(1.00), "Convert and Participate", 1000, 52993, "53.0x"));
            prList7.Add(new PersonalOutcome.PreferredStockDTO("Totals", Convert.ToDateTime("1/1/1900"), 1000, -1, "", 1000, 52993, "53.0"));
            inv7.PreferredStockList = prList7;

            List<PersonalOutcome.WarrantDTO> wList7 = new List<PersonalOutcome.WarrantDTO>();
            wList7.Add(new PersonalOutcome.WarrantDTO("Common Warrants", Convert.ToDateTime("10/28/2020"), 100, Convert.ToDecimal(0.1), Convert.ToDecimal(51.9926), Convert.ToDecimal(1.00), 5199, "5,199.3x"));
            wList7.Add(new PersonalOutcome.WarrantDTO("Totals", Convert.ToDateTime("1/1/1900"), 100, -1, -1, Convert.ToDecimal(1.00), 5199, "5,199.3x"));
            inv7.WarrantList = wList7;

            List<PersonalOutcome.ConvertibleDebtDTO> cdList7 = new List<PersonalOutcome.ConvertibleDebtDTO>();
            cdList7.Add(new PersonalOutcome.ConvertibleDebtDTO("Convertible Debt 1", Convert.ToDateTime("1/1/2019"), 250000, Convert.ToDecimal(2.00), 47226, "Debt to be Converted", 148613, 7726779, "30.9x"));
            cdList7.Add(new PersonalOutcome.ConvertibleDebtDTO("Totals", Convert.ToDateTime("1/1/1900"), 250000, -1, 47226, "", 148613, 7726779, "30.9x"));
            inv7.ConvertableDebtList = cdList7;

            invList.Add(inv7);

            //////////////////////////////////////////////////////////////////////////////////////

            return poList;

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
        public OutcomeAnalysisReturn GetOutomeAnalysisReturn(int clientID, int scenarioID, int capTableVersionId)
        {

            OutcomeAnalysisReturn oaReturn = new OutcomeAnalysisReturn();

            string filePath = Directory.GetCurrentDirectory();

            string oaString = File.ReadAllText(filePath + @"/outcomeanalysisreturn.json"); 

            oaReturn = JsonConvert.DeserializeObject<OutcomeAnalysisReturn>(oaString);

            return oaReturn;
        }

        [Transaction]
        public List<WaterfallAnalysis> GetWaterfalAnalysis()
        {

            List<WaterfallAnalysis> wfAnalysis = new List<WaterfallAnalysis>();

            string filePath = Directory.GetCurrentDirectory();

            string wfString = File.ReadAllText(filePath + @"/waterfalanalysis.json");

            wfAnalysis = JsonConvert.DeserializeObject<List<WaterfallAnalysis>>(wfString);

            return wfAnalysis;
        }

        [Transaction]
        public DataTable ReturnRecordset(string procName, Dictionary<string, object> paramList, Dictionary<string, object> outParams = null)
        {
            DataTable dataTable = null;

            using (var dataCon = new OracleConnection(context.Database.Connection.ConnectionString))
            using (var command = new OracleCommand(procName, dataCon))
            using (var dataAdapt = new OracleDataAdapter(command))
            {  
                command.CommandType = CommandType.StoredProcedure;
                if (_commandTimeout > 0)
                    command.CommandTimeout = _commandTimeout;

                AddParametersToCommand(command, paramList, outParams, false);

                // Get the data reader
                dataTable = new DataTable();

                var qStart = DateTime.Now;
                dataAdapt.Fill(dataTable);
                //PrintQuery(command, DateTime.Now - qStart);
                SetOutputParameters(command, outParams);
                dataTable.CaseSensitive = false;
            }
            return dataTable;
        }

        [Transaction]
        public DataSet ReturnDataset(string procName, Dictionary<string, object> paramList, Dictionary<string, object> outParams = null)
        {            
            DataSet results = null;

            using (var dataCon = new OracleConnection(context.Database.Connection.ConnectionString))
            using (var command = new OracleCommand(procName, dataCon))
            using (var dataAdapt = new OracleDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                if (_commandTimeout > 0)
                    command.CommandTimeout = _commandTimeout;
                AddParametersToCommand(command, paramList, outParams, false);

                results = new DataSet();

                var qStart = DateTime.Now;
                dataAdapt.Fill(results);
                //PrintQuery(command, DateTime.Now - qStart);
                SetOutputParameters(command, outParams);
                results.CaseSensitive = false;
            }
            return results;
        }

        [Transaction]
        public int ExecuteQuery(string procName, Dictionary<string, object> paramList, bool hasReturn, Dictionary<string, object> outParams = null)
        {
            int retVal = 0;
            // Get a new database connection
            using (var dataCon = new OracleConnection(context.Database.Connection.ConnectionString))
            using (var command = new OracleCommand(procName, dataCon))
            {
                command.CommandType = CommandType.StoredProcedure;
                if (_commandTimeout > 0)
                    command.CommandTimeout = _commandTimeout;

                AddParametersToCommand(command, paramList, outParams, hasReturn);
                // Execute
                var qStart = DateTime.Now;
                command.ExecuteNonQuery();
                //PrintQuery(command, DateTime.Now - qStart);

                if (hasReturn)
                    retVal = (int)command.Parameters[ReturnValueParameterName].Value;
                SetOutputParameters(command, outParams);
            }
            return retVal;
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
        private static void AddParametersToCommand(OracleCommand command, Dictionary<string, object> paramList, Dictionary<string, object> outParams, bool hasReturn)
        {
            //	Add input parameters
            if (paramList?.Any() ?? false)
                paramList.ToList().ForEach(kv => command.Parameters.Add(kv.Key, kv.Value));

            //	Add output parameters
            if (outParams?.Any() ?? false)
            {
                outParams.ToList().ForEach(kv =>
                {
                    var isInput = command.Parameters.Contains(kv.Key);
                    var p = isInput ? command.Parameters[kv.Key] : command.Parameters.Add(kv.Key, kv.Value);
                    p.Direction = isInput ? ParameterDirection.InputOutput : ParameterDirection.Output;
                    //	Convert null to DBNull or it will fail in most cases
                    if (p.Value == null) p.Value = DBNull.Value;
                });
            }

            //	Add return parameters
            if (hasReturn)
            {
                command.Parameters.Add(ReturnValueParameterName, SqlDbType.Int);
                command.Parameters[ReturnValueParameterName].Direction = ParameterDirection.ReturnValue;
            }

            //	Set all variable lengths to max
            command.Parameters.Cast<OracleParameter>().ToList().ForEach(p =>
            {
                if (p.OracleDbType.In(OracleDbType.Varchar2, OracleDbType.NVarchar2/*, OracleDbType.VarBinary*/))
                    p.Size = 0;
            });
        }

        [Trace]
        private static void SetOutputParameters(OracleCommand command, Dictionary<string, object> outParams)
        {
            //	Set output values if requested
            if (outParams?.Any() ?? false)
                outParams.Keys.ToList().ForEach(o => outParams[o] = command.Parameters[o].Value);
        }

        [Trace]
        private void RegisterReportExecutors()
        {
            reportExecutors["PIU_EXIT_TABLE_SUMMARY"] = (companyId, filters) => GetPIUExitReport(companyId, DateTime.Parse(filters.First(x => x.FilterCode == "ReportDateRange").ReportFilterItems.Last().Value), true );
            reportExecutors["PIU_EXIT_TABLE_DETAIL"] = (companyId, filters) => GetPIUExitReport(companyId, DateTime.Parse(filters.First(x => x.FilterCode == "ReportDateRange").ReportFilterItems.Last().Value), false);
            reportExecutors["Break_Point_Analyzer"] = (companyId, filters) => GetBreakpointReport(1, 1, System.DateTime.Now);
        }

        [Transaction]
        public PIUExitReport GetPIUExitReport(int companyId, DateTime exitDate, bool summary)
        {
            PIUExitReport report = new PIUExitReport();
            report.LoadReport();

            return report;
        }
    }
}