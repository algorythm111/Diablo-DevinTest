using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.PourOver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.PourOver
{
    /// <summary>
    /// PourOver repository interface
    /// </summary>
    public interface IPourOverRepository
    {
        /// <summary>
        /// Get list of pour over activity types
        /// </summary>
        Task<IList<PourOverActivityTypeResult>> GetPourOverActivityTypes();

        /// <summary>
        /// Create pour over from one plan to another.
        /// </summary>  
        Task<ISaveResult> CreatePlanPourOver(PourOverToCreate pourOverToCreate, int companyId, int userId);

        /// <summary>
        /// Get the list of Plan Pour Over 
        /// </summary>
        Task<IList<PourOverResult>> GetPlanPourOver(int companyId, int planId);
        
        /// <summary>
        /// Get the count of shares from activity type
        /// </summary>
        decimal GetCountFromActivityType(int activityTypeId, decimal companyId, decimal planId, DateTime effectiveDate);

        /// <summary>
        /// Check source plan is expired or not to pour over remaining share
        /// </summary>
        Task<bool> isPlanExpired(decimal planId);

        /// <summary>
        /// Check if there is a duplicate activity type for the same effective date.
        /// </summary>
        Task<bool> isDuplicateActivityTypeForSameEffectiveDate(int companyId, decimal sourcePlanId, int activityTypeId, DateTime effectiveDate);
    }
}
