using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Services;
using EM.BusinessLogic.TransactionAttribute;
using EM.DTO.TransactionAttribute.Enums;
using EM.Entities.Results;
using EM.Tests.Fixtures;
using FluentAssertions;
using NSubstitute;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessLogicTests.TransactionAttribute
{
    [Trait("TestCategory", "UnitTest")]
    public class TransactionAttributeServiceTest : BaseTest
    {
        private const long COMPANY_ID = 106371; // ABCC Sample Company
        private const long _userId = 1;

        private readonly ITransactionAttributeRepository _transactionAttributeRepo;
        private readonly TransactionAttributeToCreate _taToCreate;
        private readonly CancellationTokenSource _tokenSource = new CancellationTokenSource();

        public TransactionAttributeServiceTest()
        {
            AutomapperFixture.Initialize();
            _transactionAttributeRepo = Substitute.For<ITransactionAttributeRepository>();
            _taToCreate = Substitute.For<TransactionAttributeToCreate>();
        }

        [Theory]
        [MemberData(nameof(TransactionAttributeData))]
        public async Task CreateTransactionAttributeAsync_Test((string name, int displayOrder) taData)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_transactionAttributeRepo);

            // Mock
            _transactionAttributeRepo.GetAllTransactionAttributesAsync(Arg.Any<long>(), _tokenSource.Token)
                .Returns(new List<TransactionAttributeResult>
                    {
                        new TransactionAttributeResult
                        {
                            Name = taData.name,
                            DisplayOrder = taData.displayOrder,
                            DataTypeId = TransactionAttributeDataType.Date
                        }
                    });
            _tokenSource.Dispose();
            _transactionAttributeRepo.CreateTransactionAttributeAsync(Arg.Any<long>(), Arg.Any<long>(), _taToCreate)
                 .Returns(new SaveResult());
            _taToCreate.Name = $"{taData.name}_Mock";

            // Act
            var result = await sut.CreateTransactionAttributeAsync(_taToCreate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task GetTransactionAttributesAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_transactionAttributeRepo);
            //Act
            var result = await sut.GetTransactionAttributesAsync(COMPANY_ID, _tokenSource.Token);
            _tokenSource.Dispose();
            //Assert
            result.Should().NotBeNull();
        }

        public static IEnumerable<object[]> TransactionAttributeData()
        {
            return Data().Select(d => new object[] { d });
            IEnumerable<(string, int)> Data()
            {
                yield return ("TA", 1);
                yield return ("Transaction Attribute", 2);
                yield return ("Transaction Attribute With Empty Description", 150);
            }
        }

        private static TransactionAttributeService CreateSubjectUnderTest(ITransactionAttributeRepository transactionAttributeRepo = null)
        {
            return new TransactionAttributeService(transactionAttributeRepo);
        }
    }
}
