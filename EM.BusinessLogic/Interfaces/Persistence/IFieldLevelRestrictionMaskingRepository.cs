using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.FieldLevelRestriction;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IFieldLevelRestrictionMaskingRepository
    {
        Task<IList<MaskEntitiesResult>> GetAllMaskingEntitiesAsync(int companyId);
        Task<IList<MaskMemberDTO>> GetMaskMembers(decimal maskId);
        Task<ISaveResult> SaveMasking(SaveMaskingDTO masking, int userId);
        ISaveResult CreateEntity(MaskEntitiesDTO MaskEntitiesDTO, int userId);
    }
}
