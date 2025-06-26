using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.FieldLevelRestriction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IFieldLevelRestrictionMaskingService
    {
        Task<ISaveResult> CreateEntity(MaskEntitiesDTO maskEntitiesDTO, int userId);
        Task<IList<MaskEntitiesDTO>> GetMaskEntitiesAsync(int companyId);
        Task<IList<MaskMemberDTO>> GetMaskMembers(decimal maskId, int companyId, string logiSessionId);
        Task UpdateLogiUserReadPrivilegeAsync(IList<decimal> userIds, IList<MaskMemberDTO> datacubeMasking);
        Task<ISaveResult> SaveMasking(SaveMaskingDTO masking, int loggedInUserId, int companyId);
        Task<ISaveResult> DeleteMaskEntities(int companyId, int userId, List<int> maskIds);
        Task<ISaveResult> UpdateEntity(MaskEntitiesDTO maskEntitiesDTO, int userID);
    }
}
