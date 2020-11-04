using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.EntityTests.Repositories
{
    [Trait("TestCategory", "IntegrationTest")]
    public class DocumentManagementMigrationRepositoryIntegrationTests : BaseTest
    {
        [Fact(Skip = "Dev Test")]
        public void MigrateCompanies()
        {
            this.DocumentManagementMigrationRepository.MigrateCompanies();
        }
    }
}
