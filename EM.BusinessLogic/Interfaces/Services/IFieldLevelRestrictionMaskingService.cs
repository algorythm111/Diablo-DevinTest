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
        Task<IList<MaskEntitiesResult>> GetMaskEntitiesAsync(int companyId);
        Task<IList<MaskMemberDTO>> GetMaskMembers(decimal maskId);
        Task<ISaveResult> SaveMasking(SaveMaskingDTO masking, int userId);
    }
}
