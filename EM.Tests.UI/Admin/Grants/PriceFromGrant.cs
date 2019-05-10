using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    //TODO: rename class

    public class PriceFromGrant : BaseDiabloTest
    {
        Security security;
        StockIncentivePlan plan;

        SecurityDetailPrices securityPage;
        PlanDetailsFmv Fmv;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = nameof(PriceFromGrant) + "_" + StaticRandom.GetString();
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);
        }

        [SetUp]
        public void SetUp()
        {
            securityPage = new SecurityDetailPrices(Driver, security.Id, SecuredPage);
            Fmv = new PlanDetailsFmv(Driver, plan.Id, SecuredPage);
        }

        /// <summary>
        /// Test loading market price from Grant.
        /// 
        /// Securities Prices Verify Price for 11/01/2016 26.50	
        /// Admin Grants
        /// Select Employee and create NQSO Grant Date 11/01/2016	
        /// Import price for Grant Date FMV is 26.50	
        /// </summary>
        [Test]
        [Priority(1)]
        public void LoadingMarketPriceFromGrant_TC19633()
        {
            var price = 26.50m;
            var date = new DateTime(2016, 11, 1);
            var grantDate = DiabloHelper.Date(date.AddDays(1));

            // Add price to plan
            securityPage.Load().Add(date, price, price, price, price);
            SecurityDetailsActions.Save();

            var page = NewGrantParticipant.Load()
                .Select(TestData.EquityHolderCode.Lcalresien);
            var details = page.Next()
                .EnterGrantDate(grantDate)
                .SelectPlan(plan.PlanName)
                .SelectNqsoGrantType();

            details.ClickLoadMarketPrice();
            Assert.That(details.GrantPriceAsDecimal, Is.EqualTo(price));
        }

        [Test]
        [Priority(1)]
        public void CanCheckTaxableCompensationCheckboxesOnFmvTab_TC28712()
        {
            Fmv.Load();
            Fmv.NqsoSellAll = true;
            Fmv.NqsoSellToCover = true;
            PlanDetailsActions.SaveAndExit();
            Fmv.Load();
            Assert.True(Fmv.NqsoSellAll, "Share Election is 'Sell All'");
            Assert.True(Fmv.NqsoSellToCover, "Grant Price and/or Tax Payment is 'Sell to Cover'");
        }
    }
}
