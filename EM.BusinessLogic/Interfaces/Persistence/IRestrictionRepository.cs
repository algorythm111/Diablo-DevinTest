using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.FieldLevelRestriction;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IRestrictionRepository
    {
        Task<List<UserRestrictionResponseDTO>> GetUsers(int companyId);

        Task<ISaveResult> SaveRestrictions(UserRestrictionRequestDTO request, int currentUserId);
    }
}
