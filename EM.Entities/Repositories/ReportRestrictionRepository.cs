using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ReportRestriction;
using EM.Entities.Extensions;
using EM.Entities.Reports;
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
        public async Task<ISaveResult> UpdateReportRestrictionNameAsync(ReportRestrictionToUpdate reportRestrictionToUpdate, int companyId, int userId)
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
        public async Task<ISaveResult> UpdateCategoriesAndSubCategoriesAsync(IList<ReportRestrictionCategoriesToUpdate> reportRestrictionCategoriesToUpdate, int companyId, int userId)
        {
            var result = new SaveResult();
            try
            {
                if (reportRestrictionCategoriesToUpdate is null || reportRestrictionCategoriesToUpdate.FirstOrDefault()?.RestrictionId is null)
                    throw new ValidationException(ErrorWhileUpdateCategories);

                var restrictionId = reportRestrictionCategoriesToUpdate.FirstOrDefault().RestrictionId;
                var categoriesToBeUpdated = await context.EMS_REPORT_CATEGORIES
                    .Where(category => reportRestrictionCategoriesToUpdate.Any(rr => rr.IsCategory == true && rr.IsCategorySelected))
                    .ToListAsync();
                var categoriesToBeDeleted = await context.EMS_REPORT_CATEGORIES
                    .Where(category => reportRestrictionCategoriesToUpdate.Any(rr => rr.IsCategory == true && !rr.IsCategorySelected))
                    .ToListAsync();
                var categoryEntities = CreateNewCategoryEntity(userId, categoriesToBeUpdated, restrictionId);
                var categoryEntitiesToBeDeleted = CreateNewCategoryEntity(userId, categoriesToBeDeleted, restrictionId);
                context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.AddRange(categoryEntities);

                var subCategoriesToBeUpdated = await context.EMS_REPORT_SUBCATEGORIES
                    .Where(category => reportRestrictionCategoriesToUpdate.Any(rr => rr.IsSubCategory == true && rr.IsSubCategorySelected))
                    .ToListAsync();
                var subCategoriesToBeDeleted = await context.EMS_REPORT_SUBCATEGORIES
                    .Where(category => reportRestrictionCategoriesToUpdate.Any(rr => rr.IsSubCategory == true && !rr.IsSubCategorySelected))
                    .ToListAsync();

                foreach (var categoryEntity in categoryEntities)
                {
                    foreach (var subCategoryToBeUpdated in subCategoriesToBeUpdated)
                    {
                        if (categoryEntity.CATEGORYID.Equals(subCategoryToBeUpdated.CATEGORYID)) {
                            var entity = CreateNewSubCategoryEntity(userId, categoryEntity, subCategoryToBeUpdated);
                            context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.Add(entity);
                        }
                    }
                }

                foreach (var categoryEntityToBeDeleted in categoryEntitiesToBeDeleted)
                {
                    foreach (var subCategoryToBeDeleted in subCategoriesToBeDeleted)
                    {
                        if (categoryEntityToBeDeleted.CATEGORYID.Equals(subCategoryToBeDeleted.CATEGORYID)) {
                            var entity = CreateNewSubCategoryEntity(userId, categoryEntityToBeDeleted, subCategoryToBeDeleted);
                            context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.Remove(entity);
                        }
                    }
                }
                context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.RemoveRange(categoryEntitiesToBeDeleted);

                result.RecordsChanged += await context.SaveChangesAsync();
            }
            catch (ValidationException validationException)
            {
                result.Errors.Add(validationException.Message);
                Log.Error(validationException, ErrorWhileUpdateCategories);
                return result;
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
                                    .Any(rc => rc.CATEGORYID == rs.REPORTRESTRICTIONCATEGORYVALUEID && rc.RESTRICTIONID == restrictionId))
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
                SubCategories = c.Subcategories.Select(s => new ReportRestrictionCategory
                {
                    CategoryName = s.Subcategory.SUBCATEGORYNAME,
                    CategoryId = s.Subcategory.SUBCATEGORYID,
                    IsSelected = s.IsSelected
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
        private static IList<EMS_REPORT_RESTRICTION_CATEGORY_VALUE> CreateNewCategoryEntity(int userId, IList<EMS_REPORT_CATEGORY> categories, decimal restrictionId)
        {
            IList<EMS_REPORT_RESTRICTION_CATEGORY_VALUE> restrictionCategories = new List<EMS_REPORT_RESTRICTION_CATEGORY_VALUE>();
            foreach (var category in categories)
            {
                var restrictionCategory = new EMS_REPORT_RESTRICTION_CATEGORY_VALUE
                {
                    CATEGORYID = category.CATEGORYID,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = userId,
                    RESTRICTIONID = restrictionId,
            };
                restrictionCategories.Add(restrictionCategory);
            }
            return restrictionCategories;
        }
        [Trace]

        private static EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE CreateNewSubCategoryEntity(int userId, EMS_REPORT_RESTRICTION_CATEGORY_VALUE category, EMS_REPORT_SUBCATEGORY subCategory)
        {
            var restrictionSubCategory = new EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
            {
                SUBCATEGORYID = subCategory.SUBCATEGORYID,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                REPORTRESTRICTIONCATEGORYVALUEID = category.ID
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
