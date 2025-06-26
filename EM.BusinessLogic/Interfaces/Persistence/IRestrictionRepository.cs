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

        /// <summary>
        /// Retrieves the datacube folder IDs for a given mask ID and company ID.
        /// </summary>
        /// <param name="maskID"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<Guid>> GetDatacubeFolderIdsForMaskIdAsync(decimal maskID, int companyId);

        /// <summary>
        /// Get a list of userid with datacube folder ids for a given list of user ids and company id.
        /// </summary>
        /// <param name="userIds"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<List<KeyValuePair<long, IList<Guid>>>> GetDatacubeFolderIdsByUserIdAsync(IList<decimal> userIds, int companyId);
    }
}
