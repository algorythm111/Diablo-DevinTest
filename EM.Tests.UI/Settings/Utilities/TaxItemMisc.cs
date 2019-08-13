using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems.TaxItemDetail;
using Assert = NUnit.Framework.Assert;
using EM.Tests.UI.Model.Diablo;

namespace EM.Tests.UI.Settings.Utilities
{
    public class TaxItemMisc : BaseDiabloTest
    {
        [SetUp]
        public void SetUp()
        {
            // TaxItemsList.Load loads an uninitialized page when called from the tax item detail page.
            // In order to prevent that, we go to the dashboard first.
            DashboardPage.Load();
        }

        [Test]
        [Priority(1)]
        public void TaxItemsTransactionsHasSelectAllCheckbox_TC31133()
        {
            TaxItemTransactions.Load();

            TaxItemTransactions.SelectAll.Select();
            Assert.That(TaxItemTransactions.Items.Select(x => x.Selected), Is.All.True);

            TaxItemTransactions.SelectAll.Deselect();
            Assert.That(TaxItemTransactions.Items.Select(x => x.Selected), Is.All.False);
        }

        [Test]
        [Priority(2)]
        public void ReloadTaxItems_TC24313()
        {
            const string taxItemCode = "TI";
            var taxName = GetNextName();
            var country = TestData.Country.UnitedStates;
            var state = TestData.State.Colorado;
            var rate1 = 5;
            var rate2 = 10;

            // Create a tax item with 5% rate
            TaxItemsList.Load();
            var taxItemPage = TaxItemsListActions.CreateNew();
            taxItemPage.EnterTaxItemName(taxName);
            taxItemPage.EnterTaxCode(taxItemCode);
            taxItemPage.SelectCountry(country);
            taxItemPage.SelectStateProvince(state);
            taxItemPage.Apply(TaxAddressApplication.Residence);
            taxItemPage.Rounding(RoundingRule.Standard54);
            taxItemPage.SelectPrecision(2);
            taxItemPage.AddNewItem(new DateTime(2001, 1, 1), TaxType.Rate, rate1);
            var listPage = TaxItemDetailsActions.SaveAndExit();

            TestTemporaryEntities.QueueDisposal(c => c.DeleteTaxItem(taxName, taxItemCode));

            // Set up the tax item to apply to Vest with Release transactions
            var taxItemTransactionsPage = TaxItemsListActions.Transactions();
            taxItemTransactionsPage.SelectTransactionType(TransactionType.FullRSTax).SelectTaxItem(taxName);
            taxItemTransactionsPage.SaveTransactions();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.ResidentialAddress.Country = country;
            equityHolder.ResidentialAddress.State = state;
            equityHolder.ResidentialAddress.AsOfDate = new DateTime(2001, 1, 1);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateRSA(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            //award.SharesGranted = 350;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process Vest with Release
            ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithRelease, award.Id, award.AwardNumber, DateTime.Today).CheckSuccess();

            // Open the transaction detail page and remember the tax cost
            EquityTransactionsList.Load();
            var transactionPage = EquityTransactionsList.OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            transactionPage.FocusTaxItemsSection();
            var taxCost1 = transactionPage.TaxItems.Single(x => x.Item == taxName).CostAsDecimal;

            // Change the rate to 10%
            TaxItemsList.Load();
            taxItemPage = TaxItemsList.Open(taxName);
            taxItemPage.Grid.SelectAll();
            taxItemPage.DeleteSelectedAndConfirm();
            taxItemPage.AddNewItem(new DateTime(2001, 1, 1), TaxType.Rate, rate2);
            taxItemPage.Actions.SaveAndExit();

            // Open the transaction detail page again and click "Reload Tax Items"
            EquityTransactionsList.Load();
            transactionPage = EquityTransactionsList.OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            transactionPage.ReloadTaxItems();

            // Check the updated tax cost
            transactionPage.FocusTaxItemsSection();
            var taxCost2 = transactionPage.TaxItems.Single(x => x.Item == taxName).CostAsDecimal;
            Assert.That(taxCost2, Is.EqualTo(taxCost1 * 2));
        }

        //[Test]
        //[Priority(2)]
        //public void BrokerJurisdictionDisplayed_TC24302()
        //{
        //    NewTaxItem.Load();
        //    Assert.That(NewTaxItem.BrokerJurisdictionDisplayed);
        //}

        [Test]
        [Priority(2)]
        public void TaxItemRemoveDistrict()
        {
            string country = TestData.Country.UnitedStates;
            string state = TestData.State.Colorado;
            string district = "Denver";

            var taxItem = TaxItemFactory.CreateTaxItem(country, state, GetNextName());
            taxItem.District = district;
            taxItem.Id = TestTemporaryEntities.CreateTaxItem(taxItem);

            var taxItemDetail = new TaxItemDetail(Driver, taxItem.Id, SecuredPage).Load();
            Assert.That(taxItemDetail.DistrictRegion, Is.EqualTo(district));

            taxItemDetail.SelectDistrictRegion("--None--");
            taxItemDetail.Actions.SaveAndExit();
            taxItemDetail.Reload();
            Assert.That(taxItemDetail.DistrictRegion, Is.Empty);
        }

        [TestCase(3, 6)]
        [TestCase(5, 2)]
        [Priority(2)]
        public void TaxPrecisionInTransactionDetails_TC44718(int taxPrecision, int sharePresicion)
        {
            var taxName = GetNextName();
            var taxRate = StaticRandom.GetDecimal(3, 15, 8);

            NewTaxItem.Load();
            NewTaxItem.Create(taxName, "TI", TestData.Country.UnitedStates, TaxAddressApplication.Residence, RoundingRule.Standard54, taxPrecision);
            NewTaxItem.AddNewItem(DateTime.Today.AddYears(-10), TaxType.Rate, taxRate);
            NewTaxItem.SelectPrecision(taxPrecision);
            NewTaxItem.Actions.SaveAndExit();

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.SharePrecision = sharePresicion;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateRSA(FixtureEntityBin.EquityHolder.Id, plan.Id);
            award.SharesGranted = StaticRandom.GetDecimal(100, 1000, 8);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithRelease, award.Id, award.AwardNumber, award.VestingStopDate.Value).CheckSuccess();

            EquityTransactionsList.Load();
            var transactionPage = EquityTransactionsList.OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            var expectedCost = decimal.Round(award.SharesGranted * transactionPage.FmvOnEventDateAsDecimal * taxRate / 100, taxPrecision, MidpointRounding.AwayFromZero);

            transactionPage.AddTaxItem(taxName, TaxItemType.Rate, taxRate);
            Assert.That(transactionPage.TaxItems.Single(x => x.Item == taxName).CostAsDecimal, Is.Positive.And.EqualTo(expectedCost));
        }
    }
}
