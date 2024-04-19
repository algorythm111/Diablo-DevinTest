using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ReportRestriction;
using EM.Entities.Extensions;
using EM.Entities.FxRates;
using EM.Entities.Results;
using FluentValidation;
using LinqKit;
using NewRelic.Api.Agent;
using Serilog;
using Superpower.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with report restriction database operation.
    /// </summary>
    public class ReportRestrictionRepository : SessionInfoRepository, IReportRestrictionRepository
    {
        private const string ErrorWhileSaving = "There was an error while saving the report restriction.";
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
                Log.Error(validationException, ErrorWhileSaving);
                return result;
            }
            catch (Exception ex)
            {
                result.Errors.Add(ErrorWhileSaving);
                Log.Error(ex, ErrorWhileSaving);
                return result;
            }
            return result;
        }

        /// <inheritdoc cref="IReportRestrictionRepository.UpdateReportRestrictionAsync"/>
        public async Task<ISaveResult> UpdateReportRestrictionAsync(ReportRestrictionToUpdate reportRestrictionToUpdate, int companyId, int userId)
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
                foreach(var category in reportRestrictionToUpdate.Categories)
                {
                    var categoryToBeUpdated = await context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.FindAsync(category.CategoryId);
                    if (categoryToBeUpdated == null)
                    {
                        categoryToBeUpdated = new EMS_REPORT_RESTRICTION_CATEGORY_VALUE
                        {
                            CATEGORYID = category.CategoryId,
                            INCLUDEALLSUBCATEGORIES = "N"
                        };
                        context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE.Add(categoryToBeUpdated);
                    }
                    else
                    {
                        categoryToBeUpdated.CATEGORYID = category.CategoryId;
                    }
                    if (category.IsSelected == "Y")
                    {
                        categoryToBeUpdated.INCLUDEALLSUBCATEGORIES = "Y";
                    }
                    else
                    {
                        foreach (var subCategory in category.SubCategories)
                        {
                            var subCategoryToBeUpdated = await context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE.FindAsync(subCategory.CategoryId);
                            subCategoryToBeUpdated.SUBCATEGORYID = subCategory.CategoryId;
                        }
                    }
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
            var categories = await context.EMS_REPORT_RESTRICTION_CATEGORY_VALUE
                .AsNoTracking()
                .AsExpandable()
                .Where(rr => rr.RESTRICTIONID == restrictionId)
                .GroupJoin(
                    context.EMS_REPORT_CATEGORIES,
                    rr => rr.CATEGORYID,
                    rc => rc.CATEGORYID,
                    (rr, rcGroup) => new { rr, rcGroup }
                )
                .SelectMany(
                    x => x.rcGroup.DefaultIfEmpty(),
                    (x, rc) => new ReportRestrictionCategory
                    {
                        IsSelected = (rc != null) ? "Y" : "N"
                    }
                )
                .ToListAsync();

            foreach (var category in categories) {
                var subCategories = await context.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
                    .AsNoTracking()
                    .AsExpandable()
                    .Where(rr => rr.REPORTRESTRICTIONCATEGORYVALUEID == category.CategoryId)
                    .GroupJoin(
                        context.EMS_REPORT_SUBCATEGORIES,
                        rr => rr.SUBCATEGORYID,
                        rc => rc.SUBCATEGORYID,
                        (rr, rcGroup) => new { rr, rcGroup }
                    )
                    .SelectMany(
                        x => x.rcGroup.DefaultIfEmpty(),
                        (x, rc) => new ReportRestrictionCategory
                        {
                            IsSelected = (rc != null) ? "Y" : "N"
                        }
                    )
                    .ToListAsync();
                category.SubCategories = subCategories;
            }
            return categories;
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
                RESTRICTIONID = newReportRestriction.RestrictionId,
                RESTRICTIONNAME = newReportRestriction.RestrictionName,
                LASTMODUSERID = userId,
                LASTMODDATETIME = DateTime.Now
            };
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
