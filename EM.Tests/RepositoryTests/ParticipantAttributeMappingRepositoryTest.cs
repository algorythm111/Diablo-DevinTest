using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ParticipantAttribute;
using EM.Entities;
using EM.Entities.Equityholders;
using EM.Entities.ParticipantAttribute;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
                ISTRACKED = "Y",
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
        public void UpdateParticipantAttribute_Ignore_Invalid_MappingValue_Test()
        {
            //Arrange
            const int equityHolderId = 4528076;
            const int attributeId = 1;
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

            //Act
            sut.UpdateParticipantAttribute(equityHolder, _userId, COMPANY_ID);

            //Assert.
            var mockMappingData = _dbContextMock.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.First();

            mockMappingData.PARTICIPANTATTRIBUTEVALUE
                .Should()
                .BeNull();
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
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
            {
                COMPANYID = COMPANY_ID,
                PARTICIPANTATTRIBUTEVALUE = attributeValue
            });
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE, new EMS_PARTICIPANT_ATTRIBUTE
            {
                ID = attributeId,
                ISTRACKED = "N",
                COMPANYID = 0
            });

            //Act
            sut.UpdateParticipantAttribute(equityHolder, _userId, COMPANY_ID);

            //Assert.
            var mockMappingData = _dbContextMock.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.First();
            var mockAttributeData = _dbContextMock.EMS_PARTICIPANT_ATTRIBUTE.First();

            mockMappingData.COMPANYID
                .Should()
                .NotBe(mockAttributeData.COMPANYID);
        }

        [Fact]
        public void UpdateParticipantAttribute_Ignore_Invalid_EquityHolder_Test()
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
                PARTICIPANTATTRIBUTEVALUE = attributeValue
            });
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE, new EMS_PARTICIPANT_ATTRIBUTE
            {
                ID = attributeId,
                COMPANYID = COMPANY_ID
            });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDERS, new EMS_EQUITYHOLDER
            {
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = 0
            });

            //Act
            sut.UpdateParticipantAttribute(equityHolder, _userId, COMPANY_ID);

            //Assert.
            var mockEquityHolderData = _dbContextMock.EMS_EQUITYHOLDERS.First();

            mockEquityHolderData.EQUITYHOLDERID
                .Should()
                .NotBe(equityHolder.Id);
        }

        [Fact]
        public void UpdateParticipantAttribute_NewAttribute_Test()
        {
            //Arrange
            const int equityHolderId = 4528076;
            const int attributeId = 1;
            const string attributeValue = "Mock Data";
            var attributeData = new EMS_PARTICIPANT_ATTRIBUTE
            {
                ID = attributeId,
                COMPANYID = COMPANY_ID,
                ISTRACKED = "N"
            };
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
                PARTICIPANTATTRIBUTEVALUE = attributeValue,
                EMS_PARTICIPANT_ATTRIBUTE = attributeData
            });
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE, attributeData);
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDERS, new EMS_EQUITYHOLDER
            {
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = equityHolderId
            });

            //Act
            sut.UpdateParticipantAttribute(equityHolder, _userId, COMPANY_ID);

            //Assert.
            var mockMappingData = _dbContextMock.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.First();

            mockMappingData.PARTICIPANTATTRIBUTEVALUE
                .Should()
                .Be(attributeValue);
        }

        [Fact]
        public void UpdateParticipantAttribute_NewHistory_Test()
        {
            //Arrange
            const int equityHolderId = 4528076;
            const int attributeId = 1;
            const int mappingId = 1;
            const string attributeValue = "Mock Data";
            var attributeData = new EMS_PARTICIPANT_ATTRIBUTE
            {
                ID = attributeId,
                COMPANYID = COMPANY_ID,
                ISTRACKED = "N"
            };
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
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY, new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
            {
                ID = 1,
                PARTICIPANTATTRIBUTEMAPPINGID = mappingId,
                PARTICIPANTATTRIBUTEVALUE = attributeValue
            });
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA, new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA { });
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
            {
                ID = mappingId,
                PARTICIPANTATTRIBUTEID = attributeId,
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = equityHolderId,
                PARTICIPANTATTRIBUTEVALUE = attributeValue,
                ASOFDATE = DateTime.Now,
                EMS_PARTICIPANT_ATTRIBUTE = new EMS_PARTICIPANT_ATTRIBUTE
                {
                    ID = attributeId,
                    COMPANYID = COMPANY_ID,
                    ISTRACKED = "Y"
                }
            });
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE, attributeData);
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDERS, new EMS_EQUITYHOLDER
            {
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = equityHolderId
            });

            //Act
            sut.UpdateParticipantAttribute(equityHolder, _userId, COMPANY_ID);

            //Assert.
            var mockMappingData = _dbContextMock.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.First();

            mockMappingData.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORIES.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public void UpdateParticipantAttribute_UpdateHistory_Test()
        {
            //Arrange
            const int equityHolderId = 4528076;
            const int attributeId = 1;
            const int mappingId = 1;
            const string attributeValue = "Mock Data";
            var systemDate = DateTime.Now;
            var attributeData = new EMS_PARTICIPANT_ATTRIBUTE
            {
                ID = attributeId,
                COMPANYID = COMPANY_ID,
                ISTRACKED = "N"
            };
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
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY, new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
            {
                ID = 1,
                PARTICIPANTATTRIBUTEMAPPINGID = mappingId,
                PARTICIPANTATTRIBUTEVALUE = attributeValue
            });
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA, new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA { });
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
            {
                ID = mappingId,
                PARTICIPANTATTRIBUTEID = attributeId,
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = equityHolderId,
                PARTICIPANTATTRIBUTEVALUE = attributeValue,
                ASOFDATE = systemDate,
                EMS_PARTICIPANT_ATTRIBUTE = new EMS_PARTICIPANT_ATTRIBUTE
                {
                    ID = attributeId,
                    COMPANYID = COMPANY_ID,
                    ISTRACKED = "Y"
                },
                EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORIES = new List<EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY>
                {
                    new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                    {
                        PARTICIPANTATTRIBUTEMAPPINGID = mappingId,
                        PARTICIPANTATTRIBUTEVALUE = attributeValue,
                        ASOFDATE =systemDate
                    }
                }
            });
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE, attributeData);
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDERS, new EMS_EQUITYHOLDER
            {
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = equityHolderId
            });

            //Act
            sut.UpdateParticipantAttribute(equityHolder, _userId, COMPANY_ID);

            //Assert.
            var mockMappingData = _dbContextMock.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.First();

            mockMappingData.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORIES.Count
                .Should()
                .Be(1);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public async Task GetParticipantAttributeValuesByIdAsync_Test(decimal id)
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
            {
                COMPANYID = COMPANY_ID,
                PARTICIPANTATTRIBUTEID = id,
                PARTICIPANTATTRIBUTEVALUE = "Test",
                DISABLE = "N"
            });
            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetParticipantAttributeValuesByIdAsync(id, COMPANY_ID);

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCountGreaterThan(0);
        }

        [Fact]
        public async Task GetEmptyPaMappingHistoryAsync_Test()
        {
            //Arrange
            const int attributeId = 1;
            const int equityHolderId = 1;
            const int mappingId = 1;

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
            {
                ID = mappingId,
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = default,
                PARTICIPANTATTRIBUTEID = attributeId,
                DISABLE = "N",
                EMS_PARTICIPANT_ATTRIBUTE = new EMS_PARTICIPANT_ATTRIBUTE
                {
                    ID = attributeId,
                    DISABLE = "N",
                    ISTRACKED = "Y"
                }
            });

            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Act
            var result = await sut.GetAllPaMappingForHistoryAsync(COMPANY_ID, equityHolderId, attributeId);

            //Assert.
            result
                .Should()
                .NotBeNull();

            result.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task GetAllPaMappingForHistoryAsync_Test()
        {
            //Arrange
            const int attributeId = 1;
            const int equityHolderId = 1;
            const int mappingId = 1;

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
            {
                ID = mappingId,
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = equityHolderId,
                PARTICIPANTATTRIBUTEID = attributeId,
                DISABLE = "N",
                EMS_PARTICIPANT_ATTRIBUTE = new EMS_PARTICIPANT_ATTRIBUTE
                {
                    ID = attributeId,
                    DISABLE = "N",
                    ISTRACKED = "Y"
                },
                EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORIES = new List<EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY>
                {
                    new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                    {
                        ID = 1,
                        PARTICIPANTATTRIBUTEMAPPINGID = mappingId,
                        PARTICIPANTATTRIBUTEVALUE = "MockData",
                        ASOFDATE = DateTime.Now
                    },
                    new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                    {
                        ID = 2,
                        PARTICIPANTATTRIBUTEMAPPINGID = mappingId,
                        PARTICIPANTATTRIBUTEVALUE = "MockData 2",
                        ASOFDATE = DateTime.Now
                    }
                }
            });

            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Act
            var result = await sut.GetAllPaMappingForHistoryAsync(COMPANY_ID, equityHolderId, attributeId);

            //Assert.
            result
                .Should()
                .NotBeNull();

            result.Count
                .Should()
                .Be(3);
        }

        [Fact]
        public async Task UpdatePaMappingHistoricalDataAsync_Test()
        {
            //Arrange
            const int mappingId = 1;
            const int historyId = 0;
            const int futureId = 1;

            var historyToUpdate = new ParticipantAttributeHistoryToUpdate
            {
                Histories = new List<ParticipantAttributeHistoryToUpdate.History>
                {
                    new ParticipantAttributeHistoryToUpdate.History
                    {
                        Id = historyId,
                        MappingId = mappingId,
                        Value = "MockData",
                    },
                    new ParticipantAttributeHistoryToUpdate.History
                    {
                        Id = historyId+1,
                        MappingId = mappingId,
                        Value = "MockData 2",
                    }
                }
            };

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
            {
                ID = mappingId,
            });
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY, new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
            {
                ID = historyId + 1,
            });

            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA, new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
            {
                ID = futureId,
            });
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Act
            var result = await sut.UpdatePaMappingHistoricalDataAsync(_userId, historyToUpdate);

            //Assert.
            result
                .Should()
                .NotBeNull();
        }

        [Fact]
        public async Task DeletePaMappingHistoryAsync_Test()
        {
            //Arrange
            var historyIds = new List<ParticipantAttributeValueType>
            {
                new ParticipantAttributeValueType
                {
                    Id = 0,
                    ValueType = ParticipantAttributeValue.Current
                },
                new ParticipantAttributeValueType
                {
                    Id = 1,
                    ValueType = ParticipantAttributeValue.Historical
                },
                new ParticipantAttributeValueType
                {
                    Id = 2,
                    ValueType = ParticipantAttributeValue.Future
                }

            };
            const int mappingId = 1;

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
            {
                ID = mappingId,
                EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORIES = new List<EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY>
                {
                    new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                    {
                        ID = 1
                    },
                    new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                    {
                        ID = 2
                    }
                }
            });

            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY, new List<EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY>
            {
                new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                {
                    ID = 1
                },
                new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                {
                    ID = 2
                },
                new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                {
                    ID = 3
                }
            });

            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA, new List<EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA>
            {
                new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
                {
                    ID = 1
                },
                new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
                {
                    ID = 2
                },
                new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
                {
                    ID = 3
                }
            });


            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Act
            var result = await sut.DeletePaMappingHistoryAsync(mappingId, historyIds, _userId);

            //Assert.
            result
                .Should()
                .NotBeNull();
        }

        [Fact]
        public async Task GetParticipantAttributeForAutocomplete_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
            {
                DISABLE = "N",
                ID = 21,
                PARTICIPANTATTRIBUTEID = 1,
                PARTICIPANTATTRIBUTEVALUE = "MockData",
                COMPANYID = COMPANY_ID,
                EMS_PARTICIPANT_ATTRIBUTE = new EMS_PARTICIPANT_ATTRIBUTE
                {
                    ID = 1,
                    ATTRIBUTENAME = "TestAttribute"
                },
                EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORIES = new List<EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY>
                {
                    new EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                    {
                        ID = 2,
                        PARTICIPANTATTRIBUTEMAPPINGID = 21,
                        PARTICIPANTATTRIBUTEVALUE = "TestHistory"
                    }
                }

            });
            var result = await sut.GetParticipantAttributeForAutocomplete(COMPANY_ID);

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCount(1);
        }

        [Fact]
        public async Task GetParticipantAttributeMappingByParticipantIdAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
            {
                PARTICIPANTATTRIBUTEID = 1,
                DISABLE = "N",
                ASOFDATE = DateTime.Now
            });

            var result = await sut.GetParticipantAttributeMappingByParticipantIdAsync(1);
            result.Should().NotBeNull();
            result.Should().HaveCount(1);
        }

        private static ParticipantAttributeMappingRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new ParticipantAttributeMappingRepository(oracleContext ?? new OracleContext());
        }
    }
}
