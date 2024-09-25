using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Users;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface IEMSAppGlobalCacheRepository
    {
        List<EMSGlobalCacheDTO> GetCompanyGlobalCacheDetails(int companyId);
        EMSGlobalCacheDTO GetGlobalCacheDetails(string cacheKey = null);
        ISaveResult SaveNewGlobalCacheDetails(EMSGlobalCacheDTO data);
        ISaveResult UpdateGlobalCacheDetails(EMSGlobalCacheDTO data);
        ISaveResult DeleteSelectedGlobalCacheDetails(string cachekey);
    }
}
