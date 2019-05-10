using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.Entities.Results;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.SelfTest
{
    [Category(TestCategory.SelfTest)]
    public class WebApi : BaseWebDriverTest
    {
        public WebApi() : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        // Bug 36010:UX - UE upon running report when an award is being deleted
        [TestCase(AwardType.RSA, 20, ReportsEnum.RestrictedAwardStatus)]
        [TestCase(AwardType.RSA, 20, ReportsEnum.RestrictedStockFutureVesting)]
        [TestCase(AwardType.RSA, 20, ReportsEnum.AccountingEntriesRSbySubsidiary)]
        [TestCase(AwardType.RSA, 20, ReportsEnum.AccountingEntriesRSbyExpGroup)]
        [TestCase(AwardType.ISO, 20, ReportsEnum.AccountingEntriesOptionsbyDepartment)]
        public void Api_ReportController_RunReportWhileRemovingAward(AwardType awardType, int awardsNumber, ReportsEnum reportsEnum)
        {
            string reportCode = reportsEnum.Code();

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create awards pool
            IEnumerable<IAward> awards = Enumerable.Range(0, awardsNumber).Select(i => AwardFactory.CreateAward(awardType, equityHolder.Id));
            awards = awards.AsParallel().Select(a => ApiClient.CreateAndGetAward(a, true)).ToList();

            // Start running report -- may throw 500 error here
            Task<ReportResult> task = Task.Factory.StartNew(() => ApiClient.RunStandardReport(reportCode));

            // While the report is running, start deleting awards in parallel
            Parallel.ForEach(awards, award => ApiClient.DeleteAward(award.AwardType, award.Id).CheckSuccess());

            // Wait for report to complete
            Task.WaitAll(task);
            Assert.That(task.Result.Successful);
        }

        [TestCase(AwardType.CPSUB, 20)]
        [TestCase(AwardType.CPSUM, 20)]
        [TestCase(AwardType.CRSU, 20)]
        [TestCase(AwardType.CSAR, 20)]
        [TestCase(AwardType.ISO, 20)]
        [TestCase(AwardType.NQSO, 20)]
        [TestCase(AwardType.PNQ, 20)]
        [TestCase(AwardType.PSSB, 20)]
        [TestCase(AwardType.PSSM, 20)]
        [TestCase(AwardType.PSUB, 20)]
        [TestCase(AwardType.PSUM, 20)]
        [TestCase(AwardType.RSA, 20)]
        [TestCase(AwardType.RSP, 20)]
        [TestCase(AwardType.RSU, 20)]
        [TestCase(AwardType.SSAR, 20)]
        public void Api_AwardController_GetAllAwardsWhileRemovingAward(AwardType awardType, int awardsNumber)
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create awards pool
            IEnumerable<IAward> awards = Enumerable.Range(0, awardsNumber).Select(i => AwardFactory.CreateAward(awardType, equityHolder.Id));
            awards = awards.AsParallel().WithDegreeOfParallelism(awardsNumber).Select(a => ApiClient.CreateAndGetAward(a, true)).ToList();

            var filter = new Dictionary<string, List<string>>()
            {
                { "awardType", new List<string> () {awardType.GetDescription() } },
            };

            // Start getting awards
            Task<List<BaseAward>> task = Task.Factory.StartNew(() => ApiClient.GetAllAwards(filter));

            // While getting award list, start deleting awards in parallel
            Parallel.ForEach(awards, award => ApiClient.DeleteAward(award.AwardType, award.Id).CheckSuccess());

            // Wait for GetAllAwards to complete
            Task.WaitAll(task);
        }

        [TestCase(AwardType.ISO, 20)]
        public void Api_AwardController_DeleteAwards(AwardType awardType, int awardsNumber)
        {
            // Create awards pool
            IEnumerable<IAward> awards = Enumerable.Range(0, awardsNumber).Select(i => AwardFactory.CreateAward(awardType));
            awards = awards.AsParallel().WithDegreeOfParallelism(awardsNumber).Select(a => ApiClient.CreateAndGetAward(a, true)).ToList();
            var filter = new Dictionary<string, List<string>>()
            {
                { "awardType", new List<string> () {awardType.GetDescription() } },
            };

            // Start getting awards -- does not throw 500 error here
            Task<List<BaseAward>> task = Task.Factory.StartNew(() => ApiClient.GetAllAwards(filter));

            awards.AsParallel().WithDegreeOfParallelism(awardsNumber).Select(award => ApiClient.DeleteAward(award.AwardType, award.Id).CheckSuccess());

            // While getting award list, start deleting awards in parallel
            //Parallel.ForEach(awards, award => ApiClient.DeleteAward(award.AwardType, award.Id).CheckSuccess());

            Task.WaitAll(task);
        }

        [Test]
        public void Api_CompanyController_CreateAndDeleteCompany()
        {
            // Create a company.
            var company = CompanyFactory.CreateCompany("~TestApiClient_" + StaticRandom.GetString());
            var creationResult = ApiClient.CreateCompany(company);
            Assert.True(creationResult.Successful);
            int id = creationResult.CreatedIds.Single();

            // Retrieve the list of company names and verify that the newly created company is in it.
            var names = ApiClient.GetCompanyNames().Values;
            Assert.That(names, Does.Contain(company.CompanyName));

            // Delete the company.
            var deletionResult = ApiClient.DeleteCompany(id);
            Assert.True(deletionResult.Successful);

            // Retrieve the list of company names again and verify that the deleted company is not in it.
            names = ApiClient.GetCompanyNames().Values;
            Assert.That(names, Does.Not.Contain(company.CompanyName));
        }

        [Test]
        public void Api_TaxController_CallSaveTaxItemTransactionsInParallel()
        {
            // Create a Tax Item
            var taxItem = TaxItemFactory.CreateTaxItem();
            taxItem.Id = TestTemporaryEntities.CreateTaxItem(taxItem);
            var transactions = ApiClient.GetTaxItemTransactions();
            transactions.ForEach(t => t.TaxItems.Add(taxItem));

            // Save transactions in parallel
            Parallel.ForEach(Enumerable.Range(0, 20), i => ApiClient.SaveTaxItemTransactions(transactions).CheckSuccess());
        }

        [Test]
        public void Api_TaxController_CallSaveTaxItemTransactionsInParallelForDifferentCompanies()
        {
            var user = EnvironmentManager.Instance.MultipleRolesRW;
            var company1Id = EnvironmentManager.Instance.CompanyId;
            var company2Id = EnvironmentManager.Instance.Company2Id;

            var apiClient1 = WebApiClient.Login(user.Name, user.Password, (int)LoginRole.StockOptionAdmin, company1Id);
            var apiClient2 = WebApiClient.Login(user.Name, user.Password, (int)LoginRole.StockOptionAdmin, company2Id);

            var tempEntities1 = new TemporaryEntities(apiClient1);
            var tempEntities2 = new TemporaryEntities(apiClient2);

            var taxItem1 = TaxItemFactory.CreateTaxItem();
            var taxItem2 = TaxItemFactory.CreateTaxItem();

            taxItem1.Id = tempEntities1.CreateTaxItem(taxItem1);
            taxItem2.Id = tempEntities2.CreateTaxItem(taxItem2);

            var transactions1 = apiClient1.GetTaxItemTransactions();
            transactions1.ForEach(t => t.TaxItems.Add(taxItem1));

            var transactions2 = apiClient2.GetTaxItemTransactions();
            transactions2.ForEach(t => t.TaxItems.Add(taxItem2));

            var task1 = Task.Factory.StartNew(() => apiClient1.SaveTaxItemTransactions(transactions1));
            var task2 = Task.Factory.StartNew(() => apiClient2.SaveTaxItemTransactions(transactions2));
            Task.WaitAll(task1, task2);
        }
    }
}