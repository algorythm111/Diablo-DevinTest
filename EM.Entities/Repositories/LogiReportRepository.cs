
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
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Logi;
using EM.BusinessLogic.Reports;
using EM.Entities.Helpers;
using EM.Entities.Reports.Logi;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class LogiReportRepository : SessionInfoRepository, ILogiReportRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<LogiReportRepository>();
        private const string ERROR_CREATEORUPDATECUSTOMREPORT = "Error adding {0} report to EM with Logi Report Id: {1}.";
        private const string ERROR_CREATEORUPDATECUSTOMREPORT_INVALIDDATA = "Unable to add the report to the EM system due to invalid data.";
        private const string ERROR_SYNC_TO_LOGI = "Unable to update sync flag on report.";
        private const string ERROR_UPDATECUSTOMREPORTCATEGORYSUBCATEGORY_INVALIDDATA = "Unable to update the report category, subcategory due to invalid data.";
        private const string YES = "Y";
        private const string NO = "N";


        public LogiReportRepository(IOracleContext databaseContext) : base(databaseContext) { }


        /// <summary>
        /// This methods retuns information on the reports which exists in Logi Symphony and recorded in EM DB based on Logi Report Id.
        /// </summary>
        /// <param name="logiReportId"></param>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        public LogiReport GetLogiReportDetails(string logiReportId, int companyId, int roleId, int userId)
        {
            var report = QueryReport(logiReportId, companyId, roleId, userId);
            return report;
        }

        /// <summary>
        /// Get all Logi migrated reports
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        public List<LogiReport> GetAllLogiReports(int companyId, int roleId, int userId)
        {
            var reports = QueryReports(companyId, roleId, userId, false);
            return reports;
        }

        /// <summary>
        /// Get the list of Favorite Reports
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        public List<LogiReport> GetFavoriteReports(int companyId, int roleId, int userId)
        {
            var reports = QueryReports(companyId, roleId, userId, true);
            return reports;
        }

        /// <summary>
        /// Gets the List of Catagory and subcatagories
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        [Trace]
        public List<ReportCategory> GetLogiReportCatSubCat(int? categoryId)
        {
            var categories = context.LOGI_EMS_REPORT_CATEGORY
                .Include(cat => cat.LOGI_EMS_REPORT_SUBCATEGORY)
                .Select(cat => new ReportCategory
                {
                    CategoryId = (int)cat.CATEGORYID,
                    CategoryName = cat.CATEGORYNAME,
                    ReportSubcategories = cat.LOGI_EMS_REPORT_SUBCATEGORY
                    .Select(sub => new ReportSubcategory
                    {
                        Id = (int)sub.SUBCATEGORYID,
                        Name = sub.SUBCATEGORYNAME
                    })
                    .ToList()
                })
                .ToList();
            if (categoryId != null) { return categories.Where(cat => cat.CategoryId == categoryId).ToList(); }
            return categories;
        }

        /// <summary>
        /// Creates or updates Custom reports entry in EM
        /// </summary>
        /// <param name="logiReport"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult CreateorUpdateCustomReports(List<LogiReport> logiReports)
        {
            ISaveResult result = null;
            foreach (var logiReport in logiReports)
            {
                result = CreateorUpdateCustomReport(logiReport);
            }
            return result;
        }

        /// <summary>
        /// Creates or updates Custom report entry in EM
        /// </summary>
        /// <param name="logiReport"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult CreateorUpdateCustomReport(LogiReport logiReport)
        {
            var result = new SaveResult();
            if (logiReport != null && logiReport.LogiReportId != null && logiReport.Name != null)
            {
                try
                {
                    //Check if LOGI_EMS_REPORT table already has report with same name or same Logi reports id
                    var existingReport = context.LOGI_EMS_REPORT.SingleOrDefault(x => x.REPORTNAME == logiReport.Name || x.LOGIREPORTID == logiReport.LogiReportId);

                    if (existingReport != null)
                    {
                        if (existingReport.LOGIREPORTID != logiReport.LogiReportId || existingReport.REPORTNAME != logiReport.Name)
                        {
                            existingReport.LOGIREPORTID = logiReport.LogiReportId;
                            existingReport.REPORTNAME = logiReport.Name;
                            existingReport.LASTMODDATETIME = DateTime.Now;
                            existingReport.LASTMODUSERID = existingReport.ISYSTEMGENERATED == YES ? existingReport.LASTMODUSERID : logiReport.UserId;
                        }
                        //Below logic is added to handle a scenario where LOGI_EMS_REPORT associated table doesn't have a record inserted. We can insert here.
                        //We saw a issue where LOGI_EMS_REPORT_CAT_SUBCAT_MAP data record was missing due to which issues was happening.
                        if (existingReport.LOGI_EMS_REPORT_CAT_SUBCAT_MAP.Count == 0 && logiReport.CategoryId != 0 && logiReport.SubCategoryId != 0 &&
                            !logiReport.IsSystemGenerated)
                        {
                            existingReport.LOGI_EMS_REPORT_CAT_SUBCAT_MAP = new List<LOGI_EMS_REPORT_CAT_SUBCAT_MAP>()
                            {
                                new LOGI_EMS_REPORT_CAT_SUBCAT_MAP
                                {
                                    REPORTID = existingReport.REPORTID,
                                    CATEGORYID = logiReport.CategoryId.Value,
                                    SUBCATEGORYID = logiReport.SubCategoryId.Value,
                                    LASTMODDATETIME = DateTime.Now,
                                    LASTMODUSERID = logiReport.UserId
                                }
                            };
                        }
                        if (existingReport.LOGI_EMS_REPORT_COMPANY.Count == 0 && !logiReport.IsSystemGenerated)
                        {
                            existingReport.LOGI_EMS_REPORT_COMPANY = new List<LOGI_EMS_REPORT_COMPANY>()
                            {
                                new LOGI_EMS_REPORT_COMPANY
                                {
                                    COMPANYID = logiReport.CompanyId.Value,
                                    REPORTID = existingReport.REPORTID,
                                    ROLEID = (int)logiReport.Role,
                                    USERID = logiReport.UserId,
                                    LASTMODDATETIME = DateTime.Now,
                                    LASTMODUSERID= logiReport.UserId
                                }
                            };
                        }
                        if (existingReport.LOGI_EMS_REPORT_COMPANY_MAP.Count == 0 && !logiReport.IsSystemGenerated)
                        {
                            existingReport.LOGI_EMS_REPORT_COMPANY = new List<LOGI_EMS_REPORT_COMPANY>()
                            {
                                new LOGI_EMS_REPORT_COMPANY
                                {
                                    COMPANYID = logiReport.CompanyId.Value,
                                    REPORTID = existingReport.REPORTID,
                                    ROLEID = (int)logiReport.Role,
                                    USERID = logiReport.UserId,
                                    LASTMODDATETIME = DateTime.Now,
                                    LASTMODUSERID= logiReport.UserId
                                }
                            };
                        }

                        result.RecordsChanged = context.SaveChanges();
                    }
                    else
                    {
                        //We should not be inserting System Generated report from Logi, it needs to be added manually with all the data we can add to LOGI_EMS_REPORT.
                        if (!logiReport.IsSystemGenerated)
                        {
                            var report = new LOGI_EMS_REPORT
                            {
                                LOGIREPORTID = logiReport.LogiReportId,
                                REPORTCODE = logiReport.LogiReportId,
                                REPORTNAME = logiReport.Name,
                                REPORTDESCRIPTION = logiReport.Description,
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = logiReport.UserId,
                                ISDELETED = NO,
                                ISYSTEMGENERATED = logiReport.IsSystemGenerated ? YES : NO,
                                ISADHOCREPORT = logiReport.IsAdhocReport ? YES : NO,
                                CUSTOMIZABLE = YES
                            };

                            context.LOGI_EMS_REPORT.Add(report);
                            context.SaveChanges();
                            if (report.REPORTID != 0)
                            {
                                report.LOGI_EMS_REPORT_COMPANY = new List<LOGI_EMS_REPORT_COMPANY>()
                                {
                                    new LOGI_EMS_REPORT_COMPANY
                                    {
                                        COMPANYID = logiReport.CompanyId.Value,
                                        REPORTID = report.REPORTID,
                                        ROLEID = (int)logiReport.Role,
                                        USERID = logiReport.UserId,
                                        LASTMODDATETIME = DateTime.Now,
                                        LASTMODUSERID= logiReport.UserId
                                    }
                                };

                                if (logiReport.CategoryId != 0 && logiReport.SubCategoryId != 0)
                                {
                                    report.LOGI_EMS_REPORT_CAT_SUBCAT_MAP = new List<LOGI_EMS_REPORT_CAT_SUBCAT_MAP>()
                                    {
                                        new LOGI_EMS_REPORT_CAT_SUBCAT_MAP
                                        {
                                            REPORTID = report.REPORTID,
                                            CATEGORYID = logiReport.CategoryId.Value,
                                            SUBCATEGORYID = logiReport.SubCategoryId.Value,
                                            LASTMODDATETIME = DateTime.Now,
                                            LASTMODUSERID = logiReport.UserId
                                        }
                                    };
                                }

                                report.LOGI_EMS_REPORT_COMPANY_MAP = new List<LOGI_EMS_REPORT_COMPANY_MAP>()
                                {
                                      new LOGI_EMS_REPORT_COMPANY_MAP
                                      {
                                          REPORTID = report.REPORTID,
                                          COMPANYID = logiReport.CompanyId.Value,
                                          LASTMODDATETIME = DateTime.Now,
                                          LASTMODUSERID = logiReport.UserId
                                      }
                                };

                                result.RecordsChanged = context.SaveChanges();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    string message = String.Format(ERROR_CREATEORUPDATECUSTOMREPORT, logiReport.Name, logiReport.LogiReportId);
                    Log.Error(ex, message);
                    result.Errors.Add(message);
                }
            }
            else
            {
                result.Errors.Add(ERROR_CREATEORUPDATECUSTOMREPORT_INVALIDDATA);
            }
            return result;
        }

        /// <summary>
        /// Deletes Custom report entry from EM
        /// </summary>
        /// <param name="logiReportId"></param>
        /// <returns></returns>
        public ISaveResult DeleteCustomReport(string logiReportId)
        {
            var result = new SaveResult();
            if (!string.IsNullOrEmpty(logiReportId))
            {
                try
                {
                    var report = context.LOGI_EMS_REPORT.Where(x => x.LOGIREPORTID == logiReportId).FirstOrDefault();
                    if (report != null)
                    {
                        report.ISDELETED = YES;
                        result.RecordsChanged = context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error deleting report to EM " + logiReportId);
                    result.Errors.Add("Error deleting report to EM " + logiReportId);
                }
            }
            else
            {
                result.Errors.Add("Unable to delete the report as provided logiReportId is null");
            }
            return result;
        }

        /// <summary>
        /// Updates Custom report Category and Subcategory in EM
        /// </summary>
        /// <param name="logiReport"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult UpdateCustomReportCatSubcat(LogiReport logiReport)
        {
            var result = new SaveResult();
            if (logiReport != null && logiReport.LogiReportId != null && logiReport.Name != null)
            {
                try
                {
                    //Fetch report from LOGI_EMS_REPORT table
                    var existingReport = context.LOGI_EMS_REPORT.SingleOrDefault(x => x.LOGIREPORTID == logiReport.LogiReportId);

                    if (existingReport != null)
                    {
                        foreach (var report in existingReport.LOGI_EMS_REPORT_CAT_SUBCAT_MAP)
                        {
                            report.CATEGORYID = logiReport.CategoryId.Value;
                            report.SUBCATEGORYID = logiReport.SubCategoryId.Value;
                            report.LASTMODDATETIME = DateTime.Now;
                            report.LASTMODUSERID = logiReport.UserId;
                        }

                        result.RecordsChanged = context.SaveChanges();
                    }
                    else
                    {
                        result.Errors.Add(ERROR_UPDATECUSTOMREPORTCATEGORYSUBCATEGORY_INVALIDDATA);
                    }
                }
                catch (Exception ex)
                {
                    string message = String.Format(ERROR_CREATEORUPDATECUSTOMREPORT, logiReport.Name, logiReport.LogiReportId);
                    Log.Error(ex, message);
                    result.Errors.Add(message);
                }
            }
            else
            {
                result.Errors.Add(ERROR_CREATEORUPDATECUSTOMREPORT_INVALIDDATA);
            }
            return result;
        }

        [Trace]
        private LogiReport QueryReport(string logiReportId, int companyId, int roleId, int userId)
        {
            var predicate = PredicateBuilder.True<LOGI_EMS_REPORT>();
            var userReportRestrictions = GetUserReportRestrictions(companyId, roleId, userId);
            if (userReportRestrictions != null)
                predicate = predicate.And(report => userReportRestrictions.Invoke(report));
            predicate = predicate.And(x => x.LOGIREPORTID.Equals(logiReportId, StringComparison.OrdinalIgnoreCase));
            var entity = context.LOGI_EMS_REPORT.AsExpandable().Where(predicate).Select(x => new
            {
                ReportId = x.REPORTID,
                CompanyId = companyId,
                LogiReportId = x.LOGIREPORTID,
                ReportCode = x.REPORTCODE,
                Name = x.REPORTNAME,
                Description = x.REPORTDESCRIPTION,
                StoredProc = x.STOREDPROCNAME,
                TempTable = x.TEMPTBL,
                Customizable = x.CUSTOMIZABLE,
                IsSystemGeneratedReport = x.ISYSTEMGENERATED,
                IsAdhocReport = x.ISADHOCREPORT,
                LOGI_EMS_REPORT_CAT_SUBCAT_MAP = x.LOGI_EMS_REPORT_CAT_SUBCAT_MAP.Select(z => new
                {
                    CategoryId = z.CATEGORYID,
                    SubCategoryId = z.SUBCATEGORYID,
                    CategoryName = z.LOGI_EMS_REPORT_SUBCATEGORY.LOGI_EMS_REPORT_CATEGORY.CATEGORYNAME,
                    SubCategoryName = z.LOGI_EMS_REPORT_SUBCATEGORY.SUBCATEGORYNAME,
                }).FirstOrDefault(),
            }).SingleOrDefault();

            var logiReport = new LogiReport();
            if (entity != null && entity.LOGI_EMS_REPORT_CAT_SUBCAT_MAP != null)
            {
                if (entity.CompanyId.ToInt() != 0)
                {
                    logiReport.CompanyId = entity.CompanyId.ToInt();
                    logiReport.CompanySpecific = true;
                }
                else
                {
                    logiReport.CompanySpecific = false;
                }
                logiReport.ReportId = (int)entity.ReportId;
                logiReport.LogiReportId = entity.LogiReportId;
                logiReport.ReportCode = entity.ReportCode;
                logiReport.CategoryId = (int?)entity.LOGI_EMS_REPORT_CAT_SUBCAT_MAP.CategoryId;
                logiReport.Category = entity.LOGI_EMS_REPORT_CAT_SUBCAT_MAP.CategoryName;
                logiReport.SubCategoryId = (int?)entity.LOGI_EMS_REPORT_CAT_SUBCAT_MAP.SubCategoryId;
                logiReport.SubCategory = entity.LOGI_EMS_REPORT_CAT_SUBCAT_MAP.SubCategoryName;
                logiReport.Description = entity.Description;
                logiReport.Name = entity.Name;
                logiReport.StoredProcedureName = entity.StoredProc ?? "";
                logiReport.TempTable = entity.TempTable ?? "";
                logiReport.IsCustomizable = true;
                logiReport.LogiReportId = entity.LogiReportId;
                logiReport.IsAdhocReport = entity.IsAdhocReport == YES;
                logiReport.IsSystemGenerated = entity.IsSystemGeneratedReport == YES;
                logiReport.Role = (RoleEnum)roleId;
            }
            return logiReport;
        }

        [Trace]
        private List<LogiReport> QueryReports(int companyId, int roleId, int userId, bool filterToFavorites = false)
        {
            var predicate = PredicateBuilder.True<LOGI_EMS_REPORT>();
            var userReportRestrictions = GetUserReportRestrictions(companyId, roleId, userId);
            if (userReportRestrictions != null)
                predicate = predicate.And(report => userReportRestrictions.Invoke(report));
            if (filterToFavorites)
            {
                predicate =
                    predicate.And(
                        x =>
                            context.LOGI_REPORT_EMS_USER_PREFERENCE.Count(
                                y =>
                                    y.USERPREFERENCETYPEID == 1 && y.USERREPORTPREFERENCEID == x.REPORTID &&
                                    y.ROLEID == roleId && y.USERID == userId) > 0);
            }
            var entities = context.LOGI_EMS_REPORT.AsExpandable().Where(predicate).Select(x => new
            {
                ReportId = x.REPORTID,
                CompanyId = companyId,
                LogiReportId = x.LOGIREPORTID,
                ReportCode = x.REPORTCODE,
                Name = x.REPORTNAME,
                Description = x.REPORTDESCRIPTION,
                StoredProc = x.STOREDPROCNAME,
                TempTable = x.TEMPTBL,
                Customizable = x.CUSTOMIZABLE,
                IsSystemGeneratedReport = x.ISYSTEMGENERATED,
                IsAdhocReport = x.ISADHOCREPORT,
                Favorite = context.LOGI_REPORT_EMS_USER_PREFERENCE.Count(
                            y =>
                                y.USERPREFERENCETYPEID == 1 && y.USERREPORTPREFERENCEID == x.REPORTID && y.ROLEID == roleId &&
                                y.USERID == userId),
                LOGI_EMS_REPORT_CAT_SUBCAT_MAP = x.LOGI_EMS_REPORT_CAT_SUBCAT_MAP.Select(z => new
                {
                    CategoryId = z.CATEGORYID,
                    SubCategoryId = z.SUBCATEGORYID,
                    CategoryName = z.LOGI_EMS_REPORT_SUBCATEGORY.LOGI_EMS_REPORT_CATEGORY.CATEGORYNAME,
                    SubCategoryName = z.LOGI_EMS_REPORT_SUBCATEGORY.SUBCATEGORYNAME,
                }).FirstOrDefault(),
            });

            var logiReports = new List<LogiReport>();

            foreach (var entity in entities)
            {
                //Below if condition was added since we saw for some Modified System generated logi reports Categoyr Sub-Category Mapper table had not record,
                //due to which we added this condition so Generate report shows at least all other pages which has data.
                if (entity.LOGI_EMS_REPORT_CAT_SUBCAT_MAP != null)
                {
                    var logiReport = new LogiReport();
                    if (entity.CompanyId.ToInt() != 0)
                    {
                        logiReport.CompanyId = entity.CompanyId.ToInt();
                        logiReport.CompanySpecific = true;
                    }
                    else
                    {
                        logiReport.CompanySpecific = false;
                    }
                    logiReport.ReportId = (int)entity.ReportId;
                    logiReport.LogiReportId = entity.LogiReportId;
                    logiReport.ReportCode = entity.ReportCode;
                    logiReport.CategoryId = (int?)entity.LOGI_EMS_REPORT_CAT_SUBCAT_MAP.CategoryId;
                    logiReport.Category = entity.LOGI_EMS_REPORT_CAT_SUBCAT_MAP.CategoryName;
                    logiReport.SubCategoryId = (int?)entity.LOGI_EMS_REPORT_CAT_SUBCAT_MAP.SubCategoryId;
                    logiReport.SubCategory = entity.LOGI_EMS_REPORT_CAT_SUBCAT_MAP.SubCategoryName;
                    logiReport.Description = entity.Description;
                    logiReport.Name = entity.Name;
                    logiReport.StoredProcedureName = entity.StoredProc ?? "";
                    logiReport.TempTable = entity.TempTable ?? "";
                    logiReport.IsFavorite = entity.Favorite > 0;
                    logiReport.IsCustomizable = true;
                    logiReport.LogiReportId = entity.LogiReportId;
                    logiReport.IsAdhocReport = entity.IsAdhocReport == YES;
                    logiReport.IsSystemGenerated = entity.IsSystemGeneratedReport == YES;


                    logiReports.Add(logiReport);
                }
            }

            return logiReports
                .OrderBy(x => x.Category)
                .ThenBy(x => x.SubCategory)
                .ThenBy(x => x.Name)
                .ToList();
        }

        /// <inheritdoc cref="ILogiReportRepository.GetSystemGeneratedRoleReportsAsync"/>
        [Trace]
        public async Task<IList<LogiRoleReportResult>> GetSystemGeneratedRoleReportsAsync()
        {
            var roleReports = await context.LOGI_EMS_REPORT_COMPANY
                .Join(context.LOGI_EMS_REPORT, role_report => role_report.REPORTID, report => report.REPORTID, (role_report, report) => new
                {
                    ROLE_REPORT = role_report,
                    REPORT = report
                })
                .Where(c => c.ROLE_REPORT.COMPANYID == 0 && c.ROLE_REPORT.USERID == 0
                       && c.REPORT.ISYSTEMGENERATED == YES && c.ROLE_REPORT.REPORTPRIVILEGESYNCHEDTOLOGI == NO)
                .GroupBy(p => new { p.REPORT.LOGIREPORTID, p.REPORT.REPORTID }, p => p.ROLE_REPORT.ROLEID, (report, rolePrivileges) =>
                new LogiRoleReportResult { LogiReportId = report.LOGIREPORTID, ReportId = report.REPORTID, RoleIds = rolePrivileges.ToList() })
                .ToListAsync();

            return roleReports;
        }

        [Trace]
        public ISaveResult UpdateFavoriteReport(int companyId, int roleId, int userId, int reportId, bool isFavorite)
        {
            var result = new SaveResult();
            try
            {
                var report =
                    (from reports in context.LOGI_EMS_REPORT
                     join rpt_cmp in context.LOGI_EMS_REPORT_COMPANY on reports.REPORTID equals rpt_cmp.REPORTID
                     select new { reports.REPORTID, rpt_cmp.COMPANYID, rpt_cmp.ROLEID, rpt_cmp.USERID })
                    .First(x => (x.COMPANYID == companyId || x.COMPANYID == 0)
                                && (x.ROLEID == roleId || x.ROLEID == 0)
                                && (x.USERID == 0)
                                && x.REPORTID == reportId);
                var entities =
                    context.LOGI_REPORT_EMS_USER_PREFERENCE.Where(x =>
                            x.USERID == userId && x.ROLEID == roleId && x.USERREPORTPREFERENCEID == report.REPORTID &&
                            x.USERPREFERENCETYPEID == 1).ToList();
                if (entities.Any())
                {
                    context.LOGI_REPORT_EMS_USER_PREFERENCE.RemoveRange(entities);
                }
                if (isFavorite)
                {
                    var newFav = new LOGI_REPORT_EMS_USER_PREFERENCE();
                    newFav.ROLEID = roleId;
                    newFav.USERID = userId;
                    newFav.USERPREFERENCETYPEID = 1; //Defaulting to 1 since User Preference Type 1 is for Favouriting a report.
                    newFav.USERREPORTPREFERENCEID = report.REPORTID;
                    newFav.LASTMODUSERID = userId;
                    newFav.LASTMODDATETIME = DateTime.Now;
                    context.LOGI_REPORT_EMS_USER_PREFERENCE.Add(newFav);
                }

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating report favorite.");
                result.AddError("Unable to update report favorite.");
            }
            return result;
        }
        /// <inheritdoc cref="ILogiReportRepository.UpdateSyncReportPrivilegeflag"/>
        public async Task<ISaveResult> UpdateSyncReportPrivilegeflag(decimal reportId, List<decimal> roles, decimal userId)
        {
            var result = new SaveResult();
            try
            {
                var reportRoles = await context.LOGI_EMS_REPORT_COMPANY.Where(x => x.COMPANYID == 0
                && x.REPORTID == reportId && x.USERID == 0 && roles.Contains(x.ROLEID)).ToListAsync();
                foreach (var reportRole in reportRoles)
                {
                    reportRole.REPORTPRIVILEGESYNCHEDTOLOGI = YES;
                    reportRole.LASTMODDATETIME = DateTime.Now;
                    reportRole.LASTMODUSERID = userId;
                }

                result.RecordsChanged = await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, ERROR_SYNC_TO_LOGI);
                result.AddError(ERROR_SYNC_TO_LOGI);
            }
            return result;
        }
        /// <inheritdoc cref="ILogiReportRepository.IsReportToRolePrivilegeSyncToLogiNeeded"/>
        public bool IsReportToRolePrivilegeSyncToLogiNeeded()
        {
            return context.LOGI_EMS_REPORT_COMPANY
                .Any(c => c.REPORTPRIVILEGESYNCHEDTOLOGI == NO && c.COMPANYID == 0
                 && c.USERID == 0);
        }
        [Trace]
        private Expression<Func<LOGI_EMS_REPORT, bool>> GetUserReportRestrictions(int companyId, int roleId, int userId)
        {
            var predicate = PredicateBuilder.True<LOGI_EMS_REPORT>()
                .And(report => report.ISDELETED.Equals(NO, StringComparison.OrdinalIgnoreCase));

            // Build the company, role, and user report restriction criteria
            var defaultReportsQuery = context.LOGI_EMS_REPORT_COMPANY
                .Where(x => x.ROLEID == roleId
                            && (x.COMPANYID == 0 || x.COMPANYID == companyId)
                            && (x.USERID == 0 || x.USERID == userId))
                .Select(x => x.REPORTID);

            if (!defaultReportsQuery.Any())
                return predicate;

            predicate = predicate.And(report => defaultReportsQuery.Contains(report.REPORTID));

            // Check if any report restrictions exist for the user
            // Get User Mapping for Report Restrictions

            var userMappingsQuery = context.EMS_REPORT_RESTRICTION_USER_MAPPING
                .Where(userMapping => userMapping.USERID == userId)
                .Select(userMapping => userMapping.RESTRICTIONID);

            // Get the Report Restriction Entities for the Company
            var userReportRestrictionEntityQuery = context.EMS_REPORT_RESTRICTION_ENTITY
                .Where(restrictionEntity =>
                    restrictionEntity.COMPANYID == companyId
                    && restrictionEntity.ISDELETED.Equals(NO, StringComparison.OrdinalIgnoreCase)
                    && userMappingsQuery.Contains(restrictionEntity.RESTRICTIONID));

            // Early return if no restriction exists
            if (!userReportRestrictionEntityQuery.Any())
                return predicate;

            // Construct allowed report codes from restrictions
            var allowedReportCodesQuery = context.LOGI_EMS_REPORT_CAT_SUBCAT_MAP
                .Where(map => userReportRestrictionEntityQuery
                    .Any(entity => entity.EMS_REPORT_RESTRICTION_CATEGORY_VALUE
                        .Any(categoryValue =>
                            (categoryValue.CATEGORYID == map.CATEGORYID
                             && categoryValue.INCLUDEALLSUBCATEGORIES.Equals(YES, StringComparison.OrdinalIgnoreCase))
                            || categoryValue.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
                                .Any(subcategoryValue =>
                                    (subcategoryValue.SUBCATEGORYID == map.SUBCATEGORYID
                                     && categoryValue.CATEGORYID == map.CATEGORYID
                                     && subcategoryValue.INCLUDEALLREPORTS.Equals(YES, StringComparison.OrdinalIgnoreCase))
                                    || subcategoryValue.EMS_REPORT_RESTRICTION_REPORT_VALUE
                                        .Any(reportValue =>
                                        reportValue.REPORTID == map.REPORTID)))))
                .Select(x => x.REPORTID);

            // Apply Predicate for Allowed Report Codes
            if (allowedReportCodesQuery.Any())
            {
                var userCreatedReports = context.LOGI_EMS_REPORT_COMPANY
                    .Where(x => x.ROLEID == roleId
                                && (x.COMPANYID == 0 || x.COMPANYID == companyId)
                                && (x.USERID == userId))
                    .Select(x => x.REPORTID);

                predicate = predicate.And(report => allowedReportCodesQuery.Contains(report.REPORTID)
                                                    || userCreatedReports.Any(x => x == report.REPORTID
                                                        && report.LOGI_EMS_REPORT_CAT_SUBCAT_MAP.Any(map => map.CATEGORYID == 13)));//"My Reports" category (ID 13)
            }

            return predicate;
        }
        [Trace]
        public async Task<bool> ValidateUserReportRestrictions(int companyId, int roleId, int userId, string logiReportId)
        {
            var userReportRestrictions = GetUserReportRestrictions(companyId, roleId, userId);
            if (userReportRestrictions == null)
                return false;

            var predicate = PredicateBuilder.True<LOGI_EMS_REPORT>()
                .And(report => userReportRestrictions.Invoke(report)
                               && report.LOGIREPORTID == logiReportId);

            return await context
                .LOGI_EMS_REPORT
                .AsExpandable()
                .Where(predicate)
                .AnyAsync();
        }
    }
}
