using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class DividendEquivalentUnits : BaseDiabloTest
    {
        private StockIncentivePlan plan;
        private EquityHolder equityHolder;
        private DividendEquivalents dividendEquivalents;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var securityId = TestData.SecurityId.OptionShares;
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, securityId);
            plan.PlanName = nameof(DividendEquivalentUnits) + "_" + StaticRandom.GetString();
            plan.DividendEquivalentConfigurations = new List<DividendEquivalentConfiguration>
            {
                GetConfiguration(AwardType.CPSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule),
                GetConfiguration(AwardType.CRSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule),
                GetConfiguration(AwardType.PSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule),
                GetConfiguration(AwardType.RSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule),
            };

            plan.ReserveShares = new List<ReserveShares> { new ReserveShares { Shares = 1000000, AsOfDate = new DateTime(2001, 1, 1), Comment = nameof(DividendEquivalentUnits) } };
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);
            dividendEquivalents = new DividendEquivalents(Driver, plan.Id.ToString(), SecuredPage);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        private DividendEquivalentConfiguration GetConfiguration(AwardType awardType, DividendEquivalentType deType, DividendEquivalentVestingMethod deVestingMethod)
        {
            return new DividendEquivalentConfiguration()
            {
                AwardType = awardType,
                DividendEquivalentType = deType,
                DividendEquivalentVestingMethod = deVestingMethod,
            };
        }

        [Test]
        [Priority(2)]
        public void CreatingCashDEForSingleAward_TC19618()
        {
            var grantDate = DateTime.Now.AddMonths(-6);
            var recordDate = grantDate.AddMonths(3);
            var paymentIssueDate = recordDate.AddDays(15);
            var cashPaymentAmountPerUnit = 0.25m;
            var deuName = GetNextName();

            var award1 = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, grantDate);
            award1.AwardNumber = GetNextName();
            award1 = TestTemporaryEntities.CreateAndGetAward(award1, true);

            var award2 = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, grantDate);
            award2.AwardNumber = GetNextName();
            award2 = TestTemporaryEntities.CreateAndGetAward(award2, true);

            NewDividend.Load();
            var preview = NewDividend.CreateCashDeu(deuName, recordDate, paymentIssueDate, cashPaymentAmountPerUnit, false);
            preview.Grid.FilterReset(NewDividendPreview.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(preview.Grid.GetColumn(NewDividendPreview.Column.GrantNumber), Is.SupersetOf(new[] { award1.AwardNumber, award2.AwardNumber }));
            preview.Grid.SelectWhere(award1.AwardNumber, NewDividendPreview.Column.GrantNumber);
            var summaryPage = preview.Actions.ProcessSelected();

            summaryPage.Grid.FilterReset(DividendsAndDeusSummary.Column.DivDeIdentifier, deuName);
            var detailPage = summaryPage.OpenFirst();

            Assert.That(detailPage.Grid.GetColumn(NewDividendPreview.Column.GrantNumber), Is.EquivalentTo(new[] { award1.AwardNumber }));
        }

        [Priority(2)]
        [TestCase(19619, DividendEquivalentType.Cash, false)]
        [TestCase(19620, DividendEquivalentType.Cash, true)]
        [TestCase(19621, DividendEquivalentType.Stock, false)]
        [TestCase(19622, DividendEquivalentType.Stock, true)]
        public void CalculateDEonVestedNoCashPaymentAmount(int TC, DividendEquivalentType DividendEquivalentType, bool isVestedOnly)
        {
            var objectName = GetNextName();
            var grantDate = DateTime.Now.AddMonths(-6);
            var recordDate = grantDate.AddMonths(3);
            var paymentIssueDate = recordDate.AddDays(15);
            var cashPaymentAmountPerUnit = 0.25m;

            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, grantDate);
            award.SharesGranted = 400;
            award.AwardNumber = objectName;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            NewDividend.Load();
            NewDividendPreview details = DividendEquivalentType == DividendEquivalentType.Cash ?
                NewDividend.CreateCashDeu(objectName, recordDate, paymentIssueDate, cashPaymentAmountPerUnit, isVestedOnly) :
                NewDividend.CreateStockDeu(objectName, recordDate, paymentIssueDate, cashPaymentAmountPerUnit, 50, isVestedOnly);

            var sharesUnitsHeldSum = details.Grid.GetColumn(NewDividendPreview.Column.SharesUnitsHeld).Sum(s => decimal.Parse(s));
            var actualCashPerShareAsDecimal = details.CashPerShareAsDecimal;
            Assert.That(actualCashPerShareAsDecimal, Is.EqualTo(cashPaymentAmountPerUnit));

            details.Grid.FilterBy(NewDividendPreview.Column.GrantNumber, award.AwardNumber);

            if (isVestedOnly && DividendEquivalentType == DividendEquivalentType.Cash)
            {
                Assert.That(details.Grid.Count, Is.Zero);
            }
            else
            {
                Assert.That(details.Grid.Count, Is.EqualTo(1));
                var actualTotalSharesOrrUnitHeld = details.TotalSharesUnitsHeldAsDecimal;

                Assume.That(actualTotalSharesOrrUnitHeld, Is.GreaterThanOrEqualTo(sharesUnitsHeldSum),
                    "The Shares column doesn't show fractional shares");
                Assert.That(actualTotalSharesOrrUnitHeld, Is.GreaterThanOrEqualTo(sharesUnitsHeldSum - details.Grid.Count));

                if (DividendEquivalentType == DividendEquivalentType.Stock)
                {
                    Assert.That(details.TotalCashValueAsDecimal, Is.EqualTo(actualTotalSharesOrrUnitHeld * actualCashPerShareAsDecimal).Within(actualCashPerShareAsDecimal));
                    Assume.That(details.TotalCashValueAsDecimal, Is.EqualTo(actualTotalSharesOrrUnitHeld * actualCashPerShareAsDecimal).Within(0.01),
                        "The Total Shares field doesn't show fractional shares when previewing a stock-settled DEU");
                }
                else
                    Assert.That(details.TotalCashValueAsDecimal, Is.EqualTo(actualTotalSharesOrrUnitHeld * actualCashPerShareAsDecimal).Within(0.01));

                var row = details.Grid.GetRow(0);
                var calculationPrice = row[NewDividendPreview.Column.CalculationPrice];
                var sharesUnitsHeld = row[NewDividendPreview.Column.SharesUnitsHeld];
                var cashValue = row[NewDividendPreview.Column.CashValue];
                var divDeShares = row[NewDividendPreview.Column.DivDeShares];

                Assert.That(decimal.Parse(row[NewDividendPreview.Column.SharesUnitsHeld]), Is.EqualTo(award.SharesGranted));

                if (DividendEquivalentType == DividendEquivalentType.Cash)
                {
                    Assert.That(row[NewDividendPreview.Column.DivDeShares], Is.EqualTo("0"));
                }
                else
                {
                    var calculationPriceAsDecimal = decimal.Parse(calculationPrice);
                    var cashValueAsDecimal = decimal.Parse(cashValue);
                    var divDeSharesAsInt = int.Parse(divDeShares);
                    Assert.That(divDeSharesAsInt, Is.EqualTo(cashValueAsDecimal / calculationPriceAsDecimal));
                }
            }
        }

        [Priority(1)]
        [TestCase(30487, "GrantType")]
        [TestCase(30488, "Plan")]
        public void DeuSharesPaidEqualToCashPerShareDividedByCalculationPrice(int TC, string option)
        {
            var identifier = GetNextName();
            var awardDate = DateTime.Now.AddMonths(-6);
            var recordDate = awardDate.AddMonths(3);
            var paymentIssueDate = recordDate.AddDays(15);
            var amountPerUnit = 0.1m;
            var fmv = 5m;

            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var page = NewDividend.Load();
            page.EnterIdentifier(identifier);
            page.EnterRecordDate(recordDate);
            page.EnterPaymentIssueDate(paymentIssueDate);
            page.TypeDeu.Select();

            if (option == "GrantType") page.SelectDeuGrantType("RSU");
            if (option == "Plan") page.SelectDeuPlan(plan.PlanName);

            page.SelectDeuStockPaymentMethodAndDismissWarning();
            page.EnterAmount(amountPerUnit);
            page.EnterFmvForExerciseDate(fmv);
            var details = NewDividendActions.PreviewDividendDeuCreation();
            details.Grid.FilterReset(NewDividendPreview.Column.GrantNumber, award.AwardNumber);

            var row = details.Grid.GetRow(0);

            var sharesUnitsHeld = row[NewDividendPreview.Column.SharesUnitsHeld];
            var divDeShares = row[NewDividendPreview.Column.DivDeShares];
            var calculationPrice = row[NewDividendPreview.Column.CalculationPrice];
            var cashValue = row[NewDividendPreview.Column.CashValue];

            var sharesUnitsHeldAsInt = int.Parse(sharesUnitsHeld);
            var divDeSharesAsInt = int.Parse(divDeShares);
            var calculationPriceAsDecimal = decimal.Parse(calculationPrice);
            var cashValueAsDecimal = decimal.Parse(cashValue);

            Assert.That(details.CashPerShareAsDecimal, Is.EqualTo(amountPerUnit));
            Assert.That(calculationPriceAsDecimal, Is.EqualTo(fmv));
            Assert.That(cashValueAsDecimal, Is.EqualTo(sharesUnitsHeldAsInt * amountPerUnit));
            Assert.That(divDeSharesAsInt, Is.EqualTo(cashValueAsDecimal / calculationPriceAsDecimal));
        }

        [Test]
        [Priority(2)]
        public void ChangingDeuVestingScheduleAfterTaxEvent_TC30319()
        {
            var grantDate = DateTime.Now.AddYears(-5);
            var deuName = GetNextName();

            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, grantDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            NewDividend.Load();
            var preview = NewDividend.CreateStockDeu(deuName, grantDate.AddMonths(1), grantDate.AddMonths(1), 3, 20, false);
            preview.Grid.FilterBy(NewDividendPreview.Column.GrantNumber, award.AwardNumber);
            preview.Grid.SelectWhere(award.AwardNumber, NewDividendPreview.Column.GrantNumber);
            preview.Actions.ProcessSelected();

            var awardTransactionsPage = new GrantDetailsTransactions(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var vestingScheduleModal = awardTransactionsPage.OpenDividendEquivalentVestingSchedule(0);

            Assert.That(vestingScheduleModal.Segments, Has.Exactly(4).Items);
            Assert.That(vestingScheduleModal.Segments.Select(s => s.SharesReadOnly), Is.All.False);

            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.SelectEventType(RsEventTypes.VestWithRelease);
            ProcessRsEventsPage.EnterGrantNumber(award.AwardNumber);
            ProcessRsEventsPage.SetVestDateRanges(grantDate, grantDate.AddMonths(30));
            ProcessRsEventsPage.ViewRecords();
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(2));
            ProcessRsEventsPage.ProcessAllRecords();

            awardTransactionsPage.Load();
            vestingScheduleModal = awardTransactionsPage.OpenDividendEquivalentVestingSchedule(0);

            Assert.That(vestingScheduleModal.Segments.Select(s => s.SharesReadOnly), Is.EqualTo(new[] { true, true, false, false }));
        }

        [TestCase(34355, false, false)]
        [TestCase(34355, false, true)]
        [TestCase(36066, true, false)]
        [TestCase(36066, true, true)]
        [Priority(1)]
        public void DeuAcceleration(int tc, bool deuAfterFirstTranche, bool createDeBeforeTermination)
        {
            var hireDate = new DateTime(2015, 12, 1);
            var grantDate = new DateTime(2016, 8, 1);
            var terminationDate = new DateTime(2018, 7, 31);
            var termReason = TermReason.Voluntary;
            var deuName = GetNextName();
            var sharesGranted = 1000;

            DateTime recordDate;
            DateTime paymentDate;
            int expectedUnvestedShares;
            if (deuAfterFirstTranche)
            {
                recordDate = new DateTime(2017, 7, 5);
                paymentDate = new DateTime(2017, 7, 25);
                expectedUnvestedShares = sharesGranted;
            }
            else
            {
                recordDate = new DateTime(2018, 7, 5);
                paymentDate = new DateTime(2018, 7, 25);
                expectedUnvestedShares = sharesGranted * 3 / 4;
            }

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.AsOfDate = hireDate;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an RSU that accelerates on termination
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, grantDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetTerminationOverride(TerminationType.Voluntary, TerminationAction.Accelerate, TerminationExercisePeriod.Days, 1);
            ApiClient.UpdateAward(award);

            // Process 1 of 4 tranches
            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.SelectEventType(RsEventTypes.VestWithRelease);
            ProcessRsEventsPage.EnterGrantNumber(award.AwardNumber);
            ProcessRsEventsPage.SetVestDateRanges(grantDate, grantDate.AddMonths(18));
            ProcessRsEventsPage.ViewRecords();
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(1));
            ProcessRsEventsPage.ProcessAllRecords();

            // Preview a DEU and check the number of shares
            NewDividend.Load();
            var preview = NewDividend.CreateCashDeu(deuName, recordDate, paymentDate, 0.5m, false);
            preview.Grid.FilterBy(NewDividendPreview.Column.GrantNumber, award.AwardNumber);
            Assert.That(preview.Grid.Count, Is.EqualTo(1));
            Assert.That(preview.Grid.GetData().Rows[0].DecimalField(NewDividendPreview.Column.SharesUnitsHeld), Is.EqualTo(expectedUnvestedShares));

            if (createDeBeforeTermination)
            {
                // Process the DEU
                preview.Grid.SelectAll();
                preview.Actions.ProcessSelected();

                // Terminate the participant
                var participantPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();
                participantPage.Terminate(terminationDate, termReason);
            }
            else
            {
                // Terminate the participant
                var participantPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();
                participantPage.Terminate(terminationDate, termReason);

                // Create a DEU
                NewDividend.Load();
                preview = NewDividend.CreateCashDeu(deuName, recordDate, paymentDate, 0.5m, false);
                preview.Grid.FilterBy(NewDividendPreview.Column.GrantNumber, award.AwardNumber);
                Assert.That(preview.Grid.Count, Is.EqualTo(1));
                preview.Grid.SelectAll();
                preview.Actions.ProcessSelected();
            }

            // Find the DEU on the event transactions page and make sure its vesting has been accelerated
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var unvestedShares = awardTransactionsPage.DividendEquivalentsGrid.GetData().Rows[0].DecimalField("Unvested Award Shares on Record Date");
            Assert.That(unvestedShares, Is.EqualTo(expectedUnvestedShares));
            var vestingScheduleModal = awardTransactionsPage.OpenDividendEquivalentVestingSchedule(0);
            Assert.That(vestingScheduleModal.Segments.Select(s => s.SharesReadOnly), Is.EqualTo(new[] { true, false }));
            Assert.That(vestingScheduleModal.Segments.Select(s => s.VestDateAsDateTime), Is.EqualTo(new[] { award.VestingSchedules.Last().VestingSegments[0].VestDate, terminationDate }));
        }

        [Test] // Bug 32466
        public void StockDeuPartialAcceleration()
        {
            var grantDate = new DateTime(2016, 8, 1);
            var newThirdTrancheDate = grantDate.AddMonths(27);
            var deuName = GetNextName();
            var sharesGranted = 1000;
            var deuAmount = 0.5m;
            var deuFmv = 25;
            var recordDate = new DateTime(2017, 7, 5);
            var paymentDate = new DateTime(2017, 7, 25);
            var expectedTotalDeus = sharesGranted * deuAmount / deuFmv;

            // Create a plan with "Remaining Schedule" as the DEU vesting method
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.SetDividendEquivalentConfiguration(AwardType.RSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an RSU award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, grantDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process 1 of 4 tranches
            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.SelectEventType(RsEventTypes.VestWithRelease);
            ProcessRsEventsPage.EnterGrantNumber(award.AwardNumber);
            ProcessRsEventsPage.SetVestDateRanges(grantDate, grantDate.AddMonths(18));
            ProcessRsEventsPage.ViewRecords();
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(1));
            ProcessRsEventsPage.ProcessAllRecords();

            // Create a DEU
            NewDividend.Load();
            var preview = NewDividend.CreateStockDeu(deuName, recordDate, paymentDate, deuAmount, deuFmv, false);
            preview.ProcessAward(award.AwardNumber);

            // Find the DEU on the event transactions page and check it's vesting schedule
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var vestingScheduleModal = awardTransactionsPage.OpenDividendEquivalentVestingSchedule(0);
            Assert.That(vestingScheduleModal.Segments.Select(s => s.SharesAsDecimal), Is.EqualTo(Enumerable.Repeat(expectedTotalDeus / 4, 4)));
            vestingScheduleModal.Exit();

            // Partially accelerate the third tranche
            GrantDetailsTabBar.OpenVestingSchedule();
            var modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            modifyVestingScheduleModal.Segments[2].EnterVestDate(newThirdTrancheDate);
            modifyVestingScheduleModal.Segments[2].EnterShares(400);
            modifyVestingScheduleModal.Save();

            // Open the DEU vesting schedule again and make sure it reflects the new award vesting schedule
            awardTransactionsPage = GrantDetailsTabBar.OpenTransactions();
            awardTransactionsPage.DividendEquivalentsGrid.ClickRow(0);
            vestingScheduleModal = new DividendEquivalentVestingScheduleModal(Driver).Load();
            Assert.That(vestingScheduleModal.Segments[2].VestDateAsDateTime, Is.EqualTo(newThirdTrancheDate));
            Assert.That(vestingScheduleModal.Segments.Select(s => s.SharesAsDecimal), Is.EqualTo(new[] {
                expectedTotalDeus * 0.25m,
                expectedTotalDeus * 0.25m,
                expectedTotalDeus * 0.4m,
                expectedTotalDeus * 0.1m,
            }));
            vestingScheduleModal.Exit();
        }

        [Test]
        [Category(TestCategory.Unstable)]
        [Priority(2)]
        public void ChangingVestingWithWithRemainingSchedule_TC34788()
        {
            var grantDate = new DateTime(2016, 8, 1);
            var sharesGranted = 1000;
            var expectedUnvestedShares = sharesGranted * 3 / 4;
            var fmv = 100;

            var newVestingAsOfDate = new DateTime(2017, 7, 31);
            var newVestingDates = new[]
            {
                new DateTime(2017, 9, 1),
                new DateTime(2018, 8, 1),
                new DateTime(2019, 10, 1),
                new DateTime(2020, 8, 1)
            };
            var newVestingShares = new[] { 250, 250, 400, 100 };

            var recordDate = new DateTime(2017, 6, 1);
            var paymentDate = new DateTime(2017, 6, 15);
            var deuAmount = 0.5m;
            var deuName = GetNextName();

            // Create a plan with "Remaining Schedule" as the DEU vesting method
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.SetDividendEquivalentConfiguration(AwardType.RSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create an RSU with 4 tranches
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, grantDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a DEU
            NewDividend.Load();
            var preview = NewDividend.CreateStockDeu(deuName, recordDate, paymentDate, deuAmount, fmv, false);
            preview.Grid.FilterBy(NewDividendPreview.Column.GrantNumber, award.AwardNumber);
            Assert.That(preview.Grid.Count, Is.EqualTo(1));
            Assert.That(preview.Grid.GetData().Rows[0].DecimalField(NewDividendPreview.Column.SharesUnitsHeld), Is.EqualTo(sharesGranted));
            Assert.That(preview.Grid.GetData().Rows[0].DecimalField(NewDividendPreview.Column.DivDeShares), Is.EqualTo(sharesGranted * deuAmount / fmv));
            preview.Grid.SelectAll();
            preview.Actions.ProcessSelected();

            // The numbers of DE shares must be 0, 0, 2, 3
            // TODO: The actual numbers are 1, 1, 1, 2
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var deVestingScheduleModal = awardTransactionsPage.OpenDividendEquivalentVestingSchedule(0);
            Assert.That(deVestingScheduleModal.Segments.Select(s => s.SharesAsDecimal), Is.EqualTo(new[] { 0, 0, 2, 3 }));
            deVestingScheduleModal.Exit();

            // Modify vesting schedule
            var awardVestingSchedulePage = GrantDetailsTabBar.OpenVestingSchedule();
            var newVestingScheduleModal = VestingScheduleMaintenanceActions.NewVestingSchedule();
            newVestingScheduleModal.EnterDate(newVestingAsOfDate);
            newVestingScheduleModal.Save();

            var modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            modifyVestingScheduleModal.Segments[0].EnterVestDate(newVestingDates[0]);
            modifyVestingScheduleModal.Segments[0].EnterShares(newVestingShares[0]);
            modifyVestingScheduleModal.Segments[1].EnterVestDate(newVestingDates[1]);
            modifyVestingScheduleModal.Segments[1].EnterShares(newVestingShares[1]);
            modifyVestingScheduleModal.Segments[2].EnterVestDate(newVestingDates[2]);
            modifyVestingScheduleModal.Segments[2].EnterShares(newVestingShares[2]);
            modifyVestingScheduleModal.Segments[3].EnterVestDate(newVestingDates[3]);
            modifyVestingScheduleModal.Save();

            // The numbers of DE shares must be 1, 1, 1, 3
            awardTransactionsPage = GrantDetailsTabBar.OpenTransactions();
            deVestingScheduleModal = awardTransactionsPage.OpenDividendEquivalentVestingSchedule(0);
            deVestingScheduleModal.SelectAsOfDate(newVestingAsOfDate);
            Assert.That(deVestingScheduleModal.Segments.Select(s => s.SharesAsDecimal), Is.EqualTo(new[] { 1, 1, 1, 3 }));
            deVestingScheduleModal.Exit();
        }

        [Test]
        [Priority(2)]
        public void MultipleDeusWithRemainingSchedule_TC34773()
        {
            var grantDate = new DateTime(2016, 8, 1);
            var sharesGranted = 1000;
            var expectedUnvestedShares = sharesGranted * 3 / 4;
            var fmv = 100;

            var recordDate1 = new DateTime(2016, 9, 1);
            var paymentDate1 = new DateTime(2016, 9, 15);
            var deuAmount1 = 0.5m;
            var deuName1 = GetNextName();

            var recordDate2 = new DateTime(2017, 7, 1);
            var paymentDate2 = new DateTime(2017, 7, 15);
            var deuAmount2 = 0.6m;
            var deuName2 = GetNextName();

            var newVestingScheduleDate = new DateTime(2017, 7, 31);

            // Create a plan with "Remaining Schedule" as the DEU vesting method
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.SetDividendEquivalentConfiguration(AwardType.RSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.RemainingSchedule);
            var deRoundingRule = plan.RoundingRuleDefinitions.Single(d =>
                d.RoundingCategory == RoundingCategory.ShareCalculation &&
                d.RoundingPurpose == "Dividend Equivalent Shares");
            deRoundingRule.RoundingRule = RoundingRule.Up;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create an RSU with 4 tranches
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, grantDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process 2 of 4 tranches
            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.SelectEventType(RsEventTypes.VestWithRelease);
            ProcessRsEventsPage.EnterGrantNumber(award.AwardNumber);
            ProcessRsEventsPage.SetVestDateRanges(grantDate, award.VestingStartDate.AddMonths(30));
            ProcessRsEventsPage.ViewRecords();
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(2));
            ProcessRsEventsPage.ProcessAllRecords();

            // Create the first DEU
            NewDividend.Load();
            var preview = NewDividend.CreateStockDeu(deuName1, recordDate1, paymentDate1, deuAmount1, fmv, false);
            preview.Grid.FilterBy(NewDividendPreview.Column.GrantNumber, award.AwardNumber);
            Assert.That(preview.Grid.Count, Is.EqualTo(1));
            Assert.That(preview.Grid.GetData().Rows[0].DecimalField(NewDividendPreview.Column.SharesUnitsHeld), Is.EqualTo(sharesGranted));
            Assert.That(preview.Grid.GetData().Rows[0].DecimalField(NewDividendPreview.Column.DivDeShares), Is.EqualTo(sharesGranted * deuAmount1 / fmv));
            preview.Grid.SelectAll();
            preview.Actions.ProcessSelected();

            // The numbers of DE shares must be 0, 0, 2, 3
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var deVestingScheduleModal = awardTransactionsPage.OpenDividendEquivalentVestingSchedule(0);
            Assert.That(deVestingScheduleModal.Segments.Select(s => s.SharesAsDecimal), Is.EqualTo(new[] { 0, 0, 2, 3 }));

            // Create the second DEU
            NewDividend.Load();
            preview = NewDividend.CreateStockDeu(deuName2, recordDate2, paymentDate2, deuAmount2, fmv, false);
            preview.Grid.FilterBy(NewDividendPreview.Column.GrantNumber, award.AwardNumber);
            Assert.That(preview.Grid.Count, Is.EqualTo(1));
            Assert.That(preview.Grid.GetData().Rows[0].DecimalField(NewDividendPreview.Column.SharesUnitsHeld), Is.EqualTo(sharesGranted + sharesGranted * deuAmount1 / fmv));
            Assert.That(preview.Grid.GetData().Rows[0].DecimalField(NewDividendPreview.Column.DivDeShares), Is.EqualTo(Math.Ceiling((sharesGranted + sharesGranted * deuAmount1 / fmv) * deuAmount2 / fmv)));
            preview.Grid.SelectAll();
            preview.Actions.ProcessSelected();

            // The numbers of DE shares must be 0, 0, 5, 2
            awardTransactionsPage.Load();
            deVestingScheduleModal = awardTransactionsPage.OpenDividendEquivalentVestingSchedule(1);
            Assert.That(deVestingScheduleModal.Segments.Select(s => s.SharesAsDecimal), Is.EqualTo(new[] { 0, 0, 3, 4 }));
            deVestingScheduleModal.Exit();

            // Delete the two release transactions
            Driver.ScrollToTop();
            awardTransactionsPage.TaxableEventsGrid.SelectAll();
            awardTransactionsPage.DeleteTaxableEventsAndConfirm();

            // Check that the DEU vesting schedules hasn't changed
            deVestingScheduleModal = awardTransactionsPage.OpenDividendEquivalentVestingSchedule(0);
            Assert.That(deVestingScheduleModal.Segments.Select(s => s.SharesAsDecimal), Is.EqualTo(new[] { 0, 0, 2, 3 }));
            deVestingScheduleModal.Exit();

            deVestingScheduleModal = awardTransactionsPage.OpenDividendEquivalentVestingSchedule(1);
            Assert.That(deVestingScheduleModal.Segments.Select(s => s.SharesAsDecimal), Is.EqualTo(new[] { 0, 0, 3, 4 }));
            deVestingScheduleModal.Exit();

            // Modify the award's vesting schedule
            var awardVestingSchedulePage = new GrantDetailsVestingSchedule(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var newVestingScheduleModal = VestingScheduleMaintenanceActions.NewVestingSchedule();
            newVestingScheduleModal.EnterDate(newVestingScheduleDate);
            newVestingScheduleModal.Save();
            var modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            modifyVestingScheduleModal.Segments[0].EnterShares(250).EnterVestDate(new DateTime(2017, 9, 1));
            modifyVestingScheduleModal.Segments[1].EnterShares(250).EnterVestDate(new DateTime(2018, 8, 1));
            modifyVestingScheduleModal.Segments[2].EnterShares(400).EnterVestDate(new DateTime(2019, 10, 1));
            modifyVestingScheduleModal.Segments[3].EnterVestDate(new DateTime(2020, 8, 1));
            try
            {
                modifyVestingScheduleModal.Save();
            }
            catch(LoadableComponentException)
            {
                Assert.Inconclusive("Bug 38535: UX - DEU Tranche shares and Error While Saving");
            }

            // Check the new DEU vesting schedule
            awardTransactionsPage.Load();
            deVestingScheduleModal = awardTransactionsPage.OpenDividendEquivalentVestingSchedule(0);
            Assert.That(deVestingScheduleModal.Segments.Select(s => s.SharesAsDecimal), Is.EqualTo(new[] { 1, 1, 1, 3 }));
            deVestingScheduleModal.Exit();
        }
    }
}
