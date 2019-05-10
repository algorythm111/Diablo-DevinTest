using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Plans
{
    public class PlanMisc : BaseDiabloTest
    {
        [TestCase(true)]
        [TestCase(false)]
        [Priority(3)]
        public void NewReserveSharesGrantCheckReserve_TC15863(bool applyMaximumPerformanceFactor)
        {
            int reserveShares = 1000;
            int maximumPerfFactor = 120;
            int sharesGranted = 980;

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            var planGeneral = new PlanDetailsGeneral(Driver, plan.Id.ToString(), SecuredPage);
            planGeneral.Load();
            planGeneral.SelectReservedShareParameterType(AwardType.PSU);
            planGeneral.EnterReservedShareParameterAsOfDate(new DateTime(2016, 1, 1));
            planGeneral.EnterReservedShareParameterFactor(reserveShares);
            planGeneral.SetReservedShareParameterApplyMaximumPerformanceFactor(applyMaximumPerformanceFactor);
            planGeneral.SetReservedShareParameterReturnPerformanceCancellations(true);
            planGeneral.AddParameter();
            PlanDetailsActions.Save();

            var detailsPage = NewGrantParticipant.Load().Select(TestData.EquityHolderCode.Aveers).Next();
            var psuDetailsPage = detailsPage.SelectGrantType(AwardType.PSU);
            detailsPage.SelectPlan(plan.PlanName);
            detailsPage.SelectVestingTemplate(TestData.VestingTemplateName.Cliff);
            detailsPage.EnterSharesGranted(sharesGranted);
            detailsPage.EnterMarketPrice(50);
            detailsPage.EnterGrantDate(DiabloHelper.Today());
            psuDetailsPage.SelectPerformanceAwardType(PerformanceAwardType.Multiplier);
            psuDetailsPage.SelectPerformanceThreatmentType(PerformanceTreatmentType.Market);
            psuDetailsPage.EnterMetricName("metric");
            psuDetailsPage.EnterMinimumPerfFactor(10);
            psuDetailsPage.EnterMaximumPerfFactor(maximumPerfFactor);
            var confirmationPage = detailsPage.Next();

            if (applyMaximumPerformanceFactor)
            {
                Assume.That(confirmationPage.CreateButtonEnabled, Is.False,
                    "Bug 32032:Number of shares released can exceed Reserve Shares");
                Assert.That(confirmationPage.Grantees.Single().ErrorMessage, Is.EqualTo("Insufficient reserve shares"));
            }
            else
            {
                Assert.That(confirmationPage.CreateButtonEnabled, Is.True);
                Assert.That(confirmationPage.Grantees.Single().ErrorMessage, Is.Empty);
            }
        }

        [Test]
        [Priority(2)]
        public void GrantDateBeforeReserveSharesDate_TC19636()
        {
            var awardDate = new DateTime(2016, 10, 1);
            var reserveSharesDate = new DateTime(2016, 11, 1);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.ReserveShares = new List<ReserveShares>();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            var planGeneral = new PlanDetailsGeneral(Driver, plan.Id.ToString(), SecuredPage).Reload();
            planGeneral.AddReserveShares(reserveSharesDate, 100000, GetNextName());
            PlanDetailsActions.Save();

            var newGrantDetailPage = NewGrantParticipant.Reload()
                .Select(equityHolder.EquityHolderCode)
                .Next();
            newGrantDetailPage.SelectRsaGrantType()
                .EnterSharesGranted(100)
                .SetMarketPriceAtGrant("100");
            newGrantDetailPage.SelectVestingTemplate(TestData.VestingTemplateName.Cliff);
            newGrantDetailPage.SelectPlan(plan.PlanName);
            newGrantDetailPage.EnterGrantDate(awardDate);

            var newGrantConfirmationPage = newGrantDetailPage.Next();
            Assert.That(newGrantConfirmationPage.CreateButtonEnabled, Is.False);
            Assert.That(newGrantConfirmationPage.Grantees.Single().ErrorMessage.Trim(), Is.EqualTo("Insufficient reserve shares"));
        }

        [Test]
        [Priority(2)]
        public void GrantDateAfterReserveSharesDate_TC30783()
        {
            var awardDate = new DateTime(2016, 10, 1);
            var reserveSharesDate = new DateTime(2016, 9, 1);
            var reserveShares = 10000;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.ReserveShares = new List<ReserveShares>();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var planGeneral = new PlanDetailsGeneral(Driver, plan.Id.ToString(), SecuredPage).Reload();
            planGeneral.AddReserveShares(reserveSharesDate, reserveShares, GetNextName());
            PlanDetailsActions.Save();

            var newGrantDetailPage = NewGrantParticipant.Reload()
                .Select(equityHolder.EquityHolderCode)
                .Next();
            newGrantDetailPage.SelectRsaGrantType()
                .EnterSharesGranted(reserveShares)
                .SetMarketPriceAtGrant("100");
            newGrantDetailPage.SelectVestingTemplate(TestData.VestingTemplateName.Cliff);
            newGrantDetailPage.SelectPlan(plan.PlanName);
            newGrantDetailPage.EnterGrantDate(awardDate);

            newGrantDetailPage.Next().Create();
            GrantsList.OpenByParticipantId(equityHolder.EquityHolderCode);
        }

        [Test]
        [Priority(1)]
        public void NewPlanTaxPaymentSettingsDoesNotContainCrsuRelease_TC27249()
        {
            var newPlanDetailsTransactions = new PlanDetailsTransactions(Driver, SecuredPage);
            newPlanDetailsTransactions.Load();
            var crsuConfigs = newPlanDetailsTransactions.TaxPaymentConfigs.Where(c => c.Label == AwardType.CRSU.GetDescription());
            Assert.That(crsuConfigs, Is.Not.Empty);
            Assert.That(crsuConfigs.Select(x => x.Name), Is.All.Not.Contain("release").IgnoreCase);
        }

        [Test]
        [Priority(2)]
        public void EditingPlanAfterCreatingBlackoutPeriod_TC22531()
        {
            // Create a security
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a blackout period
            var blackoutPeriodsPage = new SecurityDetailBlackoutPeriods(Driver, security.Id, SecuredPage).Reload();
            var modal = blackoutPeriodsPage.Actions.AddBlackoutPeriod();
            modal.EnterPeriodName(GetNextName());
            modal.EnterBeginDate(DateTime.Today.AddMonths(-1));
            modal.EnterEndDate(DateTime.Today.AddMonths(1));
            modal.SaveAndClose();

            // Open the plan detais page, make a change, and save
            var planDetailsPage = new PlanDetailsGeneral(Driver, plan.Id.ToString(), SecuredPage).Load();
            planDetailsPage.EnterPlanNumber(StaticRandom.GetIntAsString(1000000, 10000000));
            planDetailsPage.Actions.Save();
        }

        [TestCase(FMVBasis.Average, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, false)]
        [TestCase(FMVBasis.Close, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, false)]
        [TestCase(FMVBasis.Close, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, false)]
        [TestCase(FMVBasis.Special, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, false)]
        [TestCase(FMVBasis.Close, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, true)]
        [TestCase(FMVBasis.Average, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, true)]
        [TestCase(FMVBasis.Special, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, true)]
        [TestCase(FMVBasis.Average, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, true)]
        [Priority(2)]
        public void FairMarketValueDefinitionSettings_TC15777(FMVBasis basis, PriceDay priceDay, ExchangeClosedRule exchangeClosedRule, bool grantOnSunday)
        {
            DateTime grantDate;
            DateTime priceDate;
            if (grantOnSunday)
            {
                grantDate = new DateTime(2017, 05, 7); // Sunday
                priceDate = exchangeClosedRule == ExchangeClosedRule.FirstBusinessDayPrior ? grantDate.AddDays(-2) : grantDate.AddDays(1);
            }
            else
            {
                grantDate = new DateTime(2017, 05, 10); // Wednesday
                priceDate = priceDay == PriceDay.TransactionDay ? grantDate : grantDate.AddDays(-1);
            }
            var priceOnFmvDay = 35;
            var priceOnOtherDays = 50;

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(grantDate.AddDays(15), 30, priceOnOtherDays);
            var marketPrice = security.MarketPrices.Single(p => p.PriceDate == priceDate);
            if (basis == FMVBasis.Average)
            {
                marketPrice.LowPrice = priceOnFmvDay - 3;
                marketPrice.HighPrice = priceOnFmvDay + 3;
            }
            else if (basis == FMVBasis.Close)
                marketPrice.ClosePrice = priceOnFmvDay;
            else
                marketPrice.SpecialPrice = priceOnFmvDay;
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var planFmvPage = new PlanDetailsFmv(Driver, plan.Id, SecuredPage).Load();
            var fmvItem = planFmvPage.Items.Single(x => x.FairMarketValueCategory == FairMarketValueCategory.Options && x.Label == "Grant Price");
            fmvItem.SelectBasis(basis);
            fmvItem.SelectPriceDay(priceDay);
            fmvItem.SelectExchangeClosedRule(exchangeClosedRule);
            planFmvPage.Actions.Save();

            var page = NewGrantParticipant.Load()
                .Select(TestData.EquityHolderCode.Lcalresien);
            var details = page.Next()
                .EnterGrantDate(grantDate)
                .SelectPlan(plan.PlanName)
                .SelectNqsoGrantType();

            details.ClickLoadMarketPrice();
            Assert.That(details.GrantPriceAsDecimal, Is.EqualTo(priceOnFmvDay));
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.PNQ)]
        [Priority(2)]
        public void GrantSpecificPrefixAndSuffixInReport_TC22946(AwardType awardType)
        {
            var prefix = StaticRandom.GetString().Substring(0, 5);
            var suffix = StaticRandom.GetString().Substring(0, 5);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var planDetailsGeneral = new PlanDetailsGeneral(Driver, plan.Id.ToString(), SecuredPage).Load();
            // Workaround for the bug 31211:the prefix and suffix don't save the first time, so we do it twice.
            planDetailsGeneral.EnterNaming(awardType.GetDescription(), prefix, "", suffix);
            planDetailsGeneral.Actions.Save();
            planDetailsGeneral.EnterNaming(awardType.GetDescription(), prefix, "", suffix);
            planDetailsGeneral.Actions.Save();

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, awardDate: DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award);

            var launchPage = ReportsManager.Load(ReportsEnum.OptionsGranted);
            launchPage.SelectPlan(plan.PlanName);
            launchPage.SelectGrantType(awardType);
            launchPage.SelectPeriod(PeriodType.ExactDates);
            launchPage.SelectReportType(ReportResponseFormat.Csv);
            using (var reportData = DiabloHelper.CsvToDataTable(launchPage.Actions.RunStandardExpectingDownload()))
            {
                var grantNumberInReport = reportData.AsEnumerable().Single().Field<string>("GRANTNUMBER");
                Assert.That(grantNumberInReport, Is.EqualTo(prefix + award.AwardNumber + suffix));
            }
        }

        [Test]
        [Priority(2)]
        public void PlanReserveSharesCommentCharacterLimit_TC37612()
        {
            var longComment = "The share numbers are arbitrary and do not correlate to any historical authorized or plan reserves in the respective entity agreements. This arbitrary number may need to change to the extent that the LTIP plan changes to directly correlate to the underlying security";
            var truncatedComment = longComment.Substring(0, 250);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.ReserveShares = new List<ReserveShares>();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var planGeneral = new PlanDetailsGeneral(Driver, plan.Id.ToString(), SecuredPage).Reload();
            planGeneral.EnterReserveShareAsOfDate(DateTime.Today);
            planGeneral.EnterReserveShareShares(100000);

            planGeneral.EnterReserveShareComment(longComment);
            Assert.That(planGeneral.AddReserveShareButtonEnabled, Is.False);

            planGeneral.EnterReserveShareComment(truncatedComment);
            Assert.That(planGeneral.AddReserveShareButtonEnabled, Is.True);

            planGeneral.ClickAddReserveShareButton();
            Assert.That(planGeneral.ReservedShares, Has.One.Items);
            Assert.That(planGeneral.ReservedShares.Single().Comment, Is.EqualTo(truncatedComment));
        }
    }
}
