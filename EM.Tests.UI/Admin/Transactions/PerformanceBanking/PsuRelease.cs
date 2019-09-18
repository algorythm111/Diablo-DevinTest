using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs.SecurityTransactionsList;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class PsuRelease : BaseDiabloTest
    {
        EquityHolder equityHolder;
        StockIncentivePlan plan;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllTaxPaymentMethods();
            foreach (DividendEquivalentConfiguration configuration in plan.DividendEquivalentConfigurations)
            {
                configuration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
                configuration.DividendEquivalentVestingMethod = DividendEquivalentVestingMethod.EntireSchedule;
            }
            foreach (RoundingRuleDefinition deSharesRoundingRule in plan.RoundingRuleDefinitions)
                deSharesRoundingRule.RoundingRule = RoundingRule.Down;
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);
        }

        [SetUp]
        public void SetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [TestCase(17964, ElectionMethod.HoldAll, TaxPaymentMethod.CashCheck, ShareElectionMethod.HoldAll)]
        [TestCase(17965, ElectionMethod.HoldAll, TaxPaymentMethod.FromAccount, ShareElectionMethod.HoldAll)]
        [TestCase(17966, ElectionMethod.HoldAll, TaxPaymentMethod.PayrollWithholding, ShareElectionMethod.HoldAll)]
        [TestCase(17967, ElectionMethod.HoldAll, TaxPaymentMethod.Loan, ShareElectionMethod.HoldAll)]
        [TestCase(17968, ElectionMethod.SellAll, TaxPaymentMethod.FromSaleProceeds, ShareElectionMethod.SellAll)]
        [TestCase(17969, ElectionMethod.SellToCover, TaxPaymentMethod.SellToCover, ShareElectionMethod.HoldRemaining)]
        [TestCase(17970, ElectionMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining)]
        [TestCase(17971, ElectionMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover, ShareElectionMethod.SellRemaining)]
        [Priority(2)]
        public void SelectingPaymentMethodForPsuRelease(int TC, ElectionMethod electionMethod, TaxPaymentMethod taxPaymentMethod, ShareElectionMethod shareElectionMethod)
        {
            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Change tax payment method on the award profile page
            var awardProfilePage = new GrantDetailsProfile(Driver, AwardType.PSUM, award.Id, SecuredPage).Load();
            var taxEventLine = awardProfilePage.GetTaxEvent(TransactionType.FullRSTax);
            taxEventLine.SelectElection(electionMethod);
            taxEventLine.SelectTaxPaymentMethod(taxPaymentMethod);
            taxEventLine.SelectShareElection(shareElectionMethod);
            GrantDetailsActions.Load().Save();

            // Complete a release event
            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, 100);

            // Open transaction and verify that the tax payment method is correct
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            Assert.That(transactionPage.TaxPaymentMethodAsEnum, Is.EqualTo(taxPaymentMethod));
        }

        [Priority(2)]
        [TestCase(20718, ElectionMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining)]
        [TestCase(20719, ElectionMethod.HoldAll, TaxPaymentMethod.FromAccount, ShareElectionMethod.HoldAll)]
        public void SelectingPaymentMethodForPsuDeferredRelease(int TC, ElectionMethod electionMethod, TaxPaymentMethod taxPaymentMethod, ShareElectionMethod shareElectionMethod)
        {
            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, DateTime.Today.AddMonths(-6));
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.ReleaseDateAfterDeferral = award.VestingStartDate.AddMonths(2);
            award.AwardNumber = GetNextName();
            ApiClient.UpdateAward(award);

            // Change tax payment method on the award profile page
            var awardProfilePage = new GrantDetailsProfile(Driver, AwardType.CPSUM, award.Id, SecuredPage).Load();
            var taxEventLine = awardProfilePage.GetTaxEvent(TransactionType.RSTaxAtRelease);
            taxEventLine.SelectElection(electionMethod);
            taxEventLine.SelectTaxPaymentMethod(taxPaymentMethod);
            taxEventLine.SelectShareElection(shareElectionMethod);
            GrantDetailsActions.Load().Save();

            // Complete a deferred release
            VestWithDeferral(award.AwardType, award.AwardNumber, 100);
            ProcessPerformanceEvents.Load().DeferredRelease(award.AwardNumber);

            // Open transaction and verify that the tax payment method is correct
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.RSTaxAtRelease);
            Assert.That(transactionPage.TaxPaymentMethodAsEnum, Is.EqualTo(taxPaymentMethod));
        }

        [Priority(2)]
        [TestCase(AwardType.PSUM, 50)]
        [TestCase(AwardType.PSUB, 50)]
        [TestCase(AwardType.PSUM, 100)]
        [TestCase(AwardType.PSUB, 100)]
        [TestCase(AwardType.PSUM, 150)]
        [TestCase(AwardType.PSUB, 150)]
        public void PsuVestingWithRelease_TC17961(AwardType awardType, decimal performanceFactor)
        {
            var sharesGranted = 150;
            var expectedSharesReleased = sharesGranted * performanceFactor / 100;

            // Create an award
            var award = (PerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, DateTime.Today.AddMonths(-6));
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Complete a release event
            if (awardType.IsBankingModel())
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, performanceFactor);
                ProcessPerformanceEvents.Load().VestWithReleaseBanking(award.AwardNumber);
            }
            else
            {
                ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, performanceFactor);
            }

            // Open transaction and verify that the number of released shares is correct
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesReleased));
        }

        [Priority(2)]
        [TestCase(AwardType.PSUM, 50)]
        [TestCase(AwardType.PSUB, 50)]
        [TestCase(AwardType.PSUM, 100)]
        [TestCase(AwardType.PSUB, 100)]
        [TestCase(AwardType.PSUM, 150)]
        [TestCase(AwardType.PSUB, 150)]
        public void PsuVestingWithDeferral_TC17963(AwardType awardType, decimal performanceFactor)
        {
            var sharesGranted = 150;
            var expectedSharesReleased = sharesGranted * performanceFactor / 100;

            // Create an award
            var award = (PerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.ReleaseDateAfterDeferral = award.VestingStartDate.AddMonths(2);
            ApiClient.UpdateAward(award);

            // Complete a vesting event
            VestWithDeferral(award.AwardType, award.AwardNumber, performanceFactor);

            // Open transaction and verify that the number of vested shares is correct
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesReleased));
        }

        [Priority(2)]
        [TestCase(AwardType.PSUM, 50)]
        [TestCase(AwardType.PSUB, 50)]
        [TestCase(AwardType.PSUM, 100)]
        [TestCase(AwardType.PSUB, 100)]
        [TestCase(AwardType.PSUM, 150)]
        [TestCase(AwardType.PSUB, 150)]
        public void PsuDeferredRelease_TC20720(AwardType awardType, decimal performanceFactor)
        {
            var sharesGranted = 150;
            var expectedSharesReleased = sharesGranted * performanceFactor / 100;

            // Create an award
            var award = (PerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, DateTime.Today.AddMonths(-6));
            award.SharesGranted = sharesGranted;
            award.ReleaseDateAfterDeferral = award.VestingStartDate.AddMonths(2);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Complete a vesting event
            VestWithDeferral(award.AwardType, award.AwardNumber, performanceFactor);
            ProcessPerformanceEvents.Load().DeferredRelease(award.AwardNumber);

            // Open transaction and verify that the number of released shares is correct
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.RSTaxAtDeferral);
            Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesReleased));

            var awardProfilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(awardProfilePage.VestedDeferredAsDecimal, Is.EqualTo(expectedSharesReleased), "VestedDeferred");
            Assume.That(awardProfilePage.VestedBalanceAsDecimal, Is.EqualTo(expectedSharesReleased),
                "VestedBalance / Bug 43123: Incorrect number of vested and released shares in the award profile after deferred release");
            Assume.That(awardProfilePage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesReleased),
                "VestedReleased / Bug 43123: Incorrect number of vested and released shares in the award profile after deferred release");
        }

        [TestCase(AwardType.PSUM, 50)]
        [TestCase(AwardType.PSUM, 100)]
        [TestCase(AwardType.PSUM, 150)]
        public void DeleteDeferredReleaseInMultiTranchePsu(AwardType awardType, decimal performanceFactor)
        {
            var sharesGranted = 400;

            // Create an award
            var award = (PerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, null, DateTime.Today.AddYears(-5));
            award.SharesGranted = sharesGranted;
            award.ReleaseDateAfterDeferral = DateTime.Today.AddMonths(-1);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Complete a vesting event
            VestWithDeferral(award.AwardType, award.AwardNumber, performanceFactor);
            ProcessPerformanceEvents.Load().DeferredRelease(award.AwardNumber);

            // Open the award transaction page
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, awardType, award.Id, SecuredPage).Load();
            Assume.That(awardTransactionsPage.TaxableEventsGrid.GetColumnOfEnums<TaxEventType>(GrantDetailsTransactions.TaxableEventsGridColumn.EventType), Is.EquivalentTo(new[]
            {
                TaxEventType.VestWithDeferral , TaxEventType.VestWithDeferral , TaxEventType.VestWithDeferral , TaxEventType.VestWithDeferral,
                TaxEventType.DeferredRelease, TaxEventType.DeferredRelease, TaxEventType.DeferredRelease, TaxEventType.DeferredRelease

            }));
            Assert.That(awardTransactionsPage.SecurityTransactionsGrid.Count, Is.EqualTo(4), "SecurityTransactionsGrid.Count");

            // Delete one of the Deferred Release events
            awardTransactionsPage.TaxableEventsGrid.ScrollToBottom();
            awardTransactionsPage.TaxableEventsGrid.SelectRow(awardTransactionsPage.TaxableEventsGrid.Count - 1);
            awardTransactionsPage.DeleteTaxableEventsAndConfirm();

            Assert.That(awardTransactionsPage.TaxableEventsGrid.GetColumnOfEnums<TaxEventType>(GrantDetailsTransactions.TaxableEventsGridColumn.EventType), Is.EquivalentTo(new[]
            {
                TaxEventType.VestWithDeferral , TaxEventType.VestWithDeferral , TaxEventType.VestWithDeferral , TaxEventType.VestWithDeferral,
                TaxEventType.DeferredRelease, TaxEventType.DeferredRelease, TaxEventType.DeferredRelease
            }), "Bug: Deleting a deferred release cause deletion of all other deferred releases");
            Assert.That(awardTransactionsPage.SecurityTransactionsGrid.Count, Is.EqualTo(3), "SecurityTransactionsGrid.Count");
        }

        [TestCase(16343, 100)]
        [TestCase(16344, 50)]
        [TestCase(16345, 150)]
        [TestCase(16346, 0)]
        [Priority(2)]
        public void PsuReleaseCliffWithDEU(int tc, decimal performanceFactor)
        {
            // The numbers are chosen so that no rounding needs to be done
            var sharesGranted = 240;
            var deAmountPerUnit = 0.5m;
            var deFmv = 6;
            var expectedSharesReleased = sharesGranted * performanceFactor / 100;
            var expectedDeShares = (deAmountPerUnit * expectedSharesReleased) / deFmv;
            var expectedGrossShares = expectedSharesReleased + expectedDeShares;

            // Create an award
            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award.MinimumPerformanceFactor = 0;
            award.MaximumPerformanceFactor = 200;
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a DEU
            NewDividend.Reload();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(award.VestingStartDate.AddMonths(1));
            NewDividend.EnterPaymentIssueDate(award.VestingStartDate.AddMonths(1));
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuStockPaymentMethodAndDismissWarning();
            NewDividend.EnterAmount(deAmountPerUnit);
            NewDividend.EnterFmvForExerciseDate(deFmv);
            NewDividend.SelectDeuPlan(plan.PlanName);
            var dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            Assert.That(dividendPreviewPage.TotalSharesUnitsHeldAsDecimal, Is.EqualTo(sharesGranted));
            dividendPreviewPage.ProcessAll();

            // Complete a release event
            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, performanceFactor);

            // Open transaction and verify that the number of released shares is correct
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesReleased));
            Assert.That(transactionPage.DeShares, Is.EqualTo(expectedDeShares));
            Assert.That(transactionPage.GrossShares, Is.EqualTo(expectedGrossShares));

            if (expectedGrossShares == 0)
            {
                // If no shares have been released, no certificate should be issued
                SecurityTransactionsList.Load();
                SecurityTransactionsList.Grid.FilterReset(Column.ParticipantId, equityHolder.EquityHolderCode);
                Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(0));
            }
            else
            {
                // Open the security transaction and verify that the number of issued shares is correct
                var securityTransactionPage = SecurityTransactionsList.Load().FilterByAndOpen(Column.ParticipantId, equityHolder.EquityHolderCode);
                Assert.That(securityTransactionPage.SharesIssued, Is.EqualTo(expectedGrossShares));
            }

            // Open cancellations page in the grant profile
            new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var grantCancellationsPage = GrantDetailsTabBar.OpenCancellations();
            var cancellationItems = grantCancellationsPage.Items;

            // If performance factor is less than 100%, a cancellation record should be created
            if (performanceFactor < 100)
            {
                var expectedSharesCancelled = sharesGranted - expectedSharesReleased;
                var expectedDESharesCancelled = (deAmountPerUnit * sharesGranted) / deFmv - expectedDeShares;
                Assert.That(cancellationItems, Has.Exactly(1).Items);
                Assert.That(cancellationItems.Single().SharesCancelled, Is.EqualTo(expectedSharesCancelled));
                Assert.That(cancellationItems.Single().DeSharesCancelled, Is.EqualTo(expectedDESharesCancelled));
                Assert.That(cancellationItems.Single().Reason, Is.EqualTo("Performance"));
            }
            else
            {
                Assert.That(cancellationItems, Is.Empty);
            }
        }

        [TestCase(16347, 100)]
        [TestCase(16348, 50)]
        [TestCase(16349, 150)]
        [TestCase(16350, 0)]
        [Priority(2)]
        public void PsuReleaseTwoTranchesWithDEU(int tc, decimal performanceFactor)
        {
            // The numbers are chosen so that no rounding needs to be done
            const int numTranches = 2;
            var sharesGranted = 240m;
            var deAmountPerUnit = 0.5m;
            var deFmv = 6;
            var expectedSharesReleasedTotal = sharesGranted * performanceFactor / 100;
            var expectedSharesReleasedPerTranche = expectedSharesReleasedTotal / numTranches;
            var expectedDeSharesTotal = deAmountPerUnit * expectedSharesReleasedTotal / deFmv;
            var expectedDeSharesPerTranche = deAmountPerUnit * expectedSharesReleasedTotal / numTranches / deFmv;
            var expectedGrossSharesPerTranche = expectedSharesReleasedPerTranche + expectedDeSharesPerTranche;
            var awardDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified).AddMonths(-18);
            var vestingDate1 = awardDate.AddYears(1);
            var vestingDate2 = awardDate.AddYears(2);
            var vestingTemplateId = TestData.VestingTemplateId.TwoYear50;

            // Create an award
            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, vestingTemplateId, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award.MinimumPerformanceFactor = 0;
            award.MaximumPerformanceFactor = 200;
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a DEU
            NewDividend.Reload();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(award.VestingStartDate.AddMonths(1));
            NewDividend.EnterPaymentIssueDate(award.VestingStartDate.AddMonths(1));
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuStockPaymentMethodAndDismissWarning();
            NewDividend.EnterAmount(deAmountPerUnit);
            NewDividend.EnterFmvForExerciseDate(deFmv);
            NewDividend.SelectDeuPlan(plan.PlanName);
            var dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            Assert.That(dividendPreviewPage.TotalSharesUnitsHeldAsDecimal, Is.EqualTo(sharesGranted));
            dividendPreviewPage.ProcessAll();

            // Complete a release event for both tranches
            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, performanceFactor);

            // Open the first transaction and verify that the number of released shares is correct
            EquityTransactionsList.Load();
            EquityTransactionsList.FilterByGrantNumber(award.AwardNumber);
            Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(2), $"There must be two transactions for {award.AwardNumber}");
            var transactionPage = EquityTransactionsList.OpenTransactionWhere(row => DiabloHelper.ParseDate(row[EquityTransactionsList.Column.EventDate]) == vestingDate1);
            Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesReleasedPerTranche));
            Assert.That(transactionPage.DeShares, Is.EqualTo(expectedDeSharesPerTranche));
            Assert.That(transactionPage.GrossShares, Is.EqualTo(expectedGrossSharesPerTranche));

            // Open the second transaction and verify that the number of released shares is correct
            EquityTransactionsList.Load();
            EquityTransactionsList.FilterByGrantNumber(award.AwardNumber);
            Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(2), $"There must be two transactions for {award.AwardNumber}");
            transactionPage = EquityTransactionsList.OpenTransactionWhere(row => DiabloHelper.ParseDate(row[EquityTransactionsList.Column.EventDate]) == vestingDate2);
            Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesReleasedPerTranche));
            Assert.That(transactionPage.DeShares, Is.EqualTo(expectedDeSharesPerTranche));
            Assert.That(transactionPage.GrossShares, Is.EqualTo(expectedGrossSharesPerTranche));

            if (performanceFactor == 0)
            {
                // If no shares have been released, no certificate should be issued
                SecurityTransactionsList.Reload();
                SecurityTransactionsList.Grid.FilterReset(Column.ParticipantId, equityHolder.EquityHolderCode);
                Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(0));
            }
            else
            {
                // Open the first security transaction and verify that the number of issued shares is correct
                SecurityTransactionsList.Load();
                SecurityTransactionsList.Grid.FilterReset();
                SecurityTransactionsList.Grid.FilterBy(Column.ParticipantId, equityHolder.EquityHolderCode);
                SecurityTransactionsList.Grid.FilterBy(Column.IssueDate, DiabloHelper.Date(vestingDate1.AddDays(-5)), DiabloHelper.Date(vestingDate1.AddDays(5)));

                // A workaround for Bug 32036:UX - IS4542 Security List Page Filters not working properly
                // TODO: Remove once filtering is fixed
                if (SecurityTransactionsList.Grid.Count != 1)
                {
                    SecurityTransactionsList.Grid.FilterReset();
                    SecurityTransactionsList.Reload();
                    SecurityTransactionsList.Grid.FilterBy(Column.ParticipantId, equityHolder.EquityHolderCode);
                    SecurityTransactionsList.Grid.FilterBy(Column.IssueDate, DiabloHelper.Date(vestingDate1.AddDays(-5)), DiabloHelper.Date(vestingDate1.AddDays(5)));
                }

                Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));
                var securityTransactionPage = SecurityTransactionsList.Open(0);
                Assert.That(securityTransactionPage.SharesIssued, Is.EqualTo(expectedGrossSharesPerTranche));

                // Open the second security transaction and verify that the number of issued shares is correct
                SecurityTransactionsList.Load();
                SecurityTransactionsList.Grid.FilterReset();
                SecurityTransactionsList.Grid.FilterBy(Column.ParticipantId, equityHolder.EquityHolderCode);
                SecurityTransactionsList.Grid.FilterBy(Column.IssueDate, DiabloHelper.Date(vestingDate2.AddDays(-5)), DiabloHelper.Date(vestingDate2.AddDays(5)));

                // A workaround for Bug 32036:UX - IS4542 Security List Page Filters not working properly
                // TODO: Remove once filtering is fixed
                if (SecurityTransactionsList.Grid.Count != 1)
                {
                    SecurityTransactionsList.Reload();
                    SecurityTransactionsList.Grid.FilterBy(Column.ParticipantId, equityHolder.EquityHolderCode);
                    SecurityTransactionsList.Grid.FilterBy(Column.IssueDate, DiabloHelper.Date(vestingDate2.AddDays(-5)), DiabloHelper.Date(vestingDate2.AddDays(5)));
                }

                Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));
                securityTransactionPage = SecurityTransactionsList.Open(0);
                Assert.That(securityTransactionPage.SharesIssued, Is.EqualTo(expectedGrossSharesPerTranche));
            }

            // Open cancellations page in the grant profile
            new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var grantCancellationsPage = GrantDetailsTabBar.OpenCancellations();
            var cancellationItems = grantCancellationsPage.Items;

            // If performance factor is less than 100%, two cancellation records should be created
            if (performanceFactor < 100)
            {
                var expectedSharesCancelled = sharesGranted / numTranches - expectedSharesReleasedPerTranche;
                var expectedDESharesCancelled = deAmountPerUnit * sharesGranted / deFmv / numTranches - expectedDeSharesPerTranche;
                Assert.That(cancellationItems, Has.Exactly(2).Items);
                Assert.That(cancellationItems.First().SharesCancelled, Is.EqualTo(expectedSharesCancelled));
                Assert.That(cancellationItems.First().DeSharesCancelled, Is.EqualTo(expectedDESharesCancelled));
                Assert.That(cancellationItems.First().Reason, Is.EqualTo("Performance"));
                Assert.That(cancellationItems.Last().SharesCancelled, Is.EqualTo(expectedSharesCancelled));
                Assert.That(cancellationItems.Last().DeSharesCancelled, Is.EqualTo(expectedDESharesCancelled));
                Assert.That(cancellationItems.Last().Reason, Is.EqualTo("Performance"));
            }
            else
            {
                Assert.That(cancellationItems, Is.Empty);
            }
        }

        [TestCase(RoundingRule.Down, 25)]
        [TestCase(RoundingRule.Down, 50)]
        [TestCase(RoundingRule.Down, 75)]
        //[TestCase(RoundingRule.Down, 100)]
        //[TestCase(RoundingRule.Down, 125)]
        [TestCase(RoundingRule.Down, 150)]
        //[TestCase(RoundingRule.Down, 175)]
        [TestCase(RoundingRule.Up, 25)]
        [TestCase(RoundingRule.Up, 50)]
        [TestCase(RoundingRule.Up, 75)]
        //[TestCase(RoundingRule.Up, 100)]
        //[TestCase(RoundingRule.Up, 125)]
        [TestCase(RoundingRule.Up, 150)]
        //[TestCase(RoundingRule.Up, 175)]
        [TestCase(RoundingRule.Standard54, 25)]
        [TestCase(RoundingRule.Standard54, 50)]
        [TestCase(RoundingRule.Standard54, 75)]
        //[TestCase(RoundingRule.Standard54, 100)]
        //[TestCase(RoundingRule.Standard54, 125)]
        [TestCase(RoundingRule.Standard54, 150)]
        //[TestCase(RoundingRule.Standard54, 175)]
        [Priority(2)]
        public void PsuDEURounding(RoundingRule roundingRule, decimal performanceFactor)
        {
            var sharesGranted = 101;
            var deAmountPerUnit = 1;
            var deFmv = 1;
            var expectedSharesReleased = sharesGranted * performanceFactor / 100;
            var expectedDeShares = (deAmountPerUnit * expectedSharesReleased) / deFmv;

            expectedSharesReleased = DiabloHelper.ApplyPerformanceRounding(sharesGranted, performanceFactor, roundingRule, roundingRule);
            expectedDeShares = expectedSharesReleased;

            var expectedGrossShares = expectedSharesReleased + expectedDeShares;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllTaxPaymentMethods();
            foreach (DividendEquivalentConfiguration configuration in plan.DividendEquivalentConfigurations)
            {
                configuration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
                configuration.DividendEquivalentVestingMethod = DividendEquivalentVestingMethod.EntireSchedule;
            }
            foreach (RoundingRuleDefinition roundingRuleDefinition in plan.RoundingRuleDefinitions)
            {
                if (roundingRuleDefinition.RoundingCategory == RoundingCategory.ShareCalculation)
                    roundingRuleDefinition.RoundingRule = roundingRule;
            }
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create an award
            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award.MinimumPerformanceFactor = 0;
            award.MaximumPerformanceFactor = 200;
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a DEU
            NewDividend.Reload();
            NewDividend.EnterIdentifier(GetNextName());
            NewDividend.EnterRecordDate(award.VestingStartDate.AddMonths(1));
            NewDividend.EnterPaymentIssueDate(award.VestingStartDate.AddMonths(1));
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuStockPaymentMethodAndDismissWarning();
            NewDividend.EnterAmount(deAmountPerUnit);
            NewDividend.EnterFmvForExerciseDate(deFmv);
            NewDividend.SelectDeuPlan(plan.PlanName);
            var dividentPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            Assert.That(dividentPreviewPage.TotalSharesUnitsHeldAsDecimal, Is.EqualTo(sharesGranted));
            dividentPreviewPage.ProcessAll();

            // Complete a release event
            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, performanceFactor);

            // Open transaction and verify that the number of released shares is correct
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            Assert.Multiple(() =>
            {
                Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesReleased));
                Assert.That(transactionPage.DeShares, Is.EqualTo(expectedDeShares));
                Assert.That(transactionPage.GrossShares, Is.EqualTo(expectedGrossShares));
            });
        }

        [Test]
        [Priority(2)]
        public void CreatingDeuForPsum_TC31280()
        {
            var sharesGranted = 180;
            var dividendName = GetNextName();

            // Create an award
            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a DEU
            NewDividend.Reload();
            NewDividend.EnterIdentifier(dividendName);
            NewDividend.EnterRecordDate(award.VestingStartDate.AddMonths(1));
            NewDividend.EnterPaymentIssueDate(award.VestingStartDate.AddMonths(1));
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuStockPaymentMethodAndDismissWarning();
            NewDividend.EnterAmount(0.5m);
            NewDividend.EnterFmvForExerciseDate(5);
            NewDividend.SelectDeuPlan(plan.PlanName);
            var dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1));
            Assert.That(dividendPreviewPage.TotalSharesUnitsHeldAsDecimal, Is.EqualTo(sharesGranted));
            dividendPreviewPage.ProcessAll();

            // Find the created DEU on the Summary page
            DividendsAndDeusSummary.Grid.FilterReset();
            DividendsAndDeusSummary.Grid.FilterBy(DividendsAndDeusSummary.Column.DivDeIdentifier, dividendName);
            Assert.That(DividendsAndDeusSummary.Grid.Count, Is.EqualTo(1));

            // Open the DEU detail page and find the award in the list
            var dividendPage = DividendsAndDeusSummary.OpenFirst();
            dividendPage.Grid.FilterReset();
            dividendPage.Grid.FilterBy("Grant Number", award.AwardNumber);
            Assert.That(dividendPage.Grid.Count, Is.EqualTo(1));
        }

        [Test]
        [Priority(1)]
        public void ColumnsInPsumReleasePreview_TC28073()
        {
            // Create an award
            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a DEU
            var deu = new DEU
            {
                Identifier = GetNextName(),
                DividendOrDividendEquivalent = DividendOrDividendEquivalent.DividendEquivalent,
                FmvForRecordDate = 25,
                PaymentAmountPerUnit = 0.5m,
                RecordDate = award.VestingStartDate.AddMonths(1),
                PaymentDate = award.VestingStartDate.AddMonths(1),
                PaymentMethod = DividendEquivalentType.Stock,
                StockOptionPlanId = plan.Id,
                GrantType = AwardType.ALL,
            };
            deu.Transactions = ApiClient.GetDividendEquivalentPreview(deu);
            TestTemporaryEntities.CreateDividendEquivalent(deu);

            // Start processing Vest with Release
            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.SelectEventType(PerformanceEventType.VestWithRelease);
            ProcessPerformanceEvents.EnterFromVestBeginDate(DateTime.Today.AddYears(-50));
            ProcessPerformanceEvents.EnterToVestBeginDate(DateTime.Today.AddYears(50));
            ProcessPerformanceEvents.SelectPerformanceModel(PerformanceAwardType.Multiplier);
            ProcessPerformanceEvents.EnterPerformanceFactor(100);
            ProcessPerformanceEvents.ViewRecords();
            ProcessPerformanceEvents.FilterByGrantNumber(award.AwardNumber);
            Assert.That(ProcessPerformanceEvents.Grid.Count, Is.EqualTo(1));

            // Verify that all the necessary columns are present
            Assert.That(ProcessPerformanceEvents.Grid.AllHeaders, Does.Contain(ProcessPerformanceEvents.Column.TargetSharesAwarded));
            Assert.That(ProcessPerformanceEvents.Grid.AllHeaders, Does.Contain(ProcessPerformanceEvents.Column.TargetDeusAwarded));
            Assert.That(ProcessPerformanceEvents.Grid.AllHeaders, Does.Contain(ProcessPerformanceEvents.Column.TargetSharesScheduledToVest));
            Assert.That(ProcessPerformanceEvents.Grid.AllHeaders, Does.Contain(ProcessPerformanceEvents.Column.TargetDeusScheduledToVest));
            Assert.That(ProcessPerformanceEvents.Grid.AllHeaders, Does.Contain(ProcessPerformanceEvents.Column.PerformanceFactor));
            Assert.That(ProcessPerformanceEvents.Grid.AllHeaders, Does.Contain(ProcessPerformanceEvents.Column.NoOfSharesToCancel));
            Assert.That(ProcessPerformanceEvents.Grid.AllHeaders, Does.Contain(ProcessPerformanceEvents.Column.NoOfDeusToCancel));
            Assert.That(ProcessPerformanceEvents.Grid.AllHeaders, Does.Contain(ProcessPerformanceEvents.Column.NoOfIncrementalShares));
            Assert.That(ProcessPerformanceEvents.Grid.AllHeaders, Does.Contain(ProcessPerformanceEvents.Column.NoOfIncrementalDeus));
            Assert.That(ProcessPerformanceEvents.Grid.AllHeaders, Does.Contain(ProcessPerformanceEvents.Column.NoOfSharesToBeEarnedAndVesting));
            Assert.That(ProcessPerformanceEvents.Grid.AllHeaders, Does.Contain(ProcessPerformanceEvents.Column.NoOfDeusToBeEarnedAndVesting));

            // Complete the release
            ProcessPerformanceEvents.Grid.SelectAll();
            ProcessPerformanceEvents.Actions.ProcessSelectedAndConfirm();

            // Open the transactions tab in the award profile and find the DEU
            var awardPage = new GrantDetailsTransactions(Driver, AwardType.PSUM, award.Id, SecuredPage).Load();
            Assert.That(awardPage.DividendEquivalentsGrid.Count, Is.EqualTo(1));
            Assert.That(awardPage.DividendEquivalentsGridRows.Single().PaymentDate, Is.EqualTo(deu.PaymentDate));
        }

        [Test]
        [Priority(2)]
        public void WithheldSharesForMultiTranchePsum_TC33363()
        {
            var perfFactor = 120;
            var sharesGranted = 180;
            var expectedEventShares = sharesGranted * perfFactor / 100 / 4;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.ResidentialAddress.Country = TestData.Country.UnitedStates;
            equityHolder.ResidentialAddress.State = TestData.State.California;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var taxItem = TaxItemFactory.CreateTaxItem(TestData.Country.UnitedStates, TestData.State.California, GetNextName());
            taxItem.AddRate(equityHolder.AsOfDate, 12);
            taxItem.Id = TestTemporaryEntities.CreateTaxItem(taxItem);
            var transactions = ApiClient.GetTaxItemTransactions();
            transactions.ForEach(t => t.TaxItems.Add(taxItem));
            ApiClient.SaveTaxItemTransactions(transactions).CheckSuccess();

            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, DateTime.Today.AddMonths(-30));
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, perfFactor, DateTime.Today.AddYears(-5), DateTime.Today);

            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            var taxesDue = transactionPage.TotalTaxesDueAsDecimal;
            Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedEventShares));
            Assert.That(transactionPage.NetSharesIssuedAsDecimal, Is.LessThan(expectedEventShares));
            Assert.That(taxesDue, Is.Positive);
            Assert.That(transactionPage.SharesWithheldAsDecimal, Is.Positive);
            Assert.That(transactionPage.SharesWithheldAsDecimal, Is.EqualTo(taxesDue / transactionPage.FmvOnEventDateAsDecimal).Within(1));
        }

        private void VestWithDeferral(AwardType awardType, string awardNumber, decimal performanceFactor)
        {
            if (awardType.IsBankingModel())
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(awardNumber, performanceFactor);
                ProcessPerformanceEvents.Load().VestWithDeferralBanking(awardNumber);
            }
            else
            {
                ProcessPerformanceEvents.Load().VestWithDeferralMultiplier(awardNumber, performanceFactor);
            }
        }
    }
}
