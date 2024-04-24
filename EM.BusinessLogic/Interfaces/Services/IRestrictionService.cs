using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.FieldLevelRestriction;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IRestrictionService
    {
        Task<IList<UserRestrictionResponseDTO>> GetUserRestrictionsAsync(int companyId);
        Task<ISaveResult> SaveUserRestrictionAsync(UserRestrictionRequestDTO request, int userId);
    }
}
