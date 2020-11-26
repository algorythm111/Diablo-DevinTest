using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace EM.Tests.EntityTests.Repositories
{
    [Trait("TestCategory", "IntegrationTest")]
    public class DocumentManagementMigrationRepositoryIntegrationTests : BaseTest
    {
        public DocumentManagementMigrationRepositoryIntegrationTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact(Skip = "Dev Test")]
        //[Fact]
        public void MigrateCompanies()
        {
            this.DocumentManagementMigrationRepository.MigrateCompanies();
        }
    }
}
