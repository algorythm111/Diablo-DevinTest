using EM.Entities;
using EM.Entities.ParticipantAttribute;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class ParticipantAttributeMappingRepositoryTest : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IOracleContext _dbContextMock;

        public ParticipantAttributeMappingRepositoryTest()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
        }

        [Fact]
        public void GetAllParticipantAttributesLabels_Test()
        {
            //Arrange
            const int equityHolderId = 4528076;
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE, new EMS_PARTICIPANT_ATTRIBUTE
            {
                COMPANYID = COMPANY_ID,
                DISABLE = "N",
                DISPLAYORDER = 1,
                EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS = new List<EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING>
                {
                    new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
                    {
                        DISABLE = "N",
                        EQUITYHOLDERID = equityHolderId,
                        ASOFDATE = DateTime.Now,
                        PARTICIPANTATTRIBUTEVALUE = "MockData"
                    }
                }
            });

            //Act

            var result = sut.GetAllParticipantAttributesLabels(COMPANY_ID, equityHolderId);

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCount(1);
        }

        private static ParticipantAttributeMappingRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new ParticipantAttributeMappingRepository(oracleContext);
        }
    }
}
