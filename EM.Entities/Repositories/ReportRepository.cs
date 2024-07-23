
#region IMPORTANT STUFF
//                                                         o                                                        
//                                                        /\                                                                     
//                                                       /::\                                                                        
//                                                      /::::\                                                                         
//                                                     /\::::/\                                                                          
//                                                    /\ \::/\ \                                                                                                                          
//                                                   /\ \ \/\ \ \                  ,|     
//                                                  /  \ \ \ \ \ \                //|                              ,|
//                                                 /    \ \ \ \ \/              //,/                             -~ |
//                                                /      \ \ \ \/             // / |                         _-~   /  ,
//                                               /        \ \ \/            /'/ / /                       _-~   _/_-~ |
//                                              /          \ \/            ( ( / /'                   _ -~     _-~ ,/'
//                                             /            \/              \~\/'/|             __--~~__--\ _-~  _/,
//                                            /                     ,,)))))));, \/~-_ __--~~  --~~__/~_-~ /
//                                           /                   __))))))))))))));,>/\   /        __--~~  \-~~_-~
//                                                             -\(((((''''(((((((( >~\/     --~~__--~' _-~ ~|
//                                                    --==//////((''  .     `)))))), /     ___---~~  ~~\~~__--~ 
//                                                            ))| @    ;-.     (((((/           __--~~~'~~/
//                                                            ( `|    /  )      )))/      ~~~~~__\__---~~__--~~--_
//                                                               |   |   |       (/      ---~~~/__-----~~  ,;::'  \         ,
//                                                               o_);   ;        /      ----~~/           \,-~~~\  |       /|
//                                                                     ;        (      ---~~/         `:::|      |;|      < >
//                                                                    |   _      `----~~~~'      /      `:|       \;\_____// 
//                                                              ______/\/~    |                 /        /         ~------~
//                                                            /~;;.____/;;'  /          ___----(   `;;;/               
//                                                           / //  _;______;'------~~~~~    |;;/\    /          
//                                                          //  | |                        /  |  \;;,\              
//                                                         (<_  | ;                      /',/-----'  _>
//                                                          \_| ||_                     //~;~~~~~~~~~ 
//                                                              `\_|                   (,~~
//                                                                                      \~\ 
//                                                                                       ~~
//
#endregion
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Reports.Enums;
using EM.DTO.Reports;
using EM.Entities.Enums;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Reports;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using EM.Utilities.Helpers;
using LinqKit;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class ReportRepository : SessionInfoRepository, IReportRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<ReportRepository>();

        private static readonly List<string> _vbReports = new List<string>
        {
            "ACCT006",
            "ACCT007",
            "ACCT009",
            "ACCT019",
            "CAP001",
            "CAP002",
//            "CAP003",
            "ACT007",
            "ACCT010",
            "ACCT002",
            "ACT_PARTSTMT_RS",
            "ACT_PARTSTMT_COMP_EMP",
            "ACT_PARTSTMT_RS_EMP",
            "ACT009",
            "CE-CAPITALIZATION-OLD",
            "USER10003174",
            "USER10004668",
            "ACT_PARTSTMT_EX_EMP",
            "ACT_PARTSTMT_COMP",
            "OPT_GRT_TIMING",
            "PART_SUMMARY",
            "ACT_PARTSTMT_EX",
            "ACT_PARTSTMT_EX_EMP",
            "LEG001"
//            "LEG003"
        };

        private static readonly List<string> validFilters = new List<string>
        {
            "department",
            "title",
            "branch",
            "section",
            "experiencegroup",
            "subsidiary",
            "awardlabel",
            "planname",
            "acctstandard",
            "twoclass",
            "samplefrequency",
            "diveqpaytype",
            "diveqpaydate",
            "homecountry",
            "hostcountry",
            "vestdates",
            "perfcycledates",
            "issuetype",
            "securitystatus",
            "grantstatus",
            "awardtype",
            "state",
            "country",
            "taxentity",
            "employeestatus",
            "employeestatus1",
            "granteetype",
            "grantee",
            //"security", WI 54931. Removed from header
            "securityname",
            "securitysingle",
            "percentagethreshold",
            "certificatechainnumber",
            "certificatechainprefix",
            "awardnumber",
            "esppplan",
            "espp_ops",
            "espp_pps",
            "forfeitpercent",
            "hypomarketprice",
            "taxrate",
            "fairvalue",
            "div_aw_nonforf",
            "div_aw_ff_nonff"
            //,
            //"vestingtranche",
            //"postforfrate",
            //"grantdate",
            //"sharesgranted",
            //"exerciseprice",
            //"volatilityrate",
            //"pricingterm",
            //"marketprice",
            //"riskfreerate",
            //"dividendrate",
            //"forfratemethod"

        };

        private readonly ICommunicationRepository _communicationRepository;
        private readonly IFeatureRepository _featureRepository;
        private readonly IUserRepository _userRepo;
        private readonly ICompanyRepository _companyRepo;
        private readonly ICapControlsRepository _capControlsRepository;

        //Max length to Param Value
        private static readonly int MaxLengthParamValue = 2000;

        public ReportRepository(
            IOracleContext databaseContext,
            ICommunicationRepository communicationRepository,
            IFeatureRepository featureRepository,
            IUserRepository userRepository,
            ICompanyRepository companyRepository,
            ICapControlsRepository capControlsRepository
        ) : base(databaseContext)
        {
            _communicationRepository = communicationRepository;
            _featureRepository = featureRepository;
            _userRepo = userRepository;
            _companyRepo = companyRepository;
            _capControlsRepository = capControlsRepository;
        }

        #region Batch Report 

        [Transaction]
        public List<BatchReport> GetAllBatchReports(int companyId, int roleId)
        {
            return QueryBatchReports(companyId, roleId);
        }

        /// <summary>
        /// Get Batch Report by Id, uses the private QueryBatchReport and grabs first
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="batchReportId"></param>
        /// <returns></returns>
        [Transaction]
        public BatchReport GetBatchReportById(int companyId, int batchReportId)
        {
            return QueryBatchReports(companyId, batchReportId: batchReportId).FirstOrDefault();
        }

        /// <summary>
        /// creates or updates a batch report
        /// </summary>
        /// <param name="batchReport"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult PersistBatchReport(BatchReport batchReport)
        {
            var result = new SaveResult();
            EMS_REPORT_BATCH entity = null;

            if (batchReport.Id != 0)
                entity =
                    context.EMS_REPORT_BATCH.FirstOrDefault(
                        x => x.COMPANYID == batchReport.CompanyId && x.REPORTBATCHID == batchReport.Id);

            if (entity == null)
            {
                entity = new EMS_REPORT_BATCH();
                var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_REPORT_BATCH.NEXTVAL FROM DUAL");
                entity.REPORTBATCHID = key.FirstOrDefault();
                entity.COMPANYID = batchReport.CompanyId;
                entity.ROLEID = batchReport.RoleId;
                context.EMS_REPORT_BATCH.Add(entity);
            }

            entity.BATCHNAME = batchReport.RunBatchOnce
                ? "RunOnceBatch " + batchReport.BatchName
                : batchReport.BatchName;

            entity.DESTINATIONFOLDER = batchReport.DestinationFolder;
            entity.RUNONCEBATCHFLAG = batchReport.RunBatchOnce ? "Y" : "N";
            entity.APPENDJOBNBRFLAG = batchReport.AppendJobNumberInName ? "Y" : "N";
            entity.PREFIXCLIENTCOMPANYIDFLAG = batchReport.PrefixClientCompanyIdInName ? "Y" : "N";
            entity.INCLUDEFISCALPERIODCODEFLAG = batchReport.IncludeFiscalPeriodInName ? "Y" : "N";
            entity.INCLUDEDATEFLAG = batchReport.IncludeDateInName ? "Y" : "N";
            entity.SUPPRESSREPORTPARAMETERSONCSV = batchReport.SuppressReportParametersOnCSV ? "Y" : "N";
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = batchReport.UserId;
            entity.FTPFLAG = batchReport.FtpReport ? "Y" : "N";
            entity.FTPDOMAIN = batchReport.FtpProfile.FtpDomain;
            entity.FTPPASSWORD = batchReport.FtpProfile.Password;
            entity.FTPUSERNAME = batchReport.FtpProfile.Username;

            try
            {
                result.RecordsChanged += context.SaveChanges();
                result.CreatedIds.Add(entity.REPORTBATCHID.ToInt());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save batch report");
                result.Errors.Add("Database error during save operation");
            }

            // save the FAS report as a report for this batch report, but only if previous save was successful 
            //  this is important so we dont create ghost batch report entries.
            if (result.Successful
                && batchReport.IncludePlanFasParameterReport
                &&
                context.EMS_REPORT_BATCH_ENTRY.Where(r => r.REPORTBATCHID == entity.REPORTBATCHID)
                    .Count(x => x.REPORTCODE == "FAS_PLAN_PARAMS") < 1)
            {
                var saveFASReport = AddBatchReportEntry(entity.REPORTBATCHID.ToInt(), "FAS_PLAN_PARAMS", false);
            }

            return result;
        }

        /// <summary>
        /// Set type flags on all batch entries of batch report 
        /// </summary>
        /// <param name="batchReportId"></param>
        /// <param name="batchReportTypes"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult SaveBatchReportTypes(int batchReportId, BatchReportTypesDTO batchReportTypes, int companyId)
        {
            var result = new SaveResult();

            bool showParametersOnReports = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.SHOWPARAMETERSONREPORTS == "Y";
            var batchReportEntries = context.EMS_REPORT_BATCH_ENTRY.Where(o => o.REPORTBATCHID == batchReportId);

            foreach (var batchReportEntry in batchReportEntries)
            {
                batchReportEntry.CREATEPDFFLAG = batchReportTypes.CreatePDF ? "Y" : "N";
                batchReportEntry.CREATECCSVFLAG = batchReportTypes.CreateCCSV ? "Y" : "N";
                batchReportEntry.CREATECSVFLAG = batchReportTypes.CreateCSV ? "Y" : "N";
                batchReportEntry.CREATEXLSXFLAG = batchReportTypes.CreateXLSX ? "Y" : "N";
                batchReportEntry.CREATEXXLSXFLAG = batchReportTypes.CreateXXLSX ? "Y" : "N";
                batchReportEntry.CREATEHTMLFLAG = batchReportTypes.CreateHTML ? "Y" : "N";
                batchReportEntry.CREATETSVFLAG = batchReportTypes.CreateTSV ? "Y" : "N";
                batchReportEntry.CREATECSVZIPFLAG = batchReportTypes.CreateCSV && showParametersOnReports ? "Y" : "N";
                batchReportEntry.CREATECCSVZIPFLAG = batchReportTypes.CreateCCSV && showParametersOnReports ? "Y" : "N";
                batchReportEntry.CREATETSVZIPFLAG = batchReportTypes.CreateTSV && showParametersOnReports ? "Y" : "N";
            }

            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save batch report types");
                result.Errors.Add("Failed to save batch report types");
            }

            return result;
        }

        /// <summary>
        /// delete a batch report!
        /// </summary>
        /// <param name="batchReportId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult DeleteBatchReport(int batchReportId, int userId)
        {
            return DeleteByPrimaryKey("ems_report_batch", "reportbatchid", batchReportId.ToString(), userId);
        }

        [Transaction]
        public ISaveResult CopyBatchReport(int batchReportId, int companyId, int userId)
        {
            var result = new SaveResult();
            var sourceEntity = context.EMS_REPORT_BATCH.FirstOrDefault(x => x.COMPANYID == companyId && x.REPORTBATCHID == batchReportId);

            if (sourceEntity == null)
            {
                result.Errors.Add("Batch report not found");
                return result;
            }

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    var batchReportCopyName = NextBatchReportCopyName(companyId, sourceEntity.BATCHNAME ?? "");

                    var newBatchReportId = context.Database.SqlQuery<int>("SELECT SEQ_EMS_REPORT_BATCH.NEXTVAL FROM DUAL").FirstOrDefault();

                    var entity = new EMS_REPORT_BATCH()
                    {
                        REPORTBATCHID = newBatchReportId,
                        COMPANYID = companyId,
                        ROLEID = sourceEntity.ROLEID,
                        BATCHNAME = batchReportCopyName,
                        DESTINATIONFOLDER = sourceEntity.DESTINATIONFOLDER,
                        RUNONCEBATCHFLAG = sourceEntity.RUNONCEBATCHFLAG,
                        APPENDJOBNBRFLAG = sourceEntity.APPENDJOBNBRFLAG,
                        PREFIXCLIENTCOMPANYIDFLAG = sourceEntity.PREFIXCLIENTCOMPANYIDFLAG,
                        INCLUDEFISCALPERIODCODEFLAG = sourceEntity.INCLUDEFISCALPERIODCODEFLAG,
                        INCLUDEDATEFLAG = sourceEntity.INCLUDEDATEFLAG,
                        SUPPRESSREPORTPARAMETERSONCSV = sourceEntity.SUPPRESSREPORTPARAMETERSONCSV,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId,
                        FTPFLAG = sourceEntity.FTPFLAG,
                        FTPDOMAIN = sourceEntity.FTPDOMAIN,
                        FTPPASSWORD = sourceEntity.FTPPASSWORD,
                        FTPUSERNAME = sourceEntity.FTPUSERNAME,
                    };
                    context.EMS_REPORT_BATCH.Add(entity);

                    result.RecordsChanged += context.SaveChanges();
                    result.CreatedIds.Add(newBatchReportId);
                    using (var cmd = new OracleCommand("sp_ems_copy_report_batch", context.Database.Connection as OracleConnection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.BindByName = true;
                        cmd.Parameters.Add("InExistingReportBatchID", OracleDbType.Int32).Value = batchReportId;
                        cmd.Parameters.Add("InNewReportBatchID", OracleDbType.Int32).Value = newBatchReportId;
                        cmd.ExecuteNonQuery();
                    }

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    Log.Error(ex, "Failed to save batch report");
                    result.Errors.Add("Database error during save operation");
                }
            }

            return result;
        }

        /// <summary>
        /// Find a batch name (of the form "OriginalName - Copy", "OriginalName - Copy 2", etc.) that is not taken by any existing batch
        /// </summary>
        private string NextBatchReportCopyName(int companyId, string sourceBatchName)
        {
            var existingCopies = new HashSet<string>(
                context.EMS_REPORT_BATCH
                    .Where(x => x.COMPANYID == companyId && x.BATCHNAME.StartsWith(sourceBatchName + " - Copy"))
                    .Select(x => x.BATCHNAME));

            string batchCopyName;
            int copyIndex = 0;
            do
            {
                copyIndex++;
                batchCopyName = sourceBatchName + " - Copy" + (copyIndex > 1 ? " " + copyIndex : "");
            } while (existingCopies.Contains(batchCopyName));

            return batchCopyName;
        }

        /// <summary>
        /// private query batch reports
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <param name="batchReportId"></param>
        /// <returns></returns>
        [Trace]
        private List<BatchReport> QueryBatchReports(int companyId, int? roleId = null, int? batchReportId = null)
        {
            var reportFolder = ConfigurationManager.AppSettings["Int_Report_Folder"];
            var predicate = PredicateBuilder.True<EMS_REPORT_BATCH>();
            predicate = predicate.And(x => x.RUNONCEBATCHFLAG == "N");
            predicate = predicate.And(x => x.COMPANYID == companyId);
            if (batchReportId.HasValue) predicate = predicate.And(x => x.REPORTBATCHID == batchReportId);
            if (roleId.HasValue)
                if (roleId.Value == (int)RoleEnum.Batch_Reporting_Only)
                    predicate = predicate.And(x => x.ROLEID == roleId);

            var entities = context.EMS_REPORT_BATCH.AsExpandable().Where(predicate).Select(b => new
            {
                ReportBatchId = b.REPORTBATCHID,
                BatchName = b.BATCHNAME,
                DestinationFolder = b.DESTINATIONFOLDER.Replace(reportFolder, "~\\"),
                CompanyName = b.BS__EMS_COMPANY.COMPANYNAME,
                CompanyId = b.COMPANYID,
                AppendJobNum = b.APPENDJOBNBRFLAG == "Y",
                PrefixClientCoId = b.PREFIXCLIENTCOMPANYIDFLAG == "Y",
                IncludeFiscalPeriod = b.INCLUDEFISCALPERIODCODEFLAG == "Y",
                IncludeDate = b.INCLUDEDATEFLAG == "Y",
                FtpReports = b.FTPFLAG == "Y",
                SuppressReportParametersOnCSV = b.SUPPRESSREPORTPARAMETERSONCSV == "Y",
                FtpUserName = b.FTPUSERNAME,
                FtpPassword = b.FTPPASSWORD,
                FtpDomain = b.FTPDOMAIN,
                HasSchedule = context.EMS_REPORT_BATCH_SCHEDULES.Count(x => x.REPORTBATCHID == b.REPORTBATCHID) > 0,
                ScheduleStatus = OracleFunctions.F_EMS_GET_SCHEDULE_STATUS(b.REPORTBATCHID),
                ScheduleFrequency = OracleFunctions.F_EMS_GET_SCHEDULE_FREQ(b.REPORTBATCHID),
                ScheduleNextRuntime = OracleFunctions.F_EMS_GET_SCHEDULE_NEXTRUNTIME(b.REPORTBATCHID),
                PlanFASParam = context.EMS_REPORT_BATCH_ENTRY.Where(r => r.REPORTBATCHID == b.REPORTBATCHID).Count(rbe => rbe.REPORTCODE == "FAS_PLAN_PARAMS")
            });

            var batchList = new List<BatchReport>();
            foreach (var e in entities.ToList())
            {
                var br = new BatchReport();
                br.Id = e.ReportBatchId.ToInt();
                br.BatchName = e.BatchName;
                br.DestinationFolder = e.DestinationFolder;
                br.CompanyName = e.CompanyName;
                br.CompanyId = e.CompanyId.ToInt();
                br.IncludePlanFasParameterReport = e.PlanFASParam > 0;
                br.AppendJobNumberInName = e.AppendJobNum;
                br.PrefixClientCompanyIdInName = e.PrefixClientCoId;
                br.IncludeFiscalPeriodInName = e.IncludeFiscalPeriod;
                br.IncludeDateInName = e.IncludeDate;
                br.FtpReport = e.FtpReports;
                br.SuppressReportParametersOnCSV = e.SuppressReportParametersOnCSV;
                br.FtpProfile = new FtpProfile
                {
                    FtpDomain = e.FtpDomain,
                    Username = e.FtpUserName,
                    Password = e.FtpPassword
                };
                br.HasSchedule = e.HasSchedule;
                br.Schedule = new BatchReportSchedule()
                {
                    ScheduleStatus = e.ScheduleStatus,
                    ScheduleFrequency = e.ScheduleFrequency,
                    ScheduleNextRuntime = e.ScheduleStatus == "Active" ? e.ScheduleNextRuntime : "N/A"
                };
                if (batchReportId != null)
                {
                    br.Reports = context.EMS_REPORT_BATCH_ENTRY.Where(x => x.REPORTBATCHID == batchReportId).Select(x => new BatchReportEntry
                    {
                        Id = (int)x.REPORTBATCHENTRYID,
                        ReportBatchId = (int)e.ReportBatchId,
                        ReportCode = x.EMS_REPORT.REPORTCODE,
                        ReportName = x.EMS_REPORT.REPORTNAME,
                        ReportProcessingOrder = (int)x.REPORTPROCESSINGORDER,
                        CreateCSV = x.CREATECSVFLAG == "Y",
                        CreateCCSV = x.CREATECCSVFLAG == "Y",
                        CreatePDF = x.CREATEPDFFLAG == "Y",
                        CreateHTML = x.HTMLFILENAME == "Y",
                        CreateTSV = x.TSVFILENAME == "Y",
                        CreateXLSX = x.XLSXFILENAME == "Y",
                        CreateXXLSX = x.XXLSXFILENAME == "Y",
                        CreateCSVZip = x.CREATECSVZIPFLAG == "Y",
                        CreateCCSVZip = x.CREATECCSVZIPFLAG == "Y",
                        CreateTSVZip = x.CREATETSVZIPFLAG == "Y",
                        PDFFileName = x.PDFFILENAME,
                        CSVFileName = x.CSVFILENAME,
                        CCSVFileName = x.CCSVFILENAME,
                        XLSXFileName = x.XLSXFILENAME,
                        XXLSXFileName = x.XXLSXFILENAME,
                        HTMLFileName = x.HTMLFILENAME,
                        TSVFileName = x.TSVFILENAME,
                        CSVZipFileName = x.CSVZIPFILENAME,
                        CCSVZipFileName = x.CCSVZIPFILENAME,
                        TSVZipFileName = x.TSVZIPFILENAME,
                        SummaryOnly = x.SUMMARYONLYFLAG == "Y",
                        PrintLayout = x.EMS_REPORT.PRINTLAYOUT,
                        PaperSize = x.EMS_REPORT.PAPERSIZE,
                        ExcludeReportParameters = x.EXCLUDEREPORTPARAMETERS == "Y",
                    }).OrderBy(x => x.ReportProcessingOrder).ToList();
                }
                batchList.Add(br);
            }
            return batchList;
        }

        #endregion

        #region Batch Report Entry

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Transaction]
        public Dictionary<int, string> GetReportCategories()
        {
            var categories = context.EMS_REPORT_CATEGORIES.Select(x => new
            {
                Id = x.CATEGORYID,
                Name = x.CATEGORYNAME
            })
            .AsEnumerable()
            .ToSafeDictionary(x => x.Id.ToInt(), x => x.Name, x => !String.IsNullOrEmpty(x.Name));

            return categories;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        [Transaction]
        public Dictionary<int, string> GetReportSubcategories(int? categoryId = null)
        {
            var predicate = PredicateBuilder.True<EMS_REPORT_SUBCATEGORY>();
            if (categoryId.HasValue) predicate = predicate.And(x => x.CATEGORYID == categoryId.Value);

            var subcategories = context.EMS_REPORT_SUBCATEGORIES.AsExpandable().Where(predicate).Select(x => new
            {
                Id = x.SUBCATEGORYID,
                Name = x.SUBCATEGORYNAME
            }).AsEnumerable()
            .ToSafeDictionary(x => x.Id.ToInt(), x => x.Name, x => string.IsNullOrEmpty(x.Name));

            return subcategories;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Transaction]
        public List<Report> QueryReportsSimple(int companyId, int roleId, int userId)
        {
            //userId input parm for use in goodReportCodes object when userid level control implemented for ems_report_company
            var goodReportCodes = context.EMS_REPORT_COMPANY.Where(x => x.ROLEID == roleId && (x.COMPANYID == 0 || x.COMPANYID == companyId) && (x.USERID == 0 /*|| x.USERID == userId*/)).Select(x => x.REPORTCODE);
            var predicate = PredicateBuilder.True<EMS_REPORT>();

            var CompanyData = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).ToList();
            var cBlockESPPFinancialReports = CompanyData[0].BLOCKESPPFINANCIALREPORTS;
            predicate = predicate.And(x => goodReportCodes.Contains(x.REPORTCODE));
            if (cBlockESPPFinancialReports == "Y")
            {
                predicate = predicate.And(x => x.ESPPFINANCIALREPORT == "N");
            }
            predicate = predicate.And(x => !x.REPORTCODE.Equals("PIU_EXIT_TABLE_DETAIL") && !x.REPORTCODE.Equals("PIU_EXIT_TABLE_SUMMARY"));
            var entities =
                context.EMS_REPORTS.AsExpandable().Where(predicate).Select(x => new
                {
                    ReportCode = x.REPORTCODE,
                    Name = x.REPORTNAME,
                    Category = context.EMS_REPORT_CATEGORIES.Where(y => y.CATEGORYID == x.CATEGORYID).Max(y => y.CATEGORYNAME),
                    SubCategory = context.EMS_REPORT_SUBCATEGORIES.Where(
                            y => y.CATEGORYID == x.CATEGORYID && y.SUBCATEGORYID == x.SUBCATEGORYID)
                        .Max(y => y.SUBCATEGORYNAME),
                }).ToList();

            var final = entities.Select(x => new Report
            {
                ReportCode = x.ReportCode,
                Name = x.Name,
                Category = x.Category,
                SubCategory = x.SubCategory
            }).ToList();

            return final;
        }

        /// <summary>
        /// gets report details (missing filter defaults)
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="batchReportEntryId"></param>
        /// <returns></returns>
        [Transaction]
        public BatchReportEntry GetBatchReportEntryDetails(int companyId, int batchReportEntryId)
        {
            var entities = context.EMS_REPORT_BATCH_ENTRY.Where(x => x.REPORTBATCHENTRYID == batchReportEntryId).Select(x => new BatchReportEntry
            {
                Id = (int)x.REPORTBATCHENTRYID,
                ReportBatchId = (int)x.REPORTBATCHID,
                ReportCode = x.EMS_REPORT.REPORTCODE,
                ReportName = x.EMS_REPORT.REPORTNAME,
                ReportProcessingOrder = (int)x.REPORTPROCESSINGORDER,
                CreateCSV = x.CREATECSVFLAG == "Y",
                CreateCCSV = x.CREATECCSVFLAG == "Y",
                CreatePDF = x.CREATEPDFFLAG == "Y",
                CreateHTML = x.CREATEHTMLFLAG == "Y",
                CreateXLSX = x.CREATEXLSXFLAG == "Y",
                CreateTSV = x.CREATETSVFLAG == "Y",
                CreateCSVZip = x.CREATECSVZIPFLAG == "Y",
                CreateCCSVZip = x.CREATECCSVZIPFLAG == "Y",
                CreateTSVZip = x.CREATETSVZIPFLAG == "Y",
                PDFFileName = x.PDFFILENAME,
                CSVFileName = x.CSVFILENAME,
                HTMLFileName = x.HTMLFILENAME,
                XLSXFileName = x.XLSXFILENAME,
                TSVFileName = x.TSVFILENAME,
                CSVZipFileName = x.CSVZIPFILENAME,
                CCSVZipFileName = x.CCSVZIPFILENAME,
                TSVZipFileName = x.TSVZIPFILENAME,
                SummaryOnly = x.SUMMARYONLYFLAG == "Y",
                PrintLayout = x.EMS_REPORT.PRINTLAYOUT,
                PaperSize = x.EMS_REPORT.PAPERSIZE,
                ExcludeReportParameters = x.EXCLUDEREPORTPARAMETERS == "Y",
            });

            var report = entities.FirstOrDefault() ?? new BatchReportEntry();
            var reportParms = context.EMS_REPORT_BATCH_REPORT_PARAMS.Where(x => x.REPORTBATCHENTRYID == batchReportEntryId).ToList();
            report.PrintLayout = reportParms.FirstOrDefault(x => x.PARAMCODE == "printLayout")?.PARAMVALUE ?? report.PrintLayout;
            report.PaperSize = reportParms.FirstOrDefault(x => x.PARAMCODE == "paperSize")?.PARAMVALUE ?? report.PaperSize;

            var roleId = context.EMS_REPORT_BATCH.Where(x => x.REPORTBATCHID == report.ReportBatchId).Select(x => x.ROLEID);

            //replace 0 in GetFilters signature when user id when userid level control implemented for ems_report_company
            report.Filters = GetFilters(companyId, report.ReportCode, roleId.ToInt(), 0);

            reportParms.ForEach(param =>
            {
                var filter = report.Filters.Filters.FirstOrDefault(a => a.FilterCode.Trim() == param.PARAMCODE.Trim());
                if (filter != null && filter.ReportFilterItems.Any())
                {
                    if (filter.FilterType == FilterType.CheckboxDropDown || filter.FilterType == FilterType.DropDown && filter.ReportFilterItems[0].Id == "0" || filter.ReportFilterItems[0].Id.Trim().ToLower() == "all" &&
                        filter.ReportFilterItems[0].IsSelected) filter.ReportFilterItems[0].IsSelected = false;

                    var item = filter.ReportFilterItems.FirstOrDefault(a => a.Id.Trim() == param.PARAMVALUE.Trim());
                    if (item != null) item.IsSelected = true;

                }
            });

            // -> filter settings json
            var criteriaName = $"brs-{report.Id}-{companyId}";
            var criteriaJson = context.EMS_REPORT_SELECTION_SETTINGS
                                            .Where(x => x.COMPANYID == companyId && x.SELECTIONSETTINGSNAME == criteriaName)
                                            .Select(x => x.SELECTIONSJSON).FirstOrDefault();

            report.SelectedFilters = string.IsNullOrEmpty(criteriaJson) ? new ReportFilterGraph() : criteriaJson.FromJson<ReportFilterGraph>();

            return report;
        }

        /// <summary>
        /// 
        /// THIS WHOLE ROUTINE COMES FROM sys/batch_reporting/report_details.aspx.vb ln 2645
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <param name="bre"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult SaveBatchReportEntry(int companyId, int roleId, int userId, BatchReportEntry bre)
        {
            var result = new SaveResult();
            // save into EMS_REPORT_BATCH_ENTRY
            result = SaveBatchReportEntryDetails(bre, companyId);
            if (!result.Successful)
                return result;

            // save into EMS_REPORT_SELECTION_SETTINGS
            // no need to delete from table because we will update.
            var criteriaName = $"brs-{bre.Id}-{companyId}";
            var fs = JsonConvert.DeserializeObject<ReportFilterGraph>(JsonConvert.SerializeObject(bre.Filters));
            var filtersSaveResult = SaveReportCriteria(companyId, bre.ReportCode, criteriaName, fs, true);

            if (!filtersSaveResult.Successful)
                return filtersSaveResult;

            // loop through filters and build up params list so we can later save into EMS_REPORT_BATCH_REPORT_PARAM
            var reportResult = new ReportResult { Report = new Report { Type = ReportingType.BRS } };
            reportResult.BuildReportResultWithFilterGraph(bre.Filters, companyId, true, validFilters: validFilters, userName: _userRepo.GetFullUserName(userId, companyId));
            var paramsSaveResult = SaveBatchReportParams(bre, reportResult.ReportParameters, companyId, userId);

            return !paramsSaveResult.Successful ? paramsSaveResult : result;
        }

        [Trace]
        private SaveResult SaveBatchReportParams(BatchReportEntry bre, List<ReportParameter> parameters, int companyId,
            int userId)
        {
            var old = context.EMS_REPORT_BATCH_REPORT_PARAMS.Where(x => x.REPORTBATCHENTRYID == bre.Id);
            if (old.Any())
            {
                context.EMS_REPORT_BATCH_REPORT_PARAMS.RemoveRange(old);
                context.SaveChanges();
            }
            // HOW WILL ALL THE FAS PARAMS CHECKBOXES WILL BE DISPLAYED AND TREATED IN DIABLO?
            //parameters.Add(new ReportParameter
            //{
            //    ParamCode = "AcctStandard",
            //    ParamValue = "0"
            //});
            //parameters.Add(new ReportParameter
            //{
            //    ParamCode = "TwoClass",
            //    ParamValue = "0"
            //});
            parameters.Add(new ReportParameter
            {
                ParamCode = "printLayout",
                ParamValue = bre.PrintLayout
            });
            parameters.Add(new ReportParameter
            {
                ParamCode = "paperSize",
                ParamValue = bre.PaperSize
            });
            foreach (var param in parameters)
            {
                var entity = new EMS_REPORT_BATCH_REPORT_PARAM();
                var key = context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_BATCH_RPT_PARM.NEXTVAL FROM DUAL");

                entity.REPORTBATCHPARAMID = key.FirstOrDefault();
                entity.REPORTBATCHENTRYID = bre.Id;
                entity.PARAMCODE = param.ParamCode;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;

                //MUST ADD NEW CHECKBOXES HERE TO WORK IN BATCH ADMIN!!!
                if (new[] { "AwardNumber", "UseEffectiveDateForCert" }.Contains(param.ParamCode))
                {
                    entity.PARAMVALUE = (!string.IsNullOrEmpty(param.ParamValue)) ? param.ParamValue : param.ParamId?.ToString() ?? "";
                }
                else if (new[] { "NoActivityAwds", "RetElgbAwards", "StockOptions", "EmpNameVisible", "ForecastExpwoForfRate", "ShowTrancheValues" }.Contains(param.ParamCode))
                {
                    if (param.ParamValue == "" || param.ParamValue == null)
                    {
                        entity.PARAMVALUE = "false";
                    }
                    else
                    {
                        entity.PARAMVALUE = (!string.IsNullOrEmpty(param.ParamValue)) ? param.ParamValue : param.ParamId?.ToString() ?? "";
                    }
                }
                else
                {
                    entity.PARAMVALUE = param.ParamId?.ToString() ?? param.ParamValue ?? "";
                }

                if (!string.IsNullOrEmpty(entity.PARAMVALUE))
                {
                    context.EMS_REPORT_BATCH_REPORT_PARAMS.Add(entity);
                }
            }

            var result = new SaveResult();
            try
            {
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Failed saving params: " + ex.Message);
            }

            return result;
        }

        [Trace]
        private SaveResult SaveBatchReportEntryDetails(BatchReportEntry bre, int companyId)
        {
            var result = new SaveResult();
            bool showParametersOnReports = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.SHOWPARAMETERSONREPORTS == "Y";
            EMS_REPORT_BATCH_ENTRY entity = context.EMS_REPORT_BATCH_ENTRY.FirstOrDefault(x => x.REPORTBATCHENTRYID == bre.Id);

            if (entity == null)
            {
                //wtf why is it null, it should never be null!
            }

            entity.CREATECSVFLAG = bre.CreateCSV ? "Y" : "N";
            entity.CREATECCSVFLAG = bre.CreateCCSV ? "Y" : "N";
            entity.CREATEPDFFLAG = bre.CreatePDF ? "Y" : "N";
            entity.CREATEHTMLFLAG = bre.CreateHTML ? "Y" : "N";
            entity.CREATEXLSXFLAG = bre.CreateXLSX ? "Y" : "N";
            entity.CREATEXXLSXFLAG = bre.CreateXXLSX ? "Y" : "N";
            entity.CREATETSVFLAG = bre.CreateTSV ? "Y" : "N";
            entity.CREATECSVZIPFLAG = bre.CreateCSV && showParametersOnReports ? "Y" : "N";
            entity.CREATECCSVZIPFLAG = bre.CreateCCSV && showParametersOnReports ? "Y" : "N";
            entity.CREATETSVZIPFLAG = bre.CreateTSV && showParametersOnReports ? "Y" : "N";
            entity.CSVFILENAME = string.IsNullOrEmpty(bre.CSVFileName) ? entity.REPORTCODE + ".csv" : bre.CSVFileName;
            entity.CCSVFILENAME = string.IsNullOrEmpty(bre.CCSVFileName) ? entity.REPORTCODE + "Custom.csv" : bre.CCSVFileName;
            entity.PDFFILENAME = string.IsNullOrEmpty(bre.PDFFileName) ? entity.REPORTCODE + ".pdf" : bre.PDFFileName;
            entity.HTMLFILENAME = string.IsNullOrEmpty(bre.HTMLFileName) ? entity.REPORTCODE + ".html" : bre.HTMLFileName;
            entity.XLSXFILENAME = string.IsNullOrEmpty(bre.XLSXFileName) ? entity.REPORTCODE + ".xlsx" : bre.XLSXFileName;
            entity.XXLSXFILENAME = string.IsNullOrEmpty(bre.XXLSXFileName) ? entity.REPORTCODE + "Detailed.xlsx" : bre.XLSXFileName;
            entity.TSVFILENAME = string.IsNullOrEmpty(bre.TSVFileName) ? entity.REPORTCODE + ".txt" : bre.TSVFileName;
            entity.CSVZIPFILENAME = string.IsNullOrEmpty(bre.CSVZipFileName) ? entity.REPORTCODE + "_csv.zip" : bre.CSVZipFileName;
            entity.CCSVZIPFILENAME = string.IsNullOrEmpty(bre.CCSVZipFileName) ? entity.REPORTCODE + "_ccsv.zip" : bre.CCSVZipFileName;
            entity.TSVZIPFILENAME = string.IsNullOrEmpty(bre.TSVZipFileName) ? entity.REPORTCODE + "_txt.zip" : bre.TSVZipFileName;
            entity.SUMMARYONLYFLAG = bre.SummaryOnly ? "Y" : "N";
            entity.LASTMODDATETIME = DateTime.Now;
            entity.EXCLUDEREPORTPARAMETERS = bre.ExcludeReportParameters ? "Y" : "N";

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {

                Log.Error(ex, "Failed to save batch report entry");
                result.Errors.Add("Database error during save operation");
            }
            return result;
        }

        /// <summary>
        /// saves report into batch report (missing save of defaults)
        /// </summary>
        /// <param name="batchReportId"></param>
        /// <param name="reportCode"></param>
        /// <param name="includeCSV"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult AddBatchReportEntry(int batchReportId, string reportCode, bool includeCSV)
        {
            var result = new SaveResult();
            if (context.EMS_REPORT_BATCH_ENTRY.Any(x => x.REPORTBATCHID == batchReportId && x.REPORTCODE == reportCode))
            {
                result.Messages.Add("Report " + reportCode + " already in batch.");
                return result;
            }

            var parameters = new object[]
            {
                new OracleParameter("p_batchid", OracleDbType.Int32, ParameterDirection.Input) { Value = batchReportId },
                new OracleParameter("p_reportcode", OracleDbType.Varchar2, ParameterDirection.Input) { Value = reportCode },
                new OracleParameter("p_includecsv", OracleDbType.Char, ParameterDirection.Input) { Value = includeCSV ? 'Y': 'N' },
            };

            try
            {
                // saves a new batch report entry (a report in a batch report)
                context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_BATCH_REPORTING.ADD_BATCH_ENTRY(" +
                                       "p_batchid => :p_batchid," +
                                       "p_reportcode => :p_reportcode," +
                                       "p_includecsv => :p_includecsv);" +
                                       "END;", parameters);
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
            }

            return result;

        }

        [Transaction]
        public ISaveResult CreateBatchReportEntry(BatchReportEntry batchEntry, int companyId)
        {
            var result = new SaveResult();

            bool showParametersOnReports = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.SHOWPARAMETERSONREPORTS == "Y";
            EMS_REPORT_BATCH_ENTRY entity = new EMS_REPORT_BATCH_ENTRY();
            var key = context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_REPORT_BATCH_ENTRY.NEXTVAL FROM DUAL");

            entity.REPORTBATCHENTRYID = key.FirstOrDefault();
            entity.REPORTBATCHID = batchEntry.ReportBatchId;
            entity.REPORTCODE = batchEntry.ReportCode;
            entity.REPORTPROCESSINGORDER = batchEntry.ReportProcessingOrder;
            entity.CREATECSVFLAG = batchEntry.CreateCSV ? "Y" : "N";
            entity.CREATECCSVFLAG = batchEntry.CreateCCSV ? "Y" : "N";
            entity.CREATEPDFFLAG = batchEntry.CreatePDF ? "Y" : "N";

            //Below 3 lines added by Shravan 7-Dec-18
            entity.CREATEHTMLFLAG = batchEntry.CreateHTML ? "Y" : "N";
            entity.CREATEXLSXFLAG = batchEntry.CreateXLSX ? "Y" : "N";
            entity.CREATEXXLSXFLAG = batchEntry.CreateXXLSX ? "Y" : "N";
            entity.CREATETSVFLAG = batchEntry.CreateTSV ? "Y" : "N";

            entity.SUMMARYONLYFLAG = batchEntry.SummaryOnly ? "Y" : "N";
            entity.PDFFILENAME = batchEntry.PDFFileName;
            entity.CSVFILENAME = batchEntry.CSVFileName;
            entity.CCSVFILENAME = batchEntry.CCSVFileName;

            entity.CREATECSVZIPFLAG = batchEntry.CreateCSV && showParametersOnReports ? "Y" : "N";
            entity.CREATECCSVZIPFLAG = batchEntry.CreateCCSV && showParametersOnReports ? "Y" : "N";
            entity.CREATETSVZIPFLAG = batchEntry.CreateTSV && showParametersOnReports ? "Y" : "N";
            entity.CSVZIPFILENAME = batchEntry.CSVZipFileName;
            entity.CCSVZIPFILENAME = batchEntry.CCSVZipFileName;
            entity.TSVZIPFILENAME = batchEntry.TSVZipFileName;

            //Below 3 lines added by Shravan 7-Dec-18
            entity.HTMLFILENAME = batchEntry.HTMLFileName;
            entity.XLSXFILENAME = batchEntry.XLSXFileName;
            entity.XXLSXFILENAME = batchEntry.XXLSXFileName;
            entity.TSVFILENAME = batchEntry.TSVFileName;
            entity.EXCLUDEREPORTPARAMETERS = batchEntry.ExcludeReportParameters ? "Y" : "N";

            context.EMS_REPORT_BATCH_ENTRY.Add(entity);

            result.RecordsChanged += context.SaveChanges();
            result.CreatedIds.Add(entity.REPORTBATCHENTRYID.ToInt());

            return result;
        }

        /// <summary>
        /// deletes report from batch report
        /// </summary>
        /// <param name="batchReportId"></param>
        /// <param name="reportCode"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult DeleteBatchReportEntry(int batchReportId, string reportCode)
        {
            var result = new SaveResult();
            var parameters = new object[]
            {
                new OracleParameter("p_batchid", OracleDbType.Int32, ParameterDirection.Input) {Value = batchReportId},
                new OracleParameter("p_reportcode", OracleDbType.Varchar2, ParameterDirection.Input)
                {
                    Value = reportCode
                }
            };

            try
            {
                // deletes a batch report entry from batch (a report in a batch report)
                context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_BATCH_REPORTING.DELETE_BATCH_ENTRY(" +
                                       "p_batchid => :p_batchid," +
                                       "p_reportcode => :p_reportcode);" +
                                       "END;", parameters);
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
            }

            return result;
        }

        #endregion

        #region Batch Queue

        /// <summary>
        /// gets all available batch report jobs and fills the Batch Reporting Queue list page
        /// originally comes from batch_reporting_console.aspx.vb ~ln 559 function getHybridListSelectSql()
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<(int totalCount, IList<BatchReportQueueEntry> pageData)> GetBatchQueue(int companyId, int roleId, int pageNum, int pageSize)
        {
            // This query comes from batch_reporting_console.aspx.vb ~ln 559 function getHybridListSelectSql()
            decimal[] jobTypes = { 6, 5, 10 };
            var query1 =
                context.EMS_JOB_QUEUES.Where(x => x.COMPANYID == companyId && !jobTypes.Contains(x.JOBTYPE))
                    .Select(j => new
                    {
                        JobId = j.JOBID,
                        RoleId = j.ROLEID,
                        ServiceName = j.SERVICENAME,
                        CompanyId = j.COMPANYID,
                        CompanyName = j.JOBCOMPANYNAME,
                        DateTimeReportSubmitted = j.JOBSUBMITDATE,
                        DateTimeReportStarted = j.JOBSTARTDATE,
                        Requestor = j.JOBREQUESTER,
                        Priority = j.JOBPRIORITY == 1 ? "High" : "Normal",
                        JobType = j.JOBTYPE,
                        ReportName = (from jp in context.EMS_JOB_PARMS
                                      join r in context.EMS_REPORTS on jp.PARAMVALUE equals r.REPORTCODE
                                      where jp.JOBID == j.JOBID && jp.PARAMCODE.ToLower() == "reportcode"
                                      select r.REPORTNAME).FirstOrDefault(),
                        AltReportName = j.JOBTYPE == 7 ? j.JOBNAME : j.EMS_JOB_TYPES.JOBTYPEDESCR,
                        ReportDateRange = "",
                        ReportFromDate = j.EMS_JOB_PARMS.Where(x => x.PARAMCODE.ToLower() == "reportfromdate").Max(x => x.PARAMVALUE),
                        ReportToDate = j.EMS_JOB_PARMS.Where(x => x.PARAMCODE.ToLower() == "reporttodate").Max(x => x.PARAMVALUE),
                        MonthQuarter = j.EMS_JOB_PARMS.Where(x => x.PARAMCODE.ToLower() == "monthquarter").Max(x => x.PARAMVALUE),
                        JobQueueLogDates = OracleFunctions.F_EMS_BAT_LOG_DIFF(j.JOBID),
                        //JobQueueLogDates = context.EMS_JOB_QUEUE_LOGS
                        //                            .Where(jl => jl.JOBID == j.JOBID && (jl.TASKSTATUS == "C" || jl.TASKSTATUS == "CE") || jl.TASKSTATUS.StartsWith("F"))
                        //                            .Select(jl => Math.Round((decimal)DbFunctions.DiffSeconds((jl.TASKENDDATE ?? jl.TASKSTARTDATE), jl.TASKSTARTDATE), 2)).Sum(x => x),                
                        JobStatus = j.JOBSTATUS,
                        ErrorFlag = j.JOBSTATUS.StartsWith("F") ? "Error" : "",
                        JobStatusDescr = j.EMS_JOB_STATUS_CODES.JOBSTATUS,
                        SortOrder = j.JOBSTATUS.StartsWith("R") ? 0 : 1,
                        PdfFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "PDF", "name") : null,
                        CsvFileName =  (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "CSV", "name") : null,
                        CcsvFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "CCSV", "name") : null,
                        HtmlFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "HTML", "name") : null,
                        XlsxFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "XLSX", "name") : null,
                        XXlsxFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "XXLSX", "name") : null,
                        TsvFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "TSV", "name") : null,
                        CsvZipFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "CSV.ZIP", "name") : null,
                        CcsvZipFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "CCSV.ZIP", "name") : null,
                        TsvZipFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "TSV.ZIP", "name") : null,
                        IncludeCsv = context.EMS_REPORT_BATCH_ENTRY.Where(x => x.REPORTBATCHID == j.BATCHID).Max(x => x.CREATECSVFLAG),
                        IncludeCcsv = context.EMS_REPORT_BATCH_ENTRY.Where(x => x.REPORTBATCHID == j.BATCHID).Max(x => x.CREATECCSVFLAG),
                        IncludePdf = context.EMS_REPORT_BATCH_ENTRY.Where(x => x.REPORTBATCHID == j.BATCHID).Max(x => x.CREATEPDFFLAG),
                        IncludeHtml = context.EMS_REPORT_BATCH_ENTRY.Where(x => x.REPORTBATCHID == j.BATCHID).Max(x => x.CREATEHTMLFLAG),
                        IncludeXlsx = context.EMS_REPORT_BATCH_ENTRY.Where(x => x.REPORTBATCHID == j.BATCHID).Max(x => x.CREATEXLSXFLAG),
                        IncludeXXlsx = context.EMS_REPORT_BATCH_ENTRY.Where(x => x.REPORTBATCHID == j.BATCHID).Max(x => x.CREATEXXLSXFLAG),
                        IncludeTsv = context.EMS_REPORT_BATCH_ENTRY.Where(x => x.REPORTBATCHID == j.BATCHID).Max(x => x.CREATETSVFLAG),
                        IncludeCsvZip = context.EMS_REPORT_BATCH_ENTRY.Where(x => x.REPORTBATCHID == j.BATCHID).Max(x => x.CREATECSVZIPFLAG),
                        IncludeCcsvZip = context.EMS_REPORT_BATCH_ENTRY.Where(x => x.REPORTBATCHID == j.BATCHID).Max(x => x.CREATECCSVZIPFLAG),
                        IncludeTsvZip = context.EMS_REPORT_BATCH_ENTRY.Where(x => x.REPORTBATCHID == j.BATCHID).Max(x => x.CREATETSVZIPFLAG),
                        DestinationFolder = j.EMS_JOB_PARMS.Where(x => x.PARAMCODE.ToLower() == "destinationfolder").Max(x => x.PARAMVALUE),
                        ReportCode = j.EMS_JOB_PARMS.Where(x => x.PARAMCODE.ToLower() == "reportcode").Max(x => x.PARAMVALUE),
                        //Added as part of CEM-28833 - View on Run time and Number of Records (1020) to get the records processed count . 0 if recordsprocessed is Null.
                        RecordsProcessed = j.RECORDSPROCESSED ?? 0
                    });

            #region hybrid query
            jobTypes = new decimal[] { 5, 10, 2, 7 };
            var query2 = context.EMS_JOB_QUEUES.Where(x => x.COMPANYID == companyId && jobTypes.Contains(x.JOBTYPE)).Select(j => new
            {
                JobId = j.JOBID,
                RoleId = j.ROLEID,
                ServiceName = j.SERVICENAME,
                CompanyId = j.COMPANYID,
                CompanyName = j.JOBCOMPANYNAME,
                DateTimeReportSubmitted = j.JOBSUBMITDATE,
                DateTimeReportStarted = j.JOBSTARTDATE,
                Requestor = j.JOBREQUESTER,
                Priority = j.JOBPRIORITY == 1 ? "High" : "Normal",
                JobType = j.JOBTYPE,
                ReportName = j.EMS_JOB_TYPES.JOBTYPEDESCR,
                AltReportName = "",
                ReportDateRange = "",
                ReportFromDate = "",
                ReportToDate = "",
                MonthQuarter = "",
                JobQueueLogDates = OracleFunctions.F_EMS_BAT_LOG_DIFF(j.JOBID),
                //JobQueueLogDates = context.EMS_JOB_QUEUE_LOGS
                //                            .Where(jl => jl.JOBID == j.JOBID && (jl.TASKSTATUS == "C" || jl.TASKSTATUS == "CE") || jl.TASKSTATUS.StartsWith("F"))
                //                            .Select(jl => Math.Round((decimal)DbFunctions.DiffSeconds((jl.TASKENDDATE ?? jl.TASKSTARTDATE), jl.TASKSTARTDATE), 2)).Sum(x => x),
                JobStatus = j.JOBSTATUS,
                ErrorFlag = j.JOBSTATUS.StartsWith("F") ? "Error" : "",
                JobStatusDescr = j.EMS_JOB_STATUS_CODES.JOBSTATUS,
                SortOrder = j.JOBSTATUS.StartsWith("R") ? 0 : 1,
                PdfFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "PDF", "name") : null,
                CsvFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "CSV", "name") : null,
                CcsvFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "CCSV", "name") : null,
                HtmlFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "HTML", "name") : null,
                XlsxFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "XLSX", "name") : null,
                XXlsxFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "XXLSX", "name") : null,
                TsvFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "TSV", "name") : null,
                CsvZipFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "CSV.ZIP", "name") : null,
                CcsvZipFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "CCSV.ZIP", "name") : null,
                TsvZipFileName = (j.JOBSTATUS.ToString().Trim() == "C" || j.JOBSTATUS == "CE") ? OracleFunctions.F_WRAP_PKG_EJQ_REPORTJOB_PATH(j.JOBID, "TSV.ZIP", "name") : null,
                IncludeCsv = "N",
                IncludeCcsv = "N",
                IncludePdf = "N",
                IncludeHtml = "N",
                IncludeXlsx = "N",
                IncludeXXlsx = "N",
                IncludeTsv = "N",
                IncludeCsvZip = "N",
                IncludeCcsvZip = "N",
                IncludeTsvZip = "N",
                DestinationFolder = "",
                ReportCode = "",
                //Added as part of CEM-28833 - View on Run time and Number of Records (1020) to get the records processed count . 0 if recordsprocessed is Null.
                RecordsProcessed = j.RECORDSPROCESSED ?? 0
            });

            #endregion


            var roles = new int[] { 22, 521 };
            //var entities = query1.OrderByDescending(x => x.SortOrder).ThenByDescending(x => x.JobId);


            //Controls which roles can see other roles' reports
            //   SOA can see reports generated by SOA, BATCH READONLY, and ESPP
            //   SA  can see all
            //   DEFAULT can see only the same role
            var entities = query1;

            switch (roleId)
            {
                case (int)RoleEnum.Stock_Option_Admin:
                    entities = query1
                        .Where(x => x.RoleId == (int)RoleEnum.Stock_Option_Admin
                                    || x.RoleId == (int)RoleEnum.Batch_Reporting_Only
                                    || x.RoleId == (int)RoleEnum.ESPP_Plan_Admin
                                    || x.RoleId == (int)RoleEnum.ESPP_ACCOUNTING_ADMIN)
                        .OrderByDescending(x => x.JobId);
                    break;
                case (int)RoleEnum.System_Administrator:
                    entities = query1.Union(query2)
                        .OrderByDescending(x => x.JobId);
                    break;
                default:
                    entities = query1.Union(query2)
                        .Where(x => x.RoleId == roleId)
                        .OrderByDescending(x => x.JobId);
                    break;
            }


            //get ftp information
            var ftpInfo = await context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                ClientCompanyId = x.CLIENTCOMPANYID,
                FtpPassword = x.FTPPASSWORD
            }).FirstOrDefaultAsync();

            // UNC Path
            var deploymentInfo = await
            context.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME.ToLower() == "secureftppath").Select(x => new
            {
                KeyValue = x.KEYVALUE
            }).FirstOrDefaultAsync();
            var ftpDomain = await context.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME.ToLower() == "secureftpdomain").Select(x => new
            {
                KeyValue = x.KEYVALUE
            }).FirstOrDefaultAsync();
            var ftpUser = await context.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME.ToLower() == "secureftpuser").Select(x => new
            {
                KeyValue = x.KEYVALUE
            }).FirstOrDefaultAsync();
            var ftpPassword = await context.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME.ToLower() == "secureftppassword").Select(x => new
            {
                KeyValue = x.KEYVALUE
            }).FirstOrDefaultAsync();

            var fileName = $"{deploymentInfo.KeyValue}\\{ftpInfo.ClientCompanyId}\\";

#if DEBUG
            //fileName = "C:\\Temp\\LocalBRSOutput\\";
#endif

            var reportFolder = ConfigurationManager.AppSettings["Int_Report_Folder"];

            var ic = new ImpersonationContext();
            string[] allFiles = { };
            string[] batchFiles = { };
            if (ic.ImpersonateValidUser(ftpUser.KeyValue, ftpDomain.KeyValue, ftpPassword.KeyValue))
            {
                if (Directory.Exists(fileName))
                {
                    allFiles = Directory.GetFiles(fileName, "*.*", SearchOption.AllDirectories);
                    allFiles = allFiles.Select(x => x.ToUpper()).ToArray();
                }

                ic.UndoImpersonation();
            }

            var entityList = new List<BatchReportQueueEntry>();
            var totalRecordsCount = await entities.CountAsync();

            var paginatedEntityData = await entities.Skip(pageSize * (pageNum - 1)).Take(pageSize).ToListAsync();

            foreach (var e in paginatedEntityData)
            {
                // NOTES: To prevent access to batch reports based on report access, uncomment the "HasAccess" line below
                //        WI36427 does not specifically request this level of security; however, there is a potential for future need
                // if (e.ReportCode=="" || HasAccess(companyId, roleId,  0,  e.ReportCode))
                //{

                var batchEntry = new BatchReportQueueEntry();
                batchEntry.JobBRSID = string.IsNullOrEmpty(e.ServiceName) ? $"{e.JobId}(0)" : $"{e.JobId}({e.ServiceName})";
                batchEntry.JobId = e.JobId.ToInt();
                batchEntry.CompanyId = e.CompanyId;
                batchEntry.CompanyName = e.CompanyName;
                batchEntry.DateTimeReportSubmitted = e.DateTimeReportSubmitted;
                batchEntry.DateTimeReportStarted = e.DateTimeReportStarted;
                batchEntry.Requestor = e.Requestor;
                batchEntry.Priority = e.Priority;
                batchEntry.JobType = e.JobType;
                batchEntry.ReportName = string.IsNullOrEmpty(e.ReportName) ? e.AltReportName : e.ReportName;
                batchEntry.ReportDateRange = !string.IsNullOrEmpty(e.ReportToDate) ?
                    $"{Convert.ToDateTime(e.ReportFromDate):d} - {Convert.ToDateTime(e.ReportToDate):d} {e.MonthQuarter}"
                    : "";
                batchEntry.JobStatus = e.JobStatus;
                batchEntry.ErrorFlag = e.ErrorFlag;
                batchEntry.JobStatusDescr = e.JobStatusDescr;
                batchEntry.SortOrder = e.SortOrder;
                batchEntry.IncludeCsv = e.IncludeCsv == "Y";
                batchEntry.IncludeCcsv = e.IncludeCcsv == "Y";
                batchEntry.IncludePdf = e.IncludePdf == "Y";
                batchEntry.IncludeHTML = e.IncludeHtml == "Y";
                batchEntry.IncludeTSV = e.IncludeTsv == "Y";
                batchEntry.IncludeXLSX = e.IncludeXlsx == "Y";
                batchEntry.IncludeXXLSX = e.IncludeXXlsx == "Y";
                batchEntry.IncludeCsvZip = e.IncludeCsvZip == "Y";
                batchEntry.IncludeCcsvZip = e.IncludeCcsvZip == "Y";
                batchEntry.IncludeTSVZip = e.IncludeTsvZip == "Y";
                batchEntry.DestinationFolder = e.DestinationFolder.Replace(reportFolder, "~\\");
                batchEntry.TotalRunTime = e.JobQueueLogDates.ToString();
                //Added as part of CEM-28833 - View on Run time and Number of Records (1020) to get the records processed count .
                batchEntry.RecordsProcessed = e.RecordsProcessed.ToString();
                try
                {
                    //if (batchEntry.JobStatus.ToString().Substring(0, 1) == "C")  // keeping as a reminder because it is more general which may be better if we change the status code
                    if (batchEntry.JobStatus.ToString().Trim() == "C" || batchEntry.JobStatus == "CE")
                    {
                        string fileStart = e.PdfFileName + e.CsvFileName + e.TsvFileName + e.XlsxFileName + e.XXlsxFileName + e.HtmlFileName + e.CcsvFileName + e.CsvZipFileName + e.CcsvZipFileName + e.TsvZipFileName;

                        if (fileStart != "")
                        {
                            fileStart = fileStart.Substring(0, fileStart.IndexOf("."));
                        }

                        if (fileStart != "")
                        {

                            batchFiles = allFiles.Where(
                                x =>
                                     // x.Contains(fileStart.ToUpper()) || 
                                     (e.PdfFileName != null && x.Contains(e.PdfFileName.ToUpper()))
                                     || (e.CsvFileName != null && x.Contains(e.CsvFileName.ToUpper()))
                                     || (e.CcsvFileName != null && x.Contains(e.CcsvFileName.ToUpper()))
                                     || (e.TsvFileName != null && x.Contains(e.TsvFileName.ToUpper()))
                                     || (e.XlsxFileName != null && x.Contains(e.XlsxFileName.ToUpper()))
                                     || (e.XXlsxFileName != null && x.Contains(e.XXlsxFileName.ToUpper()))
                                     || (e.HtmlFileName != null && x.Contains(e.HtmlFileName.ToUpper()))
                                     || (e.CsvZipFileName != null && x.Contains(e.CsvZipFileName.ToUpper()))
                                     || (e.CcsvZipFileName != null && x.Contains(e.CcsvZipFileName.ToUpper()))
                                     || (e.TsvZipFileName != null && x.Contains(e.TsvZipFileName.ToUpper()))
                                ).Select(x => x.ToUpper()).ToArray();

                            foreach (var file in batchFiles)
                            {

                                if (e.PdfFileName != null && file.Contains(e.PdfFileName.ToUpper()))
                                    batchEntry.PDFExists = true;

                                if (e.CsvFileName != null && file.Contains(e.CsvFileName.ToUpper()))
                                    batchEntry.CSVExists = true;

                                if (e.CcsvFileName != null && !e.CcsvFileName.StartsWith("_") && file.Contains(e.CcsvFileName.ToUpper()))
                                    batchEntry.CCSVExists = true;

                                if (e.HtmlFileName != null && file.Contains(e.HtmlFileName.ToUpper()))
                                    batchEntry.HTMLExists = true;

                                if (e.TsvFileName != null && file.Contains(e.TsvFileName.ToUpper()))
                                    batchEntry.TXTExists = true;

                                if (e.XlsxFileName != null && file.Contains(e.XlsxFileName.ToUpper()))
                                    batchEntry.XLSExists = true;

                                if (e.XXlsxFileName != null && file.Contains(e.XXlsxFileName.ToUpper()))
                                    batchEntry.XXLSExists = true;

                                if (e.CsvZipFileName != null && file.Contains(e.CsvZipFileName.ToUpper()))
                                    batchEntry.CSVZipExists = true;

                                if (e.CcsvZipFileName != null && file.Contains(e.CcsvZipFileName.ToUpper()))
                                    batchEntry.CCSVZipExists = true;

                                if (e.TsvZipFileName != null && file.Contains(e.TsvZipFileName.ToUpper()))
                                    batchEntry.TXTZipExists = true;
                            }

                        }
                    }

                }
                catch (Exception exception)
                {
                    // Console.WriteLine(exception);
                    // throw;
                }

                entityList.Add(batchEntry);
                //  } // END NOTES
            }

            return (totalRecordsCount, entityList);
        }

        /// <summary>
        /// Cancel batch report job
        /// </summary>
        /// <param name="batchReportJobId"></param>
        /// <returns>SaveResult</returns>
        [Transaction]
        public ISaveResult CancelBatchReportJob(int batchReportJobId)
        {
            var result = new SaveResult();
            var parameters = new[] { new OracleParameter("p_jobid", OracleDbType.Int64).Value = batchReportJobId };
            try
            {
                context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_BATCH_REPORTING.CANCEL_JOB(" +
                                       "p_jobid => :p_jobid);" +
                                       "END;", parameters);
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
            }
            return result;
        }
        /// <summary>
        /// deletes a batch report job by using utility DeleteByPrimaryKey
        /// </summary>
        /// <param name="batchReportJobId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult DeleteBatchReportJob(int batchReportJobId, int userId)
        {
            return DeleteByPrimaryKey("ems_job_queue", "jobid", batchReportJobId.ToString(), userId);
        }

        /// <summary>
        /// maybe not required!?
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="batchReportJob"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult SaveBatchReportJob(int companyId, BatchReportQueueEntry batchReportJob)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Batch Report Schedule

        /// <summary>
        /// Gets the details for a batch report schedule
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="batchReportId"></param>
        /// <returns></returns>
        [Transaction]
        public BatchReportSchedule GetBatchReportSchedule(int companyId, int batchReportId)
        {
            var entity = (from s in context.EMS_REPORT_BATCH_SCHEDULES
                          join e in context.EMS_JOB_SCH_EVENTS
                                on s.EVENTSCHEDULEID equals e.EVENTSCHEDULEID
                          where s.REPORTBATCHID == batchReportId
                          && s.INTERVAL == "S"
                          select new
                          {
                              ReportBatchScheduleId = s.REPORTBATCHSCHEDULEID,
                              ReportBatchId = s.REPORTBATCHID,
                              ScheduleName = s.DESCRIPTION,
                              UserId = s.USERID,
                              RoleId = s.ROLEID,
                              CompanyId = s.COMPANYID,
                              Interval = s.INTERVAL,
                              Runtime = s.RUNTIME,
                              IntervalType = s.INTERVALTYPE,
                              JobRequester = s.JOBREQUESTER,
                              RunComputeFVFirst = s.RUNCOMPUTEFVFIRST,
                              BatchPriority = s.BATCHPRIORITY,
                              PostedFlag = s.POSTEDFLAG,
                              CreateDate = s.CREATEDATE,
                              LastModDateTime = s.LASTMODDATETIME,
                              LastModUserId = s.LASTMODUSERID,
                              ExternalUserFlag = s.EXTERNALUSERFLAG,
                              MQMessageFlag = s.MQMESSAGEFLAG,
                              NotifyMe = s.NOTIFYME,
                              EmailAddress = s.EMAILADDRESS,
                              IsBatchComplete = s.ISBATCHCOMPLETE,
                              PeriodType = s.PERIODTYPE, //fk to ems_job_period_types
                              PeriodCounter = s.PERIODCOUNTER,
                              State = s.STATE,
                              FTPFlag = s.FTPFLAG,
                              DelayBatchInDays = s.DELAYBATCHINDAYS,
                              EventScheduleId = e.EVENTSCHEDULEID, //fk to EMS_job_sch_event
                              FrequencyType = e.FREQUENCYTYPE,
                              DayOfMonth = e.DAYOFMONTH,
                              DayOfQuarter = e.DAYOFQUARTER,
                              StartRunTime = e.STARTRUNTIME,
                              FinalRunTime = e.FINALRUNTIME,
                              DaysOfWeek = OracleFunctions.F_EMS_DAYSOFWEEK(s.REPORTBATCHID)
                          }).FirstOrDefault();

            if (entity == null) return new BatchReportSchedule();

            var schedule = new BatchReportSchedule();
            schedule.Id = entity.ReportBatchScheduleId.ToInt();
            schedule.ScheduleName = entity.ScheduleName;
            schedule.ReportBatchId = entity.ReportBatchId.ToInt();
            schedule.UserId = entity.UserId.ToInt();
            schedule.RoleId = entity.RoleId.ToInt();
            schedule.CompanyId = entity.CompanyId.ToInt();
            schedule.Interval = IntervalEnumTranslator.TranslateInterval(entity.Interval);
            schedule.Runtime = entity.Runtime;
            schedule.IntervalType = entity.IntervalType;
            schedule.JobRequester = entity.JobRequester;
            schedule.RunComputeFVFirst = entity.RunComputeFVFirst == "Y";
            schedule.BatchPriority = entity.BatchPriority.ToInt();
            schedule.PostedFlag = entity.PostedFlag == "Y";
            schedule.CreateDate = entity.CreateDate;
            schedule.LastModDateTime = entity.LastModDateTime;
            schedule.LastModUserId = entity.LastModUserId.ToInt();
            schedule.ExternalUserFlag = ExternalUserFlagEnumTranslator.TranslateExternalUserFlag(entity.ExternalUserFlag);
            schedule.MQMessageFlag = entity.MQMessageFlag;
            schedule.NotifyMe = entity.NotifyMe == "Y";
            schedule.EmailAddress = entity.EmailAddress;
            schedule.IsBatchComplete = entity.IsBatchComplete == "Y";
            schedule.PeriodType = entity.PeriodType;
            schedule.PeriodCounter = entity.PeriodCounter;
            schedule.State = StateEnumTranslator.TranslateState(entity.State);
            schedule.FTPFlag = FtpFlagEnumTranslator.TranslateFlag(entity.FTPFlag);
            schedule.DelayBatchInDays = entity.DelayBatchInDays;
            schedule.Event = new BatchScheduleEvent()
            {
                Id = entity.EventScheduleId.ToInt(),
                FrequencyType = entity.FrequencyType.ToInt(),
                DayOfMonth = entity.DayOfMonth,
                DayOfQuarter = entity.DayOfQuarter,
                SRunTime = entity.StartRunTime,
                FRunTime = entity.FinalRunTime,
                WeekDays = entity.DaysOfWeek
            };

            return schedule;
        }

        /// <summary>
        /// saves or updates a batch report schedule (all settings)
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="batchReportId"></param>
        /// <param name="brs"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult SaveBatchReportSchedule(int companyId, int userId, int roleId, int batchReportId, BatchReportSchedule brs)
        {
            var result = new SaveResult();

            var pOut = new OracleParameter("inoutreportbatchscheduleid", OracleDbType.Int32,
                ParameterDirection.InputOutput)
            { Value = brs.Id == 0 ? null : (int?)brs.Id };
            var parameters = new List<object>
            {
                new OracleParameter("inreportbatchid", batchReportId),
                new OracleParameter("inuserid", userId),
                new OracleParameter("inroleid", roleId),
                new OracleParameter("increatedate", DateTime.Now),
                new OracleParameter("innotifyme", brs.NotifyMe ? 'Y' : 'N'),
                new OracleParameter("inemailaddress", brs.NotifyMe ? brs.EmailAddress : ""),
                new OracleParameter("incompanyid", companyId),
                new OracleParameter("indescription", brs.ScheduleName),
                new OracleParameter("inperiodtype", brs.PeriodType?.ToInt()),
                new OracleParameter("inperiodcounter", brs.PeriodType >= 12 && brs.PeriodType <= 14 ? brs.PeriodCounter?.ToInt() : 0),
                new OracleParameter("instartruntime", brs.Event.SRunTime),
                new OracleParameter("infinalruntime", brs.Event.FRunTime),
                new OracleParameter("infrequencytype", brs.Event.FrequencyType),
                new OracleParameter("indaysofweek", brs.Event.WeekDays),
                new OracleParameter("indayofmonth", brs.Event.DayOfMonth?.ToInt()),
                new OracleParameter("indayofquarter", brs.Event.DayOfQuarter?.ToInt()),
                new OracleParameter("indelaybatchindays", brs.DelayBatchInDays),
                pOut
            };

            try
            {
                // saves a new batch report entry (a report in a batch report)
                context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_BATCH_SCHEDULE.SAVE_BATCH_SCHEDULE(" +
                                                    "inreportbatchid => :inreportbatchid," +
                                                    "inuserid => :inuserid," +
                                                    "inroleid => :inroleid," +
                                                    "increatedate => :increatedate," +
                                                    "innotifyme => :innotifyme," +
                                                    "inemailaddress => :inemailaddress," +
                                                    "incompanyid => :incompanyid," +
                                                    "indescription  => :indescription," +
                                                    "inperiodtype => :inperiodtype," +
                                                    "inperiodcounter => :inperiodcounter," +
                                                    "instartruntime => :instartruntime," +
                                                    "infinalruntime => :infinalruntime," +
                                                    "infrequencytype => :infrequencytype," +
                                                    "indaysofweek => :indaysofweek," +
                                                    "indayofmonth => :indayofmonth," +
                                                    "indayofquarter => :indayofquarter," +
                                                    "indelaybatchindays => :indelaybatchindays," +
                                                    "inoutreportbatchscheduleid => :inoutreportbatchscheduleid);" +
                                                    "END;", parameters.ToArray());

                result.CreatedIds.Add(pOut.Value.ToInt());
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
            }

            return result;
        }
        /// <summary>
        /// resumes  or suspends a schedule
        /// </summary>
        /// <param name="batchReportId"></param>
        /// <param name="scheduleId"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult UpdateScheduleState(int batchReportId, int scheduleId, int state)
        {
            var result = new SaveResult();
            var parameters = new object[]
            {
                new OracleParameter("inreportbatchid", batchReportId ),
                new OracleParameter("instate", state == 1 ? "S" : "A" )
            };

            try
            {
                context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_BATCH_SCHEDULE.UPDATE_SCHEDULE_STATE(" +
                                       "inreportbatchid => :inreportbatchid," +
                                       "instate => :instate);" +
                                       "END;", parameters);
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
            }

            return result;
        }
        /// <summary>
        /// gets all available options for a scheduling a batch
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="reportBatchId"></param>
        /// <returns></returns>
        [Transaction]
        public ScheduleBatchOptions GetScheduleOptions(int companyId, int reportBatchId)
        {
            var result = new ScheduleBatchOptions();

            result.Frequencies = (from f in context.EMS_JOB_SCH_FREQUENCY_TYPES
                                  where f.FREQUENCYTYPEDESCR != "Minute"
                                  && f.FREQUENCYTYPEDESCR != "Hourly"
                                  orderby f.FREQUENCYTYPE
                                  select new
                                  {
                                      FrequencyType = f.FREQUENCYTYPE,
                                      FrequencyTypeDescr = f.FREQUENCYTYPEDESCR
                                  }).ToSafeDictionary(x => x.FrequencyType.ToInt(), x => x.FrequencyTypeDescr, x => !String.IsNullOrEmpty(x.FrequencyTypeDescr));


            result.PeriodTypes = (from p in context.EMS_JOB_SCH_PERIOD_TYPES
                                  where !p.PERIODTYPEDESCR.StartsWith("X")
                                  select new
                                  {
                                      PeriodType = p.PERIODTYPE,
                                      PeriodTypeDescr = p.PERIODTYPEDESCR
                                  }).ToSafeDictionary(x => x.PeriodType.ToInt(), x => x.PeriodTypeDescr, x => !String.IsNullOrEmpty(x.PeriodTypeDescr));

            return result;
        }
        #endregion

        #region Batch Report Submit

        /// <summary>
        /// triggers a batch report submission (no scheduling, no updating)
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult SubmitBatch(SubmitBatch settings, int roleId, int userId, int companyId, int priority = 1)
        {
            //Last parameter (int priority =1) added by Shravan 26-Nov-18 for passing priority for run standard and run interactive
            var infromDate = settings.ReportDateSelection == "Custom Range" ?
                            Convert.ToDateTime(settings.ReportDates[0].Value.Split('T')[0]).ToShortDateString()
                            : DateTime.Now.ToShortDateString();

            var inToDate = settings.ReportDateSelection == "Custom Range" ?
                            Convert.ToDateTime(settings.ReportDates[1].Value.Split('T')[0]).ToShortDateString()
                            : DateTime.Now.ToShortDateString();

            var result = new SaveResult();
            var parameters = new object[]
            {
                new OracleParameter("InReportBatchID", OracleDbType.Int32, ParameterDirection.Input)
                {
                    Value = settings.BatchReportId
                },
                new OracleParameter("InFiscalPeriodID", OracleDbType.Int32, ParameterDirection.Input)
                {
                    Value = settings.ReportDateSelection == "Fiscal Period" ? settings.FiscalPeriod : 0
                },
                //new OracleParameter("InFiscalPeriodID", OracleDbType.Int32, ParameterDirection.Input) { Value = 0  },
                new OracleParameter("InUserID", OracleDbType.Int32, ParameterDirection.Input) {Value = userId},

                // batchpriority should be 1 if coming from reports launch

                //Below 1 line added by Shravan 26-Nov-18
                //Priority 1 for Run Standard report
                //Priority 2 for Run Interactive Report
                //Priority 3 for Run Hands free report 
                new OracleParameter("InBatchPriority", OracleDbType.Int32) {Value = priority},

                //Below 1 line commented by Shravan 26-Nov-18
                //new OracleParameter("InBatchPriority", OracleDbType.Int32) {Value = 1},


                // (highpriority, lowpriority) => checkboxes, (self-service, online reporting) => roles ??
                new OracleParameter("InExternalUserFlag", OracleDbType.Char, ParameterDirection.Input) {Value = 'N'},
                //external batch flag???
                new OracleParameter("InRoleID", OracleDbType.Int32, ParameterDirection.Input) {Value = roleId},
                new OracleParameter("InDestinationFolder", OracleDbType.Varchar2, ParameterDirection.Input)
                {
                    Value = settings.DestinationFolder
                },
                new OracleParameter("InBatchCreateDate", OracleDbType.Date, ParameterDirection.Input)
                {
                    Value = DateTime.Now
                },
                new OracleParameter("InNotifyme", OracleDbType.Char, ParameterDirection.Input)
                {
                    Value = settings.NotifyOnCompletion ? 'Y' : 'N'
                },
                new OracleParameter("InEmailAddress", OracleDbType.Varchar2, ParameterDirection.Input)
                {
                    Value = settings.NotifyOnCompletion ? settings.EmailForNotification : ""
                },
                new OracleParameter("InBatchComplete", OracleDbType.Char, ParameterDirection.Input) {Value = "N"},
                // if deploymentcontext == easi => N, else X
                new OracleParameter("InFromDate", OracleDbType.Varchar2, ParameterDirection.Input) {Value = infromDate},
                new OracleParameter("InToDate", OracleDbType.Varchar2, ParameterDirection.Input) {Value = inToDate},
                // always C if coming from reports launch
                new OracleParameter("InDateRange", OracleDbType.Char, ParameterDirection.Input)
                {
                    Value = settings.ReportDateSelection == "Custom Range" ? 'C' : 'F'
                },
                // Y/M "MonthlQuarterFlag"
                new OracleParameter("InMonthQuarterflag", OracleDbType.Char, ParameterDirection.Input)
                {
                    Value =
                        settings.ReportDateSelection == "Custom Range" ? Char.ToUpper(settings.DateRangeSelected) : ' '
                },
                new OracleParameter("InCompanyID", OracleDbType.Int32, ParameterDirection.Input) {Value = companyId},
                new OracleParameter("ininterval", OracleDbType.Char, ParameterDirection.Input) {Value = 'N'},
                new OracleParameter("indescription", OracleDbType.Varchar2, ParameterDirection.Input) {Value = null},
                new OracleParameter("inperiodtype", OracleDbType.Int32, ParameterDirection.Input) {Value = null},
                new OracleParameter("inperiodcounter", OracleDbType.Int32, ParameterDirection.Input) {Value = null},
                new OracleParameter("instate", OracleDbType.Char, ParameterDirection.Input) {Value = 'A'}
            };

            try
            {
                // saves a new batch report entry (a report in a batch report)
                context.Database.ExecuteSqlCommand("BEGIN SP_EMS_SUBMIT_REPORT_BATCH(" +
                                                    "InReportBatchID => :InReportBatchID," +
                                                    "InFiscalPeriodID => :InFiscalPeriodID," +
                                                    "InUserID => :InUserID," +
                                                    "InBatchPriority => :InBatchPriority," +
                                                    "InExternalUserFlag => :InExternalUserFlag," +
                                                    "InRoleID => :InRoleID," +
                                                    "InDestinationFolder => :InDestinationFolder," +
                                                    "InBatchCreateDate => :InBatchCreateDate," +
                                                    "InNotifyme => :InNotifyme," +
                                                    "InEmailAddress => :InEmailAddress," +
                                                    "InBatchComplete => :InBatchComplete," +
                                                    "InFromDate => :InFromDate," +
                                                    "InToDate => :InToDate," +
                                                    "InDateRange => :InDateRange," +
                                                    "InMonthQuarterflag => :InMonthQuarterflag," +
                                                    "InCompanyID => :InCompanyID," +
                                                    "ininterval => :ininterval," +
                                                    "indescription => :indescription," +
                                                    "inperiodtype => :inperiodtype," +
                                                    "inperiodcounter => :inperiodcounter," +
                                                    "instate => :instate);" +
                                                    "END;", parameters);
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
            }

            return result;
        }

        /// <summary>
        /// gets all options for submitting a batch
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="reportBatchId"></param>
        /// <returns></returns>
        [Transaction]
        public SubmitBatchOptions GetOptions(int companyId, int reportBatchId)
        {
            var result = new SubmitBatchOptions();

            var query = (from b in context.EMS_REPORT_BATCH
                         join fp in context.EMS_FISCAL_PERIOD
                            on b.COMPANYID equals fp.COMPANYID
                         where b.REPORTBATCHID == reportBatchId
                         orderby fp.FISCALPERIODCODE
                         select new
                         {
                             FiscalPeriodId = fp.FISCALPERIODID,
                             FiscalPeriodCode = fp.FISCALPERIODCODE,
                             MonthQuarterFlag = fp.MONTHQUARTERFLAG,
                             FiscalPeriodStart = fp.FISCALPERIODSTART,
                             FiscalPeriodEnd = fp.FISCALPERIODEND,
                             MQF = fp.MONTHQUARTERFLAG
                         }).AsEnumerable();

            result.FiscalPeriods = query.Select(x => new
            {
                Id = x.FiscalPeriodId,
                FiscalCode =
                    $"{x.FiscalPeriodCode} {x.MonthQuarterFlag} {x.FiscalPeriodStart:d} - {x.FiscalPeriodEnd:d}"
            }).ToSafeDictionary(x => (int)x.Id, x => x.FiscalCode, x => !String.IsNullOrEmpty(x.FiscalCode));

            result.MonthQuarterly = query.Select(x => new
            {
                MQF = x.MQF
            }).Distinct().Select(x => new
            {
                Flag = x.MQF,
                Code =
                    x.MQF == "M"
                        ? "Monthly"
                        : x.MQF == "Q" ? "Quarterly" : x.MQF == "Y" ? "Yearly" : x.MQF == "E" ? "Exact Dates" : ""
            }).ToSafeDictionary(x => x.Flag, x => x.Code, x => !String.IsNullOrEmpty(x.Code));
            if (!result.MonthQuarterly.ContainsKey("E"))
                result.MonthQuarterly.Add("E", "Exact Dates");

            return result;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="jobId"></param>
        /// <param name="fileType"></param>
        /// <returns></returns>
        [Transaction]
        public Document DownloadFile(int companyId, int jobId, int fileType)
        {
            var p_JobId = new OracleParameter("jobid", OracleDbType.Int64).Value = jobId;
            var parameters = new[] { p_JobId };
            //get batch report info
            var batchReport =
                context.EMS_JOB_QUEUES.Where(x => x.COMPANYID == companyId && x.JOBID == jobId).Select(x => new
                {
                    Path = x.EMS_JOB_PARMS.Where(jp => jp.PARAMCODE == "DestinationFolder").Select(jp => jp.PARAMVALUE)
                }).FirstOrDefault();


            var document = new Document();
            //get ftp information
            var ftpInfo = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                ClientCompanyId = x.CLIENTCOMPANYID,
                FtpPassword = x.FTPPASSWORD
            }).FirstOrDefault();

            // UNC Path
            var deploymentInfo =
            context.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME.ToLower() == "secureftppath").Select(x => new
            {
                KeyValue = x.KEYVALUE
            }).FirstOrDefault();
            var ftpDomain =
                context.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME.ToLower() == "secureftpdomain").Select(x => new
                {
                    KeyValue = x.KEYVALUE
                }).FirstOrDefault();
            var ftpUser = context.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME.ToLower() == "secureftpuser").Select(x => new
            {
                KeyValue = x.KEYVALUE
            }).FirstOrDefault();
            var ftpPassword =
                context.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME.ToLower() == "secureftppassword").Select(x => new
                {
                    KeyValue = x.KEYVALUE
                }).FirstOrDefault();

            var fileName = $"{deploymentInfo.KeyValue}\\{ftpInfo.ClientCompanyId}\\";

            if (batchReport != null)
            {
                var internalpath = ConfigurationManager.AppSettings["INT_REPORT_FOLDER"];

                fileName = batchReport.Path.First().Replace(internalpath, deploymentInfo.KeyValue + "\\") + "\\";
            }

#if DEBUG
            //fileName = "C:\\Temp\\LocalBRSOutput\\";
#endif

            if (fileType == 1)
            {
                document.FileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'PDF','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
            }
            else if (fileType == 2)
            {
                //Added by Arpana
                document.FileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'CSV','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
            }
            else if (fileType == 3)
            {
                //Added by Arpana
                document.FileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'HTML','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
            }
            else if (fileType == 4)
            {
                //Added by Shravan 5-Dec-18v
                document.FileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'XLSX','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
            }
            else if (fileType == 5)
            {
                //Added by Arpana 
                document.FileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'TSV','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
            }
            else if (fileType == 6)
            {
                //Added by Arpana 
                document.FileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'CCSV','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
            }
            else if (fileType == 7)
            {
                document.FileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'XXLSX','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
            }
            else if (fileType == 8)
            {
                document.FileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'CSV.ZIP','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
            }
            else if (fileType == 9)
            {
                document.FileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'TSV.ZIP','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
            }
            else if (fileType == 10)
            {
                document.FileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'CCSV.ZIP','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
            }
            else  //DEFAULT is HTML
            {
                document.FileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'HTML','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
            }

            fileName += document.FileName;

            var ic = new ImpersonationContext();
            using (
                var input =
                    new MemoryStream(ic.ReadAllBytes(fileName, ftpDomain.KeyValue, ftpUser.KeyValue,
                        ftpPassword.KeyValue)))
            {
                using (var ms = new MemoryStream())
                {
                    input.CopyTo(ms);
                    document.DocumentData = ms.ToArray();
                }
            }

            return document;
        }

        /// <summary>
        /// Method to get count of Records processed by BRS.
        /// Added as part of CEM-28833 - View on Run time and Number of Records (1020)
        /// </summary>
        /// <param name="jobId"></param>
        /// <returns>Records count</returns>
        public int GetRecordsProcessedCount(int jobId)
        {
            return context.EMS_JOB_QUEUES
                          .Where(x => x.JOBID == jobId)
                          .Select(x => x.RECORDSPROCESSED)
                          .FirstOrDefault() ?? 0;
        }

        /// <summary>
        /// Method to get Job total run time.
        /// Added as part of CEM-28833 - View on Run time and Number of Records (1020)
        /// </summary>
        /// <param name="jobId"></param>
        /// <returns></returns>
        public string GetJobRunTime(int jobId)
        {
            try
            {
                var jobDetails = context.EMS_JOB_QUEUES.Where(x => x.JOBID == jobId).FirstOrDefault();
                if (jobDetails == null) return "00:00:00";
                TimeSpan timeDifference = (TimeSpan)(jobDetails.JOBCOMPLETEDATE - jobDetails.JOBSUBMITDATE);
                string formattedTimeDifference = $"{timeDifference.Hours:00}:{timeDifference.Minutes:00}:{timeDifference.Seconds:00}";
                return formattedTimeDifference;
            }
            catch (Exception e)
            {
                return "00:00:00";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="jobId"></param>
        /// <param name="fileType"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult DeleteFile(int companyId, int jobId, int fileType)
        {
            var batchReport =
              context.EMS_JOB_QUEUES.Where(x => x.COMPANYID == companyId && x.JOBID == jobId).Select(x => new
              {
                  Path = x.EMS_JOB_PARMS.Where(jp => jp.PARAMCODE == "DestinationFolder").Select(jp => jp.PARAMVALUE),
                  PdfFileName =
                        x.EMS_JOB_PARMS.Where(jp => jp.PARAMCODE.ToLower() == "pdffilename").Select(jp => jp.PARAMVALUE),
                  HtmlFileName =
                        x.EMS_JOB_PARMS.Where(jp => jp.PARAMCODE.ToLower() == "htmlfilename").Select(jp => jp.PARAMVALUE),
                  XlsxFileName =
                        x.EMS_JOB_PARMS.Where(jp => jp.PARAMCODE.ToLower() == "xlsxfilename").Select(jp => jp.PARAMVALUE),
                  XxlsxFileName =
                      x.EMS_JOB_PARMS.Where(jp => jp.PARAMCODE.ToLower() == "xxlsxfilename").Select(jp => jp.PARAMVALUE),
                  TsvFileName =
                        x.EMS_JOB_PARMS.Where(jp => jp.PARAMCODE.ToLower() == "tsvfilename").Select(jp => jp.PARAMVALUE),
                  CsvFileName =
                        x.EMS_JOB_PARMS.Where(jp => jp.PARAMCODE.ToLower() == "csvfilename").Select(jp => jp.PARAMVALUE),
                  CcsvFileName =
                      x.EMS_JOB_PARMS.Where(jp => jp.PARAMCODE.ToLower() == "ccsvfilename").Select(jp => jp.PARAMVALUE),
                  CsvZipFileName =
                      x.EMS_JOB_PARMS.Where(jp => jp.PARAMCODE.ToLower() == "csvzipfilename").Select(jp => jp.PARAMVALUE),
                  CcsvZipFileName =
                      x.EMS_JOB_PARMS.Where(jp => jp.PARAMCODE.ToLower() == "ccsvzipfilename").Select(jp => jp.PARAMVALUE),
                  TsvZipFileName =
                      x.EMS_JOB_PARMS.Where(jp => jp.PARAMCODE.ToLower() == "tsvzipfilename").Select(jp => jp.PARAMVALUE)
              }).FirstOrDefault();

            var ftpInfo = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                ClientCompanyId = x.CLIENTCOMPANYID,
                FtpPassword = x.FTPPASSWORD
            }).FirstOrDefault();

            var ftpServerIp =
                context.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME.ToLower() == "ftpserverip").Select(x => new
                {
                    KeyValue = x.KEYVALUE
                }).FirstOrDefault();


            var fileName = string.Empty;
            switch (fileType)
            {
                case 1:
                    fileName = batchReport.PdfFileName.First();
                    break;
                case 2:
                    fileName = batchReport.CsvFileName.First();
                    break;
                case 3:
                    fileName = batchReport.HtmlFileName.First();
                    break;
                case 4:
                    fileName = batchReport.XlsxFileName.First();
                    break;
                case 5:
                    fileName = batchReport.TsvFileName.First();
                    break;
                case 6:
                    fileName = batchReport.CcsvFileName.First();
                    break;
                case 7:
                    fileName = batchReport.XxlsxFileName.First();
                    break;
                case 8:
                    fileName = batchReport.CsvZipFileName.First();
                    break;
                case 9:
                    fileName = batchReport.TsvZipFileName.First();
                    break;
                case 10:
                    fileName = batchReport.CcsvZipFileName.First();
                    break;
            }

            string outMsg = "";

            if (FileTransfer.DeleteFile(ftpServerIp.KeyValue, ftpInfo.ClientCompanyId,
                    ftpInfo.FtpPassword.NullIfEmpty() ?? "N/A", fileName, ref outMsg) == -1)
            {
                var ic = new ImpersonationContext();

                var p_JobId = new OracleParameter("jobid", OracleDbType.Int64).Value = jobId;
                var parameters = new[] { p_JobId };

                var PdfFileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'PDF','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
                var CsvFileName =
                     context.Database.SqlQuery<string>(
                             "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'CSV','name') FROM DUAL",
                             parameters)
                         .FirstOrDefault();
                var CcsvFileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'CCSV','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
                var HtmlFileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'HTML','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
                var XlsxFileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'XLSX','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
                var XxlsxFileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'XXLSX','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
                var TsvFileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'TSV','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
                var CsvZipFileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'CSV.ZIP','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
                var CcsvZipFileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'CCSV.ZIP','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();
                var TsvZipFileName =
                    context.Database.SqlQuery<string>(
                            "SELECT PKG_EMS_JOB_QUEUE.get_reportjob_path(:jobid, 'TSV.ZIP','name') FROM DUAL",
                            parameters)
                        .FirstOrDefault();

                var deploymentInfo =
                    context.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME.ToLower() == "secureftppath").Select(x => new
                    {
                        KeyValue = x.KEYVALUE
                    }).FirstOrDefault();
                var ftpDomain = context.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME.ToLower() == "secureftpdomain").Select(x => new
                {
                    KeyValue = x.KEYVALUE
                }).FirstOrDefault();
                var ftpUser = context.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME.ToLower() == "secureftpuser").Select(x => new
                {
                    KeyValue = x.KEYVALUE
                }).FirstOrDefault();
                var ftpPassword = context.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME.ToLower() == "secureftppassword").Select(x => new
                {
                    KeyValue = x.KEYVALUE
                }).FirstOrDefault();


                if (ic.ImpersonateValidUser(ftpUser.KeyValue, ftpDomain.KeyValue, ftpPassword.KeyValue))
                {
                    if (fileType == 1)
                    {
                        if (File.Exists(batchReport.Path.FirstOrDefault() + "\\" + PdfFileName))
                        {
                            File.Delete(batchReport.Path.FirstOrDefault() + "\\" + PdfFileName);
                        }
                    }
                    else if (fileType == 2)
                    {
                        if (File.Exists(batchReport.Path.FirstOrDefault() + "\\" + CsvFileName))
                        {
                            File.Delete(batchReport.Path.FirstOrDefault() + "\\" + CsvFileName);
                        }
                    }
                    else if (fileType == 3)
                    {
                        if (File.Exists(batchReport.Path.FirstOrDefault() + "\\" + HtmlFileName))
                        {
                            File.Delete(batchReport.Path.FirstOrDefault() + "\\" + HtmlFileName);
                        }
                    }
                    else if (fileType == 4)
                    {
                        if (File.Exists(batchReport.Path.FirstOrDefault() + "\\" + XlsxFileName))
                        {
                            File.Delete(batchReport.Path.FirstOrDefault() + "\\" + XlsxFileName);
                        }
                    }
                    else if (fileType == 5)
                    {
                        if (File.Exists(batchReport.Path.FirstOrDefault() + "\\" + TsvFileName))
                        {
                            File.Delete(batchReport.Path.FirstOrDefault() + "\\" + TsvFileName);
                        }
                    }
                    else if (fileType == 6)
                    {
                        if (File.Exists(batchReport.Path.FirstOrDefault() + "\\" + CcsvFileName))
                        {
                            File.Delete(batchReport.Path.FirstOrDefault() + "\\" + CcsvFileName);
                        }
                    }
                    else if (fileType == 7)
                    {
                        if (File.Exists(batchReport.Path.FirstOrDefault() + "\\" + XxlsxFileName))
                        {
                            File.Delete(batchReport.Path.FirstOrDefault() + "\\" + XxlsxFileName);
                        }
                    }
                    else if (fileType == 8)
                    {
                        if (File.Exists(batchReport.Path.FirstOrDefault() + "\\" + CsvZipFileName))
                        {
                            File.Delete(batchReport.Path.FirstOrDefault() + "\\" + CsvZipFileName);
                        }
                    }
                    else if (fileType == 9)
                    {
                        if (File.Exists(batchReport.Path.FirstOrDefault() + "\\" + TsvZipFileName))
                        {
                            File.Delete(batchReport.Path.FirstOrDefault() + "\\" + TsvZipFileName);
                        }
                    }
                    else if (fileType == 10)
                    {
                        if (File.Exists(batchReport.Path.FirstOrDefault() + "\\" + CcsvZipFileName))
                        {
                            File.Delete(batchReport.Path.FirstOrDefault() + "\\" + CcsvZipFileName);
                        }
                    }
                    else
                    {
                        outMsg = "Unable to delete file.";
                    }

                    if (!File.Exists(batchReport.Path.FirstOrDefault() + "\\" + PdfFileName)
                        && !File.Exists(batchReport.Path.FirstOrDefault() + "\\" + CsvFileName)
                        && !File.Exists(batchReport.Path.FirstOrDefault() + "\\" + HtmlFileName)
                        && !File.Exists(batchReport.Path.FirstOrDefault() + "\\" + XlsxFileName)
                        && !File.Exists(batchReport.Path.FirstOrDefault() + "\\" + TsvFileName)
                        && !File.Exists(batchReport.Path.FirstOrDefault() + "\\" + CcsvFileName)
                        && !File.Exists(batchReport.Path.FirstOrDefault() + "\\" + XxlsxFileName)
                        && !File.Exists(batchReport.Path.FirstOrDefault() + "\\" + CsvZipFileName)
                        && !File.Exists(batchReport.Path.FirstOrDefault() + "\\" + CcsvZipFileName)
                        && !File.Exists(batchReport.Path.FirstOrDefault() + "\\" + TsvZipFileName))
                    {
                        //if all files don't exist then set the status to D

                        var sql = @"update EMS_JOB_QUEUE
                               set jobstatus = 'D'
                             where jobid = :jobid";

                        context.Database.ExecuteSqlCommand(sql, parameters);

                    }

                    ic.UndoImpersonation();
                }

            };

            var result = new SaveResult();
            result.Messages.Add(outMsg);
            return result;
        }

        /// <summary>
        /// UTILITY to DELETE Batch Reports or Batch Reports Jobs (Queue)
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="keyColName"></param>
        /// <param name="keyValue"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        private ISaveResult DeleteByPrimaryKey(string tableName, string keyColName, string keyValue, int userId)
        {
            var result = new SaveResult();
            var parameters = new object[]
            {
                new OracleParameter("InTableName", OracleDbType.Varchar2, ParameterDirection.Input) {Value = tableName},
                new OracleParameter("InRefColName", OracleDbType.Varchar2, ParameterDirection.Input)
                {
                    Value = keyColName
                },
                new OracleParameter("InKeyValue", OracleDbType.Varchar2, ParameterDirection.Input) {Value = keyValue},
                new OracleParameter("InUserID", OracleDbType.Int32, ParameterDirection.Input) {Value = userId},
            };

            try
            {
                // saves a new batch report entry (a report in a batch report)
                context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_DELETE_BY_KEY.MAIN(" +
                                       "InTableName => :InTableName," +
                                       "InRefColName => :InRefColName," +
                                       "InKeyValue => :InKeyValue," +
                                       "InUserID => :InUserID);" +
                                       "END;", parameters);
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
            }

            return result;
        }

        /// <summary>
        /// deletes custom report 
        /// </summary>
        /// <param name="reportCode"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult DeleteReport(Report report)
        {

            var result = new SaveResult();
            //if (report.IsCustomBirt)
            //{
            var parameters = new object[]
            {
            new OracleParameter("P_REPORTCODE", OracleDbType.Varchar2, ParameterDirection.Input).Value = report.ReportCode,
            };

            try
            {
                // delete custom report
                context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_CUSTOM_REPORT.SP_DELETE_CUSTOM_REPORT(" +
                                                        "P_REPORTCODE => :P_REPORTCODE" +
                                                        ");" +
                                                        "END;", parameters);
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
            }
            return result;
        }

        [Transaction]
        public List<BatchReportJob> GetAllBatchJobs(int companyId)
        {
            return QueryBatchJobs(companyId);
        }

        [Transaction]
        public List<BatchReportJob> GetBatchReportJobs(int companyId, DateTime startDate, DateTime endDate)
        {
            return QueryBatchJobs(companyId, startDate, endDate);
        }

        //Method added by Shravan 29-Nov-18
        [Transaction]
        public BatchReportJob GetBatchReportJobByBatchId(int companyId, int BatchId)
        {
            var batchjobs = QueryBatchJobs(companyId, null, null, BatchId);
            if (batchjobs != null)
                return batchjobs.FirstOrDefault();
            else
                return null;
        }

        //int? BatchId = null prarameter added by Shravan 29-Nov-18
        [Trace]
        private List<BatchReportJob> QueryBatchJobs(int companyId, DateTime? startDate = null, DateTime? endDate = null, int? BatchId = null)
        {
            var predicate = PredicateBuilder.True<Workflow.EMS_JOB_QUEUE>();
            predicate = predicate.And(x => x.COMPANYID == 0 || x.COMPANYID == companyId);
            predicate = predicate.And(x => x.JOBTYPE == 1);
            if (startDate.HasValue) predicate = predicate.And(x => x.JOBSUBMITDATE >= startDate);
            if (endDate.HasValue) predicate = predicate.And(x => x.JOBSUBMITDATE <= endDate);
            //Below line added by Shravan 29-Nov-18
            if (BatchId.HasValue) predicate = predicate.And(x => x.BATCHID == BatchId);

            var entities = context.EMS_JOB_QUEUES.AsExpandable().Where(predicate).Select(x => new
            {
                Id = x.JOBID,
                BatchReportId = x.BATCHID,
                StatusCode = x.EMS_JOB_STATUS_CODES.JOBSTATUS,
                PriorityCode = x.EMS_JOB_PRIORITIES.JOBPRIORITYDESCR,
                SubmitTime = x.JOBSUBMITDATE,
                StartTime = x.JOBSTARTDATE,
                CompleteTime = x.JOBCOMPLETEDATE,
                JobName = x.JOBNAME,
                Requestor = x.JOBREQUESTER,
                DependencyJobId = x.JOBDEPID,
                ServiceName = x.SERVICENAME,
                MachineName = x.MACHINENAME
            });

            var translator = new WorkflowEnumTranslator();

            var jobs = new List<BatchReportJob>();
            foreach (var entity in entities)
            {
                var job = new BatchReportJob();
                job.Id = entity.Id.ToInt();
                job.BatchReportId = entity.BatchReportId.ToInt();
                job.JobStatusCode = entity.StatusCode;
                job.JobPriority = translator.TranslateJobPriority(entity.PriorityCode);
                job.SubmitTimestamp = entity.SubmitTime;
                job.StartTimestamp = entity.StartTime;
                job.CompleteTimestamp = entity.CompleteTime;
                job.JobName = entity.JobName;
                job.JobRequestor = entity.Requestor;
                job.DependencyJobId = entity.DependencyJobId.ToInt();
                job.ServiceName = entity.ServiceName;
                job.MachineName = entity.MachineName;
                jobs.Add(job);
            }

            return jobs;
        }

        //
        [Transaction]
        public List<Report> GetAllAvailableReports(int companyId, int roleId, int userId, bool capAnalyticsOnly = false)
        {
            var reports = QueryReports(companyId, roleId, userId, false, false, "", capAnalyticsOnly);
            if (!capAnalyticsOnly)
            {
                return reports;
            }
            else
            {
                var capAnalyticsReport = reports.Where(x => x.CapAnalyticsRelativeFlag).ToList();
                capAnalyticsReport.Add(reports.Where(x => x.ReportCode == "CAP_TAB_FUL_DTL").FirstOrDefault());
                capAnalyticsReport.Remove(reports.Where(x => x.ReportCode == "Waterfall_Analysis").FirstOrDefault());
                return capAnalyticsReport;
            }
        }

        [Transaction]
        public List<Report> GetFavoriteReports(int companyId, int roleId, int userId)
        {
            var reports = QueryReports(companyId, roleId, userId, true);
            return reports;
        }

        [Transaction]
        public List<Report> GetRecentReports(int companyId, int roleId, int userId)
        {
            var reports = QueryReports(companyId, roleId, userId, false, true);
            return reports;
        }

        [Transaction]
        public ISaveResult UpdateFavoriteReport(int companyId, int roleId, int userId, string reportCode,
            bool isFavorite)
        {
            var result = new SaveResult();
            try
            {
                //
                var report =
                    (from reports in context.EMS_REPORTS
                     join rpt_cmp in context.EMS_REPORT_COMPANY on reports.REPORTCODE equals rpt_cmp.REPORTCODE
                     select new { reports.REPORTCODE, rpt_cmp.COMPANYID, rpt_cmp.ROLEID, rpt_cmp.USERID })
                    .First(x => (x.COMPANYID == companyId || x.COMPANYID == 0)
                                && (x.ROLEID == roleId || x.ROLEID == 0)
                                && (/*x.USERID == userId ||*/ x.USERID == 0)
                                && x.REPORTCODE == reportCode);
                var entities =
                    context.EMS_USER_PREFERENCES.Where(x =>
                            x.USERID == userId && x.ROLEID == roleId && x.USERPREFERENCEKEY == report.REPORTCODE &&
                            x.USERPREFERENCETYPEID == 1).ToList();
                if (entities.Any())
                {
                    context.EMS_USER_PREFERENCES.RemoveRange(entities);
                }
                if (isFavorite)
                {
                    var key = context.Database.SqlQuery<Int64>("SELECT SEQ_USER_PREFERENCE.NEXTVAL FROM DUAL");
                    var newFav = new EMS_USER_PREFERENCE();
                    newFav.USERPREFERENCEID = key.FirstOrDefault();
                    newFav.ROLEID = roleId;
                    newFav.USERID = userId;
                    newFav.USERPREFERENCETYPEID = 1;
                    newFav.USERPREFERENCEKEY = report.REPORTCODE;
                    newFav.LASTMODUSERID = userId;
                    newFav.LASTMODDATETIME = DateTime.Now;
                    context.EMS_USER_PREFERENCES.Add(newFav);
                }

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating report favorite");
                result.AddError("Unable to update report favorite");
            }
            return result;
        }

        [Transaction]
        public ISaveResult UpdateHideFormulasInExcel(int companyId, int roleId, int userId, string reportCode,
           bool IsHideFormulasInExcel)
        {
            var result = new SaveResult();
            try
            {
                var emsReport = context.EMS_REPORTS.First(x => x.REPORTCODE == reportCode);
                emsReport.HIDEFORMULASINEXCEL = IsHideFormulasInExcel ? "Y" : "N";
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating report Hide Formulas in Excel");
                result.AddError("Unable to update report Hide Formulas in Excel");
            }
            return result;
        }

        [Transaction]
        public ReportFilterGraph GetFilters(int companyId, string reportCode, int roleId, int userId)
        {

            //userId input parm for use in object below when userid level control implemented for ems_report_company            
            //|| roleId == 0 --Condition added by shravan 25-feb-19 - as per discussion with arpana
            var goodReportCodes = context.EMS_REPORT_COMPANY.Where(x => (x.ROLEID == 0 || x.ROLEID == roleId || roleId == 0)
                                                        && (x.COMPANYID == 0 || x.COMPANYID == companyId)
                                                        && (x.USERID == 0 /*|| x.USERID== userId)*/)).Select(x => x.REPORTCODE).Distinct();

            var entities = context.EMS_REPORT_DISPLAY_PARM_GROUP1.Where(
                x => x.REPORTCODE == reportCode
                       && x.PARAMETERGROUPID != 62
                       && goodReportCodes.Contains(x.REPORTCODE))
                .Select(x => new
                {
                    ParamGroupId = x.PARAMETERGROUPID,
                    FilterType = x.EMS_REPORT_PARAMETER_GROUP1.EMS_REPORT_PARAMETER_TEMPLATE.NAME,
                    //FilterName = x.EMS_REPORT_PARAMETER_GROUP1.PARAMETERGROUPNAME,
                    FilterCode = x.EMS_REPORT_PARAMETER_GROUP1.PARAMETERGROUPCODE,
                    FilterName =
                       context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID)
                           .Max(y => y.LABELNAME),
                    TextBoxRequired =
                       context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID)
                           .Select(y => y.TXTBOXREQUIRED),
                    TextBoxType =
                       context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID)
                           .Select(y => y.TXTBOXTYPE),
                    HardCodedValues =
                       context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID)
                           .Select(y => y.ITEMS),
                    HardCodedKeys =
                       context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID)
                           .Select(y => y.KEYS),
                    //DRTOKEY = context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID).Select(y => y.DRFTOKEY),
                    //DRFROMKEY = context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID).Select(y => y.DRFFROMKEY),
                    //FRALLKEY = context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID).Select(y => y.DRFALLKEY),
                    Items = x.ITEMS,
                    Keys = x.KEYS,
                    HasDefault =
                       context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID)
                           .Select(y => y.DEFAULTFILTER),
                    DefaultKey =
                       context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID)
                           .Select(y => y.DEFAULTVALUE),
                    KeyValueLookupSql =
                       context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID)
                           .Select(y => y.SQL),
                    KeyValueLookupFunction =
                       context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID)
                           .Select(y => y.STOREDPROCEDURE),
                    SortOrder1 = x.SORTORDER,
                    SortOrder2 = x.EMS_REPORT_PARAMETER_GROUP1.SORTORDER,
                    SortOrder3 =
                       context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID)
                           .Select(y => y.SORTORDER),
                    SortOrder4 = x.EMS_REPORT_PARAMETER_GROUP1.EMS_REPORT_PARAMETER_TEMPLATE.SORTORDER,
                    IsRange =
                       context.EMS_REPORT_DISPLAY_PARM_GROUP1.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID)
                           .Max(y => y.TXTBOXISRANGE),
                    IsRange2 =
                       context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID)
                           .Max(y => y.TXTBOXISRANGE),
                    FilterVisibleSP = context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID)
                        .Max(y => y.FILTERVISIBLESP),
                    FeatureID = context.EMS_REPORT_PARAMETER_GROUP2.Where(y => y.PARAMETERGROUPID == x.PARAMETERGROUPID)
                        .Max(y => y.FEATUREID),
                });

            var translator = new ReportEnumTranslator();
            var filters = new List<ReportFilter>();

            foreach (var entity in entities)
            {
                //If this filter is depended on a feature, hide if the feature is not enabled 
                if (entity.FeatureID != null)
                {
                    var isFeatureEnabledResult =
                        _featureRepository.IsFeatureEnabled(entity.FeatureID.ToDecimal(), companyId); // PIU Feature  -- temporary fix

                    if (!isFeatureEnabledResult.Enabled)
                        continue;
                }

                if (entity.FilterVisibleSP != null)
                {
                    var parameters = new object[] { new OracleParameter("companyId", companyId) };

                    var spEnabled = context.Database.SqlQuery<string>(
                        string.Format("select {0}(:companyId) from dual", entity.FilterVisibleSP),
                        parameters).FirstOrDefault();

                    if (spEnabled != "Y")
                        continue;
                }

                var filter = new ReportFilter();
                filter.Id = entity.ParamGroupId.ToInt();
                filter.FilterCode = entity.FilterCode;
                filter.FilterName = entity.FilterName;
                filter.FilterType = translator.TranslateFilterType(entity.FilterType);
                filter.IsRange = entity.IsRange == null ? entity.IsRange2 == "Y" : entity.IsRange == "Y";
                //get keys
                //if (filter.FilterType == FilterType.DateRange)
                //{
                //    filter.ToKey = "";
                //    filter.FromKey = "";
                //    filter.AllKey = "";
                //}

                decimal? sort3 = null;
                if (entity.SortOrder3.ToList().Any())
                {
                    sort3 = entity.SortOrder3.ToList().FirstOrDefault();
                }
                var sort = entity.SortOrder1 ?? entity.SortOrder2 ?? sort3 ?? entity.SortOrder4;
                filter.SortOrder = sort.ToInt();

                var hardCodedValues = entity.Items ?? entity.HardCodedValues.ToList().FirstOrDefault();
                var hardCodedKeys = entity.Keys ?? entity.HardCodedKeys.ToList().FirstOrDefault();
                var lookupSql = entity.KeyValueLookupSql.ToList().FirstOrDefault();
                var lookupFunc = entity.KeyValueLookupFunction.ToList().FirstOrDefault();
                if (!string.IsNullOrEmpty(hardCodedValues))
                {
                    filter.LoadFilterItemsFromString(hardCodedKeys, hardCodedValues);
                }
                else if (!string.IsNullOrEmpty(lookupSql) && filter.FilterType == FilterType.DatePicker)
                {
                    filter.LoadDateRangeFilterItemsFromSQL(lookupSql, companyId, this, reportCode);
                }
                else if (!string.IsNullOrEmpty(lookupSql) && filter.FilterType != FilterType.SearchAndAdd)
                {
                    filter.LoadFilterItemsFromSQL(lookupSql, companyId, this, reportCode);
                }
                else if (!string.IsNullOrEmpty(lookupSql) && filter.FilterType == FilterType.SearchAndAdd)
                {
                    if (filter.FilterName.ToLower().Contains("grantee") ||
                        filter.FilterName.ToLower().Contains("participant"))
                        filter.GridHeader = "NAME (PARTICIPANT ID)";
                    else if (filter.FilterName.ToLower().Contains("award"))
                        filter.GridHeader = "GRANT NUMBER (PARTICIPANT ID)";
                    filter.LoadFilterItemsFromSQLWithSearch(filter.FilterName, companyId, this);
                }
                else if (!string.IsNullOrEmpty(lookupFunc))
                {
                    filter.LoadFilterItemsFromFunction(lookupFunc, reportCode, this, companyId, roleId);
                }

                filters.Add(filter);
            }

            var graph = new ReportFilterGraph { ReportCode = reportCode };

            graph.Filters = filters.OrderBy(x => x.SortOrder).ToList();
            graph.ShowParametersOnReports = context?.BS__EMS_COMPANIES?.FirstOrDefault(x => x.COMPANYID == companyId)
                ?.SHOWPARAMETERSONREPORTS == "Y";
            return graph;
        }

        public FormReportFilter GetFormReportFilters(int companyId, int roleId, string reportCode)
        {
            var formReportFilter = new FormReportFilter()
            {
                FormId = 1,
                FormReportName = roleId == 22 ? "Employee Form 3921" : "Employee Form 3922",
                PageTitle = roleId == 22 ? "Certent IRS Reporting Form 3921" : "Certent IRS Reporting Form 3922"
            };
            var entities = (from f in context.EMS_EMPLOYEE_FORMS
                            join r in context.EMS_EMPLOYEE_FORM_TO_ROLES on f.EMPLOYEEFORMID equals r.EMPLOYEEFORMID
                            where r.ROLEID == roleId
                            orderby f.EMPLOYEEFORMDESCRIPTION
                            select new
                            {
                                f.EMPLOYEEFORMID,
                                f.EMPLOYEEFORMDESCRIPTION
                            });
            foreach (var entity in entities)
            {
                formReportFilter.ReportFilterItems.Add(new ReportFilterItem()
                {
                    Id = entity.EMPLOYEEFORMID.ToString(),
                    Value = entity.EMPLOYEEFORMDESCRIPTION,
                });
            }
            return formReportFilter;
        }

        [Transaction]
        public Report GetReport(int companyId, int roleId, int userId, string reportCode)
        {
            if (HasAccess(companyId, roleId, userId, reportCode))
            {
                var report = QueryReports(companyId, roleId, userId, false, false, reportCode, true);
                return report.FirstOrDefault();
            }
            else return null;
        }

        [Transaction]
        public bool IsDeletedReport(int companyId, int roleId, int userId, string reportCode)
        {
            if (HasAccess(companyId, roleId, userId, reportCode))
            {
                var report = context.EMS_REPORTS.First(x => x.REPORTCODE == reportCode);
                if (report != null)
                    if (report.ISDELETED == "Y")
                        return true;
            }
            return false;
        }

        [Transaction]
        public Dictionary<string, string> LoadFiltersFromSQL(string sql, int companyId, string reportCode = "")
        {
            // not parameterized on purpose as EF won't bind variables correctly in this instance
            if (sql.ToUpper().Contains(":COMPANYID"))
            {
                sql = sql.Replace(":COMPANYID", companyId.ToString());
            }
            if (sql.ToUpper().Contains(":VALUE"))
            {
                sql = sql.Replace(":VALUE", "0");
            }
            if (sql.ToUpper().Contains(":REPORTCODE"))
            {
                sql = sql.Replace(":REPORTCODE", $"'{reportCode}'");
            }

            var filters = new Dictionary<string, string>();
            var conn = context.Database.Connection as OracleConnection;
            var cmd = new OracleCommand(sql, conn);
            var reader = cmd.ExecuteReader();
            int autoId = 0; // some things don't have
            while (reader.Read())
            {
                string key = reader.GetValue(0)?.ToString() ?? autoId.ToString();
                string val = reader.GetValue(1)?.ToString() ?? "";
                if (!filters.ContainsKey(key)) filters.Add(key, val);
                autoId++;
            }

            return filters;
        }

        [Transaction]
        public Dictionary<string, string> LoadFiltersFromFunction(string functionName, string reportCode, int companyId, int roleId)
        {
            var dictionary = new Dictionary<string, string>();

            if (!functionName.ToLower().Contains("report_types") && !functionName.ToLower().Contains("award_types"))
                return dictionary;

            var report = context.EMS_REPORTS.FirstOrDefault(x => x.REPORTCODE == reportCode);
            var company = context.EMS_COMPANY_EXTENDED.FirstOrDefault(x => x.COMPANYID == companyId);

            if (report == null) return dictionary;

            var rptInformation = new
            {
                CsvEnabled = report.ENABLECSVFLAG == "Y",
                TxtEnabled = report.ENABLETXTFLAG == "Y",
                AwardTypes = report.AWARDTYPES,
                EMDefaultReportType = company.EMDEFAULTREPORTTYPE,
                ESPPDefaultReportType = company.ESPPDEFAULTREPORTTYPE,

                //Added By Shravan 20-Dec-18
                CcsvEnabled = company.HIDEINTERACTIVE == "N" && reportCode.StartsWith("USER") && report.INTERACTIVEDATA != null,
                XlsxEnabled = company.HIDEINTERACTIVE == "N" && (report.ENABLECSVFLAG == "Y" || report.ENABLETXTFLAG == "Y"),
                PdfEnabled = company.HIDEINTERACTIVE == "N" && (report.ENABLECSVFLAG == "Y" || report.ENABLETXTFLAG == "Y"),
                XXlsxEnabled = company.HIDEINTERACTIVE == "N" && (report.ENABLECSVFLAG == "Y" || report.ENABLETXTFLAG == "Y")
            };

            //var sql = "TRUNCATE TABLE EMS_TEMP_REPORT_PARAM_KEYS";
            //context.Database.ExecuteSqlCommand(sql);

            if (functionName.ToLower().Contains("report_types"))
            {
                #region temp-table non-sense

                //sql =
                //    "INSERT INTO EMS_TEMP_REPORT_PARAM_KEYS (KEY, VALUE, SORTORDER) VALUES ('html', 'Web Report (HTML)', 1);";

                //if(rptInformation.CsvEnabled) sql += "INSERT INTO EMS_TEMP_REPORT_PARAM_KEYS(KEY, VALUE, SORTORDER) VALUES ('csv', 'Excel File (CSV)', 2);";
                //if(rptInformation.TxtEnabled) sql += "INSERT INTO EMS_TEMP_REPORT_PARAM_KEYS (KEY, VALUE, SORTORDER) VALUES ('txt', 'Tab Delimited (TXT)', 3);";

                //context.Database.ExecuteSqlCommand("BEGIN" + sql + "END;");
                //sql = "SELECT KEY, VALUE FROM EMS_TEMP_REPORT_PARAM_KEYS ORDER BY SORTORDER;";
                //var response = context.Database.SqlQuery<FilterLookupContainer>(sql);
                //return response.ToDictionary(x => x.Key, x => x.Value);

                #endregion

                if (roleId == (int)RoleEnum.ESPP_Plan_Admin
                    || roleId == (int)RoleEnum.ESPP_ACCOUNTING_ANONYMOUS || roleId == (int)RoleEnum.ESPP_Employee
                    || roleId == (int)RoleEnum.ESPP_INTEGRATOR || roleId == (int)RoleEnum.ESPP_REPORTS_ONLY
                    || roleId == (int)RoleEnum.ESPP_ACCOUNTING_ADMIN)
                {

                    if (rptInformation.ESPPDefaultReportType == "html")
                    {
                        dictionary.Add("html", "Web Report (HTML)");
                        if (rptInformation.CsvEnabled) dictionary.Add("csv", "Excel File (CSV)");
                    }
                    else if (rptInformation.ESPPDefaultReportType == "csv")
                    {
                        if (rptInformation.CsvEnabled) dictionary.Add("csv", "Excel File (CSV)");
                        dictionary.Add("html", "Web Report (HTML)");
                    }
                    else
                    {
                        dictionary.Add("html", "Web Report (HTML)");
                        if (rptInformation.CsvEnabled) dictionary.Add("csv", "Excel File (CSV)");
                    }
                }
                else
                {
                    if (rptInformation.EMDefaultReportType == "html")
                    {
                        dictionary.Add("html", "Web Report (HTML)");
                        if (rptInformation.CsvEnabled) dictionary.Add("csv", "Excel File (CSV)");
                    }
                    else if (rptInformation.EMDefaultReportType == "csv")
                    {
                        if (rptInformation.CsvEnabled) dictionary.Add("csv", "Excel File (CSV)");
                        dictionary.Add("html", "Web Report (HTML)");
                    }
                    else
                    {
                        dictionary.Add("html", "Web Report (HTML)");
                        if (rptInformation.CsvEnabled) dictionary.Add("csv", "Excel File (CSV)");
                    }
                }
                if (rptInformation.CcsvEnabled) dictionary.Add("ccsv", "Custom CSV File (CSV)");
                if (rptInformation.TxtEnabled) dictionary.Add("txt", "Tab Delimited (TXT)");

                //Added By Shravan 20-Dec-18
                if (rptInformation.XlsxEnabled) dictionary.Add("xlsx", "Excel File (XLSX)");
                if (rptInformation.PdfEnabled) dictionary.Add("pdf", "PDF File (PDF)");
                if (rptInformation.XXlsxEnabled) dictionary.Add("xxlsx", "Excel File - Detailed (XLSX)");
            }
            else
            {
                #region tempTable non-sense

                //    sql = rptInformation.AwardTypes
                //                        .Split(',')
                //                        .Aggregate("INSERT INTO EMS_TEMP_REPORT_PARAM_KEYS (KEY, VALUE, SORTORDER) VALUES ('all', '-- All --', 1);"
                //                                    , (current, awardtype) => current + $"INSERT INTO EMS_TEMP_REPORT_PARAM_KEYS (KEY, VALUE, SORTORDER) VALUES ('{awardtype}', '{awardtype}', 2)");

                //    context.Database.ExecuteSqlCommand("BEGIN" + sql + "END;");

                //    sql =
                //        "select decode(key, 'ISO', 'I', 'NQSO', 'N', 'ESPP', 'E', 'RSA', 'A', 'RSU', 'U', 'RSP', 'P', key) as key, value from ems_temp_report_param_keys order by sortorder, value;";
                //    var response =context.Database.SqlQuery<FilterLookupContainer>(sql);
                //    return response.ToDictionary(x => x.Key, x => x.Value);

                #endregion

                dictionary.Add("all", "-- All --");
                if (string.IsNullOrEmpty(rptInformation.AwardTypes))
                {
                    return dictionary;
                }
                //{
                //    dictionary.Add("I", "ISO");
                //    dictionary.Add("N", "NQSO");
                //    dictionary.Add("E", "ESPP");
                //    dictionary.Add("A", "RSA");
                //    dictionary.Add("U", "RSU");
                //    dictionary.Add("P", "RSP");
                //    return dictionary;
                //}
                foreach (var awardType in rptInformation.AwardTypes.Split(','))
                {
                    var translatedAwardType = TranslateAwardType(awardType);
                    if (!dictionary.ContainsKey(translatedAwardType))
                    {
                        dictionary.Add(translatedAwardType, awardType);
                    }
                }
            }
            return dictionary;
        }

        [Trace]
        private static string TranslateAwardType(string awardType)
        {
            switch (awardType)
            {
                case "ISO":
                    return "I";
                case "NQSO":
                    return "N";
                case "ESPP":
                    return "E";
                case "RSA":
                    return "A";
                case "RSU":
                    return "U";
                case "RSP":
                    return "P";
                default:
                    return awardType;
            }
        }

        [Transaction]
        public ReportOptions GetCategorizationOptions(int companyId)
        {
            var options = new ReportOptions();

            var audienceOptions = context.BS__LOOKUP_VALUES.Where(
                x => x.LOOKUPCATEGORYID == (int)LookupCategory.ReportAudience && x.COMPANYID == companyId)
                .Select(x => new
                {
                    Id = x.LOOKUPID,
                    Audience = x.VALUE
                }).ToList();

            options.Subcategories = context
                                    .EMS_REPORT_SUBCATEGORIES
                                    .Where(x => x.CATEGORYID == 13).Select(x => new ReportSubcategory
                                    {
                                        Id = (int)x.SUBCATEGORYID,
                                        Name = x.SUBCATEGORYNAME
                                    }).ToList();

            foreach (var item in audienceOptions)
            {
                var audience = new ReportAudience();
                audience.Id = item.Id.ToInt();
                audience.Audience = item.Audience;
                options.Audiences.Add(audience);
            }

            var frequencies = context.BS__LOOKUP_VALUES.Where(
                x => x.LOOKUPCATEGORYID == (int)LookupCategory.ReportFrequency)
                .Select(x => new
                {
                    Id = x.LOOKUPID,
                    Frequency = x.VALUE
                }).ToList();

            foreach (var item in frequencies)
            {
                var freq = new ReportFrequency();
                freq.Id = item.Id.ToInt();
                freq.Frequency = item.Frequency;
                options.Frequencies.Add(freq);
            }

            options.FiscalPeriods = GetFiscalPeriods(companyId);

            var types = context.EMS_REPORT_CATEGORIES.Select(x => x.CATEGORYNAME).Distinct().ToList();
            options.Types = types;

            return options;
        }

        [Trace]
        private List<FiscalPeriod> GetFiscalPeriods(int companyId)
        {
            var fiscalPeriods = new List<FiscalPeriod>();
            var emsFiscalPeriods = context.EMS_FISCAL_PERIOD.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                PeriodStart = x.FISCALPERIODSTART,
                PeriodEnd = x.FISCALPERIODEND,
                PeriodCode = x.FISCALPERIODCODE
            }).OrderByDescending(x => x.PeriodCode);

            if (emsFiscalPeriods.Any())
            {
                emsFiscalPeriods.ToList().ForEach(x => fiscalPeriods.Add(new FiscalPeriod
                {
                    StartDate = x.PeriodStart.Value,
                    EndDate = x.PeriodEnd.Value,
                    FiscalPeriodCode = x.PeriodCode
                }));
                return fiscalPeriods;
            }

            var minDate = context.BS__EMS_SECURITIES.Where(x => x.COMPANYID == companyId).Min(x => x.DATECREATED);
            if (minDate == null)
                return fiscalPeriods;

            var fiscalYearEnd = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.FISCALYEAREND;
            if (fiscalYearEnd == null)
                return fiscalPeriods;

            var today = DateTime.Now;
            var fyeMonth = (int)(fiscalYearEnd.Value / 100);
            var fyeDay = (int)(fiscalYearEnd.Value - (fyeMonth * 100));
            var fyeYear = today.Year;

            var lastFiscalYearEnd = new DateTime(fyeYear, fyeMonth, fyeDay);
            var nextQtrEnd = lastFiscalYearEnd > today ? lastFiscalYearEnd.AddYears(-1) : lastFiscalYearEnd;
            var prevQtrEnd = nextQtrEnd;
            while (nextQtrEnd < today)
            {
                prevQtrEnd = nextQtrEnd;
                nextQtrEnd = nextQtrEnd.AddMonths(3);
                var monthMaxDays = DateTime.DaysInMonth(nextQtrEnd.Year, nextQtrEnd.Month);
                var dayDiff = monthMaxDays - nextQtrEnd.Day;
                nextQtrEnd = nextQtrEnd.AddDays(dayDiff);
            }

            var currQtrStart = prevQtrEnd.AddMonths(1);
            currQtrStart = new DateTime(currQtrStart.Year, currQtrStart.Month, 1, 0, 0, 0, currQtrStart.Kind);

            fiscalPeriods.Add(new FiscalPeriod
            {
                FiscalPeriodCode = "QE Today",
                StartDate = currQtrStart,
                EndDate = DateTime.Now
            });
            var currQtrEnd = prevQtrEnd;
            while (currQtrStart > minDate)
            {
                currQtrEnd = prevQtrEnd;
                prevQtrEnd = prevQtrEnd.AddMonths(-3);
                var monthMaxDays = DateTime.DaysInMonth(prevQtrEnd.Year, prevQtrEnd.Month);
                var dayDiff = monthMaxDays - prevQtrEnd.Day;
                prevQtrEnd = prevQtrEnd.AddDays(dayDiff);
                currQtrStart = new DateTime(prevQtrEnd.Year, prevQtrEnd.Month, 1);
                currQtrStart = currQtrStart.AddMonths(1);
                fiscalPeriods.Add(new FiscalPeriod()
                {
                    FiscalPeriodCode = "QE " + currQtrEnd.ToString("d"),
                    StartDate = currQtrStart,
                    EndDate = currQtrEnd
                });
            }

            return fiscalPeriods;
        }

        [Transaction]
        public ISaveResult UpdateCategorizationOptions(int companyId, string reportCode, ReportOptions options)
        {
            var result = new SaveResult();
            try
            {
                // blow away the current settings
                var existingFrequencies =
                    context.EMS_REPORT_FREQUENCIES.Where(x => x.COMPANYID == companyId && x.REPORTCODE == reportCode);
                var existingAudiences =
                    context.EMS_REPORT_AUDIENCES.Where(x => x.COMPANYID == companyId && x.REPORTCODE == reportCode);
                if (existingFrequencies.Any()) context.EMS_REPORT_FREQUENCIES.RemoveRange(existingFrequencies);
                if (existingAudiences.Any()) context.EMS_REPORT_AUDIENCES.RemoveRange(existingAudiences);

                foreach (var freq in options.Frequencies)
                {
                    var entity = new EMS_REPORT_FREQUENCY();
                    entity.FREQUENCYID =
                        context.Database.SqlQuery<long>("SELECT SEQ_EMS_REPORT_FREQUENCY.NEXTVAL FROM DUAL")
                            .FirstOrDefault();
                    entity.COMPANYID = companyId;
                    entity.REPORTCODE = reportCode;
                    entity.LOOKUPID = context.BS__LOOKUP_VALUES.Where(
                            x =>
                            x.LOOKUPCATEGORYID == (int)LookupCategory.ReportFrequency && x.VALUE == freq.Frequency &&
                                x.LOOKUPID == freq.Id).Select(x => x.LOOKUPID).FirstOrDefault();
                    context.EMS_REPORT_FREQUENCIES.Add(entity);
                }

                foreach (var audience in options.Audiences)
                {
                    var entity = new EMS_REPORT_AUDIENCE();
                    entity.AUDIENCEID =
                        context.Database.SqlQuery<long>("SELECT SEQ_EMS_REPORT_AUDIENCE.NEXTVAL FROM DUAL")
                            .FirstOrDefault();
                    entity.COMPANYID = companyId;
                    entity.REPORTCODE = reportCode;
                    entity.LOOKUPID =
                        context.BS__LOOKUP_VALUES.Where(
                            x =>
                                x.LOOKUPCATEGORYID == (int)LookupCategory.ReportAudience &&
                                x.VALUE == audience.Audience &&
                                x.LOOKUPID == audience.Id && x.COMPANYID == companyId)
                            .Select(x => x.LOOKUPID)
                            .FirstOrDefault();
                    context.EMS_REPORT_AUDIENCES.Add(entity);
                }

                // TODO - implement "types" once we get a spec for it

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating report categorization options");
                result.AddError("Unable to update report categorization options");
            }
            return result;
        }

        [Trace]
        private List<Report> QueryReports(int companyId, int roleId, int userId, bool filterToFavorites = false,
            bool filterToRecent = false, string reportCode = "", bool capAnalyticsIncluded = false)
        {
            //update the object below to include userid when userid level control is implemented for ems_report_company
            var goodReportCodes = context.EMS_REPORT_COMPANY.Where(x => x.ROLEID == roleId
                                                                        && (x.COMPANYID == 0 || x.COMPANYID == companyId)
                                                                        && (x.USERID == 0 /*|| x.USERID== userId)*/)).Select(x => x.REPORTCODE);

            var predicate = PredicateBuilder.True<EMS_REPORT>();
            predicate = predicate.And(x => x.ISDELETED == "N");
            if (!_featureRepository.IsMulticurrencyEnabled(companyId))
            {
                //Filter out exchage rate report when multi currency is not enabled for given company.
                predicate = predicate.And(x => x.IsMultiCurrencyReport == "N");
            }
            var CompanyData = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).ToList();

            var cBlockESPPFinancialReports = CompanyData[0].BLOCKESPPFINANCIALREPORTS;
            var cSelection16FilerFlag = CompanyData[0].SECTION16FILERFLAG;
            var capTableAnalyticsFlag = _companyRepo.IsCapTableAnalyticsEnabled(companyId) && _userRepo.IsCapTableAnalyticsEnabled(userId);
            var isPIUEnabled = _companyRepo.IsPIUEnabled(companyId);
            //predicate = predicate.And(x => x.COMPANYID == 0 || x.COMPANYID == companyId);
            predicate = predicate.And(x => goodReportCodes.Contains(x.REPORTCODE));
            if (cBlockESPPFinancialReports == "Y")
            {
                predicate = predicate.And(x => x.ESPPFINANCIALREPORT == "N");
            }
            if (filterToFavorites)
            {
                predicate =
                    predicate.And(
                        x =>
                            context.EMS_USER_PREFERENCES.Count(
                                y =>
                                    y.USERPREFERENCETYPEID == 1 && y.USERPREFERENCEKEY == x.REPORTCODE &&
                                    y.ROLEID == roleId && y.USERID == userId) > 0);
            }
            if (filterToRecent)
            {
                DateTime cutOffDate = DateTime.Now.AddDays(-30);
                var recentReportCodes =
                    context.EMS_WEB_SITE_LOGS.Where(
                        x =>
                            x.REPORTCODE != null && x.COMPANYID == companyId && x.ROLEID == roleId && x.USERID == userId &&
                            x.TIMESTAMP >= cutOffDate)
                        .Select(x => x.REPORTCODE).Distinct().ToList();
                predicate = predicate.And(x => recentReportCodes.Contains(x.REPORTCODE));
            }

            if (cSelection16FilerFlag == "N")
                predicate = predicate.And(x => x.SECTION16RELATIVEFLAG == "N");

            if (!capAnalyticsIncluded || !capTableAnalyticsFlag)
            {
                predicate = predicate.And(x => x.CAPANALYTICSRELATIVEFLAG == "N");
            }

            bool isReportBatchable = false;
            if (!string.IsNullOrEmpty(reportCode))
            {
                predicate = predicate.And(x => x.REPORTCODE == reportCode);
                //replace the 0 in the signature below when userid level control is implemented
                isReportBatchable = IsReportBatchable(companyId, reportCode, 0);
            }
            if (!isPIUEnabled)
            {
                predicate = predicate.And(x => !x.REPORTCODE.Equals("PIU_EXIT_TABLE_DETAIL") && !x.REPORTCODE.Equals("PIU_EXIT_TABLE_SUMMARY"));
            }

            var entities = context.EMS_REPORTS.AsExpandable().Where(predicate).Select(x => new
            {
                CompanyId = companyId,
                ReportCode = x.REPORTCODE,
                Title = x.REPORTTITLE,
                Name = x.REPORTNAME,
                Description = x.REPORTDESCRIPTION,
                CsvFileName = x.CSVFILENAME,
                StoredProc = x.STOREDPROCNAME,
                TempTable = x.TEMPTBL,
                ReportSourceId = x.REPORTSOURCETYPEID,
                StandardReport = x.STANDARDREPORTFLAG,
                ComputeFvExpFlag = x.COMPUTEFVEXPFLAG,
                CategoryId = x.CATEGORYID,
                SubCategoryId = x.SUBCATEGORYID,
                ParentCategory =
                        context.EMS_REPORT_CATEGORIES.Where(y => y.CATEGORYID == x.CATEGORYID)
                            .Select(y => y.CATEGORYNAME),
                SubCategory =
                        context.EMS_REPORT_SUBCATEGORIES.Where(
                            y => y.CATEGORYID == x.CATEGORYID && y.SUBCATEGORYID == x.SUBCATEGORYID)
                            .Select(y => y.SUBCATEGORYNAME),
                AwardTypes = x.AWARDTYPES,
                Favorite =
                        context.EMS_USER_PREFERENCES.Count(
                            y =>
                                y.USERPREFERENCETYPEID == 1 && y.USERPREFERENCEKEY == x.REPORTCODE && y.ROLEID == roleId &&
                                y.USERID == userId),
                Audiences = x.EMS_REPORT_AUDIENCE.Where(y => y.COMPANYID == companyId),
                Frequency = x.EMS_REPORT_FREQUENCY.Where(y => y.COMPANYID == companyId),
                IsCustomBirt = x.ISCUSTOMBIRT,
                IsBirtReport = x.ISBIRTREPORT,
                IsHideFormulasInExcel = x.HIDEFORMULASINEXCEL,
                IsInteractive = x.INTERACTIVEDATA != null,
                HasReportURL = x.REPORTURL != null,
                Customizable = x.CUSTOMIZABLE,
                CapAnalyticsRelativeFlag = x.CAPANALYTICSRELATIVEFLAG,
                EnableCSVFlag = x.ENABLECSVFLAG,
                EnableTXTFlag = x.ENABLETXTFLAG,
                SymphonyReportId = x.SYMPHONYREPORTID,
            });

            var reports = new List<Report>();
            var reportTranslator = new ReportEnumTranslator();
            var awardTranslator = new AwardEnumTranslator();
            foreach (var entity in entities)
            {
                var report = new Report();
                if (entity.CompanyId.ToInt() != 0)
                {
                    report.CompanyId = entity.CompanyId.ToInt();
                    report.CompanySpecific = true;
                }
                else
                {
                    report.CompanySpecific = false;
                }
                report.ReportCode = entity.ReportCode;
                report.Category = entity.ParentCategory.ToList().FirstOrDefault();
                report.SubCategory = entity.SubCategory.ToList().FirstOrDefault();
                report.Title = entity.Title;
                report.Description = entity.Description;
                report.Name = entity.Name;
                report.CsvFileName = entity.CsvFileName;
                report.StoredProcedureName = entity.StoredProc ?? "";
                report.TempTable = entity.TempTable ?? "";
                report.ReportSource = reportTranslator.TranslateReportSource(entity.ReportSourceId.ToInt());
                report.IsFavorite = entity.Favorite > 0;
                report.StandardReport = entity.StandardReport == "Y";
                report.IsBirtReport = entity.IsBirtReport == "Y";
                report.IsCustomBirt = entity.IsCustomBirt == "Y";
                report.IsHideFormulasInExcel = entity.IsHideFormulasInExcel == "Y";
                report.IsInteractive = entity.IsInteractive;
                report.IsReportBatchable = isReportBatchable && !(entity.EnableCSVFlag == "N" && entity.EnableTXTFlag == "N");
                report.IsCustomizable = string.IsNullOrEmpty(entity.Customizable) ? !(((entity.IsCustomBirt == "Y") && !entity.IsInteractive) || entity.HasReportURL || (entity.EnableCSVFlag == "N" && entity.EnableTXTFlag == "N")) : entity.Customizable == "Y";
                report.ReportOrigin = (entity.IsInteractive ? "Custom" : entity.IsCustomBirt == "Y" ? "Interactive" : (!isReportBatchable && entity.ReportCode.Contains("USER")) ? "Report Builder" : "Standard");
                report.CategoryId = (int?)entity.CategoryId;
                report.SubCategoryId = (int?)entity.SubCategoryId;
                report.CapAnalyticsRelativeFlag = entity.CapAnalyticsRelativeFlag.ToUpper() == "Y";
                report.SymphonyReportId = entity.SymphonyReportId;

                if (!string.IsNullOrEmpty(entity.AwardTypes))
                {
                    string[] awards = entity.AwardTypes.Split(',');
                    foreach (var award in awards)
                    {
                        try
                        {
                            var translatedAwardType = awardTranslator.TranslateAwardType(award);
                            if (!report.AwardTypes.Contains(translatedAwardType))
                            {
                                report.AwardTypes.Add(translatedAwardType);
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Debug(ex, "Award type not supported: {AwardType}", award);
                        }

                    }
                }
                if (!string.IsNullOrEmpty(entity.ComputeFvExpFlag))
                {
                    if (entity.ComputeFvExpFlag == "F") report.RequiresFairValueCaching = true;
                    if (entity.ComputeFvExpFlag == "FE")
                        report.RequiresExpenseCaching = true; // this covers the "F" case too
                }

                foreach (var item in entity.Audiences.ToList())
                {
                    var audience = new ReportAudience
                    {
                        Id = item.LOOKUPID.ToInt(),
                        Audience = item.BS__LOOKUP_VALUE.VALUE
                    };
                    report.Audiences.Add(audience);
                }


                foreach (var item in entity.Frequency.ToList())
                {
                    var freq = new ReportFrequency
                    {
                        Id = item.LOOKUPID.ToInt(),
                        Frequency = item.BS__LOOKUP_VALUE.VALUE
                    };
                    report.Frequencies.Add(freq);
                }

                reports.Add(report);
            }

            // add form report
            //if (string.IsNullOrEmpty(reportCode) && (roleId == 22 || roleId == 23))
            //if (string.IsNullOrEmpty(reportCode) && roleId == 22)
            //{
            //    var report = new Report()
            //    {
            //        Category = "Activity",
            //        SubCategory = "Tax Reporting",
            //        ReportCode = "FORM3921",
            //        Title = "Employee Form 3921",
            //        Name = "Employee Form 3921"
            //    };
            //    reports.Add(report);
            //}
            //if (string.IsNullOrEmpty(reportCode) && (roleId == 23))
            //{
            //    var report = new Report()
            //    {
            //        Category = "Activity",
            //        SubCategory = "Tax Reporting",
            //        ReportCode = "FORM3922",
            //        Title = "Employee Form 3922",
            //        Name = "Employee Form 3922"
            //    };
            //    reports.Add(report);
            //}

            return reports.OrderBy(x => x.Name).ToList();
        }


        [Transaction]
        public List<ReportCriteria> GetReportCriteria(int companyId, string reportCode)
        {
            var allCriteria = QueryCriteria(companyId, reportCode);
            return allCriteria;
        }

        [Transaction]
        public ReportCriteria GetReportCriteriaByName(int companyId, string criteriaName)
        {
            var criteria = QueryCriteria(companyId, criteriaName: criteriaName).FirstOrDefault();
            return criteria;
        }

        [Trace]
        private List<ReportCriteria> QueryCriteria(int companyId, string reportCode = null, string criteriaName = null)
        {
            var predicate = PredicateBuilder.True<EMS_REPORT_SELECTION_SETTINGS>();
            predicate = predicate.And(x => x.COMPANYID == companyId && x.REPORTCODE != null);
            if (!string.IsNullOrEmpty(criteriaName))
                predicate = predicate.And(x => x.SELECTIONSETTINGSNAME == criteriaName);

            var entities = context.EMS_REPORT_SELECTION_SETTINGS.AsExpandable().Where(predicate).Select(x => new
            {
                CriteriaName = x.SELECTIONSETTINGSNAME,
                //SettingsXML = x.SETTINGSXML
                SelectionsJson = x.SELECTIONSJSON
            });

            var criterias = new List<ReportCriteria>();
            foreach (var entity in entities)
            {
                var newCriteria = new ReportCriteria
                {
                    Name = entity.CriteriaName,
                    // this assignment can change depending on brads decision to make the criterias backwards-compatible
                    CriteriaFilterGraph = entity.SelectionsJson.FromJson<ReportFilterGraph>(),
                };
                criterias.Add(newCriteria);
            }

            return criterias;
        }

        [Transaction]
        public ISaveResult SaveReportCriteria(int companyId, string reportCode, string criteriaName,
            ReportFilterGraph filterGraph, bool useCamelcase = false)
        {
            var result = new SaveResult();

            var entity =
                context.EMS_REPORT_SELECTION_SETTINGS.FirstOrDefault(
                    x =>
                        x.COMPANYID == companyId && x.REPORTCODE == reportCode &&
                        x.SELECTIONSETTINGSNAME.ToLower() == criteriaName.ToLower());
            if (entity == null)
            {
                //entity =
                //    context.EMS_REPORT_SELECTION_SETTINGS.FirstOrDefault(x => x.COMPANYID == companyId && x.SETTINGSXML.ToUpper().Contains(reportCode.ToUpper()));
                entity =
                    context.EMS_REPORT_SELECTION_SETTINGS.FirstOrDefault(
                        x => x.COMPANYID == companyId && x.SELECTIONSETTINGSNAME == criteriaName);
                if (entity == null)
                {
                    entity = new EMS_REPORT_SELECTION_SETTINGS
                    {
                        SELECTIONSETTINGSNAME = criteriaName.ToLower(),
                        COMPANYID = companyId
                    };
                    context.EMS_REPORT_SELECTION_SETTINGS.Add(entity);
                }
            }

            entity.REPORTCODE = reportCode;
            // this assignment can change depending on brads decision to make the criterias backwards-compatible
            filterGraph.Filters = filterGraph.Filters.FindAll(x => x.ReportFilterItems.Count > 0);
            entity.SELECTIONSJSON = useCamelcase ? filterGraph.ToCamelCaseJsonString() : filterGraph.ToJsonString();

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure saving report criteria");
            }
            return result;
        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="sessionId"></param>
        ///// <param name="roleId"></param>
        ///// <param name="userId"></param>
        ///// <param name="companyId"></param>
        ///// <param name="reportType"></param>
        ///// <param name="filterGraph"></param>
        ///// <returns></returns>
        //public ISaveResult RunReport(string sessionId, int roleId, int userId, int companyId, ReportType reportType, ReportFilterGraph filterGraph)
        //{
        //    // 1. create report with current information

        //    var result = new ReportResult();
        //    var reportFormat = reportType == ReportType.Standard ?
        //        filterGraph.Filters.FirstOrDefault(x => x.FilterCode == "ReportType")?.ReportFilterItems.First().Id ??
        //        "html"
        //        : "html";

        //    // if !empty, return now, it is a VB report.
        //    if (_vbReports.Contains(filterGraph.ReportCode.ToUpper()))
        //    {
        //        result.Messages.Add("VB Code");
        //        return result;
        //    }

        //    result.Report = new Report(roleId, userId, filterGraph.ReportCode, companyId,
        //                                filterGraph.IsSummary,
        //                                reportType, filterGraph.IsCustomBirt, filterGraph.IsBirtReport, reportFormat);
        //    result.Report.CompanyName = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.COMPANYNAME ?? "";

        //    result.ReportSupport = new ReportSupport("N")
        //    {
        //        PrmAcctStandard = "Y",
        //        PrmTwoClass = "Y",
        //        BlnSummaryOnly = result.Report.IsSummary,
        //        StrReportCode = result.Report.ReportCode
        //    };

        //    result.BuildReportResultWithFilterGraph(filterGraph, companyId);

        //    if (reportType == ReportType.HandsFree)
        //        return result;

        //    using (var ctx = context.Database.Connection)
        //    {
        //        ctx.Open();

        //        #region SAVING INTO EMS_REPORT_XML_PARAMS

        //        CreateNewEvent(
        //        sessionId,
        //        reportType == ReportType.Standard ? "E_View in browser button click" : "A_View in browser button click",  // standard or interactive
        //        filterGraph.ReportCode,
        //        userId,
        //        result.Conditions);

        //        // check if isPortal (ParticipantPortal?)
        //        SaveReportParameters(result.ReportParameters, sessionId, result.Report.ReportCode, result.Report);

        //        CreateNewEvent(
        //            sessionId,
        //            reportType == ReportType.Standard ? "E_report filters saved" : "A_report filters saved", // standard or interactive
        //            result.Report.ReportCode,
        //            userId);
        //        #endregion

        //        if (reportType == ReportType.Interactive)
        //        {
        //            SaveFilterStringForReportHeader(sessionId, result.Report.ReportCode, result.SelectedParameters);
        //            result.InteractiveData = new InteractiveData();
        //            result.InteractiveData.ActuateInitializeUrl = System.Configuration.ConfigurationManager.AppSettings["ActuateInitializeURL"];
        //            result.InteractiveData.ActuateJsApiUrl = System.Configuration.ConfigurationManager.AppSettings["ActuateJSApiURL"];
        //            result.InteractiveData.DataSource = System.Configuration.ConfigurationManager.AppSettings["DefaultSchema"];
        //            result.InteractiveData.EncryptedSession = GetCrypt(sessionId);
        //            result.InteractiveData.IsStandard = !result.Report.IsCustomBirt;

        //            return result;
        //        }

        //        // LoadReportParameters Report_Page.aspx.vb    ln.259
        //        #region LoadReportParameters 
        //        var emsReport = context.EMS_REPORTS.Where(x => x.REPORTCODE == result.Report.ReportCode).Select(x => new
        //        {
        //            ReportName = x.REPORTNAME,
        //            ReportTitle = x.REPORTTITLE,
        //            ReportDescription = x.REPORTDESCRIPTION,
        //            ReportCode = x.REPORTCODE,
        //            StoredProcName = x.STOREDPROCNAME,
        //            SuppressAutoPageBreak = x.SUPPRESSAUTOMATICPAGEBREAKS == "Y",
        //            PrintLayout = x.PRINTLAYOUT ?? "L",
        //        }).FirstOrDefault();

        //        result.Report.Name = emsReport.ReportName;
        //        result.Report.Title = emsReport.ReportTitle;
        //        result.Report.Description = emsReport.ReportDescription;
        //        result.Report.ReportType = reportType == ReportType.Standard ? "standard" : "interactive";
        //        result.Report.StoredProcedureName = emsReport.StoredProcName;
        //        result.Report.CsvFileName = $"{emsReport.ReportCode.Trim().ToLower().ToTitleCase()}.csv";
        //        result.Report.TxtFileName = $"{emsReport.ReportCode.Trim().ToLower().ToTitleCase()}.txt";
        //        result.Report.SuppressAutomaticPageBreaks = emsReport.SuppressAutoPageBreak;
        //        result.Report.ReportParametersOnCsv = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.REPORTPARAMETERSONCSV ?? "None";
        //        result.Report.IncludeColumnTitles = true;
        //        result.Report.RequiresExclusion = false;

        //        var dateParam = GetDateParameter();
        //        if (dateParam.Equals("E"))
        //            result.Report.Title += " - By Entry Date";

        //        // PageVars("NoActivityAwds")   < --- where is it set? where does it come from? Report_Page.aspx.vb  ln.1008
        //        //if (!String.IsNullOrEmpty("NoActivityAwds")) 
        //        //    result.Report.Title += " (Compressed)";

        //        var reportSql = string.Join("", context.EMS_REPORT_SQL.Where(x => x.REPORTCODE == result.Report.ReportCode)
        //                                    .OrderBy(x => x.SEQUENCENBR)
        //                                    .Select(x => x.SQLSEGMENT).ToArray());
        //        #endregion

        //        // Load Column Information  Report_Page.aspx.vb    ln.260
        //        #region LoadColumnInformation

        //        result.ColumnInformation =
        //            context.EMS_REPORT_COLUMNS.Where(
        //                x =>
        //                    x.REPORTCODE == result.Report.ReportCode && x.SHOWONREPORT == "Y" ||
        //                    String.IsNullOrEmpty(x.SHOWONREPORT)).Select(x => new ReportColumnInformation()
        //                    {
        //                        SqlColumnName = x.SQLCOLUMNNAME,
        //                        ColumnHeading = x.COLUMNHEADING,
        //                        ColumnAlignmentCode = x.COLUMNALIGNMENTCODE,
        //                        SubTotalFlag = x.SUBTOTALFLAG,
        //                        ColumnTypeCode = x.COLUMNTYPECODE,
        //                        DisplayInHeader = x.DISPLAYINHEADER == "Y",
        //                        ControlBreakLevel = x.CONTROLBREAKLEVEL ?? 0,
        //                        PageBreak = x.PAGEBREAK,
        //                        ColumnOrder = x.COLUMNORDER,
        //                        LinkUrl = x.LINKURL ?? "",
        //                        LinkUrlParam = x.LINKURLPARAM ?? "",
        //                        LinkUrlXmlParam = x.LINKURLXMLPARAM ?? "",
        //                        DontPrintRepeatingValues = x.DONTPRINTREPEATINGVALUES == "Y",
        //                        AutoAdjustDecimalPlaces = x.AUTOADJUSTDECIMALPLACES,
        //                        DontPrintRepeatingValuesKey = x.DONTPRINTREPEATINGVALUESKEY,
        //                        PageBreakBeforeValue = x.PAGEBREAK,
        //                        SortOrder = x.SORTORDER ?? "",
        //                        ShowOnReport = x.SHOWONREPORT == "Y"
        //                    }).OrderBy(x => x.ColumnOrder).ToList();

        //        var sqlColumn =
        //            context.EMS_REPORT_COLUMNS.Where(x => x.REPORTCODE == result.Report.ReportCode && x.SORTORDER != null)
        //                .OrderBy(x => x.SORTORDER).ToList();

        //        if (sqlColumn.Count > 0)
        //        {
        //            result.Report.ReportOrderBy += " order by ";
        //            var orderByList = sqlColumn.Select(column => column.SQLCOLUMNNAME + (column.SORTORDER == "D" ? " desc" : " asc")).ToList();
        //            result.Report.ReportOrderBy += string.Join(", ", orderByList);
        //        }

        //        #endregion

        //        // Load Exclusions Columns Report_Page.aspx.vb ln.970
        //        #region LoadExclusionColumns
        //        var excludedColumnList = new List<string>();
        //        var requiresExclusion = context.EMS_REPORT_GROUP_VISIBILITY
        //                                        .Where(x => x.GROUPID == 1 && x.REPORTCODE == result.Report.ReportCode)
        //                                        .Select(x => x.ISVISIBLEDEFAULT).FirstOrDefault() == "Y";

        //        // CHECK IF EMPNAMEVISIBLE (OVERRIDEN IN XML PARAMS) Report_Page.aspx.vb lns.1067-1073 where does PageVars("EmpNameVisible") come from?

        //        if (!requiresExclusion)
        //        {
        //            var parentRoles =
        //                context.BS__EMS_ROLES.Where(x => x.ROLEID == roleId).Select(x => x.PARENTROLEID ?? -1).ToList();
        //            requiresExclusion = context.EMS_REPORT_ROLE_VISIBILITY
        //                                        .Where(x => x.GROUPID == 1 && x.COMPANYID == result.Report.CompanyId)
        //                                        .Where(x => x.ROLEID == roleId || parentRoles.Contains(x.ROLEID))
        //                                        .Select(x => x.ISVISIBLE).FirstOrDefault() == "Y";
        //        }

        //        if (requiresExclusion)
        //        {
        //            var columnString =
        //                context.EMS_REPORT_COLUMN_GROUPS.Where(x => x.GROUPID == 1).Select(x => x.COLUMNLIST).FirstOrDefault();
        //            if (!String.IsNullOrEmpty(columnString))
        //                excludedColumnList = columnString.Split(',').ToList();
        //        }
        //        result.Report.RequiresExclusion = requiresExclusion;
        //        result.Report.ExcludedColumns = excludedColumnList;
        //        #endregion

        //        //reportSupport.CreateClosePrint(EMSReportTable, Response);
        //        var reportErrors = "";
        //        if (reportFormat.Equals("csv") || reportFormat.Equals("txt"))
        //            result.StringData = GetStringData(emsReport.StoredProcName, companyId, result, reportSql, reportFormat);
        //        else
        //            result.ReportData = GetReportData(emsReport.StoredProcName, companyId, result, reportSql, out reportErrors);
        //        CreateNewEvent(sessionId, "E_Report Data Retrieved", result.Report.ReportCode, userId);

        //        context.Database.ExecuteSqlCommand("BEGIN pkg_ems_report_parameter.trunc_report_params; END;", new object[] { });

        //        ctx.Close();
        //    }

        //    context.Dispose();
        //    return result;

        //}

        /// <summary>
        /// /
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="formReportFilter"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult RunFormReport(int sessionId, int roleId, int userId, int companyId,
            FormReportFilter formReportFilter)
        {
            var result = new ReportResult();

            // set date range if not given
            if (!formReportFilter.ExerciseFromDate.HasValue)
            {
                formReportFilter.ExerciseFromDate = new DateTime(1900, 1, 1);
            }

            if (!formReportFilter.ExerciseToDate.HasValue)
            {
                formReportFilter.ExerciseToDate = DateTime.Today;
            }

            result.FormReport = new FormReport()
            {
                CurrencySymbol = GetCurrencySymbol(companyId),
                ExerciseFromDate = formReportFilter.ExerciseFromDate.Value,
                ExerciseToDate = formReportFilter.ExerciseToDate.Value
            };

            if (formReportFilter.ExerciseFromDate > formReportFilter.ExerciseToDate)
            {
                return result;
            }

            var endYear = formReportFilter.ExerciseToDate.Value.Year;
            if (endYear >= 2100)
            {
                endYear = DateTime.Today.Year;
            }

            using (var ctx = context.Database.Connection as OracleConnection)
            {
                ctx.Open();

                #region SAVING INTO EMS_REPORT_XML_PARAMS

                context.Database.Truncate("EMS_REPORT_XML_PARAMS");

                foreach (var country in formReportFilter.Countries)
                {
                    InsertXmlParams("country", null, country);
                }

                foreach (var equityHolderId in formReportFilter.EquityHolderIds)
                {
                    InsertXmlParams("grantee", equityHolderId, "");
                }

                var filterSQL =
                    @"begin sp_ems_filter_rpt_eqh(in_companyid => :in_companyid, in_asofdate => :in_asofdate);end;";
                var filterParams = new[]
                {
                    new OracleParameter("in_companyid", OracleDbType.Int32).Value = companyId,
                    new OracleParameter("in_asofdate", OracleDbType.Date).Value = DateTime.Today,
                };
                context.Database.ExecuteSqlCommand(filterSQL, filterParams);

                var selectIdSQL = @"select e.equityholderid from ems_equityholder e, ems_temp_equityholderid t 
                        where e.companyid = :companyid and e.equityholderid = t.equityholderid
                        order by F_EMS_EQUITYHOLDER_NAME(e.equityholderid, 'H'), e.equityholdercode";
                var selectIdParams = new[]
                {
                    new OracleParameter(":companyid", OracleDbType.Int32).Value = companyId
                };
                var equityHolderIds = context.Database.SqlQuery<int>(selectIdSQL, selectIdParams).ToList();
                var isISOForm = formReportFilter.FormId == 1 || formReportFilter.FormId == 2 ||
                                formReportFilter.FormId == 3;
                var isESPPForm = formReportFilter.FormId == 5 || formReportFilter.FormId == 6 ||
                formReportFilter.FormId == 7;
                result.FormReport.IsSOA = isISOForm;
                result.FormReport.IsESPP = isESPPForm;
                var footerSection = "";
                if (isISOForm)
                {
                    footerSection = context.EMS_EMPLOYEE_FORMS.Where(x => x.EMPLOYEEFORMID == 4).Select(x => x.EMPLOYEEFORM).FirstOrDefault();
                }
                if (isESPPForm)
                {
                    footerSection = context.EMS_EMPLOYEE_FORMS.Where(x => x.EMPLOYEEFORMID == 8).Select(x => x.EMPLOYEEFORM).FirstOrDefault();
                }

                foreach (var equityHolderId in equityHolderIds)
                {
                    List<FormReportData> formReportDataList = new List<FormReportData>();
                    if (isISOForm)
                    {
                        formReportDataList = GetISOExercisesQuery(equityHolderId, formReportFilter.ExerciseFromDate.Value,
                            formReportFilter.ExerciseToDate.Value);
                    }
                    if (isESPPForm)
                    {
                        formReportDataList = GetESPPPurchasesQuery(equityHolderId, formReportFilter.ExerciseFromDate.Value,
                            formReportFilter.ExerciseToDate.Value);
                    }

                    if (formReportDataList.Count > 0)
                    {
                        var formReportGraph = new FormReportGraph();
                        formReportGraph.FormReportDataList = formReportDataList;
                        var employeeForm =
                            context.EMS_EMPLOYEE_FORMS.Where(x => x.EMPLOYEEFORMID == formReportFilter.FormId).Select(x => x.EMPLOYEEFORM).FirstOrDefault();
                        GenerateGrantMergeTable(equityHolderId, endYear);
                        var documentMergeInfo = _communicationRepository.GetDocumentMergeInfo(2);
                        var documentMergeFields = _communicationRepository.GetDocumentMergeFields(2);

                        var dt = new DataTable();

                        using (var cmd = new OracleCommand(documentMergeInfo.MergeSQL, ctx))
                        {
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.HasRows)
                                {
                                    dt.Load(reader);
                                }
                                reader.Close();
                            }

                            var MergeDoc = employeeForm;
                            foreach (DataRow row in dt.Rows)
                            {
                                var key = row.ItemArray[0].ToString().ToLower();
                                if (documentMergeFields.ContainsKey(key))
                                {
                                    var searchTag = documentMergeInfo.BeginMarker + documentMergeFields[key] + documentMergeInfo.EndMarker;
                                    MergeDoc = MergeDoc.Replace(searchTag, row.ItemArray[1].ToString());
                                }
                            }

                            formReportGraph.HeaderSection = MergeDoc;
                        }

                        formReportGraph.FooterSection = footerSection;
                        result.FormReport.FormReportGraphs.Add(formReportGraph);
                    }
                }

                #endregion
            }
            context.Dispose();
            return result;
        }


        //Method Commented By Shravan 22-Oct-18- Replaced with below new method
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="sessionId"></param>
        ///// <param name="roleId"></param>
        ///// <param name="userId"></param>
        ///// <param name="companyId"></param>
        ///// <param name="reportType"></param>
        ///// <param name="filterGraph"></param>
        ///// <returns></returns>
        //public ISaveResult RunStandardReport(string sessionId, int roleId, int userId, int companyId,
        //    ReportType reportType, ReportFilterGraph filterGraph, string reportResponseFormat)
        //{
        //    var result = new ReportResult
        //    {
        //        Report = new Report(roleId, userId, filterGraph.ReportCode, companyId, filterGraph.IsSummary,
        //                            reportType, filterGraph.IsCustomBirt, filterGraph.IsBirtReport, reportResponseFormat)
        //        {
        //            CompanyName =
        //                context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.COMPANYNAME ?? "",
        //            CurrencySymbol = GetCurrencySymbol(companyId)
        //        },
        //        ReportSupport = new ReportSupport("N")
        //        {
        //            PrmAcctStandard = "Y",
        //            PrmTwoClass = "Y",
        //            BlnSummaryOnly = filterGraph.IsSummary,
        //            StrReportCode = filterGraph.ReportCode
        //        }
        //    };

        //    result.BuildReportResultWithFilterGraph(filterGraph, companyId, validFilters: validFilters);

        //    // if !empty, return now, it is a VB report.
        //    if (_vbReports.Contains(filterGraph.ReportCode.ToUpper()))
        //    {
        //        var vbReportResult = RunVBReport(result, sessionId, userId, companyId, reportResponseFormat);

        //        return vbReportResult;

        //    }

        //    using (var ctx = context.Database.Connection)
        //    {
        //        ctx.Open();

        //        #region SAVING INTO EMS_REPORT_XML_PARAMS

        //        CreateNewEvent(sessionId, "E_View in browser button click", filterGraph.ReportCode, userId,
        //            result.Conditions);

        //        SaveReportParameters(result.ReportParameters, sessionId, result.Report.ReportCode, result.Report);

        //        CreateNewEvent(sessionId, "E_report filters saved", result.Report.ReportCode, userId);

        //        #endregion

        //        // LoadReportParameters Report_Page.aspx.vb    ln.259

        //        #region LoadReportParameters 

        //        var emsReport = context.EMS_REPORTS.First(x => x.REPORTCODE == result.Report.ReportCode);

        //        if (emsReport == null)
        //        {
        //            result.Errors.Add("Report not found!");
        //            return result;
        //        }

        //        result.Report.Name = emsReport.REPORTNAME;
        //        result.Report.Title = emsReport.REPORTTITLE;
        //        result.Report.Description = emsReport.REPORTDESCRIPTION;
        //        result.Report.ReportType = "standard";
        //        result.Report.StoredProcedureName = emsReport.STOREDPROCNAME;
        //        result.Report.CsvFileName = $"{emsReport.REPORTCODE.Trim().ToLower().ToReportCodeCase()}.csv";
        //        result.Report.TxtFileName = $"{emsReport.REPORTCODE.Trim().ToLower().ToReportCodeCase()}.txt";
        //        result.Report.SuppressAutomaticPageBreaks = emsReport.SUPPRESSAUTOMATICPAGEBREAKS == "Y";
        //        result.Report.ReportParametersOnCsv =
        //            context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.REPORTPARAMETERSONCSV ??
        //            "None";
        //        result.Report.PrintLayout = emsReport.PRINTLAYOUT ?? "L";
        //        result.Report.IncludeColumnTitles = true;
        //        result.Report.RequiresExclusion = false;

        //        var dateParam = GetDateParameter();
        //        if (dateParam.Equals("E"))
        //            result.Report.Title += " - By Entry Date";

        //        if (result.ReportSupport.PrmNoActivityAwards == "Y")
        //        {
        //            result.Report.Title += " (Compressed)";
        //        }
        //        // PageVars("NoActivityAwds")   < --- where is it set? where does it come from? Report_Page.aspx.vb  ln.1008
        //        //if (!String.IsNullOrEmpty("NoActivityAwds")) 
        //        //    result.Report.Title += " (Compressed)";

        //        var reportSql = string.Join("",
        //            context.EMS_REPORT_SQL.Where(x => x.REPORTCODE == result.Report.ReportCode)
        //                                    .OrderBy(x => x.SEQUENCENBR)
        //                                    .Select(x => x.SQLSEGMENT).ToArray());

        //        #endregion

        //        // Load Column Information  Report_Page.aspx.vb    ln.260

        //        #region LoadColumnInformation

        //        result.ColumnInformation =
        //            context.EMS_REPORT_COLUMNS.Where(
        //                x =>
        //                    x.REPORTCODE == result.Report.ReportCode && x.SHOWONREPORT == "Y").Select(x => new ReportColumnInformation()
        //                    {
        //                        AutoAdjustDecimalPlaces = x.AUTOADJUSTDECIMALPLACES,
        //                        ColumnHeading = x.COLUMNHEADING,
        //                        ColumnAlignmentCode = x.COLUMNALIGNMENTCODE,
        //                        ColumnTypeCode = x.COLUMNTYPECODE,
        //                        ColumnOrder = x.COLUMNORDER,
        //                        ControlBreakLevel = x.CONTROLBREAKLEVEL ?? 0,
        //                        DisplayInHeader = x.DISPLAYINHEADER == "Y",
        //                        DontPrintRepeatingValuesKey = x.DONTPRINTREPEATINGVALUESKEY,
        //                        DontPrintRepeatingValues = x.DONTPRINTREPEATINGVALUES == "Y",
        //                        LinkUrl = x.LINKURL != null && x.LINKURL.IndexOf("=") > -1 ? x.LINKURL.Substring(x.LINKURL.IndexOf("=") + 1, x.LINKURL.Length) : "",
        //                        LinkUrlParam = x.LINKURLPARAM ?? "",
        //                        LinkUrlXmlParam = x.LINKURLXMLPARAM ?? "",
        //                        PageBreakBeforeValue = x.PAGEBREAKBEFOREVALUE,
        //                        PageBreak = x.PAGEBREAK,
        //                        ShowOnReport = x.SHOWONREPORT == "Y",
        //                        SortOrder = x.SORTORDER ?? "",
        //                        SqlColumnName = x.SQLCOLUMNNAME,
        //                        SubTotalFlag = x.SUBTOTALFLAG
        //                    }).OrderBy(x => x.ColumnOrder).ToList();

        //        var sqlColumn =
        //            context.EMS_REPORT_COLUMNS.Where(
        //                x => x.REPORTCODE == result.Report.ReportCode && x.SORTORDER != null)
        //                .OrderBy(x => x.SORTORDER).ToList();

        //        if (sqlColumn.Count > 0)
        //        {
        //            result.Report.ReportOrderBy += " order by ";
        //            var orderByList =
        //                sqlColumn.Select(column => column.SQLCOLUMNNAME + (column.SORTORDER == "D" ? " desc" : " asc"))
        //                    .ToList();
        //            result.Report.ReportOrderBy += string.Join(", ", orderByList);
        //        }

        //        #endregion

        //        // Load Exclusions Columns Report_Page.aspx.vb ln.1051

        //        #region LoadExclusionColumns

        //        var excludedColumnList = new List<string>();
        //        var requiresExclusion = false;

        //        var groupVisibility = context.EMS_REPORT_GROUP_VISIBILITY
        //                                        .Where(x => x.GROUPID == 1 && x.REPORTCODE == result.Report.ReportCode)
        //                                        .Select(x => x.ISVISIBLEDEFAULT).FirstOrDefault();

        //        if (!string.IsNullOrEmpty(groupVisibility) && groupVisibility.Equals("N")) requiresExclusion = true;


        //        // CHECK IF EMPNAMEVISIBLE (OVERRIDEN IN XML PARAMS) Report_Page.aspx.vb lns.1067-1073 where does PageVars("EmpNameVisible") come from?
        //        if (!requiresExclusion)
        //        {
        //            var parentRoles =
        //                context.BS__EMS_ROLES.Where(x => x.ROLEID == roleId).Select(x => x.PARENTROLEID ?? -1).ToList();

        //            var roleVisibility = context.EMS_REPORT_ROLE_VISIBILITY
        //                                        .Where(x => x.GROUPID == 1 && x.COMPANYID == result.Report.CompanyId)
        //                                        .Where(x => x.ROLEID == roleId || parentRoles.Contains(x.ROLEID))
        //                                        .Select(x => x.ISVISIBLE).FirstOrDefault();

        //            if (!string.IsNullOrEmpty(roleVisibility) && roleVisibility.Equals("N")) requiresExclusion = true;
        //        }

        //        if (requiresExclusion)
        //        {
        //            var columnString =
        //                context.EMS_REPORT_COLUMN_GROUPS.Where(x => x.GROUPID == 1)
        //                    .Select(x => x.COLUMNLIST.Trim().ToLower())
        //                    .FirstOrDefault();
        //            if (!string.IsNullOrEmpty(columnString))
        //                excludedColumnList =
        //                    columnString.Split(new[] { ",", " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
        //        }
        //        result.Report.RequiresExclusion = requiresExclusion;
        //        result.Report.ExcludedColumns = excludedColumnList;

        //        #endregion

        //        var reportErrors = "";
        //        if (reportResponseFormat.Equals("csv") || reportResponseFormat.Equals("txt"))
        //            result.StringData = GetStringData(emsReport.STOREDPROCNAME, companyId, result, reportSql,
        //                reportResponseFormat);
        //        else
        //            result.ReportData = GetReportData(emsReport.STOREDPROCNAME, companyId, result, reportSql,
        //                out reportErrors);

        //        if (!string.IsNullOrEmpty(reportErrors))
        //        {
        //            var arr = reportErrors.Split('|');
        //            //arr.ForEach(x => result.Warnings.Add(x));
        //            foreach (var s in arr)
        //            {
        //                if (!result.Warnings.Contains(s)) result.Warnings.Add(s);
        //            }

        //        }

        //        CreateNewEvent(sessionId, "E_Report Data Retrieved", result.Report.ReportCode, userId);
        //        context.Database.ExecuteSqlCommand("BEGIN pkg_ems_report_parameter.trunc_report_params; END;");

        //        ctx.Close();
        //    }
        //    context.Dispose();

        //    return result;
        //}


        //Method added by Shravan 22-Oct-18 
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="reportType"></param>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult RunStandardReport(string sessionId, int roleId, int userId, int companyId,
            ReportType reportType, ReportFilterGraph filterGraph, string reportResponseFormat)
        {
            // folder for temporary run standard reports
            var reportTypeFolder = "\\_RunStandardTemp";

            var result = new ReportResult
            {
                Report = new Report(roleId, userId, filterGraph.ReportCode, companyId, filterGraph.IsSummary,
                                     reportType, filterGraph.IsCustomBirt, filterGraph.IsBirtReport, "html")
                {
                    CompanyName =
                         context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.COMPANYNAME ?? ""
                },
                ReportSupport = new ReportSupport("N")
                {
                    PrmAcctStandard = "Y",
                    PrmTwoClass = "Y",
                    BlnSummaryOnly = filterGraph.IsSummary,
                    StrReportCode = filterGraph.ReportCode
                }
            };
            result.Report.DeployContext = DeploymentContext.EASI;

            var filterReportType = filterGraph.Filters.FirstOrDefault(x => x.FilterCode == "ReportType");

            bool showParametersOnReports = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)
                ?.SHOWPARAMETERSONREPORTS == "Y";

            if (filterReportType != null)
            {
                result.Report.IsHtml = filterReportType.ReportFilterItems.Any(t => t.Id == "html");
                result.Report.IsCsv = filterReportType.ReportFilterItems.Any(t => t.Id == "csv");
                result.Report.IsCcsv = filterReportType.ReportFilterItems.Any(t => t.Id == "ccsv");
                result.Report.IsXlsx = filterReportType.ReportFilterItems.Any(t => t.Id == "xlsx");
                result.Report.IsXXlsx = filterReportType.ReportFilterItems.Any(t => t.Id == "xxlsx");
                result.Report.IsTsv = filterReportType.ReportFilterItems.Any(t => t.Id == "txt");
                result.Report.IsPdf = filterReportType.ReportFilterItems.Any(t => t.Id == "pdf");
                result.Report.IsCsvZip = filterReportType.ReportFilterItems.Any(t => t.Id == "csv") && showParametersOnReports;
                result.Report.IsCcsvZip = filterReportType.ReportFilterItems.Any(t => t.Id == "ccsv") && showParametersOnReports;
                result.Report.IsTsvZip = filterReportType.ReportFilterItems.Any(t => t.Id == "txt") && showParametersOnReports;
            }

            result.Report.ProcessingOrder = 1;

            result.Report.PdfFileName = $"{result.Report.ReportCode}.pdf";
            result.Report.CsvFileName = $"{result.Report.ReportCode}.csv";
            result.Report.CcsvFileName = $"{result.Report.ReportCode}Custom.csv";

            result.Report.HtmlFileName = $"{result.Report.ReportCode}.html";
            result.Report.XlsxFileName = $"{result.Report.ReportCode}.xlsx";
            result.Report.XXlsxFileName = $"{result.Report.ReportCode}Detailed.xlsx";
            result.Report.TsvFileName = $"{result.Report.ReportCode}.txt";
            result.Report.CsvZipFileName = $"{result.Report.ReportCode}_csv.zip";
            result.Report.CcsvZipFileName = $"{result.Report.ReportCode}_ccsv.zip";
            result.Report.TsvZipFileName = $"{result.Report.ReportCode}_txt.zip";
            result.Report.ExcludeReportParameters = filterGraph.ExcludeReportParameters;

            result.BuildReportResultWithFilterGraph(filterGraph, companyId, validFilters: validFilters, userName: _userRepo.GetFullUserName(userId, companyId));

            // create batch report ln 1148 ems_reports_launch_page
            var reportFolder = System.Configuration.ConfigurationManager.AppSettings["Int_Report_Folder"];
            var clientCompanyId =
                context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.CLIENTCOMPANYID;

            var batch = new BatchReport
            {
                CompanyId = companyId,
                DestinationFolder = $"{reportFolder}{clientCompanyId}{reportTypeFolder}",
                UserId = userId,
                RoleId = roleId,
                RunBatchOnce = true,
                AppendJobNumberInName = true,
                // BatchID will be appended to the filename, however the UI does not recognize the BatchID
                PrefixClientCompanyIdInName = false,
                IncludeFiscalPeriodInName = false,
                IncludeDateInName = false,
                SuppressReportParametersOnCSV = false
            };

            var saveBatchReportResult = PersistBatchReport(batch);

            if (!saveBatchReportResult.Successful)
            {
                result.Errors = saveBatchReportResult.Errors;
                return result;
            }

            SaveFilterStringForReportHeader(sessionId, result.Report.ReportCode, result.SelectedParameters);

            // create batch

            var batchEntry = new BatchReportEntry(result.Report);
            batch.Id = saveBatchReportResult.CreatedIds.First();
            batchEntry.ReportBatchId = batch.Id;
            var saveBatchReportEntryResult = CreateBatchReportEntry(batchEntry, companyId);

            if (!saveBatchReportEntryResult.Successful)
            {
                result.Errors = saveBatchReportEntryResult.Errors;
                return result;
            }
            batchEntry.Id = saveBatchReportEntryResult.CreatedIds.First();
            batch.Reports.Add(batchEntry);
            result.Report.Batch = batch;

            if (filterGraph.IsCapTableAnalytics)
            {
                var reportJsonData = _capControlsRepository.GetReportJsonData(filterGraph.ReportCode, companyId, filterGraph.Filters);
                var reportJsonDataParameter = CreateReportJsonDataParameter(reportJsonData);
                result.ReportParameters.Add(reportJsonDataParameter);
            }

            //fv.SaveFiltersForReportRun ems_reports_launch_page.aspx ln 1165
            var saveReportParamsResult = SaveBatchReportParameters(result.ReportParameters, sessionId,
                result.Report.ReportCode, batchEntry.Id, result.Report.UserId);
            if (!saveReportParamsResult.Successful)
            {
                result.Errors = saveReportParamsResult.Errors;
            }

            //submitreporthands free setup 
            var settings = new SubmitBatch();
            settings.BatchReportId = batch.Id;
            settings.DestinationFolder = batch.DestinationFolder;
            settings.NotifyOnCompletion = filterGraph.EmailOnComplete;
            settings.EmailForNotification = filterGraph.EmailAddress;
            var monthQuarterFiler =
                filterGraph.Filters.FirstOrDefault(x => x.FilterCode == "MonthQuarter");
            if (monthQuarterFiler != null)
                settings.DateRangeSelected = monthQuarterFiler.ReportFilterItems[0].Id.ToCharArray()[0];
            settings.ReportDateSelection = "Custom Range";
            settings.ReportDates = new List<ReportFilterItem>()
            {
                new ReportFilterItem() {Value = result.Report.ReportFromDate},
                new ReportFilterItem() {Value = result.Report.ReportToDate}
            };

            var submitBatchResult = SubmitBatch(settings, roleId, result.Report.UserId, companyId, 1);
            if (!submitBatchResult.Successful)
            {
                result.Errors = submitBatchResult.Errors;
            }

            // temporal
            result.CreatedIds.Add(batch.Id);
            return result;

        }

        [Trace]
        private ReportParameter CreateReportJsonDataParameter(string reportJsonData)
        {
            var uuid = Guid.NewGuid().ToString();
            var entity = new EMS_REPORT_JSON_DATA() { JSON_DATA = reportJsonData, UUID = uuid };
            context.EMS_REPORT_JSON_DATA.Add(entity);

            var parameter = new ReportParameter()
            {
                ParamCode = "ReportJsonData",
                ParamValue = uuid
            };
            return parameter;
        }

        [Transaction]
        public ISaveResult RunStandardReportV1(string sessionId, int roleId, int userId, int companyId, ReportType reportType, ReportFilterGraph filterGraph, string reportResponseFormat)
        {
            var result = new ReportResult
            {
                Report = new Report(roleId, userId, filterGraph.ReportCode, companyId, filterGraph.IsSummary,
                                    reportType, filterGraph.IsCustomBirt, filterGraph.IsBirtReport, reportResponseFormat)
                {
                    CompanyName =
                        context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.COMPANYNAME ?? "",
                    CurrencySymbol = GetCurrencySymbol(companyId)
                },
                ReportSupport = new ReportSupport("N")
                {
                    PrmAcctStandard = "Y",
                    PrmTwoClass = "Y",
                    BlnSummaryOnly = filterGraph.IsSummary,
                    StrReportCode = filterGraph.ReportCode
                }
            };

            result.BuildReportResultWithFilterGraphV1(filterGraph, companyId, validFilters: validFilters);

            // if !empty, return now, it is a VB report.
            if (_vbReports.Contains(filterGraph.ReportCode.ToUpper()))
            {
                var vbReportResult = RunVBReport(result, sessionId, userId, companyId, reportResponseFormat);

                return vbReportResult;

            }

            using (var ctx = context.Database.Connection)
            {
                ctx.Open();

                #region SAVING INTO EMS_REPORT_XML_PARAMS

                CreateNewEvent(sessionId, "E_View in browser button click", filterGraph.ReportCode, userId,
                    result.Conditions);

                SaveReportParameters(result.ReportParameters, sessionId, result.Report.ReportCode, result.Report);

                CreateNewEvent(sessionId, "E_report filters saved", result.Report.ReportCode, userId);

                #endregion

                // LoadReportParameters Report_Page.aspx.vb    ln.259

                #region LoadReportParameters 

                var emsReport = context.EMS_REPORTS.First(x => x.REPORTCODE == result.Report.ReportCode);

                if (emsReport == null)
                {
                    result.Errors.Add("Report not found!");
                    return result;
                }

                result.Report.Name = emsReport.REPORTNAME;
                result.Report.Title = emsReport.REPORTTITLE;
                result.Report.Description = emsReport.REPORTDESCRIPTION;
                result.Report.ReportType = "standard";
                result.Report.StoredProcedureName = emsReport.STOREDPROCNAME;
                result.Report.CsvFileName = $"{emsReport.REPORTCODE.Trim().ToLower().ToReportCodeCase()}.csv";
                result.Report.CcsvFileName = $"{emsReport.REPORTCODE.Trim().ToLower().ToReportCodeCase()}Custom.csv";
                result.Report.TxtFileName = $"{emsReport.REPORTCODE.Trim().ToLower().ToReportCodeCase()}.txt";
                result.Report.SuppressAutomaticPageBreaks = emsReport.SUPPRESSAUTOMATICPAGEBREAKS == "Y";
                result.Report.ReportParametersOnCsv =
                    context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.REPORTPARAMETERSONCSV ??
                    "None";
                result.Report.ShowParametersOnReports =
                    context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.SHOWPARAMETERSONREPORTS == "Y";
                result.Report.PrintLayout = emsReport.PRINTLAYOUT ?? "L";
                result.Report.IncludeColumnTitles = true;
                result.Report.RequiresExclusion = false;

                var dateParam = GetDateParameter();
                if (dateParam.Equals("E"))
                    result.Report.Title += " - By Entry Date";

                if (filterGraph.Filters.FirstOrDefault(x => x.FilterCode == "NoActivityAwds")?.ReportFilterItems[0].Value == "True")
                {
                    result.Report.Title += " (Compressed)";
                }
                // PageVars("NoActivityAwds")   < --- where is it set? where does it come from? Report_Page.aspx.vb  ln.1008
                //if (!String.IsNullOrEmpty("NoActivityAwds")) 
                //    result.Report.Title += " (Compressed)";

                var reportSql = string.Join("",
                    context.EMS_REPORT_SQL.Where(x => x.REPORTCODE == result.Report.ReportCode)
                                            .OrderBy(x => x.SEQUENCENBR)
                                            .Select(x => x.SQLSEGMENT).ToArray());

                if (new[] { "ACT_RS_DTR", "ESPP003", "RS_FUTURE_VEST" }.Contains(result.Report.ReportCode))
                {
                    var displayBrokerAccountNumber = context.BS__EMS_COMPANIES.First(x => x.COMPANYID == companyId)
                        .DISPLAYBROKERACCOUNT;

                    if (!displayBrokerAccountNumber.Equals("Y"))
                    {
                        var col = "accountnumber";
                        reportSql = Regex.Replace(reportSql, $", {col},", ",", RegexOptions.IgnoreCase);
                        reportSql = Regex.Replace(reportSql, $", {col}", "", RegexOptions.IgnoreCase);
                    }
                }

                #endregion

                // Load Column Information  Report_Page.aspx.vb    ln.260

                #region LoadColumnInformation

                var company = context.BS__EMS_COMPANIES.First(x => x.COMPANYID == companyId);

                var allColumns = context.EMS_REPORT_COLUMNS.Where(
                        x =>
                            x.REPORTCODE == result.Report.ReportCode).Select(x => new ReportColumnInformation()
                            {
                                AutoAdjustDecimalPlaces = x.AUTOADJUSTDECIMALPLACES,
                                ColumnHeading = x.COLUMNHEADING,
                                ColumnAlignmentCode = x.COLUMNALIGNMENTCODE,
                                ColumnTypeCode = x.COLUMNTYPECODE,
                                ColumnOrder = x.COLUMNORDER,
                                ControlBreakLevel = x.CONTROLBREAKLEVEL ?? 0,
                                DisplayInHeader = x.DISPLAYINHEADER == "Y",
                                DontPrintRepeatingValuesKey = x.DONTPRINTREPEATINGVALUESKEY,
                                DontPrintRepeatingValues = x.DONTPRINTREPEATINGVALUES == "Y",
                                LinkUrl = x.LINKURL != null && x.LINKURL.IndexOf("=") > -1 ? x.LINKURL.Substring(x.LINKURL.IndexOf("=") + 1, x.LINKURL.Length) : "",
                                LinkUrlParam = x.LINKURLPARAM ?? "",
                                LinkUrlXmlParam = x.LINKURLXMLPARAM ?? "",
                                PageBreakBeforeValue = x.PAGEBREAKBEFOREVALUE,
                                PageBreak = x.PAGEBREAK,
                                ShowOnReport = x.SHOWONREPORT == "Y",
                                SortOrder = x.SORTORDER ?? "",
                                SqlColumnName = x.SQLCOLUMNNAME,
                                SubTotalFlag = x.SUBTOTALFLAG,
                                UseFractionalSharePrecision = x.USEFRACTIONALSHAREPRECISION,
                                FeatureId = x.FEATUREID,
                                CompanyFlag = string.IsNullOrEmpty(x.COMPANYFLAG) ? "Y" : x.COMPANYFLAG.ToUpper(),
                                CSVColumnOrder = x.CSVCOLUMNORDER
                            }).OrderBy(x => x.ColumnOrder).ToList();

                var featureId = context.EMS_FEATURE_COMPANIES.Where(x => x.COMPANYID == companyId && x.ENABLED == "Y").Select(x => x.FEATUREID).ToList();
                var countFeature = allColumns.Where(x => x.FeatureId != null || x.CompanyFlag != "Y").Count();
                allColumns = allColumns.Where(x => (x.FeatureId == null || featureId.Contains((decimal)x.FeatureId))
                              && (x.CompanyFlag == "Y" ? true : ReflectionHelper.GetPropertyValue(company, x.CompanyFlag).ToString() == "Y")).OrderBy(x => x.CSVColumnOrder).ToList();
                var enableFeature = countFeature > 0;

                result.ColumnInformation = allColumns.Where(x => x.ShowOnReport).ToList();

                if (new[] { "ACT_RS_DTR", "ESPP003", "RS_FUTURE_VEST" }.Contains(result.Report.ReportCode))
                {
                    var displayBrokerAccountNumber = context.BS__EMS_COMPANIES.First(x => x.COMPANYID == companyId)
                        .DISPLAYBROKERACCOUNT;

                    result.ColumnInformation.First(x =>
                            x.SqlColumnName.Equals("accountnumber", StringComparison.InvariantCultureIgnoreCase))
                        .ShowOnReport = displayBrokerAccountNumber == "Y";
                }

                var sqlColumn =
                    context.EMS_REPORT_COLUMNS.Where(
                        x => x.REPORTCODE == result.Report.ReportCode && x.SORTORDER != null)
                        .OrderBy(x => x.SORTORDER).ToList();

                if (sqlColumn.Count > 0)
                {
                    result.Report.ReportOrderBy += " order by ";
                    var orderByList =
                        sqlColumn.Select(column => column.SQLCOLUMNNAME + (column.SORTORDER.IndexOf("D") >= 0 ? " desc" : " asc"))
                            .ToList();
                    result.Report.ReportOrderBy += string.Join(", ", orderByList);
                }

                #endregion

                // Load Exclusions Columns Report_Page.aspx.vb ln.1051

                #region LoadExclusionColumns

                var excludedColumnList = new List<string>();
                var requiresExclusion = false;

                var groupVisibility = context.EMS_REPORT_GROUP_VISIBILITY
                                                .Where(x => x.GROUPID == 1 && x.REPORTCODE == result.Report.ReportCode)
                                                .Select(x => x.ISVISIBLEDEFAULT).FirstOrDefault();

                if (!string.IsNullOrEmpty(groupVisibility) && groupVisibility.Equals("N")) requiresExclusion = true;


                // CHECK IF EMPNAMEVISIBLE (OVERRIDEN IN XML PARAMS) Report_Page.aspx.vb lns.1067-1073 where does PageVars("EmpNameVisible") come from?
                if (!requiresExclusion)
                {
                    var parentRoles =
                        context.BS__EMS_ROLES.Where(x => x.ROLEID == roleId).Select(x => x.PARENTROLEID ?? -1).ToList();

                    var roleVisibility = context.EMS_REPORT_ROLE_VISIBILITY
                                                .Where(x => x.GROUPID == 1 && x.COMPANYID == result.Report.CompanyId)
                                                .Where(x => x.ROLEID == roleId || parentRoles.Contains(x.ROLEID))
                                                .Select(x => x.ISVISIBLE).FirstOrDefault();

                    if (!string.IsNullOrEmpty(roleVisibility) && roleVisibility.Equals("N")) requiresExclusion = true;
                }

                if (requiresExclusion)
                {
                    var columnString =
                        context.EMS_REPORT_COLUMN_GROUPS.Where(x => x.GROUPID == 1)
                            .Select(x => x.COLUMNLIST.Trim().ToLower())
                            .FirstOrDefault();
                    if (!string.IsNullOrEmpty(columnString))
                        excludedColumnList =
                            columnString.Split(new[] { ",", " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                }
                result.Report.RequiresExclusion = requiresExclusion;
                result.Report.ExcludedColumns = excludedColumnList;

                #endregion

                var reportFields = string.Join(",", allColumns.Select(x => x.SqlColumnName));

                var reportSqlAll = Regex.Replace(reportSql, @"\bselect \* from\b", $"select {reportFields} from", RegexOptions.IgnoreCase);

                var reportErrors = "";
                if (reportResponseFormat.Equals("csv") || reportResponseFormat.Equals("txt"))
                    result.StringData = GetStringData(emsReport.STOREDPROCNAME, companyId, result, enableFeature ? reportSqlAll : reportSql,
                        reportResponseFormat);
                else
                    result.ReportData = GetReportDataV1(emsReport.STOREDPROCNAME, companyId, result, reportSql, roleId,
                        out reportErrors);

                if (!string.IsNullOrEmpty(reportErrors))
                {
                    var arr = reportErrors.Split('|');
                    foreach (var s in arr)
                    {
                        if (!result.Warnings.Contains(s)) result.Warnings.Add(s);
                    }

                }

                CreateNewEvent(sessionId, "E_Report Data Retrieved", result.Report.ReportCode, userId);
                context.Database.ExecuteSqlCommand("BEGIN pkg_ems_report_parameter.trunc_report_params; END;");

                ctx.Close();
            }
            context.Dispose();

            return result;
        }


        /*/////////////Commented By Shravan 25-Jul-18- Replace with new method
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="reportType"></param>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        public ISaveResult RunInteractiveReport(string sessionId, int roleId, int userId, int companyId,
            ReportType reportType, ReportFilterGraph filterGraph)
        {
            var result = new ReportResult
            {
                Report = new Report(roleId, userId, filterGraph.ReportCode, companyId, filterGraph.IsSummary,
                                    reportType, filterGraph.IsCustomBirt, filterGraph.IsBirtReport, "html")
                {
                    CompanyName =
                        context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.COMPANYNAME ?? ""
                },
                ReportSupport = new ReportSupport("N")
                {
                    PrmAcctStandard = "Y",
                    PrmTwoClass = "Y",
                    BlnSummaryOnly = filterGraph.IsSummary,
                    StrReportCode = filterGraph.ReportCode
                }
            };

            result.BuildReportResultWithFilterGraph(filterGraph, companyId);


            using (var ctx = context.Database.Connection)
            {
                ctx.Open();

                #region SAVING INTO EMS_REPORT_XML_PARAMS

                CreateNewEvent(sessionId, "A_View in browser button click", filterGraph.ReportCode, userId,
                    result.Conditions);

                SaveReportParameters(result.ReportParameters, sessionId, result.Report.ReportCode, result.Report);

                CreateNewEvent(sessionId, "A_report filters saved", result.Report.ReportCode, userId);

                #endregion

                SaveFilterStringForReportHeader(sessionId, result.Report.ReportCode, result.SelectedParameters);
                result.InteractiveData = new InteractiveData
                {
                    ActuateInitializeUrl = System.Configuration.ConfigurationManager.AppSettings["ActuateInitializeURL"],
                    ActuateJsApiUrl = System.Configuration.ConfigurationManager.AppSettings["ActuateJSApiURL"],
                    DataSource =
                        string.IsNullOrEmpty(System.Configuration.ConfigurationManager.AppSettings["ENV"])
                            ? System.Configuration.ConfigurationManager.AppSettings["ACTUATE_SERVER_PATH"]
                            : System.Configuration.ConfigurationManager.AppSettings["DefaultSchema"],
                    EncryptedSession = GetCrypt(sessionId),
                    IsStandard = !result.Report.IsCustomBirt
                };

                ctx.Close();
            }
            context.Dispose();

            return result;
        }
        */

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="reportType"></param>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        /// 
        [Transaction]
        public ISaveResult RunInteractiveReport(string sessionId, int roleId, int userId, int companyId,
            ReportType reportType, ReportFilterGraph filterGraph, List<string> formulaColumns)
        {
            string reportResponseFormat = "html";
            var result = new ReportResult
            {
                Report = new Report(roleId, userId, filterGraph.ReportCode, companyId, filterGraph.IsSummary,
                                    reportType, filterGraph.IsCustomBirt, filterGraph.IsBirtReport, reportResponseFormat)
                {
                    CompanyName =
                        context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.COMPANYNAME ?? "",
                    //CurrencySymbol = GetCurrencySymbol(companyId)
                },
                ReportSupport = new ReportSupport("N")
                {
                    PrmAcctStandard = "Y",
                    PrmTwoClass = "Y",
                    BlnSummaryOnly = filterGraph.IsSummary,
                    StrReportCode = filterGraph.ReportCode
                }
            };

            result.BuildReportResultWithFilterGraph(filterGraph, companyId, validFilters: validFilters, userName: _userRepo.GetFullUserName(userId, companyId));



            // using (var ctx = context.Database.Connection)
            // {
            var ctx = context.Database.Connection;
            ctx.Open();

            #region SAVING INTO EMS_REPORT_XML_PARAMS

            CreateNewEvent(sessionId, "E_View in browser button click", filterGraph.ReportCode, userId,
                result.Conditions);

            SaveReportParameters(result.ReportParameters, sessionId, result.Report.ReportCode, result.Report);

            CreateNewEvent(sessionId, "E_report filters saved", result.Report.ReportCode, userId);

            #endregion

            // LoadReportParameters Report_Page.aspx.vb    ln.259

            #region LoadReportParameters 

            var emsReport = context.EMS_REPORTS.First(x => x.REPORTCODE == result.Report.ReportCode);

            if (emsReport == null)
            {
                result.Errors.Add("Report not found!");
                return result;
            }

            result.Report.Name = emsReport.REPORTNAME;
            result.Report.SubCategory = emsReport.SUBCATEGORYID.ToString();
            result.Report.Title = emsReport.REPORTTITLE;
            result.Report.Description = emsReport.REPORTDESCRIPTION;
            result.Report.ReportType = "standard";
            result.Report.StoredProcedureName = emsReport.STOREDPROCNAME;
            result.Report.CsvFileName = $"{emsReport.REPORTCODE.Trim().ToLower().ToReportCodeCase()}.csv";
            result.Report.CcsvFileName = $"{emsReport.REPORTCODE.Trim().ToLower().ToReportCodeCase()}Custom.csv";
            result.Report.TxtFileName = $"{emsReport.REPORTCODE.Trim().ToLower().ToReportCodeCase()}.txt";
            result.Report.SuppressAutomaticPageBreaks = emsReport.SUPPRESSAUTOMATICPAGEBREAKS == "Y";
            result.Report.ReportParametersOnCsv =
                context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(x => x.REPORTPARAMETERSONCSV).FirstOrDefault() ??
                "None";
            result.Report.ShowParametersOnReports =
                context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(x => x.SHOWPARAMETERSONREPORTS).FirstOrDefault() == "Y";
            result.Report.PrintLayout = emsReport.PRINTLAYOUT ?? "L";
            result.Report.IncludeColumnTitles = true;
            result.Report.RequiresExclusion = false;
            result.Report.StandardReport = (emsReport.ISCUSTOMBIRT == "Y" && emsReport.ISBIRTREPORT == "Y") || (emsReport.ENABLECSVFLAG == "N" && emsReport.ENABLETXTFLAG == "N") ? false : true;

            var dateParam = GetDateParameter();
            if (dateParam.Equals("E"))
                result.Report.Title += " - By Entry Date";

            // PageVars("NoActivityAwds")   < --- where is it set? where does it come from? Report_Page.aspx.vb  ln.1008
            //if (!String.IsNullOrEmpty("NoActivityAwds")) 
            //    result.Report.Title += " (Compressed)";

            //Below 1 line added by Shravan 07-Oct-18 for interactive report 
            result.Report.InteractiveData = emsReport.INTERACTIVEDATA;

            var reportSql = string.Join("",
                context.EMS_REPORT_SQL.Where(x => x.REPORTCODE == result.Report.ReportCode)
                                        .OrderBy(x => x.SEQUENCENBR)
                                        .Select(x => x.SQLSEGMENT).ToArray());

            #endregion

            SaveFilterStringForReportHeader(sessionId, result.Report.ReportCode, result.SelectedParameters);

            #region LoadColumnInformation

            result.ColumnInformation =
                context.EMS_REPORT_COLUMNS.Where(
                    x =>
                        x.REPORTCODE == result.Report.ReportCode /*&& x.SHOWONREPORT == "Y"*/).Select(x => new ReportColumnInformation()
                        {
                            AutoAdjustDecimalPlaces = x.AUTOADJUSTDECIMALPLACES,
                            ColumnHeading = x.COLUMNHEADING,
                            ColumnAlignmentCode = x.COLUMNALIGNMENTCODE,
                            ColumnTypeCode = x.COLUMNTYPECODE,
                            ColumnOrder = x.COLUMNORDER,
                            ControlBreakLevel = x.CONTROLBREAKLEVEL ?? 0,
                            DisplayInHeader = x.DISPLAYINHEADER == "Y",
                            DontPrintRepeatingValuesKey = x.DONTPRINTREPEATINGVALUESKEY,
                            DontPrintRepeatingValues = x.DONTPRINTREPEATINGVALUES == "Y",
                            // LinkUrl = x.LINKURL != null && x.LINKURL.IndexOf("=") > -1 ? x.LINKURL.Substring(x.LINKURL.IndexOf("=") + 1, x.LINKURL.Length) : "",
                            // LinkUrlParam = x.LINKURLPARAM ?? "",
                            //LinkUrlXmlParam = x.LINKURLXMLPARAM ?? "",
                            PageBreakBeforeValue = x.PAGEBREAKBEFOREVALUE,
                            PageBreak = x.PAGEBREAK,
                            ShowOnReport = x.SHOWONREPORT == "Y",
                            SortOrder = x.SORTORDER ?? "0",
                            SqlColumnName = x.SQLCOLUMNNAME,
                            SubTotalFlag = x.SUBTOTALFLAG,
                            UseFractionalSharePrecision = x.USEFRACTIONALSHAREPRECISION
                        }).OrderBy(x => x.ColumnOrder).ToList();

            //var namesString = result.ColumnInformation.Select(s => new { s.ColumnAlignmentCode, s.ColumnHeading }).ToList();
            var sqlColumn =
                result.ColumnInformation.Where(
                        x => x.SortOrder != "0")
                    .OrderBy(x => x.SortOrder).ToList();


            if (sqlColumn.Count > 0)
            {
                result.Report.ReportOrderBy += " order by ";
                var orderByList =
                    sqlColumn.Select(column => column.SqlColumnName + (column.SortOrder.IndexOf("D") >= 0 ? " desc" : " asc"))
                        //sqlColumn.Select(column => column.SqlColumnName + (column.SortOrder == "D" ? " desc" : " asc"))
                        .ToList();
                result.Report.ReportOrderBy += string.Join(", ", orderByList);
            }

            #endregion
            #region  Commented to get all column data in memory 1-mar

            //if (formulaColumns == null && !string.IsNullOrEmpty(result.Report.InteractiveData))
            //{
            //    formulaColumns = new List<string>();

            //    var currentInteractiveData = JsonConvert.DeserializeObject<dynamic>(result.Report.InteractiveData);
            //    if (currentInteractiveData != null)
            //    {
            //        var customCols = currentInteractiveData.customJqxState.computedColumns;
            //        if (customCols != null)
            //        {
            //            customCols = Convert.ToString(customCols);
            //            var compCols = JsonConvert.DeserializeObject<dynamic>(customCols);

            //            foreach (var col in compCols)
            //            {
            //                var expression = Expression.Compile((string)col.Formula, false);
            //                ParameterExtractionVisitor visitor = new ParameterExtractionVisitor();
            //                expression.Accept(visitor);
            //                HashSet<string> extractedParameters = visitor.Parameters;

            //                foreach (var columnname in extractedParameters)
            //                {
            //                    if (result.ColumnInformation.Any(c => columnname.ToLower() == c.SqlColumnName.ToLower() && c.ShowOnReport == false))
            //                        formulaColumns.Add(columnname);
            //                }
            //            }
            //        }
            //    }
            //}

            ////Show column that are in listed in formula of all computed column but is not available in cache dataset.
            ////set ShowOnReport = true so that these columns are loaded in dataset, but we need to hide them after data is loaded in dataset
            //if (formulaColumns != null && formulaColumns.Count > 0)
            //{
            //    for (int k = 0; k < formulaColumns.Count; k++)
            //    {
            //        var expColumn = result.ColumnInformation.FirstOrDefault(c => formulaColumns[k].ToLower() == c.SqlColumnName.ToLower());//.Select(t => { t.ShowOnReport = true; return t; }).ToList();
            //        expColumn.ShowOnReport = true;
            //    }
            //} 
            #endregion

            #region OldCode

            #region LoadExclusionColumns

            var excludedColumnList = new List<string>();
            var requiresExclusion = false;

            var groupVisibility = context.EMS_REPORT_GROUP_VISIBILITY
                                            .Where(x => x.GROUPID == 1 && x.REPORTCODE == result.Report.ReportCode)
                                            .Select(x => x.ISVISIBLEDEFAULT).FirstOrDefault();

            if (!string.IsNullOrEmpty(groupVisibility) && groupVisibility.Equals("N")) requiresExclusion = true;


            // CHECK IF EMPNAMEVISIBLE (OVERRIDEN IN XML PARAMS) Report_Page.aspx.vb lns.1067-1073 where does PageVars("EmpNameVisible") come from?
            if (!requiresExclusion)
            {
                var parentRoles =
                    context.BS__EMS_ROLES.Where(x => x.ROLEID == roleId).Select(x => x.PARENTROLEID ?? -1).ToList();

                var roleVisibility = context.EMS_REPORT_ROLE_VISIBILITY
                                            .Where(x => x.GROUPID == 1 && x.COMPANYID == result.Report.CompanyId)
                                            .Where(x => x.ROLEID == roleId || parentRoles.Contains(x.ROLEID))
                                            .Select(x => x.ISVISIBLE).FirstOrDefault();

                if (!string.IsNullOrEmpty(roleVisibility) && roleVisibility.Equals("N")) requiresExclusion = true;
            }

            if (requiresExclusion)
            {
                var columnString =
                    context.EMS_REPORT_COLUMN_GROUPS.Where(x => x.GROUPID == 1)
                        .Select(x => x.COLUMNLIST.Trim().ToLower())
                        .FirstOrDefault();
                if (!string.IsNullOrEmpty(columnString))
                    excludedColumnList =
                        columnString.Split(new[] { ",", " " }, StringSplitOptions.RemoveEmptyEntries).ToList();
            }
            result.Report.RequiresExclusion = requiresExclusion;
            result.Report.ExcludedColumns = excludedColumnList;

            #endregion



            var reportErrors = "";
            //if (reportResponseFormat.Equals("csv") || reportResponseFormat.Equals("txt"))
            //    result.StringData = GetStringData(emsReport.STOREDPROCNAME, companyId, result, reportSql,
            //        reportResponseFormat);
            //else

            #endregion


            #region Overriding sort order priority with group order priority as high priority

            result.ColumnInformation = result.ColumnInformation.Select(x => { if (x.ControlBreakLevel > 0) { x.SortOrder = x.ControlBreakLevel.ToString(); } return x; }).ToList();

            var maxControlBreak = result.ColumnInformation.Max(t => t.ControlBreakLevel);


            result.ColumnInformation = result.ColumnInformation.OrderBy(x => Convert.ToInt16(x.SortOrder)).Select(t =>
           {
               if (!string.IsNullOrEmpty(t.SortOrder) && Convert.ToInt16(t.SortOrder) > 0 && t.ControlBreakLevel == 0)
               {
                   maxControlBreak++;
                   t.SortOrder = maxControlBreak.ToString();
               }
               return t;
           }).ToList();


            result.ColumnInformation = result.ColumnInformation.OrderBy(x => x.ColumnOrder).ToList();

            #endregion
            //Generate Default ColumnOrderIndex 
            int order = 0;
            result.ColumnInformation.Select(c => { c.ColumnOrder = order; order++; return c; }).ToList();

            result.ReportDataSet = GetReportData(emsReport.STOREDPROCNAME, companyId, result, reportSql, roleId, out reportErrors);
            result.StringData = JsonConvert.SerializeObject(result.ReportDataSet, Formatting.Indented);

            if (result.ReportDataSet.Tables.Count > 0)
            {
                DataView dv = new DataView(result.ReportDataSet.Tables[0]);

                DataTable dt = dv.ToTable(result.Report.ReportCode, false, result.ColumnInformation.Where(t => t.ShowOnReport).Select(t => t.SqlColumnName).ToArray());

                if (filterGraph.Filters.FirstOrDefault(x => x.FilterCode == "NoActivityAwds")?.ReportFilterItems[0].Value == "True")
                {
                    result.Report.Title += " (Compressed)";
                }

                DataSet dsDisplayableReportData = new DataSet();
                dsDisplayableReportData.Tables.Add(dt);

                result.ReportData = JsonConvert.SerializeObject(dsDisplayableReportData, Formatting.Indented);
            }

            ////Hide the formula column
            //if (formulaColumns != null && formulaColumns.Count > 0)
            //{
            //    for (int k = 0; k < formulaColumns.Count; k++)
            //    {
            //        var expColumn = result.ColumnInformation.FirstOrDefault(c => formulaColumns[k].ToLower() == c.SqlColumnName.ToLower());//.Select(t => { t.ShowOnReport = true; return t; }).ToList();
            //        expColumn.ShowOnReport = false;
            //    }
            //}


            if (!string.IsNullOrEmpty(reportErrors))
            {
                var arr = reportErrors.Split('|');
                //arr.ForEach(x => result.Warnings.Add(x));
                foreach (var s in arr)
                {
                    if (!result.Warnings.Contains(s)) result.Warnings.Add(s);
                }

            }

            CreateNewEvent(sessionId, "E_Report Data Retrieved", result.Report.ReportCode, userId);
            context.Database.ExecuteSqlCommand("BEGIN pkg_ems_report_parameter.trunc_report_params; END;");

            ctx.Close();
            // }
            // context.Dispose();

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="reportType"></param>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult RunInteractiveReportV1(string sessionId, int roleId, int userId, int companyId,
            ReportType reportType, ReportFilterGraph filterGraph)
        {
            var result = new ReportResult
            {
                Report = new Report(roleId, userId, filterGraph.ReportCode, companyId, filterGraph.IsSummary,
                                    reportType, filterGraph.IsCustomBirt, filterGraph.IsBirtReport, "html")
                {
                    CompanyName =
                        context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.COMPANYNAME ?? ""
                },
                ReportSupport = new ReportSupport("N")
                {
                    PrmAcctStandard = "Y",
                    PrmTwoClass = "Y",
                    BlnSummaryOnly = filterGraph.IsSummary,
                    StrReportCode = filterGraph.ReportCode
                }
            };

            result.BuildReportResultWithFilterGraph(filterGraph, companyId, validFilters: validFilters, userName: _userRepo.GetFullUserName(userId, companyId));


            using (var ctx = context.Database.Connection)
            {
                ctx.Open();

                #region SAVING INTO EMS_REPORT_XML_PARAMS

                if (filterGraph.Filters.FirstOrDefault(x => x.FilterCode == "NoActivityAwds")?.ReportFilterItems[0].Value == "True")
                {
                    result.Report.Title += " (Compressed)";
                }

                CreateNewEvent(sessionId, "A_View in browser button click", filterGraph.ReportCode, userId,
                    result.Conditions);

                SaveReportParameters(result.ReportParameters, sessionId, result.Report.ReportCode, result.Report);

                CreateNewEvent(sessionId, "A_report filters saved", result.Report.ReportCode, userId);

                #endregion

                SaveFilterStringForReportHeader(sessionId, result.Report.ReportCode, result.SelectedParameters);
                result.InteractiveData = new InteractiveData
                {
                    ActuateInitializeUrl = System.Configuration.ConfigurationManager.AppSettings["ActuateInitializeURL"],
                    ActuateJsApiUrl = System.Configuration.ConfigurationManager.AppSettings["ActuateJSApiURL"],
                    DataSource =
                        string.IsNullOrEmpty(System.Configuration.ConfigurationManager.AppSettings["ENV"])
                            ? System.Configuration.ConfigurationManager.AppSettings["ACTUATE_SERVER_PATH"]
                            : System.Configuration.ConfigurationManager.AppSettings["DefaultSchema"],
                    EncryptedSession = GetCrypt(sessionId),
                    IsStandard = !result.Report.IsCustomBirt
                };

                ctx.Close();
            }
            context.Dispose();

            return result;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="reportType"></param>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult RunHandsFreeReport(string sessionId, int roleId, int userId, int companyId,
            ReportType reportType, ReportFilterGraph filterGraph)
        {
            bool showParametersOnReports = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)
                ?.SHOWPARAMETERSONREPORTS == "Y";

            var result = new ReportResult
            {
                Report = new Report(roleId, userId, filterGraph.ReportCode, companyId, filterGraph.IsSummary,
                                    reportType, filterGraph.IsCustomBirt, filterGraph.IsBirtReport, "html")
                {
                    CompanyName =
                        context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.COMPANYNAME ?? ""
                },
                ReportSupport = new ReportSupport("N")
                {
                    PrmAcctStandard = "Y",
                    PrmTwoClass = "Y",
                    BlnSummaryOnly = filterGraph.IsSummary,
                    StrReportCode = filterGraph.ReportCode
                }
            };
            result.Report.DeployContext = DeploymentContext.EASI;
            result.Report.IsCsv = filterGraph.IncludeCSV;
            result.Report.IsCcsv = filterGraph.IncludeCCSV;
            result.Report.IsHtml = filterGraph.IncludeHTML;
            result.Report.IsXlsx = filterGraph.IncludeXLSX;
            result.Report.IsTsv = filterGraph.IncludeTXT;
            result.Report.IsCsvZip = filterGraph.IncludeCSV && showParametersOnReports;
            result.Report.IsCcsvZip = filterGraph.IncludeCCSV && showParametersOnReports;
            result.Report.IsTsvZip = filterGraph.IncludeTXT && showParametersOnReports;
            result.Report.ProcessingOrder = 1;
            result.Report.IsPdf = true;
            result.Report.PdfFileName = $"{result.Report.ReportCode}.pdf";
            result.Report.CsvFileName = $"{result.Report.ReportCode}.csv";
            result.Report.CcsvFileName = $"{result.Report.ReportCode}Custom.csv";
            result.Report.HtmlFileName = $"{result.Report.ReportCode}.html";
            result.Report.XlsxFileName = $"{result.Report.ReportCode}.xlsx";
            result.Report.TsvFileName = $"{result.Report.ReportCode}.txt";
            result.Report.CsvZipFileName = $"{result.Report.ReportCode}_csv.zip";
            result.Report.CcsvZipFileName = $"{result.Report.ReportCode}_ccsv.zip";
            result.Report.TsvZipFileName = $"{result.Report.ReportCode}_txt.zip";
            result.Report.ExcludeReportParameters = filterGraph.ExcludeReportParameters;

            result.BuildReportResultWithFilterGraph(filterGraph, companyId, validFilters: validFilters, userName: _userRepo.GetFullUserName(userId, companyId));

            // create batch report ln 1148 ems_reports_launch_page
            var reportFolder = System.Configuration.ConfigurationManager.AppSettings["Int_Report_Folder"];
            var clientCompanyId =
                context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.CLIENTCOMPANYID;

            var batch = new BatchReport
            {
                CompanyId = companyId,
                DestinationFolder = $"{reportFolder}{clientCompanyId}",
                UserId = userId,
                RoleId = roleId,
                RunBatchOnce = true,
                AppendJobNumberInName = true,
                // BatchID will be appended to the filename, however the UI does not recognize the BatchID
                PrefixClientCompanyIdInName = false,
                IncludeFiscalPeriodInName = false,
                IncludeDateInName = false,
                SuppressReportParametersOnCSV = false
            };

            var saveBatchReportResult = PersistBatchReport(batch);

            if (!saveBatchReportResult.Successful)
            {
                result.Errors = saveBatchReportResult.Errors;
                return result;
            }

            SaveFilterStringForReportHeader(sessionId, result.Report.ReportCode, result.SelectedParameters);

            // create batch

            var batchEntry = new BatchReportEntry(result.Report);
            batch.Id = saveBatchReportResult.CreatedIds.First();
            batchEntry.ReportBatchId = batch.Id;
            var saveBatchReportEntryResult = CreateBatchReportEntry(batchEntry, companyId);

            if (!saveBatchReportEntryResult.Successful)
            {
                result.Errors = saveBatchReportEntryResult.Errors;
                return result;
            }
            batchEntry.Id = saveBatchReportEntryResult.CreatedIds.First();
            batch.Reports.Add(batchEntry);
            result.Report.Batch = batch;

            //fv.SaveFiltersForReportRun ems_reports_launch_page.aspx ln 1165
            var saveReportParamsResult = SaveBatchReportParameters(result.ReportParameters, sessionId,
                result.Report.ReportCode, batchEntry.Id, result.Report.UserId);
            if (!saveReportParamsResult.Successful)
            {
                result.Errors = saveReportParamsResult.Errors;
            }

            //submitreporthands free setup 
            var settings = new SubmitBatch();
            settings.BatchReportId = batch.Id;
            settings.DestinationFolder = batch.DestinationFolder;
            settings.NotifyOnCompletion = filterGraph.EmailOnComplete;
            settings.EmailForNotification = filterGraph.EmailAddress;
            var monthQuarterFiler =
                filterGraph.Filters.FirstOrDefault(x => x.FilterCode == "MonthQuarter");
            if (monthQuarterFiler != null)
                settings.DateRangeSelected = monthQuarterFiler.ReportFilterItems[0].Id.ToCharArray()[0];
            settings.ReportDateSelection = "Custom Range";
            settings.ReportDates = new List<ReportFilterItem>()
            {
                new ReportFilterItem() {Value = result.Report.ReportFromDate},
                new ReportFilterItem() {Value = result.Report.ReportToDate}
            };

            var submitBatchResult = SubmitBatch(settings, roleId, result.Report.UserId, companyId, 3);
            if (!submitBatchResult.Successful)
            {
                result.Errors = submitBatchResult.Errors;
            }

            // temporal
            result.CreatedIds.Add(batch.Id);
            return result;

        }

        [Trace]
        private string GetStringData(string storedProcName, int companyId, ReportResult result, string reportSql,
            string responseType)
        {
            var sql = "";
            if (!String.IsNullOrEmpty(storedProcName))
            {
                var parameters = new[]
                {
                    new OracleParameter("InCompanyId", OracleDbType.Int32).Value = companyId,
                    new OracleParameter("InFromDate", OracleDbType.Date).Value =
                        result.Report.ReportFromDate.ToDateTime(),
                    new OracleParameter("InToDate", OracleDbType.Date).Value = result.Report.ReportToDate.ToDateTime()
                };
                sql =
                    $"BEGIN {storedProcName} (p_companyid => :InCompanyId, p_rptbegindate => :InFromDate, p_rptenddate => :InToDate);END;";
                context.Database.ExecuteSqlCommand(sql, parameters);
            }

            sql = GetSelectSql(storedProcName, reportSql, result.Report, result.ReportSupport);

            if (String.IsNullOrEmpty(sql)) return "";

            var conn = context.Database.Connection as OracleConnection;
            using (var cmd = new OracleCommand(sql, conn))
            {
                if (String.IsNullOrEmpty(storedProcName))
                {
                    cmd.Parameters.Add(":COMPANYID", OracleDbType.Int32).Value = companyId;
                    if (sql.Contains(":todate"))
                        cmd.Parameters.Add(":TODATE", OracleDbType.Date).Value = result.Report.ReportToDate;
                    if (sql.Contains(":fromdate"))
                        cmd.Parameters.Add(":FROMDATE", OracleDbType.Date).Value = result.Report.ReportFromDate;
                }
                var csvString = "";
                cmd.BindByName = true;
                using (var reader = cmd.ExecuteReader())
                {
                    var reportId = result.Report.GUID.ToString();
                    var hasErrors = context.EMS_REPORT_ERROR_LOGS.Any(x => x.REPORTID == reportId);
                    if (reader.HasRows)
                    {
                        csvString = LoadAsString(reader, result, responseType.Equals("csv") ? "," : "\t", hasErrors);
                    }
                    reader.Close();
                }
                return csvString;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="storedProcName"></param>
        /// <param name="companyId"></param>
        /// <param name="result"></param>
        /// <param name="reportSql"></param>
        /// <param name="reportErrors"></param>
        /// <returns></returns>
        [Transaction]
        public DataSet GetReportData(String storedProcName, int companyId, ReportResult result, string reportSql, int roleId,
            out string reportErrors)
        {
            var sql = "";
            reportErrors = "";

            if (!String.IsNullOrEmpty(storedProcName))
            {
                //var parameters = new[]
                //{
                //    new OracleParameter("InCompanyId", OracleDbType.Int32).Value = companyId,
                //    new OracleParameter("InFromDate", OracleDbType.Date).Value =
                //        result.Report.ReportFromDate.ToDateTime(),
                //    new OracleParameter("InToDate", OracleDbType.Date).Value = result.Report.ReportToDate.ToDateTime()
                //};
                //sql =
                //    $"BEGIN {storedProcName} (p_companyid => :InCompanyId, p_rptbegindate => :InFromDate, p_rptenddate => :InToDate);END;";
                //context.Database.ExecuteSqlCommand(sql, parameters);

                var con = context.Database.Connection as OracleConnection;
                using (var cmd = new OracleCommand(storedProcName, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("P_COMPANYID", OracleDbType.Int64).Value = companyId;
                    cmd.Parameters.Add("P_RPTBEGINDATE", OracleDbType.Date).Value = result.Report.ReportFromDate.ToDateTime();
                    cmd.Parameters.Add("P_RPTENDDATE", OracleDbType.Date).Value = result.Report.ReportToDate.ToDateTime();
                    cmd.ExecuteNonQuery();
                }
            }

            sql = GetSelectSql(storedProcName, reportSql, result.Report, result.ReportSupport);


            //if (String.IsNullOrEmpty(sql)) return "";
            if (String.IsNullOrEmpty(sql)) return null;

            ////Take subset of 200 rercords from temp table for interactive report
            //sql = "SELECT * FROM ( " + sql + " ) WHERE ROWNUM <= 200";

            var conn = context.Database.Connection as OracleConnection;
            using (var cmd = new OracleCommand(sql, conn))
            {
                if (String.IsNullOrEmpty(storedProcName))
                {
                    cmd.Parameters.Add(":COMPANYID", OracleDbType.Int32).Value = companyId;
                    if (sql.Contains(":todate"))
                        cmd.Parameters.Add(":TODATE", OracleDbType.Date).Value = result.Report.ReportToDate;
                    if (sql.Contains(":fromdate"))
                        cmd.Parameters.Add(":FROMDATE", OracleDbType.Date).Value = result.Report.ReportFromDate;
                }

                var ds = new DataSet();

                // DataTable dt = new DataTable(result.Report.ReportCode);
                cmd.BindByName = true;

                //using (OracleDataAdapter dataAdapter = new OracleDataAdapter())
                //{
                //    dataAdapter.ReturnProviderSpecificTypes = true;
                //    dataAdapter.SelectCommand = cmd;
                //    dataAdapter.Fill(dt);
                //}

                //ds.Tables.Add(dt);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        ds = SafeLoad(reader, result);
                        UseFractionalSharesPrecision(companyId, result, roleId);
                    }
                    var reportId = result.Report.GUID.ToString();
                    var errors = context.EMS_REPORT_ERROR_LOGS.Where(x => x.REPORTID == reportId).ToList();
                    if (errors.Any())
                    {
                        reportErrors = string.Join("|", errors.Select(x => x.MSG + " " + x.GRANTNUMBER));
                    }

                    reader.Close();
                }

                return ds;
                //return JsonConvert.SerializeObject(ds, Formatting.Indented);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="storedProcName"></param>
        /// <param name="companyId"></param>
        /// <param name="result"></param>
        /// <param name="reportSql"></param>
        /// <param name="reportErrors"></param>
        /// <returns></returns>
        [Transaction]
        public string GetReportDataV1(String storedProcName, int companyId, ReportResult result, string reportSql, int roleId,
            out string reportErrors)
        {
            var sql = "";
            reportErrors = "";

            if (!String.IsNullOrEmpty(storedProcName))
            {
                var parameters = new[]
                {
                    new OracleParameter("InCompanyId", OracleDbType.Int32).Value = companyId,
                    new OracleParameter("InFromDate", OracleDbType.Date).Value =
                        result.Report.ReportFromDate.ToDateTime(),
                    new OracleParameter("InToDate", OracleDbType.Date).Value = result.Report.ReportToDate.ToDateTime()
                };
                sql =
                    $"BEGIN {storedProcName} (p_companyid => :InCompanyId, p_rptbegindate => :InFromDate, p_rptenddate => :InToDate);END;";
                context.Database.ExecuteSqlCommand(sql, parameters);
            }

            sql = GetSelectSql(storedProcName, reportSql, result.Report, result.ReportSupport);

            if (String.IsNullOrEmpty(sql)) return "";

            var conn = context.Database.Connection as OracleConnection;
            using (var cmd = new OracleCommand(sql, conn))
            {
                if (String.IsNullOrEmpty(storedProcName))
                {
                    cmd.Parameters.Add(":COMPANYID", OracleDbType.Int32).Value = companyId;
                    if (sql.Contains(":todate"))
                        cmd.Parameters.Add(":TODATE", OracleDbType.Date).Value = result.Report.ReportToDate;
                    if (sql.Contains(":fromdate"))
                        cmd.Parameters.Add(":FROMDATE", OracleDbType.Date).Value = result.Report.ReportFromDate;
                }
                var ds = new DataSet();
                cmd.BindByName = true;
                using (var reader = cmd.ExecuteReader())
                {
                    // log time CreateNewEvent(SUID, "E_Report Data Retrieved", UserId, ReportCode)
                    if (reader.HasRows)
                    {
                        //dataTable = SimpleSafeLoad(reader, result);
                        ds = SafeLoadV1(reader, result);
                        UseFractionalSharesPrecision(companyId, result, roleId);
                        //UpdateColumnPrecisionLength(ds, result);

                    }
                    var reportId = result.Report.GUID.ToString();
                    var errors = context.EMS_REPORT_ERROR_LOGS.Where(x => x.REPORTID == reportId).ToList();
                    if (errors.Any())
                    {
                        reportErrors = string.Join("|", errors.Select(x => x.MSG + " " + x.GRANTNUMBER));
                    }
                    reader.Close();
                }
                return JsonConvert.SerializeObject(ds, Formatting.Indented);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="storedProcName"></param>
        /// <param name="reportSql"></param>
        /// <returns></returns>
        [Trace]
        private string GetSelectSql(string storedProcName, string reportSql, Report report, ReportSupport reportSupport)
        {
            if (String.IsNullOrEmpty(storedProcName))
                reportSql += reportSupport.GetSqlForParameter(); //Report_Support.vb ln.881

            if (!String.IsNullOrEmpty(report.ReportOrderBy))
                reportSql += " " + report.ReportOrderBy;

            //reportSql = AdjustSqlForColumnPrecision(reportSql);
            return reportSql;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Trace]
        private string GetDateParameter()
        {
            var transEntryValue = "";

            var sql = "select paramvalue from ems_report_xml_params where lower(paramcode) = lower('transentrydate')";
            var conn = context.Database.Connection as OracleConnection;
            var cmd = new OracleCommand(sql, conn);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                transEntryValue = reader.GetValue(0)?.ToString() ?? "";
            }
            return transEntryValue;
        }

        /// <summary>
        /// Save Filters String for Report Header into EMS_REPORT_FILTERS
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="reportCode"></param>
        /// <param name="parameters"></param>
        [Trace]
        private void SaveFilterStringForReportHeader(string sessionId, string reportCode, string parameters)
        {
            var entity = new EMS_REPORT_FILTERS
            {
                REPORTCODE = reportCode,
                SESSIONID = sessionId,
                PARAMCODE = "FilterStringForRptHeader",
                PARAMVALUE = parameters.Length < MaxLengthParamValue ? parameters : parameters.Substring(0, MaxLengthParamValue - 1)
            };
            context.EMS_REPORT_FILTERS.Add(entity);
            context.SaveChanges();
        }

        /// <summary>
        /// Pass through for searching in filters
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="filter"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        [Transaction]
        public List<ReportFilterItem> SearchFilterItems(int companyId, string filter, string value)
        {
            var items = LoadFilterItemsFromSQLWithSearch(filter, companyId, value);
            return items.Select(kvp => new ReportFilterItem
            {
                Id = kvp.Key,
                Value = kvp.Value
            }).ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterName"></param>
        /// <param name="companyId"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        [Transaction]
        public Dictionary<string, string> LoadFilterItemsFromSQLWithSearch(string filterName, int companyId,
            string value = null)
        {
            switch (filterName)
            {
                case "1":
                case "A":
                case "Award Number":
                case "G":
                case "Grant Number":
                    return SearchAwardNumber(companyId, value);
                case "2":
                case "F":
                case "Financial Account Number":
                    return SearchFinancialAccount(companyId, value);
                case "3":
                case "Grantee Name":
                case "P":
                case "Participant Name":
                    return SearchGrantee(companyId, value);
                case "C":
                case "Country":
                    return SearchCountry(companyId, value);
                default:
                    return new Dictionary<string, string>();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        [Trace]
        private Dictionary<string, string> SearchAwardNumber(int companyId, string value)
        {
            var grants = context.BS__EMS_OPTION_GRANTS
                    .Where(g => g.COMPANYID == companyId)
                    .Select(g => new
                    {
                        AwardNumber = OracleFunctions.F_BS__EMS_FMT_GRANT_NUMBER(g.GRANTID),
                        AwardId = g.GRANTID
                    })
                    .Concat(context.EMS_RS_AWARDS.Where(a => a.COMPANYID == companyId)
                    .Select(a => new
                    {
                        AwardNumber = OracleFunctions.F_BS__EMS_FMT_AWARD_NUMBER(a.RSAWARDID),
                        AwardId = a.RSAWARDID
                    }));

            if (value != null)
                grants = grants.Where(x => x.AwardNumber.ToLower().Contains(value.ToLower()));
            else if (grants.Count() > 50)
                grants = grants.Take(50);

            return grants.ToList().ToSafeDictionary(
                x => x.AwardId.ToString(),
                x => x.AwardNumber,
                x => !String.IsNullOrEmpty(x.AwardNumber));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        [Trace]
        private Dictionary<string, string> SearchGrantee(int companyId, string value)
        {
            var equityHolders = context.EMS_EQUITYHOLDERS.Where(e => e.COMPANYID == companyId)
                .Select(x => new
                {
                    EquityHolderName = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.EQUITYHOLDERID, "H", null, null),
                    EquityHolderId = x.EQUITYHOLDERID,
                    EquityHolderCode = x.EQUITYHOLDERCODE
                });

            if (value != null)
                equityHolders = equityHolders.Where(x => x.EquityHolderName.ToLower().Contains(value.ToLower())
                || value.ToLower().Contains(x.EquityHolderName.ToLower())
                || value.ToLower().Contains(x.EquityHolderCode.ToLower())
                || x.EquityHolderCode.ToLower().Contains(value.ToLower()));
            //equityHolders = equityHolders.Where(x => x.EquityHolderName.ToLower().Contains(value.ToLower()) || x.EquityHolderCode.ToLower().Contains(value.ToLower()));
            else if (equityHolders.Count() > 50)
                equityHolders = equityHolders.Take(50);

            return equityHolders.ToList().ToSafeDictionary(
                x => x.EquityHolderId.ToString(),
                x => x.EquityHolderName + " (" + x.EquityHolderCode + ")",
                x => !String.IsNullOrEmpty(x.EquityHolderName));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        [Trace]
        private Dictionary<string, string> SearchCountry(int companyId, string value)
        {
            var countries = context.BS__LOOKUP_VALUES.Where(e => e.COMPANYID == companyId && e.LOOKUPCATEGORYID == 6)
                .Select(x => new
                {
                    Id = x.VALUE,
                    Value = x.DESCRIPTION

                });

            if (value != null)
                countries = countries.Where(x => x.Value.ToLower().Contains(value.ToLower()) || x.Id.ToLower().Contains(value.ToLower()));

            else if (countries.Count() > 50)
                countries = countries.Take(50);

            return countries.ToList().ToSafeDictionary(
                x => x.Id,
                x => x.Value,
                x => !String.IsNullOrEmpty(x.Value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        [Trace]
        private Dictionary<string, string> SearchFinancialAccount(int companyId, string value)
        {
            var accountNumbers = (from t in context.EMS_ORDERS
                                  where t.COMPANYID == companyId
                                  group t by new { t.ACCOUNTNUMBER, t.EQUITYHOLDERID }
                into temp
                                  select new
                                  {
                                      AccountNumber = temp.Key.ACCOUNTNUMBER,
                                      EquityHolderId = temp.Key.EQUITYHOLDERID
                                  });

            if (value != null)
                accountNumbers = accountNumbers.Where(x => x.AccountNumber.ToLower().Contains(value.ToLower()));
            else if (accountNumbers.Count() > 50)
                accountNumbers = accountNumbers.Take(50);

            return accountNumbers.ToList().ToSafeDictionary(
                x => x.AccountNumber,
                x => x.EquityHolderId.ToString(),
                x => !String.IsNullOrEmpty(x.AccountNumber));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="eventName"></param>
        /// <param name="objectName"></param>
        /// <param name="userId"></param>
        /// <param name="conditions"></param>
        /// <param name="reportGuid"></param>
        /// <returns></returns>
        [Trace]
        private SaveResult CreateNewEvent(string sessionId, string eventName, string objectName, int userId,
            string conditions = "", string reportGuid = "")
        {
            var result = new SaveResult();
            var entity = new EMS_EVENT_PERFORMANCE_MONITOR()
            {
                SESSIONID = sessionId,
                EVENTNAME = eventName,
                OBJECTNAME = objectName,
                EVENTTIMESTAMP = DateTime.Now,
                CONDITIONS = conditions,
                USERID = userId,
                REPORTGUID = reportGuid,
            };

            try
            {
                context.EMS_EVENT_PERFORMANCE_MONITORS.Add(entity);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors = new List<string> { ex.Message };
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reportParameters"></param>
        /// <param name="sessionId"></param>
        /// <param name="reportCode"></param>
        /// <param name="report"></param>
        [Trace]
        private SaveResult SaveBatchReportParameters(List<ReportParameter> reportParameters, string sessionId,
            string reportCode, int batchReportEntryId, int userId)
        {
            var result = new SaveResult();
            if (reportParameters == null)
                return result;

            foreach (var param in reportParameters)
            {
                if (new[] { "MonthQuarter", "ReportFromDate", "ReportToDate", "ReportDates" }.Contains(param.ParamCode))
                    continue;

                var batchParam = new EMS_REPORT_BATCH_REPORT_PARAM();

                var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_BATCH_RPT_PARM.NEXTVAL FROM DUAL");
                batchParam.REPORTBATCHPARAMID = key.FirstOrDefault();

                batchParam.REPORTBATCHENTRYID = batchReportEntryId;
                batchParam.PARAMCODE = param.ParamCode;
                batchParam.LASTMODUSERID = userId;
                batchParam.LASTMODDATETIME = DateTime.Now;

                //MUST ADD NEW CHECKBOXES HERE IN ORDER TO WORK WITH HANDS FREE!!!
                if (new[] { "AwardNumber", "UseEffectiveDateForCert" }.Contains(param.ParamCode))
                {
                    batchParam.PARAMVALUE = (!string.IsNullOrEmpty(param.ParamValue)) ? param.ParamValue : param.ParamId?.ToString() ?? "";
                }
                else if (new[] { "NoActivityAwds", "RetElgbAwards", "StockOptions", "EmpNameVisible", "ForecastExpwoForfRate", "ShowTrancheValues", "IsHideFormulasInExcel" }.Contains(param.ParamCode))
                {
                    if (param.ParamValue == "")
                    {
                        batchParam.PARAMVALUE = "false";
                    }
                    else
                    {
                        batchParam.PARAMVALUE = (!string.IsNullOrEmpty(param.ParamValue)) ? param.ParamValue : param.ParamId?.ToString() ?? "";
                    }
                }
                else
                {
                    batchParam.PARAMVALUE = param.ParamId?.ToString() ?? param.ParamValue ?? "";
                }

                if (!string.IsNullOrEmpty(batchParam.PARAMVALUE))
                {
                    context.EMS_REPORT_BATCH_REPORT_PARAMS.Add(batchParam);
                    result.CreatedIds.Add(batchParam.REPORTBATCHPARAMID.ToInt());
                }
            }

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors = new List<string> { ex.Message };
            }

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reportParameters"></param>
        /// <param name="sessionId"></param>
        /// <param name="reportCode"></param>
        /// <param name="report"></param>
        [Trace]
        private void SaveReportParameters(List<ReportParameter> reportParameters, string sessionId, string reportCode,
            Report report)
        {
            if (reportParameters == null)
                return;

            // if (report.IsBirtReport)
            // {
            var existing =
                context.EMS_REPORT_FILTERS.Where(x => x.SESSIONID == sessionId && x.REPORTCODE == reportCode);
            if (existing.Any())
            {
                context.EMS_REPORT_FILTERS.RemoveRange(existing);
                context.SaveChanges();
            }
            // }

            // clear the report params
            context.Database.ExecuteSqlCommand("BEGIN pkg_ems_report_parameter.trunc_report_params; END;",
                new object[] { });
            foreach (var param in reportParameters)
            {
                //SAVE INTO EMS REPORT XML PARAMS  
                var parameters = BuildParametersForReportParams(param);
                try
                {
                    // saves into ems_report_xml_params(paramcode, paramid, paramvalue, paramfromdate, paramtodate)
                    context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_REPORT_PARAMETER.SAVE_REPORT_PARAMS(" +
                                                       "P_PARAMCODE => :InParamCode," +
                                                       "P_PARAMVALUE => :InParamValue," +
                                                       "P_PARAMID => :InParamId, " +
                                                       "P_PARAMFROMDATE => :InParamFromDate, " +
                                                       "P_PARAMTODATE => :InParamToDate);" +
                                                       "END;", parameters);

                    if (!report.IsBirtReport) continue;

                    parameters = BuildParametersForReportFilter(param, sessionId, reportCode);
                    context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_REPORT_PARAMETER.SAVE_REPORT_FILTERS(" +
                                                        "sessionid => :sessionid," +
                                                        "rptcode => :rptcode," +
                                                        "p_paramcode => :p_paramcode," +
                                                        "p_paramvalue => :p_paramvalue," +
                                                        "p_paramid => :p_paramid," +
                                                        "p_paramfromdate => :p_paramfromdate," +
                                                        "p_paramtodate => :p_paramtodate);" +
                                                        "END;", parameters);

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error saving params into temp table: {ExceptionMessage}", ex.Message);
                }

                #region insert into ems_report_filters //deprecated

                // THIS WON'T WORK BECAUSE OF THE PRIMARY KEY CONSTRAINT IN EMS_REPORT_FILTERS TABLE (reportCode && sessionId are PK in EF, but can have multiple)
                //try
                //{
                //    var entity = new EMS_REPORT_FILTERS
                //    {
                //        REPORTCODE = reportCode,
                //        SESSIONID = sessionId,
                //        PARAMCODE = param.ParamCode,
                //        PARAMVALUE = param.ParamValue,
                //        PARAMFROMDATE = param.ParamFromDate,
                //        PARAMTODATE = param.ParamToDate
                //    };
                //    context.EMS_REPORT_FILTERS.Add(entity);

                //}
                //catch (Exception ex)
                //{
                //    log.Error(ex, "Error saving into report_filters table: {ExceptionMessage}", ex.Message);
                //}

                #endregion
            }
            //context.SaveChanges();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Trace]
        private object[] BuildParametersForReportParams(ReportParameter param)
        {
            return new object[]
                {
                new OracleParameter("InParamCode", OracleDbType.Varchar2, ParameterDirection.Input)
                {
                    Value = param.ParamCode
                },
                new OracleParameter("InParamValue", OracleDbType.Varchar2, ParameterDirection.Input)
                {
                    Value = param.ParamValue
                },
                new OracleParameter("InParamId", OracleDbType.Int32, ParameterDirection.Input) {Value = param.ParamId},
                new OracleParameter("InParamFromDate", OracleDbType.Date, ParameterDirection.Input)
                {
                    Value = param.ParamFromDate
                },
                new OracleParameter("InParamToDate", OracleDbType.Date, ParameterDirection.Input)
                {
                    Value = param.ParamToDate
                },
                };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="param"></param>
        /// <param name="sessionId"></param>
        /// <param name="reportCode"></param>
        /// <returns></returns>
        [Trace]
        private object[] BuildParametersForReportFilter(ReportParameter param, string sessionId, string reportCode)
        {
            return new object[]
                {
                    new OracleParameter("sessionid", OracleDbType.Varchar2, ParameterDirection.Input).Value = sessionId,
                    new OracleParameter("rptcode", OracleDbType.Varchar2, ParameterDirection.Input).Value = reportCode,
                new OracleParameter("p_paramcode", OracleDbType.Varchar2, ParameterDirection.Input).Value =
                    param.ParamCode,
                new OracleParameter("p_paramvalue", OracleDbType.Varchar2, ParameterDirection.Input).Value =
                    param.ParamValue,
                    new OracleParameter("p_paramID", OracleDbType.Int32, ParameterDirection.Input).Value = param.ParamId,
                new OracleParameter("p_paramFromDate", OracleDbType.Date, ParameterDirection.Input).Value =
                    param.ParamFromDate,
                new OracleParameter("p_paramToDate", OracleDbType.Date, ParameterDirection.Input).Value =
                    param.ParamToDate,
                };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="param"></param>
        /// <param name="sessionId"></param>
        /// <param name="reportCode"></param>
        /// <returns></returns>
        [Trace]
        private object[] BuildParametersForCustomInteractiveReport(CustomInteractiveReport customReport, int companyId,
            int userId, int roleId)
        {
            return new[]
                {
                 new OracleParameter("P_COMPANYID", OracleDbType.Varchar2, ParameterDirection.Input).Value = companyId,
                new OracleParameter("P_ROLEID", OracleDbType.Int32, ParameterDirection.Input).Value = roleId,
                new OracleParameter("P_USERID", OracleDbType.Int32, ParameterDirection.Input).Value = userId,
                new OracleParameter("P_REPORTTITLE", OracleDbType.Varchar2, ParameterDirection.Input).Value =
                    customReport.ReportTitle,
                new OracleParameter("P_REPORTCODE", OracleDbType.Varchar2, ParameterDirection.Input).Value =
                    customReport.UserCode,
                    new OracleParameter("P_CATEGORYID", OracleDbType.Int32, ParameterDirection.Input).Value = 13,
                new OracleParameter("P_SUBCATEGORYID", OracleDbType.Int32, ParameterDirection.Input).Value =
                    customReport.ReportSubCategory,
                new OracleParameter("P_REPORTFROMCODE", OracleDbType.Varchar2, ParameterDirection.Input).Value =
                    customReport.ReportCode,
                new OracleParameter("P_INTERACTIVEDATA", OracleDbType.Clob, ParameterDirection.Input).Value =
                    customReport.InteractiveJSON,
                new OracleParameter("P_CAPANALYTICSRELATIVE", OracleDbType.Varchar2, ParameterDirection.Input).Value =
                    customReport.CapAnalyticsRelative ? "Y" : "N"
                };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="param"></param>
        /// <param name="sessionId"></param>
        /// <param name="reportCode"></param>
        /// <returns></returns>
        [Trace]
        private object[] BuildParametersForCustomInteractiveReportV1(CustomInteractiveReport customReport, int companyId,
            int userId, int roleId)
        {
            return new[]
            {
                new OracleParameter("P_COMPANYID", OracleDbType.Varchar2, ParameterDirection.Input).Value = companyId,
                new OracleParameter("P_ROLEID", OracleDbType.Int32, ParameterDirection.Input).Value = roleId,
                new OracleParameter("P_USERID", OracleDbType.Int32, ParameterDirection.Input).Value = userId,
                new OracleParameter("P_REPORTTITLE", OracleDbType.Varchar2, ParameterDirection.Input).Value =
                    customReport.ReportTitle,
                new OracleParameter("P_REPORTCODE", OracleDbType.Varchar2, ParameterDirection.Input).Value =
                    customReport.UserCode,
                new OracleParameter("P_CATEGORYID", OracleDbType.Int32, ParameterDirection.Input).Value = 13,
                new OracleParameter("P_SUBCATEGORYID", OracleDbType.Int32, ParameterDirection.Input).Value =
                    customReport.ReportSubCategory,
                new OracleParameter("P_REPORTFROMCODE", OracleDbType.Varchar2, ParameterDirection.Input).Value =
                    customReport.ReportCode,
            };
        }

        //Added by Shravan 4-Oct-18 for saving(insert) interactive report customized json
        /// <summary>
        /// 
        /// </summary>
        /// <param name="param"></param>
        /// <param name="sessionId"></param>
        /// <param name="reportCode"></param>
        /// <returns></returns>
        [Trace]
        private object[] BuildParametersForInsertInteractiveReportJSONdata(CustomInteractiveReport customReport, int companyId,
            int userId)
        {
            return new[]
                {
                    //new OracleParameter("P_COMPANYID", OracleDbType.Int32, ParameterDirection.Input).Value = companyId,
                    new OracleParameter("P_USERID", OracleDbType.Int32, ParameterDirection.Input).Value = userId,
                    new OracleParameter("P_REPORTCODE", OracleDbType.Varchar2, ParameterDirection.Input).Value = customReport.UserCode,
                    new OracleParameter("P_JSON", OracleDbType.Clob, ParameterDirection.Input).Value = customReport.InteractiveJSON,

                };
        }

        [Trace]
        private string LoadAsString(IDataReader reader, ReportResult result, string separator, bool hasErrors)
        {
            var sb = new StringBuilder();

            // C# reader.GetValue() converts DateTime to DateTime string with the time portion, e.g. "1/1/2017 12:00:00 AM" 
            // When writing the DateTime string to csv or txt, the time portion is also written to the file and we don't want it.
            // We cannot use the same logic as when we run the report on HTML to check for "dat" to cut the time portion
            // because some column names from the db are unknown/renamed for csv or text. So we cannot always check ColumnTypeCode in ReportColumnInformation. 
            // For example: descr (which is the grant number in HTML but descr in csv and does not exist in ReportColumnInformation)
            // There was no a single perfect solution to handle all the cases but here are the things we can do.
            // We also do some validation to only allow date with '/' in FormatAsString() (this may need to remove tho as we go global)

            // use this to catch the unknown/renamed column names and check for "dat" later
            var columnTypeLookup = new Dictionary<string, string>();
            foreach (var columnInfo in result.ColumnInformation)
            {
                columnTypeLookup.Add(columnInfo.SqlColumnName.ToLower(), columnInfo.ColumnTypeCode);
            }

            // date format in this list will not be formatted to any other form, stays as it is. 
            var notFormattedColumns = new List<string> { "fiscalperiod", "descr" };

            if (result.Report.IncludeColumnTitles)
            {
                sb.Append(@"" + reader.GetName(0) + "");
                for (var i = 1; i <= reader.FieldCount - 1; i++)
                {
                    sb.Append(separator);
                    sb.Append(@"" + reader.GetName(i) + "");
                }
                sb.AppendLine();
            }
            //Report_Page.aspx.vb ln 1468 -- really??????????
            if (result.Report.ReportCode.Equals("AWARD_EXCHANGE"))
                sb.AppendLine();

            if (hasErrors)
                sb.AppendLine("REPORT GENERATED WITH ERRORS; PLEASE RUN THE WEB REPORT TO VIEW ERROR LOG.");

            while (reader.Read())
            {
                for (var i = 0; i <= reader.FieldCount - 1; i++)
                {
                    if (i > 0) sb.Append(separator);
                    var colName = reader.GetName(i).ToLower();
                    if (result.Report.ExcludedColumns.Contains(colName.Trim().ToLower()))
                    {
                        sb.Append("----------");
                        continue;
                    }
                    try
                    {
                        double intVal;
                        var value = reader.GetValue(i);
                        if (value is DBNull)
                            sb.Append(" ");
                        // This was causing problem by converting values like equityholdercode of 0066 to 66 and we should leave it alone.
                        //else if (double.TryParse(value.ToString(), out intVal)) 
                        //    sb.Append(intVal);
                        else
                        {
                            var preventDateFormat = columnTypeLookup.ContainsKey(colName) &&
                                                    columnTypeLookup[colName] != "dat" ||
                                                    notFormattedColumns.Contains(colName);
                            sb.Append(FormatAsString(value, separator, preventDateFormat));
                        }
                    }
                    catch (Exception)
                    {
                        var str = reader.GetDouble(i).ToString();
                        var endStrLen = 10;
                        if (!str.Contains("."))
                        {
                            str = $"{str}.00000000000";
                        }
                        else
                        {
                            var lenAfterDot = str.Substring(str.IndexOf(".")).Length - 1; // substract 1 due to dot
                            if (lenAfterDot < endStrLen)
                            {
                                endStrLen = lenAfterDot;
                            }
                        }
                        sb.Append(str.Substring(0, str.IndexOf(".") + endStrLen));
                    }
                }
                sb.AppendLine();
            }
            var finalString = sb.ToString();

            // separator == "," ==> is CSV, only do this to CSV, as txt does not have parameters on header
            if (separator == ",")
            {
                switch (result.Report.ReportParametersOnCsv.ToLower())
                {
                    case "top":
                        finalString = ReportParametersForHeader(result, separator) + " \n " + finalString;
                        break;
                    case "bottom":
                        finalString = finalString + " \n " + ReportParametersForHeader(result, separator);
                        break;
                }
            }

            return finalString;
        }

        [Trace]
        private string LoadAsCsv(IDataReader reader, ReportResult result)
        {
            var sb = new StringBuilder();

            if (result.Report.IncludeColumnTitles)
            {
                #region linq option

                //var columnNames = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToList();
                //sb.Append(string.Join(",", columnNames));
                //sb.AppendLine();

                #endregion

                sb.Append(@"" + reader.GetName(0) + "");
                for (var i = 1; i <= reader.FieldCount - 1; i++)
                {
                    sb.Append(",");
                    sb.Append(@"" + reader.GetName(i) + "");
                }
                sb.AppendLine();
            }
            //Report_Page.aspx.vb ln 1468 -- really??????????
            if (result.Report.ReportCode.Equals("AWARD_EXCHANGE"))
                sb.AppendLine();

            // missing gracefulFails ("REPORT GENERATED WITH ERRORS; PLEASE RUN THE WEB REPORT TO VIEW ERROR LOG");

            while (reader.Read())
            {
                for (var i = 0; i <= reader.FieldCount - 1; i++)
                {
                    if (i > 0) sb.Append(",");

                    if (result.Report.ExcludedColumns.Contains(reader.GetName(i).ToLower()))
                    {
                        sb.Append("----------");
                        sb.AppendLine();
                        continue;
                    }
                    try
                    {
                        double intVal;
                        var value = reader.GetValue(i);
                        if (value is DBNull)
                            sb.Append(" ");
                        else if (Double.TryParse(value.ToString(), out intVal))
                            sb.Append(intVal);
                        else
                            sb.Append(FormatAsString(value, ","));
                    }
                    catch (Exception)
                    {
                        var str = reader.GetDouble(i).ToString();
                        if (!str.Contains("."))
                        {
                            str = $"{str}.00000000000";
                        }
                        sb.Append(str.Substring(0, str.IndexOf(".") + 10));
                    }
                }
                sb.AppendLine();
            }
            var finalString = sb.ToString();
            if (result.Report.ReportParametersOnCsv.ToLower() == "top")
            {
                finalString = ReportParametersForHeader(result, ",") + " \n " + finalString;
            }
            else if (result.Report.ReportParametersOnCsv.ToLower() == "bottom")
            {
                finalString = finalString + " \n " + ReportParametersForHeader(result, ",");
            }

            return finalString;
        }


        [Trace]
        private string ReportParametersForHeader(ReportResult result, string separator = ",")
        {
            var sb = new StringBuilder();
            var nameValues = new Dictionary<string, string>();
            var awardTranslator = new AwardEnumTranslator();
            foreach (var param in result.ReportParameters)
            {
                //var code = param.ParamCode;
                var code = param.ParamName;
                var value = param.ParamValue ?? param.ParamId.ToString();
                switch (param.ParamCode.ToLower())
                {
                    case "reporttype":
                    case "guid":
                    case "reportdates":
                    case "deploymentcontext":
                    case "userid":
                    case "roleid":
                    case "headertext":
                        continue;
                    case "reportcode":
                        nameValues.Add("Report Name", result.Report.Name);
                        code = "Report Code";
                        break;
                    case "companyid":
                    case "reportcompanyid":
                        code = "Report Company";
                        value = result.Report.CompanyName;
                        break;
                    case "monthquarter":
                        code = "Fiscal Period Size";
                        if (value.Equals("Y"))
                            value = "Yearly";
                        else if (value.Equals("Q"))
                            value = "Quarterly";
                        else if (value.Equals("M"))
                            value = "Monthly";
                        else if (value.Equals("E"))
                            value = "Exact Dates";
                        break;
                    case "employeestatus":
                        if (value.Equals("A"))
                            value = "Active";
                        else if (value.Equals("L"))
                            value = "Leave";
                        else if (value.Equals("T"))
                            value = "Terminated";
                        break;
                    case "taxrateasof":
                        if (value.Equals("T"))
                            value = "Transaction Date";
                        else if (value.Equals("P"))
                            value = "Period End Date";
                        break;
                    case "acctstandard":
                        code = "Accounting Standard";
                        switch (value)
                        {
                            case "F":
                                value = "FAS";
                                break;
                            case "I":
                                value = "IFRS";
                                break;
                        }
                        break;
                    case "reportfromdate":
                        code = "Report From Date";
                        break;
                    case "reporttodate":
                        code = "Report To Date";
                        break;
                    case "awardtype":
                        value = awardTranslator.TranslateAwardType(value).ToString();
                        break;
                    case "grantawdstatus":
                        value = awardTranslator.TranslateAwardStatus(value).ToString();
                        break;
                    case "espp_ops":
                        code = "Offering Period";
                        break;
                    case "espp_pps":
                        code = "Purchase Period";
                        break;
                }

                if (nameValues.ContainsKey(code))
                {
                    nameValues[code] += "; " + value;
                }
                else
                {
                    nameValues.Add(code, value);
                }
            }

            foreach (var key in nameValues.Keys)
            {
                sb.Append(FormatAsString(key.Replace(":", ""), separator) + separator + FormatAsString(nameValues[key], separator));
                sb.AppendLine();
            }

            sb.Append(FormatAsString("Report Run Date", separator) + separator +
                      FormatAsString(DateTime.Now.ToString("MM/dd/yyyy HH:mm"), separator));
            sb.AppendLine();
            return sb.ToString();
        }

        [Trace]
        private static string FormatAsString(object value, string separator = ",", bool preventDateFormat = false)
        {
            var str = value?.ToString();
            if (string.IsNullOrEmpty(str)) return "";

            // check for dateTime
            var outDate = new DateTime();
            if (!preventDateFormat && DateTime.TryParse(str, out outDate) && str.Contains("/"))
            // we may remove str.Contains("/") if "-" or other date format is used in the future
            {
                if (outDate.TimeOfDay.Ticks == 0)
                    str = outDate.ToShortDateString();
            }

            // STRIP HTML
            str = str.Replace("&nbsp;", " ")
                     .Replace("&emsp;", " ")
                     .Replace("&bull;", " ");

            str = Regex.Replace(str, "<(.|\n)*?>", "");

            // separator == "," ==> is CSV, escape double quotes and remove separator if found.
            if (separator == ",")
            {
                // only do this to CSV because a "," in a string is treated as a CSV separator so double quotes are needed, e.g. "lastname, firstname"
                str = $"\"{str.Replace("\"", "\"\"").Replace(separator, "")}\"";
                return str;
            }

            return str;
        }


        /// <summary>
        /// 1. columns/datatype-precision dictionary
        /// 2. linkUrls
        /// 3. break controls
        /// 4. new DT
        /// 5. loop through reader
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        [Trace]
        private DataSet SafeLoad(IDataReader reader, ReportResult result)
        {
            DataTable dtRawData = new DataTable();
            int rowCount = 0;

            // 1. Build up dictionary with columns and datatype/precision on them.
            //var columnType = result.ColumnInformation
            //                        .Where(x => x.AutoAdjustDecimalPlaces == "N")
            //                        .ToSafeDictionary(x => x.SqlColumnName.ToLower(), x => x.ColumnTypeCode, x => x.SqlColumnName != null);

            // 2. extract column names that will be added to ColumnInformation and used to access the url param
            // var linkUrlParams = result.ColumnInformation.Where(x => !String.IsNullOrEmpty(x.LinkUrlParam)).Select(x => x.LinkUrlParam).ToList();


            // 4. Build up new Data Table
            var dt = new DataTable(result.Report.ReportCode);
            // result.ColumnInformation.ForEach(x => dt.Columns.Contains(x.SqlColumnName.ToLower())? null : dt.Columns.Add(x.SqlColumnName.ToLower(), typeof(string)));

            foreach (var r in result.ColumnInformation)
            {
                if (!dt.Columns.Contains(r.SqlColumnName.ToLower()))
                    dt.Columns.Add(r.SqlColumnName.ToLower(), typeof(string));
            }
            // add the link url params to the dt.Columns so that it can be used to fetch the data in the reader
            //foreach (var linkUrlParam in linkUrlParams)
            //{
            //    dt.Columns.Add(linkUrlParam.ToLower(), typeof(string));
            //}

            // Final DataSet
            var ds = new DataSet();

            // 5. Loop through reader
            //while (reader.Read())
            //{
            //    var row = dt.NewRow();

            //    foreach (DataColumn col in dt.Columns)
            //    {
            //        var value = reader[col.ColumnName] == DBNull.Value ? "" : reader[col.ColumnName].ToString();
            //        row[col.ColumnName] = value;
            //    }
            //    dt.Rows.Add(row);
            //    rowCount++;
            //}
            while (reader.Read())
            {

                var row = dt.NewRow();

                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    try
                    {
                        var value = String.Empty;
                        if (result.Report.ExcludedColumns.Contains(dt.Columns[i].ColumnName.Trim().ToLower()))
                        {
                            value = "----------";
                        }
                        else
                        {
                            value = reader.IsDBNull(reader.GetOrdinal(dt.Columns[i].ColumnName))
                                    ? ""
                                    : reader[dt.Columns[i].ColumnName].ToString();
                        }
                        row[dt.Columns[i].ColumnName] = value;
                    }
                    catch
                    {
                        row[dt.Columns[i].ColumnName] = "";
                    }
                }

                dt.Rows.Add(row);
                rowCount++;

                if (rowCount >= 200)
                    break;
            }

            ds.Tables.Add(dt);
            return ds;
        }

        /// <summary>
        /// 1. columns/datatype-precision dictionary
        /// 2. linkUrls
        /// 3. break controls
        /// 4. new DT
        /// 5. loop through reader
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        [Trace]
        private DataSet SafeLoadV1(IDataReader reader, ReportResult result)
        {
            // 1. Build up dictionary with columns and datatype/precision on them.
            var columnType = result.ColumnInformation
                                    .Where(x => x.AutoAdjustDecimalPlaces == "N")
                                    .ToSafeDictionary(x => x.SqlColumnName.ToLower(), x => x.ColumnTypeCode, x => x.SqlColumnName != null);

            // 2. extract column names that will be added to ColumnInformation and used to access the url param
            var linkUrlParams = result.ColumnInformation
                .Where(x => !String.IsNullOrEmpty(x.LinkUrlParam)).Select(x => x.LinkUrlParam).ToList();

            // exclude unnecessary columns execpt for columns that have link info, and there are so many unused columns
            // the columns in the linkUrlParams will be removed in the cshtml
            result.ColumnInformation =
                result.ColumnInformation.Where(
                    x =>
                        x.ShowOnReport || linkUrlParams.Contains(x.SqlColumnName.ToLower())).ToList();

            // this need to be fixed if later we have DontPrintRepeatingValuesKey greater than 1
            var repeatingValuesBreakKey =
                result.ColumnInformation.FirstOrDefault(x => x.DontPrintRepeatingValuesKey != null)?
                    .SqlColumnName.ToLower();

            // 3. Build up break control information
            var controlBreakColumns =
                result.ColumnInformation.Where(x => x.ControlBreakLevel > 0).OrderBy(x => x.ControlBreakLevel).ToList();
            List<string> controlBreakColumnList = new List<string>();
            foreach (ReportColumnInformation rci in controlBreakColumns)
            {
                controlBreakColumnList.Add(rci.SqlColumnName);
            }

            var pageBreakColumns =
                result.ColumnInformation.Where(x => x.PageBreak == "Y").ToList();

            var subTotalColumns =
                result.ColumnInformation.Where(x => x.SubTotalFlag == "Y")
                    .Select(x => x.SqlColumnName.ToLower())
                    .ToArray();
            var firstControlBreakRun = true;
            var firstPageBreakRun = true;

            // 4. Build up new Data Table
            var dt = new DataTable(result.Report.ReportCode);
            result.ColumnInformation.ForEach(x => dt.Columns.Add(x.SqlColumnName.ToLower(), typeof(string)));
            // add the link url params to the dt.Columns so that it can be used to fetch the data in the reader
            foreach (var linkUrlParam in linkUrlParams)
            {
                dt.Columns.Add(linkUrlParam.ToLower(), typeof(string));
            }
            dt.Columns.Add("issummary", typeof(bool));

            //5. don't repeat values
            var repeatingValuesColumn =
                result.ColumnInformation.Where(x => x.DontPrintRepeatingValues)
                    .ToDictionary(x => x.SqlColumnName.ToLower(), x => x.DontPrintRepeatingValues);
            var prevRow = dt.NewRow();

            var grandTotalTable = new DataTable("Grand Totals");
            grandTotalTable = dt.Copy();
            grandTotalTable.TableName = "Grand Totals";
            var grandTotalRow = grandTotalTable.NewRow();
            grandTotalRow["issummary"] = true;

            var controlBreakCurrent = new List<string>();
            var controlBreakRows = controlBreakColumns.Select(ctrlColumn => dt.NewRow()).ToList();

            var pageBreakCurrent = new List<string>();

            var hasAccumulators = subTotalColumns.Length > 0;
            var hasGrouping = controlBreakColumns.Count == 1 && subTotalColumns.Length < 1;

            // Final DataSet
            var ds = new DataSet();

            // 5. Loop through reader
            while (reader.Read())
            {
                var row = dt.NewRow();

                #region ACCUMULATOR LOGIC

                if (hasAccumulators)
                {
                    #region firstRun set breaks;

                    if (firstControlBreakRun)
                    {
                        controlBreakCurrent.AddRange(controlBreakColumns.Select(ctrlColumn => reader[ctrlColumn.SqlColumnName].ToString()));
                        firstControlBreakRun = false;
                    }

                    #endregion

                    #region flush rows

                    for (var i = 0; i <= controlBreakCurrent.Count - 1; i++)
                    {
                        if (controlBreakCurrent[i] == reader[controlBreakColumns.ElementAt(i).SqlColumnName].ToString())
                        {
                            continue;
                        }

                        for (var k = controlBreakCurrent.Count - 1; k >= i; k--)
                        {
                            // add row to table
                            controlBreakRows[k][0] = $"{controlBreakCurrent[k]} Total";
                            controlBreakRows[k]["isSummary"] = true;
                            dt.Rows.Add(controlBreakRows[k]);

                            // clear up control breaks
                            controlBreakRows[k] = dt.NewRow();
                            controlBreakCurrent[k] = reader[controlBreakColumns.ElementAt(k).SqlColumnName].ToString();
                        }
                    }

                    #endregion
                }

                #endregion

                #region PAGE BREAK LOGIC

                if (pageBreakColumns.Count > 0)
                {
                    #region firstRun set breaks;

                    if (firstPageBreakRun)
                    {
                        pageBreakCurrent.AddRange(pageBreakColumns.Select(ctrlColumn => reader[ctrlColumn.SqlColumnName].ToString()));
                        firstPageBreakRun = false;
                    }

                    #endregion

                    #region flush rows

                    for (var i = 0; i <= pageBreakCurrent.Count - 1; i++)
                    {
                        if (pageBreakCurrent[i] == reader[pageBreakColumns.ElementAt(i).SqlColumnName].ToString())
                        {
                            continue;
                        }

                        string tableName = string.Empty;

                        for (var k = pageBreakCurrent.Count - 1; k >= 0; k--)
                        {
                            tableName += $"{pageBreakCurrent[k]}";
                            //if (ds.Tables.Contains($"{pageBreakCurrent[k]}"))
                            //{
                            //    ds.Tables[$"{pageBreakCurrent[k]}"].Merge(dt);
                            //    dt.Clear();
                            //}
                            //else
                            //{

                            //}

                            pageBreakCurrent[k] = reader[pageBreakColumns.ElementAt(k).SqlColumnName].ToString();
                        }
                        var dt_copy = new DataTable(tableName);
                        dt_copy = dt.Copy();
                        dt_copy.TableName = tableName;
                        if (ds.Tables.Contains(tableName))
                        {
                            ds.Tables[tableName].Merge(dt_copy);
                        }
                        else
                        {
                            ds.Tables.Add(dt_copy);
                        }
                        //This needs to be dt.Rows.Clear instead of dt.Clear.
                        //dt.Clear will also clear out the values in the controlBreakRows array that keeps the running totals of the subtotals & need to persist 
                        dt.Rows.Clear();

                    }

                    #endregion
                }

                #endregion
                //NOTE 12/5/18: ems_report_column has both columns dontprintrepeatingvalues & dontprintrepeatingvalueskey.  Don't know the difference.
                //              So be aware there are 2 different repeating changed columns & collection objects in this code (keyChanged vs valueChanged)
                //              keyChanged is used to supress repeating values, valueChanged is used for including the numberic value in subtotals

                //check if the repeatingValuesKey has changed. if changed, this controlls whether we print repeating values or not.
                //var keyChanged = repeatingValuesBreakKey != null
                //    ? !Equals(prevRow[repeatingValuesBreakKey], reader[repeatingValuesBreakKey])
                //    : false;
                var keyChanged = repeatingValuesBreakKey != null && !Equals(prevRow[repeatingValuesBreakKey], reader[repeatingValuesBreakKey]);
                var isNewControlBreak = false;
                foreach (string cbColName in controlBreakColumnList)
                {
                    if (prevRow[cbColName].ToString() != reader[cbColName].ToString())
                    {
                        isNewControlBreak = true;
                        break;
                    }
                }

                foreach (DataColumn col in dt.Columns)
                {
                    if (col.ColumnName == "issummary")
                    {
                        row[col.ColumnName] = false;
                        continue;
                    }

                    var value = String.Empty;
                    if (result.Report.ExcludedColumns.Contains(col.ColumnName.Trim().ToLower()))
                    {
                        value = "----------";
                    }
                    else
                    {
                        value = reader[col.ColumnName] == DBNull.Value ? "" : reader[col.ColumnName].ToString();
                    }

                    try
                    {
                        var valueChanged = (repeatingValuesColumn != null
                                                 && repeatingValuesColumn.ContainsKey(col.ColumnName)
                                                 && repeatingValuesColumn[col.ColumnName]
                                                 && !Equals(prevRow[col.ColumnName], reader[col.ColumnName].ToString()))
                                            || (repeatingValuesColumn != null
                                                 && !repeatingValuesColumn.ContainsKey(col.ColumnName));

                        // Accumulators
                        if (subTotalColumns.Contains(col.ColumnName) && (valueChanged || keyChanged || isNewControlBreak))
                        {
                            foreach (var t in controlBreakRows)
                            {
                                t[col.ColumnName] = t[col.ColumnName].ToString().Length > 0
                                    ? (decimal.Parse(t[col.ColumnName].ToString()) + decimal.Parse(value)).ToString()
                                    : value;
                            }

                            grandTotalRow[col.ColumnName] = grandTotalRow[col.ColumnName].ToString().Length > 0
                                ? (decimal.Parse(grandTotalRow[col.ColumnName].ToString()) + decimal.Parse(value)).ToString(CultureInfo.InvariantCulture)
                                : value;
                        }
                        if (repeatingValuesColumn.ContainsKey(col.ColumnName)) // if we do not print repeating values
                        {
                            row[col.ColumnName] = !Equals(prevRow[col.ColumnName], value) || keyChanged || isNewControlBreak ? value : "";
                        }
                        else
                        {
                            row[col.ColumnName] = value;
                        }

                        prevRow[col.ColumnName] = value;
                    }
                    catch
                    {
                        row[col.ColumnName] = value;

                        prevRow[col.ColumnName] = value;
                    }
                }
                if (!result.ReportSupport.BlnSummaryOnly)
                {
                    dt.Rows.Add(row);
                }

            }

            if (hasGrouping)
            {
                if (!dt.Columns.Contains(controlBreakColumns.First().SqlColumnName)) return ds;

                var groupedRows = dt.AsEnumerable()
                        .GroupBy(row => row.Field<string>(controlBreakColumns.First().SqlColumnName));
                //.Select(x => x.CopyToDataTable());
                foreach (var grp in groupedRows)
                {
                    var grpDt = dt.Clone();
                    grpDt.TableName = grp.Key;
                    foreach (var row in grp)
                    {
                        grpDt.ImportRow(row);
                    }
                    try
                    {
                        ds.Tables.Add(grpDt);
                    }
                    catch (System.Data.DuplicateNameException)
                    {
                        ds.Tables[grpDt.TableName].Merge(grpDt);
                    }
                }
                return ds;
            }

            if (!hasAccumulators)
            {
                ds.Tables.Add(dt);
                return ds;
            }

            if (controlBreakCurrent.Count > 0)
            {
                for (var i = controlBreakCurrent.Count - 1; i >= 0; i--)
                {
                    controlBreakRows[i][0] = $"{controlBreakCurrent[i]} Total";
                    controlBreakRows[i]["isSummary"] = true;
                    dt.Rows.Add(controlBreakRows[i]);
                }
            }

            if (hasAccumulators)
            {
                //add one last row (the grand totals)
                // need to copy grandTotal as new row for dt. 
                var dt_copy = new DataTable();
                dt_copy = dt.Copy();
                if (result.Report.ReportCode != "futureClosingStatement")
                {
                    grandTotalRow[0] = "Grand Totals";
                    dt_copy.Rows.Add(grandTotalRow.ItemArray);
                }
                ds.Tables.Add(dt_copy);
                dt.Clear();
            }




            //this would add the grand totals as a new table, but this functionality was not liked by business :(
            //grandTotalTable.Rows.Add(grandTotalRow);
            //ds.Tables.Add(grandTotalTable);

            return ds;
        }


        //private void UpdateColumnPrecisionLength(DataSet ds, ReportResult result)
        //{
        //    Dictionary<String, String> precisionCol = result.ColumnInformation
        //                .Where(x => x.AutoAdjustDecimalPlaces == "Y")
        //                .ToSafeDictionary(x => x.SqlColumnName.ToLower(), x => x.ColumnTypeCode, x => x.SqlColumnName != null);

        //    int maxPrecision = 0;

        //    foreach (KeyValuePair<string, string> kvp in precisionCol)
        //    {
        //        foreach (DataTable t in ds.Tables)
        //        {
        //            foreach (DataRow dr in t.Rows)
        //            {
        //                string numericValue = dr[kvp.Key].ToString();
        //                int precisionCount = numericValue.Substring(numericValue.IndexOf(".") + 1).Length;
        //                maxPrecision = (precisionCount > maxPrecision ? precisionCount : maxPrecision);
        //            }
        //        }

        //DEPRECIATED METHOD REPLAED WITH ABOVE METHOD - BY SHRAVAN FOR NEW INTERACTIVE REPORT
        //private DataSet SafeLoad(IDataReader reader, ReportResult result)
        //{
        //    int maxRecords = 200;
        //    int rowCount = 0;


        //    // 1. Build up dictionary with columns and datatype/precision on them.
        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    var columnType = result.ColumnInformation
        //                            .Where(x => x.AutoAdjustDecimalPlaces == "N" && x.ShowOnReport)
        //                            .ToSafeDictionary(x => x.SqlColumnName.ToLower(), x => x.ColumnTypeCode, x => x.SqlColumnName != null);

        //    // 2. extract column names that will be added to ColumnInformation and used to access the url param
        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    var linkUrlParams = result.ColumnInformation
        //        .Where(x => !String.IsNullOrEmpty(x.LinkUrlParam) && x.ShowOnReport).Select(x => x.LinkUrlParam).ToList();

        //    // exclude unnecessary columns execpt for columns that have link info, and there are so many unused columns
        //    // the columns in the linkUrlParams will be removed in the cshtml
        //    //BELOW LINE COMMENTED BY SHRAVAN TO SHOW ALL COLUMN ON INTERACTIVE REPORT AS PER DISCUSSION WITH SEAN
        //    //result.ColumnInformation =
        //    //    result.ColumnInformation.Where(x =>
        //    //           x.ShowOnReport || linkUrlParams.Contains(x.SqlColumnName.ToLower())).ToList();

        //    // this need to be fixed if later we have DontPrintRepeatingValuesKey greater than 1
        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    var repeatingValuesBreakKey =
        //        result.ColumnInformation.FirstOrDefault(x => x.DontPrintRepeatingValuesKey != null && x.ShowOnReport)?
        //            .SqlColumnName.ToLower();

        //    // 3. Build up break control information
        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    var controlBreakColumns =
        //        result.ColumnInformation.Where(x => x.ControlBreakLevel > 0 && x.ShowOnReport).OrderBy(x => x.ControlBreakLevel).ToList();
        //    List<string> controlBreakColumnList = new List<string>();
        //    foreach (ReportColumnInformation rci in controlBreakColumns)
        //    {
        //        controlBreakColumnList.Add(rci.SqlColumnName);
        //    }

        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    var pageBreakColumns =
        //        result.ColumnInformation.Where(x => x.PageBreak == "Y" && x.ShowOnReport).ToList();

        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    var subTotalColumns =
        //        result.ColumnInformation.Where(x => x.SubTotalFlag == "Y" && x.ShowOnReport)
        //            .Select(x => x.SqlColumnName.ToLower())
        //            .ToArray();
        //    var firstControlBreakRun = true;
        //    var firstPageBreakRun = true;

        //    // 4. Build up new Data Table
        //    var dt = new DataTable(result.Report.ReportCode);
        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    result.ColumnInformation.Where(x => x.ShowOnReport).ToList().ForEach(x => dt.Columns.Add(x.SqlColumnName.ToLower(), typeof(string)));
        //    // add the link url params to the dt.Columns so that it can be used to fetch the data in the reader
        //    foreach (var linkUrlParam in linkUrlParams)
        //    {
        //        dt.Columns.Add(linkUrlParam.ToLower(), typeof(string));
        //    }
        //    dt.Columns.Add("issummary", typeof(bool));

        //    //5. don't repeat values
        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    var repeatingValuesColumn =
        //        result.ColumnInformation.Where(x => x.DontPrintRepeatingValues && x.ShowOnReport)
        //            .ToDictionary(x => x.SqlColumnName.ToLower(), x => x.DontPrintRepeatingValues);
        //    var prevRow = dt.NewRow();

        //    var grandTotalTable = new DataTable("Grand Totals");
        //    grandTotalTable = dt.Copy();
        //    grandTotalTable.TableName = "Grand Totals";
        //    var grandTotalRow = grandTotalTable.NewRow();
        //    grandTotalRow["issummary"] = true;

        //    var controlBreakCurrent = new List<string>();
        //    var controlBreakRows = controlBreakColumns.Select(ctrlColumn => dt.NewRow()).ToList();

        //    var pageBreakCurrent = new List<string>();

        //    var hasAccumulators = subTotalColumns.Length > 0;
        //    var hasGrouping = controlBreakColumns.Count == 1 && subTotalColumns.Length < 1;

        //    // Final DataSet
        //    var ds = new DataSet();

        //    // 5. Loop through reader
        //    while (reader.Read())
        //    {
        //        //Below if condition added by Shravan for max 200 rows for interactive report
        //        if (rowCount < maxRecords)
        //        {
        //            var row = dt.NewRow();

        //            #region ACCUMULATOR LOGIC

        //            if (hasAccumulators)
        //            {
        //                #region firstRun set breaks;

        //                if (firstControlBreakRun)
        //                {
        //                    controlBreakCurrent.AddRange(controlBreakColumns.Select(ctrlColumn => reader[ctrlColumn.SqlColumnName].ToString()));
        //                    firstControlBreakRun = false;
        //                }

        //                #endregion

        //                #region flush rows

        //                for (var i = 0; i <= controlBreakCurrent.Count - 1; i++)
        //                {
        //                    if (controlBreakCurrent[i] == reader[controlBreakColumns.ElementAt(i).SqlColumnName].ToString())
        //                    {
        //                        continue;
        //                    }

        //                    for (var k = controlBreakCurrent.Count - 1; k >= i; k--)
        //                    {
        //                        // add row to table
        //                        controlBreakRows[k][0] = $"{controlBreakCurrent[k]} Total";
        //                        controlBreakRows[k]["isSummary"] = true;
        //                        dt.Rows.Add(controlBreakRows[k]);

        //                        // clear up control breaks
        //                        controlBreakRows[k] = dt.NewRow();
        //                        controlBreakCurrent[k] = reader[controlBreakColumns.ElementAt(k).SqlColumnName].ToString();
        //                    }
        //                }

        //                #endregion
        //            }

        //            #endregion

        //            #region PAGE BREAK LOGIC

        //            if (pageBreakColumns.Count > 0)
        //            {
        //                #region firstRun set breaks;

        //                if (firstPageBreakRun)
        //                {
        //                    pageBreakCurrent.AddRange(pageBreakColumns.Select(ctrlColumn => reader[ctrlColumn.SqlColumnName].ToString()));
        //                    firstPageBreakRun = false;
        //                }

        //                #endregion

        //                #region flush rows

        //                for (var i = 0; i <= pageBreakCurrent.Count - 1; i++)
        //                {
        //                    if (pageBreakCurrent[i] == reader[pageBreakColumns.ElementAt(i).SqlColumnName].ToString())
        //                    {
        //                        continue;
        //                    }

        //                    string tableName = string.Empty;

        //                    for (var k = pageBreakCurrent.Count - 1; k >= 0; k--)
        //                    {
        //                        tableName += $"{pageBreakCurrent[k]}";
        //                        //if (ds.Tables.Contains($"{pageBreakCurrent[k]}"))
        //                        //{
        //                        //    ds.Tables[$"{pageBreakCurrent[k]}"].Merge(dt);
        //                        //    dt.Clear();
        //                        //}
        //                        //else
        //                        //{

        //                        //}

        //                        pageBreakCurrent[k] = reader[pageBreakColumns.ElementAt(k).SqlColumnName].ToString();
        //                    }
        //                    var dt_copy = new DataTable(tableName);
        //                    dt_copy = dt.Copy();
        //                    dt_copy.TableName = tableName;
        //                    if (ds.Tables.Contains(tableName))
        //                    {
        //                        ds.Tables[tableName].Merge(dt_copy);
        //                    }
        //                    else
        //                    {
        //                        ds.Tables.Add(dt_copy);
        //                    }
        //                    //This needs to be dt.Rows.Clear instead of dt.Clear.
        //                    //dt.Clear will also clear out the values in the controlBreakRows array that keeps the running totals of the subtotals & need to persist 
        //                    dt.Rows.Clear();

        //                }

        //                #endregion
        //            }

        //            #endregion
        //            //NOTE 12/5/18: ems_report_column has both columns dontprintrepeatingvalues & dontprintrepeatingvalueskey.  Don't know the difference.
        //            //              So be aware there are 2 different repeating changed columns & collection objects in this code (keyChanged vs valueChanged)
        //            //              keyChanged is used to supress repeating values, valueChanged is used for including the numberic value in subtotals

        //            //check if the repeatingValuesKey has changed. if changed, this controlls whether we print repeating values or not.
        //            //var keyChanged = repeatingValuesBreakKey != null
        //            //    ? !Equals(prevRow[repeatingValuesBreakKey], reader[repeatingValuesBreakKey])
        //            //    : false;
        //            var keyChanged = repeatingValuesBreakKey != null && !Equals(prevRow[repeatingValuesBreakKey], reader[repeatingValuesBreakKey]);
        //            var isNewControlBreak = false;
        //            foreach (string cbColName in controlBreakColumnList)
        //            {
        //                if (prevRow[cbColName].ToString() != reader[cbColName].ToString())
        //                {
        //                    isNewControlBreak = true;
        //                    break;
        //                }
        //            }

        //            foreach (DataColumn col in dt.Columns)
        //            {
        //                if (col.ColumnName == "issummary")
        //                {
        //                    row[col.ColumnName] = false;
        //                    continue;
        //                }

        //                var value = reader[col.ColumnName] == DBNull.Value ? "" : reader[col.ColumnName].ToString();
        //                try
        //                {
        //                    var valueChanged = repeatingValuesColumn != null && !Equals(prevRow[col.ColumnName], reader[col.ColumnName].ToString());

        //                    // Accumulators
        //                    if (subTotalColumns.Contains(col.ColumnName) && (valueChanged || keyChanged || isNewControlBreak))
        //                    {
        //                        foreach (var t in controlBreakRows)
        //                        {
        //                            t[col.ColumnName] = t[col.ColumnName].ToString().Length > 0
        //                                ? (decimal.Parse(t[col.ColumnName].ToString()) + decimal.Parse(value)).ToString()
        //                                : value;
        //                        }

        //                        grandTotalRow[col.ColumnName] = grandTotalRow[col.ColumnName].ToString().Length > 0
        //                            ? (decimal.Parse(grandTotalRow[col.ColumnName].ToString()) + decimal.Parse(value)).ToString(CultureInfo.InvariantCulture)
        //                            : value;
        //                    }
        //                    if (repeatingValuesColumn.ContainsKey(col.ColumnName)) // if we do not print repeating values
        //                    {
        //                        row[col.ColumnName] = !Equals(prevRow[col.ColumnName], value) || keyChanged || isNewControlBreak ? value : "";
        //                        prevRow[col.ColumnName] = value;
        //                    }
        //                    else
        //                        row[col.ColumnName] = value;
        //                }
        //                catch
        //                {
        //                    row[col.ColumnName] = value;
        //                    if (repeatingValuesColumn.ContainsKey(col.ColumnName))
        //                        prevRow[col.ColumnName] = value;
        //                }
        //            }
        //            if (!result.ReportSupport.BlnSummaryOnly)
        //            {
        //                dt.Rows.Add(row);
        //            }

        //            rowCount++;
        //        }
        //        else
        //            break;
        //    }

        //    if (hasGrouping)
        //    {
        //        if (!dt.Columns.Contains(controlBreakColumns.First().SqlColumnName)) return ds;

        //        var groupedRows = dt.AsEnumerable()
        //                .GroupBy(row => row.Field<string>(controlBreakColumns.First().SqlColumnName));
        //        //.Select(x => x.CopyToDataTable());
        //        foreach (var grp in groupedRows)
        //        {
        //            var grpDt = dt.Clone();
        //            grpDt.TableName = grp.Key;
        //            foreach (var row in grp)
        //            {
        //                grpDt.ImportRow(row);
        //            }
        //            try
        //            {
        //                ds.Tables.Add(grpDt);
        //            }
        //            catch (System.Data.DuplicateNameException)
        //            {
        //                ds.Tables[grpDt.TableName].Merge(grpDt);
        //            }
        //        }
        //        return ds;
        //    }

        //    if (!hasAccumulators)
        //    {
        //        ds.Tables.Add(dt);
        //        return ds;
        //    }

        //    if (controlBreakCurrent.Count > 0)
        //    {
        //        for (var i = controlBreakCurrent.Count - 1; i >= 0; i--)
        //        {
        //            controlBreakRows[i][0] = $"{controlBreakCurrent[i]} Total";
        //            controlBreakRows[i]["isSummary"] = true;
        //            dt.Rows.Add(controlBreakRows[i]);
        //        }
        //    }

        //    if (hasAccumulators)
        //    {
        //        //add one last row (the grand totals)
        //        // need to copy grandTotal as new row for dt. 
        //        var dt_copy = new DataTable();
        //        dt_copy = dt.Copy();
        //        grandTotalRow[0] = "Grand Totals";
        //        dt_copy.Rows.Add(grandTotalRow.ItemArray);

        //        ds.Tables.Add(dt_copy);
        //        dt.Clear();
        //    }

        //    //this would add the grand totals as a new table, but this functionality was not liked by business :(
        //    //grandTotalTable.Rows.Add(grandTotalRow);
        //    //ds.Tables.Add(grandTotalTable);

        //    return ds;
        //}


        [Trace]
        private void UseFractionalSharesPrecision(int companyId, ReportResult result, int roleId)
        {

            Dictionary<String, String> precisionCol = result.ColumnInformation
                .Where(x => x.UseFractionalSharePrecision == "Y")
                .ToSafeDictionary(x => x.SqlColumnName.ToLower(), x => x.ColumnTypeCode, x => x.SqlColumnName != null);

            int maxPrecision = 0;
            if ((roleId == (int)RoleEnum.ESPP_Plan_Admin) || (roleId == (int)RoleEnum.ESPP_REPORTS_ONLY))
            {
                var plans = context.ESPP_RNDG_AND_PRCSN.Where(x => x.ESPP_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId);
                maxPrecision = plans.Any() ? plans.Max(x => x.PRECISION).ToInt() : 0;
            }
            else
            {
                var plans = context.BS__EMS_STOCK_OPTION_PLANS.Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId);
                maxPrecision = plans.Any() ? plans.Max(x => x.SHAREPRECISION).ToInt() : 0;
            }

            foreach (KeyValuePair<string, string> kvp in precisionCol)
            {
                ReportColumnInformation rci = result.ColumnInformation.Where(x => x.SqlColumnName.ToLower() == kvp.Key).FirstOrDefault();
                rci.ColumnTypeCode = "dec" + maxPrecision.ToString();
            }
        }

        //DEPRECIATED METHOD REPLAED WITH ABOVE METHOD - BY SHRAVAN FOR NEW INTERACTIVE REPORT
        //private DataSet SafeLoad(IDataReader reader, ReportResult result)
        //{
        //    int maxRecords = 200;
        //    int rowCount = 0;


        //    // 1. Build up dictionary with columns and datatype/precision on them.
        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    var columnType = result.ColumnInformation
        //                            .Where(x => x.AutoAdjustDecimalPlaces == "N" && x.ShowOnReport)
        //                            .ToSafeDictionary(x => x.SqlColumnName.ToLower(), x => x.ColumnTypeCode, x => x.SqlColumnName != null);

        //    // 2. extract column names that will be added to ColumnInformation and used to access the url param
        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    var linkUrlParams = result.ColumnInformation
        //        .Where(x => !String.IsNullOrEmpty(x.LinkUrlParam) && x.ShowOnReport).Select(x => x.LinkUrlParam).ToList();

        //    // exclude unnecessary columns execpt for columns that have link info, and there are so many unused columns
        //    // the columns in the linkUrlParams will be removed in the cshtml
        //    //BELOW LINE COMMENTED BY SHRAVAN TO SHOW ALL COLUMN ON INTERACTIVE REPORT AS PER DISCUSSION WITH SEAN
        //    //result.ColumnInformation =
        //    //    result.ColumnInformation.Where(x =>
        //    //           x.ShowOnReport || linkUrlParams.Contains(x.SqlColumnName.ToLower())).ToList();

        //    // this need to be fixed if later we have DontPrintRepeatingValuesKey greater than 1
        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    var repeatingValuesBreakKey =
        //        result.ColumnInformation.FirstOrDefault(x => x.DontPrintRepeatingValuesKey != null && x.ShowOnReport)?
        //            .SqlColumnName.ToLower();

        //    // 3. Build up break control information
        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    var controlBreakColumns =
        //        result.ColumnInformation.Where(x => x.ControlBreakLevel > 0 && x.ShowOnReport).OrderBy(x => x.ControlBreakLevel).ToList();
        //    List<string> controlBreakColumnList = new List<string>();
        //    foreach (ReportColumnInformation rci in controlBreakColumns)
        //    {
        //        controlBreakColumnList.Add(rci.SqlColumnName);
        //    }

        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    var pageBreakColumns =
        //        result.ColumnInformation.Where(x => x.PageBreak == "Y" && x.ShowOnReport).ToList();

        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    var subTotalColumns =
        //        result.ColumnInformation.Where(x => x.SubTotalFlag == "Y" && x.ShowOnReport)
        //            .Select(x => x.SqlColumnName.ToLower())
        //            .ToArray();
        //    var firstControlBreakRun = true;
        //    var firstPageBreakRun = true;

        //    // 4. Build up new Data Table
        //    var dt = new DataTable(result.Report.ReportCode);
        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    result.ColumnInformation.Where(x => x.ShowOnReport).ToList().ForEach(x => dt.Columns.Add(x.SqlColumnName.ToLower(), typeof(string)));
        //    // add the link url params to the dt.Columns so that it can be used to fetch the data in the reader
        //    foreach (var linkUrlParam in linkUrlParams)
        //    {
        //        dt.Columns.Add(linkUrlParam.ToLower(), typeof(string));
        //    }
        //    dt.Columns.Add("issummary", typeof(bool));

        //    //5. don't repeat values
        //    //(x.ShowOnReport) CONDITION ADDED BY SHRAVAN
        //    var repeatingValuesColumn =
        //        result.ColumnInformation.Where(x => x.DontPrintRepeatingValues && x.ShowOnReport)
        //            .ToDictionary(x => x.SqlColumnName.ToLower(), x => x.DontPrintRepeatingValues);
        //    var prevRow = dt.NewRow();

        //    var grandTotalTable = new DataTable("Grand Totals");
        //    grandTotalTable = dt.Copy();
        //    grandTotalTable.TableName = "Grand Totals";
        //    var grandTotalRow = grandTotalTable.NewRow();
        //    grandTotalRow["issummary"] = true;

        //    var controlBreakCurrent = new List<string>();
        //    var controlBreakRows = controlBreakColumns.Select(ctrlColumn => dt.NewRow()).ToList();

        //    var pageBreakCurrent = new List<string>();

        //    var hasAccumulators = subTotalColumns.Length > 0;
        //    var hasGrouping = controlBreakColumns.Count == 1 && subTotalColumns.Length < 1;

        //    // Final DataSet
        //    var ds = new DataSet();

        //    // 5. Loop through reader
        //    while (reader.Read())
        //    {
        //        //Below if condition added by Shravan for max 200 rows for interactive report
        //        if (rowCount < maxRecords)
        //        {
        //            var row = dt.NewRow();

        //            #region ACCUMULATOR LOGIC

        //            if (hasAccumulators)
        //            {
        //                #region firstRun set breaks;

        //                if (firstControlBreakRun)
        //                {
        //                    controlBreakCurrent.AddRange(controlBreakColumns.Select(ctrlColumn => reader[ctrlColumn.SqlColumnName].ToString()));
        //                    firstControlBreakRun = false;
        //                }

        //                #endregion

        //                #region flush rows

        //                for (var i = 0; i <= controlBreakCurrent.Count - 1; i++)
        //                {
        //                    if (controlBreakCurrent[i] == reader[controlBreakColumns.ElementAt(i).SqlColumnName].ToString())
        //                    {
        //                        continue;
        //                    }

        //                    for (var k = controlBreakCurrent.Count - 1; k >= i; k--)
        //                    {
        //                        // add row to table
        //                        controlBreakRows[k][0] = $"{controlBreakCurrent[k]} Total";
        //                        controlBreakRows[k]["isSummary"] = true;
        //                        dt.Rows.Add(controlBreakRows[k]);

        //                        // clear up control breaks
        //                        controlBreakRows[k] = dt.NewRow();
        //                        controlBreakCurrent[k] = reader[controlBreakColumns.ElementAt(k).SqlColumnName].ToString();
        //                    }
        //                }

        //                #endregion
        //            }

        //            #endregion

        //            #region PAGE BREAK LOGIC

        //            if (pageBreakColumns.Count > 0)
        //            {
        //                #region firstRun set breaks;

        //                if (firstPageBreakRun)
        //                {
        //                    pageBreakCurrent.AddRange(pageBreakColumns.Select(ctrlColumn => reader[ctrlColumn.SqlColumnName].ToString()));
        //                    firstPageBreakRun = false;
        //                }

        //                #endregion

        //                #region flush rows

        //                for (var i = 0; i <= pageBreakCurrent.Count - 1; i++)
        //                {
        //                    if (pageBreakCurrent[i] == reader[pageBreakColumns.ElementAt(i).SqlColumnName].ToString())
        //                    {
        //                        continue;
        //                    }

        //                    string tableName = string.Empty;

        //                    for (var k = pageBreakCurrent.Count - 1; k >= 0; k--)
        //                    {
        //                        tableName += $"{pageBreakCurrent[k]}";
        //                        //if (ds.Tables.Contains($"{pageBreakCurrent[k]}"))
        //                        //{
        //                        //    ds.Tables[$"{pageBreakCurrent[k]}"].Merge(dt);
        //                        //    dt.Clear();
        //                        //}
        //                        //else
        //                        //{

        //                        //}

        //                        pageBreakCurrent[k] = reader[pageBreakColumns.ElementAt(k).SqlColumnName].ToString();
        //                    }
        //                    var dt_copy = new DataTable(tableName);
        //                    dt_copy = dt.Copy();
        //                    dt_copy.TableName = tableName;
        //                    if (ds.Tables.Contains(tableName))
        //                    {
        //                        ds.Tables[tableName].Merge(dt_copy);
        //                    }
        //                    else
        //                    {
        //                        ds.Tables.Add(dt_copy);
        //                    }
        //                    //This needs to be dt.Rows.Clear instead of dt.Clear.
        //                    //dt.Clear will also clear out the values in the controlBreakRows array that keeps the running totals of the subtotals & need to persist 
        //                    dt.Rows.Clear();

        //                }

        //                #endregion
        //            }

        //            #endregion
        //            //NOTE 12/5/18: ems_report_column has both columns dontprintrepeatingvalues & dontprintrepeatingvalueskey.  Don't know the difference.
        //            //              So be aware there are 2 different repeating changed columns & collection objects in this code (keyChanged vs valueChanged)
        //            //              keyChanged is used to supress repeating values, valueChanged is used for including the numberic value in subtotals

        //            //check if the repeatingValuesKey has changed. if changed, this controlls whether we print repeating values or not.
        //            //var keyChanged = repeatingValuesBreakKey != null
        //            //    ? !Equals(prevRow[repeatingValuesBreakKey], reader[repeatingValuesBreakKey])
        //            //    : false;
        //            var keyChanged = repeatingValuesBreakKey != null && !Equals(prevRow[repeatingValuesBreakKey], reader[repeatingValuesBreakKey]);
        //            var isNewControlBreak = false;
        //            foreach (string cbColName in controlBreakColumnList)
        //            {
        //                if (prevRow[cbColName].ToString() != reader[cbColName].ToString())
        //                {
        //                    isNewControlBreak = true;
        //                    break;
        //                }
        //            }

        //            foreach (DataColumn col in dt.Columns)
        //            {
        //                if (col.ColumnName == "issummary")
        //                {
        //                    row[col.ColumnName] = false;
        //                    continue;
        //                }

        //                var value = reader[col.ColumnName] == DBNull.Value ? "" : reader[col.ColumnName].ToString();
        //                try
        //                {
        //                    var valueChanged = repeatingValuesColumn != null && !Equals(prevRow[col.ColumnName], reader[col.ColumnName].ToString());

        //                    // Accumulators
        //                    if (subTotalColumns.Contains(col.ColumnName) && (valueChanged || keyChanged || isNewControlBreak))
        //                    {
        //                        foreach (var t in controlBreakRows)
        //                        {
        //                            t[col.ColumnName] = t[col.ColumnName].ToString().Length > 0
        //                                ? (decimal.Parse(t[col.ColumnName].ToString()) + decimal.Parse(value)).ToString()
        //                                : value;
        //                        }

        //                        grandTotalRow[col.ColumnName] = grandTotalRow[col.ColumnName].ToString().Length > 0
        //                            ? (decimal.Parse(grandTotalRow[col.ColumnName].ToString()) + decimal.Parse(value)).ToString(CultureInfo.InvariantCulture)
        //                            : value;
        //                    }
        //                    if (repeatingValuesColumn.ContainsKey(col.ColumnName)) // if we do not print repeating values
        //                    {
        //                        row[col.ColumnName] = !Equals(prevRow[col.ColumnName], value) || keyChanged || isNewControlBreak ? value : "";
        //                        prevRow[col.ColumnName] = value;
        //                    }
        //                    else
        //                        row[col.ColumnName] = value;
        //                }
        //                catch
        //                {
        //                    row[col.ColumnName] = value;
        //                    if (repeatingValuesColumn.ContainsKey(col.ColumnName))
        //                        prevRow[col.ColumnName] = value;
        //                }
        //            }
        //            if (!result.ReportSupport.BlnSummaryOnly)
        //            {
        //                dt.Rows.Add(row);
        //            }

        //            rowCount++;
        //        }
        //        else
        //            break;
        //    }

        //    if (hasGrouping)
        //    {
        //        if (!dt.Columns.Contains(controlBreakColumns.First().SqlColumnName)) return ds;

        //        var groupedRows = dt.AsEnumerable()
        //                .GroupBy(row => row.Field<string>(controlBreakColumns.First().SqlColumnName));
        //        //.Select(x => x.CopyToDataTable());
        //        foreach (var grp in groupedRows)
        //        {
        //            var grpDt = dt.Clone();
        //            grpDt.TableName = grp.Key;
        //            foreach (var row in grp)
        //            {
        //                grpDt.ImportRow(row);
        //            }
        //            try
        //            {
        //                ds.Tables.Add(grpDt);
        //            }
        //            catch (System.Data.DuplicateNameException)
        //            {
        //                ds.Tables[grpDt.TableName].Merge(grpDt);
        //            }
        //        }
        //        return ds;
        //    }

        //    if (!hasAccumulators)
        //    {
        //        ds.Tables.Add(dt);
        //        return ds;
        //    }

        //    if (controlBreakCurrent.Count > 0)
        //    {
        //        for (var i = controlBreakCurrent.Count - 1; i >= 0; i--)
        //        {
        //            controlBreakRows[i][0] = $"{controlBreakCurrent[i]} Total";
        //            controlBreakRows[i]["isSummary"] = true;
        //            dt.Rows.Add(controlBreakRows[i]);
        //        }
        //    }

        //    if (hasAccumulators)
        //    {
        //        //add one last row (the grand totals)
        //        // need to copy grandTotal as new row for dt. 
        //        var dt_copy = new DataTable();
        //        dt_copy = dt.Copy();
        //        grandTotalRow[0] = "Grand Totals";
        //        dt_copy.Rows.Add(grandTotalRow.ItemArray);

        //        ds.Tables.Add(dt_copy);
        //        dt.Clear();
        //    }

        //    //this would add the grand totals as a new table, but this functionality was not liked by business :(
        //    //grandTotalTable.Rows.Add(grandTotalRow);
        //    //ds.Tables.Add(grandTotalTable);

        //    return ds;
        //}

        /// <summary>
        /// DEPRECATED AS THE GROUPING WILL BE DONE ON THE UI
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        [Trace]
        private List<DataTable> SafeLoadWithGrouping(IDataReader reader, ReportResult result)
        {
            // 1. Dictionary with columns names and datatype/precision for formatting
            var columnType = result.ColumnInformation
                                    .Where(x => x.AutoAdjustDecimalPlaces == "N")
                                    .ToSafeDictionary(x => x.SqlColumnName.ToLower(), x => x.ColumnTypeCode, x => x.SqlColumnName != null);

            // 2. Dictionary with information regarding HYPERLINKS in the table
            var linkUrls = result.ColumnInformation.Where(x => !String.IsNullOrEmpty(x.LinkUrl))
                                    .ToDictionary(
                                        column => column.SqlColumnName,
                    column =>
                        new Tuple<string, string, string>(column.LinkUrl, column.LinkUrlParam, column.LinkUrlXmlParam));

            // 3. Build up new DataTable that will hold the reader information
            var dt = new DataTable(result.Report.ReportCode);
            result.ColumnInformation.ForEach(x => dt.Columns.Add(x.SqlColumnName, typeof(string)));

            // 4. Build up DataTable with Reader, need to format data coming in from DB.
            // Formatting of data is the sole reason why we need to loop through the reader instead of just doing dt.Fill(reader)
            while (reader.Read())
            {
                var row = dt.NewRow();
                foreach (DataColumn col in dt.Columns)
                {
                    var value = reader[col.ColumnName] == DBNull.Value ? "" : reader[col.ColumnName].ToString();
                    try
                    {
                        // Format as TXT, DECIMAL, CURRENCY, SSN, OR DATE
                        if (!String.IsNullOrWhiteSpace(value) && columnType.ContainsKey(col.ColumnName.ToLower()))
                        {
                            var dataInfo = columnType[col.ColumnName.ToLower()];
                            value = dataInfo == "tex" ? value : value.GetFormattedValue(dataInfo);
                        }
                        // Format as URL
                        if (linkUrls.ContainsKey(col.ColumnName))
                        {
                            var linkUrlTuple = linkUrls[col.ColumnName];
                            // IMPLEMENT AS LINK
                            var linkValue = $"<a href='#'>{value}</a>";
                            value = linkValue;
                        }
                        row[col.ColumnName] = value;
                    }
                    catch
                    {
                        row[col.ColumnName] = value;
                    }
                }
                dt.Rows.Add(row);
            }

            // 5. Group and build DataSet
            // as of 10//11/16 there are few reports that have a ControlBreakLevel !NULL and PageBreak => Y. 
            // This is possibly an issue so I am grabbing the first that matches the query and breaking on it.
            var tableBreak =
                result.ColumnInformation.First(x => x.PageBreak == "Y" && x.ControlBreakLevel != null).SqlColumnName;
            if (!dt.Columns.Contains(tableBreak)) return new List<DataTable>();

            var dataTables = new List<DataTable>();
            var groupedRows = dt.AsEnumerable().GroupBy(row => row.Field<string>(tableBreak));
            foreach (var grp in groupedRows)
            {
                var asDt = grp.CopyToDataTable();
                asDt.TableName = grp.Key;
                dataTables.Add(asDt);
            }
            return dataTables;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        [Trace]
        private DataTable SimpleSafeLoad(IDataReader reader, ReportResult result)
        {
            // 1. Dictionary with columns names and datatype/precision for formatting
            var columnType = result.ColumnInformation
                                    .Where(x => x.AutoAdjustDecimalPlaces == "N")
                                    .ToSafeDictionary(x => x.SqlColumnName.ToLower(), x => x.ColumnTypeCode, x => x.SqlColumnName != null);

            // 2. Dictionary with information regarding HYPERLINKS in the table
            var linkUrls = result.ColumnInformation.Where(x => !String.IsNullOrEmpty(x.LinkUrl))
                                    .ToDictionary(
                                        column => column.SqlColumnName,
                    column =>
                        new Tuple<string, string, string>(column.LinkUrl, column.LinkUrlParam, column.LinkUrlXmlParam));

            // 3. Build up new DataTable that will hold the reader information
            var dt = new DataTable(result.Report.ReportCode);
            result.ColumnInformation.ForEach(x => dt.Columns.Add(x.SqlColumnName.ToLower(), typeof(string)));
            dt.Columns.Add("IsSummary", typeof(bool));

            // 4. Build up DataTable with Reader, need to format data coming in from DB.
            // Formatting of data is the sole reason why we need to loop through the reader instead of just doing dt.Fill(reader)
            while (reader.Read())
            {
                var row = dt.NewRow();

                foreach (DataColumn col in dt.Columns)
                {
                    if (col.ColumnName == "IsSummary")
                    {
                        row[col.ColumnName] = false;
                        continue;
                    }
                    var value = reader[col.ColumnName] == DBNull.Value ? "" : reader[col.ColumnName].ToString();
                    try
                    {
                        // Format as TXT, DECIMAL, CURRENCY, SSN, OR DATE
                        if (!String.IsNullOrWhiteSpace(value) && columnType.ContainsKey(col.ColumnName.ToLower()))
                        {
                            var dataInfo = columnType[col.ColumnName.ToLower()];
                            value = dataInfo == "tex" ? value : value.GetFormattedValue(dataInfo);
                        }
                        // Format as URL
                        if (linkUrls.ContainsKey(col.ColumnName))
                        {
                            var linkUrlTuple = linkUrls[col.ColumnName];
                            // IMPLEMENT AS LINK
                            var linkValue = $"<a href='#'>{value}</a>";
                            value = linkValue;
                        }

                        row[col.ColumnName] = value;
                    }
                    catch
                    {
                        row[col.ColumnName] = value;
                    }
                }
                dt.Rows.Add(row);
            }
            return dt;
        }


        /// <summary>
        /// Utility to crypt a string through ORACLE
        /// </summary>
        /// <param name="inStr"></param>
        /// <returns></returns>
        [Transaction]
        public string GetCrypt(string inStr)
        {
            var sql = "SELECT CRYPT(:STR) as outStr from DUAL";
            var conn = context.Database.Connection as OracleConnection;
            using (var cmd = new OracleCommand(sql, conn))
            {
                cmd.Parameters.Add(":STR", OracleDbType.Varchar2).Value = inStr;
                return Convert.ToString(cmd.ExecuteScalar());
            }
        }

        //Below method added/replaced by Shravan 4-Oct-18 for saving interactive report customization
        /// <summary>
        /// 
        /// </summary>
        /// <param name="customReport"></param>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>

        [Transaction]
        public ISaveResult SaveCustomInteractiveReport(CustomInteractiveReport customReport, int companyId, int userId, int roleId)
        {
            var result = new SaveResult();

            //If IsCreateNew is true then 0, it means record/json data already exists in EMS_REPORT, but we need to update it with new data.
            //elese we have to create a new report and also insert customization json in EMS_REPORT
            if (customReport.IsCreateNew)
            {
                var parameters = BuildParametersForCustomInteractiveReport(customReport, companyId, userId, roleId);

                try
                {
                    context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_CUSTOM_REPORT.SP_SAVE_CUSTOM_REPORT(" +
                                                         "P_COMPANYID => :P_COMPANYID, " +
                                                         "P_ROLEID => :P_ROLEID, " +
                                                        "P_USERID => :P_USERID, " +
                                                        "P_REPORTTITLE => :P_REPORTTITLE, " +
                                                        "P_REPORTCODE => :P_REPORTCODE, " +
                                                        "P_CATEGORYID => :P_CATEGORYID, " +
                                                        "P_SUBCATEGORYID => :P_SUBCATEGORYID, " +
                                                        "P_REPORTFROMCODE => :P_REPORTFROMCODE, " +
                                                        "P_INTERACTIVEDATA => :P_INTERACTIVEDATA, " +
                                                        "p_CAPANALYTICSRELATIVE => :P_CAPANALYTICSRELATIVE" +
                                                        ");" +
                                                        "END;", parameters);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error saving params into temp table: {ExceptionMessage}", ex.Message);
                    result.Errors.Add(ex.Message);
                }
            }
            else
            {
                var emsReport = context.EMS_REPORTS.FirstOrDefault(x => x.REPORTCODE == customReport.ReportCode);
                if (emsReport != null)
                {
                    emsReport.INTERACTIVEDATA = customReport.InteractiveJSON;
                    emsReport.REPORTTITLE = customReport.ReportTitle;
                    emsReport.REPORTNAME = customReport.ReportTitle;
                    emsReport.SUBCATEGORYID = customReport.ReportSubCategory;
                }

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error updating custom interactive report: {ExceptionMessage}", ex.Message);
                    result.Errors.Add("Database error during save operation.");
                }
            }
            return result;
        }

        [Transaction]
        public ISaveResult SaveCustomInteractiveReportV1(CustomInteractiveReport customReport, int companyId, int userId, int roleId)
        {
            var parameters = BuildParametersForCustomInteractiveReportV1(customReport, companyId, userId, roleId);
            var result = new SaveResult();
            try
            {
                context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_CUSTOM_REPORT.SP_SAVE_CUSTOM_REPORTV1(" +
                                                   "P_COMPANYID => :P_COMPANYID, " +
                                                   "P_ROLEID => :P_ROLEID, " +
                                                   "P_USERID => :P_USERID, " +
                                                   "P_REPORTTITLE => :P_REPORTTITLE, " +
                                                   "P_REPORTCODE => :P_REPORTCODE, " +
                                                   "P_CATEGORYID => :P_CATEGORYID, " +
                                                   "P_SUBCATEGORYID => :P_SUBCATEGORYID, " +
                                                   "P_REPORTFROMCODE => :P_REPORTFROMCODE" +
                                                   ");" +
                                                   "END;", parameters);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error saving params into temp table: {ExceptionMessage}", ex.Message);
                result.Errors.Add(ex.Message);
            }
            return result;
        }
        //Below method commented by Shravan 4-Oct-18 and replaced with above method
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="customReport"></param>
        ///// <param name="companyId"></param>
        ///// <param name="roleId"></param>
        ///// <returns></returns>
        //public ISaveResult SaveCustomInteractiveReport(CustomInteractiveReport customReport, int companyId, int userId)
        //{
        //    var parameters = BuildParametersForCustomInteractiveReport(customReport, companyId, userId);
        //    var result = new SaveResult();
        //    try
        //    {
        //        context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_CUSTOM_REPORT.SP_SAVE_CUSTOM_REPORT(" +
        //                                           "P_COMPANYID => :P_COMPANYID, " +
        //                                           "P_USERID => :P_USERID, " +
        //                                           "P_REPORTTITLE => :P_REPORTTITLE, " +
        //                                           "P_REPORTCODE => :P_REPORTCODE, " +
        //                                           "P_CATEGORYID => :P_CATEGORYID, " +
        //                                           "P_SUBCATEGORYID => :P_SUBCATEGORYID, " +
        //                                           "P_REPORTFROMCODE => :P_REPORTFROMCODE" +
        //                                           ");" +
        //                                           "END;", parameters);
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(ex, "Error saving params into temp table: {ExceptionMessage}", ex.Message);
        //        result.Errors.Add(ex.Message);
        //    }
        //    return result;
        //}

        internal class FilterLookupContainer
        {
            internal string Key { get; set; }
            internal string Value { get; set; }
        }

        [Trace]
        private ReportResult RunVBReport(ReportResult result, string sessionId, int userId, int companyId,
            string reportResponseFormat)
        {

            using (var ctx = context.Database.Connection)
            {
                if (result.Report.ReportCode == "ACT_PARTSTMt_EX")
                {
                    ReportParameter rp = new ReportParameter("BrokerId", companyId.ToString(), paramId: companyId);
                    result.ReportParameters.Add(rp);
                }
                ctx.Open();

                #region SAVING INTO EMS_REPORT_XML_PARAMS

                CreateNewEvent(sessionId, "E_View in browser button click", result.Report.ReportCode, userId,
                    result.Conditions);
                SaveReportParameters(result.ReportParameters, sessionId, result.Report.ReportCode, result.Report);
                CreateNewEvent(sessionId, "E_report filters saved", result.Report.ReportCode, userId);

                #endregion


                result.Report.ReportParametersOnCsv =
                    context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.REPORTPARAMETERSONCSV ??
                    "None";

                IVBRepository vbReport;
                switch (result.Report.ReportCode)
                {
                    //case "CAP003":
                    //    vbReport = new StockLedgerRepository();
                    //break;
                    case "CAP002":
                        vbReport = new CapitalizationSummaryRepository();
                        break;
                    case "CAP001":
                        vbReport = new OwnershipPercentRepository();
                        break;
                    //                    case "LEG003":
                    //                        throw new NotImplementedException();
                    case "LEG001":
                        vbReport = new Rule701SummaryRepository();
                        break;
                    case "Part_Summary":
                        vbReport = new ParticipantSummaryRepository();
                        break;
                    case "ACT_PARTSTMT_COMP":
                        vbReport = new PortfolioStatementRepository();
                        break;
                    case "ACT_PARTSTMT_RS":
                        vbReport = new RSTransactionStatementRepository();
                        break;
                    case "ACT_PARTSTMt_EX":
                        vbReport = new ExerciseStatementRepository();
                        break;
                    default:
                        throw new NotImplementedException(
                            "VB Report either needs to be removed from VB report list or needs to be implemented");
                }
                var ds = vbReport.GetReportData(context, result);
                result.ReportData = JsonConvert.SerializeObject(ds, Formatting.Indented);

                // handling csv or txt case
                if (reportResponseFormat.Equals("csv") || reportResponseFormat.Equals("txt"))
                {
                    string delimiter = reportResponseFormat.Equals("csv") ? "," : "\t";
                    var emsReport = context.EMS_REPORTS.First(x => x.REPORTCODE == result.Report.ReportCode);

                    if (emsReport == null)
                    {
                        result.Errors.Add("Report not found!");
                        return result;
                    }
                    result.Report.Name = emsReport.REPORTNAME;
                    result.Report.Title = emsReport.REPORTTITLE;
                    result.Report.Description = emsReport.REPORTDESCRIPTION;
                    result.Report.ReportType = "standard";
                    result.Report.CsvFileName = $"{emsReport.REPORTCODE.Trim().ToLower().ToTitleCase()}.csv";
                    result.Report.TxtFileName = $"{emsReport.REPORTCODE.Trim().ToLower().ToTitleCase()}.txt";

                    switch (result.Report.ReportCode)
                    {
                        //case "CAP003":
                        //    result.StringData = getStockLedgerFileString(result, delimiter);
                        //    result.Report.CsvFileName = "StockLedger.csv";
                        //    result.Report.TxtFileName = "StockLedger.txt";
                        //    break;
                        case "CAP001":
                            result.StringData = getOwnershipPercentFileString(result, delimiter);
                            result.Report.CsvFileName = "OwnershipPercentReport.csv";
                            result.Report.TxtFileName = "OwnershipPercentReport.txt";
                            break;
                        case "Part_Summary":
                            result.StringData = getPartSummaryFileString(result, delimiter, result.Report.ReportFromDate,
                                result.Report.ReportToDate, companyId);
                            result.Report.CsvFileName = "ParticipantSummary.csv";
                            result.Report.TxtFileName = "ParticipantSummary.txt";
                            break;
                        case "ACT_PARTSTMt_EX":
                            result.StringData = getExerciseStmtFileString(result, delimiter,
                                result.Report.ReportFromDate, result.Report.ReportToDate, result.Report.CompanyName,
                                result.Report.ReportCode);
                            result.Report.CsvFileName = "ExerciseStatement.csv";
                            result.Report.TxtFileName = "ExerciseStatement.txt";
                            break;
                        default:
                            throw new InvalidOperationException("Unexpected error.");
                    }

                    switch (result.Report.ReportParametersOnCsv.ToLower())
                    {
                        case "top":
                            result.StringData = ReportParametersForHeader(result, delimiter) + result.StringData;
                            break;
                        case "bottom":
                            result.StringData = result.StringData + ReportParametersForHeader(result, delimiter);
                            break;
                    }

                }
                ctx.Close();
            }
            return result;
        }

        [Trace]
        private string getExerciseStmtFileString(ReportResult model, string delimiter, string reportFromDate,
            string reportToDate, string companyname, string reportcode)
        {
            // build csv headers
            var dataSetFromJSON = JsonConvert.DeserializeObject<DataSet>(model.ReportData).Copy();
            var txtLine = new StringBuilder();
            txtLine.Append("Exercise Statement Report");
            txtLine.AppendLine();
            txtLine.Append("Company: " + companyname);
            txtLine.AppendLine();
            txtLine.Append("Run Date: " + DateTime.Now.ToShortDateString());
            txtLine.AppendLine();
            txtLine.Append("Date Range: " + reportFromDate + " - " + reportToDate);
            txtLine.AppendLine();
            DataTable dtExercise = dataSetFromJSON.Tables["GET_EXERCISES"];
            DataTable dtHeaderInfo = dataSetFromJSON.Tables["GET_HEADER_INFO"];
            DataTable dtPartInfo = dataSetFromJSON.Tables["GET_PARTICIPANT_INFO"];
            DataTable dtOptInfo = dataSetFromJSON.Tables["GET_OPT_GRANT_INFO"];
            DataTable dtTransInfo = dataSetFromJSON.Tables["GET_EX_TRANSACTION_INFO"];
            DataTable dtTaxInfo = dataSetFromJSON.Tables["GET_EX_TAX_DETAILS"];
            DataTable dtSettlementInfo = dataSetFromJSON.Tables["GET_EX_SETTLEMENT"];

            int equityholderid;
            int exerciseid;
            foreach (DataRow dr in dtExercise.Rows)
            {
                equityholderid = dr["equityHolderId"].ToInt();
                exerciseid = dr["exerciseId"].ToInt();

                DataRow[] eqhrow = dtHeaderInfo.Select("equityholderid = " + equityholderid);
                //.Rows.Cast<DataRow>().Where(row => row.Field<int>("equityHolderId") == equityholderid).ToList();
                var Headerinforow = new StringBuilder();
                Headerinforow.Append("Report Run: " + DateTime.Now.ToShortDateString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(companyname);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(reportcode);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Employer ID: " + eqhrow[0]["Taxid"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Company Phone: " + eqhrow[0]["phone"].ToString());

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(eqhrow[0]["addressline1"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(eqhrow[0]["fax"].ToString());

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(eqhrow[0]["addressline2"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(eqhrow[0]["city"].ToString() + " " + eqhrow[0]["state"].ToString() + " " +
                                     eqhrow[0]["zipcode"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(eqhrow[0]["country"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Exercise Statement");
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(reportFromDate + " - " + reportToDate);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(eqhrow[0]["EQUITYHOLDERNAME"].ToString());

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(eqhrow[0]["equityholdercode"].ToString());

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(eqhrow[0]["addr"].ToString());

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append("Participant Information:");
                DataRow[] particpantrow = dtPartInfo.Select("equityholderid = " + equityholderid);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append("Subsidiary");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Section");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Branch / Location");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Department");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Work Location");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Home Country");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Host Country");
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(particpantrow[0]["Subsidiary"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(particpantrow[0]["Section"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(particpantrow[0]["Branch"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(particpantrow[0]["Department"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(particpantrow[0]["WorkLocation"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(particpantrow[0]["HomeCountry"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(particpantrow[0]["HostCountry"].ToString());
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append("Grant Information:");
                DataRow[] Grantrow = dtOptInfo.Select("exerciseid = " + exerciseid);
                var OptionType = Grantrow[0]["optiontypecode"].ToString();

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append("Plan Name");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Grant Number");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Award Label");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Grant Type");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Grant Date");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Grant Price Per Share");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Granted Shares");
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(Grantrow[0]["stockoptionplanname"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(Grantrow[0]["grantnumber"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(Grantrow[0]["awardlabels"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(Grantrow[0]["optiontypecode"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(Grantrow[0], "grantdate", ReportHelper.DisplayType.Date));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(Grantrow[0]["grantprice"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(Grantrow[0]["sharesgranted"].ToString());
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append("Transaction Information:");
                DataRow[] Transactionrow = dtTransInfo.Select("exerciseid = " + exerciseid);
                var aggregategrantcost = Transactionrow[0]["aggregategrantcost"].ToDecimal();

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append("Exercise Date");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Exercise Sequence No.");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Exercise Type");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Exercise Shares");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Total Gran Price");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("FMV for Exercise Date");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Taxable Gain FMV");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Ordinary Income");
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(ReportHelper.GetDisplay(Transactionrow[0], "exercisedate",
                    ReportHelper.DisplayType.Date));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(Transactionrow[0]["exercisesequenceno"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(Transactionrow[0]["exercisetype"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(Transactionrow[0]["sharesexercised"].ToDecimal());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(Transactionrow[0]["aggregategrantcost"].ToDecimal());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(Transactionrow[0]["exercisedateFMV"].ToDecimal());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(Transactionrow[0], "taxablegainFMV",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(Transactionrow[0], "taxablegain",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append("Tax Details:");
                decimal totaltaxes = 0;
                decimal totaltaxesnoadditional = 0;

                if (dtTaxInfo.Rows.Count > 0)
                {
                    DataRow[] Taxrow = dtTaxInfo.Select("exerciseid = " + exerciseid);
                    txtLine.Append(Headerinforow);
                    txtLine.AppendLine();
                    Headerinforow.Clear();

                    if (Taxrow.Length > 0)
                    {
                        Headerinforow.Append(delimiter);
                        Headerinforow.Append("Tax Type");
                        Headerinforow.Append(delimiter);
                        Headerinforow.Append("Withholding %");
                        Headerinforow.Append(delimiter);
                        Headerinforow.Append("Additional Tax Amount");
                        Headerinforow.Append(delimiter);
                        Headerinforow.Append("Tax Withholding Amount");
                        Headerinforow.Append(delimiter);
                        Headerinforow.Append(delimiter);
                        Headerinforow.Append("Capped");

                        txtLine.Append(Headerinforow);
                        txtLine.AppendLine();
                        Headerinforow.Clear();

                        foreach (var row in Taxrow)
                        {
                            totaltaxes = row["totaltaxes"].ToDecimal();
                            totaltaxesnoadditional = row["totaltaxesnoadditional"].ToDecimal();

                            Headerinforow.Append(delimiter);
                            Headerinforow.Append(row["itemname"].ToString());
                            Headerinforow.Append(delimiter);
                            Headerinforow.Append(row["withholdingpercent"].ToString());
                            Headerinforow.Append(delimiter);
                            Headerinforow.Append(ReportHelper.GetDisplay(row, "additionaltax",
                                ReportHelper.DisplayType.Currency));
                            Headerinforow.Append(delimiter);
                            Headerinforow.Append(ReportHelper.GetDisplay(row, "taxwithholdingamount",
                                ReportHelper.DisplayType.Currency));
                            Headerinforow.Append(delimiter);
                            Headerinforow.Append(delimiter);
                            Headerinforow.Append(row["withholdingpercent"].ToString());

                            txtLine.Append(Headerinforow);
                            txtLine.AppendLine();
                            Headerinforow.Clear();
                        }
                    }
                }
                Headerinforow.Append("Settlement:");
                DataRow[] SettlementInfo = dtSettlementInfo.Select("exerciseid = " + exerciseid);

                var total = totaltaxesnoadditional + aggregategrantcost;
                var totalcashpayment = SettlementInfo[0]["GR_CashPayment"].ToDecimal() +
                                       SettlementInfo[0]["TAX_CashPayment"].ToDecimal();
                var grandtotal = SettlementInfo[0]["GR_CashPayment"].ToDecimal() +
                                 SettlementInfo[0]["TAX_CashPayment"].ToDecimal() +
                                 SettlementInfo[0]["TotalShareValue"].ToDecimal() +
                                 SettlementInfo[0]["TotalResidual"].ToDecimal();
                var distribtotal = SettlementInfo[0]["ExerciseBalance"].ToDecimal() +
                                   SettlementInfo[0]["SwapSurLeftOver"].ToDecimal();

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append("Amount Owed to Company");
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append("Grant Price Payment");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Total Tax Owed");
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                if (OptionType == "CSAR" || OptionType.ToString() == "SSAR")
                {
                    Headerinforow.Append("N/A");
                    Headerinforow.Append(delimiter);
                }
                else
                {
                    Headerinforow.Append(aggregategrantcost);
                    Headerinforow.Append(delimiter);
                }
                Headerinforow.Append(delimiter);
                Headerinforow.Append(totaltaxesnoadditional);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(totaltaxes);
                Headerinforow.Append(delimiter);
                Headerinforow.Append("  Amount Owed");
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append("Payment to Company:");
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append("Cash Payment Amount");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Cash Payment Type");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Share Payment Amount");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Share Payment Type");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Share Payment FMV");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Value of Shares");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Fractional Shares Residual Paid");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Total Payment to Company");

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append("Grant Price");
                Headerinforow.Append(delimiter);
                if (OptionType == "CSAR" || OptionType.ToString() == "SSAR")
                {
                    Headerinforow.Append("N/A");
                    Headerinforow.Append(delimiter);
                    Headerinforow.Append(delimiter);
                }
                else
                {
                    Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "GR_CashPayment",
                        ReportHelper.DisplayType.Currency));
                    Headerinforow.Append(delimiter);
                    Headerinforow.Append(SettlementInfo[0]["GR_CashPayment"].ToString());
                    Headerinforow.Append(delimiter);

                }
                Headerinforow.Append(SettlementInfo[0]["GR_SharePayment"].ToInt());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(SettlementInfo[0]["GR_SharePaymentType"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "GR_SharePaymentFMV",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append("--");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("--");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("--");

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append("Taxes");
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "TAX_CashPayment",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(SettlementInfo[0]["TAX_CashPaymentType"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "TAX_SharePayment",
                    ReportHelper.DisplayType.Integer));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(SettlementInfo[0]["TAX_SharePaymentType"].ToString());
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "TAX_SharePaymentFMV",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append("--");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("--");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("--");

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append("Total");
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(totalcashpayment, ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "SharePaymentTotal",
                    ReportHelper.DisplayType.Integer));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "TotalShareValue",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "TotalResidual",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(grandtotal, ReportHelper.DisplayType.Currency));

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append("Other Payments:");
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append("Broker Fees");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Commission");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("SEC Fee");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Transaction Fees");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Shipping & Handling Fee");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Other Fees");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Total Transaction Cost");

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "BrokerFees",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "Commission",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "SecFee",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "TransactionFees",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "ShippingAndHandlingFees",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "OtherFees",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "OtherPayments",
                    ReportHelper.DisplayType.Currency));

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append("Distribution to Participant:");
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append("Cash Distribution ");
                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Amount Distributed");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Value Per Share");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Underlying Shares");

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Cash Distribution:");
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "CSARSettle",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "SARFMV",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "SharesExercised",
                    ReportHelper.DisplayType.Currency));

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Cash Proceeds-Exercised Shares Sold:");
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "NetProceeds",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "TradePrice",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "ExSharesSold",
                    ReportHelper.DisplayType.Integer));

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Cash Proceeds-Other Shares Sold:");
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "CashFromAccount",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "OtherSharesPrice",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "OtherSharesSold",
                    ReportHelper.DisplayType.Integer));

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Fractional Share Residual Distributed:");
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "TotalResidualPaid",
                    ReportHelper.DisplayType.Currency));
                Headerinforow.Append(delimiter);
                Headerinforow.Append("N/A");
                Headerinforow.Append(delimiter);
                Headerinforow.Append("N/A");

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append("Share Distribution:");
                Headerinforow.Append(delimiter);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Exercise Balance:");
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "ExerciseBalance",
                    ReportHelper.DisplayType.Integer));

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Swap Surrender Left-Over:");
                Headerinforow.Append(delimiter);
                Headerinforow.Append(ReportHelper.GetDisplay(SettlementInfo[0], "SwapSurLeftOver",
                    ReportHelper.DisplayType.Integer));

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                Headerinforow.Append(delimiter);
                Headerinforow.Append(delimiter);
                Headerinforow.Append("Total Shares Distributed:");
                Headerinforow.Append(delimiter);
                Headerinforow.Append(distribtotal);

                txtLine.Append(Headerinforow);
                txtLine.AppendLine();
                Headerinforow.Clear();

                txtLine.AppendLine();
                txtLine.AppendLine();

            }
            return txtLine.ToString();
        }

        [Trace]
        private string getPartSummaryFileString(ReportResult model, string delimiter, string reportFromDate,
            string reportToDate, int companyId)
        {
            // get company name
            var company = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                x.COMPANYNAME
            }).FirstOrDefault();
            // build csv headers
            var dataSetFromJSON = JsonConvert.DeserializeObject<DataSet>(model.ReportData).Copy();
            var txtLine = new StringBuilder();
            txtLine.Append("Participant Summary Report");
            txtLine.AppendLine();
            txtLine.Append("Company: " + company.COMPANYNAME);
            txtLine.AppendLine();
            txtLine.Append("Run Date: " + DateTime.Now.ToShortDateString());
            txtLine.AppendLine();
            txtLine.Append("Date Range: " + reportFromDate + " - " +
                           reportToDate);
            txtLine.AppendLine();
            var columnNames = new List<string>
            {
                "Name",
                "Address1",
                "Address2",
                "Address3",
                "Address4",
                "City",
                "DistrictOrRegion",
                "StateOrProvince",
                "PostalCode",
                "CountryCode",
                "EquityholderID",
                "EmployeeType",
                "HireDate",
                "HireStatus",
                "SuspendVestUponTerm",
                "Relationship",
                "TermDate",
                "Type",
                "Activity Type",
                "Award Type",
                "Grant/Exercise Date",
                "Grant Number",
                "Shares Granted",
                "Grant Price",
                "Vested Balance",
                "Share Balance",
                "Shares Forfeited",
                "Last Date To Exercise",
                "RS Award Number",
                "Shares Awarded",
                "FMV At Award",
                "Purchase Price",
                "Shares Vested",
                "Shares Forfeited",
                "Unvested",
                "PIU Shares Repurchased",
                "Shares Exercised",
                "Exercise Cost",
                "Market Price @ Exercise",
                "Exercise Gain",
                "Comments",
                "Convertible Debt Id",
                "Issue Date",
                "Principal Invested",
                "Interest Accrued",
                "Estimated Conversion Price",
                "Estimated Conversion Shares",
                "Discount Percentage",
                "Converted"
            };


            txtLine.Append(columnNames[0]);
            for (int i = 1, m = columnNames.Count; i < m; i++)
            {
                txtLine.Append(delimiter);
                txtLine.Append(columnNames[i]);
            }
            txtLine.AppendLine();

            foreach (DataTable dt in dataSetFromJSON.Tables)
            {
                if (dt.Rows.Count != 0)
                {
                    // Organize grants and exercises, organization is options[grantid] = {awards with exercise info}
                    // There's always at least one row with the grantinfo, each row may also correspond to an exercise if the exercise info is populated (sharesExercised is a good check)
                    var options = new Dictionary<string, List<DataRow>>();
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["awardTable"].ToString() != "O")
                        {
                            continue;
                        }

                        var awardId = row["awardId"].ToString();
                        if (!options.ContainsKey(awardId))
                        {
                            options.Add(awardId, new List<DataRow>());
                        }
                        options[awardId].Add(row);
                    }

                    // Just grab all RS since they have no exercises that may need to be shown
                    var rsAwards = dt.Rows.Cast<DataRow>().Where(row => row.Field<string>("awardTable") == "R").ToList();

                    var convertibleDebt = dt.Rows.Cast<DataRow>().Where(row => row.Field<string>("awardTable") == "C").ToList();

                    var safe = dt.Rows.Cast<DataRow>().Where(row => row.Field<string>("awardTable") == "F").ToList();


                    // Print out the participant's information
                    var participantRow = dt.Rows[0];
                    var partInfoRow = new StringBuilder();
                    partInfoRow.Append(participantRow.Field<string>("name").Replace(delimiter, " "));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append(StringToFileCell(participantRow.Field<string>("addressline1"), delimiter));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append(StringToFileCell(participantRow.Field<string>("addressline2"), delimiter));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append(StringToFileCell(participantRow.Field<string>("addressline3"), delimiter));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append(StringToFileCell(participantRow.Field<string>("addressline4"), delimiter));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append(StringToFileCell(participantRow.Field<string>("city"), delimiter));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append(StringToFileCell(participantRow.Field<string>("districtorregion"), delimiter));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append(StringToFileCell(participantRow.Field<string>("stateorprovincecode"), delimiter));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append(StringToFileCell(participantRow.Field<string>("postalcode"), delimiter));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append(StringToFileCell(participantRow.Field<string>("countrycode"), delimiter));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append(StringToFileCell(participantRow.Field<string>("equityholdercode"), delimiter));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append(StringToFileCell(participantRow.Field<string>("employeetype"), delimiter));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append((ReportHelper.GetDisplay(participantRow, "hiredate", ReportHelper.DisplayType.Date)));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append(participantRow.Field<string>("employeestatus"));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append(participantRow.Field<string>("suspendvestuponterm"));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append(participantRow.Field<string>("relationshiptocompany"));
                    partInfoRow.Append(delimiter);
                    partInfoRow.Append((ReportHelper.GetDisplay(participantRow, "termDate", ReportHelper.DisplayType.Date)));
                    partInfoRow.Append(delimiter);

                    if (options.Count > 0)
                    {
                        foreach (var optionData in options.Values)
                        {
                            // First print out the grant info (stored on all rows but we're using the first row since it's guaranteed to be there)
                            var optionRow = optionData.First();
                            var optionInfoRow = new StringBuilder();
                            optionInfoRow.Append("OptionSAR");
                            optionInfoRow.Append(delimiter);
                            optionInfoRow.Append("Award");
                            optionInfoRow.Append(delimiter);
                            optionInfoRow.Append(optionRow.Field<string>("awardtype"));
                            optionInfoRow.Append(delimiter);
                            optionInfoRow.Append((ReportHelper.GetDisplay(optionRow, "awarddate", ReportHelper.DisplayType.Date)));
                            optionInfoRow.Append(delimiter);
                            optionInfoRow.Append(StringToFileCell(optionRow.Field<string>("awardnumber"), delimiter));
                            optionInfoRow.Append(delimiter);
                            optionInfoRow.Append(optionRow["sharesawarded"]);
                            optionInfoRow.Append(delimiter);
                            optionInfoRow.Append(optionRow["grantprice"]);
                            optionInfoRow.Append(delimiter);
                            optionInfoRow.Append(optionRow["sharesvested"]);
                            optionInfoRow.Append(delimiter);
                            optionInfoRow.Append(optionRow["sharebalance"]);
                            optionInfoRow.Append(delimiter);
                            optionInfoRow.Append(optionRow["sharesforfeited"]);
                            optionInfoRow.Append(delimiter);
                            optionInfoRow.Append((ReportHelper.GetDisplay(optionRow, "lastdatetoexercise", ReportHelper.DisplayType.Date)));
                            optionInfoRow.Append(delimiter);

                            // skip rs columns, add delimiter 7 times
                            optionInfoRow.Append(CellSkipper(delimiter, 8));

                            optionInfoRow.Append(optionRow["sharesexercised"]);
                            optionInfoRow.Append(CellSkipper(delimiter, 4));
                            optionInfoRow.Append(StringToFileCell(optionRow.Field<string>("awardcomment"), delimiter));
                            optionInfoRow.AppendLine();

                            txtLine.Append(partInfoRow).Append(optionInfoRow);


                            // Any that have exercise info should be printed out as exercises
                            foreach (DataRow dr in optionData)
                            {
                                var exerciseInfoRow = new StringBuilder();

                                if (dr["exercisedate"] != DBNull.Value)
                                {
                                    exerciseInfoRow.Append("OptionSAR");
                                    exerciseInfoRow.Append(delimiter);
                                    exerciseInfoRow.Append("Exercise");
                                    exerciseInfoRow.Append(delimiter);
                                    exerciseInfoRow.Append(dr.Field<string>("awardtype"));
                                    exerciseInfoRow.Append(delimiter);
                                    exerciseInfoRow.Append(
                                        (ReportHelper.GetDisplay(dr, "exercisedate", ReportHelper.DisplayType.Date)));
                                    exerciseInfoRow.Append(delimiter);
                                    exerciseInfoRow.Append(StringToFileCell(dr.Field<string>("awardnumber"), delimiter));
                                    exerciseInfoRow.Append(delimiter);
                                    exerciseInfoRow.Append(delimiter); // skip Shares Granted
                                    exerciseInfoRow.Append(dr["grantprice"]);
                                    exerciseInfoRow.Append(delimiter);
                                    exerciseInfoRow.Append(CellSkipper(delimiter, 12)); // skip more
                                    exerciseInfoRow.Append(dr["exerciseshares"]);
                                    exerciseInfoRow.Append(delimiter);
                                    exerciseInfoRow.Append(dr["exercisecost"]);
                                    exerciseInfoRow.Append(delimiter);
                                    exerciseInfoRow.Append(dr["marketprice"]);
                                    exerciseInfoRow.Append(delimiter);
                                    exerciseInfoRow.Append(dr["gain"]);
                                    exerciseInfoRow.Append(delimiter);
                                    exerciseInfoRow.Append(StringToFileCell(dr.Field<string>("exercisecomment"), delimiter));

                                    // skip seed capital, loop 8 times
                                    exerciseInfoRow.Append(CellSkipper(delimiter, 8));

                                    exerciseInfoRow.AppendLine();
                                    txtLine.Append(partInfoRow).Append(exerciseInfoRow);
                                }
                            }
                        }
                    }

                    // Print out the RS awards
                    if (rsAwards.Count > 0)
                    {
                        foreach (var rs in rsAwards)
                        {
                            var rsInfoRow = new StringBuilder();

                            rsInfoRow.Append("RestrictedStock");
                            rsInfoRow.Append(delimiter);
                            rsInfoRow.Append("Award");
                            rsInfoRow.Append(delimiter);
                            rsInfoRow.Append(rs.Field<string>("awardtype"));
                            rsInfoRow.Append(delimiter);
                            rsInfoRow.Append((ReportHelper.GetDisplay(rs, "awardDate", ReportHelper.DisplayType.Date)));
                            rsInfoRow.Append(delimiter);

                            // skip option columns, loop 7 times
                            rsInfoRow.Append(CellSkipper(delimiter, 7));
                            rsInfoRow.Append(StringToFileCell(rs.Field<string>("awardnumber"), delimiter));
                            rsInfoRow.Append(delimiter);
                            rsInfoRow.Append(rs["sharesawarded"]);
                            rsInfoRow.Append(delimiter);
                            rsInfoRow.Append(rs["marketPriceAtAward"]);
                            rsInfoRow.Append(delimiter);
                            rsInfoRow.Append(rs["purchaseprice"]);
                            rsInfoRow.Append(delimiter);
                            rsInfoRow.Append(rs["sharesvested"]);
                            rsInfoRow.Append(delimiter);
                            rsInfoRow.Append(rs["sharesforfeited"]);
                            rsInfoRow.Append(delimiter);
                            rsInfoRow.Append(rs["unvested"]);
                            rsInfoRow.Append(delimiter);
                            rsInfoRow.Append(rs["piusharesrepurchased"]);
                            rsInfoRow.Append(delimiter);
                            // skip exercise columns, loop 4 times
                            rsInfoRow.Append(CellSkipper(delimiter, 4));
                            rsInfoRow.Append(StringToFileCell(rs.Field<string>("awardcomment"), delimiter));

                            // skip seed capital, loop 8 times
                            rsInfoRow.Append(CellSkipper(delimiter, 8));

                            rsInfoRow.AppendLine();

                            txtLine.Append(partInfoRow).Append(rsInfoRow);
                        }
                    }

                    if (convertibleDebt.Count > 0)
                    {
                        foreach (var cd in convertibleDebt)
                        {
                            var debtInfoRow = new StringBuilder();

                            debtInfoRow.Append("ConvertibleStock");
                            debtInfoRow.Append(delimiter);

                            // skip option & rs columns, loop 21 times
                            debtInfoRow.Append(CellSkipper(delimiter, 21));
                            debtInfoRow.Append(delimiter);
                            debtInfoRow.Append(cd["convertibledebtid"]);
                            debtInfoRow.Append(delimiter);
                            debtInfoRow.Append((ReportHelper.GetDisplay(cd, "issuedate", ReportHelper.DisplayType.Date)));
                            debtInfoRow.Append(delimiter);
                            debtInfoRow.Append(cd["principalinvested"]);
                            debtInfoRow.Append(delimiter);
                            debtInfoRow.Append(cd["interestaccrued"]);
                            debtInfoRow.Append(delimiter);
                            debtInfoRow.Append(cd["estimatedconversionprice"]);
                            debtInfoRow.Append(delimiter);
                            debtInfoRow.Append(cd["estimatedconversionshares"]);
                            debtInfoRow.Append(delimiter);
                            debtInfoRow.Append(cd["discountpercentage"]);
                            debtInfoRow.Append(delimiter);
                            debtInfoRow.Append(cd.Field<string>("converted"));
                            debtInfoRow.Append(delimiter);
                            debtInfoRow.AppendLine();

                            txtLine.Append(partInfoRow).Append(debtInfoRow);
                        }
                    }

                    if (safe.Count > 0)
                    {
                        foreach (var s in safe)
                        {
                            var safeInfoRow = new StringBuilder();

                            safeInfoRow.Append("SAFE");
                            safeInfoRow.Append(delimiter);

                            // skip option & rs columns, loop 21 times
                            safeInfoRow.Append(CellSkipper(delimiter, 21));
                            safeInfoRow.Append(delimiter);
                            safeInfoRow.Append(s["convertibledebtid"]);
                            safeInfoRow.Append(delimiter);
                            safeInfoRow.Append((ReportHelper.GetDisplay(s, "issuedate", ReportHelper.DisplayType.Date)));
                            safeInfoRow.Append(delimiter);
                            safeInfoRow.Append(s["principalinvested"]);
                            safeInfoRow.Append(delimiter);
                            // skip interest accrued column
                            safeInfoRow.Append(delimiter);
                            safeInfoRow.Append(s["estimatedconversionprice"]);
                            safeInfoRow.Append(delimiter);
                            safeInfoRow.Append(s["estimatedconversionshares"]);
                            safeInfoRow.Append(delimiter);
                            safeInfoRow.Append(s["discountpercentage"]);
                            safeInfoRow.Append(delimiter);
                            safeInfoRow.Append(s.Field<string>("converted"));
                            safeInfoRow.Append(delimiter);
                            safeInfoRow.AppendLine();

                            txtLine.Append(partInfoRow).Append(safeInfoRow);
                        }
                    }
                }
            }
            return txtLine.ToString();

        }

        [Trace]
        private string CellSkipper(string delimiter, int times)
        {
            var skipper = new StringBuilder();
            for (var i = 0; i < times; i++)
            {
                skipper.Append(delimiter);
            }
            return skipper.ToString();
        }

        /// <summary>
        /// Turn a string into a file cell output
        /// </summary>
        /// <param name="str">String to output</param>
        /// <param name="delimiter">delimiter used</param>
        /// <returns>The CSV cell formatted string</returns>
        [Trace]
        private string StringToFileCell(string str, string delimiter = ",")
        {
            if (str == null) return "";
            if (delimiter == "\t") return str; // if it is txt, don't format

            bool mustQuote = (str.Contains(",") || str.Contains("\"") || str.Contains("\r") || str.Contains("\n"));
            if (mustQuote)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("\"");
                foreach (char nextChar in str)
                {
                    sb.Append(nextChar);
                    if (nextChar == '"')
                        sb.Append("\"");
                }
                sb.Append("\"");
                return sb.ToString();
            }

            return str;
        }

        [Trace]
        private string getStockLedgerFileString(ReportResult model, string delimiter)
        {
            // build csv headers
            var dataSetFromJSON = JsonConvert.DeserializeObject<DataSet>(model.ReportData).Copy();
            var txtLine = new StringBuilder();
            var columnNames = new List<string>  {"Certificate Number", "Date Issued", "ID", "Registered Name", "Shares Issued", "Status",
                                                    "Activity Date", "Number of Shares", "Registered Name", "Certificate Number" };
            //var column = new Dictionary<string, string> { { "origcert", "center" }, { "OrigIssueDate", "right" }, { "ID", "center" }, { "OrigRegisteredName", "center" }, { "OrigShares", "right" }, { "Status", "center" }, { "CancellationDate", "right" }, { "NewShares", "right" }, { "NewRegisterredName", "center" }, { "NewCert", "center" } };
            var column = new List<string> { "origcert", "OrigIssueDate", "ID", "OrigRegisteredName", "OrigShares", "Status", "CancellationDate", "NewShares", "NewRegisterredName", "NewCert" };
            txtLine.Append(columnNames[0]);
            for (int i = 1, m = columnNames.Count; i < m; i++)
            {
                txtLine.Append(delimiter);
                txtLine.Append(columnNames[i]);
            }
            txtLine.AppendLine();

            foreach (DataTable dt in dataSetFromJSON.Tables)
            {
                foreach (DataRow dr in dt.Rows)
                {

                    var rowString = new StringBuilder();
                    foreach (var col in column)
                    {
                        var cellData = dr[col];
                        var trimmedStr = cellData.ToString().Trim();
                        if (col == "OrigShares" || col == "NewShares")
                        {
                            if (!string.IsNullOrEmpty(trimmedStr))
                            {
                                rowString.Append(trimmedStr.Replace(",", "").ToDecimal()); // to remove number format, eg. 123,99 --> 12399
                            }
                        }
                        else
                        {
                            rowString.Append(StringToFileCell(trimmedStr, delimiter));
                        }
                        rowString.Append(delimiter);
                    }
                    char[] charsToTrim = { ',' };
                    var finalString = rowString.ToString().TrimEnd().TrimEnd(charsToTrim);
                    txtLine.Append(finalString);
                    txtLine.AppendLine();

                }
            }
            return txtLine.ToString();
        }

        [Trace]
        private string getOwnershipPercentFileString(ReportResult model, string delimiter)
        {
            // build csv headers
            var txtLine = new StringBuilder();

            var summaryLevelObj = model.ReportParameters.FirstOrDefault(x => x.ParamCode == "SummaryLevel");
            var summaryLevel = summaryLevelObj == null ? "name" : summaryLevelObj.ParamValue.ToLower();
            var dataSetFromJSON = JsonConvert.DeserializeObject<DataSet>(model.ReportData).Copy();
            var columnHeadings = new List<string>();
            switch (summaryLevel)
            {
                case "groupdetail":
                    columnHeadings.Add("Securityholder Group");
                    columnHeadings.Add("Securityholder Category");
                    columnHeadings.Add("Stock Owner");
                    columnHeadings.Add("Owner ID");

                    txtLine.Append("Securityholder Group");
                    txtLine.Append(delimiter);
                    txtLine.Append("Securityholder Category");
                    txtLine.Append(delimiter);
                    txtLine.Append("Stock Owner");
                    txtLine.Append(delimiter);
                    txtLine.Append("Owner ID");
                    txtLine.Append(delimiter);
                    break;
                case "name":
                    columnHeadings.Add("Stock Owner");
                    columnHeadings.Add("Owner ID");
                    columnHeadings.Add("Securityholder Group");
                    columnHeadings.Add("Securityholder Category");

                    txtLine.Append("Stock Owner");
                    txtLine.Append(delimiter);
                    txtLine.Append("Owner ID");
                    txtLine.Append(delimiter);
                    txtLine.Append("Securityholder Group");
                    txtLine.Append(delimiter);
                    txtLine.Append("Securityholder Category");
                    txtLine.Append(delimiter);
                    break;
                case "group":
                    columnHeadings.Add("Securityholder Group");

                    txtLine.Append("Securityholder Group");
                    txtLine.Append(delimiter);
                    break;
                case "category":
                    columnHeadings.Add("Securityholder Category");

                    txtLine.Append("Securityholder Category");
                    txtLine.Append(delimiter);
                    break;
                default:
                    columnHeadings.Add("Owner ID");

                    txtLine.Append("Owner ID");
                    txtLine.Append(delimiter);
                    break;
            }

            var securityNames = new List<string>();
            foreach (DataRow row in dataSetFromJSON.Tables[1].Rows)
            {
                var securityName = row.Field<string>("securityname");
                if (!securityNames.Contains(securityName))
                {
                    securityNames.Add(securityName);
                }
            }

            foreach (string securityName in securityNames)
            {
                columnHeadings.Add(securityName);
                txtLine.Append("\"" + securityName + "\"");
                txtLine.Append(delimiter);
            }

            //add the rest of the headers
            columnHeadings.Add("Fully Diluted Total");

            txtLine.Append("Fully Diluted Total");
            txtLine.Append(delimiter);

            columnHeadings.Add("Percent");
            txtLine.Append("Percent");

            // Add address fields for Owner Name report option

            string[] addressFields = { "AddressLine1", "AddressLine2", "AddressLine3", "DistrictOrRegion", "City", "StateOrProvinceCode", "PostalCode", "CountryCode",
                                        "WorkAddress1", "WorkAddress2", "WorkAddress3", "WorkDistrictOrRegion", "WorkCity", "WorkState", "WorkZip", "WorkCountryCode" };

            if (summaryLevel == "name")
            {
                foreach (string addressField in addressFields)
                {
                    txtLine.Append(delimiter);
                    columnHeadings.Add(addressField);
                    txtLine.Append(addressField);
                }
            }

            txtLine.AppendLine();

            // Go through all the "stock owners" and sum up their holdings
            // The organization here is ["owner name"] -> ["security name"] -> (share count, percent)
            var allOwners = new Dictionary<string, Dictionary<string, DataRow>>();
            foreach (DataRow row in dataSetFromJSON.Tables[0].Rows)
            {

                var ownerName = string.Empty;
                switch (summaryLevel)
                {
                    case "group":
                        ownerName = row.Field<string>("securityholdergroup");
                        break;
                    case "category":
                        ownerName = row.Field<string>("securityholdercategory");
                        break;
                    default:
                        ownerName = row.Field<string>("owner") + row.Field<double>("equityholderid").ToString();
                        break;
                }
                //var ownerName = row.Field<string>("owner");
                var securityName = row.Field<string>("securityName");
                if (!allOwners.ContainsKey(ownerName))
                {
                    allOwners.Add(ownerName, new Dictionary<string, DataRow>());
                }

                if (!allOwners[ownerName].ContainsKey(securityName))
                {
                    allOwners[ownerName].Add(securityName, null);
                }

                allOwners[ownerName][securityName] = row;
            }
            var summations = new Dictionary<string, double>();
            var specifier = "G";
            foreach (var owner in allOwners.Values)
            {
                var totalShareCount = 0.0;
                foreach (var headingItem in columnHeadings.Select((headingVal, headingIndex) => new { headingIndex, headingVal }))
                {
                    var heading = headingItem.headingVal;
                    var headingIn = headingItem.headingIndex;
                    string cellValue = null;

                    switch (heading)
                    {
                        case "Percent":
                            double percentSummation;
                            try
                            {
                                percentSummation = owner.Values.First().Field<double>("ownershipPct");
                            }
                            catch
                            {
                                percentSummation = owner.Values.First().Field<double>("totalOwnerPct");
                            }
                            percentSummation = Math.Round(percentSummation * 100, 3);

                            cellValue = percentSummation.ToString("#,##0.000");
                            if (!summations.ContainsKey(heading))
                            {
                                summations.Add(heading, 0);
                            }
                            summations[heading] += percentSummation;
                            break;
                        case "Securityholder Group":
                            cellValue = owner.Values.First().Field<string>("securityHolderGroup");
                            break;
                        case "Securityholder Category":
                            cellValue = owner.Values.First().Field<string>("securityHolderCategory");
                            break;
                        case "Stock Owner":
                            cellValue = owner.Values.First().Field<string>("owner");
                            break;
                        case "Owner ID":
                            cellValue = owner.Values.First().Field<string>("equityHolderCode");
                            break;
                        case "Fully Diluted Total":
                            if (!summations.ContainsKey(heading))
                            {
                                summations.Add(heading, 0);
                            }
                            summations[heading] += totalShareCount;
                            cellValue = totalShareCount.ToString(specifier);
                            break;
                        default:
                            if (!addressFields.Contains(heading))
                            {
                                // Must be a security name
                                var shareValue = owner.ContainsKey(heading) ? owner[heading].Field<double>("totalshares") : 0;
                                totalShareCount += shareValue;
                                cellValue = shareValue.ToString(specifier);
                                if (!summations.ContainsKey(heading))
                                {
                                    summations.Add(heading, 0);
                                }
                                summations[heading] += shareValue;
                            }
                            else
                            {
                                // Address field for Owner Name report option
                                if (owner.Values.First().Table.Columns.Contains(heading))
                                {
                                    cellValue = owner.Values.First().Field<string>(heading);
                                }
                            }
                            break;
                    }
                    txtLine.Append(string.IsNullOrEmpty(cellValue) ? null : StringToFileCell(cellValue, delimiter));
                    if (headingIn < columnHeadings.Count - 1)
                    {
                        txtLine.Append(delimiter);
                    }
                }

                txtLine.AppendLine();
            }

            foreach (var item in columnHeadings.Select((value, index) => new { index, value }))
            {
                var heading = item.value;
                var curIndex = item.index;
                if (heading == columnHeadings.First())
                {
                    txtLine.Append("Total");
                }
                else
                {
                    var columnSum = "";
                    if (summations.ContainsKey(heading))
                    {
                        columnSum = Math.Round(summations[heading]).ToString(specifier);
                    }
                    txtLine.Append(columnSum);
                }
                if (curIndex < columnHeadings.Count - 1)
                {
                    txtLine.Append(delimiter);
                }
            }
            return txtLine.ToString();
        }

        [Trace]
        private bool IsReportBatchable(int companyId, string reportCode, int userId)
        {

            var p1 = new OracleParameter("p_companyid", companyId);
            var p2 = new OracleParameter("p_reportcode", reportCode);
            var p3 = new OracleParameter("p_userid", userId);

            var parameters = new object[] { p1, p2, p3 };

            var outReportFlag = context.Database.SqlQuery<string>(
                "SELECT PKG_EMS_REPORT_ENGINE.IsReportBatchable(p_companyid => :p_companyid,p_reportcode => :p_reportcode,p_userid => :p_userid)  from dual",
                parameters).FirstOrDefault();
            if (outReportFlag != null)
            {
                return outReportFlag.ToLower() == "y";
            }
            return false;
        }

        /// <summary>
        /// insert data into the xml parameter table
        /// </summary>
        /// <param name="code"></param>
        /// <param name="id"></param>
        /// <param name="value"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        [Trace]
        private void InsertXmlParams(string code, float? id, string value, DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            //sql
            var sql = new StringBuilder();
            sql.AppendLine(
                "insert into EMS_REPORT_XML_Params(PARAMCODE, PARAMID, PARAMVALUE, PARAMFROMDATE, PARAMTODATE) ");
            sql.AppendLine("Values(:PARAMCODE, :PARAMID, :PARAMVALUE, :PARAMFROMDATE, :PARAMTODATE)");

            //parameters
            var paramCode = new OracleParameter("PARAMCODE", OracleDbType.Varchar2, ParameterDirection.Input)
            {
                Value = code
            };
            var paramId = new OracleParameter("PARAMID", OracleDbType.Decimal, ParameterDirection.Input) { Value = id };
            var paramValue = new OracleParameter("PARAMVALUE", OracleDbType.Varchar2, ParameterDirection.Input)
            {
                Value = !string.IsNullOrEmpty(value) ? value : null
            };
            var paramFromDate = new OracleParameter("PARAMFROMDATE", OracleDbType.Date, ParameterDirection.Input)
            {
                Value = fromDate
            };
            var paramToDate = new OracleParameter("PARAMTODATE", OracleDbType.Date, ParameterDirection.Input)
            {
                Value = toDate
            };

            //execute
            context.Database.ExecuteSqlCommand(sql.ToString(), paramCode, paramId, paramValue, paramFromDate,
                paramToDate);
        }

        [Trace]
        private List<FormReportData> GetISOExercisesQuery(int equityHolderId, DateTime exFromDate, DateTime exToDate)
        {
            var entities = from ex in context.BS__EMS_STOCK_OPTION_EXERCISES
                           join g in context.BS__EMS_OPTION_GRANTS on ex.GRANTID equals g.GRANTID
                           where
                               g.EQUITYHOLDERID == equityHolderId &&
                               (ex.ISOEXERCISETAXEDASNQSOFLAG == null || ex.ISOEXERCISETAXEDASNQSOFLAG == "N") &&
                               ex.EXERCISEDATE >= exFromDate && ex.EXERCISEDATE <= exToDate && g.OPTIONTYPECODE == "I" &&
                               new[] { "T", "S", "F" }.Contains(ex.STATUS)
                           orderby ex.EXERCISEDATE, g.GRANTDATE, g.GRANTNUMBER
                           select new
                           {
                               ex.EXERCISEDATE,
                               ex.MARKETPRICE,
                               ex.SHARESEXERCISED,
                               g.GRANTPRICE,
                               g.GRANTDATE,
                               ex.EXERCISESEQUENCENO
                           };
            var formReportDataList = new List<FormReportData>();
            foreach (var entity in entities)
            {
                var formReportData = new FormReportData()
                {
                    ExerciseDate = entity.EXERCISEDATE,
                    MarketPrice = entity.MARKETPRICE,
                    ShareExercised = entity.SHARESEXERCISED,
                    GrantPrice = entity.GRANTPRICE.Value,
                    GrantDate = entity.GRANTDATE.Value,
                    ExerciseSequenceNo = entity.EXERCISESEQUENCENO
                };
                formReportDataList.Add(formReportData);
            }
            return formReportDataList;
        }

        [Trace]
        private List<FormReportData> GetESPPPurchasesQuery(int equityHolderId, DateTime exFromDate, DateTime exToDate)
        {
            var entities = (from t in context.ESPP_EMPLOYEE_TRANSACTIONS
                            join pp in context.ESPP_PURCHASE_PERIODS on t.PURCHASEPERIODID equals pp.PURCHASEPERIODID
                            join op in context.ESPP_OFFERING_PERIODS on pp.OFFERINGPERIODID equals op.OFFERINGPERIODID
                            join p in context.ESPP_PLANS on op.ESPPPLANID equals p.ESPPPLANID
                            join pu in context.ESPP_PURCHASES on t.PURCHASEID equals pu.PURCHASEID
                            join en in context.ESPP_EMPLOYEE_ENROLLMENTS on new { field1 = t.EQUITYHOLDERID.Value, field2 = op.OFFERINGPERIODID }
                                                                equals new { field1 = en.EQUITYHOLDERID, field2 = en.OFFERINGPERIODID }
                            where t.EQUITYHOLDERID == equityHolderId && t.TRANSACTIONTYPECODE == "PURCHASE"
                                && en.ENROLLMENTSTATUS == "Y" && t.TRANSACTIONDATE <= exToDate && t.TRANSACTIONDATE >= exFromDate
                                && en.ASOFDATE == context.ESPP_EMPLOYEE_ENROLLMENTS.Where(
                                    y => y.ENROLLMENTID == en.ENROLLMENTID && y.ENROLLMENTSTATUS == "Y"
                                    && y.ASOFDATE <= t.TRANSACTIONDATE).Max(y => y.ASOFDATE)
                            select new
                            {
                                en.ASOFDATE,
                                t.TRANSACTIONDATE,
                                en.FMVATGRANT,
                                t.PURCHASEPRICE,
                                t.TRANSACTIONSHARES,
                                p.PRICEBASISCODE,
                                op.DISCOUNTRATE,
                                pu.FMVONPURCHDATE,
                                t.PURCHASESEQNR
                            }).ToList().OrderByDescending(y => y.TRANSACTIONDATE);

            var formReportDataList = new List<FormReportData>();
            foreach (var entity in entities)
            {
                var formReportData = new FormReportData()
                {
                    GrantDate = entity.ASOFDATE,
                    ExerciseDate = entity.TRANSACTIONDATE,
                    GrantPrice = entity.FMVATGRANT.Value,
                    MarketPrice = entity.FMVONPURCHDATE.Value,
                    PurchasePrice = entity.PURCHASEPRICE.Value,
                    ShareExercised = entity.TRANSACTIONSHARES.Value,
                    ExerciseSequenceNo = entity.PURCHASESEQNR.Value
                };
                if (entity.PRICEBASISCODE == "L")
                    formReportData.LookBackEx = (entity.FMVATGRANT.Value * (100 - entity.DISCOUNTRATE.Value)) / 100;
                else
                    formReportData.LookBackEx = null;
                formReportDataList.Add(formReportData);
            }
            return formReportDataList;
        }

        [Trace]
        private void GenerateGrantMergeTable(int equityHolderId, int endYear)
        {
            var sql = @"begin pkg_ems_iso_3921.generategrantmergetable(in_equityholderid => :in_equityholderid,
                                           in_endyear => :in_endyear,
                                           in_isssnmasked => :in_isssnmasked);end;";
            var parameters = new[]
            {
                new OracleParameter("in_equityholderid", OracleDbType.Int32).Value = equityHolderId,
                new OracleParameter("in_endyear", OracleDbType.Date).Value = endYear,
                new OracleParameter("in_isssnmasked", OracleDbType.Date).Value = "N"
                // SOA and ESPP always set this to "N"
            };

            context.Database.ExecuteSqlCommand(sql, parameters);
        }

        [Trace]
        private string GetCurrencySymbol(int companyId)
        {
            var currencyValue = context.BS__LOOKUP_VALUES.Where(lv => lv.COMPANYID == companyId && lv.LOOKUPCATEGORYID == 24).Max(lv => lv.VALUE);
            // the following referred to CompanyRepository on how to get the currency options
            var currencyFormat =
                context.BS__LOOKUP_VALUES.Where(
                    x =>
                        x.COMPANYID == companyId && (x.LOOKUPCATEGORYID == 21) &&
                        x.VALUE == currencyValue && x.DESCRIPTION != null).Select(x => x.DESCRIPTION).FirstOrDefault();
            if (!String.IsNullOrEmpty(currencyFormat))
            {
                return currencyFormat.Substring(0, 1);
            }
            return "$";
        }

        [Trace]
        private bool HasAccess(int companyId, int roleId, int userId, string reportCode)
        {
            //update the object below to include userid when userid level control is implemented for ems_report_company
            return context.EMS_REPORT_COMPANY.Where(x => x.ROLEID == roleId
                                                 && (x.COMPANYID == 0 || x.COMPANYID == companyId)
                                                 && (x.USERID == 0 /*|| x.USERID== userId)*/)
                                                 && (x.REPORTCODE == reportCode)).Count() > 0;
        }

        #region New Report Builder

        [Transaction]
        public IEnumerable<ReportFilterItem> GetBuildableReports(int companyId, int roleId)
        {
            return context.EMS_REPORTS.Include(rep => rep.EMS_REPORT_COMPANY)
                .Where(rep => rep.BUILDABLE == "Y" && rep.EMS_REPORT_COMPANY.Any(repComp =>
                    repComp.COMPANYID == 0 || repComp.COMPANYID == companyId && repComp.ROLEID == roleId))
                .Select(rep => new ReportFilterItem { Id = rep.REPORTCODE, Value = rep.REPORTNAME }).ToList();
        }

        [Transaction]
        public ReportDetails GetReportDetails(int companyId, int roleId, string reportCode)
        {
            var reportDetails = new ReportDetails();

            var report = context.EMS_REPORTS
                .Include(o => o.EMS_REPORT_COMPANY)
                .Where(rep => rep.REPORTCODE == reportCode && rep.EMS_REPORT_COMPANY.Any(repComp => repComp.COMPANYID == 0 || repComp.COMPANYID == companyId && repComp.ROLEID == roleId))
                .FirstOrDefault();

            if (report == null)
                throw new Exception("Report not exists");

            reportDetails.ReportName = report.REPORTNAME;
            reportDetails.ReportTitle = report.REPORTTITLE;
            reportDetails.ReportCode = report.REPORTCODE;

            var reportColumns = context.EMS_REPORT_COLUMNS.Where(repComp => repComp.REPORTCODE == reportCode
                && repComp.HIDEINBUILDER == "N").ToList().OrderBy(o => o.COLUMNHEADING, new SemiNumericComparer()).ToList();

            reportDetails.AvailableColumns = reportColumns.Select(reportCol => new ReportColumnInformation
            {
                Id = reportCol.COLUMNID.ToInt(),
                ColumnHeading = reportCol.COLUMNHEADING,
                ShowOnReport = reportCol.SHOWONREPORT == "Y",
                ColumnOrder = reportCol.COLUMNORDER,
                SortOrder = reportCol.SORTORDER
            }).ToList();

            return reportDetails;
        }

        #endregion New Report Builder


        [Transaction]
        public string GenerateCapAnalyticsReportCode(string reportCode)
        {
            var seqNumber = context.Database.SqlQuery<decimal>("SELECT SEQ_EMS_CAPANALYTICS_REPORT.NEXTVAL FROM DUAL").FirstOrDefault();
            return reportCode + "_" + seqNumber.ToString();
        }

        [Transaction]
        public ISaveResult RunDundasReport(string sessionId, int roleId, int userId, int companyId, ReportType reportType, ReportFilterGraph filterGraph, string reportResponseFormat)
        {
            var result = new ReportResult
            {
                Report = new Report(roleId, userId, filterGraph.ReportCode, companyId, filterGraph.IsSummary,
                                    reportType, filterGraph.IsCustomBirt, filterGraph.IsBirtReport, reportResponseFormat)
                {
                    CompanyName =
                        context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.COMPANYNAME ?? "",
                    CurrencySymbol = GetCurrencySymbol(companyId)
                },
                ReportSupport = new ReportSupport("N")
                {
                    PrmAcctStandard = "Y",
                    PrmTwoClass = "Y",
                    BlnSummaryOnly = filterGraph.IsSummary,
                    StrReportCode = filterGraph.ReportCode
                }
            };

            result.BuildReportResultWithFilterGraphV1(filterGraph, companyId, validFilters: validFilters);

            using (var ctx = context.Database.Connection)
            {
                ctx.Open();

                #region SAVING INTO EMS_REPORT_XML_PARAMS

                CreateNewEvent(sessionId, "E_View in browser button click", filterGraph.ReportCode, userId,
                    result.Conditions);

                SaveReportFilters(result.ReportParameters, sessionId, result.Report.ReportCode, result.Report);

                CreateNewEvent(sessionId, "E_report filters saved", result.Report.ReportCode, userId);

                #endregion

                ctx.Close();
            }
            context.Dispose();

            return result;
        }

        //
        [Transaction]
        public List<Report> GetAllSymphonyReports(int companyId, int roleId, int userId)
        {
            var reports = QueryReports(companyId, roleId, userId, false, false, "", false);
            return reports.FindAll(x => x.SymphonyReportId != null);
        }

        /// <summary>
        /// This medthod is used to save data in ems_report_filters table & not in ems_report_xml_params table
        /// </summary>
        /// <param name="reportParameters"></param>
        /// <param name="sessionId"></param>
        /// <param name="reportCode"></param>
        /// <param name="report"></param>
        [Trace]
        private void SaveReportFilters(List<ReportParameter> reportParameters, string sessionId, string reportCode,
            Report report)
        {
            if (reportParameters == null)
                return;

            var existing =
                context.EMS_REPORT_FILTERS.Where(x => x.SESSIONID == sessionId && x.REPORTCODE == reportCode);
            if (existing.Any())
            {
                context.EMS_REPORT_FILTERS.RemoveRange(existing);
                context.SaveChanges();
            }

            foreach (var param in reportParameters)
            {
                //SAVE INTO EMS REPORT XML PARAMS  
                var parameters = BuildParametersForReportParams(param);
                try
                {
                    parameters = BuildParametersForReportFilter(param, sessionId, reportCode);
                    context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_REPORT_PARAMETER.SAVE_REPORT_FILTERS(" +
                                                        "sessionid => :sessionid," +
                                                        "rptcode => :rptcode," +
                                                        "p_paramcode => :p_paramcode," +
                                                        "p_paramvalue => :p_paramvalue," +
                                                        "p_paramid => :p_paramid," +
                                                        "p_paramfromdate => :p_paramfromdate," +
                                                        "p_paramtodate => :p_paramtodate);" +
                                                        "END;", parameters);

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error saving params into ems_report_filters temp table: {ExceptionMessage}", ex.Message);
                }
            }
        }

        /// <summary>
        /// Get parametersOnReport from company
        /// </summary>
        /// <param name="companyId"></param>
        [Transaction]
        public bool GetParametersOnReport(int companyId, int jobId)
        {
            var jobQueue =
                context?.EMS_JOB_QUEUES?.Where(x => x.COMPANYID == companyId && x.JOBID == jobId).Select(x => new
                {
                    ExcludeReportParameters = x.EMS_JOB_PARMS.Where(jp => jp.PARAMCODE == "ExcludeReportParameters").Select(jp => jp.PARAMVALUE).FirstOrDefault()
                })?.FirstOrDefault();

            return context?.BS__EMS_COMPANIES?.FirstOrDefault(x => x.COMPANYID == companyId)
                 ?.SHOWPARAMETERSONREPORTS == "Y" && jobQueue?.ExcludeReportParameters == "N";
        }
    }
}
