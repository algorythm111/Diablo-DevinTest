using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ReportRestriction;
using EM.Entities.Extensions;
using EM.Entities.ReportRestriction;
using EM.Entities.Reports.Logi;
using EM.Entities.Results;
using FluentValidation;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with report restriction database operation.
    /// </summary>
    public class ReportRestrictionRepository : SessionInfoRepository, IReportRestrictionRepository
    {
        private const string ErrorWhileCreate = "There was an error while creating the report restriction.";
        private const string ErrorWhileUpdateCategories = "There was an error while updating categories and subcategories for the report restriction.";
        private const string ErrorWhileUpdate = "There was an error while updating the report restriction.";
        private const string ErrorWhileDeleting = "There was an error while deleting the report restriction.";
        private const string InvalidReportRestriction = "Invalid report restriction.";

        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<FxRateRepository>();

        public ReportRestrictionRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        /// <inheritdoc cref="IReportRestrictionRepository.CreateReportRestrictionAsync"/>
        [Transaction]
        public async Task<ISaveResult> CreateReportRestrictionAsync(ReportRestrictionToCreate newReportRestriction, int companyId, int userId)
        {
            var result = new SaveResult();
            try
            {
                if (newReportRestriction is null)
                    throw new ValidationException(InvalidReportRestriction);
                var entity = CreateNewEntity(userId, companyId, newReportRestriction);
                context.EMS_REPORT_RESTRICTION_ENTITY.Add(entity);
                result.RecordsChanged += await context.SaveChangesAsync();
                result.CreatedIds.Add((int)entity.RESTRICTIONID);
            }
            catch (ValidationException validationException)
            {
                result.Errors.Add(validationException.Message);
                Log.Error(validationException, ErrorWhileCreate);
                return result;
            }
            catch (Exception ex)
            {
                result.Errors.Add(ErrorWhileCreate);
                Log.Error(ex, ErrorWhileCreate);
                return result;
            }
            return result;
        }

        /// <inheritdoc cref="IReportRestrictionRepository.UpdateReportRestrictionNameAsync"/>
        public async Task<ISaveResult> UpdateReportRestrictionNameAsync(ReportRestrictionToUpdate reportRestrictionToUpdate, int userId)
        {
            var result = new SaveResult();
            try
            {
                if (reportRestrictionToUpdate is null)
                    throw new ValidationException(ErrorWhileUpdate);

                var updateData = await context.EMS_REPORT_RESTRICTION_ENTITY.FindAsync(reportRestrictionToUpdate.RestrictionId);
                if (updateData != null)
                {
                    updateData.RESTRICTIONNAME = reportRestrictionToUpdate.RestrictionName;
                    updateData.LASTMODDATETIME = DateTime.Now;
                    updateData.LASTMODUSERID = userId;
                }
                result.RecordsChanged += await context.SaveChangesAsync();
            }
            catch (ValidationException validationException)
            {
                result.Errors.Add(validationException.Message);
                Log.Error(validationException, ErrorWhileUpdate);
                return result;
            }
            catch (Exception ex)
            {
                result.Errors.Add(ErrorWhileUpdate);
                Log.Error(ex, ErrorWhileUpdate);
                return result;
            }
            return result;
        }

        ///<inheritdoc cref="IReportRestrictionRepository.UpdateCategoriesAndSubCategoriesAsync"/>
        public async Task<ISaveResult> UpdateCategoriesAndSubCategoriesAsync(IList<ReportRestrictionCategoriesToUpdate> reportRestrictionCategoriesToUpdate, int userId, long restrictionId)
        {
            var result = new SaveResult();
            try
            {
                var date = DateTime.Now;
                var categories = reportRestrictionCategoriesToUpdate
                    .Where(x => x.IsCategory && x.IsCategorySelected == true);
                var restrictionEntity = await context.EMS_REPORT_RESTRICTION_ENTITY
                    .Where(x => x.RESTRICTIONID == restrictionId)
                    .FirstOrDefaultAsync();

                if (restrictionEntity == null)
                {
                    result.Errors.Add(ErrorWhileUpdate);
                    return result;
                }

                context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.RemoveRange(restrictionEntity.EMS_REPORT_RESTRICTION_CATEGORY_VALUE);


                foreach (var category in categories)
                {
                    var categoryValue = new EMS_REPORT_RESTRICTION_CATEGORY_VALUE
                    {
                        RESTRICTIONID = restrictionEntity.RESTRICTIONID,
                        CATEGORYID = category.CategoryId,
                        INCLUDEALLSUBCATEGORIES = category.IncludeAllSubCategories ? "Y" : "N",
                        LASTMODUSERID = userId,
                        LASTMODDATETIME = date
                    };

                    if (string.Equals(categoryValue.INCLUDEALLSUBCATEGORIES, "Y", StringComparison.OrdinalIgnoreCase))
                    {
                        restrictionEntity.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.Add(categoryValue);
                        continue;
                    }

                    var subCategories = reportRestrictionCategoriesToUpdate
                        .Where(x => x.IsSubCategory
                                    && x.IsSubCategorySelected
                                    && x.CategoryId == categoryValue.CATEGORYID);

                    foreach (var subCategory in subCategories)
                    {
                        var subcategoryValue = new EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
                        {
                            REPORTRESTRICTIONCATEGORYVALUEID = categoryValue.ID,
                            //EMS_REPORT_RESTRICTION_CATEGORY_VALUE = categoryValue,
                            SUBCATEGORYID = subCategory.SubCategoryId,
                            INCLUDEALLREPORTS = subCategory.IncludeAllReports ? "Y" : "N",
                            LASTMODUSERID = userId,
                            LASTMODDATETIME = date
                        };


                        if (string.Equals(subcategoryValue.INCLUDEALLREPORTS, "Y", StringComparison.OrdinalIgnoreCase))
                        {
                            categoryValue.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.Add(subcategoryValue);
                            continue;
                        }

                        var reports = reportRestrictionCategoriesToUpdate
                            .Where(x => x.IsReportSelected
                            && x.CategoryId == categoryValue.CATEGORYID
                            && x.SubCategoryId == subcategoryValue.SUBCATEGORYID)
                            .ToList();

                        foreach (var report in reports)
                        {
                            var reportValue = new EMS_REPORT_RESTRICTION_REPORT_VALUE
                            {
                                SUBCATEGORYVALUEID = subcategoryValue.ID,
                                //EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE = subcategoryValue,
                                REPORTID = report.ReportId,
                                LASTMODUSERID = userId,
                                LASTMODDATETIME = date
                            };
                            subcategoryValue.EMS_REPORT_RESTRICTION_REPORT_VALUE.Add(reportValue);
                        }
                        categoryValue.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.Add(subcategoryValue);
                    }
                    restrictionEntity.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.Add(categoryValue);
                }
                await context.SaveChangesAsync();
            }

            catch (Exception ex)
            {
                result.Errors.Add(ErrorWhileUpdateCategories);
                Log.Error(ex, ErrorWhileUpdateCategories);
                return result;
            }
            return result;
        }

        ///  <inheritdoc cref="=IReportRestrictionRepository.GetAllReportRestrictionsAsync"/>
        [Transaction]
        public async Task<IList<ReportRestrictionResult>> GetAllReportRestrictionsAsync(int companyId)
        {
            var restrictions = await context.EMS_REPORT_RESTRICTION_ENTITY
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.COMPANYID == companyId && a.ISDELETED == "N")
                .Select(x => new ReportRestrictionResult
                {
                    RestrictionId = x.RESTRICTIONID,
                    RestrictionName = x.RESTRICTIONNAME,
                    CompanyId = x.COMPANYID,
                    IsDeleted = x.ISDELETED,
                    LastModUserId = x.LASTMODUSERID,
                    LastModDateTime = x.LASTMODDATETIME
                })
                .OrderBy(x => x.RestrictionName)
                .ToListAsync();
            return restrictions;
        }

        ///  <inheritdoc cref="=IReportRestrictionRepository.GetReportRestrictionCategoriesAsync"/>
        [Transaction]
        public async Task<IList<ReportRestrictionCategory>> GetReportRestrictionCategoriesAsync(decimal restrictionId, int companyId)
        {
            var categories = await context.LOGI_EMS_REPORT_CATEGORY
                .Select(c => new
                {
                    Category = c,
                    IsSelected = c.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.Any(cv => cv.CATEGORYID == c.CATEGORYID),
                    IncludeAllSubCategories = c.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.Any(cv =>
                        cv.RESTRICTIONID == restrictionId && cv.CATEGORYID == c.CATEGORYID &&
                        cv.INCLUDEALLSUBCATEGORIES == "Y")
                        ? "Y"
                        : "N",
                    Subcategories = context.LOGI_EMS_REPORT_SUBCATEGORY
                        .Where(s => s.CATEGORYID == c.CATEGORYID)
                        .Select(s => new
                        {
                            Subcategory = s,
                            IsSelected = context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
                                .Any(rs => rs.SUBCATEGORYID == s.SUBCATEGORYID && context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE
                                    .Any(rc => rc.RESTRICTIONID == restrictionId && rs.REPORTRESTRICTIONCATEGORYVALUEID == rc.ID && s.CATEGORYID == rc.CATEGORYID))
                                    ? "Y" : "N",
                            IsReportSelected = context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.Any(sv => sv.INCLUDEALLREPORTS == "Y" && sv.SUBCATEGORYID == s.SUBCATEGORYID
                                                && context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.Any(cv => cv.ID == sv.REPORTRESTRICTIONCATEGORYVALUEID))
                        })
                        .ToList()
                })
                .ToListAsync();

            var reports = await context.LOGI_EMS_REPORT
                .Where(r =>
                    r.LOGI_EMS_REPORT_COMPANY
                    .Any(rc => rc.COMPANYID == 0
                               || rc.COMPANYID == companyId))
                .ToListAsync();
            //var reportValues = await context.EMS_REPORT_RESTRICTION_REPORT_VALUE
            //  .Where(rv =>
            //    rv.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
            // .EMS_REPORT_RESTRICTION_CATEGORY_VALUE
            // .EMS_REPORT_RESTRICTION_ENTITY.RESTRICTIONID == restrictionId)
            var reportValues = new List<EMS_REPORT_RESTRICTION_REPORT_VALUE>();
            try
            {
                reportValues = await context
                    .EMS_REPORT_RESTRICTION_ENTITY
                    .Where(x => x.RESTRICTIONID == restrictionId
                    && x.COMPANYID == companyId)
                    .SelectMany(x => x.EMS_REPORT_RESTRICTION_CATEGORY_VALUE)
                    .SelectMany(x => x.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE)
                    .SelectMany(x => x.EMS_REPORT_RESTRICTION_REPORT_VALUE)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
            }

            var reportRestrictionCategories = categories
                .Select(c => new ReportRestrictionCategory
                {
                    CategoryName = c.Category.CATEGORYNAME,
                    CategoryId = c.Category.CATEGORYID,
                    ParentId = -1,
                    SubCategories = c.Subcategories.Select(s => new ReportRestrictionCategory
                    {
                        CategoryName = s.Subcategory.SUBCATEGORYNAME,
                        CategoryId = s.Subcategory.SUBCATEGORYID,
                        ParentId = c.Category.CATEGORYID,
                        SubCategories = GetRespectiveReports(reports, reportValues, c.Category.CATEGORYID, s.Subcategory.SUBCATEGORYID, s.IsReportSelected || c.IncludeAllSubCategories == "Y"),
                        IsSelected = (s.IsSelected == "Y" || c.IncludeAllSubCategories == "Y") ? "Y" : "N"
                    })
                .OrderBy(x => x.CategoryName)
                .ToList()
                })
                .OrderBy(x => x.CategoryName)
                .ToList();

            return reportRestrictionCategories;
        }
        ///  <inheritdoc cref="=IReportRestrictionRepository.DeleteReportRestrictionAsync"/>
        [Transaction]
        public async Task<ISaveResult> DeleteReportRestrictionAsync(decimal[] restrictionIds)
        {
            List<string> failedEntityNames = new List<string>();
            var result = new SaveResult();
            foreach (var restrictionId in restrictionIds)
            {
                var restriction = context.EMS_REPORT_RESTRICTION_ENTITY.FirstOrDefault(r => r.RESTRICTIONID == restrictionId);
                if (restriction is null)
                {
                    result.Errors.Add(ErrorWhileDeleting);
                    return result;
                }

                // Check if there are entries in EMS_REPORT_RESTRICTION_USER_MAPPING
                var mappings = await context.EMS_REPORT_RESTRICTION_USER_MAPPING
                                          .Where(mapping => mapping.RESTRICTIONID == restrictionId)
                                          .AnyAsync();

                if (mappings)
                {
                    failedEntityNames.Add(restriction.RESTRICTIONNAME);
                    continue;
                }

                restriction.ISDELETED = "Y";
            }

            if (failedEntityNames.Count > 0)
            {
                result.Errors.Add($"Cannot delete report restriction entities {string.Join(", ", failedEntityNames)} due to associated user mappings.");
            }

            await context.SaveChangesAsync();
            return result;
        }

        [Trace]
        private static EMS_REPORT_RESTRICTION_ENTITY CreateNewEntity(int userId, int companyId, ReportRestrictionToCreate newReportRestriction)
        {
            return new EMS_REPORT_RESTRICTION_ENTITY
            {
                COMPANYID = companyId,
                ISDELETED = "N",
                RESTRICTIONNAME = newReportRestriction.RestrictionName,
                LASTMODUSERID = userId,
                LASTMODDATETIME = DateTime.Now
            };
        }

        [Trace]
        private IList<ReportRestrictionCategory> GetRespectiveReports(List<LOGI_EMS_REPORT> reports, List<EMS_REPORT_RESTRICTION_REPORT_VALUE> reportValues, decimal categoryId, decimal subCategoryId, bool includeAllReport)
        {
            var result = new List<ReportRestrictionCategory>();
            var requiredReports = reports
            .Join(context.LOGI_EMS_REPORT_CAT_SUBCAT_MAP,
                  report => report.REPORTID,
                  map => map.REPORTID,
                  (report, map) => new { report, map })
            .Where(x => x.map.CATEGORYID == categoryId && x.map.SUBCATEGORYID == subCategoryId)
            .Select(x => x.report)
            .ToList();

            foreach (var r in requiredReports)
            {
                result.Add(
                    new ReportRestrictionCategory
                    {
                        CategoryId = categoryId,
                        CategoryName = r.REPORTNAME,
                        ReportId = r.REPORTID,
                        IsSelected = (includeAllReport || reportValues.Any(rv => rv.REPORTID == r.REPORTID)) ? "Y" : "N",
                        ParentId = subCategoryId
                    }
                );
            }

            return result;
        }

    }
}
