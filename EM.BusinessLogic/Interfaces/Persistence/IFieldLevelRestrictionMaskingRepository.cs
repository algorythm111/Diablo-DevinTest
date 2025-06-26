using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.DTO.FieldLevelRestriction;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IFieldLevelRestrictionMaskingRepository
    {
        Task<ISaveResult> CreateEntity(MaskEntitiesDTO maskEntitiesDTO, int userId);
        Task<IList<MaskEntitiesDTO>> GetAllMaskingEntitiesAsync(int companyId);
        Task<IList<MaskMemberDTO>> GetMaskMembers(decimal maskId, int companyId);
        Task<IList<MaskMemberDTO>> GetMaskMembersByUserId(long userId, int companyId);

        /// <summary>
        /// Get all userIds for a given mask ID and company ID.
        /// </summary>
        /// <param name="maskID"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<long>> GetUserIdsForMaskId(decimal maskID, int companyId);
        Task<ISaveResult> SaveMasking(SaveMaskingDTO masking, int userId);
        Task<(decimal, string)> GetMaskEntityAsync(int companyId, decimal maskId);
        Task<ISaveResult> DeleteMaskEntities(int companyId, int userId, List<int> maskIds);
        Task<ISaveResult> UpdateEntity(MaskEntitiesDTO maskEntitiesDTO, int userId);
        Task<IList<string>> GetMaskValuesByParticipantAttributeId(decimal participantAttributeId);
        Task<IList<string>> GetMaskingConfiguration(int companyId, int userId);
        Task<IList<AccessRestrictionConfiguration>> GetAccessRestrictionConfiguration(int companyId, long userId);
        Task<bool> CanAccessUrl(int companyId, long userId, string route, HttpMethod httpMethod);
    }
}
