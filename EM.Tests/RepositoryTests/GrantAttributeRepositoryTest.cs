using EM.BusinessLogic.GrantAttribute;
using EM.DTO.GrantAttribute.Enums;
using EM.Entities;
using EM.Entities.GrantAttribute;
using EM.Entities.Repositories;
using EM.Tests.Helpers;
using FluentAssertions;
using NSubstitute;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests
{
    [Trait("TestCategory", "UnitTest")]
    public class GrantAttributeRepositoryTest : BaseTest
    {
        private const string InvalidGrantAttributeDefinition = "Invalid grant attribute definition.";
        private const string GrantAttributeLimitReachedMessage = "Only 150 grant attributes can be defined.";
        private const string NameAlreadyExists = "Grant Attribute name already exists.";

        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IOracleContext _dbContextMock;
        private readonly int _userId;
        private readonly CancellationTokenSource _tokenSource = new CancellationTokenSource();

        public GrantAttributeRepositoryTest()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Fact]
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
                DataTypeId = GrantAttributeDataType.Date,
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
            var result = await sut.GetAllGrantAttributesAsync(COMPANY_ID, _tokenSource.Token);
            _tokenSource.Dispose();

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCountGreaterThan(0);
            result.Should().ContainSingle(x => x.CompanyId == COMPANY_ID);

        }


        [Fact]
        public async Task ReorderGrantAttributeAsync_Test()
        {
            //Arrange.

            // Act

            var entityToUpdate = new List<GrantAttributeDisplayOrderToUpdate>()
            {
                new GrantAttributeDisplayOrderToUpdate()
                {
                    Id = 1,
                    DisplayOrder = 2
                },
                new GrantAttributeDisplayOrderToUpdate()
                {
                    Id = 2,
                    DisplayOrder = 1
                }
            };

            _dbContextMock.WithMockData(g => g.EMS_GRANT_ATTRIBUTE, new List<EMS_GRANT_ATTRIBUTE>()
            {
                new EMS_GRANT_ATTRIBUTE()
                {
                    AttributeName = "GA1",
                    Id = 1,
                    CompanyId = COMPANY_ID,
                    DisplayOrder = 1,
                    Disable = "N",
                    ListValue = "N"
                },
                new EMS_GRANT_ATTRIBUTE() {
                    AttributeName = "GA2",
                    Id = 2,
                    CompanyId = COMPANY_ID,
                    DisplayOrder = 2,
                    Disable = "N",
                    ListValue = "N"
                }
            });

            var sut = CreateSubjectUnderTest(_dbContextMock);

            var result = await sut.UpdateAttributeDisplayOrderAsync(entityToUpdate, COMPANY_ID, _userId, _tokenSource.Token);

            var allAttributes = sut.GetAllGrantAttributesAsync(COMPANY_ID, _tokenSource.Token);

            var updatedDisplayOrderForGA1 = allAttributes.Result.Where(x => x.Id == 1).Select(x => x.DisplayOrder)
                .FirstOrDefault();

            var updatedDisplayOrderForGA2 = allAttributes.Result.Where(x => x.Id == 2).Select(x => x.DisplayOrder)
                .FirstOrDefault();
            _tokenSource.Dispose();
            //Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);

            updatedDisplayOrderForGA1.Should().Be(2);
            updatedDisplayOrderForGA2.Should().Be(1);
        }

        [Theory]
        [InlineData(150)]
        [InlineData(151)]
        public async Task CreateGrantAttributeAsync_LimitReached_Test(int limitReached)
        {
            //Arrange.
            var entityToCreate = new GrantAttributeToCreate
            {
                Name = "Grant Attribute",
                Description = "Grant Attribute Description",
                DisplayOrder = 1,
                DataTypeId = GrantAttributeDataType.Date,
                ListOfValues = new List<GrantAttributeListValueResult>
                {
                    new GrantAttributeListValueResult
                    {
                        Id = 0,
                        Value = "T1"
                    }
                }
            };
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var pa = new List<EMS_GRANT_ATTRIBUTE>();

            for (var i = 1; i <= limitReached; i++)
            {
                pa.Add(new EMS_GRANT_ATTRIBUTE
                {
                    AttributeName = $"GA_{i}",
                    DisplayOrder = i,
                    CompanyId = COMPANY_ID,
                    Disable = "N",
                    ListValue = "N"
                });
            }
            // Mock
            _dbContextMock.WithMockData(g => g.EMS_GRANT_ATTRIBUTE, pa);
            // Act
            var result = await sut.CreateGrantAttributeAsync(_userId, COMPANY_ID, entityToCreate);

            // Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(GrantAttributeLimitReachedMessage);
        }

        [Theory]
        [InlineData("AlreadyExists")]
        [InlineData("ALREADYEXISTS")]
        [InlineData("alreadyexists")]
        public async Task CreateGrantAttributeAsync_NameExists_Test(string gaName)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var entityToCreate = new GrantAttributeToCreate
            {
                Name = gaName,
                Description = "Grant Attribute Description",
                DisplayOrder = 1,
                DataTypeId = GrantAttributeDataType.Date,
                ListOfValues = default
            };

            // Mock
            _dbContextMock.WithMockData(g => g.EMS_GRANT_ATTRIBUTE, new List<EMS_GRANT_ATTRIBUTE> {
               new EMS_GRANT_ATTRIBUTE() {
                    AttributeName = "AlreadyExists",
                    Id = 1,
                    CompanyId = COMPANY_ID,
                    DisplayOrder = 2,
                    Disable = "N",
                    ListValue = "N"
                }
            });
            // Act
            var result = await sut.CreateGrantAttributeAsync(_userId, COMPANY_ID, entityToCreate);

            // Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(NameAlreadyExists);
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
