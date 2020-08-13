using EM.BusinessLogic.Equityholders;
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
        List<EquityHolderGroupMember> GetGroupMembers(int headEquityHolderId);
    }
}
