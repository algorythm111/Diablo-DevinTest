using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Services;
using EM.Entities.Results;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using FluentAssertions;
using NSubstitute;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessLogicTests.GrantAttribute
{
    [Trait("TestCategory", "UnitTest")]
    public class GrantAttributeServiceTest : BaseTest
    {
        private const string NameAlreadyExists = "Grant Attribute name already exists.";
        private const string GrantAttributeLimitReachedMessage = "Only 150 grant attributes can be defined.";
        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IGrantAttributeRepository _grantAttributeRepo;
        private readonly GrantAttributeToCreate _gaToCreate;
        private readonly int _userId;

        public GrantAttributeServiceTest()
        {
            AutomapperFixture.Initialize();
            _grantAttributeRepo = Substitute.For<IGrantAttributeRepository>();
            _gaToCreate = Substitute.For<GrantAttributeToCreate>();
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Theory]
        [InlineData(150)]
        [InlineData(151)]
        public async Task CreateGrantAttributeAsync_LimitReached_Test(int limitReached)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_grantAttributeRepo);
            var pa = new List<GrantAttributeResult>();
            for (var i = 1; i <= limitReached; i++)
            {
                pa.Add(new GrantAttributeResult
                {
                    Name = $"GA_{i}",
                    DisplayOrder = i,
                    //DataTypeId = BusinessLogic.Enums.GrantAttributeDataType.Date
                });
            }

            // Mock
            _grantAttributeRepo.GetAllGrantAttributesAsync(Arg.Any<int>())
                .Returns(pa);

            // Act
            var result = await sut.CreateGrantAttributeAsync(_gaToCreate, COMPANY_ID, _userId);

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
            var sut = CreateSubjectUnderTest(_grantAttributeRepo);
            _gaToCreate.Name = gaName;

            // Mock
            _grantAttributeRepo.GetAllGrantAttributesAsync(Arg.Any<int>())
                .Returns(new List<GrantAttributeResult>
                {
                    new GrantAttributeResult
                    {
                        Name =  "AlreadyExists",
                        DisplayOrder = 1,
                        DataTypeId = BusinessLogic.Enums.GrantAttributeDataType.Date
                    }
                });

            // Act
            var result = await sut.CreateGrantAttributeAsync(_gaToCreate, COMPANY_ID, _userId);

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

        [Theory]
        [MemberData(nameof(GrantAttributeData))]
        public async Task CreateGrantAttributeAsync_Test((string name, int displayOrder) gaData)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_grantAttributeRepo);

            // Mock
            _grantAttributeRepo.GetAllGrantAttributesAsync(Arg.Any<int>())
                .Returns(new List<GrantAttributeResult>
                    {
                        new GrantAttributeResult
                        {
                            Name = gaData.name,
                            DisplayOrder = gaData.displayOrder,
                            DataTypeId = BusinessLogic.Enums.GrantAttributeDataType.Date
                        }
                    });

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
            var result = await sut.GetGrantAttributesAsync(COMPANY_ID);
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

        private static GrantAttributeService CreateSubjectUnderTest(IGrantAttributeRepository grantAttributeRepo = null)
        {
            return new GrantAttributeService(grantAttributeRepo);
        }
    }
}
