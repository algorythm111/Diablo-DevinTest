using EM.Entities.Equityholders;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class EquityHolderGroupQueryFactoryIntegrationTests : BaseTest
    {
        /// <summary>
        /// Test to make sure navigation properties generate the correct SQL.
        /// Based on some temporary test data seeded in ENGSPL4 which probably (definitely) no longer exists.
        /// </summary>
        [Fact]
        [Trait("TestCategory", "DevTest")]
        public void TestNavigationProperties()
        {
            int companyId = 153752;
            int headEqhId = 3961028;

            IQueryable<EMS_EQUITYHOLDER_GROUP> qGroups = 
                this.EquityHolderGroupQueryFactory.GetEquityHolderGroups(companyId);

            IQueryable<EMS_EQUITYHOLDER_GROUP_MEMBER> qMembers = 
                this.EquityHolderGroupQueryFactory.GetGroupMembersByHeadEquityHolderId(headEqhId);

            var groupsPlus = qGroups
                .Include(g => g.GROUP_MEMBERS)
                .Include(g => g.HEADEQUITYHOLDER)
                .Include(g => g.CREATEDBY)
                .Include(g => g.LASTMODIFIEDBY)
                .ToList();

            var membersPlus = qMembers
                .Include(m => m.EMS_EQUITYHOLDER_GROUP)
                .Include(m => m.EMS_EQUITYHOLDER)
                .ToList();

            groupsPlus.Should().ContainSingle();
            EMS_EQUITYHOLDER_GROUP group = groupsPlus.Single();
            group.GROUP_MEMBERS.Should().NotBeNull().And.HaveCount(6);
            group.HEADEQUITYHOLDER.Should().NotBeNull();
            group.HEADEQUITYHOLDER.EQUITYHOLDERID.Should().Be(headEqhId);
            group.CREATEDBY.Should().NotBeNull();
            group.CREATEDBY.LOGINID.Should().Be("JSAMPLE");
            group.CREATEDBY.BS__EMS_CONTACT_INFO.Should().NotBeNull();
            group.LASTMODIFIEDBY.Should().NotBeNull();
            group.LASTMODIFIEDBY.LOGINID.Should().Be("AWARE");
            group.LASTMODIFIEDBY.BS__EMS_CONTACT_INFO.Should().NotBeNull();

            membersPlus.Should().HaveCount(6);
            foreach (EMS_EQUITYHOLDER_GROUP_MEMBER member in membersPlus)
            {
                member.EMS_EQUITYHOLDER.Should().NotBeNull();
                member.EMS_EQUITYHOLDER.EQUITYHOLDERID.Should().Be(member.EQUITYHOLDERID);
                member.EMS_EQUITYHOLDER_GROUP.Should().NotBeNull();
                member.EMS_EQUITYHOLDER_GROUP.ID.Should().Be(member.EQUITYHOLDERGROUPID);
            }
        }
    }
}
