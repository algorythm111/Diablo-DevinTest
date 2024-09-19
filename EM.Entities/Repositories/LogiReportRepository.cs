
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
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Logi;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Reports.Enums;
using EM.DTO.Reports;
using EM.Entities.Enums;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Reports;
using EM.Entities.Reports.Logi;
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

        [Trace]
        private List<LogiReport> QueryReports(int companyId, int roleId, int userId, bool filterToFavorites = false)
        {
            var goodReportId = context.LOGI_EMS_REPORT_COMPANY.Where(x => x.ROLEID == roleId
                                                                        && (x.COMPANYID == 0 || x.COMPANYID == companyId)
                                                                        && (x.USERID == 0)).Select(x => x.REPORTID);

            var predicate = PredicateBuilder.True<LOGI_EMS_REPORT>();
            predicate = predicate.And(x => x.ISDELETED == "N");
            predicate = predicate.And(x => goodReportId.Contains(x.REPORTID));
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

                logiReports.Add(logiReport);
            }

            return logiReports.OrderBy(x => x.Name).ToList();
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
