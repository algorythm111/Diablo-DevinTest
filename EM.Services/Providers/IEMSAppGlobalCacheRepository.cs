using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.BatchStatus;
using EM.DTO.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Providers
{
    public interface IEMSAppGlobalCacheRepository
    {
        List<EMSGlobalCacheDTO> GetCompanyGlobalCacheDetails(int companyId);
        List<EMSGlobalCacheDTO> GetGlobalCacheDetails();
        ISaveResult SaveNewGlobalcacheDetails(EMSGlobalCacheDTO data);
        ISaveResult UpdateGlobalcacheDetails(EMSGlobalCacheDTO data);
        ISaveResult DeleteSelectedGlobalcacheDetails(string cachekey);
    }
}
