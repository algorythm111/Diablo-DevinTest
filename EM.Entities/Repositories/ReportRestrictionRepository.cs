using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ReportRestriction;
using EM.Entities.Extensions;
using EM.Entities.Reports;
using EM.Entities.Reports.Logi;
using EM.Entities.Results;
using FluentValidation;
using LinqKit;
using NewRelic.Api.Agent;
using Syncfusion.DocIO.DLS;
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
        private const string RestrictionNotFound = "Could not find the report restriction.";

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
                if(updateData != null)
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
                if (reportRestrictionCategoriesToUpdate is null)
                    throw new ValidationException(ErrorWhileUpdateCategories);

                var date = DateTime.Now;

                var categoriesToUpdate = reportRestrictionCategoriesToUpdate
                    .Where(rr => rr.IsCategory)
                    .ToList();
                var subCategoriesToBeUpdate = reportRestrictionCategoriesToUpdate
                    .Where(rr => rr.IsSubCategory)
                    .ToList();

                var categoryValues = await context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.Where(c => c.RESTRICTIONID == restrictionId).Select(c => c.CATEGORYID).ToListAsync();

                foreach (var category in categoriesToUpdate)
                {
                    if (categoryValues is null || !categoryValues.Contains(category.CategoryId) && (category.IsCategorySelected == true || category.IsCategorySelected == null))
                    {
                        var restrictionCategory = new EMS_REPORT_RESTRICTION_CATEGORY_VALUE
                        {
                            CATEGORYID = category.CategoryId,
                            LASTMODDATETIME = date,
                            LASTMODUSERID = userId,
                            RESTRICTIONID = restrictionId,
                            INCLUDEALLSUBCATEGORIES = category.IncludeAllSubCategories ? "Y" : "N"
                        };
                        context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.Add(restrictionCategory);
                    }
                    else if (categoryValues.Contains(category.CategoryId) && (category.IsCategorySelected == true || category.IsCategorySelected == null))
                    {
                        var categoryToDelete = await context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.Where(c => c.CATEGORYID == category.CategoryId && c.RESTRICTIONID == restrictionId).FirstOrDefaultAsync();
                        if (categoryToDelete.INCLUDEALLSUBCATEGORIES == "N" && category.IncludeAllSubCategories)
                        {
                            categoryToDelete.INCLUDEALLSUBCATEGORIES = "Y";
                            var subCategories = await context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.Where(s => s.REPORTRESTRICTIONCATEGORYVALUEID == categoryToDelete.ID).ToListAsync();
                            context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.RemoveRange(subCategories);
                        }
                        else if (categoryToDelete.INCLUDEALLSUBCATEGORIES == "Y" && !category.IncludeAllSubCategories)
                        {
                            categoryToDelete.INCLUDEALLSUBCATEGORIES = "N";
                            var subCategoriesRemoved = subCategoriesToBeUpdate.Where(s => !s.IsSubCategorySelected).Select(s => s.SubCategoryId);
                            var subCategoriesInserted = await context.LOGI_EMS_REPORT_SUBCATEGORY.Where(s => s.CATEGORYID == category.CategoryId).ToListAsync();
                            var subCategoriesReportUpdated = subCategoriesToBeUpdate.Where(s => s.IsSubCategorySelected && !s.IncludeAllReports).Select(s => s.SubCategoryId);
                            foreach(var updatedSub in subCategoriesReportUpdated)
                            {
                                var entity = new EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
                                {
                                    SUBCATEGORYID = updatedSub,
                                    LASTMODDATETIME = date,
                                    LASTMODUSERID = userId,
                                    REPORTRESTRICTIONCATEGORYVALUEID = categoryToDelete.ID,
                                    INCLUDEALLREPORTS = "N"
                                };
                                context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.Add(entity);
                            }
                            var res = subCategoriesInserted.Where(s => !subCategoriesRemoved.Contains((long)s.SUBCATEGORYID)).Select(s => s.SUBCATEGORYID);
                            foreach (var sub in res)
                            {
                                var restrictionSubCategory = new EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
                                {
                                    SUBCATEGORYID = sub,
                                    LASTMODDATETIME = date,
                                    LASTMODUSERID = userId,
                                    REPORTRESTRICTIONCATEGORYVALUEID = categoryToDelete.ID,
                                    INCLUDEALLREPORTS = "Y"
                                };
                                context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.Add(restrictionSubCategory);
                            }
                        }

                    }
                    await context.SaveChangesAsync();
                }
                var updatedCategories = await context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.Where(c => c.RESTRICTIONID == restrictionId).ToListAsync();
                var selectedSubs = subCategoriesToBeUpdate.Where(s => s.IsSubCategorySelected);
                foreach (var s in selectedSubs)
                {
                    var categoryValue = updatedCategories.FirstOrDefault(c => c.CATEGORYID == s.CategoryId);
                    if (categoryValue?.INCLUDEALLSUBCATEGORIES == "Y") continue;
                    var subCat = new EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
                    {
                        SUBCATEGORYID = s.SubCategoryId,
                        LASTMODDATETIME = date,
                        LASTMODUSERID = userId,
                        REPORTRESTRICTIONCATEGORYVALUEID = categoryValue.ID,
                        INCLUDEALLREPORTS = s.IncludeAllReports ? "Y" : "N"
                    };
                    context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.Add(subCat);
                }
                var subCategoriesToDelete = subCategoriesToBeUpdate.Where(s => !s.IsSubCategorySelected);
                foreach(var sub in subCategoriesToDelete)
                {
                    var categoryValueId = updatedCategories.Where(c => c.CATEGORYID == sub.CategoryId).Select(c => c.ID).FirstOrDefault();
                    var entity = await context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.Where(s => s.SUBCATEGORYID == sub.SubCategoryId && s.REPORTRESTRICTIONCATEGORYVALUEID == categoryValueId).FirstOrDefaultAsync();
                    if(entity != null) context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.Remove(entity);
                }

                var categoriesToDelete = reportRestrictionCategoriesToUpdate
                    .Where(rr =>
                        rr.IsCategory &&
                        rr.IsCategorySelected == false)
                    .Select(rr => rr.CategoryId)
                    .ToList();

                var categoriesToBeDeleted = await context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.Where(c => categoriesToDelete.Contains(c.CATEGORYID) && c.RESTRICTIONID == restrictionId).ToListAsync();
                context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.RemoveRange(categoriesToBeDeleted);


                var reportsToBeUpdated = reportRestrictionCategoriesToUpdate
                    .Where(rr =>
                        !rr.IsCategory &&
                        !rr.IsSubCategory &&
                        !string.IsNullOrWhiteSpace(rr.ReportCode) &&
                        rr.IsReportSelected)
                    .Select(rr => new { rr.CategoryId, rr.SubCategoryId, rr.ReportCode })
                    .ToList();
                var reportExists = await context.EMS_REPORT_RESTRICTION_REPORT_VALUE.Where(r => r.RESTRICTIONID == restrictionId).Select(r => r.REPORTCODE).ToListAsync();
                foreach(var r in reportsToBeUpdated)
                {
                    if (reportExists.Contains(r.ReportCode))
                        continue;
                    var reportValue = new EMS_REPORT_RESTRICTION_REPORT_VALUE
                    {
                        RESTRICTIONID = restrictionId,
                        REPORTCODE = r.ReportCode,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId
                    };
                    context.EMS_REPORT_RESTRICTION_REPORT_VALUE.Add(reportValue);
                    
                }

                var reportsToBeDeleted = reportRestrictionCategoriesToUpdate
                    .Where(rr =>
                        !rr.IsCategory &&
                        !rr.IsSubCategory &&
                        !string.IsNullOrWhiteSpace(rr.ReportCode) &&
                        !rr.IsReportSelected)
                    .Select(rr => rr.ReportCode )
                    .ToList();

                foreach (var r in reportsToBeDeleted)
                {
                    var reportValue = context.EMS_REPORT_RESTRICTION_REPORT_VALUE.Where(rv => rv.REPORTCODE == r && rv.RESTRICTIONID == restrictionId).FirstOrDefault();
                    if(reportValue != null) context.EMS_REPORT_RESTRICTION_REPORT_VALUE.Remove(reportValue);
                }

                result.RecordsChanged += await context.SaveChangesAsync();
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
                    IncludeAllSubCategories = context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.Any(cv => cv.RESTRICTIONID == restrictionId && cv.CATEGORYID == c.CATEGORYID && cv.INCLUDEALLSUBCATEGORIES == "Y") ? "Y" : "N",
                    Subcategories = context.LOGI_EMS_REPORT_SUBCATEGORY
                        .Where(s => s.CATEGORYID == c.CATEGORYID)
                        .Select(s => new
                        {
                            Subcategory = s,
                            IsSelected = context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
                                .Any(rs => rs.SUBCATEGORYID == s.SUBCATEGORYID && context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE
                                    .Any(rc => (rc.RESTRICTIONID == restrictionId && rs.REPORTRESTRICTIONCATEGORYVALUEID == rc.ID && s.CATEGORYID == rc.CATEGORYID)))
                                    ? "Y" : "N"
                        })
                        .ToList()
                })
                .ToListAsync();

            var reports = await context.LOGI_EMS_REPORT.Where(r => (r.LOGI_EMS_REPORT_COMPANY.Any(rc => rc.COMPANYID == 0 || rc.COMPANYID == companyId))).ToListAsync();
            var reportValues = await context.EMS_REPORT_RESTRICTION_REPORT_VALUE.Where(rv => rv.RESTRICTIONID == restrictionId).ToListAsync() ;

            var reportRestrictionCategories = categories.Select(c => new ReportRestrictionCategory
            {
                CategoryName = c.Category.CATEGORYNAME,
                CategoryId = c.Category.CATEGORYID,
                ParentId = -1,
                SubCategories = c.Subcategories.Select(s => new ReportRestrictionCategory
                {
                    CategoryName = s.Subcategory.SUBCATEGORYNAME,
                    CategoryId = s.Subcategory.SUBCATEGORYID,
                    ParentId = c.Category.CATEGORYID,
                    SubCategories = GetRespectiveReports(reports, reportValues, c.Category.CATEGORYID, s.Subcategory.SUBCATEGORYID),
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
        private static IList<EMS_REPORT_RESTRICTION_CATEGORY_VALUE> CreateNewCategoryEntity(int userId, IList<long> categories, long restrictionId, string includeAllSubCategories)
        {
            IList<EMS_REPORT_RESTRICTION_CATEGORY_VALUE> restrictionCategories = new List<EMS_REPORT_RESTRICTION_CATEGORY_VALUE>();
            foreach (var category in categories)
            {
                var restrictionCategory = new EMS_REPORT_RESTRICTION_CATEGORY_VALUE
                {
                    CATEGORYID = category,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = userId,
                    RESTRICTIONID = restrictionId,
                    INCLUDEALLSUBCATEGORIES = includeAllSubCategories
                };
                restrictionCategories.Add(restrictionCategory);
            }
            return restrictionCategories;
        }
        [Trace]

        private static EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE CreateNewSubCategoryEntity(int userId, long category, long subCategory)
        {
            var restrictionSubCategory = new EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
            {
                SUBCATEGORYID = subCategory,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                REPORTRESTRICTIONCATEGORYVALUEID = category
            };
            return restrictionSubCategory;
        }
        [Trace]
        private async Task<IList<EMS_REPORT_RESTRICTION_ENTITY>> GetRestrictionToBeDeleted(decimal[] restrictionIds)
        {
            var predicate = PredicateBuilder.True<EMS_REPORT_RESTRICTION_ENTITY>();
            foreach (var restrictionId in restrictionIds)
            {
                predicate = predicate.Or(x => x.RESTRICTIONID == restrictionId);
            }
            var restrictions = await context.EMS_REPORT_RESTRICTION_ENTITY.AsExpandable().Where(predicate).ToListAsync();
            return restrictions;
        }

        [Trace]
        private IList<ReportRestrictionCategory> GetRespectiveReports(List<LOGI_EMS_REPORT> reports, List<EMS_REPORT_RESTRICTION_REPORT_VALUE> reportValues, decimal categoryId, decimal subCategoryId)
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
                        ReportCode = r.REPORTCODE,
                        IsSelected = reportValues.Any(rv => rv.REPORTCODE == r.REPORTCODE) ? "Y" : "N",
                        ParentId = subCategoryId
                    }
                );
            }

            return result;
        }
       
    }
}
