using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.ParticipantAttribute;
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

namespace EM.Tests.BusinessLogicTests.Services
{
    [Trait("TestCategory", "UnitTest")]
    public class ParticipantAttributeServiceTest : BaseTest
    {
        private const string ParticipantAttributeLimitReachedMessage = "Only 150 participant attributes can be defined.";
        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IParticipantAttributeRepository _participantAttributeRepo;
        private readonly ParticipantAttributeToCreate _paToCreate;
        private readonly int _userId;

        public ParticipantAttributeServiceTest()
        {
            AutomapperFixture.Initialize();
            _participantAttributeRepo = Substitute.For<IParticipantAttributeRepository>();
            _paToCreate = Substitute.For<ParticipantAttributeToCreate>();
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Theory]
        [InlineData(150)]
        [InlineData(151)]
        public async Task CreateParticipantAttributeAsync_LimitReached_Test(int limitReached)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_participantAttributeRepo);

            // Mock
            _participantAttributeRepo.GetParticipantAttributeCountAsync(Arg.Any<int>())
                .Returns(limitReached);

            // Act
            var result = await sut.CreateParticipantAttributeAsync(_paToCreate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(ParticipantAttributeLimitReachedMessage);

        }


        [Theory]
        [MemberData(nameof(ParticipantAttributeData))]
        public async Task CreateParticipantAttributeAsync_Test((string code, int displayOrder, int paCount) paData)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_participantAttributeRepo);

            // Mock
            _participantAttributeRepo.GetParticipantAttributeCountAsync(Arg.Any<int>())
                .Returns(paData.paCount);
            _participantAttributeRepo.GetAllCodeAndDisplayOrderAsync(Arg.Any<int>())
                .Returns(new List<ParticipantAttributeCodeDisplayOrderResult>
                {
                    new ParticipantAttributeCodeDisplayOrderResult
                    {
                        Code = paData.code,
                        DisplayOrder = paData.displayOrder
                    }
                });
            _paToCreate.SaveAsync(_participantAttributeRepo, Arg.Any<int>(), Arg.Any<int>())
                .Returns(new SaveResult());

            // Act
            var result = await sut.CreateParticipantAttributeAsync(_paToCreate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);

            result.Messages[0]
                .Should()
                .StartWith("PA_");

        }
        [Fact]
        public async Task GetParticipantAttributesAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_participantAttributeRepo);
            //Act
            var result = await sut.GetParticipantAttributesAsync(COMPANY_ID);
            //Assert
            result.Should().NotBeNull();
        }

        public static IEnumerable<object[]> ParticipantAttributeData()
        {
            return Data().Select(d => new object[] { d });
            IEnumerable<(string, int, int)> Data()
            {
                yield return (default, default, default);
                yield return ("PA_001", 1, 1);
                yield return ("PA_002", 2, 1);
                yield return ("PA_150", 150, 149);
            }
        }

        private static ParticipantAttributeService CreateSubjectUnderTest(IParticipantAttributeRepository participantAttributeRepo = null)
        {
            return new ParticipantAttributeService(participantAttributeRepo);
        }
    }
}
