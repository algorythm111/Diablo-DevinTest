using EM.DTO.FieldLevelRestriction;
using EM.Entities;
using EM.Entities.Companies;
using EM.Entities.FieldLevelRestriction;
using EM.Entities.Repositories;
using EM.Entities.Users;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Xunit;
using EM.BusinessLogic.FieldLevelRestriction;

namespace EM.Tests.RepositoryTests
{
    // TODO: This is temporary removed from UnitTest because of the dependency on the database. Re-enable it once the database dependency is removed.
    //[Trait("TestCategory", "UnitTest")]
    public class RestrictionRepositoryTests : BaseTest
    {
        private const string InvalidReportRestriction = "Invalid report restriction.";

        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IOracleContext _dbContextMock;
        private readonly int _userId;

        public RestrictionRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Fact]
        public async Task CreateReportRestrictionAsync_Test()
        {
            //Arrange.
            var request = new UserRestrictionsToSave
            {
                UserIds = new List<int>() { 1 },
                Restrictions = new List<RestrictionToSave>() {
                    new RestrictionToSave() {
                        Id = 1,
                        Type = DTO.FieldLevelRestriction.Enums.RestrictionType.ParticipantFieldMasking
                    }
                }
            };

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_EQUITYHOLDER_MASK_USER_MAPPING, new EMS_EQUITYHOLDER_MASK_USER_MAPPING()
                {
                    USERID = 1
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.SaveRestrictions(request, _userId);

            //Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        private static RestrictionRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new RestrictionRepository(oracleContext);
        }
    }
}
