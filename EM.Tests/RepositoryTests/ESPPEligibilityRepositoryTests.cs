using System;
using System.Linq;
using EM.Entities.Repositories;
using EM.Tests.DataGeneration;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class ESPPEligibilityRepositoryTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetESPPEligibilitiesByEquityHolderCodeTest()
        {
            int companyid = 107251;
            string equityHolderCode = "8000090";
            var eligibilities = ESPPEligibilityRepository.GetESPPEligibilitiesByEquityHolderCode(companyid, equityHolderCode);
            Assert.NotNull(eligibilities);
            Assert.True(eligibilities.Count > 0);
            var eligibilitiesWithEquityHolderId = eligibilities.Select(x => x.EquityHolderId > 0);
            Assert.NotNull(eligibilitiesWithEquityHolderId);
            Assert.True(eligibilitiesWithEquityHolderId.Count() == eligibilities.Count);

            companyid = 139537;
            equityHolderCode = "I1116"; //Does not have an equity holder ID as of 2018/03/09
            eligibilities = ESPPEligibilityRepository.GetESPPEligibilitiesByEquityHolderCode(companyid, equityHolderCode);
            Assert.NotNull(eligibilities);
            Assert.True(eligibilities.Count > 0);
            var eligibilitiesWithoutEquityHolderId = eligibilities.Select(x => x.EquityHolderId <= 0);
            Assert.NotNull(eligibilitiesWithoutEquityHolderId);
            Assert.True(eligibilitiesWithoutEquityHolderId.Count() == eligibilities.Count);
        }
    }
}
