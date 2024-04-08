using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.FieldLevelRestriction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IMaskEntitiesValidationRepository 
    {
        Task<ISaveResult> CreateEntity(MaskEntitiesDTO maskEntitiesDTO, int userId);
        bool IsDuplicateName(string name, int companyId, int maskId);
    }
}
