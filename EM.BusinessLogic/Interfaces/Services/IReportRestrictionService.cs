using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ParticipantAttribute;
using EM.BusinessLogic.ReportRestriction;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Services
{
    /// <summary>
    /// Expose the contract for working with report restriction business operation.
    /// </summary>
    public interface IReportRestrictionService
    {
        /// <summary>
        /// Validating & processing business operation for creating a new report restriction.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="newReportRestriction"></param>
        Task<ISaveResult> CreateReportRestrictionAsync(ReportRestrictionToCreate newReportRestriction, int companyId, int userId);

        /// <summary>
        /// Validating & processing business operation for updating a report restriction.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="reportRestrictionToUpdate"></param>
        /// <param name="companyId"></param>
        Task<ISaveResult> UpdateReportRestrictionNameAsync(ReportRestrictionToUpdate reportRestrictionToUpdate, int userId, int companyId);
        
        /// <summary>
        /// Validating & processing business operation for updating categories and subcategories.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="reportRestrictionCategoriesToUpdate"></param>
        /// <param name="restrictionId"></param>
        Task<ISaveResult> UpdateCategoriesAndSubCategoriesAsync(IList<ReportRestrictionCategoriesToUpdate> reportRestrictionCategoriesToUpdate, int userId, decimal restrictionId);

        /// <summary>
        /// Returns all the report restrictions.
        /// </summary>
        /// <param name="companyId"></param>
        Task<IList<ReportRestrictionResult>> GetReportRestrictionsAsync(int companyId);

        /// <summary>
        /// Returns the categories and subcategories of the selected report restrictions.
        /// </summary>
        /// <param name="restrictionId"></param>
        Task<IList<ReportRestrictionCategory>> GetReportRestrictionCategoriesAsync(decimal restrictionId, int companyId);

        /// <summary>
        /// Delete a report restriction.
        /// </summary>
        /// <param name="restrictionIds"></param>
        Task<ISaveResult> DeleteReportRestrictionAsync(decimal[] restrictionIds);
    }
}
