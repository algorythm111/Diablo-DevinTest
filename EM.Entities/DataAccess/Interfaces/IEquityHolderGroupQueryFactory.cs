using EM.Entities.Equityholders;
using System.Linq;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface IEquityHolderGroupQueryFactory
    {
        IQueryable<EMS_EQUITYHOLDER_GROUP> GetEquityHolderGroups(int companyId);
        IQueryable<EMS_EQUITYHOLDER_GROUP_MEMBER> GetGroupMembersByGroupId(int equityHolderGroupId);
        IQueryable<EMS_EQUITYHOLDER_GROUP_MEMBER> GetGroupMembersByHeadEquityHolderId(int headEquityHolderId);
    }
}
