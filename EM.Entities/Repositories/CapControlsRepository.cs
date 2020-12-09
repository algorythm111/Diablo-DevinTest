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
            brList.Add(new BreakpointReport(13311934, 0.010000000262016200000000m , "Common Warrants @ $0.01", "Warrants convert into common stock"));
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
            reportExecutors["Break_Point_Analyzer"] = (companyId, filters) => GetBreakpointReport(1, 1, System.DateTime.Now);
        }

        [Transaction]
        public PIUExitReport GetPIUExitReport(int companyId, DateTime exitDate, bool summary)
        {
            PIUExitReport report = new PIUExitReport();
            report.LoadReport();

            return report;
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
                var p34 = new OracleParameter("p_coRangesWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p35 = new OracleParameter("p_coWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p36 = new OracleParameter("p_COSSeniorWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p37 = new OracleParameter("p_conWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p38 = new OracleParameter("p_debtWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p39 = new OracleParameter("p_divWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p40 = new OracleParameter("p_planWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p41 = new OracleParameter("p_liqWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p42 = new OracleParameter("p_prefWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p43 = new OracleParameter("p_redWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p44 = new OracleParameter("p_ssSchedWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p45 = new OracleParameter("p_ssWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p46 = new OracleParameter("p_SARWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p47 = new OracleParameter("p_warrantsWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p48 = new OracleParameter("p_warrant", OracleDbType.RefCursor, ParameterDirection.Output);
                var p49 = new OracleParameter("p_SARFMV", OracleDbType.RefCursor, ParameterDirection.Output);
                var p50 = new OracleParameter("p_optionGrantType", OracleDbType.RefCursor, ParameterDirection.Output);
                var p51 = new OracleParameter("p_seriesIssueStatus", OracleDbType.RefCursor, ParameterDirection.Output);
                var p52 = new OracleParameter("p_secIssueType", OracleDbType.RefCursor, ParameterDirection.Output);
                var p53 = new OracleParameter("p_freq", OracleDbType.RefCursor, ParameterDirection.Output);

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

        #endregion
    }
}