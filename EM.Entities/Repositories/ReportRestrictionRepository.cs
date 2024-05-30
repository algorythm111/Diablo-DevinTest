using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ReportRestriction;
using EM.Entities.Extensions;
using EM.Entities.Reports;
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
        public async Task<ISaveResult> UpdateCategoriesAndSubCategoriesAsync(IList<ReportRestrictionCategoriesToUpdate> reportRestrictionCategoriesToUpdate, int userId, decimal restrictionId)
        {
            var result = new SaveResult();
            try
            {

                if (reportRestrictionCategoriesToUpdate is null)
                    throw new ValidationException(ErrorWhileUpdateCategories);

                var date = DateTime.Now;

                var categoriesToUpdate = reportRestrictionCategoriesToUpdate
                    .Where(rr =>
                        rr.IsCategory &&
                        rr.IsCategorySelected == true &&
                        rr.IncludeAllSubCategories == false)
                    .Select(rr => rr.CategoryId)
                    .ToList();

                var categoryUpdateEntities = CreateNewCategoryEntity(userId, categoriesToUpdate, restrictionId, "N");
                context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.AddRange(categoryUpdateEntities);


                var categoriesToDelete = reportRestrictionCategoriesToUpdate
                    .Where(rr =>
                        rr.IsCategory &&
                        rr.IsCategorySelected == false)
                    .Select(rr => rr.CategoryId)
                    .ToList();

                var categoriesToBeDeleted = await context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.Where(c => categoriesToDelete.Contains(c.CATEGORYID) && c.RESTRICTIONID == restrictionId).ToListAsync();
                context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.RemoveRange(categoriesToBeDeleted);

                var categoriesWithSubToBeUpdate = reportRestrictionCategoriesToUpdate
                .Where(rr =>
                    rr.IsCategory &&
                    rr.IncludeAllSubCategories == true)
                .Select(rr => rr.CategoryId)
                .ToList();

                var categoriesWithSubEntities = CreateNewCategoryEntity(userId, categoriesWithSubToBeUpdate, restrictionId, "Y");
                context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.AddRange(categoriesWithSubEntities);
                await context.SaveChangesAsync();

                var subCategoriesToBeUpdate = reportRestrictionCategoriesToUpdate
                    .Where(rr =>
                        rr.IsSubCategory &&
                        rr.IsSubCategorySelected)
                    .Select(rr => rr.SubCategoryId)
                    .ToList();
                var subCategoriesToBeUpdated = await context.EMS_REPORT_SUBCATEGORIES
                    .LeftJoin(
                        context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE,
                        subcategory => subcategory.CATEGORYID,
                        categoryValue => categoryValue.CATEGORYID,
                        (subcategory, categoryValue) => new { Subcategory = subcategory, CategoryValue = categoryValue }
                    )
                    .Where(joinResult => subCategoriesToBeUpdate.Contains(joinResult.Subcategory.SUBCATEGORYID) &&
                    categoriesToUpdate.Contains(joinResult.CategoryValue.CATEGORYID) &&
                    joinResult.CategoryValue.RESTRICTIONID == restrictionId)
                    .Select(joinResult => new
                    {
                        SUBCATEGORYID = joinResult.Subcategory.SUBCATEGORYID,
                        CATEGORYID = joinResult.CategoryValue.CATEGORYID,
                        REPORTRESTRICTIONCATEGORYVALUEID = (decimal)joinResult.CategoryValue.ID
                    })
                    .ToListAsync();

                foreach (var subCategory in subCategoriesToBeUpdated)
                {
                    var restrictionSubCategory = new EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
                    {
                        SUBCATEGORYID = subCategory.SUBCATEGORYID,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId,
                        REPORTRESTRICTIONCATEGORYVALUEID = subCategory.REPORTRESTRICTIONCATEGORYVALUEID,
                        INCLUDEALLREPORTS = reportRestrictionCategoriesToUpdate.Where(rr => rr.CategoryId == subCategory.CATEGORYID && rr.SubCategoryId == subCategory.SUBCATEGORYID && rr.IsSubCategory).Select(rr => rr.IncludeAllReports).FirstOrDefault() ? "Y" : "N"
                    };
                    context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.Add(restrictionSubCategory);
                }

                var categoriesWithSubToBeUpdated = await context.EMS_REPORT_SUBCATEGORIES
                    .LeftJoin(context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE,
                        subcategory => subcategory.SUBCATEGORYID,
                        subcategoryValue => subcategoryValue.SUBCATEGORYID,
                        (subcategory, subcategoryValue) => new { Subcategory = subcategory, SubcategoryValue = subcategoryValue })
                    .LeftJoin(context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE,
                        joinResult => joinResult.Subcategory.CATEGORYID,
                        categoryValue => categoryValue.CATEGORYID,
                        (joinResult, categoryValue) => new { Subcategory = joinResult.Subcategory, CategoryValue = categoryValue })
                    .Where(joinResult => categoriesWithSubToBeUpdate.Contains(joinResult.CategoryValue.CATEGORYID) &&
                    joinResult.CategoryValue.RESTRICTIONID == restrictionId)
                    .Select(joinResult => new
                    {
                        SUBCATEGORYID = joinResult.Subcategory.SUBCATEGORYID,
                        REPORTRESTRICTIONCATEGORYVALUEID = (decimal)joinResult.CategoryValue.ID
                    })
                    .ToListAsync();

                foreach (var subCategory in categoriesWithSubToBeUpdated)
                {
                    var restrictionSubCategory = new EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
                    {
                        SUBCATEGORYID = subCategory.SUBCATEGORYID,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId,
                        REPORTRESTRICTIONCATEGORYVALUEID = subCategory.REPORTRESTRICTIONCATEGORYVALUEID
                    };
                    context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.Add(restrictionSubCategory);
                }

                var subCategoriesToBeDelete = reportRestrictionCategoriesToUpdate
                    .Where(rr =>
                        rr.IsSubCategory &&
                        !rr.IsSubCategorySelected)
                    .Select(rr => rr.SubCategoryId)
                    .ToList();

                var subCategoriesToBeDeleted = await context.EMS_REPORT_SUBCATEGORIES
                    .LeftJoin(
                        context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE,
                        subcategory => subcategory.CATEGORYID,
                        categoryValue => categoryValue.CATEGORYID,
                        (subcategory, categoryValue) => new { Subcategory = subcategory, CategoryValue = categoryValue }
                    )
                    .LeftJoin(
                        context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE,
                        joinResult => joinResult.Subcategory.SUBCATEGORYID,
                        subcategoryValue => subcategoryValue.SUBCATEGORYID,
                        (joinResult, subcategoryValue) => new { JoinResult = joinResult, SubcategoryValue = subcategoryValue }
                    )
                    .Where(joinResult =>
                        subCategoriesToBeDelete.Contains(joinResult.JoinResult.Subcategory.SUBCATEGORYID) &&
                        categoriesToUpdate.Contains(joinResult.JoinResult.CategoryValue.CATEGORYID) &&
                        joinResult.JoinResult.CategoryValue.RESTRICTIONID == restrictionId
                    )
                    .Select(joinResult => joinResult.SubcategoryValue)
                    .ToListAsync();


                context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.RemoveRange(subCategoriesToBeDeleted);


                var reportsToBeUpdated = reportRestrictionCategoriesToUpdate
                    .Where(rr =>
                        !rr.IsCategory &&
                        !rr.IsSubCategory &&
                        !string.IsNullOrWhiteSpace(rr.ReportCode) &&
                        rr.IsReportSelected)
                    .Select(rr => new { rr.CategoryId, rr.SubCategoryId, rr.ReportCode })
                    .ToList();

                foreach(var r in reportsToBeUpdated)
                {
                    var isIncludeAll = reportRestrictionCategoriesToUpdate.Where(rr => rr.CategoryId == r.CategoryId && rr.SubCategoryId == r.SubCategoryId && rr.IsSubCategory).Select(rr => rr.IncludeAllReports).FirstOrDefault();
                    if(!isIncludeAll)
                    {
                        var reportValue = new EMS_REPORT_RESTRICTION_REPORT_VALUE
                        {
                            RESTRICTIONID = restrictionId,
                            REPORTCODE = r.ReportCode,
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODUSERID = userId
                        };
                        context.EMS_REPORT_RESTRICTION_REPORT_VALUE.Add(reportValue);
                    }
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
                    context.EMS_REPORT_RESTRICTION_REPORT_VALUE.Remove(reportValue);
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
            var categories = await context.EMS_REPORT_CATEGORIES
                .Select(c => new
                {
                    Category = c,
                    Subcategories = context.EMS_REPORT_SUBCATEGORIES
                        .Where(s => s.CATEGORYID == c.CATEGORYID)
                        .Select(s => new
                        {
                            Subcategory = s,
                            IsSelected = context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
                                .Any(rs => rs.SUBCATEGORYID == s.SUBCATEGORYID && context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE
                                    .Any(rc => rc.RESTRICTIONID == restrictionId && rs.REPORTRESTRICTIONCATEGORYVALUEID == rc.ID && s.CATEGORYID == rc.CATEGORYID ))
                                    ? "Y" : "N"
                        })
                        .ToList()
                })
                .ToListAsync();

            var reports = await context.EMS_REPORTS.Where(r => (r.EMS_REPORT_COMPANY.Any(rc => rc.COMPANYID == 0 || rc.COMPANYID == companyId))).ToListAsync();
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
                    IsSelected = s.IsSelected,
                    ParentId = c.Category.CATEGORYID,
                    SubCategories = GetRespectiveReports(reports, reportValues, c.Category.CATEGORYID, s.Subcategory.SUBCATEGORYID)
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
                    result.Errors.Add($"Cannot delete report restriction entity {restriction.RESTRICTIONNAME} as it has associated user mappings.");
                    continue;
                }

                restriction.ISDELETED = "Y";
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
        private static IList<EMS_REPORT_RESTRICTION_CATEGORY_VALUE> CreateNewCategoryEntity(int userId, IList<decimal> categories, decimal restrictionId, string includeAllSubCategories)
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

        private static EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE CreateNewSubCategoryEntity(int userId, decimal category, decimal subCategory)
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
        private IList<ReportRestrictionCategory> GetRespectiveReports(List<EMS_REPORT> reports, List<EMS_REPORT_RESTRICTION_REPORT_VALUE> reportValues, decimal categoryId, decimal subCategoryId)
        {
            var result = new List<ReportRestrictionCategory>();
            var requiredReports = reports.Where(r => r.CATEGORYID == categoryId && r.SUBCATEGORYID == subCategoryId);
            foreach(var r in requiredReports)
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
