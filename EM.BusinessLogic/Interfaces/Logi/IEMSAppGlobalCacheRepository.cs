using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Users;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface IEMSAppGlobalCacheRepository
    {
        /// <summary>
        /// Fetch the List of Cache details of a company
        /// </summary>
        /// <returns>List<EMSGlobalCacheDTO></returns>
        List<EMSGlobalCacheDTO> GetCompanyGlobalCacheDetails(int companyId);
        /// <summary>
        /// Fetch the Cache details not specific to any company
        /// </summary>
        /// <returns>EMSGlobalCacheDTO</returns>
        EMSGlobalCacheDTO GetGlobalCacheDetails(string cacheKey = null);
        /// <summary>
        /// Save the new Cache details to the Db
        /// </summary>
        /// <returns>ISaveResult</returns>
        ISaveResult SaveNewGlobalCacheDetails(EMSGlobalCacheDTO data);
        /// <summary>
        /// Updates the existing Cache Details
        /// </summary>
        /// <returns>ISaveResult</returns>
        ISaveResult UpdateGlobalCacheDetails(EMSGlobalCacheDTO data);
        /// <summary>
        /// Deletes the Cache details after token expiry
        /// </summary>
        /// <returns>ISaveResult</returns>
        ISaveResult DeleteSelectedGlobalCacheDetails(string cachekey);
    }
}
