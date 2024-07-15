using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Equityholders;
using EM.Entities;
using EM.Entities.EquityHolderAttribute;
using EM.Entities.Equityholders;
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
    public class EquityHolderAttributeMappingRepositoryTest : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IOracleContext _dbContextMock;
        private readonly int _userId;

        public EquityHolderAttributeMappingRepositoryTest()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Fact]
        public void GetAllEquityHolderAttributesLabels_Test()
        {
            //Arrange
            const int equityHolderId = 4528076;
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE, new EMS_EQUITYHOLDER_ATTRIBUTE
            {
                COMPANYID = COMPANY_ID,
                DISABLE = "N",
                ISTRACKED = "Y",
                DISPLAYORDER = 1,
                EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS = new List<EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING>
                {
                    new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                    {
                        DISABLE = "N",
                        EQUITYHOLDERID = equityHolderId,
                        ASOFDATE = DateTime.Now,
                        EQUITYHOLDERATTRIBUTEVALUE = "MockData"
                    }
                }
            });

            //Act
            var result = sut.GetAllEquityHolderAttributesLabels(COMPANY_ID, equityHolderId);

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCount(1);
        }

        [Fact]
        public void UpdateEquityHolderAttribute_DisableAttribute_Test()
        {
            //Arrange
            const int equityHolderId = 4528076;
            const int attributeId = 1;
            const string attributeValue = "Mock Data";
            var equityHolder = new EquityHolder
            {
                Id = equityHolderId,
                EquityHolderAttributes = new List<EquityHolderAttributeMappingCreate>
                {
                    new EquityHolderAttributeMappingCreate
                    {
                        AttributeId = attributeId
                    }
                }
            };
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Mock

            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE, new EMS_EQUITYHOLDER_ATTRIBUTE()
            {
                ID = attributeId,
                COMPANYID = COMPANY_ID,
                ISTRACKED = "N"
            });

            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING, new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
            {
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = equityHolderId,
                EQUITYHOLDERATTRIBUTEID = attributeId,
                EQUITYHOLDERATTRIBUTEVALUE = attributeValue,
                EMS_EQUITYHOLDER_ATTRIBUTE = new EMS_EQUITYHOLDER_ATTRIBUTE
                {
                    ID = attributeId,
                    ISTRACKED = "N"
                }
            });

            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY());
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA());

            //Act
            sut.UpdateEquityHolderAttribute(equityHolder, _userId, COMPANY_ID);

            //Assert.
            var mockData = _dbContextMock.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING.First();

            mockData.DISABLE
                .Should()
                .Be("Y");
        }

        [Fact]
        public void UpdateEquityHolderAttribute_Ignore_Invalid_MappingValue_Test()
        {
            //Arrange
            const int equityHolderId = 4528076;
            const int attributeId = 1;
            var equityHolder = new EquityHolder
            {
                Id = equityHolderId,
                EquityHolderAttributes = new List<EquityHolderAttributeMappingCreate>
                {
                    new EquityHolderAttributeMappingCreate
                    {
                        AttributeId = attributeId
                    }
                }
            };
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE, new EMS_EQUITYHOLDER_ATTRIBUTE()
            {
                ID = attributeId,
                COMPANYID = COMPANY_ID,
                ISTRACKED = "N"
            });

            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING, new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING()
            {
                EQUITYHOLDERATTRIBUTEID = attributeId,
                EQUITYHOLDERID = equityHolderId,
                COMPANYID = COMPANY_ID,
                EMS_EQUITYHOLDER_ATTRIBUTE = new EMS_EQUITYHOLDER_ATTRIBUTE()
                {
                    ISTRACKED = "N"
                }
            });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY());
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA());

            //Act
            sut.UpdateEquityHolderAttribute(equityHolder, _userId, COMPANY_ID);

            //Assert.
            var mockMappingData = _dbContextMock.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING.First();

            mockMappingData.EQUITYHOLDERATTRIBUTEVALUE
                .Should()
                .BeNull();
        }

        [Fact]
        public void UpdateEquityHolderAttribute_Ignore_Invalid_Company_Attribute_Test()
        {
            //Arrange
            const int equityHolderId = 4528076;
            const int attributeId = 1;
            const string attributeValue = "Mock Data";
            var equityHolder = new EquityHolder
            {
                Id = equityHolderId,
                EquityHolderAttributes = new List<EquityHolderAttributeMappingCreate>
                {
                    new EquityHolderAttributeMappingCreate
                    {
                        AttributeId = attributeId
                    }
                }
            };
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING, new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
            {
                EQUITYHOLDERATTRIBUTEID = attributeId,
                EQUITYHOLDERID = equityHolderId,
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERATTRIBUTEVALUE = attributeValue,
                EMS_EQUITYHOLDER_ATTRIBUTE = new EMS_EQUITYHOLDER_ATTRIBUTE()
                {
                    ISTRACKED = "N"
                }
            });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE, new EMS_EQUITYHOLDER_ATTRIBUTE
            {
                ID = attributeId,
                ISTRACKED = "N",
                COMPANYID = 0
            });

            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY());
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA());

            //Act
            sut.UpdateEquityHolderAttribute(equityHolder, _userId, COMPANY_ID);

            //Assert.
            var mockMappingData = _dbContextMock.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING.First();
            var mockAttributeData = _dbContextMock.EMS_EQUITYHOLDER_ATTRIBUTE.First();

            mockMappingData.COMPANYID
                .Should()
                .NotBe(mockAttributeData.COMPANYID);
        }

        [Fact]
        public void UpdateEquityHolderAttribute_Ignore_Invalid_EquityHolder_Test()
        {
            //Arrange
            const int equityHolderId = 4528076;
            const int attributeId = 1;
            const string attributeValue = "Mock Data";
            var equityHolder = new EquityHolder
            {
                Id = equityHolderId,
                EquityHolderAttributes = new List<EquityHolderAttributeMappingCreate>
                {
                    new EquityHolderAttributeMappingCreate
                    {
                        AttributeId = attributeId
                    }
                }
            };
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING, new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
            {
                EQUITYHOLDERATTRIBUTEID = attributeId,
                EQUITYHOLDERID = equityHolderId,
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERATTRIBUTEVALUE = attributeValue,
                EMS_EQUITYHOLDER_ATTRIBUTE = new EMS_EQUITYHOLDER_ATTRIBUTE()
                {
                    ISTRACKED = "N"
                }
            });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE, new EMS_EQUITYHOLDER_ATTRIBUTE
            {
                ID = attributeId,
                COMPANYID = COMPANY_ID,
                ISTRACKED = "N"
            });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDERS, new EMS_EQUITYHOLDER
            {
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = 0
            });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY());
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA());

            //Act
            sut.UpdateEquityHolderAttribute(equityHolder, _userId, COMPANY_ID);

            //Assert.
            var mockEquityHolderData = _dbContextMock.EMS_EQUITYHOLDERS.First();

            mockEquityHolderData.EQUITYHOLDERID
                .Should()
                .NotBe(equityHolder.Id);
        }

        [Fact]
        public void UpdateEquityHolderAttribute_NewAttribute_Test()
        {
            //Arrange
            const int equityHolderId = 4528076;
            const int attributeId = 1;
            const string attributeValue = "Mock Data";
            var attributeData = new EMS_EQUITYHOLDER_ATTRIBUTE
            {
                ID = attributeId,
                COMPANYID = COMPANY_ID,
                ISTRACKED = "N"
            };
            var equityHolder = new EquityHolder
            {
                Id = equityHolderId,
                EquityHolderAttributes = new List<EquityHolderAttributeMappingCreate>
                {
                    new EquityHolderAttributeMappingCreate
                    {
                        AttributeId = attributeId
                    }
                }
            };
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING, new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
            {
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERATTRIBUTEID = attributeId,
                EQUITYHOLDERID = equityHolderId,
                EQUITYHOLDERATTRIBUTEVALUE = attributeValue,
                EMS_EQUITYHOLDER_ATTRIBUTE = attributeData
            });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE, attributeData);
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDERS, new EMS_EQUITYHOLDER
            {
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = equityHolderId
            });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY());
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA());

            //Act
            sut.UpdateEquityHolderAttribute(equityHolder, _userId, COMPANY_ID);

            //Assert.
            var mockMappingData = _dbContextMock.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING.First();

            mockMappingData.EQUITYHOLDERATTRIBUTEVALUE
                .Should()
                .Be(attributeValue);
        }

        [Fact]
        public void UpdateEquityHolderAttribute_NewHistory_Test()
        {
            //Arrange
            const int equityHolderId = 4528076;
            const int attributeId = 1;
            const int mappingId = 1;
            const string attributeValue = "Mock Data";
            var attributeData = new EMS_EQUITYHOLDER_ATTRIBUTE
            {
                ID = attributeId,
                COMPANYID = COMPANY_ID,
                ISTRACKED = "N"
            };
            var equityHolder = new EquityHolder
            {
                Id = equityHolderId,
                EquityHolderAttributes = new List<EquityHolderAttributeMappingCreate>
                {
                    new EquityHolderAttributeMappingCreate
                    {
                        AttributeId = attributeId
                    }
                }
            };
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY
            {
                ID = 1,
                EQUITYHOLDERATTRIBUTEMAPPINGID = mappingId,
                EQUITYHOLDERATTRIBUTEVALUE = attributeValue
            });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA { });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING, new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
            {
                ID = mappingId,
                EQUITYHOLDERATTRIBUTEID = attributeId,
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = equityHolderId,
                EQUITYHOLDERATTRIBUTEVALUE = attributeValue,
                ASOFDATE = DateTime.Now,
                DISABLE = "N",
                EMS_EQUITYHOLDER_ATTRIBUTE = new EMS_EQUITYHOLDER_ATTRIBUTE
                {
                    ID = attributeId,
                    COMPANYID = COMPANY_ID,
                    ISTRACKED = "Y"
                }
            });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE, attributeData);
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDERS, new EMS_EQUITYHOLDER
            {
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = equityHolderId
            });

            //Act
            sut.UpdateEquityHolderAttribute(equityHolder, _userId, COMPANY_ID);

            //Assert.
            var mockMappingData = _dbContextMock.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING.First();

            mockMappingData.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORIES.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public void UpdateEquityHolderAttribute_UpdateHistory_Test()
        {
            //Arrange
            const int equityHolderId = 4528076;
            const int attributeId = 1;
            const int mappingId = 1;
            const string attributeValue = "Mock Data";
            var systemDate = DateTime.Now;
            var attributeData = new EMS_EQUITYHOLDER_ATTRIBUTE
            {
                ID = attributeId,
                COMPANYID = COMPANY_ID,
                ISTRACKED = "N",
            };
            var equityHolder = new EquityHolder
            {
                Id = equityHolderId,
                EquityHolderAttributes = new List<EquityHolderAttributeMappingCreate>
                {
                    new EquityHolderAttributeMappingCreate
                    {
                        AttributeId = attributeId
                    }
                }
            };
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY
            {
                ID = 1,
                EQUITYHOLDERATTRIBUTEMAPPINGID = mappingId,
                EQUITYHOLDERATTRIBUTEVALUE = attributeValue
            });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA { });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING, new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
            {
                ID = mappingId,
                EQUITYHOLDERATTRIBUTEID = attributeId,
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = equityHolderId,
                EQUITYHOLDERATTRIBUTEVALUE = attributeValue,
                ASOFDATE = systemDate,
                DISABLE = "N",
                EMS_EQUITYHOLDER_ATTRIBUTE = new EMS_EQUITYHOLDER_ATTRIBUTE
                {
                    ID = attributeId,
                    COMPANYID = COMPANY_ID,
                    ISTRACKED = "Y"
                },
                EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORIES = new List<EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY>
                {
                    new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                    {
                        EQUITYHOLDERATTRIBUTEMAPPINGID = mappingId,
                        EQUITYHOLDERATTRIBUTEVALUE = attributeValue,
                        ASOFDATE =systemDate
                    }
                }
            });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE, attributeData);
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDERS, new EMS_EQUITYHOLDER
            {
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = equityHolderId
            });

            //Act
            sut.UpdateEquityHolderAttribute(equityHolder, _userId, COMPANY_ID);

            //Assert.
            var mockMappingData = _dbContextMock.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING.First();

            mockMappingData.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORIES.Count
                .Should()
                .Be(1);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public async Task GetParticipantAttributeValuesByIdAsync_Test(decimal id)
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING, new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
            {
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERATTRIBUTEID = (long)id,
                EQUITYHOLDERATTRIBUTEVALUE = "Test",
                DISABLE = "N"
            });
            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetEquityHolderAttributeValuesByIdAsync(id, COMPANY_ID);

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
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING, new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
            {
                ID = mappingId,
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = default,
                EQUITYHOLDERATTRIBUTEID = attributeId,
                DISABLE = "N",
                EMS_EQUITYHOLDER_ATTRIBUTE = new EMS_EQUITYHOLDER_ATTRIBUTE
                {
                    ID = attributeId,
                    DISABLE = "N",
                    ISTRACKED = "Y"
                }
            });

            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Act
            var result = await sut.GetAllEquityHolderAttributeMappingForHistoryAsync(COMPANY_ID, equityHolderId, attributeId);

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
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING, new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
            {
                ID = mappingId,
                COMPANYID = COMPANY_ID,
                EQUITYHOLDERID = equityHolderId,
                EQUITYHOLDERATTRIBUTEID = attributeId,
                DISABLE = "N",
                EMS_EQUITYHOLDER_ATTRIBUTE = new EMS_EQUITYHOLDER_ATTRIBUTE
                {
                    ID = attributeId,
                    DISABLE = "N",
                    ISTRACKED = "Y"
                },
                EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORIES = new List<EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY>
                {
                    new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                    {
                        ID = 1,
                        EQUITYHOLDERATTRIBUTEMAPPINGID = mappingId,
                        EQUITYHOLDERATTRIBUTEVALUE = "MockData",
                        ASOFDATE = DateTime.Now
                    },
                    new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                    {
                        ID = 2,
                        EQUITYHOLDERATTRIBUTEMAPPINGID = mappingId,
                        EQUITYHOLDERATTRIBUTEVALUE = "MockData 2",
                        ASOFDATE = DateTime.Now
                    }
                }
            });

            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Act
            var result = await sut.GetAllEquityHolderAttributeMappingForHistoryAsync(COMPANY_ID, equityHolderId, attributeId);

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

            var historyToUpdate = new EquityHolderAttributeHistoryToUpdate
            {
                Histories = new List<EquityHolderAttributeHistoryValueToUpdate>
                {
                    new EquityHolderAttributeHistoryValueToUpdate
                    {
                        Id = historyId,
                        MappingId = mappingId,
                        Value = "MockData",
                    },
                    new EquityHolderAttributeHistoryValueToUpdate
                    {
                        Id = historyId+1,
                        MappingId = mappingId,
                        Value = "MockData 2",
                    }
                }
            };

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING, new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
            {
                ID = mappingId,
            });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY
            {
                ID = historyId + 1,
            });

            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA, new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
            {
                ID = futureId,
            });
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Act
            var result = await sut.UpdateEquityHolderAttributeMappingHistoricalDataAsync(_userId, historyToUpdate, COMPANY_ID);

            //Assert.
            result
                .Should()
                .NotBeNull();
        }

        [Fact]
        public async Task GetEquityHolderAttributeForAutocomplete_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING, new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
            {
                DISABLE = "N",
                ID = 21,
                EQUITYHOLDERATTRIBUTEID = 1,
                EQUITYHOLDERATTRIBUTEVALUE = "MockData",
                COMPANYID = COMPANY_ID,
                EMS_EQUITYHOLDER_ATTRIBUTE = new EMS_EQUITYHOLDER_ATTRIBUTE
                {
                    ID = 1,
                    ATTRIBUTENAME = "TestAttribute"
                },
                EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORIES = new List<EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY>
                {
                    new EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                    {
                        ID = 2,
                        EQUITYHOLDERATTRIBUTEMAPPINGID = 21,
                        EQUITYHOLDERATTRIBUTEVALUE = "TestHistory"
                    }
                }

            });
            var result = await sut.GetEquityHolderAttributeForAutocomplete(COMPANY_ID);

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCount(1);
        }

        [Fact]
        public async Task GetEquityHolderAttributeMappingByParticipantIdAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_dbContextMock);

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING, new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
            {
                EQUITYHOLDERATTRIBUTEID = 1,
                DISABLE = "N",
                ASOFDATE = DateTime.Now,
                COMPANYID = COMPANY_ID
            });

            var result = await sut.GetEquityHolderAttributeMappingByParticipantIdAsync(1, COMPANY_ID);
            result.Should().NotBeNull();
            result.Should().HaveCount(1);
        }

        private static EquityHolderAttributeMappingRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new EquityHolderAttributeMappingRepository(oracleContext ?? new OracleContext());
        }
    }
}
