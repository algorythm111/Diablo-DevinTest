using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards.Overrides;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;

namespace EM.Tests.UI.Misc.TemporaryCompany
{
    public class Asu201807AdoptionTests : BaseDiabloTempCompanyTest
    {
        private Security security;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId);
            security.MarketPrices = SecurityFactory.CreateRandomMarketPrices(DateTime.Today.AddDays(-1200), DateTime.Today);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            var startOfCurrentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            for (int month = -12; month <= 12; ++month)
            {
                var fiscalPeriodStart = startOfCurrentMonth.AddMonths(month);
                var fiscalPeriod = AccountingFactory.CreateFiscalPeriod(CompanyId, fiscalPeriodStart, fiscalPeriodStart.AddMonths(1).AddDays(-1), FiscalPeriodFrequency.Monthly, $"FP-{fiscalPeriodStart.Year % 100}-{fiscalPeriodStart.Month}");
                fiscalPeriod.Id = FixtureTemporaryEntities.CreateFiscalPeriod(fiscalPeriod);
            }
        }

        [Test]
        public void AdoptionDateValidation_TC40962()
        {
            AccountingSetup.Load();
            AccountingSetup.EnterAsu201807Date(null);
            AccountingSetup.SaveChanges();
            AccountingSetup.Reload();
            Assert.That(AccountingSetup.Asu201807Date, Is.Null);

            var asuDate = new DateTime(2019, 1, 1);
            AccountingSetup.EnterAsu201807Date(asuDate);
            AccountingSetup.SaveChanges();
            AccountingSetup.Reload();
            Assert.That(AccountingSetup.Asu201807Date, Is.EqualTo(asuDate));

            asuDate = new DateTime(1900, 1, 1);
            AccountingSetup.EnterAsu201807Date(asuDate);
            AccountingSetup.SaveChanges();
            AccountingSetup.Reload();
            Assert.That(AccountingSetup.Asu201807Date, Is.EqualTo(asuDate));
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public void NonEmployeeGrantShouldNotBeRevaluedAfterAdoptionDate_TC44126(bool isEmployee, bool grantAfterAsuAdoptionDate)
        {
            var grantDate = DateTime.Today.AddMonths(-5);
            var asuDate = grantAfterAsuAdoptionDate ? DateTime.Today.AddMonths(-10) : DateTime.Today.AddYears(5);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.GrantLifeModel = GrantLifeModel.SingleLife;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.EquityHolderCompanyInfo.Relationship = isEmployee ? EquityHolderRelationship.Employee : EquityHolderRelationship.NonEmployee;
            equityHolder.EquityHolderCompanyInfo.RelationshipAsOf = equityHolder.AsOfDate;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grant = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, FixtureEntityBin.VestingTemplateFourYear25.Id, grantDate);
            grant.GrantPrice = 2;
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            AccountingSetup.Load();
            AccountingSetup.EnterAsu201807Date(asuDate);
            AccountingSetup.SaveChanges();

            var launchPage = ReportsManager.Load(ReportsEnum.AllAwardsExpenseAccrualbySubsidiary);
            launchPage.SelectPlan(plan.PlanName);
            var report = launchPage.Actions.RunStandard();
            var fairValues = report.Data.AsEnumerable().Select(r => r.NullableDecimalField("Fair Value")).Where(fv => fv != null);

            Assert.That(fairValues.Count(), Is.GreaterThan(1));
            if (isEmployee || grantAfterAsuAdoptionDate)
                Assert.That(fairValues.Distinct().Count(), Is.EqualTo(1));
            else
                Assert.That(fairValues.Distinct().Count(), Is.GreaterThan(1));
        }

        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(1)]
        public void AsuAdoptionWithFairValueOverride_TC36160(int daysBetweenOverrideAndAdoption)
        {
            var grantDate = DateTime.Today.AddYears(-5);
            var fairValueOverrideDate = grantDate.AddYears(3).AddMonths(1);
            var fairValueOverride = StaticRandom.GetInt(10, 100);
            var asuDate = fairValueOverrideDate.AddDays(daysBetweenOverrideAndAdoption);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.GrantLifeModel = GrantLifeModel.SingleLife;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.EquityHolderCompanyInfo.Relationship = EquityHolderRelationship.NonEmployee;
            equityHolder.EquityHolderCompanyInfo.RelationshipAsOf = equityHolder.AsOfDate;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSP(equityHolder.Id, plan.Id, FixtureEntityBin.VestingTemplateFourYear25.Id, grantDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            award.FairValueOverrides.Add(new AwardFairValueOverride
            {
                AsOfDate = fairValueOverrideDate,
                FairValue = fairValueOverride
            });
            ApiClient.UpdateAward(award);

            AccountingSetup.Load();
            AccountingSetup.EnterAsu201807Date(asuDate);
            AccountingSetup.SaveChanges();

            var launchPage = ReportsManager.Load(ReportsEnum.RestrictedStockFairValuebyAwardType);
            launchPage.SelectPeriod(PeriodType.ExactDates);
            launchPage.SelectPlan(plan.PlanName);
            launchPage.EnterReportToDate(asuDate);
            var report = launchPage.Actions.RunStandard();

            var row = report.Data.FindRows("Award Number", award.AwardNumber).Last();
            var modifiedInPeriod = row.StringField("Modified In Period");
            var fairValueAsOfDate = row.DateField("Fair Value AsOf Date");
            var fairValue = row.DecimalField("Fair Value");

            var expectedModifiedInPeriod = asuDate != fairValueOverrideDate ? "Y-ASU2018" : "Y-NE";
            var expectedFairValueAsOfDate = asuDate != fairValueOverrideDate ? asuDate : fairValueOverrideDate;
            var expectedFairValue =
                asuDate >= fairValueOverrideDate ?
                fairValueOverride :
                security.MarketPrices.Single(p => p.PriceDate == expectedFairValueAsOfDate).AveragePrice;
            Assert.That(modifiedInPeriod, Is.EqualTo(expectedModifiedInPeriod));
            Assert.That(fairValueAsOfDate, Is.EqualTo(expectedFairValueAsOfDate));
            Assert.That(fairValue, Is.EqualTo(expectedFairValue));
        }

        [Test]
        [Category(TestCategory.Unstable)]
        public void ForfeitureCreditWithTerminationAfterAsuAdoption_TC42535()
        {
            var grantDate = DateTime.Today.AddYears(-3);
            var fairValueOverrideDate = DateTime.Today.AddMonths(-6);
            var fairValueOverride = StaticRandom.GetInt(10, 100);
            var asuDate = fairValueOverrideDate.AddDays(5);
            var terminationDate = asuDate.AddDays(5);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.GrantLifeModel = GrantLifeModel.SingleLife;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.EquityHolderCompanyInfo.Relationship = EquityHolderRelationship.NonEmployee;
            equityHolder.EquityHolderCompanyInfo.RelationshipAsOf = equityHolder.AsOfDate;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, FixtureEntityBin.VestingTemplateFourYear25.Id, grantDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            award.FairValueOverrides.Add(new OptionFairValueOverride
            {
                AsOfDate = fairValueOverrideDate,
                FairValue = fairValueOverride
            });
            ApiClient.UpdateAward(award);

            AccountingSetup.Load();
            AccountingSetup.EnterAsu201807Date(asuDate);
            AccountingSetup.SaveChanges();

            ApiClient.TerminateEquityHolder(equityHolder.Id, terminationDate, TermReason.Involuntary);

            var launchPage = ReportsManager.Load(ReportsEnum.OptionAwardsExpenseAccrualbyAwardType);
            launchPage.SelectPeriod(PeriodType.Monthly);
            launchPage.SelectPlan(plan.PlanName);
            //launchPage.EnterReportToDate(asuDate);
            var report = launchPage.Actions.RunStandard();
        }
    }
}
