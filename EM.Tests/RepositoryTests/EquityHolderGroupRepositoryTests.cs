using EM.BusinessLogic.Equityholders;
using EM.Entities;
using EM.Entities.Awards;
using EM.Entities.Equityholders;
using EM.Entities.Repositories;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Xunit.Sdk;

namespace EM.Tests.RepositoryTests
{
    public class EquityHolderGroupRepositoryTests
    {
        [Trait("TestCategory", "UnitTest")]
        public class GetEquityHolderGroupMethod
        {
            [Fact]
            public void ReturnsNullWhenNotFound()
            {
                // Arrange
                var noGroups = new List<EMS_EQUITYHOLDER_GROUP>();

                IOracleContext db = Substitute.For<IOracleContext>()
                    .WithMockData(c => c.EMS_EQUITYHOLDER_GROUPS, noGroups);

                EquityHolderGroupRepository uut = ArrangeRepo(db: db);

                // Act
                EquityHolderGroup result = uut.GetEquityHolderGroup(42, 90);

                //Assert
                result.Should().BeNull();
            }
        }

        [Trait("TestCategory", "UnitTest")]
        public class PersistEquityHolderGroupMethod
        {
            [Fact]
            public void ReturnsErrorIfCreatingNewAndHeadIsFromWrongCompany()
            {
                // Arrange
                int correctCompanyId = 10;
                int wrongCompanyId = 99;
                int headEquityHolderId = 50;

                EMS_EQUITYHOLDER equityHolder = new EMS_EQUITYHOLDER()
                {
                    DERIVEDFROMID = headEquityHolderId,
                    COMPANYID = wrongCompanyId.ToDecimal()
                };

                IOracleContext db = Substitute.For<IOracleContext>()
                    .WithMockData(c => c.EMS_EQUITYHOLDERS, equityHolder);
                db.BeginTransaction().Returns(Substitute.For<IDbTransaction>());

                EquityHolderGroup group = new EquityHolderGroup()
                {
                    HeadEquityHolderId = headEquityHolderId
                };

                EquityHolderGroupRepository uut = ArrangeRepo(db: db);

                // Act
                SaveResult result = uut.PersistEquityHolderGroup(correctCompanyId, group, 0, createNew: true);

                // Assert
                result.Successful.Should().BeFalse();
                result.Errors.Should().HaveCount(1)
                    .And.Contain("Head equity holder does not belong to this company.");
            }

            [Fact]
            public void ReturnsErrorIfUpdatingAndHeadIsFromWrongCompany()
            {
                // Arrange
                int correctCompanyId = 10;
                int equityHolderGroupId = 600;
                int wrongCompanyId = 99;
                int newHeadEquityHolderId = 50;
                int currentHeadEquityHolderId = 40;

                EMS_EQUITYHOLDER newHeadEquityHolder = new EMS_EQUITYHOLDER()
                {
                    DERIVEDFROMID = newHeadEquityHolderId,
                    COMPANYID = wrongCompanyId.ToDecimal()
                };

                EMS_EQUITYHOLDER currentHeadEquityHolder = new EMS_EQUITYHOLDER()
                {
                    EQUITYHOLDERID = currentHeadEquityHolderId,
                    COMPANYID = correctCompanyId
                };

                EMS_EQUITYHOLDER_GROUP dbGroup = new EMS_EQUITYHOLDER_GROUP()
                {
                    ID = equityHolderGroupId.ToDecimal(),
                    HEADEQUITYHOLDER = currentHeadEquityHolder,
                    HEADEQUITYHOLDERID = currentHeadEquityHolder.EQUITYHOLDERID
                };

                IOracleContext db = Substitute.For<IOracleContext>()
                    .WithMockData(c => c.EMS_EQUITYHOLDERS, currentHeadEquityHolder, newHeadEquityHolder)
                    .WithMockData(c => c.EMS_EQUITYHOLDER_GROUPS, dbGroup);
                db.BeginTransaction().Returns(Substitute.For<IDbTransaction>());

                EquityHolderGroup group = new EquityHolderGroup()
                {
                    Id = equityHolderGroupId,
                    HeadEquityHolderId = newHeadEquityHolderId
                };

                EquityHolderGroupRepository uut = ArrangeRepo(db: db);

                // Act
                SaveResult result = uut.PersistEquityHolderGroup(correctCompanyId, group, 0, createNew: false);

                // Assert
                result.Successful.Should().BeFalse();
                result.Errors.Should().HaveCount(1)
                    .And.Contain("Head equity holder does not belong to this company.");
            }

            public class PersistGroupMembersMethod
            {
                [Fact]
                public void AddsAndRemovesMembersCorrectly()
                {
                    // Arrange
                    int targetCompanyId = 100;
                    int otherCompanyId = 200;
                    int groupId = 45;

                    var eqh1 = new EMS_EQUITYHOLDER() { EQUITYHOLDERID = 1, COMPANYID = targetCompanyId };
                    var eqh2 = new EMS_EQUITYHOLDER() { EQUITYHOLDERID = 2, COMPANYID = targetCompanyId };
                    var eqh3 = new EMS_EQUITYHOLDER() { EQUITYHOLDERID = 3, COMPANYID = targetCompanyId };
                    var eqh13 = new EMS_EQUITYHOLDER() { EQUITYHOLDERID = 13, COMPANYID = otherCompanyId };

                    var mem1 = new EMS_EQUITYHOLDER_GROUP_MEMBER() { EQUITYHOLDERGROUPID = groupId.ToDecimal(), EMS_EQUITYHOLDER = eqh1 };
                    var mem2 = new EMS_EQUITYHOLDER_GROUP_MEMBER() { EQUITYHOLDERGROUPID = groupId.ToDecimal(), EMS_EQUITYHOLDER = eqh2 };
                    var mem4 = new EMS_EQUITYHOLDER_GROUP_MEMBER() { EQUITYHOLDERGROUPID = groupId.ToDecimal(), EMS_EQUITYHOLDER = eqh13 };

                    IOracleContext db = Substitute.For<IOracleContext>()
                        .WithMockSequence("SEQ_EMS_EQH_GRP_MEMBER")
                        .WithMockData(c => c.EMS_EQUITYHOLDER_GROUP_MEMBERS, mem1, mem2, mem4)
                        .WithMockData(c => c.EMS_EQUITYHOLDERS, eqh1, eqh2, eqh3, eqh13);

                    var proposedGroupMembers = new List<EquityHolderGroupMember>()
                    {
                        new EquityHolderGroupMember() { EquityHolderGroupId = groupId, EquityHolderId = 2 },
                        new EquityHolderGroupMember() { EquityHolderGroupId = groupId, EquityHolderId = 3 }
                    };

                    SaveResult saveResult = new SaveResult();

                    EquityHolderGroupRepository uut = ArrangeRepo(db: db);

                    // Act
                    uut.PersistGroupMembers(targetCompanyId, groupId, proposedGroupMembers, saveResult);

                    // Assert
                    saveResult.Successful.Should().BeTrue();

                    db.EMS_EQUITYHOLDER_GROUP_MEMBERS.Should().HaveCount(3)
                        .And.Contain(m => m.EQUITYHOLDERID == 2)
                        .And.Contain(m => m.EQUITYHOLDERID == 3)
                        .And.Contain(m => m.EQUITYHOLDERID == 13);
                }
            }
        }

        private static EquityHolderGroupRepository ArrangeRepo(
            IOracleContext db = null,
            ILogger<EquityHolderGroupRepository> logger = null)
        {
            return new EquityHolderGroupRepository(
                db: db,
                logger: logger ?? Substitute.For<ILogger<EquityHolderGroupRepository>>());
        }
    }
}