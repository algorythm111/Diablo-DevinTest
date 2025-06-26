using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.FieldLevelRestriction;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IRestrictionService
    {
        Task<IList<UserRestrictionsToGet>> GetUserRestrictionsAsync(int companyId);
        Task<ISaveResult> SaveUserRestrictionAsync(UserRestrictionsToSave request, int userId, int companyId);
    }
}
