using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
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
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.TransactionDetails;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Utilities
{
    /// <summary>
    /// Requires valid company settings somewhere under:
    /// Settings / Company / General Settings / TAX ID
    /// </summary>
    public class TaxItemCost : BaseDiabloTempCompanyTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private PerformanceCycleParameter cycle;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(DateTime.Today.AddYears(-4), 7, 150);
            security.AddMarketPrices(DateTime.Today, 7, 150);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            cycle = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(cycle);
        }

        [Priority(1)]
        [TestCase(20140, AwardType.RSU, TaxAddressApplication.Residence, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20141, AwardType.RSA, TaxAddressApplication.Residence, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20142, AwardType.ISO, TaxAddressApplication.Residence, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20143, AwardType.NQSO, TaxAddressApplication.Residence, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20144, AwardType.RSU, TaxAddressApplication.Work, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20145, AwardType.RSA, TaxAddressApplication.Work, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20146, AwardType.ISO, TaxAddressApplication.Work, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20147, AwardType.NQSO, TaxAddressApplication.Work, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20148, AwardType.RSU, TaxAddressApplication.Home, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20149, AwardType.RSA, TaxAddressApplication.Home, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20150, AwardType.ISO, TaxAddressApplication.Home, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20151, AwardType.NQSO, TaxAddressApplication.Home, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20152, AwardType.RSU, TaxAddressApplication.Host, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20153, AwardType.RSA, TaxAddressApplication.Host, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20154, AwardType.ISO, TaxAddressApplication.Host, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20155, AwardType.NQSO, TaxAddressApplication.Host, TaxItemType.Rate, 5, RoundingRule.Down, 1000000)]
        [TestCase(20156, AwardType.RSU, TaxAddressApplication.Residence, TaxItemType.Rate, 5.55, RoundingRule.Down, 1000000)]
        [TestCase(20157, AwardType.RSA, TaxAddressApplication.Residence, TaxItemType.Rate, 6.66, RoundingRule.Down, 1000000)]
        [TestCase(20158, AwardType.ISO, TaxAddressApplication.Residence, TaxItemType.Rate, 7.77, RoundingRule.Down, 1000000)]
        [TestCase(20159, AwardType.NQSO, TaxAddressApplication.Residence, TaxItemType.Rate, 8.88, RoundingRule.Down, 1000000)]
        [TestCase(20160, AwardType.RSU, TaxAddressApplication.Residence, TaxItemType.Amount, 555, RoundingRule.Down, 1000000)]
        [TestCase(20161, AwardType.RSA, TaxAddressApplication.Residence, TaxItemType.Amount, 111, RoundingRule.Down, 1000000)]
        [TestCase(20162, AwardType.ISO, TaxAddressApplication.Residence, TaxItemType.Amount, 777, RoundingRule.Down, 1000000)]
        [TestCase(20163, AwardType.NQSO, TaxAddressApplication.Residence, TaxItemType.Amount, 333, RoundingRule.Down, 1000000)]
        [TestCase(20164, AwardType.RSU, TaxAddressApplication.Residence, TaxItemType.Rate, 12.3456789, RoundingRule.Down, 1000000)]
        [TestCase(20165, AwardType.RSA, TaxAddressApplication.Residence, TaxItemType.Rate, 12.3456789, RoundingRule.Down, 1000000)]
        [TestCase(20166, AwardType.ISO, TaxAddressApplication.Residence, TaxItemType.Rate, 12.3456789, RoundingRule.Down, 1000000)]
        [TestCase(20167, AwardType.NQSO, TaxAddressApplication.Residence, TaxItemType.Rate, 12.3456789, RoundingRule.Down, 1000000)]
        [TestCase(20168, AwardType.RSU, TaxAddressApplication.Residence, TaxItemType.Rate, 12.3456789, RoundingRule.Standard54, 1000000)]
        [TestCase(20169, AwardType.RSA, TaxAddressApplication.Residence, TaxItemType.Rate, 12.3456789, RoundingRule.Standard54, 1000000)]
        [TestCase(20170, AwardType.ISO, TaxAddressApplication.Residence, TaxItemType.Rate, 12.3456789, RoundingRule.Standard54, 1000000)]
        [TestCase(20171, AwardType.NQSO, TaxAddressApplication.Residence, TaxItemType.Rate, 12.3456789, RoundingRule.Standard54, 1000000)]
        [TestCase(20172, AwardType.RSU, TaxAddressApplication.Residence, TaxItemType.Rate, 12.3456789, RoundingRule.Up, 1000000)]
        [TestCase(20173, AwardType.RSA, TaxAddressApplication.Residence, TaxItemType.Rate, 12.3456789, RoundingRule.Up, 1000000)]
        [TestCase(20174, AwardType.ISO, TaxAddressApplication.Residence, TaxItemType.Rate, 12.3456789, RoundingRule.Up, 1000000)]
        [TestCase(20175, AwardType.NQSO, TaxAddressApplication.Residence, TaxItemType.Rate, 12.3456789, RoundingRule.Up, 1000000)]
        [TestCase(20176, AwardType.RSU, TaxAddressApplication.Residence, TaxItemType.Rate, 5, RoundingRule.Down, 10000)]
        [TestCase(20177, AwardType.RSA, TaxAddressApplication.Residence, TaxItemType.Rate, 5, RoundingRule.Down, 10000)]
        [TestCase(20178, AwardType.ISO, TaxAddressApplication.Residence, TaxItemType.Rate, 5, RoundingRule.Down, 10000)]
        [TestCase(20179, AwardType.NQSO, TaxAddressApplication.Residence, TaxItemType.Rate, 5, RoundingRule.Down, 10000)]
        [TestCase(20180, AwardType.RSU, TaxAddressApplication.Residence, TaxItemType.Rate, 5, RoundingRule.Down, 50000)]
        [TestCase(20181, AwardType.RSA, TaxAddressApplication.Residence, TaxItemType.Rate, 5, RoundingRule.Down, 50000)]
        [TestCase(20182, AwardType.ISO, TaxAddressApplication.Residence, TaxItemType.Rate, 5, RoundingRule.Down, 50000)]
        [TestCase(20183, AwardType.NQSO, TaxAddressApplication.Residence, TaxItemType.Rate, 5, RoundingRule.Down, 50000)]
        // Bug 35680:UX - occasionally error upon saving tai item transactions SaveTaxItemTransactions
        public void TaxItemsTest(int TC, AwardType awardType, TaxAddressApplication taxAddressApplication, TaxItemType taxType, decimal taxValue,
            RoundingRule roundingRule, decimal salaryLimit)
        {
            const string country = TestData.Country.UnitedStates;
            const string state = TestData.State.Alabama;
            const int precision = 2;
            var effectiveDate = new DateTime(2001, 1, 1);
            var grantDate = DateTime.Today.AddYears(-4).AddDays(-2);
            var vestingTemplate = AwardType.ISO.Equals(awardType) ? TestData.VestingTemplateId.FourYear25 : TestData.VestingTemplateId.Cliff;

            var taxItem = TaxItemFactory.CreateTaxItem(country, state, GetNextName());
            taxItem.ApplyTo = taxAddressApplication;
            taxItem.RoundingRule = roundingRule;
            taxItem.Precision = precision;
            taxItem.TaxItemRates.Add(new BusinessLogic.Taxes.TaxItemRate()
            {
                EffectiveDate = effectiveDate,
                Rate = taxValue,
                RateOrAmountCode = taxType,
                AnnualSalaryLimit = salaryLimit,
            });
            TestTemporaryEntities.CreateTaxItemAndSaveTransactions(taxItem);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            switch (taxAddressApplication)
            {
                case TaxAddressApplication.Residence:
                    equityHolder.ResidentialAddress.AddressLine1 = country + state;
                    equityHolder.ResidentialAddress.Country = country;
                    equityHolder.ResidentialAddress.State = state;
                    equityHolder.ResidentialAddress.AsOfDate = equityHolder.EquityHolderCompanyInfo.HireDate.Value;
                    break;
                case TaxAddressApplication.Work:
                    equityHolder.BusinessAddress.AddressLine1 = country + state;
                    equityHolder.BusinessAddress.Country = country;
                    equityHolder.BusinessAddress.State = state;
                    equityHolder.BusinessAddress.AsOfDate = equityHolder.EquityHolderCompanyInfo.HireDate.Value;
                    break;
                case TaxAddressApplication.Home:
                    equityHolder.EquityHolderInfo.HomeCountry = country;
                    equityHolder.EquityHolderInfo.HomeCountryAsOf = equityHolder.EquityHolderCompanyInfo.HireDate.Value;
                    break;
                case TaxAddressApplication.Host:
                    equityHolder.EquityHolderInfo.HostCountry = country;
                    equityHolder.EquityHolderInfo.HostCountryAsOf = equityHolder.EquityHolderCompanyInfo.HireDate.Value;
                    break;
                default: throw new InvalidOperationException();
            }
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestingTemplate, cycle.Id, grantDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
            var participantDetailsContact = new ParticipantDetailsContact(Driver, equityHolder.Id.ToString(), SecuredPage);
            var taxItemDetail = new TaxItemDetail(Driver, taxItem.Id, SecuredPage);

            grantDetailsProfile.Load();

            int eventId;
            if (award is IRestrictedAward)
            {
                // Create event
                GrantDetailsActions.NewRsEvent().Process(award.AwardNumber, RsEventTypes.VestWithRelease);
                var filters = new Dictionary<string, List<string>>() { { "grantId", new List<string> { award.Id.ToString() } } };
                eventId = ApiClient.GetRestrictedAwardEvents(filters).Single().Id;
            }
            else
            {
                var exercisableShares = grantDetailsProfile.ExercisableShares;
                var grantPrice = grantDetailsProfile.GrantPriceAsDecimal;

                if (AwardType.ISO.Equals(awardType))
                {
                    grantDetailsProfile.IsoTaxAsNqso.Select();
                    GrantDetailsActions.Save();
                }

                // Create event
                var page = GrantDetailsActions.NewOptionExercise();
                page.EnterExerciseDate(DiabloHelper.Today());
                page.EnterSharesToExercise(exercisableShares);
                page.SelectExerciseMode(ExerciseStatus.Transacted);
                page.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
                page.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);

                var fmv = Math.Max(page.FmvForExerciseDateAsDecimal, grantPrice) + 50;
                page.EnterFmvForExerciseDate(fmv).SaveExercise();

                eventId = ApiClient.GetExercisesForOption(award.Id).Single().Id;
            }

            var eventType = award is IRestrictedAward ? TransactionDetailsType.RSEvent : TransactionDetailsType.Detail;
            var details = new TransactionDetails(Driver, SecuredPage, eventId, eventType);
            var income = details.Load().OrdinaryIncomeAsDecimal;
            var item = details.TaxItems.FirstOrDefault(i => i.Item.Equals(taxItem.Name));
            details.FocusTaxItemsSection();
            Assert.That(item, Is.Not.Null, "No Tax Items");
            var expectedTax = taxType == TaxItemType.Rate ? GetTax(income, salaryLimit, taxValue, roundingRule, precision) : taxValue;
            Assert.That(item.CostAsDecimal, Is.EqualTo(expectedTax));
        }

        private decimal GetTax(decimal income, decimal limit, decimal taxPercentage, RoundingRule round, int precision)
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