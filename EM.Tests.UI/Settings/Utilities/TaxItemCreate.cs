using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Globalization;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using static EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems.TaxItemDetail;
using Assert = NUnit.Framework.Assert;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using System.Collections.Generic;
using EM.BusinessLogic.Taxes;

namespace EM.Tests.UI.Settings.Utilities
{
    public class TaxItemCreate : BaseDiabloTest
    {
        readonly string CODE = "TI";
        readonly string COUNTRY = TestData.Country.UnitedStates;
        readonly string STATE = TestData.State.California;

        EquityHolder EquityHolder;
        string taxName;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            EquityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            EquityHolder.ResidentialAddress = CommonFactory.CreateAddress(AddressType.Residential, STATE, COUNTRY);
            EquityHolder.BusinessAddress = CommonFactory.CreateAddress(AddressType.Work, STATE, COUNTRY);
            EquityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(EquityHolder);
        }

        [SetUp]
        public void SetUp()
        {
            taxName = GetNextName();
        }

        [TearDown]
        public void TearDown()
        {
            if (!string.IsNullOrEmpty(taxName))
            {
                var taxItems = ApiClient.GetTaxItems().Where(t => t.Name == taxName);
                if (taxItems.Any())
                {
                    ApiClient.DeleteTaxItem(taxItems.Single().Id).CheckSuccess();
                }
            }
        }

        /// <summary>
        /// New tax item from tax item list
        /// 
        /// Create new tax item from Maintenance > tax item list	
        /// 
        /// Verified in List and Saved
        /// </summary>
        [Test]
        [Priority(2)]
        public void NewTaxItemFromTaxItemList_TC15822()
        {
            TaxItemsList.Load();
            var tax = TaxItemsListActions.CreateNew();

            tax.EnterTaxItemName(taxName);
            tax.EnterTaxCode(CODE);
            tax.SelectCountry(COUNTRY);
            tax.SelectStateProvince(STATE);
            tax.Apply(TaxAddressApplication.Residence);
            tax.Rounding(RoundingRule.Standard54);
            tax.SelectPrecision(2);

            tax.AddNewItem(new DateTime(2001, 1, 1), TaxType.Rate, 5, 10000);
            var list = TaxItemDetailsActions.SaveAndExit();

            list.FilterByTaxName(taxName);
            Assert.That(list.Grid.Count, Is.EqualTo(1));
        }

        [Test]
        [Priority(2)]
        public void ApplyTaxItemToTransType_TC15824()
        {
            var taxAddressApplication = TaxAddressApplication.Residence;

            NewTaxItem.Load();
            NewTaxItem.EnterTaxItemName(taxName);
            NewTaxItem.EnterTaxCode(CODE);
            NewTaxItem.SelectCountry(COUNTRY);
            NewTaxItem.SelectStateProvince(STATE);
            NewTaxItem.Apply(taxAddressApplication);
            NewTaxItem.Rounding(RoundingRule.Down);
            NewTaxItem.SelectPrecision(1);
            NewTaxItem.AddNewItem(new DateTime(2001, 1, 1), TaxType.Rate, 1.234567m);
            TaxItemDetailsActions.Save();

            DashboardPage.Load();
            TaxItemsList.Load();
            var transactions = TaxItemsListActions.Transactions();
            transactions.SelectTransactionType(TransactionType.FullRSTax);
            transactions.SelectTaxItem(taxName);
            transactions.SaveTransactions();

            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = EquityHolder.EquityHolderCode,
                VestingTemplate = TestData.VestingTemplateName.Cliff,
            };
            var profile = grant.CreateRsu().ActivateAndOpen();
            var awardNumber = profile.GrantNumber;
            var eventPage = GrantDetailsActions.NewRsEvent();
            var list = eventPage.Process(awardNumber, RsEventTypes.VestWithRelease);
            var transactionDetails = list.OpenTransaction(awardNumber);
            var taxes = transactionDetails.TaxItems;
            var tax = taxes.Single(x => x.Item == taxName);
            Assert.That(tax.Item, Is.EqualTo(taxName));
            Assert.That(tax.AppliesTo, Is.EqualTo(taxAddressApplication.GetDescription()));
            Assert.That(tax.RateAmountAsDecimal, Is.GreaterThan(0));
        }

        [Test]
        [Priority(2)]
        public void CreateTaxItemRSATaxableEvent_TC20139()
        {
            var taxRate = 5.01m;
            var grantDate = DateTime.Today.AddMonths(-1);
            var taxEffectiveDate = new DateTime(2016, 1, 1);
            var vestingTemplate = TestData.VestingTemplateName.Cliff;
            var awardNumber = GetNextName();

            NewTaxItem.Load();
            NewTaxItem.Create(taxName, CODE, EquityHolder.ResidentialAddress.Country, TaxAddressApplication.Residence, RoundingRule.Standard54, 2);
            NewTaxItem.AddNewItem(taxEffectiveDate, TaxType.Rate, taxRate);
            TaxItemDetailsActions.SaveAndExit();

            TaxItemsList.Load();
            var tr = TaxItemsListActions.Transactions();
            tr.SelectTransactionType(TransactionType.FullRSTax).SelectTaxItem(taxName).SaveTransactions();

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = EquityHolder.EquityHolderCode,
                GrantDate = DiabloHelper.Date(grantDate),
                VestingTemplate = vestingTemplate,
            };
            grantManager.CreateRsa();
            var profile = grantManager.ActivateAndOpen();
            profile.EnterGrantNumber(awardNumber);
            GrantDetailsActions.Save();
            var newRsEvent = GrantDetailsActions.NewRsEvent();
            var list = newRsEvent.CompleteEvent(RsEventTypes.VestWithRelease, awardNumber);
            var details = list.OpenTransaction(awardNumber);
            details.FocusTaxItemsSection();
            var allTaxItems = details.TaxItems;
            var taxItems = allTaxItems.Where(t => t.Item == taxName);
            Assert.That(allTaxItems, Is.Not.Empty);
            Assert.That(taxItems, Has.Exactly(1).Items);
            var taxItem = taxItems.Single();
            taxItem.Focus();
            Assert.That(taxItem.RateAmountAsDecimal, Is.EqualTo(taxRate));
        }

        [Test]
        [Priority(2)]
        public void RemoveOneOfMultipleTaxRates_TC24326()
        {
            var page = NewTaxItem.Load().Create(taxName, CODE, COUNTRY, TaxAddressApplication.Work, RoundingRule.Up, 0);
            page.AddNewItem(DateTime.Today.AddYears(-3), TaxType.Rate, 1);
            page.AddNewItem(DateTime.Today.AddYears(-2), TaxType.Rate, 2);
            page.AddNewItem(DateTime.Today.AddYears(-1), TaxType.Rate, 3);
            Assert.That(page.Grid.Count, Is.EqualTo(3));
            page.Grid.DeselectAll();
            page.Grid.SelectRow(2);
            page.DeleteSelectedAndConfirm();
            Assert.That(page.Grid.Count, Is.EqualTo(2));
        }

        [Test]
        [Priority(2)]
        public void ApplyingTaxItemTo83bElection_TC30885()
        {
            var taxRate = 8.32m;
            var awardDate = DateTime.Today.AddMonths(-30);
            var taxEffectiveDate = new DateTime(2010, 1, 1);
            var vestingTemplate = TestData.VestingTemplateName.FourYear25;
            var awardType = AwardType.RSA;
            var transactionType = TransactionType._83bElection;
            var eventType = RsEventTypes.Event83b;
            var awardNumber = GetNextName();

            NewTaxItem.Load();
            NewTaxItem.Create(taxName, CODE, EquityHolder.ResidentialAddress.Country, TaxAddressApplication.Residence, RoundingRule.Standard54, 2);
            NewTaxItem.AddNewItem(taxEffectiveDate, TaxType.Rate, taxRate);
            TaxItemDetailsActions.SaveAndExit();

            TaxItemsList.Reload();
            TaxItemsList.FilterByTaxName(taxName);
            Assert.That(TaxItemsList.Grid.Count, Is.EqualTo(1));

            var taxItemTransactionsPage = TaxItemsListActions.Transactions();
            taxItemTransactionsPage.SelectTransactionType(transactionType).SelectTaxItem(taxName);
            taxItemTransactionsPage.SaveTransactions();

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = EquityHolder.EquityHolderCode,
                GrantDate = DiabloHelper.Date(awardDate),
                VestingTemplate = vestingTemplate,
            };
            grantManager.Create(awardType);
            var profile = grantManager.ActivateAndOpen();
            profile.EnterGrantNumber(awardNumber);
            profile.Select83bElection(true);
            profile.Enter83bFilingDate(awardDate.AddDays(7));
            GrantDetailsActions.Save();

            ProcessRsEventsPage.Load().Process(awardNumber, eventType);

            var transactionPage = EquityTransactionsList.Load().OpenTransaction(awardNumber, transactionType);
            Assert.That(transactionPage.TaxItems.Where(x => x.Item == taxName), Has.Exactly(1).Items, "Bug 34107:Wrong tax items get applied to RSA 83(b) election");
        }

        [Test]
        [Priority(2)]
        public void TaxFor83bElectionShouldBeBasedOnGrantDateFmv_TC44087()
        {
            var taxRate = 12.75m;
            var awardDate = DateTime.Today.AddMonths(-30);
            var vestingDate = awardDate.AddYears(1);
            var marketPrice1 = 20;
            var marketPrice2 = 50;

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(awardDate.AddDays(15), 30, marketPrice1);
            security.AddMarketPrices(vestingDate.AddDays(15), 30, marketPrice2);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var taxItem = TaxItemFactory.CreateTaxItem(TestData.Country.UnitedStates, TestData.State.California, GetNextName());
            taxItem.TaxItemEffectiveDate = DateTime.Today.AddYears(-10);
            taxItem.AddRate(taxItem.TaxItemEffectiveDate.Value, taxRate);
            taxItem.Id = TestTemporaryEntities.CreateTaxItem(taxItem);
            var transactions = ApiClient.GetTaxItemTransactions();
            transactions.Single(x => x.TransactionTypeCode == "83bElection").TaxItems.Add(taxItem);
            ApiClient.SaveTaxItemTransactions(transactions).CheckSuccess();

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.WithAddress(AddressType.Residential, TestData.Country.UnitedStates, TestData.State.California);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSA(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.Opted83bElection = true;
            award.FilingDate83b = awardDate;
            ApiClient.UpdateAward(award);

            var expectedOrdinaryIncome = marketPrice1 * award.SharesGranted;

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.Event83b);

            var transactionsPage = new GrantDetailsTransactions(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.That(transactionsPage.TaxableEventsGrid.GetColumnOfEnums<TaxEventType>(GrantDetailsTransactions.TaxableEventsGridColumn.EventType).Single(), Is.EqualTo(TaxEventType._83b));
            Assert.That(transactionsPage.TaxableEventsGrid.GetColumnOfDecimals(GrantDetailsTransactions.TaxableEventsGridColumn.MarketValue).Single(), Is.EqualTo(marketPrice1));
            Assert.That(transactionsPage.TaxableEventsGrid.GetColumnOfDecimals(GrantDetailsTransactions.TaxableEventsGridColumn.TaxableGain).Single(), Is.EqualTo(expectedOrdinaryIncome));

            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType._83bElection);
            Assert.That(transactionPage.FmvOnEventDateAsDecimal, Is.EqualTo(marketPrice1));
            Assert.That(transactionPage.OrdinaryIncomeAsDecimal, Is.EqualTo(expectedOrdinaryIncome));
            Assert.That(transactionPage.TaxItems.Select(x => x.Item), Does.Contain(taxItem.Name));
            Assert.That(transactionPage.TaxItems.Single(x => x.Item == taxItem.Name).CostAsDecimal, Is.EqualTo(expectedOrdinaryIncome * taxRate / 100m).Within(1));
        }

        [Test]
        [Priority(2)]
        public void MultipleTaxesFor83bElection_TC44087()
        {
            var taxRates = new[] { 12.75m, 3m, 15.1m, 8.22m };
            var awardDate = DateTime.Today.AddMonths(-30);
            var vestingDate = awardDate.AddYears(1);
            var marketPrice1 = 35;
            var marketPrice2 = 10;

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(awardDate.AddDays(15), 30, marketPrice1);
            security.AddMarketPrices(vestingDate.AddDays(15), 30, marketPrice2);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var taxItems = new List<TaxItem>();
            foreach (var taxRate in taxRates)
            {
                var taxItem = TaxItemFactory.CreateTaxItem(TestData.Country.UnitedStates, TestData.State.Alabama, GetNextName());
                taxItem.TaxItemEffectiveDate = DateTime.Today.AddYears(-10);
                taxItem.AddRate(taxItem.TaxItemEffectiveDate.Value, taxRate);
                taxItem.Id = TestTemporaryEntities.CreateTaxItem(taxItem);
                taxItems.Add(taxItem);
            }

            var transactions = ApiClient.GetTaxItemTransactions();
            transactions.Single(x => x.TransactionTypeCode == "83bElection").TaxItems.AddRange(taxItems);
            ApiClient.SaveTaxItemTransactions(transactions).CheckSuccess();

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.WithAddress(AddressType.Residential, TestData.Country.UnitedStates, TestData.State.Alabama);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSA(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.Opted83bElection = true;
            award.FilingDate83b = awardDate;
            ApiClient.UpdateAward(award);

            var expectedOrdinaryIncome = marketPrice1 * award.SharesGranted;

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.Event83b);

            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType._83bElection);
            Assert.That(transactionPage.FmvOnEventDateAsDecimal, Is.EqualTo(marketPrice1));
            Assert.That(transactionPage.OrdinaryIncomeAsDecimal, Is.EqualTo(expectedOrdinaryIncome));
            Assert.That(transactionPage.TaxItems.Select(x => x.Item), Is.SupersetOf(taxItems.Select(x => x.Name)));
            foreach (var taxItem in taxItems)
            {
                Assert.That(transactionPage.TaxItems.Single(x => x.Item == taxItem.Name).CostAsDecimal,
                    Is.EqualTo(expectedOrdinaryIncome * taxItem.TaxItemRates.Single().Rate / 100m).Within(1));
            }

            transactionPage.ReloadTaxItems();
            Assert.That(transactionPage.TaxItems.Select(x => x.Item), Is.SupersetOf(taxItems.Select(x => x.Name)));
        }

        [Test]
        [Priority(2)]
        public void TaxItemDetailsOnListPage_TC21841()
        {
            var state = TestData.State.Utah;
            var district = "Salt Lake";
            var city = GetNextName();
            var addressApplication = TaxAddressApplication.Residence;
            var date = new DateTime(2001, 1, 1);
            var rate = 5;
            int withholdingLimit = StaticRandom.GetInt(1000, 10000);

            TaxItemsList.Load();
            var taxItemPage = TaxItemsListActions.CreateNew();
            taxItemPage.EnterTaxItemName(taxName);
            taxItemPage.EnterTaxCode(CODE);
            taxItemPage.SelectCountry(COUNTRY);
            taxItemPage.SelectStateProvince(state);
            taxItemPage.SelectDistrictRegion(district);
            taxItemPage.EnterCity(city);
            taxItemPage.Apply(addressApplication);
            taxItemPage.Rounding(RoundingRule.Standard54);
            taxItemPage.SelectPrecision(2);
            taxItemPage.AddNewItem(date, TaxType.Rate, rate, withholdingLimit);
            var listPage = TaxItemDetailsActions.SaveAndExit();

            listPage.FilterByTaxName(taxName);
            Assert.That(listPage.Grid.Count, Is.EqualTo(1));
            var taxItemRow = listPage.Grid.GetRow(0);
            Assert.That(taxItemRow[TaxItemsList.Column.TaxItemName], Is.EqualTo(taxName));
            Assert.That(taxItemRow[TaxItemsList.Column.TaxItemCode], Is.EqualTo(CODE));
            Assert.That(taxItemRow[TaxItemsList.Column.Country], Is.EqualTo(COUNTRY));
            Assert.That(taxItemRow[TaxItemsList.Column.State], Is.EqualTo(state));
            Assert.That(taxItemRow[TaxItemsList.Column.District], Is.EqualTo(district));
            Assert.That(taxItemRow[TaxItemsList.Column.City], Is.EqualTo(city));
            Assert.That(taxItemRow[TaxItemsList.Column.ApplyTo], Is.EqualTo(addressApplication.GetDescription()));
            Assert.That(DiabloHelper.ParseDate(taxItemRow[TaxItemsList.Column.EffectiveDate]), Is.EqualTo(date));
            Assert.That(taxItemRow[TaxItemsList.Column.RateAmount], Is.EqualTo(rate + "%"));
            Assume.That(taxItemRow[TaxItemsList.Column.WithholdingLimit], Is.Not.Empty,
                "Bug 26933:UX - IS3958 Withholding limit not displaying on \"Tax Items\" Screen");
            Assert.That(decimal.Parse(taxItemRow[TaxItemsList.Column.WithholdingLimit], NumberStyles.AllowCurrencySymbol | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands), Is.EqualTo(withholdingLimit));
        }

        [Test]
        [Priority(2)]
        public void TaxItemWithholdingLimitOnListPage_TC35530()
        {
            var taxName = GetNextName();
            var taxCode = "XI";
            var state = TestData.State.Utah;
            var addressApplication = TaxAddressApplication.Residence;
            var date1 = new DateTime(2001, 1, 1);
            var date2 = new DateTime(2020, 1, 1);
            var rate1 = 5;
            var rate2 = 9;
            int withholdingLimit1 = StaticRandom.GetInt(1000, 10000);
            int withholdingLimit2 = StaticRandom.GetInt(1000, 10000);

            TaxItemsList.Load();
            var taxItemPage = TaxItemsListActions.CreateNew();
            taxItemPage.EnterTaxItemName(taxName);
            taxItemPage.EnterTaxCode(taxCode);
            taxItemPage.SelectCountry(COUNTRY);
            taxItemPage.SelectStateProvince(state);
            taxItemPage.Apply(addressApplication);
            taxItemPage.Rounding(RoundingRule.Standard54);
            taxItemPage.SelectPrecision(2);
            taxItemPage.AddNewItem(date1, TaxType.Rate, rate1, withholdingLimit1);
            taxItemPage.AddNewItem(date2, TaxType.Rate, rate2, withholdingLimit2);
            var listPage = TaxItemDetailsActions.SaveAndExit();

            TestTemporaryEntities.QueueDisposal(c => c.DeleteTaxItem(taxName, taxCode));

            listPage.FilterByTaxName(taxName);
            Assert.That(listPage.Grid.Count, Is.EqualTo(1));
            var taxItemRow = listPage.Grid.GetRow(0);
            Assert.That(taxItemRow[TaxItemsList.Column.TaxItemName], Is.EqualTo(taxName));
            Assert.That(taxItemRow[TaxItemsList.Column.TaxItemCode], Is.EqualTo(taxCode));
            Assert.That(taxItemRow[TaxItemsList.Column.Country], Is.EqualTo(COUNTRY));
            Assert.That(taxItemRow[TaxItemsList.Column.State], Is.EqualTo(state));
            Assert.That(taxItemRow[TaxItemsList.Column.ApplyTo], Is.EqualTo(addressApplication.GetDescription()));
            Assert.That(DiabloHelper.ParseDate(taxItemRow[TaxItemsList.Column.EffectiveDate]), Is.EqualTo(date2));
            Assert.That(taxItemRow[TaxItemsList.Column.RateAmount], Is.EqualTo(rate2 + "%"));
            Assume.That(taxItemRow[TaxItemsList.Column.WithholdingLimit], Is.Not.Empty,
                "Bug 26933:UX - IS3958 Withholding limit not displaying on \"Tax Items\" Screen");
            Assert.That(decimal.Parse(taxItemRow[TaxItemsList.Column.WithholdingLimit], NumberStyles.AllowCurrencySymbol | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands), Is.EqualTo(withholdingLimit2));
        }

        [Test]
        [Priority(2)]
        public void CountriesAndStatesOnTaxItemPage_TC24298()
        {
            var states = new[] { "Alabama", "Alaska", "Arizona", "Arkansas", "California", "Colorado", "Connecticut", "Delaware", "District of Columbia", "Florida", "Georgia", "Hawaii", "Idaho", "Illinois", "Indiana", "Iowa", "Kansas", "Kentucky", "Louisiana", "Maine", "Maryland", "Massachusetts", "Michigan", "Minnesota", "Mississippi", "Missouri", "Montana", "Nebraska", "Nevada", "New Hampshire", "New Jersey", "New Mexico", "New York", "North Carolina", "North Dakota", "Ohio", "Oklahoma", "Oregon", "Pennsylvania", "Puerto Rico", "Rhode Island", "South Carolina", "South Dakota", "Tennessee", "Texas", "Utah", "Vermont", "Virginia", "Washington", "West Virginia", "Wisconsin", "Wyoming" };

            TaxItemsList.Load();
            var taxItemPage = TaxItemsListActions.CreateNew();
            Assert.That(taxItemPage.Countries, Does.Contain(TestData.Country.UnitedStates));
            Assert.That(taxItemPage.Countries, Does.Contain(TestData.Country.Germany));

            taxItemPage.SelectCountry(COUNTRY);
            Assert.That(taxItemPage.StatesOrProvinces, Is.SupersetOf(states));
        }
    }
}
