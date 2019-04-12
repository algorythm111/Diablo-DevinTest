using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.TransactionDetails;
using static EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems.TaxItemDetail;

namespace EM.Tests.UI.Settings.Utilities
{
    public class TaxItemTests : BaseDiabloTest
    {
        [Priority(1)]
        [TestCase(20184, AwardType.RSU, 250)]
        [TestCase(20185, AwardType.RSA, 250)]
        [TestCase(20186, AwardType.ISO, 250)]
        [TestCase(20187, AwardType.NQSO, 250)]
        [TestCase(20188, AwardType.RSU, 0)]
        [TestCase(20189, AwardType.RSA, 0)]
        [TestCase(20190, AwardType.ISO, 0)]
        [TestCase(20191, AwardType.NQSO, 0)]
        public void TaxItemAnnualSuppCommpensation(int TC, AwardType awardType, decimal YTDAmount)
        {
            var country = TestData.Country.UnitedStates;
            var state = TestData.State.Colorado;
            var taxRateAsOf = new DateTime(2000, 1, 1);
            var rate = 5m;
            var salaryLimmit = 10000m;
            var addressType = AddressType.Residential;
            var awardDate = new DateTime(2015, 1, 8);
            var vestDate = new DateTime(2016, 1, 8);
            var year = vestDate.Year;
            var vestId = TestData.VestingTemplateId.OneYear;
            var sharesGranted = 500;
            var price = 60;

            // Create TaxItem
            var taxItem = TaxItemFactory.CreateTaxItem(country, state, GetNextName()).AddRate(taxRateAsOf, rate, salaryLimmit);
            taxItem.RoundingRule = BusinessLogic.Plans.Enums.RoundingRule.Standard54;
            taxItem.Id = TestTemporaryEntities.CreateTaxItem(taxItem);

            // Add TaxItem to transactions
            var transactions = ApiClient.GetTaxItemTransactions();
            transactions.ForEach(t => t.TaxItems.Add(taxItem));
            ApiClient.SaveTaxItemTransactions(transactions).CheckSuccess();

            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock).AddMarketPrices(vestDate, 0, price);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = GetNextName();
            foreach (var d in plan.FairMarketValueDefinitions)
            {
                d.PriceDay = BusinessLogic.Plans.Enums.PriceDay.TransactionDay;
            }
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId).WithAddress(addressType, country, state);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            ApiClient.SetTaxWithholdingHistory(equityHolder.Id, new TaxWithholding() { TaxItem = taxItem, TaxYear = year, YTDAmount = YTDAmount });

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestId, null, awardDate);
            award.AwardNumber = GetNextName();
            if (award is RestrictedAward)
            {
                ((RestrictedAward)award).SharesGranted = sharesGranted;
                ((RestrictedAward)award).MarketPriceAtAward = 1;
            }
            else if (award is StockOption)
            {
                ((StockOption)award).SharesGranted = sharesGranted;
                ((StockOption)award).GrantPrice = 1;
            }
            if (award is ISO)
            {
                ((ISO)award).TaxAsNQSO = true;
            }

            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (award is RestrictedAward)
            {
                ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);
            }
            else if (award is StockOption)
            {
                NewOptionExercisePage.Load();
                NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
                NewOptionExercisePage.SelectGrant(award.AwardNumber);
                NewOptionExercisePage.SaveExercise(vestDate, sharesGranted, ExerciseStatus.Transacted, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);
            }

            var details = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            var taxRecord = details.TaxItems.Single(x => x.Item == taxItem.Name);
            var maxTaxAmount = 0.01m * rate * salaryLimmit - YTDAmount;
            var expectedTaxAmount = Math.Min(maxTaxAmount, 0.01m * rate * details.OrdinaryIncomeAsDecimal);
            Assert.That(taxRecord.RateAmountAsDecimal, Is.EqualTo(expectedTaxAmount));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void TaxShouldNotBeWithheldWhenYtdWithholdingExceedsLimit_TC28779(bool exceeds)
        {
            string address = "1 Mulholland Dr.";
            string country = TestData.Country.UnitedStates;
            string state = TestData.State.Colorado;
            var taxRate = 6.2324569m;
            var taxWithholdingLimit = 127500;
            var ytdTaxWithholding = Math.Floor(taxWithholdingLimit * taxRate / 100m) + (exceeds ? 1 : -1);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a tax item that applies to all transaction types
            var taxItem = TaxItemFactory.CreateTaxItem(country, state, GetNextName());
            taxItem.Id = TestTemporaryEntities.CreateTaxItem(taxItem);
            var transactions = ApiClient.GetTaxItemTransactions();
            transactions.ForEach(t => t.TaxItems.Add(taxItem));
            ApiClient.SaveTaxItemTransactions(transactions).CheckSuccess();

            // Create an option grant
            var award = AwardFactory.CreateNQSO(equityHolder.Id, awardDate: new DateTime(2017, 1, 1));
            award.AwardNumber = GetNextName();
            award.GrantPrice = 10;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the tax item profile and set the tax withholding limit
            var taxItemDetail = new TaxItemDetail(Driver, taxItem.Id, SecuredPage);
            taxItemDetail.Load().AddNewItem(new DateTime(2000, 1, 1), TaxItemDetail.TaxType.Rate, taxRate, taxWithholdingLimit);
            TaxItemDetailsActions.Save();

            // Open the participant details and set the YTD withholding amount
            var participantDetailsTax = new ParticipantDetailsTax(Driver, equityHolder.Id.ToString(), SecuredPage);
            participantDetailsTax.Load().Add(2017, taxItem.Name, ytdTaxWithholding);
            var contaxt = ParticipantDetailsTabBar.OpenContact();
            contaxt.EnterWorkAddress1(address).SelectWorkState(state).SelectWorkCountry(country).EnterWorkAddressAsOf("1/1/2001");
            contaxt.EnterHomeAddress1(address).SelectHomeState(state).SelectHomeCountry(country).EnterResidentialAddressAsOf("1/1/2001");
            ParticipantDetailsActions.Save();

            // Complete an exercise
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate("10/31/2017");
            NewOptionExercisePage.EnterSharesToExercise(100);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);
            NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            NewOptionExercisePage.EnterFmvForExerciseDate(50);
            var transactionDetails = NewOptionExercisePage.SaveExercise();

            // The tax item should appear in the transaction details if and only if the YTD withholding amount doesn't exceed the limit
            if (exceeds)
                Assert.That(transactionDetails.TaxItems.Select(x => x.Item), Does.Not.Contain(taxItem.Name));
            else
                Assert.That(transactionDetails.TaxItems.Select(x => x.Item), Does.Contain(taxItem.Name));
        }

        [Priority(2)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.RSU)]
        public void TaxItemIdPopulatesWhenManualTaxItemAddedThroughExerciseOrRelease_TC32477(AwardType awardType)
        {
            var country = TestData.Country.UnitedStates;
            var state = TestData.State.NorthDakota;
            var awardDate = DateTime.Today.AddYears(-2);

            var taxItem = TaxItemFactory.CreateTaxItem(country, state, GetNextName());
            taxItem.Id = TestTemporaryEntities.CreateTaxItem(taxItem);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.WithAddress(AddressType.Residential, country, state);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            int id = 0;
            TransactionDetailsType detailsType = 0;
            if (award is StockOption)
            {
                var exercise = TransactionFactory.CreateExerciseSubmission((StockOption)award);
                id = TestTemporaryEntities.CreateExercise(exercise);
                detailsType = TransactionDetailsType.Detail;
            }
            else if (award is RestrictedAward)
            {
                ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithRelease, award.Id, award.AwardNumber, award.VestingStopDate.Value.AddDays(1)).CheckSuccess();
                var filter = new Dictionary<string, List<string>>()
                {
                    { "grantNumber", new [] { award.AwardNumber.ToString() }.ToList() }
                };
                id = ApiClient.GetExercisesAndEvents(filter).Single().Id;
                detailsType = TransactionDetailsType.RSEvent;
            }

            var transactionDetails = new TransactionDetails(Driver, SecuredPage, id, detailsType);
            transactionDetails.Load();
            transactionDetails.AddTaxItem(taxItem.Name, TaxItemType.Rate, 10);

            var transactionTaxList = Db.Database.EMS_TRANSACTION_TAX_LISTS.Single(x => x.TRANSACTIONID == id && x.TAXITEMNAME == taxItem.Name);
            Assert.That(transactionTaxList.TAXITEMID, Is.Null);
        }

        [TestCase(36609, false)]
        [TestCase(36610, true)]
        public void AnnualCompensationLimits(int tc, bool ficaMedicare)
        {
            var awardDate = new DateTime(2017, 2, 19);
            var taxItemDate = new DateTime(2010, 1, 1);
            var taxName = GetNextName();
            var nonSupplementalCompensation = 100000;

            // Create a security with the price on the exercise date
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(awardDate.AddDays(15), 30, 100);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.WithAddress(AddressType.Residential, TestData.Country.UnitedStates, TestData.State.Colorado);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a tax item with compensation limits $50000-$80000
            NewTaxItem.Load();
            NewTaxItem.EnterTaxItemName(taxName);
            NewTaxItem.EnterTaxCode("TI");
            NewTaxItem.SelectCountry(TestData.Country.UnitedStates);
            NewTaxItem.SelectStateProvince(TestData.State.Colorado);
            NewTaxItem.Apply(TaxAddressApplication.Residence);
            NewTaxItem.Rounding(RoundingRule.Standard54);
            NewTaxItem.SelectPrecision(2);
            NewTaxItem.FicaMedicare.SetSelect(ficaMedicare);
            if (ficaMedicare)
            {
                NewTaxItem.EnterMinAnnualSupplementalCompensation(nonSupplementalCompensation + 50000);
                NewTaxItem.EnterMaxAnnualSupplementalCompensation(nonSupplementalCompensation + 80000);
            }
            else
            {
                NewTaxItem.EnterMinAnnualSupplementalCompensation(50000);
                NewTaxItem.EnterMaxAnnualSupplementalCompensation(80000);
            }
            NewTaxItem.AddNewItem(taxItemDate, TaxType.Rate, 5);
            NewTaxItem.Actions.Save();

            var taxItemId = ApiClient.GetTaxItems().Single(ti => ti.Name == taxName).Id;
            TestTemporaryEntities.QueueDisposal(c => c.DeleteTaxItem(taxItemId));

            // Make the tax item apply to all transactions
            var taxItem = ApiClient.GetTaxItem(taxItemId);
            var transactions = ApiClient.GetTaxItemTransactions();
            transactions.ForEach(t => t.TaxItems.Add(taxItem));
            ApiClient.SaveTaxItemTransactions(transactions);

            // Start with $0 of supplemental income and $100000 of total income
            var participantCompensationPage = new ParticipantDetailsCompensation(Driver, equityHolder.Id.ToString(), SecuredPage).Load();
            participantCompensationPage.Set(awardDate.Year, nonSupplementalCompensation, 0);
            participantCompensationPage.Actions.Save();

            // Give the participant 400 shares (which amounts to $40000 of taxable income)
            var award1 = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, awardDate);
            award1.AwardNumber = GetNextName();
            award1.SharesGranted = 400;
            award1 = TestTemporaryEntities.CreateAndGetAward(award1, true);
            var transactionList = ProcessRsEventsPage.Load().Process(award1.AwardNumber, RsEventTypes.VestWithRelease);

            // Expected: The tax is not in the list because the compensation is still below $50000
            var transactionPage = transactionList.OpenTransaction(award1.AwardNumber, TransactionType.FullRSTax);
            Assert.That(transactionPage.TaxItems.Where(ti => ti.Item == taxName), Is.Empty);

            // Expected: YTD Supplemental Amount = $40000, YTD Amount = $140000
            participantCompensationPage.Load();
            Assert.That(participantCompensationPage.Items.Single().YtdSupplementalAmountAsDecimal, Is.EqualTo(40000));
            Assert.That(participantCompensationPage.Items.Single().YtdAmountAsDecimal, Is.EqualTo(140000));

            // Give the participant 300 more shares ($30000 of income, $70000 in total)
            var award2 = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, awardDate);
            award2.AwardNumber = GetNextName();
            award2.SharesGranted = 300;
            award2 = TestTemporaryEntities.CreateAndGetAward(award2, true);
            transactionList = ProcessRsEventsPage.Load().Process(award2.AwardNumber, RsEventTypes.VestWithRelease);

            // Expected: The tax is in the list, and Cost = $1000 (5% of $70000–$50000). 
            // The income between $40000 and $50000 falls outside the limits, so it’s not taxed.
            transactionPage = transactionList.OpenTransaction(award2.AwardNumber, TransactionType.FullRSTax);
            Assert.That(transactionPage.TaxItems.Where(ti => ti.Item == taxName), Has.One.Items);
            Assert.That(transactionPage.TaxItems.Single(ti => ti.Item == taxName).CostAsDecimal, Is.EqualTo(1000));

            // Expected: YTD Supplemental Amount = $70000, YTD Amount = $170000
            participantCompensationPage.Load();
            Assert.That(participantCompensationPage.Items.Single().YtdSupplementalAmountAsDecimal, Is.EqualTo(70000));
            Assert.That(participantCompensationPage.Items.Single().YtdAmountAsDecimal, Is.EqualTo(170000));

            // Give the participant 200 more shares ($20000 of income, $90000 in total)
            var award3 = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, awardDate);
            award3.AwardNumber = GetNextName();
            award3.SharesGranted = 200;
            award3 = TestTemporaryEntities.CreateAndGetAward(award3, true);
            transactionList = ProcessRsEventsPage.Load().Process(award3.AwardNumber, RsEventTypes.VestWithRelease);

            // Expected: The tax is in the list, and Cost = $500 (5% of $80000–$70000).
            // The income between $80000 and $90000 falls outside the limits, so it’s not taxed.
            transactionPage = transactionList.OpenTransaction(award3.AwardNumber, TransactionType.FullRSTax);
            Assert.That(transactionPage.TaxItems.Where(ti => ti.Item == taxName), Has.One.Items);
            Assert.That(transactionPage.TaxItems.Single(ti => ti.Item == taxName).CostAsDecimal, Is.EqualTo(500));

            // Expected: YTD Supplemental Amount = $90000, YTD Amount = $190000
            participantCompensationPage.Load();
            Assert.That(participantCompensationPage.Items.Single().YtdSupplementalAmountAsDecimal, Is.EqualTo(90000));
            Assert.That(participantCompensationPage.Items.Single().YtdAmountAsDecimal, Is.EqualTo(190000));

            // Give the participant 100 more shares ($10000 of income, $100000 in total)
            var award4 = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, awardDate);
            award4.AwardNumber = GetNextName();
            award4.SharesGranted = 100;
            award4 = TestTemporaryEntities.CreateAndGetAward(award4, true);
            transactionList = ProcessRsEventsPage.Load().Process(award4.AwardNumber, RsEventTypes.VestWithRelease);

            // Expected: The tax is not in the list because the compensation is above the higher limit
            transactionPage = transactionList.OpenTransaction(award4.AwardNumber, TransactionType.FullRSTax);
            Assert.That(transactionPage.TaxItems.Where(ti => ti.Item == taxName), Is.Empty);

            // Expected: YTD Supplemental Amount = $100000, YTD Amount = $200000
            participantCompensationPage.Load();
            Assert.That(participantCompensationPage.Items.Single().YtdSupplementalAmountAsDecimal, Is.EqualTo(100000));
            Assert.That(participantCompensationPage.Items.Single().YtdAmountAsDecimal, Is.EqualTo(200000));
        }

        [Test]
        [Priority(2)]
        public void AnnualCompensationLimitsAppliedToManuallyEnteredCompensation_TC37260()
        {
            var year = 2018;
            var awardDate = new DateTime(2017, 8, 1);
            var taxItemDate = new DateTime(2010, 1, 1);
            var initialCompensation = 1000;
            var newCompensation = 15000;
            var grantPrice = 5;
            var fmv = 55;
            var sharesToExercise1 = 15;
            var sharesToExercise2 = 10;
            var taxName = GetNextName();

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.WithAddress(AddressType.Residential, TestData.Country.UnitedStates, TestData.State.Colorado);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a tax item with compensation limits $10000-$50000
            NewTaxItem.Reload();
            NewTaxItem.EnterTaxItemName(taxName);
            NewTaxItem.EnterTaxCode("TI");
            NewTaxItem.SelectCountry(TestData.Country.UnitedStates);
            NewTaxItem.SelectStateProvince(TestData.State.Colorado);
            NewTaxItem.Apply(TaxAddressApplication.Residence);
            NewTaxItem.Rounding(RoundingRule.Standard54);
            NewTaxItem.SelectPrecision(2);
            NewTaxItem.EnterMinAnnualSupplementalCompensation(10000);
            NewTaxItem.EnterMaxAnnualSupplementalCompensation(50000);
            NewTaxItem.AddNewItem(taxItemDate, TaxType.Rate, 1);
            NewTaxItem.Actions.Save();

            var taxItemId = ApiClient.GetTaxItems().Single(ti => ti.Name == taxName).Id;
            TestTemporaryEntities.QueueDisposal(c => c.DeleteTaxItem(taxItemId));

            // Make the tax item apply to all transactions
            var taxItem = ApiClient.GetTaxItem(taxItemId);
            var transactions = ApiClient.GetTaxItemTransactions();
            transactions.ForEach(t => t.TaxItems.Add(taxItem));
            ApiClient.SaveTaxItemTransactions(transactions);

            // Start with $1000 of income
            var participantCompensationPage = new ParticipantDetailsCompensation(Driver, equityHolder.Id.ToString(), SecuredPage).Load();
            participantCompensationPage.Set(year, initialCompensation, initialCompensation);
            participantCompensationPage.Actions.Save();

            // Create a grant
            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 100;
            award.GrantPrice = grantPrice;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Exercise 15 shares 
            var transactionPage = NewOptionExercisePage.Load().Process(equityHolder.EquityHolderCode, award.AwardNumber, new DateTime(year, 11, 1), sharesToExercise1, fmvForExerciseDate: fmv);

            // Expected: The tax is not in the list because the compensation is still below $10000
            Assert.That(transactionPage.TaxItems.Where(ti => ti.Item == taxName), Is.Empty);

            // Expected YTD Amount: $1750
            participantCompensationPage.Load();
            Assert.That(participantCompensationPage.Items.Single(c => c.TaxYearAsInt == year).YtdSupplementalAmountAsDecimal, Is.EqualTo(initialCompensation + sharesToExercise1 * (fmv - grantPrice)));
            Assert.That(participantCompensationPage.Items.Single(c => c.TaxYearAsInt == year).YtdAmountAsDecimal, Is.EqualTo(initialCompensation + sharesToExercise1 * (fmv - grantPrice)));

            // Change the YTD Amount to $15000
            participantCompensationPage.Items.Single(c => c.TaxYearAsInt == year).EnterYtdAmount(newCompensation);
            participantCompensationPage.Items.Single(c => c.TaxYearAsInt == year).EnterYtdSupplementalAmount(newCompensation);
            participantCompensationPage.Actions.Save();

            // Exercise 10 more shares 
            transactionPage = NewOptionExercisePage.Load().Process(equityHolder.EquityHolderCode, award.AwardNumber, new DateTime(year, 12, 1), sharesToExercise2, fmvForExerciseDate: fmv);

            // Expected: Now the tax is in the list because the compensation is between $10000 and $50000
            Assert.That(transactionPage.TaxItems.Where(ti => ti.Item == taxName), Has.One.Items);

            // Expected YTD Amount: $15500
            participantCompensationPage.Load();
            Assert.That(participantCompensationPage.Items.Single(c => c.TaxYearAsInt == year).YtdSupplementalAmountAsDecimal, Is.EqualTo(newCompensation + sharesToExercise2 * (fmv - grantPrice)));
            Assert.That(participantCompensationPage.Items.Single(c => c.TaxYearAsInt == year).YtdAmountAsDecimal, Is.EqualTo(newCompensation + sharesToExercise2 * (fmv - grantPrice)));
        }

        [Test]
        [Priority(2)]
        public void TaxItemListMargins_TC24300()
        {
            TaxItemsList.Reload();

            var gridElement = Driver.FindElement(By.CssSelector("list-page [ui-grid]"));
            Assert.That(gridElement.Location.X, Is.LessThan(100));
            Assert.That(Driver.Manage().Window.Size.Width - gridElement.Size.Width - gridElement.Location.X, Is.LessThan(100));
        }
    }
}