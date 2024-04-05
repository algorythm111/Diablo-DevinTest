using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.ParticipantAttribute;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IFieldLevelRestrictionMaskingRepository
    {
        Task<IList<MaskEntitiesResult>> GetAllMaskingEntitiesAsync(int companyId);
    }
}
