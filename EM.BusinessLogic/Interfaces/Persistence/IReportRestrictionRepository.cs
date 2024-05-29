using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ParticipantAttribute;
using EM.BusinessLogic.ReportRestriction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    /// <summary>
    /// Expose the contract for working with report restriction business operation.
    /// </summary>
    
    public interface IReportRestrictionRepository
    {
        /// <summary>
        /// Create a new report restriction.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="newReportRestriction"></param>
        Task<ISaveResult> CreateReportRestrictionAsync(ReportRestrictionToCreate newReportRestriction, int companyId, int userId);

        /// <summary>
        /// Update report restriction.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="reportRestrictionToUpdate"></param>
        Task<ISaveResult> UpdateReportRestrictionNameAsync(ReportRestrictionToUpdate reportRestrictionToUpdate, int userId);

        /// <summary>
        /// Update categories and subcategories.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="reportRestrictionCategoriesToUpdate"></param>
        /// <param name="restrictionId"></param>
        Task<ISaveResult> UpdateCategoriesAndSubCategoriesAsync(IList<ReportRestrictionCategoriesToUpdate> reportRestrictionCategoriesToUpdate, int userId, decimal restrictionId);

        /// <summary>
        /// Returns all the report restrictions.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<ReportRestrictionResult>> GetAllReportRestrictionsAsync(int companyId);

        /// <summary>
        /// Returns the categories and subcategories of the selected report restrictions.
        /// </summary>
        /// <param name="restrictionId"></param>
        /// <returns></returns>
        Task<IList<ReportRestrictionCategory>> GetReportRestrictionCategoriesAsync(decimal restrictionId, int companyId);

        /// <summary>
        /// Delete a report restriction.
        /// </summary>
        /// <param name="restrictionIds"></param>
        Task<ISaveResult> DeleteReportRestrictionAsync(decimal[] restrictionIds);
    }
}
