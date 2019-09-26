using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Equityholders.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Components;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class CancellationDialog : BaseDiabloTest
    {
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            FixtureEntityBin.Plan.BusinessObject.SetDividendEquivalentConfiguration(AwardType.RSU, DividendEquivalentType.EitherCashOrStock, DividendEquivalentVestingMethod.EntireSchedule);
            ApiClient.UpdatePlan(FixtureEntityBin.Plan.BusinessObject);
        }

        [Priority(3)]
        [TestCase(16680, AwardType.ISO, "Four Year 25%", SharesVestedAtCancellation.None, false)]
        [TestCase(16688, AwardType.NQSO, "Four Year 25%", SharesVestedAtCancellation.None, false)]
        [TestCase(16704, AwardType.SSAR, "Four Year 25%", SharesVestedAtCancellation.None, false)]
        [TestCase(16696, AwardType.CSAR, "Four Year 25%", SharesVestedAtCancellation.None, false)]
        [TestCase(16768, AwardType.PNQ, "Four Year 25%", SharesVestedAtCancellation.None, false)]
        [TestCase(16728, AwardType.RSU, "Four Year 25%", SharesVestedAtCancellation.None, false)]
        [TestCase(16712, AwardType.RSA, "Four Year 25%", SharesVestedAtCancellation.None, false)]
        [TestCase(16720, AwardType.RSP, "Four Year 25%", SharesVestedAtCancellation.None, false)]
        [TestCase(16736, AwardType.CRSU, "Four Year 25%", SharesVestedAtCancellation.None, false)]
        [TestCase(16760, AwardType.CPSUM, "Cliff Vesting After 5", SharesVestedAtCancellation.None, false)]
        [TestCase(16744, AwardType.PSSM, "Four Year 25%", SharesVestedAtCancellation.None, false)]
        [TestCase(16744, AwardType.PSUM, "Cliff Vesting After 5", SharesVestedAtCancellation.None, false)]
        [TestCase(16682, AwardType.ISO, "Four Year 25%", SharesVestedAtCancellation.Some, false)]
        [TestCase(16690, AwardType.NQSO, "Four Year 25%", SharesVestedAtCancellation.Some, false)]
        [TestCase(16706, AwardType.SSAR, "Four Year 25%", SharesVestedAtCancellation.Some, false)]
        [TestCase(16698, AwardType.CSAR, "Four Year 25%", SharesVestedAtCancellation.Some, false)]
        [TestCase(16770, AwardType.PNQ, "Four Year 25%", SharesVestedAtCancellation.Some, false)]
        [TestCase(16730, AwardType.RSU, "Four Year 25%", SharesVestedAtCancellation.Some, false)]
        [TestCase(16714, AwardType.RSA, "Four Year 25%", SharesVestedAtCancellation.Some, false)]
        [TestCase(16722, AwardType.RSP, "Four Year 25%", SharesVestedAtCancellation.Some, false)]
        [TestCase(16738, AwardType.CRSU, "Four Year 25%", SharesVestedAtCancellation.Some, false)]
        [TestCase(16762, AwardType.CPSUM, "Four Year 25%", SharesVestedAtCancellation.Some, false)]
        [TestCase(16746, AwardType.PSSM, "Four Year 25%", SharesVestedAtCancellation.Some, false)]
        [TestCase(16754, AwardType.PSUM, "Four Year 25%", SharesVestedAtCancellation.Some, false)]
        [TestCase(16731, AwardType.RSU, "Four Year 25%", SharesVestedAtCancellation.Some, true)]
        [TestCase(16715, AwardType.RSA, "Four Year 25%", SharesVestedAtCancellation.Some, true)]
        [TestCase(16723, AwardType.RSP, "Four Year 25%", SharesVestedAtCancellation.Some, true)]
        [TestCase(16739, AwardType.CRSU, "Four Year 25%", SharesVestedAtCancellation.Some, true)]
        [TestCase(16763, AwardType.CPSUM, "Four Year 25%", SharesVestedAtCancellation.Some, true)]
        [TestCase(16747, AwardType.PSSM, "Four Year 25%", SharesVestedAtCancellation.Some, true)]
        [TestCase(16755, AwardType.PSUM, "Four Year 25%", SharesVestedAtCancellation.Some, true)]
        [TestCase(16681, AwardType.ISO, "Four Year 25%", SharesVestedAtCancellation.All, false)]
        [TestCase(16689, AwardType.NQSO, "Four Year 25%", SharesVestedAtCancellation.All, false)]
        [TestCase(16705, AwardType.SSAR, "Four Year 25%", SharesVestedAtCancellation.All, false)]
        [TestCase(16697, AwardType.CSAR, "Four Year 25%", SharesVestedAtCancellation.All, false)]
        [TestCase(16769, AwardType.PNQ, "Four Year 25%", SharesVestedAtCancellation.All, false)]
        [TestCase(16729, AwardType.RSU, "Four Year 25%", SharesVestedAtCancellation.All, false)]
        [TestCase(16713, AwardType.RSA, "Four Year 25%", SharesVestedAtCancellation.All, false)]
        [TestCase(16721, AwardType.RSP, "Four Year 25%", SharesVestedAtCancellation.All, false)]
        [TestCase(16737, AwardType.CRSU, "Four Year 25%", SharesVestedAtCancellation.All, false)]
        [TestCase(16761, AwardType.CPSUM, "Cliff Vesting After 5", SharesVestedAtCancellation.All, false)]
        [TestCase(16745, AwardType.PSSM, "Four Year 25%", SharesVestedAtCancellation.All, false)]
        [TestCase(16753, AwardType.PSUM, "Cliff Vesting After 5", SharesVestedAtCancellation.All, false)]
        public void TestCancellationUsingDialog(int tc, AwardType awardType, string vestingTemplate, SharesVestedAtCancellation sharesVestedAtCancellation, bool releaseShares)
        {
            int numSharesGranted = 96;
            int numSharesVestedAtCancellation;
            DateTime date;

            if (sharesVestedAtCancellation == SharesVestedAtCancellation.None)
            {
                date = DateTime.Today.AddDays(-7);
                numSharesVestedAtCancellation = 0;
            }
            else if (sharesVestedAtCancellation == SharesVestedAtCancellation.Some)
            {
                date = DateTime.Today.AddYears(-2).AddMonths(-6);
                numSharesVestedAtCancellation = numSharesGranted / 2;
            }
            else
            {
                date = DateTime.Today.AddYears(-7);
                numSharesVestedAtCancellation = numSharesGranted;
            }

            bool isOption = awardType == AwardType.ISO || awardType == AwardType.NQSO || awardType == AwardType.SSAR || awardType == AwardType.CSAR || awardType == AwardType.PNQ;
            int numSharesToCancel;
            if (isOption)
            {
                numSharesToCancel = numSharesGranted;
            }
            else
            {
                numSharesToCancel = numSharesGranted - numSharesVestedAtCancellation;
            }

            int vestingTemplateId = ApiClient.GetVestingTemplates().First(t => t.ScheduleName == vestingTemplate).Id;
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, vestingTemplateId, null, date);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            if (releaseShares)
            {
                ApiClient.CreateMarketPrices(TestData.SecurityId.OptionShares, award.VestingStopDate.Value.AddDays(4));
                GrantsList.Load();
                bool isPerformance = awardType == AwardType.PSSM || awardType == AwardType.CPSUM || awardType == AwardType.PSUM;
                if (isPerformance)
                {
                    PerformanceEventType eventType = awardType == AwardType.CPSUM ? PerformanceEventType.CpsuPayoutWithRelease : PerformanceEventType.VestWithRelease;
                    ProcessPerformanceEvents processPerformanceEventsPage = GrantsListActions.ProcessPerformanceEventsAction();
                    processPerformanceEventsPage.SelectEventType(eventType);
                    processPerformanceEventsPage.SelectPerformanceModel("Multiplier");
                    processPerformanceEventsPage.EnterFromVestBeginDate(award.VestingStartDate.AddMonths(-1));
                    processPerformanceEventsPage.CompleteCycle(eventType, award.AwardNumber, 100, true);
                }
                else
                {
                    RsEventTypes eventType = awardType == AwardType.CRSU ? RsEventTypes.CrsuPayoutWithRelease : RsEventTypes.VestWithRelease;
                    ProcessRsEventsPage processRsEventsPage = GrantsListActions.ProcessRsEventsAction();
                    processRsEventsPage.SelectEventType(eventType);
                    processRsEventsPage.EnterGrantNumber(award.AwardNumber);
                    processRsEventsPage.EnterVestStartDate(award.VestingStartDate.AddMonths(-1));
                    processRsEventsPage.ViewRecords();
                    processRsEventsPage.Grid.FilterReset();
                    processRsEventsPage.Grid.SelectWhere(award.AwardNumber, ProcessRsEventsPage.Column.GrantNumber, "GRANT NUMBER");
                    new ProcessEventsActions(Driver).ProcessSelectedAndConfirm();
                }
            }

            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage);
            grantDetailsPage.Load();

            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            cancellationPage.EnterCancellationDate(DateTime.Today);
            Assert.That(cancellationPage.Items.Sum(x => x.Vested), Is.EqualTo(numSharesGranted - numSharesToCancel));
            Assert.That(cancellationPage.Items.Sum(x => x.Unvested), Is.EqualTo(numSharesToCancel));
            Assert.That(cancellationPage.Items.Sum(x => x.ContinueToVest), Is.EqualTo(numSharesToCancel));
            cancellationPage.EnterEffectiveDate(DateTime.Today);
            cancellationPage.EnterCancellationPercentage(100);
            cancellationPage.ApplyPercentage();
            Assert.That(cancellationPage.Items.Select(x => x.ContinueToVest), Is.All.EqualTo(0));
            Assert.That(cancellationPage.Items.Sum(x => x.Cancel), Is.EqualTo(numSharesToCancel));
            var vestedTrancheCancellationReason = awardType.IsOptionGrant() ? CancellationReason.Expiration : (CancellationReason?)null;
            if (sharesVestedAtCancellation == SharesVestedAtCancellation.None)
            {
                Assert.That(cancellationPage.Items.Select(x => x.CancellationReason), Is.All.EqualTo(CancellationReason.Termination));
                Assert.That(cancellationPage.Items.Select(x => x.CancellationReasonEnabled), Is.All.EqualTo(awardType.IsPerformance()));
            }
            else if (sharesVestedAtCancellation == SharesVestedAtCancellation.Some)
            {
                Assert.That(cancellationPage.Items.Select(x => x.CancellationReason), Is.EqualTo(new CancellationReason?[] {
                    vestedTrancheCancellationReason, vestedTrancheCancellationReason, CancellationReason.Termination, CancellationReason.Termination }));
                Assert.That(cancellationPage.Items.Take(2).Select(x => x.CancellationReasonEnabled), Is.All.False);
                Assert.That(cancellationPage.Items.Skip(2).Select(x => x.CancellationReasonEnabled), Is.All.EqualTo(awardType.IsPerformance()));
            }
            else
            {
                Assert.That(cancellationPage.Items.Select(x => x.CancellationReason), Is.All.EqualTo(vestedTrancheCancellationReason));
                Assert.That(cancellationPage.Items.Select(x => x.CancellationReasonEnabled), Is.All.False);
            }
            if (numSharesToCancel != 0)
                cancellationPage.CancellationActions.ProcessCancellations();

            grantDetailsPage.Reload();
            Assert.That(grantDetailsPage.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Inactive));
            Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(numSharesToCancel));
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(numSharesVestedAtCancellation));

            var grantCancellationsPage = GrantDetailsTabBar.OpenCancellations();
            Assert.That(grantCancellationsPage.CancelledAsDecimal, Is.EqualTo(numSharesToCancel));
            var items = grantCancellationsPage.Items;
            if (numSharesToCancel != 0)
            {
                Assert.That(items, Is.Not.Empty);
                Assert.That(items.Select(item => item.CancellationDateAsDateTime), Is.All.EqualTo(DateTime.Today));
                Assert.That(items.Sum(item => item.SharesCancelled), Is.EqualTo(numSharesToCancel));
            }
            else
            {
                Assert.That(items, Is.Empty);
            }
        }

        [Priority(3)]
        [TestCase(16684, AwardType.ISO)]
        [TestCase(16692, AwardType.NQSO)]
        [TestCase(16708, AwardType.SSAR)]
        [TestCase(16700, AwardType.CSAR)]
        [TestCase(16772, AwardType.PNQ)]
        public void TestOptionCancellationUsingDialogAfterSomeSharesExercised(int tc, AwardType awardType)
        {
            int numSharesGranted = 96;
            int numSharesExercised = 10;
            DateTime date = DateTime.Today.AddYears(-3).AddMonths(-6);
            int numSharesVestedAtCancellation = numSharesGranted * 3 / 4;
            int numSharesToCancel = numSharesGranted - numSharesExercised;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            var planId = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, planId, TestData.VestingTemplateId.FourYear25, null, date);
            award.AwardNumber = GetNextName();
            ((IStockOption)award).SharesGranted = numSharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (awardType == AwardType.PNQ)
            {
                ProcessPerformanceEvents.CompleteCycle(PerformanceEventType.PerformanceBanking, award.AwardNumber, 100);
                ProcessPerformanceEvents.CompleteCycle(PerformanceEventType.PerformanceNqVesting, award.AwardNumber, 100);
            }

            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage);
            grantDetailsPage.Load();

            var optionExercisePage = GrantsListActions.NewOptionExercise();
            optionExercisePage.EnterExerciseDate(DateTime.Today);
            optionExercisePage.EnterSharesToExercise(numSharesExercised);
            optionExercisePage.SelectExerciseMode(ExerciseStatus.Settled);
            if (optionExercisePage.GrantPricePaymentMethodDisplayed)
                optionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            optionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            optionExercisePage.SaveExercise();

            grantDetailsPage.Load();
            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            cancellationPage.ApplyPercentage(DateTime.Today, DateTime.Today, 100);
            Assert.That(cancellationPage.Items.Select(x => x.ContinueToVest), Is.All.EqualTo(0));
            Assert.That(cancellationPage.Items.Sum(x => x.Cancel), Is.EqualTo(numSharesGranted - numSharesExercised));
            Assert.That(cancellationPage.Items.Select(x => x.CancellationReason), Is.EqualTo(
                new[] { CancellationReason.Expiration, CancellationReason.Expiration, CancellationReason.Expiration, CancellationReason.Termination }));
            if (awardType == AwardType.PNQ)
                Assert.That(cancellationPage.Items.Select(x => x.CancellationReasonEnabled), Is.EqualTo(new[] { false, false, false, true }));
            else
                Assert.That(cancellationPage.Items.Select(x => x.CancellationReasonEnabled), Is.All.False);
            cancellationPage.CancellationActions.ProcessCancellations();

            grantDetailsPage.Reload();
            Assert.That(grantDetailsPage.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Inactive));
            Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(numSharesToCancel));
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(numSharesVestedAtCancellation));
            Assert.That(grantDetailsPage.TotalExercisedAsDecimal, Is.EqualTo(numSharesExercised));
            Assert.That(grantDetailsPage.ExercisableSharesAsDecimal, Is.EqualTo(0));

            var grantCancellationsPage = GrantDetailsTabBar.OpenCancellations();
            Assert.That(grantCancellationsPage.CancelledAsDecimal, Is.EqualTo(numSharesToCancel));
            var items = grantCancellationsPage.Items;
            Assert.That(items, Is.Not.Empty);
            Assert.That(items.Select(item => DiabloHelper.ParseDate(item.CancellationDate)), Is.All.EqualTo(DateTime.Today));
            Assert.That(items.Sum(item => item.SharesCancelled), Is.EqualTo(numSharesToCancel));
            Assert.That(items.Where(item => item.ReasonAsEnum == CancellationReason.Expiration).Sum(item => item.SharesCancelled), Is.EqualTo(numSharesVestedAtCancellation - numSharesExercised));
            Assert.That(items.Where(item => item.ReasonAsEnum == CancellationReason.Termination).Sum(item => item.SharesCancelled), Is.EqualTo(numSharesGranted - numSharesVestedAtCancellation));
        }

        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        public void TestOptionCancellationUsingDialogAfterEarlyExercise(AwardType awardType)
        {
            int numSharesGranted = 100;
            int numSharesExercised = 90;
            DateTime date = DateTime.Today.AddYears(-3).AddMonths(-6);
            int numSharesVestedAtCancellation = numSharesGranted * 3 / 4;
            int numSharesToCancel = numSharesGranted - numSharesExercised;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            var planId = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, planId, TestData.VestingTemplateId.FourYear25, null, date);
            award.AwardNumber = GetNextName();
            ((IStockOption)award).SharesGranted = numSharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.PlanProvisionOverride.AllowEarlyExercise = true;
            ApiClient.UpdateAward(award);

            if (awardType == AwardType.PNQ)
            {
                ProcessPerformanceEvents.CompleteCycle(PerformanceEventType.PerformanceBanking, award.AwardNumber, 100);
                ProcessPerformanceEvents.CompleteCycle(PerformanceEventType.PerformanceNqVesting, award.AwardNumber, 100);
            }

            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(numSharesExercised);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Settled);
            if (NewOptionExercisePage.GrantPricePaymentMethodDisplayed)
                NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            NewOptionExercisePage.SaveExercise();

            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage);
            grantDetailsPage.Load();
            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            cancellationPage.ApplyPercentage(DateTime.Today, DateTime.Today, 100);
            Assert.That(cancellationPage.Items.Select(x => x.ContinueToVest), Is.All.EqualTo(0));
            Assert.That(cancellationPage.Items.Sum(x => x.Cancel), Is.EqualTo(numSharesToCancel));
            Assert.That(cancellationPage.Items.Select(x => x.CancellationReason), Is.EqualTo(
                new CancellationReason?[] { null, null, null, CancellationReason.Termination }));
            Assert.That(cancellationPage.Items.Select(x => x.CancellationReasonEnabled), Is.All.False);
            cancellationPage.CancellationActions.ProcessCancellations();

            grantDetailsPage.Reload();
            Assert.That(grantDetailsPage.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Inactive));
            Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(numSharesToCancel));
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(numSharesVestedAtCancellation));
            Assert.That(grantDetailsPage.TotalExercisedAsDecimal, Is.EqualTo(numSharesExercised));
            Assert.That(grantDetailsPage.VestedExercisedAsDecimal, Is.EqualTo(numSharesVestedAtCancellation));
            Assert.That(grantDetailsPage.UnvestedExercisedAsDecimal, Is.EqualTo(numSharesExercised - numSharesVestedAtCancellation));
            Assert.That(grantDetailsPage.ExercisableSharesAsDecimal, Is.EqualTo(0));

            var grantCancellationsPage = GrantDetailsTabBar.OpenCancellations();
            Assert.That(grantCancellationsPage.CancelledAsDecimal, Is.EqualTo(numSharesToCancel));
            var items = grantCancellationsPage.Items;
            Assert.That(items, Is.Not.Empty);
            Assert.That(items.Select(item => DiabloHelper.ParseDate(item.CancellationDate)), Is.All.EqualTo(DateTime.Today));
            Assert.That(items.Select(item => item.ReasonAsEnum), Is.All.EqualTo(CancellationReason.Termination));
            Assert.That(items.Sum(item => item.SharesCancelled), Is.EqualTo(numSharesToCancel));
        }

        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.RSA)]
        public void NewCancellationFractionalShares(AwardType awardType)
        {
            var numSharesGranted = StaticRandom.GetDecimal(10, 100);
            var awardDate = DateTime.Today.AddYears(-2).AddMonths(-6);
            var numSharesToCancel = numSharesGranted / 3;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.SharePrecision = 8;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantVestingSchedulePage = new GrantDetailsVestingSchedule(Driver, awardType, award.Id, SecuredPage).Load();
            var tranches = grantVestingSchedulePage.GetSegments().Select(s => s.SharesAsDecimal).ToArray();
            var expectedSharesAvailableToCancel = awardType.IsOptionGrant() ? numSharesGranted : tranches[2] + tranches[3];

            var grantCancellationsPage = new GrantDetailsCancellations(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(grantCancellationsPage.OutstandingSharesAsDecimal, Is.EqualTo(expectedSharesAvailableToCancel).Within(1e-8), "OutstandingShares");
            Assert.That(grantCancellationsPage.GrantedAsDecimal, Is.EqualTo(numSharesGranted).Within(1e-8), "Granted");

            var cancellationPage = grantCancellationsPage.NewCancellation();
            Assert.That(cancellationPage.SharesGranted, Is.EqualTo(numSharesGranted).Within(1e-8));

            cancellationPage.EnterCancellationDate(DateTime.Today.AddYears(5));
            Assert.That(cancellationPage.Items.Sum(c => c.Vested), Is.EqualTo(awardType.IsOptionGrant() ? 0 : numSharesGranted).Within(4e-8));

            cancellationPage.EnterCancellationDate(awardDate);
            Assert.That(cancellationPage.Items.Sum(c => c.Unvested), Is.EqualTo(numSharesGranted).Within(4e-8));
            Assert.That(cancellationPage.Items.Sum(c => c.ContinueToVest), Is.EqualTo(numSharesGranted).Within(4e-8));

            cancellationPage.EnterCancellationDate(DateTime.Today);
            if (awardType.IsOptionGrant())
            {
                cancellationPage.Items[0].EnterCancel(numSharesToCancel / 4);
                cancellationPage.Items[1].EnterCancel(numSharesToCancel / 4);
                cancellationPage.Items[2].EnterCancel(numSharesToCancel / 4);
                cancellationPage.Items[3].EnterCancel(numSharesToCancel / 4);
            }
            else
            {
                cancellationPage.Items[2].EnterCancel(numSharesToCancel / 2);
                cancellationPage.Items[3].EnterCancel(numSharesToCancel / 2);
            }
            cancellationPage.CancellationActions.ProcessCancellations();

            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(numSharesToCancel).Within(1e-8));
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(tranches[0] + tranches[1]).Within(1e-8));
            Assert.That(grantDetailsPage.OutstandingSharesAsDecimal, Is.EqualTo(expectedSharesAvailableToCancel - numSharesToCancel).Within(1e-8));

            grantCancellationsPage = GrantDetailsTabBar.OpenCancellations();
            Assert.That(grantCancellationsPage.CancelledAsDecimal, Is.EqualTo(numSharesToCancel).Within(1e-8));
            var items = grantCancellationsPage.Items;
            Assert.That(items, Is.Not.Empty);
            Assert.That(items.Sum(item => item.SharesCancelled), Is.EqualTo(numSharesToCancel).Within(4e-8));

            if (awardType.IsOptionGrant())
            {
                NewOptionExercisePage.Load();
                NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
                Assert.That(NewOptionExercisePage.GetGrant(award.AwardNumber).SharesCancelledAsDecimal,
                    Is.EqualTo(numSharesToCancel).Within(1e-8));
            }
        }

        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.CPSUB)]
        [TestCase(AwardType.CRSU)]
        public void NewCancellationSharesReleasedInFuture(AwardType awardType)
        {
            int numSharesGranted = 160;
            var date = DateTime.Today.AddMonths(-3);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            var planId = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, planId, TestData.VestingTemplateId.OneYear, TestData.PerformanceCycleId.OneYearCycle, date);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            new TaxableEventManager(Driver, SecuredPage).ProcessAllTaxableEvents(equityHolder.EquityHolderCode, awardType, award.AwardNumber);

            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            cancellationPage.ApplyPercentage(DateTime.Today, DateTime.Today, 100);
            Assert.That(cancellationPage.Items.Select(x => x.ContinueToVest), Is.All.EqualTo(0));
            Assert.That(cancellationPage.Items.Select(x => x.Unvested), Is.All.EqualTo(0));
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled), Is.All.False);
        }

        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.CPSUB)]
        public void NewCancellationPerformance(AwardType awardType)
        {
            int numSharesGranted = 160;
            int numSharesToCancel = 20;
            var date = DateTime.Today.AddMonths(-5);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            var planId = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, planId, TestData.VestingTemplateId.OneYear, TestData.PerformanceCycleId.OneYearCycle, date);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            cancellationPage.Items.Single().EnterCancel(numSharesToCancel);
            cancellationPage.Items.Single().SelectCancellationReason(CancellationReason.Performance);
            cancellationPage.CancellationActions.ProcessCancellations();

            grantDetailsPage.Reload();
            Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(numSharesToCancel));
            Assert.That(grantDetailsPage.OutstandingSharesAsDecimal, Is.EqualTo(numSharesGranted - numSharesToCancel));

            var cancellationsPage = GrantDetailsTabBar.OpenCancellations();
            Assert.That(cancellationsPage.Items.Single().SharesCancelled, Is.EqualTo(numSharesToCancel));
            Assert.That(cancellationsPage.Items.Single().ReasonAsEnum, Is.EqualTo(CancellationReason.Performance));
        }

        [TestCase(AwardType.PSUM, 90)]
        [TestCase(AwardType.PSSM, 110)]
        [TestCase(AwardType.PSSB, 60)]
        [TestCase(AwardType.CPSUB, 110)]
        public void PerformanceVestingAfterCancellation(AwardType awardType, decimal performanceFactor)
        {
            int numSharesGranted = 160;
            int numSharesToCancel = 20;
            int numSharesRemainingAfterCancellation = numSharesGranted - numSharesToCancel;
            var expectedSharesEarned = numSharesRemainingAfterCancellation * performanceFactor / 100m;
            var expectedPerformanceSharesCancelled = Math.Max(0, numSharesRemainingAfterCancellation - expectedSharesEarned);
            var expectedPerformanceSharesIncremental = Math.Max(0, expectedSharesEarned - numSharesRemainingAfterCancellation);
            var date = DateTime.Today.AddMonths(-1);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            var planId = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, planId, TestData.VestingTemplateId.OneYear, TestData.PerformanceCycleId.OneYearCycle, date);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            cancellationPage.Items.Single().EnterCancel(numSharesToCancel);
            cancellationPage.Items.Single().SelectCancellationReason(CancellationReason.Performance);
            cancellationPage.CancellationActions.ProcessCancellations();

            if (awardType.IsBankingModel())
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, performanceFactor);
                if (awardType.IsCashSettled())
                    ProcessPerformanceEvents.Load().CpsuPayoutWithReleaseBanking(award.AwardNumber);
                else
                    ProcessPerformanceEvents.Load().VestWithReleaseBanking(award.AwardNumber);
            }
            else
            {
                if (awardType.IsCashSettled())
                    ProcessPerformanceEvents.Load().CpsuPayoutWithReleaseMultiplier(award.AwardNumber, performanceFactor);
                else
                    ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, performanceFactor);
            }

            grantDetailsPage.Reload();
            Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(numSharesToCancel), "CancelledShares"); // TODO: Why not numSharesToCancel+expectedPerformanceSharesCancelled?
            Assert.That(grantDetailsPage.OutstandingSharesAsDecimal, Is.EqualTo(numSharesRemainingAfterCancellation), "OutstandingShares"); // TODO: Why not numSharesGranted-numSharesToCancel-expectedPerformanceSharesCancelled?
            //Assert.That(grantDetailsPage.OutstandingSharesAsDecimal, Is.EqualTo(numSharesGranted), "ShareBalance");

            var performancePage = GrantDetailsTabBar.OpenPerformance();
            var cycleSegments = performancePage.CycleSegmentRows;
            var metricSegments = performancePage.MetricSegmentRows;
            Assume.That(performancePage.CycleSegments.GetColumnOfDecimals("Banked Shares For Cycle"), Is.All.EqualTo(expectedSharesEarned), "Banked Shares For Cycle / User Story 40296 - Partial cancellations");
            Assert.Multiple(() =>
            {
                Assert.That(performancePage.CancelledSharesAsDecimal, Is.EqualTo(expectedPerformanceSharesCancelled), "CANCELLED SHARES");
                Assert.That(performancePage.IncrementalSharesAsDecimal, Is.EqualTo(expectedPerformanceSharesIncremental), "INCREMENTAL SHARES");
                Assert.That(performancePage.ActualSharesEarnedAsDecimal, Is.EqualTo(expectedSharesEarned), "ACTUAL SHARES EARNED");
                Assert.That(cycleSegments.Select(x => x.CycleTargetShares), Is.All.EqualTo(numSharesGranted), "Cycle Target Shares");
                Assert.That(cycleSegments.Select(x => x.CycleSharesCancelled), Is.All.EqualTo(expectedPerformanceSharesCancelled), "Cycle Shares Cancelled");
                Assert.That(cycleSegments.Select(x => x.CycleIncrementalShares), Is.All.EqualTo(expectedPerformanceSharesIncremental), "Cycle Incremental Shares");
                Assert.That(cycleSegments.Select(x => x.BankedSharesForCycle), Is.All.EqualTo(expectedSharesEarned), "Banked Shares For Cycle");
                Assert.That(metricSegments.Select(x => x.MetricTargetShares), Is.All.EqualTo(numSharesGranted), "Metric Target Shares");
                Assert.That(metricSegments.Select(x => x.MetricCancelledShares), Is.All.EqualTo(expectedPerformanceSharesCancelled), "Metric Cancelled Shares");
                Assert.That(metricSegments.Select(x => x.MetricIncrementalShares), Is.All.EqualTo(expectedPerformanceSharesIncremental), "Metric Incremental Shares");
            });

            var cancellationsPage = GrantDetailsTabBar.OpenCancellations();
            Assert.Multiple(() =>
            {
                Assert.That(cancellationsPage.CancelledAsDecimal, Is.EqualTo(numSharesToCancel), "CANCELLED"); // TODO: Why not numSharesToCancel+expectedPerformanceSharesCancelled?
                Assert.That(cancellationsPage.OutstandingSharesAsDecimal, Is.EqualTo(numSharesGranted - numSharesToCancel), "OUTSTANDING"); // TODO: Why not numSharesGranted-numSharesToCancel-expectedPerformanceSharesCancelled?
                if (performanceFactor < 100)
                    Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled), Is.EquivalentTo(new[] { numSharesToCancel, expectedPerformanceSharesCancelled }), "SHARES CANCELLED");
                else
                    Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled), Is.EquivalentTo(new[] { numSharesToCancel }), "SHARES CANCELLED");
                Assert.That(cancellationsPage.Items.Select(x => x.ReasonAsEnum), Is.All.EqualTo(CancellationReason.Performance), "REASON");
            });
        }

        [TestCase(41814, AwardType.RSA, false, 0, 150, 100, 0)]
        [TestCase(41824, AwardType.RSU, false, 0, 150, 100, 0)]
        [TestCase(41819, AwardType.RSA, false, 0, 100, 50, 150)]
        [TestCase(41829, AwardType.RSU, false, 0, 100, 50, 150)]
        [TestCase(41841, AwardType.RSU, true, 0, 150, 100, 0)]
        [TestCase(41846, AwardType.RSU, true, 0, 100, 50, 150)]
        public void CancelMultipleTranchesAfterRelease(int tc, AwardType awardType, bool withDeu, params int[] sharesToCancel)
        {
            int numSharesGranted = 1000;
            var awardDate = DateTime.Today.AddMonths(-15);
            var deuAmount = 12;
            var deuFmv = 25m;

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, FixtureEntityBin.Plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            if (withDeu)
                ((RSU)award).DividendEquivalentType = DividendEquivalentType.Stock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (withDeu)
                TestTemporaryEntities.CreateDividendEquivalentForAward(award.Id, GetNextName(), awardDate.AddDays(3), DividendEquivalentType.Stock, deuAmount, deuFmv);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease, awardDate, DateTime.Today);

            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage);
            grantDetailsPage.Load();
            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            cancellationPage.EnterCancellationDate(DateTime.Today.AddDays(7));
            cancellationPage.Items[1].EnterCancel(sharesToCancel[1]);
            cancellationPage.Items[2].EnterCancel(sharesToCancel[2]);
            cancellationPage.Items[3].EnterCancel(sharesToCancel[3]);

            if (withDeu)
                Assert.That(cancellationPage.DeuItems.Select(x => x.Cancel), Is.EqualTo(sharesToCancel.Select(x => x * deuAmount / deuFmv)));

            var cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled), Is.EqualTo(sharesToCancel.Where(x => x != 0)));
            if (withDeu)
                Assert.That(cancellationsPage.Items.Select(x => x.DeSharesCancelled), Is.EqualTo(sharesToCancel.Where(x => x != 0).Select(x => x * deuAmount / deuFmv)));

            var expectedSharesIssued =
                awardType == AwardType.RSA ? numSharesGranted - sharesToCancel.Sum() :
                withDeu ? numSharesGranted / 4 * (1 + deuAmount / deuFmv) :
                numSharesGranted / 4;
            var expectedSharesPurchased = awardType == AwardType.RSA ? sharesToCancel.Sum() : 0;

            var transactionPage = GrantDetailsTabBar.OpenTransactions();
            var securityTransactionRows = transactionPage.SecurityTransactionsGridRows;
            var sharesIssued = securityTransactionRows.Where(r => r.Type == IssueType.RestrictedStock && r.Status == IssueStatus.Active).Select(r => r.SharesIssued);
            var sharesPurchased = securityTransactionRows.Where(r => r.Type == IssueType.Purchase && r.Status == IssueStatus.Active).Select(r => r.SharesIssued);
            Assert.That(sharesIssued, Is.EqualTo(new[] { expectedSharesIssued }));
            Assert.That(sharesPurchased.Sum(), Is.EqualTo(expectedSharesPurchased));
        }

        [TestCase(41818, AwardType.RSA, false)]
        [TestCase(41828, AwardType.RSU, false)]
        [TestCase(41845, AwardType.RSU, true)]
        public void ErrorMessageWhenNoSharesToCancel(int tc, AwardType awardType, bool withDeu)
        {
            int numSharesGranted = 1000;
            var awardDate = DateTime.Today.AddMonths(-15);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, FixtureEntityBin.Plan.BusinessObject.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            if (withDeu)
                ((RSU)award).DividendEquivalentType = DividendEquivalentType.Stock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (withDeu)
                TestTemporaryEntities.CreateDividendEquivalentForAward(award.Id, GetNextName(), awardDate.AddDays(3), DividendEquivalentType.Stock, 12, 25m);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease, awardDate, DateTime.Today);

            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage);
            grantDetailsPage.Load();
            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            Assert.That(cancellationPage.Items.Select(x => x.Cancel), Has.All.Zero);
            if (withDeu)
                Assert.That(cancellationPage.DeuItems.Select(x => x.Cancel), Has.All.Zero);

            var alert = cancellationPage.CancellationActions.ProcessCancellationsExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("There are no shares to cancel."));
        }

        [TestCase(41817, AwardType.RSA, false)]
        [TestCase(41827, AwardType.RSU, false)]
        [TestCase(41844, AwardType.RSU, true)]
        public void DontAllowCancellationBeforeScheduleDate(int tc, AwardType awardType, bool withDeu)
        {
            int numSharesGranted = 1000;
            var awardDate = DateTime.Today.AddMonths(-30);
            var newVestingScheduleDate = awardDate.AddMonths(14);
            var cancellationDate = awardDate.AddMonths(13);

            ApiClient.CreateMarketPrices(FixtureEntityBin.Security.Id, Enumerable.Range(-5, 10).Select(x => awardDate.AddYears(1).AddDays(x)).ToArray());

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, FixtureEntityBin.Plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            if (withDeu)
                ((RSU)award).DividendEquivalentType = DividendEquivalentType.Stock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (withDeu)
                TestTemporaryEntities.CreateDividendEquivalentForAward(award.Id, GetNextName(), awardDate.AddDays(3), DividendEquivalentType.Stock, 12, 25m);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease, awardDate, awardDate.AddMonths(18));

            var vestingSchedulePage = new GrantDetailsVestingSchedule(Driver, awardType, award.Id, SecuredPage).Load();

            var newVestingScheduleModal = vestingSchedulePage.MaintenanceActions.NewVestingSchedule();
            newVestingScheduleModal.EnterDate(newVestingScheduleDate);
            newVestingScheduleModal.Save();

            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            cancellationPage.EnterCancellationDate(cancellationDate);
            var alert = cancellationPage.CancellationActions.ProcessCancellationsExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Cancellation date should be greater than or equal to Vesting schedule as of date."));
        }

        [TestCase(41836, AwardType.RSA, false)]
        [TestCase(41835, AwardType.RSU, false)]
        [TestCase(41852, AwardType.RSU, true)]
        public void CancellationApplyPercentage(int tc, AwardType awardType, bool withDeu)
        {
            var numSharesGranted = 1000m;
            var percentage1 = 25;
            var percentage2 = 25.98567m;
            var percentage3 = 50m;
            var awardDate = DateTime.Today.AddMonths(-15);
            var sharesPerTranche = numSharesGranted / 4;
            var deuFmv = 25m;
            var deuAmount = 12;
            var deuSharesPerTranche = sharesPerTranche * deuAmount / deuFmv;

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, FixtureEntityBin.Plan.BusinessObject.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            if (withDeu)
                ((RSU)award).DividendEquivalentType = DividendEquivalentType.Stock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (withDeu)
                TestTemporaryEntities.CreateDividendEquivalentForAward(award.Id, GetNextName(), awardDate.AddDays(3), DividendEquivalentType.Stock, deuAmount, fmv: deuFmv);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease, awardDate, DateTime.Today);

            new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();

            cancellationPage.ApplyPercentage(DateTime.Today, DateTime.Today, percentage1);
            var expectedSharesToCancel1 = Math.Round(sharesPerTranche * percentage1 / 100m, MidpointRounding.AwayFromZero);
            Assert.That(cancellationPage.Items.Select(x => x.Cancel), Is.EqualTo(new[] { 0, expectedSharesToCancel1, expectedSharesToCancel1, expectedSharesToCancel1 }));
            if (withDeu)
            {
                var expectedDeuSharesToCancel1 = Math.Round(deuSharesPerTranche * percentage1 / 100m, MidpointRounding.AwayFromZero);
                Assert.That(cancellationPage.DeuItems.Select(x => x.Cancel), Is.EqualTo(new[] { 0, expectedDeuSharesToCancel1, expectedDeuSharesToCancel1, expectedDeuSharesToCancel1 }));
            }

            cancellationPage.EnterCancellationPercentage(percentage2);
            cancellationPage.ApplyPercentage();
            var expectedSharesToCancel2 = Math.Round(sharesPerTranche * percentage2 / 100m, MidpointRounding.AwayFromZero);
            Assert.That(cancellationPage.Items.Select(x => x.Cancel), Is.EqualTo(new[] { 0, expectedSharesToCancel2, expectedSharesToCancel2, expectedSharesToCancel2 }));
            if (withDeu)
            {
                var expectedDeuSharesToCancel2 = Math.Round(deuSharesPerTranche * percentage2 / 100m, MidpointRounding.AwayFromZero);
                Assert.That(cancellationPage.DeuItems.Select(x => x.Cancel), Is.EqualTo(new[] { 0, expectedDeuSharesToCancel2, expectedDeuSharesToCancel2, expectedDeuSharesToCancel2 }));
            }

            cancellationPage.EnterCancellationPercentage(125);
            Assert.That(cancellationPage.IsCancellationPercentageInvalid, Is.True);

            cancellationPage.EnterCancellationPercentage(100);
            cancellationPage.ApplyPercentage();
            Assert.That(cancellationPage.Items.Select(x => x.Cancel), Is.EqualTo(new[] { 0, sharesPerTranche, sharesPerTranche, sharesPerTranche }));
            if (withDeu)
                Assert.That(cancellationPage.DeuItems.Select(x => x.Cancel), Is.EqualTo(new[] { 0, deuSharesPerTranche, deuSharesPerTranche, deuSharesPerTranche }));

            cancellationPage.Items[2].EnterCancel(150);

            cancellationPage.EnterCancellationPercentage(percentage3);
            cancellationPage.ApplyPercentage();
            var expectedSharesToCancel3 = Math.Round(sharesPerTranche * percentage3 / 100m, MidpointRounding.AwayFromZero);
            Assert.That(cancellationPage.Items.Select(x => x.Cancel), Is.EqualTo(new[] { 0, expectedSharesToCancel3, expectedSharesToCancel3, expectedSharesToCancel3 }));
            var expectedDeuSharesToCancel3 = Math.Round(deuSharesPerTranche * percentage3 / 100m, MidpointRounding.AwayFromZero);
            if (withDeu)
                Assert.That(cancellationPage.DeuItems.Select(x => x.Cancel), Is.EqualTo(new[] { 0, expectedDeuSharesToCancel3, expectedDeuSharesToCancel3, expectedDeuSharesToCancel3 }));

            cancellationPage.ApplyPercentage(DateTime.Today.AddYears(-1), DateTime.Today.AddYears(-1), percentage3);
            Assert.That(cancellationPage.Items.Select(x => x.Cancel), Is.EqualTo(new[] { 0, expectedSharesToCancel3, expectedSharesToCancel3, expectedSharesToCancel3 }));
            if (withDeu)
                Assert.That(cancellationPage.DeuItems.Select(x => x.Cancel), Is.EqualTo(new[] { 0, expectedDeuSharesToCancel3, expectedDeuSharesToCancel3, expectedDeuSharesToCancel3 }));

            var cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled), Is.EqualTo(new[] { expectedSharesToCancel3, expectedSharesToCancel3, expectedSharesToCancel3 }));
            if (withDeu)
                Assert.That(cancellationsPage.Items.Select(x => x.DeSharesCancelled), Is.EqualTo(new[] { expectedDeuSharesToCancel3, expectedDeuSharesToCancel3, expectedDeuSharesToCancel3 }));
            else
                Assert.That(cancellationsPage.Items.Select(x => x.DeSharesCancelledDisplayed), Is.All.False);
            cancellationsPage.Items.Last().DeleteCancellation();
            cancellationsPage.Items.Last().DeleteCancellation();
            cancellationsPage.Items.Last().DeleteCancellation();
            cancellationsPage.Actions.SaveAndExit();

            cancellationsPage = new GrantDetailsCancellations(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(cancellationsPage.CancelledAsDecimal, Is.Zero);
            Assert.That(cancellationsPage.Items, Is.Empty);
        }

        [TestCase(41823, AwardType.RSA, false)]
        [TestCase(41833, AwardType.RSU, false)]
        [TestCase(41850, AwardType.RSU, true)]
        public void CancellationFieldValidation(int tc, AwardType awardType, bool withDeu)
        {
            var awardDate = DateTime.Today.AddMonths(-5);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, FixtureEntityBin.Plan.BusinessObject.Id, TestData.VestingTemplateId.OneYear, null, awardDate);
            award.AwardNumber = GetNextName();
            if (withDeu)
                ((RSU)award).DividendEquivalentType = DividendEquivalentType.Stock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (withDeu)
                TestTemporaryEntities.CreateDividendEquivalentForAward(award.Id, GetNextName(), awardDate.AddDays(3), DividendEquivalentType.Stock, 12, 25m);

            var cancellationsPage = new GrantDetailsCancellations(Driver, awardType, award.Id, SecuredPage).Load();
            var cancellationPage = cancellationsPage.NewCancellation();

            cancellationPage.EnterCancellationDate("99/1/3000");
            Assert.That(cancellationPage.IsCancellationDateInvalid, Is.True);
            cancellationPage.EnterCancellationDate("x");
            Assert.That(cancellationPage.IsCancellationDateInvalid, Is.True);

            cancellationPage.Items.First().EnterCancel("x");
            Assert.That(cancellationPage.Items.First().IsCancelInvalid, Is.True);

            if (withDeu)
            {
                cancellationPage.DeuItems.First().EnterCancel("x");
                Assert.That(cancellationPage.DeuItems.First().IsCancelInvalid, Is.True);
            }

            cancellationPage.EnterCancellationPercentage("x");
            Assert.That(cancellationPage.CancellationPercentage, Is.Null);

            cancellationPage.Items.First().EnterCancel(1);
            var alert = cancellationPage.CancellationActions.ProcessCancellationsExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Fix all the issues on the webpage before continuing."));

            cancellationPage.CancellationActions.Exit().Actions.ExitWithoutSaving();
        }

        [TestCase(41815, AwardType.RSA, 50, -1, false)]
        [TestCase(41815, AwardType.RSA, 100, 0, false)]
        [TestCase(41816, AwardType.RSA, 150, 7, false)]
        [TestCase(41825, AwardType.RSU, 50, -1, false)]
        [TestCase(41825, AwardType.RSU, 120, 0, false)]
        [TestCase(41826, AwardType.RSU, 150, 7, false)]
        [TestCase(41842, AwardType.RSU, 50, -1, true)]
        [TestCase(41842, AwardType.RSU, 150, 0, true)]
        [TestCase(41843, AwardType.RSU, 150, 7, true)]
        public void CancellationAfterAcceleration(int tc, AwardType awardType, decimal sharesToAccelerate, int daysFromCancellation, bool withDeu)
        {
            int numSharesGranted = 1000;
            var awardDate = DateTime.Today.AddMonths(-15);
            var cancellationOfSecondTrancheShouldBeEnabled = daysFromCancellation >= 0;
            var cancellationDate = DateTime.Today.AddDays(-daysFromCancellation);
            var sharesToCancel = 100;

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, FixtureEntityBin.Plan.BusinessObject.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            if (withDeu)
                ((RSU)award).DividendEquivalentType = DividendEquivalentType.Stock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (withDeu)
                TestTemporaryEntities.CreateDividendEquivalentForAward(award.Id, GetNextName(), awardDate.AddDays(3), DividendEquivalentType.Stock, 12, 25m);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease, awardDate, DateTime.Today);

            var grantVestingSchedulePage = new GrantDetailsVestingSchedule(Driver, awardType, award.Id, SecuredPage).Load();
            var modifyVestingScheduleModal = grantVestingSchedulePage.MaintenanceActions.ModifyVestingSchedule();
            modifyVestingScheduleModal.AddRows(1);
            modifyVestingScheduleModal.Segments[4].EnterVestDate(modifyVestingScheduleModal.Segments[3].VestDateAsDateTime);
            modifyVestingScheduleModal.Segments[3].EnterVestDate(modifyVestingScheduleModal.Segments[2].VestDateAsDateTime);
            modifyVestingScheduleModal.Segments[2].EnterVestDate(modifyVestingScheduleModal.Segments[1].VestDateAsDateTime);
            modifyVestingScheduleModal.Segments[1].EnterVestDate(DateTime.Today);
            modifyVestingScheduleModal.Segments[1].EnterShares(sharesToAccelerate);
            modifyVestingScheduleModal.Segments[2].EnterShares(250 - sharesToAccelerate);
            modifyVestingScheduleModal.Save();

            decimal[] newDeuShares = null;
            if (withDeu)
            {
                // Accelerate 10 more DE shares from the (former) second tranche to the current date
                var awardTransactionsPage = GrantDetailsTabBar.OpenTransactions();
                var modal = awardTransactionsPage.OpenDividendEquivalentVestingSchedule(0);
                newDeuShares = modal.Segments.Select(s => s.SharesAsDecimal).ToArray();
                newDeuShares[1] += 10;
                newDeuShares[2] -= 10;
                modal.Segments[1].EnterShares(newDeuShares[1]);
                modal.Segments[2].EnterShares(newDeuShares[2]);
                modal.Save();
            }

            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            cancellationPage.EnterCancellationDate(cancellationDate);
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled),
                Is.EqualTo(new[] { false, cancellationOfSecondTrancheShouldBeEnabled, true, true, true }));

            if (withDeu)
            {
                Assert.That(cancellationPage.DeuItems.Select(x => x.CancelEnabled),
                    Is.EqualTo(new[] { false, cancellationOfSecondTrancheShouldBeEnabled, true, true, true }));
                Assert.That(cancellationPage.DeuItems.Select(x => x.Vested + x.Unvested),
                    Is.EqualTo(newDeuShares));
            }

            if (cancellationOfSecondTrancheShouldBeEnabled)
            {
                cancellationPage.Items[1].EnterCancel(sharesToCancel);

                decimal deSharesToCancel = 0;
                if (withDeu)
                {
                    deSharesToCancel = cancellationPage.DeuItems[1].Unvested / 2;
                    cancellationPage.DeuItems[1].EnterCancel(deSharesToCancel);
                }

                var cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();
                Assert.That(cancellationsPage.Items, Has.One.Items);
                Assert.That(cancellationsPage.Items.Single().CancellationDateAsDateTime, Is.EqualTo(cancellationDate));
                Assert.That(cancellationsPage.Items.Single().SharesCancelled, Is.EqualTo(sharesToCancel));
                Assert.That(cancellationsPage.Items.Single().DeSharesCancelledDisplayed, Is.EqualTo(withDeu));
                if (withDeu)
                    Assert.That(cancellationsPage.Items.Single().DeSharesCancelled, Is.EqualTo(deSharesToCancel));
            }
        }

        [TestCase(41822, AwardType.RSA, false)]
        [TestCase(41832, AwardType.RSU, false)]
        [TestCase(41849, AwardType.RSU, true)]
        public void DontAllowCancellationBeforeVestingScheduleAsOfDate(int tc, AwardType awardType, bool withDeu)
        {
            int numSharesGranted = 1000;
            var awardDate = DateTime.Today.AddMonths(-13);
            var cancellationDate = DateTime.Today;
            var vestingScheduleAsOfDate = DateTime.Today.AddDays(7);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, FixtureEntityBin.Plan.BusinessObject.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            if (withDeu)
                ((RSU)award).DividendEquivalentType = DividendEquivalentType.Stock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (withDeu)
                TestTemporaryEntities.CreateDividendEquivalentForAward(award.Id, GetNextName(), awardDate.AddDays(3), DividendEquivalentType.Stock, 12, 25m);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease, awardDate, DateTime.Today);

            var grantVestingSchedulePage = new GrantDetailsVestingSchedule(Driver, awardType, award.Id, SecuredPage).Load();
            grantVestingSchedulePage.MaintenanceActions.NewVestingSchedule().EnterDate(vestingScheduleAsOfDate).Save();
            var modifyVestingScheduleModal = grantVestingSchedulePage.MaintenanceActions.ModifyVestingSchedule();
            modifyVestingScheduleModal.Segments[1].EnterVestDate(awardDate.AddMonths(13)).EnterShares(100);
            modifyVestingScheduleModal.Segments[2].EnterVestDate(awardDate.AddMonths(25)).EnterShares(100);
            modifyVestingScheduleModal.Segments[3].EnterVestDate(awardDate.AddMonths(37));
            modifyVestingScheduleModal.Save();

            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            cancellationPage.EnterCancellationDate(cancellationDate);
            cancellationPage.Items[1].EnterCancel(1);
            var alert = cancellationPage.CancellationActions.ProcessCancellationsExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Cancellation date should be greater than or equal to Vesting schedule as of date."));
        }

        [TestCase(41834, false)]
        [TestCase(41851, true)]
        public void ChangingCancellationDate(int tc, bool withDeu)
        {
            var awardType = AwardType.RSU;
            var numSharesGranted = 1000m;
            var awardDate = DateTime.Today.AddMonths(-30);

            ApiClient.CreateMarketPrices(FixtureEntityBin.Security.Id, Enumerable.Range(-5, 10).Select(x => awardDate.AddYears(1).AddDays(x)).ToArray());

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, FixtureEntityBin.Plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            if (withDeu)
                ((RSU)award).DividendEquivalentType = DividendEquivalentType.Stock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (withDeu)
                TestTemporaryEntities.CreateDividendEquivalentForAward(award.Id, GetNextName(), awardDate.AddDays(3), DividendEquivalentType.Stock, 12, 25m);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease, awardDate, awardDate.AddMonths(15));

            var cancellationPage = new GrantDetailsCancellations(Driver, awardType, award.Id, SecuredPage).Load().NewCancellation();

            cancellationPage.EnterCancellationDate(DateTime.Today);
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled),
                Is.EqualTo(new[] { false, false, true, true }));
            if (withDeu)
            {
                Assert.That(cancellationPage.DeuItems.Select(x => x.CancelEnabled),
                    Is.EqualTo(new[] { false, false, true, true }));
            }

            cancellationPage.EnterCancellationDate(DateTime.Today.AddYears(-1));
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled),
                Is.EqualTo(new[] { false, true, true, true }));
            if (withDeu)
            {
                Assert.That(cancellationPage.DeuItems.Select(x => x.CancelEnabled),
                    Is.EqualTo(new[] { false, true, true, true }));
            }

            cancellationPage.EnterEffectiveDate(DateTime.Today.AddYears(-2));
            cancellationPage.Items[1].EnterCancel(numSharesGranted / 4);
            var alert = cancellationPage.CancellationActions.ProcessCancellationsExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Effective date should be greater than or equal to Cancellation date."));

            cancellationPage.EnterEffectiveDate(DateTime.Today);
            cancellationPage.EnterCancellationDate(DateTime.Today.AddYears(-2));
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled),
                Is.EqualTo(new[] { false, true, true, true }));

            cancellationPage.Items[1].EnterCancel(100);
            cancellationPage.CancellationActions.ProcessCancellations();
        }

        [Test]
        public void CancellationBeforeDeferral_TC41837()
        {
            var numSharesGranted = 1000m;
            var awardDate = DateTime.Today.AddYears(-6);
            var deferralDate = DateTime.Today.AddMonths(-4);
            var cancellationDate = DateTime.Today.AddMonths(-8);
            var sharesToCancel = 100;

            var award = AwardFactory.CreateRSU(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award.ReleaseDateAfterDeferral = deferralDate;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var cancellationPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load().NewCancellation();
            cancellationPage.EnterCancellationDate(cancellationDate);
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled), Has.All.False);

            cancellationPage.EnterCancellationDate(awardDate.AddMonths(1));
            cancellationPage.Items[0].EnterCancel(sharesToCancel);
            cancellationPage.CancellationActions.ProcessCancellations();

            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.Process(award.AwardNumber, RsEventTypes.VestWithDeferral);

            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.SelectEventType(RsEventTypes.DeferredRelease);
            ProcessRsEventsPage.EnterGrantNumber(award.AwardNumber);
            ProcessRsEventsPage.SetDeferredReleaseDateRanges(awardDate, deferralDate.AddDays(-2));
            ProcessRsEventsPage.ViewRecordsOrNoRecords();
            Assert.That(ProcessRsEventsPage.NoRecordsDisplayed, Is.True);

            ProcessRsEventsPage.Reset();
            ProcessRsEventsPage.SelectEventType(RsEventTypes.DeferredRelease);
            ProcessRsEventsPage.EnterGrantNumber(award.AwardNumber);
            ProcessRsEventsPage.SetDeferredReleaseDateRanges(deferralDate.AddDays(-1), deferralDate.AddDays(1));
            ProcessRsEventsPage.ViewRecords();
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(4));

            var transactionList = ProcessRsEventsPage.ProcessAllRecords();
            transactionList.FilterByGrantNumberAndTransactionType(award.AwardNumber, TransactionType.RSTaxAtRelease);
            Assert.That(transactionList.Grid.Count, Is.EqualTo(4));
            Assert.That(transactionList.Grid.GetColumnOfDecimals(EquityTransactionsList.Column.EventShares).Sum(), Is.EqualTo(numSharesGranted - sharesToCancel));
        }

        [Test]
        public void CancellationAfterVestWithDeferral_TC41838()
        {
            var numSharesGranted = 1000m;
            var awardDate = DateTime.Today.AddYears(-6);
            var deferralDate = DateTime.Today.AddMonths(-4);
            var cancellationDate = awardDate.AddMonths(15);
            var sharesToCancel = 100;

            var award = AwardFactory.CreateRSU(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award.ReleaseDateAfterDeferral = deferralDate;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.Process(award.AwardNumber, RsEventTypes.VestWithDeferral, awardDate, awardDate.AddMonths(15));

            var cancellationPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load().NewCancellation();
            cancellationPage.EnterCancellationDate(cancellationDate);
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled), Is.EqualTo(new[] { false, true, true, true }));

            cancellationPage.Items[1].EnterCancel(sharesToCancel);
            var cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled), Is.EqualTo(new[] { sharesToCancel }));
        }

        [Test]
        public void CancellationAfterDeletingVestWithDeferral_TC41839()
        {
            var numSharesGranted = 1000m;
            var awardDate = DateTime.Today.AddYears(-6);
            var deferralDate = DateTime.Today.AddMonths(-4);
            var cancellationDate = awardDate.AddMonths(1);
            var sharesToCancel = 100;

            var award = AwardFactory.CreateRSU(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award.ReleaseDateAfterDeferral = deferralDate;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.Process(award.AwardNumber, RsEventTypes.VestWithDeferral, awardDate, awardDate.AddMonths(15));

            var cancellationPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load().NewCancellation();
            cancellationPage.EnterCancellationDate(cancellationDate);
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled), Is.EqualTo(new[] { false, true, true, true }));

            cancellationPage.Items[1].EnterCancel(sharesToCancel);
            var cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled), Is.EqualTo(new[] { sharesToCancel }));

            EquityTransactionsList.Load();
            EquityTransactionsList.FilterByGrantNumber(award.AwardNumber);
            EquityTransactionsList.Grid.SelectAll();
            EquityTransactionsList.Actions.DeleteSelectedAndConfirm();

            cancellationPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load().NewCancellation();
            cancellationPage.EnterCancellationDate(cancellationDate);
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled), Is.EqualTo(new[] { true, true, true, true }));

            cancellationPage.Items[0].EnterCancel(sharesToCancel);
            cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled), Is.EqualTo(new[] { sharesToCancel, sharesToCancel }));
        }

        [Test]
        public void VestWithDeferralAfterCancellation_TC41840()
        {
            var numSharesGranted = 1000m;
            var awardDate = DateTime.Today.AddYears(-6);
            var deferralDate = DateTime.Today.AddMonths(-4);
            var cancellationDate = awardDate.AddMonths(8);
            var sharesToCancel = 75;

            var award = AwardFactory.CreateRSU(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award.ReleaseDateAfterDeferral = deferralDate;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var cancellationPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load().NewCancellation();
            cancellationPage.EnterCancellationDate(cancellationDate);
            cancellationPage.Items[0].EnterCancel(sharesToCancel);
            cancellationPage.CancellationActions.ProcessCancellations();

            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.Process(award.AwardNumber, RsEventTypes.VestWithDeferral, awardDate, awardDate.AddMonths(15));

            var cancellationsPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.That(cancellationsPage.Items, Has.One.Items);
            Assert.That(cancellationsPage.Items.Single().DeleteCancellationEnabled, Is.False);

            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.Process(award.AwardNumber, RsEventTypes.DeferredRelease);

            var profilePage = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.That(profilePage.VestedDeferredAsDecimal, Is.EqualTo(numSharesGranted / 4 - sharesToCancel), "VestedDeferred");
            Assert.That(profilePage.VestedBalanceAsDecimal, Is.EqualTo(numSharesGranted - sharesToCancel), "VestedBalance");
            Assume.That(profilePage.VestedReleasedAsDecimal, Is.EqualTo(numSharesGranted / 4 - sharesToCancel),
                "VestedReleased / Bug 43123: Incorrect number of vested and released shares in the award profile after deferred release");
        }

        [TestCase(41820, AwardType.RSA, false)]
        [TestCase(41830, AwardType.RSU, false)]
        [TestCase(41847, AwardType.RSU, true)]
        public void AccelerationAfterCancellation(int tc, AwardType awardType, bool withDeu)
        {
            var numSharesGranted = 1000m;
            var numSharesPerTranche = numSharesGranted / 4;
            var cancellationPercentage = 25;
            var numSharesToCancelPerTranche = Math.Round(numSharesPerTranche * cancellationPercentage / 100, MidpointRounding.AwayFromZero);
            var awardDate = DateTime.Today.AddMonths(-15);
            var cancellationDate = awardDate.AddMonths(10);
            var deuAmount = 12;
            var deuFmv = 25m;
            var numDeuSharesPerTranche = numSharesPerTranche * deuAmount / deuFmv;
            var numDeuSharesToCancelPerTranche = Math.Round(numDeuSharesPerTranche * cancellationPercentage / 100, MidpointRounding.AwayFromZero);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, FixtureEntityBin.Plan.BusinessObject.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            if (withDeu)
                ((RSU)award).DividendEquivalentType = DividendEquivalentType.Stock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (withDeu)
                TestTemporaryEntities.CreateDividendEquivalentForAward(award.Id, GetNextName(), awardDate.AddDays(3), DividendEquivalentType.Stock, deuAmount, deuFmv);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease, awardDate, DateTime.Today);

            var cancellationPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load().NewCancellation();
            cancellationPage.ApplyPercentage(cancellationDate, cancellationDate, cancellationPercentage);
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled),
                Is.EqualTo(new[] { false, true, true, true }));
            Assert.That(cancellationPage.Items.Select(x => x.Cancel),
                Is.EqualTo(new[] { 0, numSharesToCancelPerTranche, numSharesToCancelPerTranche, numSharesToCancelPerTranche }));
            if (withDeu)
            {
                Assert.That(cancellationPage.DeuItems.Select(x => x.CancelEnabled),
                    Is.EqualTo(new[] { false, true, true, true }));
                Assert.That(cancellationPage.DeuItems.Select(x => x.Cancel),
                    Is.EqualTo(new[] { 0, numDeuSharesToCancelPerTranche, numDeuSharesToCancelPerTranche, numDeuSharesToCancelPerTranche }));
            }

            var cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled),
                Is.EqualTo(new[] { numSharesToCancelPerTranche, numSharesToCancelPerTranche, numSharesToCancelPerTranche }));
            if (withDeu)
            {
                Assert.That(cancellationsPage.Items.Select(x => x.DeSharesCancelled),
                    Is.EqualTo(new[] { numDeuSharesToCancelPerTranche, numDeuSharesToCancelPerTranche, numDeuSharesToCancelPerTranche }));
            }

            var vestingSchedulePage = new GrantDetailsVestingSchedule(Driver, awardType, award.Id, SecuredPage).Load();
            var newVestingScheduleModal = vestingSchedulePage.MaintenanceActions.NewVestingSchedule();
            newVestingScheduleModal.EnterDate(awardDate.AddMonths(11));
            var alert = newVestingScheduleModal.SaveExpectingError();
            Assert.That(alert.MessageText, Does.Contain("The system has detected a vest tranche is processed on or after the new As Of Date"));

            newVestingScheduleModal = vestingSchedulePage.MaintenanceActions.NewVestingSchedule();
            newVestingScheduleModal.EnterDate(awardDate.AddMonths(13));
            newVestingScheduleModal.Save();

            var modifyVestingScheduleModal = vestingSchedulePage.MaintenanceActions.ModifyVestingSchedule();
            modifyVestingScheduleModal.Segments[2].EnterShares(1);
            modifyVestingScheduleModal.Segments[1].EnterShares(numSharesGranted - numSharesPerTranche - 2);
            Assert.That(modifyVestingScheduleModal.Segments[3].SharesAsDecimal, Is.EqualTo(1));
            modifyVestingScheduleModal.Save();

            cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled),
                Is.EqualTo(new[] { false, true, false, false }));
            Assert.That(cancellationPage.Items.Select(x => x.Cancelled),
                Is.EqualTo(new[] { 0, numSharesToCancelPerTranche, numSharesToCancelPerTranche, numSharesToCancelPerTranche }));
            Assert.That(cancellationPage.Items.Select(x => x.Unvested),
                Is.EqualTo(new[] { 0, numSharesGranted - numSharesPerTranche - numSharesToCancelPerTranche - 2, 1 - numSharesToCancelPerTranche, 1 - numSharesToCancelPerTranche }));
            if (withDeu)
            {
                Assert.That(cancellationPage.DeuItems.Select(x => x.CancelEnabled),
                    Is.EqualTo(new[] { false, true, false, false }));
                Assert.That(cancellationPage.DeuItems.Select(x => x.Cancelled),
                    Is.EqualTo(new[] { 0, numDeuSharesToCancelPerTranche, numDeuSharesToCancelPerTranche, numDeuSharesToCancelPerTranche }));
            }

            cancellationsPage = GrantDetailsTabBar.OpenCancellations();
            cancellationsPage.Items[2].DeleteCancellation();
            cancellationsPage.Actions.Save();

            cancellationPage = cancellationsPage.NewCancellation();
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled),
                Is.EqualTo(new[] { false, true, false, true }));
            if (withDeu)
            {
                Assert.That(cancellationPage.DeuItems.Select(x => x.CancelEnabled),
                    Is.EqualTo(new[] { false, true, false, true }));
            }

            var expectedUnvested = new[] { 0, numSharesGranted - numSharesPerTranche - numSharesToCancelPerTranche - 2, 1 - numSharesToCancelPerTranche, 1 };
            Assert.That(cancellationPage.Items.Select(x => x.Unvested), Is.EqualTo(expectedUnvested));

            cancellationPage.ApplyPercentage(DateTime.Today, DateTime.Today, 25);
            Assert.That(cancellationPage.Items.Select(x => x.Cancel),
                Is.EqualTo(expectedUnvested.Select(x => Math.Truncate(x * cancellationPercentage / 100m))));

            alert = cancellationPage.CancellationActions.ProcessCancellationsExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Cancel/Forfeit should be greater than or equal to 0."));
        }

        [TestCase(41821, AwardType.RSA, false)]
        [TestCase(41831, AwardType.RSU, false)]
        [TestCase(41848, AwardType.RSU, true)]
        public void CancellationAfterTermination(int tc, AwardType awardType, bool withDeu)
        {
            int numSharesGranted = 1000;
            var awardDate = DateTime.Today.AddMonths(-30);
            var terminationDate = awardDate.AddMonths(14);
            var cancellationDate = awardDate.AddMonths(16);
            var deuAmount = 12;
            var deuFmv = 25m;
            var deuShares = numSharesGranted * deuAmount / deuFmv;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            ApiClient.CreateMarketPrices(FixtureEntityBin.Security.Id, Enumerable.Range(-5, 10).Select(x => awardDate.AddYears(1).AddDays(x)).ToArray());

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, FixtureEntityBin.Plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            if (withDeu)
                ((RSU)award).DividendEquivalentType = DividendEquivalentType.Stock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetTerminationOverride(TerminationType.Voluntary, TerminationAction.Forfeit, TerminationExercisePeriod.Days, 0);
            ApiClient.UpdateAward(award);

            if (withDeu)
                TestTemporaryEntities.CreateDividendEquivalentForAward(award.Id, GetNextName(), awardDate.AddDays(3), DividendEquivalentType.Stock, 12, 25m);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease, awardDate, awardDate.AddMonths(18));

            var participantDetailsProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantDetailsProfile.Load().Terminate(terminationDate, TermReason.Voluntary);

            var cancellationPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load().NewCancellation();
            cancellationPage.EnterCancellationDate(cancellationDate);
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled), Has.All.False);
            Assert.That(cancellationPage.Items.Select(x => x.Cancelled), Is.EqualTo(new[] { 0, numSharesGranted / 4, numSharesGranted / 4, numSharesGranted / 4 }));
            if (withDeu)
                Assert.That(cancellationPage.DeuItems.Select(x => x.Cancelled), Is.EqualTo(new[] { 0, deuShares / 4, deuShares / 4, deuShares / 4 }));

            var statusHistoryDialog = participantDetailsProfile.Load().OpenStatusHistory();
            statusHistoryDialog.Items.Last().Delete();
            statusHistoryDialog.Save();

            cancellationPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load().NewCancellation();
            cancellationPage.EnterCancellationDate(cancellationDate);
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled), Is.EqualTo(new[] { false, true, true, true }));
            if (withDeu)
                Assert.That(cancellationPage.DeuItems.Select(x => x.CancelEnabled), Is.EqualTo(new[] { false, true, true, true }));

            cancellationPage.Items[1].EnterCancel(101);
            cancellationPage.Items[2].EnterCancel(102);
            cancellationPage.Items[3].EnterCancel(103);
            if (withDeu)
            {
                cancellationPage.DeuItems[1].EnterCancel(6);
                cancellationPage.DeuItems[2].EnterCancel(7);
                cancellationPage.DeuItems[3].EnterCancel(8);
            }
            var cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();

            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled), Is.EqualTo(new[] { 101, 102, 103 }));
            if (withDeu)
                Assert.That(cancellationsPage.Items.Select(x => x.DeSharesCancelled), Is.EqualTo(new[] { 6, 7, 8 }));
        }

        [TestCase(41855, AwardType.PSUM)]
        [TestCase(41856, AwardType.PSSM)]
        public void CancellationBeforeMultiplierVesting(int tc, AwardType awardType)
        {
            var numSharesGranted = 1000m;
            var awardDate = DateTime.Today.AddMonths(-30);
            var cancellationDate = awardDate.AddMonths(1);
            var cancellationPercentage = 10;
            var numSharesPerTranche = numSharesGranted / 4;
            var performanceFactor = 70;
            var expectedBankedSharesPerCycle = Math.Round(numSharesPerTranche * (100 - cancellationPercentage) * performanceFactor / 10000m, MidpointRounding.AwayFromZero);
            var expectedCancelledSharesPerCycle = Math.Round(numSharesPerTranche * (100 - cancellationPercentage) / 100m, MidpointRounding.AwayFromZero) - expectedBankedSharesPerCycle;

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var cancellationPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load().NewCancellation();
            cancellationPage.ApplyPercentage(cancellationDate, cancellationDate, cancellationPercentage);
            var cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled),
                Has.Exactly(4).Items.And.All.EqualTo(numSharesPerTranche * cancellationPercentage / 100m));

            var awardProfilePage = GrantDetailsTabBar.OpenProfile();
            Assert.That(awardProfilePage.CancelledSharesAsDecimal, Is.EqualTo(numSharesGranted * cancellationPercentage / 100m));
            Assert.That(awardProfilePage.VestedBalanceAsDecimal, Is.EqualTo(numSharesGranted * (100 - cancellationPercentage) / 100m / 2));
            Assert.That(awardProfilePage.OutstandingSharesAsDecimal, Is.EqualTo(numSharesGranted * (100 - cancellationPercentage) / 100m / 2));

            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, performanceFactor, awardDate, DateTime.Today);

            var awardPerformancePage = new GrantDetailsPerformance(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.That(awardPerformancePage.ActualSharesEarnedAsDecimal, Is.EqualTo(expectedBankedSharesPerCycle * 2));
            Assert.That(awardPerformancePage.CycleSegmentRows.Select(r => r.CycleSharesCancelled),
                Is.EqualTo(new[] { expectedCancelledSharesPerCycle, expectedCancelledSharesPerCycle, 0, 0 }));
            Assert.That(awardPerformancePage.CycleSegmentRows.Select(r => r.BankedSharesForCycle),
                Is.EqualTo(new[] { expectedBankedSharesPerCycle, expectedBankedSharesPerCycle, 0, 0 }));
        }

        [TestCase(41853, AwardType.PSUB)]
        [TestCase(41854, AwardType.PSSB)]
        public void CancellationBeforeBanking(int tc, AwardType awardType)
        {
            var numSharesGranted = 1000m;
            var awardDate = DateTime.Today.AddMonths(-30);
            var cancellationDate = awardDate.AddMonths(1);
            var cancellationPercentage = 30;
            var numSharesPerTranche = numSharesGranted / 8;
            var expectedSharesToCancelManually = numSharesGranted * cancellationPercentage / 100m;

            var performanceFactors = new[] { 60, 115, 107, 85 };
            var expectedBankedShares = new[]
            {
                new[]
                {
                    performanceFactors[0],
                    performanceFactors[0],
                    performanceFactors[1],
                    performanceFactors[1]
                },
                new[]
                {
                    performanceFactors[2],
                    performanceFactors[2],
                    performanceFactors[3],
                    performanceFactors[3]
                }
            }.Select(pfs => pfs.Select(pf => numSharesPerTranche + Math.Truncate(numSharesPerTranche * (pf - 100) / 100m)));

            var expectedCancelledShares = expectedBankedShares.Select(pfs => pfs.Select(x => Math.Max(0, numSharesPerTranche - x)));
            var expectedIncrementalShares = expectedBankedShares.Select(pfs => pfs.Select(x => Math.Max(0, x - numSharesPerTranche)));

            var expectedTotalBankedShares = expectedBankedShares.Sum(pfs => pfs.Sum());
            var expectedTotalPerformanceCancelledShares = expectedCancelledShares.Sum(pfs => pfs.Sum());
            var expectedTotalIncrementalShares = expectedIncrementalShares.Sum(pfs => pfs.Sum());

            var metrics = new[] { "Goal A", "Goal B", "Goal C", "Goal D" };
            var performanceMetricSegments = Enumerable.Range(0, 4).Select(i =>
                new PerformanceMetricSegment
                {
                    MetricNumber = i + 1,
                    MetricName = metrics[i],
                    PercentOfCycleSegmentShares = 25,
                    MinimumPerformanceFactor = 10,
                    MaximumPerformanceFactor = 500
                }
            ).ToList();

            var performanceCycleSegments = new[] { 1, 2 }.Select(i =>
                new PerformanceCycleSegment
                {
                    CycleNumber = i,
                    Time = 6,
                    Unit = "Month(s)",
                    PercentSharesGranted = 50,
                    PerformanceMetricSegments = performanceMetricSegments
                }
            );

            var performanceCycle = new PerformanceCycleParameter()
            {
                PerformanceAwardType = PerformanceAwardType.Banking,
                CycleScheduleName = GetNextName(),
                UseGrantDateForCycleStartFlag = "Y"
            };
            performanceCycle.StockOptionPlans.Add(TestData.PlanId.OptionPlan, TestData.PlanName.OptionPlan);
            performanceCycle.PerformanceCycleSegments.AddRange(performanceCycleSegments);

            performanceCycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(performanceCycle);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.OneYear, performanceCycle.Id, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var cancellationPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load().NewCancellation();
            cancellationPage.ApplyPercentage(cancellationDate, cancellationDate, cancellationPercentage);
            var cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled), Is.EqualTo(new[] { expectedSharesToCancelManually }));

            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.SelectEventType(PerformanceEventType.PerformanceBanking);
            ProcessPerformanceEvents.EnterPerformanceFactor(60);
            ProcessPerformanceEvents.ClearCycleDateRange();
            ProcessPerformanceEvents.ViewRecords();

            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, new[] { metrics[0], metrics[1] }, performanceFactors[0]);
            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, new[] { metrics[2], metrics[3] }, performanceFactors[1]);
            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, new[] { metrics[0], metrics[1] }, performanceFactors[2]);
            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, new[] { metrics[2], metrics[3] }, performanceFactors[3]);

            ProcessPerformanceEvents.Load().VestWithReleaseBanking(award.AwardNumber);

            var awardPerformancePage = new GrantDetailsPerformance(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.That(awardPerformancePage.ActualSharesEarnedAsDecimal, Is.EqualTo(expectedTotalBankedShares - expectedSharesToCancelManually));
            Assert.That(awardPerformancePage.CancelledSharesAsDecimal, Is.EqualTo(expectedTotalPerformanceCancelledShares));
            Assert.That(awardPerformancePage.IncrementalSharesAsDecimal, Is.EqualTo(expectedTotalIncrementalShares));
            Assert.That(awardPerformancePage.CycleSegmentRows.Select(r => r.BankedSharesForCycle), Is.EqualTo(expectedBankedShares.Select(pfs => pfs.Sum())));
            Assert.That(awardPerformancePage.CycleSegmentRows.Select(r => r.CycleSharesCancelled), Is.EqualTo(expectedCancelledShares.Select(pfs => pfs.Sum())));
            Assert.That(awardPerformancePage.CycleSegmentRows.Select(r => r.CycleIncrementalShares), Is.EqualTo(expectedIncrementalShares.Select(pfs => pfs.Sum())));
            Assert.That(awardPerformancePage.MetricSegmentRows.Select(r => r.MetricCancelledShares), Is.EqualTo(expectedCancelledShares.SelectMany(pfs => pfs)));
            Assert.That(awardPerformancePage.MetricSegmentRows.Select(r => r.MetricIncrementalShares), Is.EqualTo(expectedIncrementalShares.SelectMany(pfs => pfs)));

            var awardCancellationsPage = GrantDetailsTabBar.OpenCancellations();
            Assert.That(awardCancellationsPage.Items.Select(r => r.SharesCancelled), Is.EquivalentTo(expectedCancelledShares.SelectMany(x => x).Where(x => x > 0).Concat(new[] { expectedSharesToCancelManually })));

            var awardProfilePage = GrantDetailsTabBar.OpenProfile();
            Assume.That(awardProfilePage.VestedReleasedAsDecimal, Is.EqualTo(expectedTotalBankedShares - expectedSharesToCancelManually),
                "Bug 40887: Release after banking doesn't take manual cancellations into account");
            Assert.That(awardProfilePage.VestedBalanceAsDecimal, Is.EqualTo(expectedTotalBankedShares - expectedSharesToCancelManually),
                "Bug 40887: Release after banking doesn't take manual cancellations into account");
            Assert.That(awardProfilePage.CancelledSharesAsDecimal, Is.EqualTo(
                expectedTotalPerformanceCancelledShares + expectedSharesToCancelManually));
            Assert.That(awardProfilePage.OutstandingSharesAsDecimal, Is.Zero);

            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedTotalBankedShares - expectedSharesToCancelManually),
                "Bug 40887: Release after banking doesn't take manual cancellations into account");

            GrantsList.Load();
            GrantsList.Grid.CustomizeColumns().MakeColumnsSelected(GrantsList.Column.CancelledShares).Ok();
            GrantsList.Grid.ScrollToColumn(GrantsList.Column.CancelledShares);
            GrantsList.FilterByGrantNumber(award.AwardNumber);
            Assert.That(GrantsList.Grid.GetColumnOfDecimals(GrantsList.Column.CancelledShares).Single(), Is.EqualTo(
                expectedTotalPerformanceCancelledShares + expectedSharesToCancelManually));
        }

        [Test]
        public void PartialCancellationWithDeu_TC41857()
        {
            var numSharesGranted = 2000m;
            var sharesPerTranche = numSharesGranted / 4;
            var deuAmount = 12;
            var deuFmv = 25;
            var deuSharesPerTranche = sharesPerTranche * deuAmount / deuFmv;
            var cancellationPercentage = 50m;
            var awardDate = DateTime.Today.AddMonths(-15);
            var cancellationDate = DateTime.Today.AddMonths(-2);
            var deuDate = awardDate.AddMonths(1);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            var deConfiguration = plan.DividendEquivalentConfigurations.Single(c => c.AwardType == AwardType.RSU);
            deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            NewDividend.Reload();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(deuDate);
            NewDividend.EnterPaymentIssueDate(deuDate);
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuPlan(plan.PlanName);
            NewDividend.SelectDeuStockPaymentMethodAndDismissWarning();
            NewDividend.EnterAmount(deuAmount);
            NewDividend.EnterFmvForExerciseDate(deuFmv);
            var dividendPreviewPage = NewDividend.Actions.PreviewDividendDeuCreation();
            Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1));
            dividendPreviewPage.ProcessAll();

            var cancellationsPage = new GrantDetailsCancellations(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            var cancellationPage = cancellationsPage.NewCancellation();
            cancellationPage.ApplyPercentage(cancellationDate, cancellationDate, cancellationPercentage);
            var expectedSharesCancelledPerTranche = sharesPerTranche * cancellationPercentage / 100m;
            var expectedDeuSharesCancelledPerTranche = deuSharesPerTranche * cancellationPercentage / 100m;
            Assert.That(cancellationPage.Items.Select(x => x.Cancel), Is.EqualTo(
                new[] { 0, expectedSharesCancelledPerTranche, expectedSharesCancelledPerTranche, expectedSharesCancelledPerTranche }));
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled), Is.EqualTo(
                new[] { false, true, true, true }));
            Assert.That(cancellationPage.DeuItems.Select(x => x.Cancel), Is.EqualTo(
                new[] { 0, expectedDeuSharesCancelledPerTranche, expectedDeuSharesCancelledPerTranche, expectedDeuSharesCancelledPerTranche }));
            Assert.That(cancellationPage.DeuItems.Select(x => x.CancelEnabled), Is.EqualTo(
                new[] { false, true, true, true }));

            cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled),
                Has.Exactly(3).Items.And.All.EqualTo(expectedSharesCancelledPerTranche));
            Assert.That(cancellationsPage.Items.Select(x => x.DeSharesCancelled),
                Has.Exactly(3).Items.And.All.EqualTo(expectedDeuSharesCancelledPerTranche));

            cancellationPage = cancellationsPage.NewCancellation();
            cancellationPage.ApplyPercentage(cancellationDate, cancellationDate, cancellationPercentage);
            var expectedSharesCancelledPerTranche2 = sharesPerTranche * cancellationPercentage * (100 - cancellationPercentage) / 10000m;
            var expectedDeuSharesCancelledPerTranche2 = deuSharesPerTranche * cancellationPercentage * (100 - cancellationPercentage) / 10000m;
            Assert.That(cancellationPage.Items.Select(x => x.Cancel), Is.EqualTo(
                new[] { 0, expectedSharesCancelledPerTranche2, expectedSharesCancelledPerTranche2, expectedSharesCancelledPerTranche2 }));
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled), Is.EqualTo(
                new[] { false, true, true, true }));
            Assert.That(cancellationPage.DeuItems.Select(x => x.Cancel), Is.EqualTo(
                new[] { 0, expectedDeuSharesCancelledPerTranche2, expectedDeuSharesCancelledPerTranche2, expectedDeuSharesCancelledPerTranche2 }));
            Assert.That(cancellationPage.DeuItems.Select(x => x.CancelEnabled), Is.EqualTo(
                new[] { false, true, true, true }));

            cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled), Is.EquivalentTo(new[]
            {
                expectedSharesCancelledPerTranche, expectedSharesCancelledPerTranche, expectedSharesCancelledPerTranche,
                expectedSharesCancelledPerTranche2, expectedSharesCancelledPerTranche2, expectedSharesCancelledPerTranche2
            }));
            Assert.That(cancellationsPage.Items.Select(x => x.DeSharesCancelled), Is.EquivalentTo(new[]
            {
                expectedDeuSharesCancelledPerTranche, expectedDeuSharesCancelledPerTranche, expectedDeuSharesCancelledPerTranche,
                expectedDeuSharesCancelledPerTranche2, expectedDeuSharesCancelledPerTranche2, expectedDeuSharesCancelledPerTranche2
            }));

            var expectedSharesReleasedPerTranche = sharesPerTranche * (100 - cancellationPercentage) * (100 - cancellationPercentage) / 10000m;
            var expectedDeuSharesReleasedPerTranche = deuSharesPerTranche * (100 - cancellationPercentage) * (100 - cancellationPercentage) / 10000m;
            var expectedDeuSharesCancelled = (deuSharesPerTranche - expectedDeuSharesReleasedPerTranche) * 3;

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            var transactionsPage = new GrantDetailsTransactions(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            Assert.That(transactionsPage.TaxableEventsGrid.GetColumnOfDecimals(GrantDetailsTransactions.TaxableEventsGridColumn.AwardSharesTaxed), Is.EqualTo(
                new[] { sharesPerTranche, expectedSharesReleasedPerTranche, expectedSharesReleasedPerTranche, expectedSharesReleasedPerTranche }));
            Assert.That(transactionsPage.TaxableEventsGrid.GetColumnOfDecimals(GrantDetailsTransactions.TaxableEventsGridColumn.DeSharesTaxed), Is.EqualTo(
                new[] { deuSharesPerTranche, expectedDeuSharesReleasedPerTranche, expectedDeuSharesReleasedPerTranche, expectedDeuSharesReleasedPerTranche }));
            Assert.That(transactionsPage.DividendEquivalentsGrid.GetColumnOfDecimals(GrantDetailsTransactions.DividendEquivalentsGridColumn.SharesAwarded), Is.EqualTo(
                new[] { deuSharesPerTranche * 4 }));
            Assert.That(transactionsPage.DividendEquivalentsGrid.GetColumnOfDecimals(GrantDetailsTransactions.DividendEquivalentsGridColumn.DeSharesCancelled), Is.EqualTo(
                new[] { expectedDeuSharesCancelled }));

            var profilePage = new GrantDetailsProfile(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            Assert.That(profilePage.VestedReleasedAsDecimal, Is.EqualTo(sharesPerTranche + deuSharesPerTranche));
            Assert.That(profilePage.CancelledSharesAsDecimal, Is.EqualTo(sharesPerTranche * 3 * (cancellationPercentage / 100m + cancellationPercentage * cancellationPercentage / 10000m)));
            Assert.That(profilePage.OutstandingSharesAsDecimal, Is.EqualTo((expectedSharesReleasedPerTranche + expectedDeuSharesReleasedPerTranche) * 3));
            Assert.That(profilePage.VestedBalanceAsDecimal, Is.EqualTo(sharesPerTranche + deuSharesPerTranche),
                "Bug: DE shares are double-counted in Vested Shares calculation");
        }

        [Test]
        public void PartialCancellationWithMultipleDeus_TC42794()
        {
            var numSharesGranted = 2000m;
            var sharesPerTranche = numSharesGranted / 4;
            var deuAmount = 3;
            var deuFmv = 5;
            var deuSharesPerTranche1 = sharesPerTranche * deuAmount / deuFmv;
            var deuSharesPerTranche2 = Math.Floor((sharesPerTranche + deuSharesPerTranche1) * deuAmount / deuFmv);
            var deuSharesPerTranche3 = Math.Floor((sharesPerTranche + deuSharesPerTranche1 + deuSharesPerTranche2) * deuAmount / deuFmv);
            var awardDate = DateTime.Today.AddMonths(-1);
            var cancellationDate = DateTime.Today.AddMonths(-2);
            var deuDates = new[] { awardDate.AddMonths(2), awardDate.AddMonths(4), awardDate.AddMonths(6) };

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            var deConfiguration = plan.DividendEquivalentConfigurations.Single(c => c.AwardType == AwardType.RSU);
            deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            foreach (var deuDate in deuDates)
            {
                NewDividend.Reload();
                NewDividend.EnterIdentifier(GetNextName());
                NewDividend.EnterRecordDate(deuDate);
                NewDividend.EnterPaymentIssueDate(deuDate);
                NewDividend.TypeDeu.Select();
                NewDividend.SelectDeuPlan(plan.PlanName);
                NewDividend.SelectDeuStockPaymentMethodAndDismissWarning();
                NewDividend.EnterAmount(deuAmount);
                NewDividend.EnterFmvForExerciseDate(deuFmv);
                var dividendPreviewPage = NewDividend.Actions.PreviewDividendDeuCreation();
                Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1));
                dividendPreviewPage.ProcessAll();
            }

            var cancellationsPage = new GrantDetailsCancellations(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            var cancellationPage = cancellationsPage.NewCancellation();
            Assert.That(cancellationPage.Items.Select(x => x.Unvested), Is.EqualTo(
                new[] { sharesPerTranche, sharesPerTranche, sharesPerTranche, sharesPerTranche }));
            Assert.That(cancellationPage.Items.Select(x => x.CancelEnabled), Is.All.True);
            Assert.That(cancellationPage.DeuItems.Select(x => x.Unvested), Is.EqualTo(new[] {
                    deuSharesPerTranche1, deuSharesPerTranche1, deuSharesPerTranche1, deuSharesPerTranche1,
                    deuSharesPerTranche2, deuSharesPerTranche2, deuSharesPerTranche2, deuSharesPerTranche2,
                    deuSharesPerTranche3, deuSharesPerTranche3, deuSharesPerTranche3, deuSharesPerTranche3}));
            Assert.That(cancellationPage.DeuItems.Select(x => x.CancelEnabled), Is.All.True);

            cancellationPage.Items[2].EnterCancel(cancellationPage.Items[2].Unvested);
            cancellationPage.Items[3].EnterCancel(cancellationPage.Items[3].Unvested);
            Assert.That(cancellationPage.DeuItems.Select(x => x.Cancel), Is.EqualTo(new[] {
                    0, 0, deuSharesPerTranche1, deuSharesPerTranche1,
                    0, 0, deuSharesPerTranche2, deuSharesPerTranche2,
                    0, 0, deuSharesPerTranche3, deuSharesPerTranche3}));
            //cancellationPage.DeuItems[2].EnterCancel(cancellationPage.DeuItems[2].Unvested);
            //cancellationPage.DeuItems[3].EnterCancel(cancellationPage.DeuItems[3].Unvested);
            //cancellationPage.DeuItems[6].EnterCancel(cancellationPage.DeuItems[6].Unvested);
            //cancellationPage.DeuItems[7].EnterCancel(cancellationPage.DeuItems[7].Unvested);
            //cancellationPage.DeuItems[10].EnterCancel(cancellationPage.DeuItems[10].Unvested);
            //cancellationPage.DeuItems[11].EnterCancel(cancellationPage.DeuItems[11].Unvested);

            cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled),
                Has.Exactly(2).Items.And.All.EqualTo(sharesPerTranche));
            Assert.That(cancellationsPage.Items.Select(x => x.DeSharesCancelled),
                Has.Exactly(2).Items.And.All.EqualTo(deuSharesPerTranche1 + deuSharesPerTranche2 + deuSharesPerTranche3));
        }

        [Test]
        public void TerminationAfterPartialCancellationWithDeu_TC41858_TC41859_TC41860()
        {
            var numSharesGranted = 2000m;
            var sharesPerTranche = numSharesGranted / 4;
            var deuAmount = 12;
            var deuFmv = 25;
            var deuSharesPerTranche = sharesPerTranche * deuAmount / deuFmv;
            var cancellationPercentage = 50m;
            var awardDate = DateTime.Today.AddMonths(-15);
            var cancellationDate = DateTime.Today.AddMonths(-2);
            var terminationDate = cancellationDate.AddDays(3);
            var deuDate = awardDate.AddMonths(1);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSU(equityHolder.Id, FixtureEntityBin.Plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award.DividendEquivalentType = DividendEquivalentType.Stock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            TestTemporaryEntities.CreateDividendEquivalentForAward(award.Id, GetNextName(), deuDate, DividendEquivalentType.Stock, deuAmount, deuFmv);

            var cancellationsPage = new GrantDetailsCancellations(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            var cancellationPage = cancellationsPage.NewCancellation();
            cancellationPage.ApplyPercentage(cancellationDate, cancellationDate, cancellationPercentage);
            cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();

            cancellationPage = cancellationsPage.NewCancellation();
            cancellationPage.ApplyPercentage(cancellationDate, cancellationDate, cancellationPercentage);
            var expectedSharesCancelledPerTranche2 = sharesPerTranche * cancellationPercentage * (100 - cancellationPercentage) / 10000m;
            var expectedDeuSharesCancelledPerTranche2 = deuSharesPerTranche * cancellationPercentage * (100 - cancellationPercentage) / 10000m;
            cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();

            var expectedSharesCancelledPerTranche = sharesPerTranche * cancellationPercentage / 100m;
            var expectedDeuSharesCancelledPerTranche = deuSharesPerTranche * cancellationPercentage / 100m;
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled), Is.EquivalentTo(new[]
            {
                expectedSharesCancelledPerTranche, expectedSharesCancelledPerTranche, expectedSharesCancelledPerTranche,
                expectedSharesCancelledPerTranche2, expectedSharesCancelledPerTranche2, expectedSharesCancelledPerTranche2
            }));
            Assert.That(cancellationsPage.Items.Select(x => x.DeSharesCancelled), Is.EquivalentTo(new[]
            {
                expectedDeuSharesCancelledPerTranche, expectedDeuSharesCancelledPerTranche, expectedDeuSharesCancelledPerTranche,
                expectedDeuSharesCancelledPerTranche2, expectedDeuSharesCancelledPerTranche2, expectedDeuSharesCancelledPerTranche2
            }));

            var participantDetailsProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();

            participantDetailsProfile.SelectStatus(EquityHolderStatus.Terminated);
            participantDetailsProfile.EnterStatusAsOf(cancellationDate.AddDays(-1));
            participantDetailsProfile.SelectTerminationType(TermReason.Voluntary);
            var alert = participantDetailsProfile.Actions.SaveAndContinueExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Termination date cannot be prior to any cancellation as of date."));

            participantDetailsProfile.Reload().Terminate(terminationDate, TermReason.Voluntary);

            cancellationsPage = new GrantDetailsCancellations(Driver, AwardType.RSU, award.Id, SecuredPage).Load();

            var expectedSharesCancelledPerTranche3 = sharesPerTranche - expectedSharesCancelledPerTranche - expectedSharesCancelledPerTranche2;
            var expectedDeuSharesCancelledPerTranche3 = deuSharesPerTranche - expectedDeuSharesCancelledPerTranche - expectedDeuSharesCancelledPerTranche2;
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled), Is.EquivalentTo(new[]
            {
                expectedSharesCancelledPerTranche, expectedSharesCancelledPerTranche, expectedSharesCancelledPerTranche,
                expectedSharesCancelledPerTranche2, expectedSharesCancelledPerTranche2, expectedSharesCancelledPerTranche2,
                expectedSharesCancelledPerTranche3, expectedSharesCancelledPerTranche3, expectedSharesCancelledPerTranche3
            }), "SharesCancelled");
            Assert.That(cancellationsPage.Items.Select(x => x.DeSharesCancelled), Is.EquivalentTo(new[]
            {
                expectedDeuSharesCancelledPerTranche, expectedDeuSharesCancelledPerTranche, expectedDeuSharesCancelledPerTranche,
                expectedDeuSharesCancelledPerTranche2, expectedDeuSharesCancelledPerTranche2, expectedDeuSharesCancelledPerTranche2,
                expectedDeuSharesCancelledPerTranche3, expectedDeuSharesCancelledPerTranche3, expectedDeuSharesCancelledPerTranche3
            }), "DeSharesCancelled");

            var statusHistoryDialog = participantDetailsProfile.Load().OpenStatusHistory();
            statusHistoryDialog.Items.Last().Delete();
            statusHistoryDialog.Save();

            cancellationsPage.Load();
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled), Is.EquivalentTo(new[]
            {
                expectedSharesCancelledPerTranche, expectedSharesCancelledPerTranche, expectedSharesCancelledPerTranche,
                expectedSharesCancelledPerTranche2, expectedSharesCancelledPerTranche2, expectedSharesCancelledPerTranche2
            }), "SharesCancelled");
            Assert.That(cancellationsPage.Items.Select(x => x.DeSharesCancelled), Is.EquivalentTo(new[]
            {
                expectedDeuSharesCancelledPerTranche, expectedDeuSharesCancelledPerTranche, expectedDeuSharesCancelledPerTranche,
                expectedDeuSharesCancelledPerTranche2, expectedDeuSharesCancelledPerTranche2, expectedDeuSharesCancelledPerTranche2
            }), "DeSharesCancelled");
        }

        [Test]
        public void TerminationAfterSingleTranchePartialCancellationWithDeu_TC41858()
        {
            var numSharesGranted = 500m;
            var deuAmount = 12;
            var deuFmv = 25;
            var deuShares = numSharesGranted * deuAmount / deuFmv;
            var awardDate = DateTime.Today.AddMonths(-15);
            var cancellationDate = awardDate.AddMonths(2);
            var terminationDate = cancellationDate.AddDays(3);
            var deuDate = awardDate.AddMonths(1);
            var sharesToCancel1 = 1;
            var sharesToCancel2 = 2;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSU(equityHolder.Id, FixtureEntityBin.Plan.Id, TestData.VestingTemplateId.OneYear, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award.DividendEquivalentType = DividendEquivalentType.Stock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            TestTemporaryEntities.CreateDividendEquivalentForAward(award.Id, GetNextName(), deuDate, DividendEquivalentType.Stock, deuAmount, deuFmv);

            var cancellationsPage = new GrantDetailsCancellations(Driver, AwardType.RSU, award.Id, SecuredPage).Load();

            var cancellationPage = cancellationsPage.NewCancellation();
            cancellationPage.EnterCancellationDate(cancellationDate);
            cancellationPage.Items.Single().EnterCancel(sharesToCancel1);
            cancellationPage.DeuItems.Single().EnterCancel(sharesToCancel1);
            cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();

            cancellationPage = cancellationsPage.NewCancellation();
            cancellationPage.EnterCancellationDate(cancellationDate);
            cancellationPage.Items.Single().EnterCancel(sharesToCancel2);
            cancellationPage.DeuItems.Single().EnterCancel(sharesToCancel2);
            cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();

            var participantDetailsProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantDetailsProfile.Load().Terminate(terminationDate, TermReason.Voluntary);

            cancellationsPage = new GrantDetailsCancellations(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled).ToArray(), Is.EqualTo(
                new[] { sharesToCancel1, sharesToCancel2, numSharesGranted - sharesToCancel1 - sharesToCancel2 }), "SharesCancelled");
            Assert.That(cancellationsPage.Items.Select(x => x.DeSharesCancelled).ToArray(), Is.EqualTo(
                new[] { sharesToCancel1, sharesToCancel2, deuShares - sharesToCancel1 - sharesToCancel2 }), "DeSharesCancelled");
        }

        [Test]
        public void DontAllowTerminationBeforeCancellation_TC42015()
        {
            var numSharesGranted = 500m;
            var awardDate = DateTime.Today.AddYears(-5);
            var cancellationDate = awardDate.AddMonths(11);
            //var terminationDate = cancellationDate.AddDays(3);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSU(equityHolder.Id, FixtureEntityBin.Plan.Id, TestData.VestingTemplateId.OneYear, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var cancellationsPage = new GrantDetailsCancellations(Driver, AwardType.RSU, award.Id, SecuredPage).Load();

            var cancellationPage = cancellationsPage.NewCancellation();
            cancellationPage.ApplyPercentage(cancellationDate, cancellationDate, 25);
            cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();

            var participantDetailsProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();
            participantDetailsProfile.SelectStatus(EquityHolderStatus.Terminated);
            participantDetailsProfile.EnterStatusAsOf(cancellationDate.AddDays(-1));
            participantDetailsProfile.SelectTerminationType(TermReason.Voluntary);
            var alert = participantDetailsProfile.Actions.SaveAndContinueExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Termination date cannot be prior to any cancellation as of date."));

            participantDetailsProfile.EnterStatusAsOf(cancellationDate.AddDays(1));
            participantDetailsProfile.Actions.SaveAndContinue();
        }

        [Test]
        public void CancellationOnVestingDate()
        {
            var numSharesGranted = 800m;
            var sharesPerTranche = numSharesGranted / 4;
            var awardDate = DateTime.Today.AddYears(-5);
            var cancellationPercentage = 25;
            var expectedManualCancelledShares = sharesPerTranche * cancellationPercentage / 100m;
            var expectedCancelledSharesOnTermination = sharesPerTranche - expectedManualCancelledShares;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSU(equityHolder.Id, FixtureEntityBin.Plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var cancellationDate = award.VestingSchedules.Single().VestingSegments[1].VestDate;
            var terminationDate = award.VestingSchedules.Single().VestingSegments[1].VestDate;

            var cancellationsPage = new GrantDetailsCancellations(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            var cancellationPage = cancellationsPage.NewCancellation();
            cancellationPage.ApplyPercentage(cancellationDate, cancellationDate, cancellationPercentage);
            Assert.That(cancellationPage.Items.Select(x => x.Cancel), Is.EqualTo(new[]
            {
                0, expectedManualCancelledShares, expectedManualCancelledShares, expectedManualCancelledShares
            }));
            cancellationPage.CancellationActions.ProcessCancellations();

            var participantDetailsProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();
            participantDetailsProfile.Terminate(terminationDate, TermReason.DueToRetirement);

            cancellationsPage = new GrantDetailsCancellations(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled), Is.EquivalentTo(new[]
            {
                expectedManualCancelledShares, expectedManualCancelledShares, expectedManualCancelledShares,
                expectedCancelledSharesOnTermination, expectedCancelledSharesOnTermination
            }));
            Assert.That(cancellationsPage.Items.Select(x => x.DeleteCancellationEnabled), Is.All.True);

            var statusHistoryDialog = participantDetailsProfile.Load().OpenStatusHistory();
            statusHistoryDialog.Items.Last().Delete();
            statusHistoryDialog.Save();

            cancellationsPage.Load();
            Assert.That(cancellationsPage.Items.Select(x => x.SharesCancelled), Is.EquivalentTo(new[]
            {
                expectedManualCancelledShares, expectedManualCancelledShares, expectedManualCancelledShares
            }));
        }

        [Test]
        public void NewCancellationHelpPage_TC42016()
        {
            var award = AwardFactory.CreateRSU(equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.FourYear25);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load().NewCancellation();
            var helpPage = NavBar.Help();
            Assert.That(helpPage.Title, Is.EqualTo("New Cancellation"));
        }

        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.CPSUB)]
        public void CancellationWarningForBankingAwards_TC42789(AwardType awardType)
        {
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.FourYear25);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var cancellationsPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var dialog = cancellationsPage.ClickNewCancellationExpectingRedirectAndDialog();
            Assert.That(dialog.ModalBodyText, Does.Contain("Manually cancelled shares will not be considered in the final number of shares earned."));
        }

        [Test]
        [Priority(2)]
        public void DontAllowCancellationOfIRC422NonCompliantIso_TC44841()
        {
            var marketPrice = 50;

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(DateTime.Today.AddDays(15), 30, marketPrice);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateISO(equityHolder.Id, plan.Id);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 3000;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var cancellationsPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var dialog = cancellationsPage.ClickNewCancellationExpectingDialog();
            Assert.That(dialog.ModalBodyText, Does.Contain("This grant is not in compliance with IRC 422(d), the ISO 100K rule. The grant must first be split before a cancellation can be processed."));
        }

        [Test]
        [Priority(2)]
        public void AllowCancellationAfterIRC422Split_TC44841()
        {
            var marketPrice = 40;
            var sharesGranted = 3000;
            var remainingSharesGranted = 100000 / marketPrice;

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(DateTime.Today.AddDays(15), 30, marketPrice);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateISO(equityHolder.Id, plan.Id);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = ApiClient.CreateAndGetAward(award, true);

            // Process IRC 422 Adjustment
            var grantDetailsPage = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var alert = grantDetailsPage.Actions.Iso422Adjustment().ProcessAdjustment();
            Assert.That(alert.IsSuccess);
            Assert.That(grantDetailsPage.SharesGrantedAndOriginalSharesGrantedAsDecimals, Is.EqualTo(new[] { remainingSharesGranted, award.SharesGranted }));

            // Cancel half of the remaining ISO shares
            var cancellationsPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var cancellationPage = cancellationsPage.NewCancellation();
            cancellationPage.ApplyPercentage(DateTime.Today, DateTime.Today, 50);
            cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();
            Assert.That(cancellationsPage.Items.Single().SharesCancelled, Is.EqualTo(remainingSharesGranted * 0.5m));

            // Open the complementary NQSO grant
            GrantsList.Load().FilterByGrantNumber(award.AwardNumber + "N").Open(0);

            // Cancel half of the NQSO shares
            cancellationsPage = GrantDetailsTabBar.OpenCancellations();
            cancellationPage = cancellationsPage.NewCancellation();
            cancellationPage.ApplyPercentage(DateTime.Today, DateTime.Today, 50);
            cancellationsPage = cancellationPage.CancellationActions.ProcessCancellations();
            Assert.That(cancellationsPage.Items.Single().SharesCancelled, Is.EqualTo((award.SharesGranted - remainingSharesGranted) * 0.5m));
        }

        public enum SharesVestedAtCancellation
        {
            None,
            Some,
            All
        }
    }
}
