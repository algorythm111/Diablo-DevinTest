using EM.BusinessLogic.Awards;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.GrantAttribute;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces
{
    public interface IGrantAttributeMappingRepository
    {
        /// <summary>
        /// Returns all grant attribute labels of a specified company for award grant type.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="grantId"></param>
        /// <returns></returns>
        IList<GrantAttributeMappingResult> GetAllAwardGrantAttributeLabels(int companyId, int grantId);

        /// <summary>
        /// Returns all grant attribute labels of a specified company for options grant type.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="grantId"></param>
        /// <returns></returns>
        IList<GrantAttributeMappingResult> GetAllOptionGrantAttributeLabels(int companyId, int grantId);

        /// <summary>
        /// Updates grant attribute mapping for option
        /// </summary>
        /// <param name="model"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        ISaveResult UpdateGrantAttributeMapping(IStockOption model, int userId, int companyId);

        /// <summary>
        /// Update grant attribute mapping for awards
        /// </summary>
        /// <param name="model"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        ISaveResult UpdateAwardAttributeMapping(IRestrictedAward model, int userId, int companyId);

        /// <summary>
        /// Update grant attribute values by Id
        /// </summary>
        /// <param name="model"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        Task<IList<GrantAttributeValuesMappingResult>> GetGrantAttributeValuesByIdAsync(decimal grantAttributeId, decimal companyId);
    }
}
