using EM.Entities;
using EM.Entities.Companies;
using EM.Entities.Repositories;
using NSubstitute;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class FileManagerRepositoryTests : BaseTest
    {
        private readonly IOracleContext _oracleContext = Substitute.For<IOracleContext>();
        private readonly FileManagerRepository _fileManagerRepository;
        private const int CompanyId = 12345;
        private const string Expected = "TestCompany";

        public FileManagerRepositoryTests()
        {
            _oracleContext.WithMockData(c => c.BS__EMS_COMPANIES, new BS__EMS_COMPANY
            {
                COMPANYID = CompanyId,
                CLIENTCOMPANYID = Expected
            });

            _fileManagerRepository = new FileManagerRepository(_oracleContext);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetRootFolder_Returns_ClientCompanyId()
        {
            // Act
            var result = _fileManagerRepository.GetRootFolder(CompanyId);

            // Assert
            Assert.Equal(Expected, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetRootFolder_With_Invalid_CompanyId_Returns_Null()
        {
            // Act
            var result = _fileManagerRepository.GetRootFolder(0000);

            // Assert
            Assert.Null(result);
        }
    }
}
