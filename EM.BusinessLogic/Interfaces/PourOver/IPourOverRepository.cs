using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.PourOver;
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
        /// Save pour over
        /// </summary>  
        Task<ISaveResult> CreatePlanPourOver(PourOverToCreate pourOverToCreate, int companyId, int userId);

        /// <summary>
        /// Get plan list by company id and plan id
        /// </summary>
        Task<IList<PourOverResult>> GetPlanPourOver(int companyId, int planId);
    }
}
