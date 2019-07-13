using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.TransactionDetails;
using static EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems.TaxItemDetail;

namespace EM.Tests.UI.Integrations
{
    /// <summary>
    /// Requires valid company settings somewhere under:
    /// Settings / Company / General Settings / TAX ID
    /// </summary>
    public class TaxItems : BaseDiabloTest
    {
        const int PRECISION = 2;
        const string COUNTRY = TestData.Country.UnitedStates;
        const string STATE = TestData.State.Alabama;
        const string AS_OF = "01/01/2001";

        Security security;
        StockIncentivePlan plan;
        PerformanceCycleParameter cycle;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(DateTime.Today.AddYears(-4), 7, 150);
            security.AddMarketPrices(DateTime.Today, 7, 150);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            cycle = PlanFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(cycle);
        }

        [Priority(1)]
        [TestCase(20140, AwardType.RSU, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20141, AwardType.RSA, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20142, AwardType.ISO, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20143, AwardType.NQSO, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20144, AwardType.RSU, TaxAddressApplication.Work, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20145, AwardType.RSA, TaxAddressApplication.Work, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20146, AwardType.ISO, TaxAddressApplication.Work, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20147, AwardType.NQSO, TaxAddressApplication.Work, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20148, AwardType.RSU, TaxAddressApplication.Home, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20149, AwardType.RSA, TaxAddressApplication.Home, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20150, AwardType.ISO, TaxAddressApplication.Home, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20151, AwardType.NQSO, TaxAddressApplication.Home, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20152, AwardType.RSU, TaxAddressApplication.Host, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20153, AwardType.RSA, TaxAddressApplication.Host, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20154, AwardType.ISO, TaxAddressApplication.Host, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20155, AwardType.NQSO, TaxAddressApplication.Host, TaxType.Rate, 5, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20156, AwardType.RSU, TaxAddressApplication.Residence, TaxType.Rate, 5.55, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20157, AwardType.RSA, TaxAddressApplication.Residence, TaxType.Rate, 6.66, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20158, AwardType.ISO, TaxAddressApplication.Residence, TaxType.Rate, 7.77, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20159, AwardType.NQSO, TaxAddressApplication.Residence, TaxType.Rate, 8.88, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20160, AwardType.RSU, TaxAddressApplication.Residence, TaxType.Amount, 555, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20161, AwardType.RSA, TaxAddressApplication.Residence, TaxType.Amount, 111, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20162, AwardType.ISO, TaxAddressApplication.Residence, TaxType.Amount, 777, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20163, AwardType.NQSO, TaxAddressApplication.Residence, TaxType.Amount, 333, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20164, AwardType.RSU, TaxAddressApplication.Residence, TaxType.Rate, 12.3456789, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20165, AwardType.RSA, TaxAddressApplication.Residence, TaxType.Rate, 12.3456789, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20166, AwardType.ISO, TaxAddressApplication.Residence, TaxType.Rate, 12.3456789, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20167, AwardType.NQSO, TaxAddressApplication.Residence, TaxType.Rate, 12.3456789, RoundingRule.Down, 1000000, -1, -1)]
        [TestCase(20168, AwardType.RSU, TaxAddressApplication.Residence, TaxType.Rate, 12.3456789, RoundingRule.Standard54, 1000000, -1, -1)]
        [TestCase(20169, AwardType.RSA, TaxAddressApplication.Residence, TaxType.Rate, 12.3456789, RoundingRule.Standard54, 1000000, -1, -1)]
        [TestCase(20170, AwardType.ISO, TaxAddressApplication.Residence, TaxType.Rate, 12.3456789, RoundingRule.Standard54, 1000000, -1, -1)]
        [TestCase(20171, AwardType.NQSO, TaxAddressApplication.Residence, TaxType.Rate, 12.3456789, RoundingRule.Standard54, 1000000, -1, -1)]
        [TestCase(20172, AwardType.RSU, TaxAddressApplication.Residence, TaxType.Rate, 12.3456789, RoundingRule.Up, 1000000, -1, -1)]
        [TestCase(20173, AwardType.RSA, TaxAddressApplication.Residence, TaxType.Rate, 12.3456789, RoundingRule.Up, 1000000, -1, -1)]
        [TestCase(20174, AwardType.ISO, TaxAddressApplication.Residence, TaxType.Rate, 12.3456789, RoundingRule.Up, 1000000, -1, -1)]
        [TestCase(20175, AwardType.NQSO, TaxAddressApplication.Residence, TaxType.Rate, 12.3456789, RoundingRule.Up, 1000000, -1, -1)]
        [TestCase(20176, AwardType.RSU, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 10000, -1, -1)]
        [TestCase(20177, AwardType.RSA, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 10000, -1, -1)]
        [TestCase(20178, AwardType.ISO, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 10000, -1, -1)] // Expected: 500        Actual: 499.99
        [TestCase(20179, AwardType.NQSO, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 10000, -1, -1)]
        [TestCase(20180, AwardType.RSU, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 50000, -1, -1)] // AnnualWithholding = Rate * WithholdingSalaryLimit
        [TestCase(20181, AwardType.RSA, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 50000, -1, -1)]
        [TestCase(20182, AwardType.ISO, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 50000, -1, -1)]
        [TestCase(20183, AwardType.NQSO, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 50000, -1, -1)]

        // Bug 27216 : UX - Tax cost is not correct when Min/Max Annual Supplemental Compensation values are defined (1 test)
        [TestCase(20184, AwardType.RSU, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 1000000, 10000, -1, Category = TestCategory.ActiveBug)]
        [TestCase(20185, AwardType.RSA, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 100000, 1000, -1, Category = TestCategory.ActiveBug)]
        [TestCase(20186, AwardType.ISO, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 100000, 1000, -1, Category = TestCategory.ActiveBug)]
        [TestCase(20187, AwardType.NQSO, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 100000, 1000, -1, Category = TestCategory.ActiveBug)]
        [TestCase(20188, AwardType.RSU, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 100000, -1, 6000, Category = TestCategory.ActiveBug)]
        [TestCase(20189, AwardType.RSA, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 100000, -1, 6000, Category = TestCategory.ActiveBug)]
        [TestCase(20190, AwardType.ISO, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 100000, -1, 6000, Category = TestCategory.ActiveBug)]
        [TestCase(20191, AwardType.NQSO, TaxAddressApplication.Residence, TaxType.Rate, 5, RoundingRule.Down, 100000, -1, 6000, Category = TestCategory.ActiveBug)]

        public void TaxItemsTest(int TC, AwardType awardType, TaxAddressApplication taxAddressApplication, TaxType taxType, decimal taxValue,
            RoundingRule roundingRule, decimal salaryLimit, decimal minSup, decimal maxSup)
        {
            var grantDate = DateTime.Today.AddYears(-4).AddDays(-2);
            var vestingTemplate = AwardType.ISO.Equals(awardType) ? TestData.VestingTemplateId.FourYear25 : TestData.VestingTemplateId.Cliff;

            var taxItem = TaxItemFactory.CreateTaxItem(COUNTRY, STATE);
            taxItem.Name = GetNextName();
            TestTemporaryEntities.CreateTaxItemAndSaveTransactions(taxItem);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestingTemplate, cycle.Id, grantDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetailsProfile = new GrantDetailsProfile(Driver, output, award.AwardType, award.Id, SecuredPage);
            var participantDetailsContact = new ParticipantDetailsContact(Driver, output, equityHolder.Id.ToString(), SecuredPage);
            var taxItemDetail = new TaxItemDetail(Driver, output, taxItem.Id, SecuredPage);

            ModifyParticipant(participantDetailsContact, taxAddressApplication);
            ModifyTaxItem(taxItemDetail, taxAddressApplication, taxType, taxValue, roundingRule, salaryLimit, minSup, maxSup);

            grantDetailsProfile.Load();

            TransactionDetails details;
            if (new[] { AwardType.CRSU, AwardType.RSA, AwardType.RSU, AwardType.RSP }.Contains(awardType))
            {
                // Create event
                GrantDetailsActions.NewRsEvent().Process(award.AwardNumber, RsEventTypes.VestWithRelease);
                var filters = new Dictionary<string, List<string>>() { { "grantId", new List<string> { award.Id.ToString() } } };
                var id = ApiClient.GetRestrictedAwardEvents(filters).Single().Id;
                details = new TransactionDetails(Driver, output, SecuredPage, id, TransactionDetailsType.RSEvent);
            }
            else
            {
                var exercisableShares = grantDetailsProfile.ExercisableShares;
                var grantPrice = grantDetailsProfile.GrantPriceAsDecimal;

                if (AwardType.ISO.Equals(awardType))
                {
                    grantDetailsProfile.SelectTaxedAsNq();
                    GrantDetailsActions.Save();
                }

                // Create event
                var page = GrantDetailsActions.NewOptionExercise();
                page.EnterExerciseDate(DiabloHelper.Today());
                page.EnterSharesToExercise(exercisableShares);
                page.SelectExcersiceMode(NewOptionExercisePage.ExerciseMode.Transacted);
                page.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
                page.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);

                var fmv = Math.Max(page.FmvForExerciseDateAsDecimal, grantPrice) + 50;
                page.EnterFmvForExerciseDate(fmv).SaveExercise();

                var id = ApiClient.GetExercisesForOption(award.Id).Single().Id;
                details = new TransactionDetails(Driver, output, SecuredPage, id, TransactionDetailsType.Detail);
            }

            var income = details.Load().OrdinaryIncomeAsDecimal;
            var item = details.TaxItems.FirstOrDefault(i => i.Item.Equals(taxItem.Name));
            Assert.That(item, Is.Not.Null, "No Tax Items");
            item.Focus();
            var expectedTax = TaxType.Rate.Equals(taxType) ? GetTax(income, salaryLimit, taxValue, roundingRule, PRECISION) : taxValue;
            Assert.AreEqual(expectedTax, item.CostAsDecimal);
        }

        private void ModifyParticipant(ParticipantDetailsContact ppt, TaxAddressApplication to)
        {
            // Edit participant
            string residenceAddress = "";
            string residenceCounty = "";
            string residenceState = "";
            string workAddress = "";
            string workCounty = "";
            string workState = "";
            string homeCountry = "";
            string hostCountry = "";

            switch (to)
            {
                case TaxAddressApplication.Residence:
                    residenceAddress = COUNTRY + STATE;
                    residenceCounty = COUNTRY;
                    residenceState = STATE;
                    break;
                case TaxAddressApplication.Work:
                    workAddress = COUNTRY + STATE;
                    workCounty = COUNTRY;
                    workState = STATE;
                    break;
                case TaxAddressApplication.Home:
                    homeCountry = COUNTRY;
                    break;
                case TaxAddressApplication.Host:
                    hostCountry = COUNTRY;
                    break;
                default:
                    throw new ArgumentException();
            }

            ppt.Load();
            ppt.EnterHomeAddress1(residenceAddress);
            ppt.SelectHomeCountry(residenceCounty);
            if (!string.IsNullOrWhiteSpace(residenceState)) ppt.SelectHomeState(residenceState);
            ppt.EnterResidentialAddressAsOf(AS_OF);

            ppt.EnterWorkAddress1(workAddress);
            ppt.SelectWorkCountry(workCounty);
            if (!string.IsNullOrWhiteSpace(workState)) ppt.SelectWorkState(workState);
            ppt.EnterWorkAddressAsOf(AS_OF);

            var profile = ParticipantDetailsTabBar.OpenProfile();
            profile.SelectHostCountry(hostCountry).EnterHostCountryAsOf(AS_OF);
            profile.SelectHomeCountry(homeCountry).EnterHomeCountryAsOf(AS_OF);

            ParticipantDetailsActions.Save();
        }

        private void ModifyTaxItem(TaxItemDetail tax, TaxAddressApplication taxApplyTo, TaxType taxType, decimal taxValue, RoundingRule RoundingRule, decimal salaryLimit, decimal minSuppComp, decimal maxSuppComp)
        {
            tax.Load();
            tax.SelectCountry(COUNTRY);
            tax.SelectStateProvince(STATE);
            tax.Apply(taxApplyTo);
            tax.Rounding(RoundingRule);
            tax.SelectPrecision(PRECISION.ToString());

            if (minSuppComp >= 0) tax.EnterMinAnnualSupplementalCompensation(minSuppComp);
            if (maxSuppComp >= 0) tax.EnterMaxAnnualSupplementalCompensation(maxSuppComp);

            tax.EnterEffectiveDate(AS_OF);
            tax.SelectTaxType(taxType);
            tax.EnterRateAcount(taxValue);
            tax.EnterWithholdingSalartLimit(salaryLimit.ToString());
            tax.ClickAddNew();

            TaxItemDetailsActions.Save();
        }

        decimal GetTax(decimal income, decimal limit, decimal taxPercentage, RoundingRule round, int precision)
        {
            decimal pow = (decimal)Math.Pow(10, precision);
            decimal taxCalculated = Math.Min(income, limit) * taxPercentage / 100m;

            switch (round)
            {
                case RoundingRule.Down:
                    return Math.Floor(taxCalculated * pow) / pow;
                case RoundingRule.Standard54:
                    return Math.Round(taxCalculated, precision);
                case RoundingRule.Up:
                    return Math.Ceiling(taxCalculated * pow) / pow;
                default:
                    throw new ArgumentException();
            }
        }
    }
}