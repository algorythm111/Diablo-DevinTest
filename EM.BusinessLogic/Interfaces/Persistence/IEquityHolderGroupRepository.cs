using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IEquityHolderGroupRepository
    {
        List<EquityHolderGroup> GetEquityHolderGroups(int companyId);
        EquityHolderGroup GetEquityHolderGroup(int companyId, int equityHolderGroupId);
        ISaveResult CreateGroup(int companyId, EquityHolderGroup equityHolderGroup, int userId);
        ISaveResult UpdateGroup(int companyId, EquityHolderGroup equityHolderGroup, int userId);
        ISaveResult DeleteGroup(int companyId, int equityHolderGroupId);
    }
}
