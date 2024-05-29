using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ReportRestriction;
using FluentValidation;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.EnterpriseServices;
using System.Linq;
using System.Threading.Tasks;
using TransactionAttribute = NewRelic.Api.Agent.TransactionAttribute;

namespace EM.BusinessLogic.Services
{
    /// <summary>
    /// Defining the contract for working with report restriction business operation.
    /// </summary>
    public class ReportRestrictionService : IReportRestrictionService
    {
        private const string NameAlreadyExists = "Report Restriction Name already exists.";

        private readonly IReportRestrictionRepository _reportRestrictionRepo;

        public ReportRestrictionService(IReportRestrictionRepository reportRestrictionRepo)
        {
            _reportRestrictionRepo = reportRestrictionRepo;
        }
        /// <inheritdoc cref="IReportRestrictionService.CreateReportRestrictionAsync"/>
        [Transaction]
        public async Task<ISaveResult> CreateReportRestrictionAsync(ReportRestrictionToCreate newReportRestriction, int companyId, int userId)
        {
            try
            {
                var allNamedReportRestrictions = await _reportRestrictionRepo.GetAllReportRestrictionsAsync(companyId);

                //Validating if named restriction already exists.
                if (allNamedReportRestrictions.Any(s => s.RestrictionName.Equals(newReportRestriction.RestrictionName.Trim(), StringComparison.OrdinalIgnoreCase)))
                    throw new ValidationException(NameAlreadyExists);

                var result = await _reportRestrictionRepo.CreateReportRestrictionAsync(newReportRestriction, companyId, userId);
                return result;
            }
            catch (ValidationException ex)
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(new[] { ex.Message });
            }
        }

        /// <inheritdoc cref="IReportRestrictionService.DeleteReportRestrictionAsync"/>
        [Transaction]
        public async Task<ISaveResult> DeleteReportRestrictionAsync(decimal[] restrictionIds)
        {
            var result = await _reportRestrictionRepo.DeleteReportRestrictionAsync(restrictionIds);
            return result;
        }
        /// <inheritdoc cref="IReportRestrictionService.GetReportRestrictionsAsync"/>
        [Transaction]
        public async Task<IList<ReportRestrictionResult>> GetReportRestrictionsAsync(int companyId)
        {
            var restrictions = await _reportRestrictionRepo.GetAllReportRestrictionsAsync(companyId);
            return restrictions;
        }
        
        /// <inheritdoc cref="IReportRestrictionService.GetReportRestrictionCategoriesAsync"/>
        [Transaction]
        public async Task<IList<ReportRestrictionCategory>> GetReportRestrictionCategoriesAsync(decimal restrictionId, int companyId)
        {
            var restrictions = await _reportRestrictionRepo.GetReportRestrictionCategoriesAsync(restrictionId, companyId);
            return restrictions;
        }

        /// <inheritdoc cref="IReportRestrictionService.UpdateReportRestrictionNameAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdateReportRestrictionNameAsync(ReportRestrictionToUpdate reportRestrictionToUpdate, int userId, int companyId)
        {
            try
            {
                var allNamedReportRestrictions = await _reportRestrictionRepo.GetAllReportRestrictionsAsync(companyId);

                //Validating if named restriction already exists.
                if (allNamedReportRestrictions.Any(s => s.RestrictionName.Equals(reportRestrictionToUpdate.RestrictionName.Trim(), StringComparison.OrdinalIgnoreCase)))
                    throw new ValidationException(NameAlreadyExists);

                var updatedRestrictions = await _reportRestrictionRepo.UpdateReportRestrictionNameAsync(reportRestrictionToUpdate, userId);
                return updatedRestrictions;
            }
            catch (ValidationException ex)
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(new[] { ex.Message });
            }
        }

        /// <inheritdoc cref="IReportRestrictionService.UpdateCategoriesAndSubCategoriesAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdateCategoriesAndSubCategoriesAsync(IList<ReportRestrictionCategoriesToUpdate> reportRestrictionCategoriesToUpdate, int userId, decimal restrictionId)
        {
            var updatedRestrictions = await _reportRestrictionRepo.UpdateCategoriesAndSubCategoriesAsync(reportRestrictionCategoriesToUpdate, userId, restrictionId);
            return updatedRestrictions;
        }
    }
}
