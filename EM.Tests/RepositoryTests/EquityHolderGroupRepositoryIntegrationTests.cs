using EM.BusinessLogic.Equityholders;
using FluentAssertions;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class EquityHolderGroupRepositoryIntegrationTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "DevTest")]
        public void TestMappingToBusinessObjectsWorks()
        {
            int companyId = 153752;
            int headEqhId = 3961028;

            List<EquityHolderGroup> groups = this.EquityHolderGroupRepository.GetEquityHolderGroups(companyId);

            groups.Should().ContainSingle();
            EquityHolderGroup group = groups.Single();
            group.HeadEquityHolder.Should().NotBeNull();
            group.HeadEquityHolderId.Should().Be(headEqhId);
            group.CreatedBy.Should().NotBeNull();
            group.LastModifiedBy.Should().NotBeNull();
            group.GroupMembers.Should().BeNull();
        }

        [Fact]
        [Trait("TestCategory", "DevTest")]
        public void GetGroupWithMembersWorks()
        {
            int companyId = 153752;
            int groupId = 1000;

            EquityHolderGroup group = this.EquityHolderGroupRepository.GetEquityHolderGroup(companyId, groupId);

            group.HeadEquityHolder.Should().NotBeNull();
            group.CreatedBy.Should().NotBeNull();
            group.LastModifiedBy.Should().NotBeNull();
            group.GroupMembers.Should().NotBeEmpty();
            foreach (EquityHolderGroupMember member in group.GroupMembers)
            {
                member.EquityHolder.Should().NotBeNull();
            }
        }
    }
}
