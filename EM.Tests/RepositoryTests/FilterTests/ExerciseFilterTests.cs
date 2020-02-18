using System;
using System.Collections.Generic;
using Xunit;

namespace EM.Tests.RepositoryTests.FilterTests
{
    public class ExerciseFilterTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestId()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("id", new List<string> { "3590328", "3735645", "3833988" });
            var items = TransactionRepository.GetExercises(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
            Assert.True(items.Count == 3);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestDisplayName()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolder.displayName", new List<string> { "Hank" });
            var items = TransactionRepository.GetExercises(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestEquityHolderCode()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolder.equityHolderCode", new List<string> { "Harsco1" });
            var items = TransactionRepository.GetExercises(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestAwardNumber()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("stockOption.awardNumber", new List<string> { "1002" });
            var items = TransactionRepository.GetExercises(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestAwardType()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("stockOption.awardType", new List<string> { "ISO" });
            var items = TransactionRepository.GetExercises(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestGrantDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("stockOption.grantDate", new List<string> { "1/21/2010" });
            var items = TransactionRepository.GetExercises(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestGrantPrice()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("grantPrice", new List<string> { "2" });
            var items = TransactionRepository.GetExercises(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestSharesGranted()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("stockOption.sharesGranted", new List<string> { "1000" });
            var items = TransactionRepository.GetExercises(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestTransactionType()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("transactionType", new List<string> { "Stock Option Exercise" });
            var items = TransactionRepository.GetExercises(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestExerciseDate()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("exerciseDate", new List<string> { "11/13/2014" });
            var items = TransactionRepository.GetExercises(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestSharesExercised()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("sharesExercised", new List<string> { "1000" });
            var items = TransactionRepository.GetExercises(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestSharesDistributed()
        {
            int companyId = 106371; // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("sharesDistributed", new List<string> { "1000" });
            var items = TransactionRepository.GetExercises(companyId, 100, 1, filters);
            Assert.NotEmpty(items);
        }

    }
}
