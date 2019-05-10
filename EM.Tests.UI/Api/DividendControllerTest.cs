using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.Entities.Results;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.Smoke)]
    public class DividendControllerTest : BaseWebDriverTest
    {
        public DividendControllerTest() 
            : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        [Test]
        public void Api_DividendController_CreateAndDeleteDividendEquivalent()
        {
            var awardType = AwardType.RSU;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            var deConfiguration = plan.DividendEquivalentConfigurations.Single(c => c.AwardType == awardType);
            deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateRSU(TestData.EquityHolderId.Aveers, plan.Id, TestData.VestingTemplateId.OneYear, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var deu = new DEU
            {
                Identifier = GetNextName(),
                DividendOrDividendEquivalent = DividendOrDividendEquivalent.DividendEquivalent,
                FmvForRecordDate = 15,
                PaymentAmountPerUnit = 0.25m,
                RecordDate = DateTime.Today,
                PaymentDate = DateTime.Today,
                PaymentMethod = DividendEquivalentType.Stock,
                StockOptionPlanId = plan.Id,
                GrantType = AwardType.ALL,
            };
            deu.Transactions = ApiClient.GetDividendEquivalentPreview(deu);
            Assert.That(deu.Transactions, Has.Exactly(1).Items);

            var creationResult = ApiClient.CreateDividendEquivalent(deu);
            Assert.True(creationResult.Successful);
            Assert.That(creationResult.CreatedIds, Has.Exactly(1).Items);
            var id = creationResult.CreatedIds.Single();

            var receivedDeu = ApiClient.GetDividendEquivalent(id);
            Assert.That(receivedDeu.Identifier, Is.EqualTo(deu.Identifier));
            Assert.That(receivedDeu.FmvForRecordDate, Is.EqualTo(deu.FmvForRecordDate));
            Assert.That(receivedDeu.PaymentAmountPerUnit, Is.EqualTo(deu.PaymentAmountPerUnit));

            var deuIdentifiers = ApiClient.GetDividendEquivalents().Select(s => s.Identifier);
            Assert.That(deuIdentifiers, Does.Contain(deu.Identifier));

            SaveResult deletionResult = ApiClient.DeleteDividendEquivalent(id);
            Assert.True(deletionResult.Successful);

            deuIdentifiers = ApiClient.GetDividendEquivalents().Select(s => s.Identifier);
            Assert.That(deuIdentifiers, Does.Not.Contain(deu.Identifier));
        }

        [Test]
        public void Api_DividendController_CreateAndDeleteDividend()
        {
            var awardType = AwardType.RSA;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateAward(awardType, TestData.EquityHolderId.Aveers, plan.Id, TestData.VestingTemplateId.OneYear, null, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var dividend = new Dividend
            {
                Identifier = GetNextName(),
                DividendOrDividendEquivalent = DividendOrDividendEquivalent.Dividend,
                RecordDate = award.VestingStartDate.AddMonths(1),
                PaymentDate = award.VestingStartDate.AddMonths(1),
                DeclarationDate = award.VestingStartDate.AddMonths(1),
                AppliesTo = DividendAppliesTo.Grant,
                StockOptionPlanId = plan.Id,
                PlanName = plan.PlanName,
                RestrictedStockTypeCode = awardType,
                PaymentMethod = DividendEquivalentType.Stock,
                TaxableCompFMV = 10,
                DividendRoundingRule = RoundingRule.Standard54,
                CalculationMethod = CalculationMethod.CashPerShare,
                PaymentAmountPerUnit = 0.25m,
                CalculationPrice = CalculationPrice.FMVForPurchaseDate,
                FmvForRecordDate = 15,
            };
            dividend.Transactions = ApiClient.GetDividendPreview(dividend);
            Assert.That(dividend.Transactions, Has.Exactly(1).Items);

            var creationResult = ApiClient.CreateDividend(dividend);
            Assert.True(creationResult.Successful);
            //Assert.That(creationResult.CreatedIds, Has.Exactly(1).Items);

            var dividends = ApiClient.GetDividends();
            Assert.That(dividends.Select(d => d.Identifier), Does.Contain(dividend.Identifier));
            var id = dividends.Single(d => d.Identifier == dividend.Identifier).Id;

            var receivedDividend = ApiClient.GetDividend(id);
            Assert.That(receivedDividend.Identifier, Is.EqualTo(dividend.Identifier));
            Assert.That(receivedDividend.FmvForRecordDate, Is.EqualTo(dividend.FmvForRecordDate));
            Assert.That(receivedDividend.PaymentAmountPerUnit, Is.EqualTo(dividend.PaymentAmountPerUnit));

            SaveResult deletionResult = ApiClient.DeleteDividend(id);
            Assert.True(deletionResult.Successful);

            dividends = ApiClient.GetDividends();
            Assert.That(dividends.Select(d => d.Identifier), Does.Not.Contain(dividend.Identifier));
        }
    }
}
