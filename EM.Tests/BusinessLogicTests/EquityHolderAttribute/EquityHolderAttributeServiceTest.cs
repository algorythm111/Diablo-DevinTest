using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Services;
using EM.Entities.Results;
using EM.Tests.Fixtures;
using FluentAssertions;
using NSubstitute;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessLogicTests.EquityHolderAttribute
{
    [Trait("TestCategory", "UnitTest")]
    public class EquityHolderAttributeServiceTest : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int EQUITYHOLDERTATTRIBUTEID = 1;

        private readonly IEquityHolderAttributeRepository _equityHolderAttributeRepo;
        private readonly IEquityHolderAttributeMappingRepository _equityHolderAttributeMappingRepo;
        private readonly EquityHolderAttributeToCreate _equityHolderAttributeToCreate;
        private readonly EquityHolderAttributeToUpdate _equityHolderAttributeToUpdate;
        private readonly List<EquityHolderAttributeDisplayOrderToUpdate> _equityHolderAttributeOrderToUpdate;
        private readonly int _userId;

        public EquityHolderAttributeServiceTest()
        {
            AutomapperFixture.Initialize();
            _equityHolderAttributeRepo = Substitute.For<IEquityHolderAttributeRepository>();
            _equityHolderAttributeMappingRepo = Substitute.For<IEquityHolderAttributeMappingRepository>();
            _equityHolderAttributeToCreate = Substitute.For<EquityHolderAttributeToCreate>();
            _equityHolderAttributeToUpdate = Substitute.For<EquityHolderAttributeToUpdate>();
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Theory]
        [MemberData(nameof(EquityHolderAttributeData))]
        public async Task CreateEquityHolderAttributeAsync_Test((string name, int displayOrder) paData)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_equityHolderAttributeRepo);

            // Mock
            _equityHolderAttributeRepo.GetAllEquityHolderAttributesAsync(Arg.Any<int>())
                .Returns(new List<EquityHolderAttributeResult>
                    {
                        new EquityHolderAttributeResult
                        {
                            Name = paData.name,
                            DisplayOrder = paData.displayOrder
                        }
                    });

            _equityHolderAttributeRepo.CreateEquityHolderAttributeAsync(Arg.Any<int>(), Arg.Any<int>(), _equityHolderAttributeToCreate)
                 .Returns(new SaveResult());
            _equityHolderAttributeToCreate.Name = $"{paData.name}_Mock";

            // Act
            var result = await sut.CreateEquityHolderAttributeAsync(_equityHolderAttributeToCreate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task UpdateEquityHolderAttributeDisplayOrderAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_equityHolderAttributeRepo);

            // Mock           
            _equityHolderAttributeRepo.UpdateEquityHolderAttributeDisplayOrderAsync(_equityHolderAttributeOrderToUpdate, COMPANY_ID, _userId)
                 .Returns(new SaveResult());

            // Act
            var result = await sut.UpdateEquityHolderAttributeDisplayOrderAsync(_equityHolderAttributeOrderToUpdate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task GetEquityHolderAttributesAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_equityHolderAttributeRepo);
            //Act
            var result = await sut.GetEquityHolderAttributesAsync(COMPANY_ID);
            //Assert
            result.Should().NotBeNull();
        }

        public static IEnumerable<object[]> EquityHolderAttributeData()
        {
            return Data().Select(d => new object[] { d });
            IEnumerable<(string, int)> Data()
            {
                yield return ("PA", 1);
                yield return ("Participant Attribute", 2);
                yield return ("Participant Attribute With Empty Description", 150);
            }
        }

        [Theory]
        [MemberData(nameof(EquityHolderAttributeData))]
        public async Task UpdateEquityHolderAttributeAsync_Test((string name, int Id) paData)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_equityHolderAttributeRepo, _equityHolderAttributeMappingRepo);

            // Mock
            _equityHolderAttributeRepo.GetEquityHolderAttributeByIdAsync(Arg.Any<decimal>(), Arg.Any<decimal>())
                .Returns(new EquityHolderAttributeResult
                {
                    Name = paData.name,
                    Id = paData.Id
                });
            _equityHolderAttributeToUpdate.Name = $"{paData.name}_Mock";
            _equityHolderAttributeToUpdate.Id = paData.Id;
            _equityHolderAttributeRepo.UpdateEquityHolderAttributeAsync(Arg.Any<int>(), Arg.Any<int>(), _equityHolderAttributeToUpdate)
                 .Returns(new SaveResult());
            _equityHolderAttributeMappingRepo.GetEquityHolderAttributeMappingByParticipantIdAsync(paData.Id, COMPANY_ID)
                .Returns(new List<EquityHolderAttributeMappingResult>
                {
                    new EquityHolderAttributeMappingResult
                    {
                        AttributeId = paData.Id,
                        AsOfDate = System.DateTime.Now
                    }

                });


            // Act
            var result = await sut.UpdateEquityHolderAttributeAsync(_equityHolderAttributeToUpdate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task GetEquityHolderAttributeByIdAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_equityHolderAttributeRepo);
            _equityHolderAttributeRepo.GetEquityHolderAttributeByIdAsync(EQUITYHOLDERTATTRIBUTEID, COMPANY_ID)
                 .Returns(new EquityHolderAttributeResult());

            //Act
            var result = await sut.GetEquityHolderAttributeByIdAsync(EQUITYHOLDERTATTRIBUTEID, COMPANY_ID);
            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task DeleteEquityHolderAttribute_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_equityHolderAttributeRepo, _equityHolderAttributeMappingRepo);

            _equityHolderAttributeRepo.DeleteEquityHolderAttributeAsync(EQUITYHOLDERTATTRIBUTEID, COMPANY_ID)
                 .Returns(new SaveResult());
            _equityHolderAttributeMappingRepo.GetEquityHolderAttributeMappingByParticipantIdAsync(EQUITYHOLDERTATTRIBUTEID, COMPANY_ID)
                .Returns(new List<EquityHolderAttributeMappingResult>());
            //Act
            var result = await sut.DeleteEquityHolderAttributeAsync(EQUITYHOLDERTATTRIBUTEID, COMPANY_ID);
            //Assert
            result.Should().NotBeNull();
        }

        private static EquityHolderAttributeService CreateSubjectUnderTest(IEquityHolderAttributeRepository participantAttributeRepo = null,
            IEquityHolderAttributeMappingRepository participantAttributeMappingRepo = null)
        {
            return new EquityHolderAttributeService(participantAttributeRepo, participantAttributeMappingRepo);
        }
    }
}
