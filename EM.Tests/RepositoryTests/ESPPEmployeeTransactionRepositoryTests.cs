using System;
using System.Linq;
using EM.Entities.Repositories;
using EM.Tests.DataGeneration;
using Xunit;
using EM.BusinessLogic.ESPP;
using System.Collections.Generic;

namespace EM.Tests.RepositoryTests
{
    public class ESPPEmployeeTransactionRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetESPPContributionsByEquityHolderIdTest()
        {
            int companyid = 151898;
            int equityHolderId = 3766409;
            ESPPContribution contribution = null;
            var contributions = ESPPEmployeeTransactionRepository.GetESPPContributionsByEquityHolderId(companyid, equityHolderId);
            if (contributions != null)
            {
                contribution = contributions.FirstOrDefault();
            }
            Assert.NotNull(contributions);
            Assert.True(contributions.Count > 0);
            Assert.True(contribution.EsppContributionType == BusinessLogic.ESPP.Enums.ESPPContributionType.LumpSum
                || contribution.EsppContributionType == BusinessLogic.ESPP.Enums.ESPPContributionType.Payroll);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetESPPPurchasesByEquityHolderIdTest()
        {
            int companyid = 151898;
            int equityHolderId = 3766409;
            ESPPPurchase purchase = null;
            var purchases = ESPPEmployeeTransactionRepository.GetESPPPurchasesByEquityHolderId(companyid, equityHolderId);
            if (purchases != null)
            {
                purchase = purchases.FirstOrDefault();
            }
            Assert.NotNull(purchases);
            Assert.True(purchases.Count > 0);
            Assert.NotNull(purchase);
            Assert.True(purchase.TotalContributionsCollected > 0);
        }
    }
}
