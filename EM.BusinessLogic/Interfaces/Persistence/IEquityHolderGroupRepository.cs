using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IEquityHolderGroupRepository
    {
        List<EquityHolderGroup> GetEquityHolderGroups(int companyId);
        EquityHolderGroup GetEquityHolderGroup(int companyId, int equityHolderGroupId);
        ISaveResult CreateGroup(EquityHolderGroup equityHolderGroup, int userId);
        ISaveResult UpdateGroup(EquityHolderGroup equityHolderGroup, int userId);
        ISaveResult DeleteGroup(int companyId, int equityHolderGroupId);
    }
}
