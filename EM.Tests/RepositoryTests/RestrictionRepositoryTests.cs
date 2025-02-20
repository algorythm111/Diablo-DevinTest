using EM.Entities;
using EM.Entities.FieldLevelRestriction;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using EM.BusinessLogic.FieldLevelRestriction;

namespace EM.Tests.RepositoryTests
{
    // TODO: This is temporary removed from UnitTest because of the dependency on the database. Re-enable it once the database dependency is removed.
    [Trait("TestCategory", "UnitTest")]
    public class RestrictionRepositoryTests : BaseTest
    {
        private const int USER_ID = 106371; 

        private readonly IOracleContext _dbContextMock;

        public RestrictionRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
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
            var result = await sut.SaveRestrictions(request, USER_ID);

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
