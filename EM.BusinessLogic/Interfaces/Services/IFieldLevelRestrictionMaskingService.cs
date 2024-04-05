using EM.BusinessLogic.FieldLevelRestriction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IFieldLevelRestrictionMaskingService
    {
        Task<IList<MaskEntitiesResult>> GetMaskEntitiesAsync(int companyId);
    }
}
