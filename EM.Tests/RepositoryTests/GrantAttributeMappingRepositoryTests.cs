using EM.BusinessLogic.Awards;
using EM.BusinessLogic.GrantAttribute;
using EM.Entities;
using EM.Entities.GrantAttribute;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;
using System.Collections.Generic;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class GrantAttributeMappingRepositoryTests : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IOracleContext _dbContextMock;
        private const int USER_ID = 1 ;

        public GrantAttributeMappingRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
        }

        [Fact]
        public void GetAllAwardGrantAttributeLabels_Test()
        {
            //Arrange
            int grantId = 9663801;

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_GRANT_ATTRIBUTE, new EMS_GRANT_ATTRIBUTE
            {
                CompanyId = COMPANY_ID,
                ListValue = "N",
                Disable = "N"
            });

            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = sut.GetAllAwardGrantAttributeLabels(COMPANY_ID, grantId);

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCountGreaterThan(0);
        }

        [Fact]
        public void GetAllOptionGrantAttributeLabels_Test()
        {
            //Arrange
            int grantId = 9663801;

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_GRANT_ATTRIBUTE, new EMS_GRANT_ATTRIBUTE
            {
                CompanyId = COMPANY_ID,
                ListValue = "N",
                Disable = "N"
            });

            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = sut.GetAllOptionGrantAttributeLabels(COMPANY_ID, grantId);

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCountGreaterThan(0);
        }

        [Fact]
        public void GetGrantAttributeValuesByIdAsync_Test()
        {
            //Arrange
            long grantAttributeId = 1;

            //Mock
            _dbContextMock.WithMockData(x => x.EMS_GRANT_ATTRIBUTE_OPTION_GRANT, new EMS_GRANT_ATTRIBUTE_OPTION_GRANT
            {
                CompanyId = COMPANY_ID,
                GrantAttributeId = 1,
                GrantAttributeValue = "123",
                Id = 1,
                GrantId = 1
            });
            _dbContextMock.WithMockData(x => x.EMS_GRANT_ATTRIBUTE_RS_AWARD, new EMS_GRANT_ATTRIBUTE_RS_AWARD
            {
                CompanyId = COMPANY_ID,
                GrantAttributeId = 1,
                GrantAttributeValue = "123",
                Id = 1,
                RSAwardId = 1
            });

            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = sut.GetGrantAttributeValuesByIdAsync(grantAttributeId, COMPANY_ID);

            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public void UpdateGrantAttributeMapping_Test()

        {
            //Arrange            

            var entityToUpdate = new ISO()
            {
                Id = 9663801,
                GrantAttributes = new List<GrantAttributeMappingResult>(){
                    new GrantAttributeMappingResult(){
                        AttributeId = 21,
                        Value = "testing"
                    },
                    new GrantAttributeMappingResult(){
                        AttributeId = 22,
                        Value = "testing2"
                    },
                    new GrantAttributeMappingResult(){
                        AttributeId = 23,
                        Value = "testing3"
                    } 
                }
            };

            // Act

            _dbContextMock.WithMockData(g => g.EMS_GRANT_ATTRIBUTE, new EMS_GRANT_ATTRIBUTE()
            {
                AttributeName = "GA1",
                Id = 1,
                CompanyId = COMPANY_ID,
                DisplayOrder = 1,
                Disable = "N",
                ListValue = "N"
            });

            _dbContextMock.WithMockData(g => g.EMS_GRANT_ATTRIBUTE_OPTION_GRANT, new EMS_GRANT_ATTRIBUTE_OPTION_GRANT()
            {
                GrantAttributeId = 21,
                GrantAttributeValue = "testing",
                GrantId = 1,
                CompanyId = COMPANY_ID
            });

            var sut = CreateSubjectUnderTest(_dbContextMock);

            var result = sut.UpdateGrantAttributeMapping(entityToUpdate, USER_ID, COMPANY_ID);

            //Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);
        }

        [Fact]
        public void UpdateAwardAttributeMapping_Test()

        {
            //Arrange.

            var entityToUpdate = new RSA()
            {
                Id = 9663801,
                GrantAttributes = new List<GrantAttributeMappingResult>(){
                    new GrantAttributeMappingResult(){
                        AttributeId = 21,
                        Value = "testing"
                    },
                    new GrantAttributeMappingResult(){
                        AttributeId = 22,
                        Value = "testing2"
                    },
                    new GrantAttributeMappingResult(){
                        AttributeId = 23,
                        Value = "testing3"
                    } 
                }
            };

            //Act

            _dbContextMock.WithMockData(g => g.EMS_GRANT_ATTRIBUTE, new EMS_GRANT_ATTRIBUTE()
            {
                AttributeName = "GA1",
                Id = 1,
                CompanyId = COMPANY_ID,
                DisplayOrder = 1,
                Disable = "N",
                ListValue = "N"
            });

            _dbContextMock.WithMockData(g => g.EMS_GRANT_ATTRIBUTE_RS_AWARD, new EMS_GRANT_ATTRIBUTE_RS_AWARD()
            {
                GrantAttributeId = 21,
                GrantAttributeValue = "testing",
                RSAwardId = 1,
                CompanyId = COMPANY_ID
            });

            var sut = CreateSubjectUnderTest(_dbContextMock);

            var result = sut.UpdateAwardAttributeMapping(entityToUpdate, USER_ID, COMPANY_ID);

            //Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);
        }

        private static GrantAttributeMappingRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new GrantAttributeMappingRepository(oracleContext);
        }
    }
}
