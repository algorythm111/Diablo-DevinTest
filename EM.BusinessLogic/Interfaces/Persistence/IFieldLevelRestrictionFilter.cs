using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Enums;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IFieldLevelRestrictionFilter
    {
        Task<bool> ValidateFilter(int id, int userId, int companyId, EquityHolderFilterLevel level);
    }
}
