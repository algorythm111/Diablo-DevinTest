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
        /// Create pour over from one plan to another.
        /// </summary>  
        Task<ISaveResult> CreatePlanPourOver(PourOverToCreate pourOverToCreate, int companyId, int userId);

        /// <summary>
        /// Get the list of Plan Pour Over 
        /// </summary>
        Task<IList<PourOverResult>> GetPlanPourOver(int companyId, int planId);
    }
}
