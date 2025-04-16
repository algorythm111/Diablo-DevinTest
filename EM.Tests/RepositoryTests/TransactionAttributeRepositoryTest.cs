using EM.BusinessLogic.TransactionAttribute;
using EM.DTO.TransactionAttribute.Enums;
using EM.Entities;
using EM.Entities.Repositories;
using EM.Entities.TransactionAttribute;
using FluentAssertions;
using NSubstitute;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests
{
    [Trait("TestCategory", "UnitTest")]
    public class TransactionAttributeRepositoryTest : BaseTest
    {
        private const string InvalidTransactionAttributeDefinition = "Invalid transaction attribute definition.";
        private const string TransactionAttributeLimitReachedMessage = "Only 15 transaction attributes can be defined.";
        private const string NameAlreadyExists = "Transaction Attribute name already exists.";

        private const long COMPANY_ID = 106371; // ABCC Sample Company
        private const long _userId = 1;

        private readonly IOracleContext _dbContextMock;
        private readonly CancellationTokenSource _tokenSource = new CancellationTokenSource();

        public TransactionAttributeRepositoryTest()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
        }

        [Fact]
        public async Task CreateTransactionAttributeAsync_Fail_Test()
        {
            //Arrange.

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.CreateTransactionAttributeAsync(_userId, COMPANY_ID, default);

            //Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(InvalidTransactionAttributeDefinition);
        }

        [Fact]
        public async Task CreateTransactionAttributeAsync_Test()
        {
            //Arrange.
            var entityToCreate = new TransactionAttributeToCreate
            {
                Name = "Transaction Attribute",
                Description = "Transaction Attribute Description",
                DisplayOrder = 1,
                DataTypeId = TransactionAttributeDataType.Date
            };

            //Mock.
            _dbContextMock.WithMockData(x => x.EMS_TRANSACTION_ATTRIBUTE, new EMS_TRANSACTION_ATTRIBUTE());

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.CreateTransactionAttributeAsync(_userId, COMPANY_ID, entityToCreate);

            //Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task GetAllTransactionAttributesAsync_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_TRANSACTION_ATTRIBUTE, new EMS_TRANSACTION_ATTRIBUTE
            {
                CompanyId = COMPANY_ID,
                Disable = "N"
            });
            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetAllTransactionAttributesAsync(COMPANY_ID, _tokenSource.Token);
            _tokenSource.Dispose();

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCountGreaterThan(0);
            result.Should().ContainSingle(x => x.CompanyId == COMPANY_ID);
        }


        [Fact]
        public async Task ReorderTransactionAttributeAsync_Test()
        {
            //Arrange.

            // Act

            var entityToUpdate = new List<TransactionAttributeDisplayOrderToUpdate>()
            {
                new TransactionAttributeDisplayOrderToUpdate()
                {
                    Id = 1,
                    DisplayOrder = 2
                },
                new TransactionAttributeDisplayOrderToUpdate()
                {
                    Id = 2,
                    DisplayOrder = 1
                }
            };

            _dbContextMock.WithMockData(g => g.EMS_TRANSACTION_ATTRIBUTE, new List<EMS_TRANSACTION_ATTRIBUTE>()
            {
                new EMS_TRANSACTION_ATTRIBUTE()
                {
                    AttributeName = "TA1",
                    Id = 1,
                    CompanyId = COMPANY_ID,
                    DisplayOrder = 1,
                    Disable = "N"
                },
                new EMS_TRANSACTION_ATTRIBUTE() {
                    AttributeName = "TA2",
                    Id = 2,
                    CompanyId = COMPANY_ID,
                    DisplayOrder = 2,
                    Disable = "N"
                }
            });

            var sut = CreateSubjectUnderTest(_dbContextMock);

            var result = await sut.UpdateAttributeDisplayOrderAsync(entityToUpdate, COMPANY_ID, _userId, _tokenSource.Token);

            var allAttributes = sut.GetAllTransactionAttributesAsync(COMPANY_ID, _tokenSource.Token);

            var updatedDisplayOrderForTA1 = allAttributes.Result.Where(x => x.Id == 1).Select(x => x.DisplayOrder)
                .FirstOrDefault();

            var updatedDisplayOrderForTA2 = allAttributes.Result.Where(x => x.Id == 2).Select(x => x.DisplayOrder)
                .FirstOrDefault();
            _tokenSource.Dispose();
            //Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);

            updatedDisplayOrderForTA1.Should().Be(2);
            updatedDisplayOrderForTA2.Should().Be(1);
        }

        [Theory]
        [InlineData(15)]
        [InlineData(16)]
        public async Task CreateTransactionAttributeAsync_LimitReached_Test(int limitReached)
        {
            //Arrange.
            var entityToCreate = new TransactionAttributeToCreate
            {
                Name = "Transaction Attribute",
                Description = "Transaction Attribute Description",
                DisplayOrder = 1,
                DataTypeId = TransactionAttributeDataType.Date
            };
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var ta = new List<EMS_TRANSACTION_ATTRIBUTE>();

            for (var i = 1; i <= limitReached; i++)
            {
                ta.Add(new EMS_TRANSACTION_ATTRIBUTE
                {
                    AttributeName = $"TA_{i}",
                    DisplayOrder = i,
                    CompanyId = COMPANY_ID,
                    Disable = "N"
                });
            }
            // Mock
            _dbContextMock.WithMockData(g => g.EMS_TRANSACTION_ATTRIBUTE, ta);
            // Act
            var result = await sut.CreateTransactionAttributeAsync(_userId, COMPANY_ID, entityToCreate);

            // Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(TransactionAttributeLimitReachedMessage);
        }

        [Theory]
        [InlineData("AlreadyExists")]
        [InlineData("ALREADYEXISTS")]
        [InlineData("alreadyexists")]
        public async Task CreateTransactionAttributeAsync_NameExists_Test(string taName)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var entityToCreate = new TransactionAttributeToCreate
            {
                Name = taName,
                Description = "Transaction Attribute Description",
                DisplayOrder = 1,
                DataTypeId = TransactionAttributeDataType.Date
            };

            // Mock
            _dbContextMock.WithMockData(g => g.EMS_TRANSACTION_ATTRIBUTE, new List<EMS_TRANSACTION_ATTRIBUTE> {
               new EMS_TRANSACTION_ATTRIBUTE() {
                    AttributeName = "AlreadyExists",
                    Id = 1,
                    CompanyId = COMPANY_ID,
                    DisplayOrder = 2,
                    Disable = "N"
               }
            });
            // Act
            var result = await sut.CreateTransactionAttributeAsync(_userId, COMPANY_ID, entityToCreate);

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


        public static IEnumerable<object[]> GetCodeAndDisplayOrder()
        {
            return Data().Select(d => new object[] { d });
            IEnumerable<(string, int)> Data()
            {
                yield return (default, default);
                yield return ("TA_001", 1);
            }
        }

        private static TransactionAttributeRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new TransactionAttributeRepository(oracleContext);
        }
    }
}
