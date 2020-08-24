using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.Users;
using EM.Utilities.Extensions;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class EquityHolderGroupRepositoryIntegrationTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "DevTest")]
        public void GetGroupsWorks()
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

        [Fact]
        [Trait("TestCategory", "DevTest")]
        public void SaveNewGroupWorks()
        {
            BS__EMS_USER creator = this.Database.BS__EMS_USERS
                .Where(u => u.BS__EMS_CONTACT_INFO != null)
                .First();

            BS__EMS_COMPANY company = this.Database.BS__EMS_COMPANIES
                .Single(c => c.COMPANYNAME.StartsWith("TML"));

            List<EMS_EQUITYHOLDER> equityHolders = company.EMS_EQUITYHOLDER
                .Take(6)
                .ToList();

            EMS_EQUITYHOLDER head = equityHolders.First();
            IEnumerable<EMS_EQUITYHOLDER> members = equityHolders.Skip(1);

            EquityHolderGroup newGroup = new EquityHolderGroup()
            {
                HeadEquityHolderId = head.EQUITYHOLDERID.ToInt(),
                CreatedByUserId = creator.USERID.ToInt(),
                CreationDateTime = DateTime.Now,
                GroupMembers = members.Select(m => new EquityHolderGroupMember()
                {
                    EquityHolderId = m.EQUITYHOLDERID.ToInt()
                }).ToList()
            };

            ISaveResult result = newGroup.Save(this.EquityHolderGroupRepository, creator.USERID.ToInt(), company.COMPANYID.ToInt());

            result.CreatedIds.Should().ContainSingle();
        }

        [Fact]
        [Trait("TestCategory", "DevTest")]
        public void DeleteGroupWorks()
        {
            int companyId = 153752;
            this.EquityHolderGroupRepository.DeleteGroup(companyId, 1022);
        }

        [Fact]
        [Trait("TestCategory", "DevTest")]
        public void CreateGroupWorks()
        {
            BS__EMS_COMPANY targetCompany = this.Database.BS__EMS_COMPANIES.Where(c => c.COMPANYNAME.StartsWith("TML")).First();
            BS__EMS_COMPANY otherCompany = this.Database.BS__EMS_COMPANIES.Where(c => c.COMPANYNAME.StartsWith("QA-Lego")).First();

            List<EMS_EQUITYHOLDER> targetCompanyEquityHolders = this.Database.EMS_EQUITYHOLDERS.Where(e => e.COMPANYID == targetCompany.COMPANYID).Take(3).ToList();
            List<EMS_EQUITYHOLDER> otherCompanyEquityHolders = this.Database.EMS_EQUITYHOLDERS.Where(e => e.COMPANYID == otherCompany.COMPANYID).Take(2).ToList();

            EMS_EQUITYHOLDER groupHead = targetCompanyEquityHolders.First();
            IEnumerable<EMS_EQUITYHOLDER> groupMembers = targetCompanyEquityHolders.Skip(1).Union(otherCompanyEquityHolders.Take(1));

            EquityHolderGroup newGroup = new EquityHolderGroup()
            {
                HeadEquityHolderId = groupHead.EQUITYHOLDERID.ToInt(),
                GroupMembers = groupMembers.Select(m => new EquityHolderGroupMember()
                {
                    EquityHolderId = m.EQUITYHOLDERID.ToInt()
                }).ToList()
            };

            ISaveResult result = this.EquityHolderGroupRepository.CreateGroup(targetCompany.COMPANYID.ToInt(), newGroup, 0);

            result.Successful.Should().BeTrue();
        }

        [Fact]
        [Trait("TestCategory", "DevTest")]
        public void UpdateGroupWorks()
        {
            BS__EMS_COMPANY targetCompany = this.Database.BS__EMS_COMPANIES.Where(c => c.COMPANYNAME.StartsWith("TML")).First();
            BS__EMS_COMPANY otherCompany = this.Database.BS__EMS_COMPANIES.Where(c => c.COMPANYNAME.StartsWith("QA-Lego")).First();

            List<EMS_EQUITYHOLDER> targetCompanyEquityHolders = this.Database.EMS_EQUITYHOLDERS.Where(e => e.COMPANYID == targetCompany.COMPANYID)
                .OrderBy(e => e.LASTNAME).Skip(10).Take(3).ToList();
            List<EMS_EQUITYHOLDER> otherCompanyEquityHolders = this.Database.EMS_EQUITYHOLDERS.Where(e => e.COMPANYID == otherCompany.COMPANYID)
                .OrderBy(e => e.LASTNAME).Skip(7).Take(2).ToList();

            IEnumerable<EMS_EQUITYHOLDER> groupMembers = targetCompanyEquityHolders.Union(otherCompanyEquityHolders);

            EquityHolderGroup existingGroup = new EquityHolderGroup()
            {
                Id = 1001,
                HeadEquityHolderId = 4409340,
                GroupMembers = groupMembers.Select(m => new EquityHolderGroupMember()
                {
                    EquityHolderId = m.EQUITYHOLDERID.ToInt()
                })
                .Union(new[]
                {
                    new EquityHolderGroupMember()
                    {
                        EquityHolderId = 4000545
                    }
                })
                .ToList()
            };

            ISaveResult result = this.EquityHolderGroupRepository.UpdateGroup(targetCompany.COMPANYID.ToInt(), existingGroup, 0);

            result.Successful.Should().BeTrue();
        }
    }
}
