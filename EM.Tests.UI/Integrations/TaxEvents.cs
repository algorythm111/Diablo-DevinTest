using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;

namespace EM.Tests.UI.Integrations
{
    public class TaxEvents : BaseDiabloTest
    {
        Security Security;
        StockIncentivePlan Plan;
        EquityHolder EquityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            Security = SecurityFactory.CreateSecurity(CompanyId);
            Security.AddMarketPrices(new DateTime(2016, 1, 11), 5, 110);
            Security.Id = FixtureTemporaryEntities.CreateSecurity(Security);

            Plan = PlanFactory.CreateStockIncentivePlan(CompanyId, Security.Id);
            Plan.AddAllTaxPaymentMethods().AddAllExercisePaymentMethods();
            Plan.Id = FixtureTemporaryEntities.CreatePlan(Plan);

            EquityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            EquityHolder.AsOfDate = new DateTime(2015, 1, 10);
            EquityHolder.BusinessAddress = null;
            EquityHolder.ResidentialAddress = null;
            EquityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(EquityHolder);
        }

        [Category(TestCategory.Unstable)]
        // TODO
        [TestCase(AwardType.ISO)] // can't add tax
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.PSSM)]
        public void TC32220(AwardType awardType)
        {
            var grant = new GrantManager(Driver, output, SecuredPage)
            {
                EquityHolderCode = EquityHolder.EquityHolderCode,
                GrantDate = "11/02/2016",
                SharesGranted = "100",
                GrantPrice = "10",
                VestingTemplate = TestData.VestingTemplateName.OneYear,
                Plan = Plan.PlanName,
            };
            grant.Create(awardType);
            var profile = grant.ActivateAndOpen();
            var awardNumber = GetNextName();
            profile.EnterGrantNumber(awardNumber);
            var taxEventItem = profile.GetTaxEvent(TransactionType.FullRSTax);
            if (taxEventItem != null)
            {
                taxEventItem.SelectElection(ElectionMethod.WithholdToCover);
                taxEventItem.SelectTaxPaymentMethod(AwardPaymentMethod.WithholdToCover);
                taxEventItem.SelectShareElection(ShareElectionMethod.HoldRemaining);
            }
            GrantDetailsActions.Save();

            TransactionDetails tr;

            if (awardType.IsPerformance())
            {
                tr = GrantDetailsActions.NewPerformanceEvent().VestWithReleaseMultiplier(awardNumber, 100).OpenTransaction(awardNumber);
            }
            else if (awardType.IsOptionGrant())
            {
                tr = GrantDetailsActions
                    .NewOptionExercise()
                    .SaveExercise(new DateTime(2017, 2, 12), 100, NewOptionExercisePage.ExerciseMode.Transacted, AwardPaymentMethod.CashCheck, TaxPaymentMethod.WithholdToCover);
            }
            else
            {
                tr = GrantDetailsActions.NewRsEvent().Process(awardNumber, RsEventTypes.VestWithRelease).OpenTransaction(awardNumber);
            }

            Assert.That(tr.TaxItems, Is.Empty);
            tr.AddTaxItem(TestData.TaxItem.Federal, TaxItemType.Rate, 20m);
            Assert.AreEqual(20, tr.SharesWithheldforTaxesAsInt);

            grant.Open();
            var t = GrantDetailsTabBar.OpenTransactions();
            Assert.AreEqual(1, t.TaxableEventsGrid.Count);
            var row = t.TaxableEventsGrid.GetRow(0);
            Assert.AreEqual("20", row["Shares Withheld"]);

            Assert.AreEqual(3, t.SecurityTransactionsGrid.Count);
            // Assert.AreEqual("100", t.SecurityTransactionsGrid.GetRow(0)["Shares Issued"]); // RSA: 100, RSU:80, correct?
            Assert.AreEqual("20", t.SecurityTransactionsGrid.GetRow(1)["Shares Issued"]);
            // Assert.AreEqual("80", t.SecurityTransactionsGrid.GetRow(2)["Shares Issued"]); // RSA:80, RSU:60, correct?
        }
    }
}
