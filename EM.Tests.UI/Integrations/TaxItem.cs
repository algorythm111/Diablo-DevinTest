using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.NewOptionExercisePage;

namespace EM.Tests.UI.Integrations
{
    public class TaxItem : BaseDiabloTest
    {
        [Test]
        [Priority(1)]
        [Category(TestCategory.Unstable)] // incomplete
        public void TaxItemAnnualSuppCommpensation_TC20184()
        {
            var country = TestData.Country.UnitedStates;
            var state = TestData.State.Colorado;
            var taxRateAsOf = new DateTime(2000, 1, 1);
            var rate = 5m;
            var salaryLimmit = 10000m;
            var addressType = AddressType.Residential;
            var year = DateTime.Today.Year;
            var YTDAmount = 250;
            var awardDate = new DateTime(2015, 1, 8);
            var vestDate = new DateTime(2016, 1, 8);
            var vestId = TestData.VestingTemplateId.OneYear;
            var sharesGranted = 500;
            var price = 60;

            // Create TaxItem
            var taxItem = TaxItemFactory.CreateTaxItem(country, state).AddRate(taxRateAsOf, rate, salaryLimmit);
            taxItem.Name = GetNextName();
            taxItem.RoundingRule = BusinessLogic.Plans.Enums.RoundingRule.Standard54;
            taxItem.Id = TestTemporaryEntities.CreateTaxItem(taxItem);

            // Add TaxItem to transactions
            var transactions = ApiClient.GetTaxItemTransactions();
            transactions.ForEach(t => t.TaxItems.Add(taxItem));
            ApiClient.SaveTaxItemTransactions(transactions).CheckSuccess();

            var security = SecurityFactory.CreateSecurity(CompanyId).AddMarketPrices(vestDate, 0, price);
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
            equityHolder.TaxWithholdings.Add(new TaxWithholding() { TaxItem = taxItem, TaxYear = year, YTDAmount = YTDAmount });
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = (RestrictedAward)AwardFactory.CreateAward(AwardType.RSU, equityHolder.Id, plan.Id, vestId, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award.MarketPriceAtAward = 1;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var list = ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);
            var details = list.OpenTransaction(award.AwardNumber);

            var tax = details.TaxItems.Single(x => x.Item == taxItem.Name);
            Assert.That(tax.RateAmountAsDecimal, Is.EqualTo(250));
        }

        [Test]
        [Category(TestCategory.Unstable)]
        public void TaxShouldNotWithheldWhenCompensastionIncomeExceedsLimit_TC28779()
        {
            string address = "1 Mulholland Dr.";
            string country = TestData.Country.UnitedStates;
            string state = TestData.State.Colorado;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var taxItem = TaxItemFactory.CreateTaxItem(country, state);
            taxItem.Id = TestTemporaryEntities.CreateTaxItem(taxItem);

            //add tax item to transactions
            var transactions = ApiClient.GetTaxItemTransactions();
            transactions.ForEach(t => t.TaxItems.Add(taxItem));
            ApiClient.SaveTaxItemTransactions(transactions).CheckSuccess();

            var award = AwardFactory.CreateNQSO(equityHolder.Id, awardDate: new DateTime(2017, 1, 1));
            award = TestTemporaryEntities.CreateAndGetAward(award);

            var participantDetailsCompensation = new ParticipantDetailsCompensation(Driver, output, equityHolder.Id.ToString(), SecuredPage);
            var taxItemDetail = new TaxItemDetail(Driver, output, taxItem.Id, SecuredPage);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, output, award.AwardType, award.Id, SecuredPage);


            taxItemDetail.Load().AddNewItem(new DateTime(2000, 1, 1), TaxItemDetail.TaxType.Rate, 6.2324569m, 127500);
            TaxItemDetailsActions.Save();

            participantDetailsCompensation.Load().Set(2017, 130000, 130000);
            var contaxt = ParticipantDetailsTabBar.OpenContact();
            contaxt.EnterWorkAddress1(address).SelectWorkState(state).SelectWorkCountry(country).EnterWorkAddressAsOf("1/1/2001");
            contaxt.EnterHomeAddress1(address).SelectHomeState(state).SelectHomeCountry(country).EnterResidentialAddressAsOf("1/1/2001");
            ParticipantDetailsActions.Save();

            grantDetailsProfile.Load();
            var ex = GrantDetailsActions.NewOptionExercise();
            ex.EnterExerciseDate("10/31/2017");
            ex.EnterSharesToExercise("100");
            ex.SelectExcersiceMode(ExerciseMode.Transacted);
            ex.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            ex.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            ex.EnterFmvForExerciseDate(1000);
            ex.SaveExercise();

            var id = ApiClient.GetExercisesForOption(award.Id).Single().Id;
            var tr = new TransactionDetails(Driver, output, SecuredPage, id.ToString(), TransactionDetails.TransactionDetailsType.Detail).Load();
            Assert.That(tr.TaxItems.Select(x => x.Item), Does.Not.Contain(taxItem.Name));
        }
    }
}
