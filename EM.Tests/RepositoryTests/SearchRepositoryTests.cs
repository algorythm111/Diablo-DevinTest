using System.Linq;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class SearchRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SearchRestrictedAwardsTest()
        {
            var companyId = 153774;
            var searchText = "6";
            var expectedId = "5068740"; // PSU, grant number 6

            var results = SearchRepository.SearchRestrictedAwards(companyId, searchText, null);
            Assert.NotEmpty(results);
            Assert.Contains(results, x =>x.Id == expectedId);
            
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SearchOptionsTest()
        {
            var companyId = 153774;
            var searchText = "6512";
            var expectedId = "7627689"; // ISO, 6512

            var results = SearchRepository.SearchOptions(companyId, searchText, null);
            Assert.NotEmpty(results);
            Assert.Contains(results, x => x.Id == expectedId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SearchEquityholdersTest()
        {
            var companyId = 153774;
            var searchText = "John Doe"; // ownername
            var expectedId = "3766178"; // John Doe

            var results = SearchRepository.SearchEquityholders(companyId, searchText, null);
            Assert.NotEmpty(results);
            Assert.Contains(results, x => x.Id == expectedId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SearchReportsTest()
        {
            var companyId = 153774;
            var searchText = "ACCT_ENTRIES_LIAB_AWRD";
            var roleId = 22;
            var userId = 0;

            var results = SearchRepository.SearchReports(companyId, searchText, null, roleId, userId);
            Assert.NotEmpty(results);
            Assert.Contains(results, x =>x.Id == "ACCT_ENTRIES_LIAB_AWRD");
        }

    }
}
