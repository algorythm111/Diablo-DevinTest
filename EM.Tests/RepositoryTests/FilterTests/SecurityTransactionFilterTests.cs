using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.RepositoryTests.FilterTests
{
    public class SecurityTransactionFilterTests : BaseTest
    {

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestDisplayName()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("registeredOwner.displayName", new List<string> { "Hank" });
            var items = TransactionRepository.GetSecurityTransactions(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestEqhCode()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("registeredOwner.equityHolderCode", new List<string> { "K" });
            var items = TransactionRepository.GetSecurityTransactions(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestCertificateNumber()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("certificateNumber", new List<string> { "1" });
            var items = TransactionRepository.GetSecurityTransactions(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestIssueType()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("issueType", new List<string> { "Stock Sale" });
            var items = TransactionRepository.GetSecurityTransactions(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestIssueDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("issueDate", new List<string> { "8/1/2008" });
            var items = TransactionRepository.GetSecurityTransactions(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestSharePrice()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("sharePrice", new List<string> { "5" });
            var items = TransactionRepository.GetSecurityTransactions(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterSharePriceWithCurrencyTest()
        {
            const int companyId = 106371; // ABCC
            const string currency = "USD";
            var filters = new Dictionary<string, List<string>> { { "sharePrice", new List<string> { currency } } };
            var items = TransactionRepository.GetSecurityTransactions(companyId, 100, 1, filters);

            Assert.NotEmpty(items);
            Assert.Equal(currency, items.First().Security.StockExchangeCurrency);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestSharesIssued()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("sharesIssued", new List<string> { "1000" });
            var items = TransactionRepository.GetSecurityTransactions(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestSecurityName()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("security.displaySecurityName", new List<string> { "Common" });
            var items = TransactionRepository.GetSecurityTransactions(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestIssueStatus()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("issueStatus", new List<string> { "Active" });
            var items = TransactionRepository.GetSecurityTransactions(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }
    }
}
