using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Services;
using EM.DTO.GrantAttribute.Enums;
using EM.Entities.Results;
using EM.Tests.Fixtures;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessLogicTests.GrantAttribute
{
    [Trait("TestCategory", "UnitTest")]
    public class GrantAttributeServiceTest : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int _userId = 1;

        private readonly IGrantAttributeRepository _grantAttributeRepo;
        private readonly IGrantAttributeMappingRepository _grantAttributeMappingRepo;
        private readonly GrantAttributeToCreate _gaToCreate;
        private readonly CancellationTokenSource _tokenSource = new CancellationTokenSource();

        public GrantAttributeServiceTest()
        {
            AutomapperFixture.Initialize();
            _grantAttributeRepo = Substitute.For<IGrantAttributeRepository>();
            _grantAttributeMappingRepo = Substitute.For<IGrantAttributeMappingRepository>();
            _gaToCreate = Substitute.For<GrantAttributeToCreate>();
        }

        [Theory]
        [MemberData(nameof(GrantAttributeData))]
        public async Task CreateGrantAttributeAsync_Test((string name, int displayOrder) gaData)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_grantAttributeRepo);

            // Mock
            _grantAttributeRepo.GetAllGrantAttributesAsync(Arg.Any<int>(), _tokenSource.Token)
                .Returns(new List<GrantAttributeResult>
                    {
                        new GrantAttributeResult
                        {
                            Name = gaData.name,
                            DisplayOrder = gaData.displayOrder,
                            DataTypeId = GrantAttributeDataType.Date
                        }
                    });
            _tokenSource.Dispose();
            _grantAttributeRepo.CreateGrantAttributeAsync(Arg.Any<int>(), Arg.Any<int>(), _gaToCreate)
                 .Returns(new SaveResult());
            _gaToCreate.Name = $"{gaData.name}_Mock";

            // Act
            var result = await sut.CreateGrantAttributeAsync(_gaToCreate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task GetGrantAttributesAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_grantAttributeRepo);
            //Act
            var result = await sut.GetGrantAttributesAsync(COMPANY_ID, _tokenSource.Token);
            _tokenSource.Dispose();
            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetGrantAttributeValuesByIdAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_grantAttributeRepo, _grantAttributeMappingRepo);

            //Mock

            _grantAttributeMappingRepo.GetGrantAttributeValuesByIdAsync(Arg.Any<long>(), COMPANY_ID)
                .Returns(new List<GrantAttributeValuesMappingResult>
                {
                    new GrantAttributeValuesMappingResult
                    {
                        CompanyId = COMPANY_ID,
                        GrantAttributeValue = "123"
                    }
                });

            //Act
            var result = await sut.GetGrantAttributeValuesByIdAsync(Arg.Any<long>(), COMPANY_ID);

            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetGrantAttributeForAutocomplete_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_grantAttributeRepo);
            // Mock
            _grantAttributeRepo.GetGrantAttributeForAutocomplete(COMPANY_ID)
                .Returns(new List<GrantAttributeAutoCompleteResult>
                    {
                        new GrantAttributeAutoCompleteResult
                        {
                            Name = "GA1",
                            AttributeId = 1, 
                            AttributeValues = new List<String>() {                                
                                    "Test",
                                    "Test2"
                            }
                        }
                    });           
            //Act
            var result = await sut.GetGrantAttributeForAutocomplete(COMPANY_ID);
            //Assert
            result.Should().NotBeNull();
        }

        public static IEnumerable<object[]> GrantAttributeData()
        {
            return Data().Select(d => new object[] { d });
            IEnumerable<(string, int)> Data()
            {
                yield return ("GA", 1);
                yield return ("Grant Attribute", 2);
                yield return ("Grant Attribute With Empty Description", 150);
            }
        }

        private static GrantAttributeService CreateSubjectUnderTest(IGrantAttributeRepository grantAttributeRepo = null, IGrantAttributeMappingRepository grantAttributeMappingRepo = null)
        {
            return new GrantAttributeService(grantAttributeRepo, grantAttributeMappingRepo);
        }
    }
}
