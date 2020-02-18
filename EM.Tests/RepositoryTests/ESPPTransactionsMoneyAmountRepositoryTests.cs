using System;
using System.Linq;
using Xunit;
using EM.BusinessLogic.ESPP;
using EM.Entities.Repositories;

namespace EM.Tests.RepositoryTests
{
    public class EsppTransactionsMoneyAmountRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetTransactionsAmountsTest()
        {
            int companyid = 106371;
            ESPPTransactionsMoneyAmount transaction = null;
            var events = EsppTransactionsMoneyAmountRepository.GetTransactionsAmounts(companyid, 100, 1);

            if (events != null)
            {
                transaction = events.FirstOrDefault();
            }

            Assert.NotNull(transaction);
            Assert.True(events.Count>0);
        }
    }
}
