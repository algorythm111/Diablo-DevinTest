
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
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Logi;
using EM.BusinessLogic.Reports;
using EM.Entities.Helpers;
using EM.Entities.Reports.Logi;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class LogiReportRepository : SessionInfoRepository, ILogiReportRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<LogiReportRepository>();

        public LogiReportRepository(IOracleContext databaseContext) : base(databaseContext) { }

        /// <summary>
        /// Get all Logi migrated reports
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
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
        [Transaction]
        public List<LogiReport> GetFavoriteReports(int companyId, int roleId, int userId)
        {
            var reports = QueryReports(companyId, roleId, userId, true);
            return reports;
        }

        /// <summary>
        /// Gets the List of Catagory and subcatagories
        /// </summary>
        /// <returns></returns>
        [Transaction]
        public List<ReportCategory> GetLogiReportCatSubCat()
        {
            var categories = new List<ReportCategory>();
            categories = context.LOGI_EMS_REPORT_CATEGORY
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
            return categories;
        }

        /// <summary>
        /// Creates or updates Custom report entry in EM
        /// </summary>
        /// <param name="logiReport"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult CreateorUpdateCustomReport(LogiReport logiReport)
        {
            var result = new SaveResult();
            if (logiReport != null && logiReport.LogiReportId != null && logiReport.Name != null)
            {
                try
                {
                    var existingReport = context.LOGI_EMS_REPORT.Where(x => x.LOGIREPORTID == logiReport.LogiReportId).FirstOrDefault();
                    if (existingReport != null)
                    {
                        existingReport.REPORTNAME = logiReport.Name;
                        existingReport.LASTMODDATETIME = DateTime.Now;
                        existingReport.LASTMODUSERID = logiReport.UserId;
                        context.SaveChanges();
                    }
                    else
                    {
                        var report = new LOGI_EMS_REPORT
                        {
                            LOGIREPORTID = logiReport.LogiReportId,
                            REPORTCODE = logiReport.Name,
                            REPORTNAME = logiReport.Name,
                            REPORTDESCRIPTION = logiReport.Description,
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODUSERID = logiReport.UserId,
                            ISDELETED = "N",
                            ISYSTEMGENERATED = logiReport.IsSystemGenerated ? "Y" : "N",
                            ISADHOCREPORT = logiReport.IsAdhocReport ? "Y" : "N"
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
                catch (Exception ex)
                {
                    Log.Error(ex, "Error adding report to EM " + logiReport.LogiReportId);
                    result.Errors.Add("Error adding report to EM " + logiReport.LogiReportId);
                }
            }
            else
            {
                result.Errors.Add("Unable to add the report to the EM system due to invalid data");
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
                        report.ISDELETED = "Y";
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

        [Trace]
        private List<LogiReport> QueryReports(int companyId, int roleId, int userId, bool filterToFavorites = false)
        {
            var predicate = PredicateBuilder.True<LOGI_EMS_REPORT>();

            var reportRestrictions = GetReportRestrictions<LOGI_EMS_REPORT>(companyId, roleId, userId);
            if (reportRestrictions != null)
                predicate = predicate.And(report => reportRestrictions.Invoke(report));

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
                logiReport.IsAdhocReport = entity.IsAdhocReport == "Y" ? true : false;
                logiReport.IsSystemGenerated = entity.IsSystemGeneratedReport == "Y" ? true : false;


                logiReports.Add(logiReport);
            }

            return logiReports.OrderBy(x => x.Name).ToList();
        }

        [Trace]
        private Expression<Func<T, bool>> GetReportRestrictions<T>(int companyId, int roleId, int userId) where T : class
        {
            if (typeof(T) != typeof(LOGI_EMS_REPORT))
            {
                throw new InvalidOperationException("The type parameter T must be LOGI_EMS_REPORT.");
            }

            var predicate = PredicateBuilder.True<LOGI_EMS_REPORT>()
                                            .And(report => report.ISDELETED == "N");

            // Get the list of report IDs that match the company, role, and user criteria.
            var defaultReports = context.LOGI_EMS_REPORT_COMPANY
                                        .Where(x => x.ROLEID == roleId
                                                    && (x.COMPANYID == 0 || x.COMPANYID == companyId)
                                                    && (x.USERID == 0 || x.USERID == userId))
                                        .Select(x => x.REPORTID);

            predicate = predicate.And(report => defaultReports.Contains(report.REPORTID));

            // Get report restriction entity if it exists.
            var userReportRestrictionEntity = context.EMS_REPORT_RESTRICTION_ENTITY
                                                  .FirstOrDefault(restrictionEntity =>
                                                      restrictionEntity.COMPANYID == companyId
                                                      && restrictionEntity.ISDELETED.Equals("N", StringComparison.OrdinalIgnoreCase)
                                                      && restrictionEntity.EMS_REPORT_RESTRICTION_USER_MAPPING
                                                          .Any(userMapping =>
                                                              userMapping.USERID == userId
                                                              && userMapping.RESTRICTIONID == restrictionEntity.RESTRICTIONID));

            // If no report restriction entity is found, return the current predicate.
            if (userReportRestrictionEntity == null)
            {
                return (Expression<Func<T, bool>>)(object)predicate;
            }

            // Create a HashSet for allowed report codes.
            var allowedReportCodes = new HashSet<decimal>();

            // Add report codes linked to allowed categories and subcategories.
            allowedReportCodes.UnionWith(context.LOGI_EMS_REPORT_CAT_SUBCAT_MAP
                                         .Where(catSubcatMap =>
                                             userReportRestrictionEntity.EMS_REPORT_RESTRICTION_CATEGORY_VALUE
                                                 .Any(categoryValue =>
                                                     (categoryValue.CATEGORYID == catSubcatMap.CATEGORYID
                                                      && categoryValue.INCLUDEALLSUBCATEGORIES.Equals("Y", StringComparison.OrdinalIgnoreCase))
                                                     || categoryValue.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
                                                         .Any(subcategoryValue =>
                                                             (subcategoryValue.SUBCATEGORYID == catSubcatMap.SUBCATEGORYID
                                                              && subcategoryValue.INCLUDEALLREPORTS.Equals("Y", StringComparison.OrdinalIgnoreCase))
                                                             || subcategoryValue.EMS_REPORT_RESTRICTION_REPORT_VALUE
                                                                 .Any(x => x.REPORTCODE == catSubcatMap.LOGI_EMS_REPORT.REPORTCODE))))
                                         .Select(map => map.REPORTID));

            // Apply allowed report codes to the predicate if there are any.
            if (allowedReportCodes.Any())
            {
                predicate = predicate.And(report => allowedReportCodes.Contains(report.REPORTID));
            }

            return (Expression<Func<T, bool>>)(object)predicate;
        }


        /// <inheritdoc cref="ILogiReportRepository.GetSystemGeneratedRoleReportsAsync"/>
        [Transaction]
        public async Task<IList<LogiRoleReportResult>> GetSystemGeneratedRoleReportsAsync()
        {
            var roleReports = await context.LOGI_EMS_REPORT_COMPANY
                .Join(context.LOGI_EMS_REPORT, role_report => role_report.REPORTID, report => report.REPORTID, (role_report, report) => new
                {
                    ROLE_REPORT = role_report,
                    REPORT = report
                })
                .Where(c => c.ROLE_REPORT.COMPANYID == 0 && c.ROLE_REPORT.USERID == 0
                       && c.REPORT.ISYSTEMGENERATED == "Y")
                .GroupBy(p => p.REPORT.LOGIREPORTID, p => p.ROLE_REPORT.ROLEID, (report, roles) =>
                new LogiRoleReportResult { LogiReportId = report, RoleIds = roles.ToList() })
                .ToListAsync();

            return roleReports;
        }

        [Transaction]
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

    }
}
