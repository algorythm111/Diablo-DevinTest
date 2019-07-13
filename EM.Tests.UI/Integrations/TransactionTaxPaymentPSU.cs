using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Integrations
{
    public class TransactionTaxPaymentPSU : BaseDiabloTest
    {
        PlanDetailsTransactions planPage;
        StockIncentivePlan plan;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);
        }

        [SetUp]
        public void SetUp()
        {
            planPage = new PlanDetailsTransactions(Driver, output, plan.Id, SecuredPage);
        }

        // blocked by Bug 28970:UX - No tax payment methods available when exercising CPSU, CRSU, PSS, PSU, RSA, RSP, RSU

        /// <summary>
        /// Set Default to Cash Check	
        /// Set During Blackout to Cash Check
        /// Check box Participant can choose tax payment
        /// Create Blackout Period during Vesting
        /// Release Event PSU Deferred Release Default is Cash Check    
        /// 
        /// Verify Cash Check for Default and Blackout
        /// </summary>
        [Test]
        [Priority(1)]
        public void TransactionTaxPaymentPSUDeferredReleaseNormalVestingwBlackout_TC19906()
        {
            var cfg = planPage.Load().TaxPaymentConfig("PSU");
            cfg.SelectDefaultTaxPaymentMethod(TaxPaymentMethod.CashCheck);
            cfg.SelectDefaultTaxPaymentMethodDuringBlackout(TaxPaymentMethod.CashCheck);
            cfg.SelectParticipantCanChooseTaxPayment();
            PlanDetailsActions.Save();

            //TODO step Create Blackout Period during Vesting ???
        }
    }
}
