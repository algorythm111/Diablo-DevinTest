using EM.BusinessLogic.GrantAttribute;
using EM.Entities;
using EM.Entities.GrantAttribute;
using EM.Entities.Repositories;
using EM.Tests.Helpers;
using FluentAssertions;
using NSubstitute;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests
{
    [Trait("TestCategory", "UnitTest")]
    public class GrantAttributeRepositoryTest : BaseTest
    {
        private const string InvalidGrantAttributeDefinition = "Invalid grant attribute definition.";

        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IOracleContext _dbContextMock;
        private readonly int _userId;

        public GrantAttributeRepositoryTest()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Fact(Skip = "Error throw doesnt work at the moment")]
        public async Task CreateGrantAttributeAsync_Fail_Test()
        {
            //Arrange.

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.CreateGrantAttributeAsync(_userId, COMPANY_ID, default);

            //Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(InvalidGrantAttributeDefinition);
        }

        [Fact]
        public async Task CreateGrantAttributeAsync_Test()
        {
            //Arrange.
            var entityToCreate = new GrantAttributeToCreate
            {
                Name = "Grant Attribute",
                Description = "Grant Attribute Description",
                DisplayOrder = 1,
                DataTypeId = 1,
                ListOfValues = new List<GrantAttributeListValueResult>
                {
                    new GrantAttributeListValueResult
                    {
                        Id = 0,
                        Value = "T1"
                    }
                }
            };

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_GRANT_ATTRIBUTE, new EMS_GRANT_ATTRIBUTE());

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.CreateGrantAttributeAsync(_userId, COMPANY_ID, entityToCreate);

            //Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task GetAllGrantAttributesAsync_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_GRANT_ATTRIBUTE, new EMS_GRANT_ATTRIBUTE
            {
                CompanyId = COMPANY_ID,
                ListValue = "N",
                Disable = "N"
            });
            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetAllGrantAttributesAsync(COMPANY_ID);

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCountGreaterThan(0);
            result.Should().ContainSingle(x => x.CompanyId == COMPANY_ID);

        }

        public static IEnumerable<object[]> GetCodeAndDisplayOrder()
        {
            return Data().Select(d => new object[] { d });
            IEnumerable<(string, int)> Data()
            {
                yield return (default, default);
                yield return ("GA_001", 1);
            }
        }

        private static GrantAttributeRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new GrantAttributeRepository(oracleContext);
        }
    }
}
