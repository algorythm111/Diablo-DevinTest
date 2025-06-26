using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.FieldLevelRestriction;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IRestrictionRepository
    {
        Task<List<UserRestrictionsToGet>> GetUsers(int companyId);

        Task<ISaveResult> SaveRestrictions(UserRestrictionsToSave request, int currentUserId);

        Task<IList<Guid>> GetDatacubeFolderIdsForMaskIdAsync(decimal maskID, int companyId);
        Task<List<KeyValuePair<long, IList<Guid>>>> GetDatacubeFolderIdsByUserIdAsync(IList<decimal> userIds, int companyId);
    }
}
