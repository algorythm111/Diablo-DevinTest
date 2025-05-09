using EM.BusinessLogic.GrantAttribute;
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
    }
}
