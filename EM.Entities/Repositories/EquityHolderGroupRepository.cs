using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Users;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Equityholders;
using EM.Entities.Users;
using EM.Utilities.Extensions;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace EM.Entities.Repositories
{
    class EquityHolderGroupRepository : BaseRepository, IEquityHolderGroupRepository
    {
        private IEquityHolderGroupQueryFactory _eqhGroupQf;

        public EquityHolderGroupRepository(IOracleContext db, IEquityHolderGroupQueryFactory qEqhGroup) 
            : base(db)
        {
            _eqhGroupQf = qEqhGroup;
        }

        public List<EquityHolderGroup> GetEquityHolderGroups(int companyId)
        {
            IQueryable<EMS_EQUITYHOLDER_GROUP> qGroups = _eqhGroupQf
                .GetEquityHolderGroups(companyId);

            var groups = qGroups
                .Select(g => this.MapGroup(g, g.HEADEQUITYHOLDER, g.CREATEDBY.BS__EMS_CONTACT_INFO, g.LASTMODIFIEDBY.BS__EMS_CONTACT_INFO))
                .ToList();

            return groups;
        }

        public List<EquityHolderGroupMember> GetGroupMembers(int headEquityHolderId)
        {
            IQueryable<EMS_EQUITYHOLDER_GROUP_MEMBER> qGroupMembers = _eqhGroupQf
                .GetGroupMembersByHeadEquityHolderId(headEquityHolderId);

            var groupMembers = qGroupMembers
                .Select(this.MapGroupMember)
                .ToList();

            return groupMembers;
        }

        private EquityHolderGroup MapGroup(
            EMS_EQUITYHOLDER_GROUP group,
            EMS_EQUITYHOLDER headEquityHolder,
            BS__EMS_CONTACT_INFO createdByContactInfo,
            BS__EMS_CONTACT_INFO lastModifiedByContactInfo)
        {
            return new EquityHolderGroup()
            {
                Id = group.ID.ToInt(),
                CreatedByUserId = group.CREATEDBY?.ToInt(),
                CreationDateTime = group.CREATIONDATETIME,
                HeadEquityHolderId = group.HEADEQUITYHOLDERID.ToInt(),
                LastModDateTime = group.LASTMODDATETIME,
                LastModUserId = group.LASTMODUSERID?.ToInt(),
                CreatedBy = new User()
                {
                    Id = group.CREATEDBYUSERID?.ToInt() ?? 0,
                    FirstName = createdByContactInfo?.FIRSTNAME,
                    LastName = createdByContactInfo?.LASTNAME,
                    Email = createdByContactInfo?.EMAILADDRESS
                },
                LastModifiedBy = new User()
                {
                    Id = group.LASTMODUSERID?.ToInt() ?? 0,
                    FirstName = lastModifiedByContactInfo?.FIRSTNAME,
                    LastName = lastModifiedByContactInfo?.LASTNAME,
                    Email = lastModifiedByContactInfo?.EMAILADDRESS
                },
                HeadEquityHolder = new EquityHolder()
                {
                    EquityHolderId = headEquityHolder.EQUITYHOLDERID.ToInt(),
                    OwnerName = headEquityHolder.OWNERNAME,
                    FirstName = headEquityHolder.FIRSTNAME,
                    MiddleName = headEquityHolder.MIDDLENAME,
                    LastName = headEquityHolder.LASTNAME,
                    CompanyId = headEquityHolder.COMPANYID.ToInt(),
                    EmailAddress = headEquityHolder.EMAILADDRESS
                }
            };
        }

        private EquityHolderGroupMember MapGroupMember(EMS_EQUITYHOLDER_GROUP_MEMBER m)
        {
            return new EquityHolderGroupMember()
            {
                Id = m.ID.ToInt(),
                EquityHolderGroupId = m.EQUITYHOLDERGROUPID.ToInt(),
                EquityHolderId = m.EQUITYHOLDERID.ToInt()
            };
        }
    }
}
