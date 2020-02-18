using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class IntegrationRepositoryTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetIssuerIntegrationTransferStatusTest()
        {
            var companyId = 153285; // CU Bancroft

            var transfers = IntegrationRepository.GetIssuerIntegrationTransferStatus(companyId, 1000, 1, null, null, false);
            Assert.NotEmpty(transfers);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetIssuerIntegrationTransferStatusErrorsTest()
        {
            var companyId = 152285; // 152285
            var runid = "ae05436a-85b2-46d6-8633-ede37e59ee29";

            var errs = IntegrationRepository.GetIssuerIntegrationTransferStatusErrors(companyId, runid);
            Assert.NotEmpty(errs);
        }
    }
}
