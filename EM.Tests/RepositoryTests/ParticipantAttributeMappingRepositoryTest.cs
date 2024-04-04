using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ParticipantAttribute;
using EM.Entities;
using EM.Entities.ParticipantAttribute;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class ParticipantAttributeMappingRepositoryTest : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IOracleContext _dbContextMock;
        private readonly int _userId;

        public ParticipantAttributeMappingRepositoryTest()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _userId = SessionScaffolder.GetUserId("ENGR");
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

        [Fact]
        public void UpdateParticipantAttribute_DisableAttribute_Test()
        {
            //Arrange
            const int equityHolderId = 4528076;
            const int attributeId = 1;
            const string attributeValue = "Mock Data";
            var equityHolder = new EquityHolder
            {
                Id = equityHolderId,
                ParticipantAttributes = new List<ParticipantAttributeMappingCreate>
                {
                    new ParticipantAttributeMappingCreate
                    {
                        AttributeId = attributeId
                    }
                }
            };
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
            {
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = equityHolderId,
                PARTICIPANTATTRIBUTEID = attributeId,
                PARTICIPANTATTRIBUTEVALUE = attributeValue,
                EMS_PARTICIPANT_ATTRIBUTE = new EMS_PARTICIPANT_ATTRIBUTE
                {
                    ID = attributeId,
                    ISTRACKED = "N"
                }
            });

            //Act

            sut.UpdateParticipantAttribute(equityHolder, _userId, COMPANY_ID);

            //Assert.
            var mockData = _dbContextMock.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.First();

            mockData.DISABLE
                .Should()
                .Be("Y");
        }

        [Fact]
        public void UpdateParticipantAttribute_Ignore_Invalid_Company_Attribute_Test()
        {
            //Arrange
            const int equityHolderId = 4528076;
            const int attributeId = 1;
            const string attributeValue = "Mock Data";
            var equityHolder = new EquityHolder
            {
                Id = equityHolderId,
                ParticipantAttributes = new List<ParticipantAttributeMappingCreate>
                {
                    new ParticipantAttributeMappingCreate
                    {
                        AttributeId = attributeId
                    }
                }
            };
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING());
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE, new EMS_PARTICIPANT_ATTRIBUTE
            {
               
                    ID = attributeId,
                    ISTRACKED = "N",
                    COMPANYID = 0
                }
            });

            //Act

            sut.UpdateParticipantAttribute(equityHolder, _userId, COMPANY_ID);

            //Assert.
            var mockData = _dbContextMock.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.First();

            mockData.COMPANYID
                .Should()
                .Be(mockData.EMS_PARTICIPANT_ATTRIBUTE.COMPANYID);
        }

        private static ParticipantAttributeMappingRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new ParticipantAttributeMappingRepository(oracleContext);
        }
    }
}
