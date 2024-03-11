using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.ParticipantAttribute;
using EM.BusinessLogic.Services;
using EM.DTO.ParticipantAttribute;
using EM.Entities.Results;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using FluentAssertions;
using NSubstitute;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Services
{
    [Trait("TestCategory", "UnitTest")]
    public class ParticipantAttributeServiceTest : BaseTest
    {
        //private const string ParticipantAttributeExists = "Participant attribute is already exists.";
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

        [Fact(Skip = "Refactoring is required")]
        public async Task CreateParticipantAttributeAsync_Test()
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_participantAttributeRepo);
            var entityToCreate = new ParticipantAttributeCreateDTO
            {
                Name = "Participant Attribute",
                Description = "Participant Attribute Description",
                IsTracked = "Y",
                SecurityMatrixEnabled = "Y",
                Disable = "N"
            };

            // Mock
            _participantAttributeRepo.GetParticipantAttributeByCodeAsync(Arg.Any<int>(), Arg.Any<string>())
                .Returns(new ParticipantAttributeResult());
            _participantAttributeRepo.GetParticipantAttributeCountAsync(Arg.Any<int>())
                .Returns(0);
            _participantAttributeRepo.GetParticipantAttributeByCodeAsync(Arg.Any<int>(), Arg.Any<string>())
                .Returns(default(ParticipantAttributeResult));
            _paToCreate.SaveAsync(_participantAttributeRepo, Arg.Any<int>(), Arg.Any<int>())
                .Returns(new SaveResult());

            // Act
            var result = await sut.CreateParticipantAttributeAsync(entityToCreate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        private static ParticipantAttributeService CreateSubjectUnderTest(IParticipantAttributeRepository participantAttributeRepo = null)
        {
            return new ParticipantAttributeService(participantAttributeRepo);
        }
    }
}
