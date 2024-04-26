using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Services;
using EM.Tests.Fixtures;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessLogicTests.ParticipantAttribute
{
    [Trait("TestCategory", "UnitTest")]
    public class ParticipantAttributeMappingServiceTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IParticipantAttributeMappingRepository _participantAttributeMappingRepo;

        public ParticipantAttributeMappingServiceTest()
        {
            AutomapperFixture.Initialize();
            _participantAttributeMappingRepo = Substitute.For<IParticipantAttributeMappingRepository>();
        }

        [Fact]
        public async Task GetParticipantAttributeForAutocomplete_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_participantAttributeMappingRepo);
            //Act
            var result = await sut.GetParticipantAttributeForAutocomplete(COMPANY_ID);
            //Assert
            result.Should().NotBeNull();
        }

        private static ParticipantAttributeMappingService CreateSubjectUnderTest(IParticipantAttributeMappingRepository participantAttributeMappingRepo = null)
        {
            return new ParticipantAttributeMappingService(participantAttributeMappingRepo);
        }
    }
}
