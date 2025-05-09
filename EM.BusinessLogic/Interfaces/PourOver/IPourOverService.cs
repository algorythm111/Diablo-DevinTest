using EM.BusinessLogic.PourOver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.PourOver
{
    public interface IPourOverService
    {
        /// <summary>
        /// Get list of pour over activity types
        /// </summary>
        Task<IList<PourOverActivityTypeResult>> GetPourOverActivityTypes();
    }
}
