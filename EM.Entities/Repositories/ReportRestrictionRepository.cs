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
        public async Task<ISaveResult> UpdateCategoriesAndSubCategoriesAsync(IList<ReportRestrictionCategoriesToUpdate> reportRestrictionCategoriesToUpdate, int userId)
        {
            var result = new SaveResult();
            try
            {

                if (reportRestrictionCategoriesToUpdate is null)
                    throw new ValidationException(ErrorWhileUpdateCategories);

                var restrictionId = reportRestrictionCategoriesToUpdate.FirstOrDefault().RestrictionId;
                var date = DateTime.Now;

                var categoriesToUpdate = reportRestrictionCategoriesToUpdate
                    .Where(rr =>
                        rr.IsCategory &&
                        rr.IsCategorySelected == true)
                    .Select(rr => rr.CategoryId)
                    .ToList();
                //var categoriesWithSubToBeUpdated = await context.EMS_REPORT_CATEGORIES
                //    .Where(category => reportRestrictionCategoriesToUpdate.Any(rr => rr.IsCategory && rr.IsCategorySelected == true))
                //    .Select(cat => cat.CATEGORYID)
                //    .ToListAsync();
                //var categoriesToBeUpdated = await context.EMS_REPORT_CATEGORIES
                //    .Where(category => reportRestrictionCategoriesToUpdate.Any(rr => rr.IsCategory && rr.IsCategorySelected == null))
                //    .Select(cat => cat.CATEGORYID)
                //    .ToListAsync();
                //var categoriesToBeDeleted = await context.EMS_REPORT_CATEGORIES
                //    .Where(category => reportRestrictionCategoriesToUpdate.Any(rr => rr.IsCategory && rr.IsCategorySelected == false))
                //    .Select(cat => cat.CATEGORYID)
                //    .ToListAsync();
                //var categoryWithSubEntities = CreateNewCategoryEntity(userId, categoriesWithSubToBeUpdated, restrictionId, "Y");
                //var categoryEntities = CreateNewCategoryEntity(userId, categoriesToBeUpdated, restrictionId, "N");
                //var categoryEntitiesToBeDeleted = CreateNewCategoryEntity(userId, categoriesToBeDeleted, restrictionId, "N");
                var categoriesToBeUpdated = await context.EMS_REPORT_CATEGORIES
                    .LeftJoin(context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE,
                        category => category.CATEGORYID,
                        categoryValue => categoryValue.CATEGORYID,
                        (category, categoryValue) => new { Category = category, CategoryValue = categoryValue })
                    .Where(joinResult => categoriesToUpdate.Contains(joinResult.Category.CATEGORYID))
                    .Select( x => x.Category.CATEGORYID)
                    .ToListAsync();
                var categoryUpdateEntities = CreateNewCategoryEntity(userId,categoriesToBeUpdated, restrictionId, "N");
                context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.AddRange(categoryUpdateEntities);


                var categoriesToDelete = reportRestrictionCategoriesToUpdate
                    .Where(rr =>
                        rr.IsCategory &&
                        rr.IsCategorySelected == false)
                    .Select(rr => rr.CategoryId)
                    .ToList();
                var categoriesToBeDeleted = await context.EMS_REPORT_CATEGORIES
                    .LeftJoin(context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE,
                        category => category.CATEGORYID,
                        categoryValue => categoryValue.CATEGORYID,
                        (category, categoryValue) => new { Category = category, CategoryValue = categoryValue })
                    .Where(joinResult => categoriesToDelete.Contains(joinResult.Category.CATEGORYID))
                    .Select(x => x.Category.CATEGORYID)
                    .ToListAsync();

                var categoryDeleteEntities = CreateNewCategoryEntity(userId, categoriesToBeDeleted, restrictionId, "N");
                context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.AddRange(categoryDeleteEntities);

                var subCategoriesToBeUpdate = reportRestrictionCategoriesToUpdate
                    .Where(rr =>
                        rr.IsSubCategory &&
                        rr.IsSubCategorySelected)
                    .Select(rr => rr.SubCategoryId)
                    .ToList();
                var subCategoriesToBeUpdated = await context.EMS_REPORT_SUBCATEGORIES
                    .LeftJoin(context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE,
                        subcategory => subcategory.SUBCATEGORYID,
                        subcategoryValue => subcategoryValue.SUBCATEGORYID,
                        (subcategory, subcategoryValue) => new { Subcategory = subcategory, SubcategoryValue = subcategoryValue })
                    .Where(joinResult => categoriesToDelete.Contains(joinResult.Subcategory.SUBCATEGORYID))
                    .Select(joinResult => new 
                    {
                        SUBCATEGORYID = joinResult.Subcategory.SUBCATEGORYID,
                        REPORTRESTRICTIONCATEGORYVALUEID = joinResult.Subcategory.CATEGORYID,
                    })
                    .ToListAsync();
                foreach (var subCategory in subCategoriesToBeUpdated)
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

                var categoriesWithSubToBeUpdate = reportRestrictionCategoriesToUpdate
                    .Where(rr =>
                        rr.IsCategory &&
                        rr.IncludeAllSubCategories == true)
                    .Select(rr => rr.CategoryId)
                    .ToList();

                var categoriesWithSub = await context.EMS_REPORT_CATEGORIES
                    .LeftJoin(context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE,
                        category => category.CATEGORYID,
                        categoryValue => categoryValue.CATEGORYID,
                        (category, categoryValue) => new { Category = category, CategoryValue = categoryValue })
                    .Where(joinResult => categoriesWithSubToBeUpdate.Contains(joinResult.Category.CATEGORYID))
                    .Select(x => x.Category.CATEGORYID)
                    .ToListAsync();

                var categoriesWithSubEntities = CreateNewCategoryEntity(userId, categoriesWithSub, restrictionId, "N");
                context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.AddRange(categoriesWithSubEntities);

                var categoriesWithSubToBeUpdated = await context.EMS_REPORT_SUBCATEGORIES
                    .LeftJoin(context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE,
                        subcategory => subcategory.SUBCATEGORYID,
                        subcategoryValue => subcategoryValue.SUBCATEGORYID,
                        (subcategory, subcategoryValue) => new { Subcategory = subcategory, SubcategoryValue = subcategoryValue })
                    .Where(joinResult => categoriesWithSubToBeUpdate.Contains(joinResult.Subcategory.CATEGORYID))
                    .Select(joinResult => new
                    {
                        SUBCATEGORYID = joinResult.Subcategory.SUBCATEGORYID,
                        REPORTRESTRICTIONCATEGORYVALUEID = joinResult.Subcategory.CATEGORYID,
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
                    .LeftJoin(context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE,
                        subcategory => subcategory.SUBCATEGORYID,
                        subcategoryValue => subcategoryValue.SUBCATEGORYID,
                        (subcategory, subcategoryValue) => new { Subcategory = subcategory, SubcategoryValue = subcategoryValue })
                    .Where(joinResult => subCategoriesToBeDelete.Contains(joinResult.Subcategory.SUBCATEGORYID))
                    .Select(joinResult => new
                    {
                        SUBCATEGORYID = joinResult.Subcategory.SUBCATEGORYID,
                        REPORTRESTRICTIONCATEGORYVALUEID = joinResult.Subcategory.CATEGORYID,
                    })
                    .ToListAsync();
                foreach (var subCategory in subCategoriesToBeDeleted)
                {
                    var restrictionSubCategory = new EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
                    {
                        SUBCATEGORYID = subCategory.SUBCATEGORYID,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId,
                        REPORTRESTRICTIONCATEGORYVALUEID = subCategory.REPORTRESTRICTIONCATEGORYVALUEID
                    };
                    context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.Remove(restrictionSubCategory);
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
        public async Task<IList<ReportRestrictionCategory>> GetReportRestrictionCategoriesAsync(decimal restrictionId)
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
                                    .Any(rc => rc.ID == rs.REPORTRESTRICTIONCATEGORYVALUEID && rc.RESTRICTIONID == restrictionId))
                                    ? "Y" : "N"
                        })
                        .ToList()
                })
                .ToListAsync();

            var reportRestrictionCategories = categories.Select(c => new ReportRestrictionCategory
            {
                CategoryName = c.Category.CATEGORYNAME,
                CategoryId = c.Category.CATEGORYID,
                IsSelected = context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE
                    .Any(r => r.CATEGORYID == c.Category.CATEGORYID && r.RESTRICTIONID == restrictionId) ? "Y" : "N",
                ParentId = -1,
                SubCategories = c.Subcategories.Select(s => new ReportRestrictionCategory
                {
                    CategoryName = s.Subcategory.SUBCATEGORYNAME,
                    CategoryId = s.Subcategory.SUBCATEGORYID,
                    IsSelected = s.IsSelected,
                    ParentId = c.Category.CATEGORYID
                })
                .OrderBy(x => x.CategoryName)
                .ToList()
            }).ToList();

            return reportRestrictionCategories;
        }
        ///  <inheritdoc cref="=IReportRestrictionRepository.DeleteReportRestrictionAsync"/>
        [Transaction]
        public async Task<ISaveResult> DeleteReportRestrictionAsync(decimal[] restrictionIds)
        {
            var result = new SaveResult();
            try
            {
                var restrictions = await GetRestrictionToBeDeleted(restrictionIds);
                if (restrictions.Count() != restrictionIds.Length)
                {
                    result.Errors.Add(RestrictionNotFound);
                    return result;
                }
                foreach (var restriction in restrictions)
                {
                    restriction.ISDELETED = "Y";
                }
                //context.EMS_REPORT_RESTRICTION_ENTITY.RemoveRange(restrictions);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                result.Errors.Add(ErrorWhileDeleting);
                Log.Error(ex, ErrorWhileDeleting);
                return result;
            }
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
       
    }
}
