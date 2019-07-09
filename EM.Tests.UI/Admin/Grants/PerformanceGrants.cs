using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;
using EM.BusinessLogic.Awards.Helpers;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;

namespace EM.Tests.UI.Admin.Grants
{
    public class PerformanceGrants : BaseDiabloTest
    {
        StockIncentivePlan plan;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var securityId = TestData.SecurityId.OptionShares;
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, securityId);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);
            ApiClient.CreateMarketPrices(securityId, DateTime.Today.AddMonths(-1).AddDays(2), DateTime.Today.AddDays(2));
        }

        [Test]
        [Priority(1)]
        public void ChangeRetirementEligibilityDateToToday_TC16531()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSA(equityHolder.Id, plan.Id, null, DateTime.Today);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var page = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            page.EnterRetirementEligibilityDate(DiabloHelper.Today());
            GrantDetailsActions.Save();
        }

        [Test]
        [Priority(1)]
        public void ImmediatelyVestedRsaDeletesTheCertWhendeletingTheTaxableEvent_TC28142()
        {
            var awardDate = DateTime.Now.AddMonths(-1).AddDays(-1);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSA(equityHolder.Id, plan.Id, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ProcessRsEventsPage.Load().CompleteEvent(RsEventTypes.VestWithRelease, award.AwardNumber); // todo fix sometimes: UI Grid is not visible
            var page = new GrantDetailsTransactions(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage).Load();
            Assert.That(page.TaxableEventsGrid.Count, Is.EqualTo(1));
            Assert.That(page.SecurityTransactionsGrid.Count, Is.EqualTo(1));
            EquityTransactionsList.Load().FilterByGrantNumber(award.AwardNumber);
            EquityTransactionsList.Grid.SelectAllWhere(EquityTransactionsList.Column.GrantNumber, award.AwardNumber);
            EquityTransactionsActions.DeleteSelectedAndConfirm();
            page.Load();
            Assert.That(page.TaxableEventsGrid.Count, Is.EqualTo(0));
            Assert.That(page.SecurityTransactionsGrid.Count, Is.EqualTo(1));
        }

        [Test]
        [Priority(1)]
        public void ImmediatelyVestedRsuDeletesTheCertWhendeletingTheTaxableEvent_TC28143()
        {
            var awardDate = DateTime.Now.AddMonths(-1);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantTransactions = new GrantDetailsTransactions(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            grantTransactions.Load();
            Assert.That(grantTransactions.TaxableEventsGrid.Count, Is.EqualTo(1));
            Assert.That(grantTransactions.SecurityTransactionsGrid.Count, Is.EqualTo(1));

            EquityTransactionsList.Load().FilterByGrantNumber(award.AwardNumber);
            EquityTransactionsList.Grid.SelectAllWhere(EquityTransactionsList.Column.GrantNumber, award.AwardNumber);
            EquityTransactionsActions.DeleteSelectedAndConfirm();

            grantTransactions.Load();
            Assert.That(grantTransactions.TaxableEventsGrid.Count, Is.EqualTo(0));
            Assert.That(grantTransactions.SecurityTransactionsGrid.Count, Is.EqualTo(0));
        }

        [Priority(1)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.CPSUB)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSSB)]
        public void MinimumAndMaximumPerformanceFactorsShouldBeEditable_TC28357(AwardType type)
        {
            var eqityHolderId = TestData.EquityHolderId.Cchewbaca;
            var performanceCycleId = TestData.PerformanceCycleId.OneMonthCycle;

            var award = AwardFactory.CreateAward(type, eqityHolderId, plan.Id, null, performanceCycleId, DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open Performance tab
            var page = new GrantDetailsPerformance(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage).Load();
            var min = "9";
            var max = "222";

            // Update min/max
            page.EnterMinPerfFactor(min);
            page.EnterMaxPerfFactor(max);
            GrantDetailsActions.Save();
            page.Load();

            // Verify result
            var minPerfFactors = page.MetricSegments.GetColumn("Min. Perf. Factor");
            var maxPerfFactors = page.MetricSegments.GetColumn("Max. Perf. Factor");
            Assert.That(minPerfFactors, Is.All.EqualTo(min));
            Assert.That(maxPerfFactors, Is.All.EqualTo(max));
        }

        [Test]
        [Priority(2)]
        public void UpdateMaxFactorWhenItIsZero_TC33362()
        {
            var minPerformanceFactor = "5";
            var maxPerformanceFactor = "500";

            var award = AwardFactory.CreatePSSM();
            award.MaximumPerformanceFactor = 0;
            award.MinimumPerformanceFactor = 0;
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetailsPerformance = new GrantDetailsPerformance(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPerformance.Load();
            grantDetailsPerformance.EnterMinPerfFactor(minPerformanceFactor);
            grantDetailsPerformance.EnterMaxPerfFactor(maxPerformanceFactor);
            GrantDetailsActions.Save();

            grantDetailsPerformance.Reload();

            // Verify result
            var minPerfFactors = grantDetailsPerformance.MetricSegments.GetColumn("Min. Perf. Factor");
            var maxPerfFactors = grantDetailsPerformance.MetricSegments.GetColumn("Max. Perf. Factor");
            Assert.That(minPerfFactors, Is.All.EqualTo(minPerformanceFactor));
            Assert.That(maxPerfFactors, Is.All.EqualTo(maxPerformanceFactor));
        }

        [Test]
        [Priority(2)]
        public void PerformanceCycleShouldMatchVestingSchedule_TC22956()
        {
            string vestingTemplateName = "TC" + TestCaseNumber;

            // Bug 31948:Unable to delete vesting template after all associated grants are deleted
            // We need a temporary vesting template, but the bug would prevent us from deleting it.
            // As a workaround, we create a permanent vesting template named "TC22956" and update it every time the test is executed.
            var vestingTemplates = ApiClient.GetVestingTemplates();
            var vestingTemplate = vestingTemplates.FirstOrDefault(t => t.ScheduleName == vestingTemplateName);
            if (vestingTemplate == null)
            {
                vestingTemplate = new VestingTemplate { ScheduleName = vestingTemplateName };
            }
            vestingTemplate.VestingTemplateSegments = new List<VestingTemplateSegment>
            {
                new VestingTemplateSegment
                {
                    SegmentNumber = 1,
                    PeriodicUnits = 1,
                    PeriodicUnitType = CommonDateType.Years,
                    VestFrequency = VestFrequency.OnceAtEnd,
                    VestingPercent = 33
                },
                new VestingTemplateSegment
                {
                    SegmentNumber = 2,
                    PeriodicUnits = 3,
                    PeriodicUnitType = CommonDateType.Quarters,
                    VestFrequency = VestFrequency.Periodically,
                    VestingPercent = 67
                }
            };
            ApiClient.SaveVestingTemplate(vestingTemplate, false);

            PerformanceCycleShouldMatchVestingSchedule(vestingTemplateName);
        }

        [Test]
        [Priority(2)]
        public void PerformanceCycleShouldMatchVestingSchedule_TC22957()
        {
            string vestingTemplateName = "TC" + TestCaseNumber;

            // Bug 31948:Unable to delete vesting template after all associated grants are deleted
            // We need a temporary vesting template, but the bug would prevent us from deleting it.
            // As a workaround, we create a permanent vesting template named "TC22957" and update it every time the test is executed.
            var vestingTemplates = ApiClient.GetVestingTemplates();
            var vestingTemplate = vestingTemplates.FirstOrDefault(t => t.ScheduleName == vestingTemplateName);
            if (vestingTemplate == null)
            {
                vestingTemplate = new VestingTemplate { ScheduleName = vestingTemplateName };
            }

            vestingTemplate.VestingTemplateSegments = new List<VestingTemplateSegment>
            {
                new VestingTemplateSegment
                {
                    SegmentNumber = 1,
                    PeriodicUnits = 1,
                    PeriodicUnitType = CommonDateType.Years,
                    VestFrequency = VestFrequency.OnceAtEnd,
                    VestingPercent = 25
                },
                new VestingTemplateSegment
                {
                    SegmentNumber = 2,
                    PeriodicUnits = 1,
                    PeriodicUnitType = CommonDateType.Years,
                    VestFrequency = VestFrequency.OnceAtEnd,
                    VestingPercent = 25
                },
                new VestingTemplateSegment
                {
                    SegmentNumber = 3,
                    PeriodicUnits = 1,
                    PeriodicUnitType = CommonDateType.Years,
                    VestFrequency = VestFrequency.OnceAtEnd,
                    VestingPercent = 25
                },
                new VestingTemplateSegment
                {
                    SegmentNumber = 4,
                    PeriodicUnits = 1,
                    PeriodicUnitType = CommonDateType.Years,
                    VestFrequency = VestFrequency.OnceAtEnd,
                    VestingPercent = 25
                }
            };
            ApiClient.SaveVestingTemplate(vestingTemplate, false);

            PerformanceCycleShouldMatchVestingSchedule(vestingTemplateName);
        }

        [Test]
        [Priority(2)]
        public void PerformanceCycleShouldBeBasedOnVestingStartDate_TC22958()
        {
            var awardType = AwardType.PSUM;
            var awardDate = new DateTime(2017, 2, 1);
            var vestingStartDate = new DateTime(2017, 2, 15);
            var expectedVestingDates = new[] { 1, 2, 3, 4 }.Select(i => vestingStartDate.AddYears(i));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantNumber = GetNextName(),
                VestingTemplate = TestData.VestingTemplateName.FourYear25,
                SharesGranted = "1000",
                GrantDate = DiabloHelper.Date(awardDate),
                VestingStartDate = DiabloHelper.Date(vestingStartDate),
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceAward = PerformanceAwardType.Multiplier.GetDescription(),
                MetricName = "4 yr metric",
                MinimumPerfFactor = "0",
                MaximumPerfFactor = "100"
            };
            var awardId = grantManager.Create(awardType).Open().Id;

            var grantDetailsProfile = new GrantDetailsProfile(Driver, awardType.GetDescription(), awardId.ToString(), SecuredPage).Reload();
            Assert.That(grantDetailsProfile.GrantDateAsDateTime, Is.EqualTo(awardDate));
            Assert.That(grantDetailsProfile.VestingStartDateAsDateTime, Is.EqualTo(vestingStartDate));

            var grantDetailsVestingSchedule = GrantDetailsTabBar.OpenVestingSchedule();
            var vestingDates = grantDetailsVestingSchedule.GetSegments().Select(s => s.Date);
            Assert.That(vestingDates, Is.EqualTo(expectedVestingDates));

            TestCycleSegmentsMatchVestingSchedule(awardType, awardId, vestingStartDate);

            var grantDetailsPerformance = GrantDetailsTabBar.OpenPerformance();
            var cycleSegments = grantDetailsPerformance.CycleSegments.GetData();
            Assert.That(cycleSegments.AsEnumerable().Select(r => r.DateField("Vesting Date")), Is.EqualTo(expectedVestingDates));
        }

        [Test]
        [Priority(2)]
        public void PerformanceCycleShouldBeUpdatedToMatchNewVestingSchedule_TC22959()
        {
            var awardType = AwardType.PSUM;
            var awardDate = new DateTime(2017, 2, 1);
            var vestingScheduleDate = new DateTime(2017, 2, 22);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantNumber = GetNextName(),
                VestingTemplate = TestData.VestingTemplateName.FourYear25,
                SharesGranted = "1000",
                GrantDate = DiabloHelper.Date(awardDate),
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceAward = PerformanceAwardType.Multiplier.GetDescription(),
                MetricName = "4 yr metric",
            };
            var awardId = grantManager.Create(awardType).Open().Id;

            var grantDetailsVestingSchedule = new GrantDetailsVestingSchedule(Driver, awardType.GetDescription(), awardId.ToString(), SecuredPage).Reload();
            VestingScheduleMaintenanceActions.NewVestingSchedule().EnterDate(vestingScheduleDate).Save();
            var modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            foreach (var segment in modifyVestingScheduleModal.Segments)
                segment.EnterVestDate(segment.VestDateAsDateTime.AddMonths(2));
            foreach (var segment in modifyVestingScheduleModal.Segments.Take(3))
                segment.EnterShares(segment.SharesAsDecimal + 1);
            modifyVestingScheduleModal.Save();

            TestCycleSegmentsMatchVestingSchedule(awardType, awardId, awardDate);

            grantDetailsVestingSchedule = new GrantDetailsVestingSchedule(Driver, awardType.GetDescription(), awardId.ToString(), SecuredPage).Reload();
            grantDetailsVestingSchedule.ClickScheduleDate(grantDetailsVestingSchedule.ScheduleDates.Count - 1);
            VestingScheduleMaintenanceActions.DeleteAndConfirm();

            Assume.That(() =>
            {
                TestCycleSegmentsMatchVestingSchedule(awardType, awardId, awardDate);
                return true;
            }, Throws.Nothing,
            "Bug 35075:Performance cycle segments are not updated when a vesting schedule is deleted");
        }

        [Test]
        [Priority(2)]
        public void VestingDatesInPerformanceCyclesShouldMatchVestingSchedule_TC22958()
        {
            var awardType = AwardType.PSUM;
            var awardDate = new DateTime(2017, 2, 1);
            var vestingStartDate = new DateTime(2017, 2, 15);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantNumber = GetNextName(),
                VestingTemplate = TestData.VestingTemplateName.FourYear25,
                GrantDate = DiabloHelper.Date(awardDate),
                VestingStartDate = DiabloHelper.Date(vestingStartDate),
                MetricName = "metric",
            };
            var awardId = grantManager.Create(awardType).Open().Id;

            var grantDetailsVestingSchedule = new GrantDetailsVestingSchedule(Driver, awardType.GetDescription(), awardId.ToString(), SecuredPage).Reload();
            var vestingDates = grantDetailsVestingSchedule.GetSegments().Select(s => s.Date);
            var grantDetailsPerformance = GrantDetailsTabBar.OpenPerformance();
            var cycleSegments = grantDetailsPerformance.CycleSegments.GetData();

            Assume.That(cycleSegments.AsEnumerable().Select(r => r.DateField("Vesting Date")), Is.Not.EqualTo(Enumerable.Repeat(new DateTime(1, 1, 1), 4)),
                "Bug 35059:UX - Invalid vesting dates in performance segments when the vesting start date is different from the award date");

            Assert.That(cycleSegments.AsEnumerable().Select(r => r.DateField("Vesting Date")), Is.EqualTo(vestingDates));
        }

        private void PerformanceCycleShouldMatchVestingSchedule(string vestingTemplateName)
        {
            var awardType = AwardType.PSUM;
            var awardDate = new DateTime(2016, 1, 1);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantNumber = GetNextName(),
                VestingTemplate = vestingTemplateName,
                SharesGranted = "1000",
                GrantDate = DiabloHelper.Date(awardDate)
            };
            var awardId = grantManager.Create(awardType).Open().Id;

            /*var award = (IRestrictedAward)AwardFactory.CreateAward(awardType);
            award.AwardNumber = GetNextName();
            award.VestingTemplateId = vestingTemplate.Id;
            award.SharesGranted = 1000;
            award.GrantDate = new DateTime(2016, 1, 1);
            award = TestTemporaryEntities.CreateAndGetAward(award);*/

            var grantDetailsPerformance = new GrantDetailsPerformance(Driver, awardType.GetDescription(), awardId.ToString(), SecuredPage).Reload();
            Assert.That(grantDetailsPerformance.PerformanceScheduleName, Is.EqualTo(vestingTemplateName));
            TestCycleSegmentsMatchVestingSchedule(awardType, awardId, awardDate);

            var grantDetailsVestingSchedule = GrantDetailsTabBar.OpenVestingSchedule();
            var modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            var segment = modifyVestingScheduleModal.Segments.First();
            segment.EnterShares(335);
            modifyVestingScheduleModal.Save();

            TestCycleSegmentsMatchVestingSchedule(awardType, awardId, awardDate);

            grantDetailsVestingSchedule = GrantDetailsTabBar.OpenVestingSchedule();
            modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            segment = modifyVestingScheduleModal.Segments.First();
            segment.EnterVestDate(segment.VestDateAsDateTime.AddMonths(1));
            modifyVestingScheduleModal.Save();

            TestCycleSegmentsMatchVestingSchedule(awardType, awardId, awardDate);

            grantDetailsVestingSchedule = GrantDetailsTabBar.OpenVestingSchedule();
            modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            segment = modifyVestingScheduleModal.Segments[1];
            segment.EnterVestDate(segment.VestDateAsDateTime.AddMonths(1));
            modifyVestingScheduleModal.Save();

            TestCycleSegmentsMatchVestingSchedule(awardType, awardId, awardDate);

            GrantDetailsActions.SaveAndExit();

            TestCycleSegmentsMatchVestingSchedule(awardType, awardId, awardDate);
        }

        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PNQ)]
        [Priority(2)]
        public void PerformanceCycleSegmentsShouldBeUpdatedWhenChangingPerformanceCycle_TC24281(AwardType awardType)
        {
            var awardDate = new DateTime(2016, 1, 1);
            var metricName = GetNextName();

            var performanceCycle = PerformanceCycleFactory.PerformanceCycle(TestData.PlanId.OptionPlan, TestData.PlanName.OptionPlan);
            performanceCycle.CycleScheduleName = GetNextName();
            performanceCycle.PerformanceCycleSegments.Single().PerformanceMetricSegments.Single().MetricName = metricName;
            performanceCycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(performanceCycle);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantNumber = GetNextName(),
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceCycle = TestData.PerformanceCycleName.OneMonthCycle,
                GrantDate = DiabloHelper.Date(awardDate)
            };
            var awardId = grantManager.Create(awardType).Open().Id;

            var grantDetailsPerformance = new GrantDetailsPerformance(Driver, awardType.GetDescription(), awardId.ToString(), SecuredPage).Reload();
            var cycleSegment = grantDetailsPerformance.CycleSegments.GetData().Rows[0];
            Assert.That(cycleSegment.DateField("Cycle End Date"), Is.EqualTo(awardDate.AddMonths(1)));
            Assert.That(cycleSegment.StringField("Cycle Length"), Is.EqualTo("1 Month(s)"));
            var metricSegment = grantDetailsPerformance.MetricSegments.GetData().Rows[0];
            Assert.That(metricSegment.StringField("Metric Name"), Is.EqualTo(TestData.PerformanceCycleMetric.OneMonthCycle));

            var grantDetailsProfile = new GrantDetailsProfile(Driver, awardType, awardId, SecuredPage).Reload();
            grantDetailsProfile.SelectPerformanceCycle(performanceCycle.CycleScheduleName);
            grantDetailsProfile.Actions.Save();

            grantDetailsPerformance = new GrantDetailsPerformance(Driver, awardType.GetDescription(), awardId.ToString(), SecuredPage).Reload();
            cycleSegment = grantDetailsPerformance.CycleSegments.GetData().Rows[0];
            Assert.That(cycleSegment.DateField("Cycle End Date"), Is.EqualTo(awardDate.AddDays(1)));
            Assert.That(cycleSegment.StringField("Cycle Length"), Is.EqualTo("0 Day(s)"));
            metricSegment = grantDetailsPerformance.MetricSegments.GetData().Rows[0];
            Assert.That(metricSegment.StringField("Metric Name"), Is.EqualTo(metricName));
        }

        [TestCase(AwardType.PSSM)]
        [Priority(2)]
        public void PerformanceCycleLengthInWholeTimeUnits_TC33606(AwardType awardType)
        {
            var awardDate = new DateTime(2016, 1, 1);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetailsPerformance = new GrantDetailsPerformance(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage).Reload();
            var cycleRow = grantDetailsPerformance.CycleSegments.GetData().Rows[0];
            Assert.That(cycleRow.StringField("Cycle Length"), Is.EqualTo("1 Year(s)"));

            var grantDetailsVestingSchedule = new GrantDetailsVestingSchedule(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage).Reload();
            var modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            modifyVestingScheduleModal.Segments.Single().EnterVestDate(awardDate.AddYears(5));
            modifyVestingScheduleModal.Save();

            grantDetailsPerformance = new GrantDetailsPerformance(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage).Reload();
            cycleRow = grantDetailsPerformance.CycleSegments.GetData().Rows[0];
            Assert.That(cycleRow.StringField("Cycle Length"), Is.EqualTo("5 Year(s)"));

            grantDetailsVestingSchedule = new GrantDetailsVestingSchedule(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage).Reload();
            modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            var newVestingDate = awardDate.AddYears(4).AddDays(15);
            modifyVestingScheduleModal.Segments.Single().EnterVestDate(newVestingDate);
            modifyVestingScheduleModal.Save();

            grantDetailsPerformance = new GrantDetailsPerformance(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage).Reload();
            cycleRow = grantDetailsPerformance.CycleSegments.GetData().Rows[0];
            var daysBeforeVesting = (newVestingDate - awardDate).TotalDays - 1;
            Assert.That(cycleRow.StringField("Cycle Length"), Is.EqualTo($"{daysBeforeVesting} Day(s)"));
        }

        [Category(TestCategory.SelfTest)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.CPSUB)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.PSSM)]
        public void TestCycleEndDayOnEveryDayOfYear(AwardType awardType)
        {
            string awardNumberPrefix = GetNextName();

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            Assert.Multiple(() =>
            {
                for (int day = 0; day <= 365; ++day)
                {
                    var awardDate = new DateTime(2016, 1, 1).AddDays(day);
                    var award = AwardFactory.CreateAward(awardType, equityHolder.Id, vestingTemplateId: TestData.VestingTemplateId.OneMonth, awardDate: awardDate);
                    award.AwardNumber = $"{awardNumberPrefix}_day_{day + 1}";
                    award = TestTemporaryEntities.CreateAndGetAward(award, true);
                    Assert.That(((IPerformanceAward)award).PerformanceCycleSegments.Single().CycleEndDate, Is.EqualTo(award.VestingStopDate), $"Award date: {awardDate}");
                }
            });
        }

        private void TestCycleSegmentsMatchVestingSchedule(AwardType awardType, int awardId, DateTime vestingStartDate)
        {
            var grantDetailsVestingSchedule = new GrantDetailsVestingSchedule(Driver, awardType.GetDescription(), awardId.ToString(), SecuredPage).Load();
            grantDetailsVestingSchedule.ClickScheduleDate(grantDetailsVestingSchedule.ScheduleDates.Count - 1);
            var vestSegments = grantDetailsVestingSchedule.GetSegments();
            var expectedCycleStartDates = new[] { vestingStartDate.AddDays(1) }.
                Concat(vestSegments.Take(vestSegments.Count - 1).Select(s => s.Date.AddDays(1)));
            var expectedCycleEndDates = vestSegments.Select(s => s.Date);
            var expectedCycleShares = vestSegments.Select(s => s.SharesAsDecimal);

            var grantDetailsPerformance = GrantDetailsTabBar.OpenPerformance();
            var cycleSegments = grantDetailsPerformance.CycleSegments.GetData();
            Assert.That(cycleSegments.AsEnumerable().Select(r => r.DateField("Cycle Begin Date")), Is.EqualTo(expectedCycleStartDates));
            Assert.That(cycleSegments.AsEnumerable().Select(r => r.DateField("Cycle End Date")), Is.EqualTo(expectedCycleEndDates));
            Assert.That(cycleSegments.AsEnumerable().Select(r => r.DecimalField("Cycle Target Shares")), Is.EqualTo(expectedCycleShares));
        }

        [Test]
        [Priority(1)]
        public void PerformanceScheduleFieldShouldBeEditableEvenWhenGrantActionStatusIsAccepted_TC29093()
        {
            var cycle = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(cycle);

            var cycle2 = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle2.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(cycle2);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grantPackageCode = LookupFactory.CreateLookup(LookupCategory.GrantPackageCode, GetNextName(), GetNextName());
            grantPackageCode.Id = TestTemporaryEntities.CreateLookup(grantPackageCode);

            var award = AwardFactory.CreatePNQ(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, cycle.Id, DateTime.Today.AddYears(-4));
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = grantPackageCode.Value;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            // Test that Performance Cycle is an editable field
            grantDetailsProfile.Load();
            Assert.True(grantDetailsProfile.PerformanceCycleEnabled);

            // Bank shares
            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.PerformanceBanking(award.AwardNumber, 100);

            // Test that Performance Cycle is not editable
            grantDetailsProfile.Load();
            Assert.False(grantDetailsProfile.PerformanceCycleEnabled);

            // Transactions -> Banking events -> Delete transactions
            BankingCycleEvents.Load();
            BankingCycleEvents.Grid.FilterBy(EquityTransactionsList.Column.GrantNumber, award.AwardNumber);
            var numberOfEvents = BankingCycleEvents.Grid.SelectAllWhereEquals(EquityTransactionsList.Column.GrantNumber, award.AwardNumber);
            Assert.That(numberOfEvents, Is.EqualTo(1));
            BankingCycleEventsActions.DeleteSelectedAndConfirm();

            // Test that Performance Cycle is editable
            grantDetailsProfile.Load();
            Assert.True(grantDetailsProfile.PerformanceCycleEnabled);

            // Change Grant Action Status to Accepted -> Save OK
            //grantDetailsProfile.SelectGrantActionSetup(GrantActionSetup.AcceptanceEnforced);
            grantDetailsProfile.SelectGrantActionStatus(GrantActionStatus.Accepted);
            GrantDetailsActions.Save();

            // Change Performance Cycle -> Save OK
            grantDetailsProfile.Load();
            grantDetailsProfile.SelectPerformanceCycle(cycle2.CycleScheduleName);
            grantDetailsProfile.Actions.Save();
        }

        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.CPSUB)]
        public void PerformanceAccountingEffectiveDateDialog_TC42641(AwardType awardType)
        {
            var awardDate = DateTime.Today.AddYears(-2);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, TestData.PerformanceCycleId.OneYearCycle, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (awardType.IsBankingModel())
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 100);
                if (awardType == AwardType.PNQ)
                    ProcessPerformanceEvents.Load().PerformanceNqVesting(award.AwardNumber);
                else if (awardType == AwardType.CPSUB)
                    ProcessPerformanceEvents.Load().CpsuPayoutWithReleaseBanking(award.AwardNumber);
                else
                    ProcessPerformanceEvents.Load().VestWithReleaseBanking(award.AwardNumber);
            }
            else
                ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, 100);

            var grantDetailsPerformance = new GrantDetailsPerformance(Driver, awardType, award.Id, SecuredPage).Reload();

            var modal = grantDetailsPerformance.CycleSegmentRows[0].ClickAndConfirm();
            modal.EnterAccountEffectiveDate(award.VestingStopDate.Value.AddDays(-1));
            var alert = modal.SaveExpectingAlert();
            Assert.That(alert.MessageText, Does.StartWith("Accounting Effective Date should be greater than or equal to Vest Date."));

            alert.Close();
            var newAccountingEffectiveDate = award.VestingStopDate.Value.AddDays(15);
            modal.EnterAccountEffectiveDate(newAccountingEffectiveDate);
            modal.Save();
            Assert.That(grantDetailsPerformance.CycleSegmentRows[0].AccountingEffectiveDate, Is.EqualTo(newAccountingEffectiveDate));
        }

        [Test]
        public void RevertingAccountingEffectiveDateToVestingDate_TC42822()
        {
            var awardDate = DateTime.SpecifyKind(DateTime.Today.AddYears(-2), DateTimeKind.Unspecified);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreatePSUM(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var vestingDate = award.VestingStopDate.Value;

            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, 50);

            var grantDetailsPerformance = new GrantDetailsPerformance(Driver, award.AwardType, award.Id, SecuredPage).Reload();
            var modal = grantDetailsPerformance.CycleSegmentRows[0].ClickAndConfirm();
            modal.EnterAccountEffectiveDate(vestingDate);
            modal.Save();
            Assert.That(grantDetailsPerformance.CycleSegmentRows[0].AccountingEffectiveDate, Is.EqualTo(vestingDate));
        }

        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.CPSUB)]
        public void DontShowAccountingEffectiveDateDialogBeforeVestingEvent(AwardType awardType)
        {
            var award = AwardFactory.CreateAward(awardType, FixtureEntityBin.EquityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, TestData.PerformanceCycleId.OneYearCycle, DateTime.Today.AddYears(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetailsPerformance = new GrantDetailsPerformance(Driver, awardType, award.Id, SecuredPage).Reload();
            Assert.That(grantDetailsPerformance.CycleSegmentRows[0].AccountingEffectiveDate, Is.Null);

            Assert.That(
                () => grantDetailsPerformance.CycleSegmentRows[0].ClickExpectingDialog(),
                Throws.TypeOf<LoadableComponentException>().And.InnerException.TypeOf<WebDriverTimeoutException>());
        }
    }
}
