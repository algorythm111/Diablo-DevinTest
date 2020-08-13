using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Equityholders;
using System.Data.Entity;
using System.Linq;

namespace EM.Entities.DataAccess
{
    class EquityHolderGroupQueryFactory : IEquityHolderGroupQueryFactory
    {
        private readonly IOracleContext _db;

        public EquityHolderGroupQueryFactory(IOracleContext db)
        {
            _db = db;
        }

        public IQueryable<EMS_EQUITYHOLDER_GROUP> GetEquityHolderGroups(int companyId)
        {
            return _db.EMS_EQUITYHOLDER_GROUPS
                .Include(g => g.HEADEQUITYHOLDER)
                .Include(g => g.CREATEDBY)
                .Include(g => g.CREATEDBY.BS__EMS_CONTACT_INFO)
                .Include(g => g.LASTMODIFIEDBY)
                .Include(g => g.LASTMODIFIEDBY.BS__EMS_CONTACT_INFO)
                .Where(g => g.HEADEQUITYHOLDER.COMPANYID == companyId);
        }

        public IQueryable<EMS_EQUITYHOLDER_GROUP_MEMBER> GetGroupMembersByGroupId(int equityHolderGroupId)
        {
            return _db.EMS_EQUITYHOLDER_GROUP_MEMBERS
                .Include(m => m.EMS_EQUITYHOLDER_GROUP)
                .Include(m => m.EMS_EQUITYHOLDER)
                .Where(m => m.EMS_EQUITYHOLDER_GROUP.ID == equityHolderGroupId);
        }

        public IQueryable<EMS_EQUITYHOLDER_GROUP_MEMBER> GetGroupMembersByHeadEquityHolderId(int headEquityHolderId)
        {
            return _db.EMS_EQUITYHOLDER_GROUP_MEMBERS
                .Include(m => m.EMS_EQUITYHOLDER_GROUP)
                .Include(m => m.EMS_EQUITYHOLDER)
                .Where(m => m.EMS_EQUITYHOLDER_GROUP.HEADEQUITYHOLDERID == headEquityHolderId);
        }
    }
}
