using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.BusinessLogic.Awards;
using EM.Tests.Core;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using OpenQA.Selenium;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium.Support.UI;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;

namespace EM.Tests.UI.Admin.Transactions.OptionTransactions
{
    public class OptionExerciseFractionalShares : BaseDiabloTest
    {
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.PNQ)]
        public void ExerciseFractionalShares(AwardType awardType)
        {
            const double threeDigitsPrecision = 0.001;
            var sharesGranted = StaticRandom.GetDecimal(10, 100);
            var sharesToExercise = StaticRandom.GetDecimal(5, sharesGranted);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var planEntity = Db.Database.BS__EMS_STOCK_OPTION_PLANS.Single(p => p.STOCKOPTIONPLANID == plan.Id);
            planEntity.SHAREPRECISION = 8;
            Db.Database.SaveChanges();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant with a fractional number of shares, all vested 
            var grant = (IStockOption)AwardFactory.CreateAward(
                awardType, equityHolder.Id, plan.Id,
                TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle,
                DateTime.Today.AddMonths(-2));
            grant.AwardNumber = GetNextName();
            grant.SetSharesGranted(sharesGranted);
            grant.GrantPrice = 5;
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            // Process vesting for PNQ
            if (awardType == AwardType.PNQ)
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(grant.AwardNumber, 100);
                ProcessPerformanceEvents.Load().PerformanceNqVesting(grant.AwardNumber);
            }

            // Exercise a fractional number of shares
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(grant.AwardNumber);

            var grantItem = NewOptionExercisePage.GetGrant(grant.AwardNumber);
            Assume.That(grantItem.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted).Within(1e-8), "Fractional Shares");
            Assert.That(grantItem.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted).Within(1e-8));
            Assert.That(grantItem.SharesVestedAsDecimal, Is.EqualTo(sharesGranted).Within(1e-8));
            Assert.That(grantItem.SharesExercisableAsDecimal, Is.EqualTo(sharesGranted).Within(1e-8));

            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);
            if (NewOptionExercisePage.GrantPricePaymentMethodDisplayed)
            {
                if (awardType == AwardType.SSAR)
                    NewOptionExercisePage.SelectGrantPricePaymentMethod("Other");
                else
                    NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            }
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(sharesToExercise);
            var transactionPage = NewOptionExercisePage.SaveExercise();

            // Check fields in the exercise details
            Assert.That(transactionPage.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted).Within(threeDigitsPrecision));
            Assert.That(transactionPage.SharesExercisedAsDecimal, Is.EqualTo(sharesToExercise).Within(threeDigitsPrecision));
            if (awardType == AwardType.SSAR)
            {
                decimal expectedAppreciationShares = transactionPage.SarAppreciationValueAsDecimal / transactionPage.SarAppreciationFMVAsDecimal;
                Assume.That(transactionPage.SarAppreciationSharesAsDecimal, Is.EqualTo(expectedAppreciationShares).Within(threeDigitsPrecision),
                    "SarAppreciationShares / User Story 35719: IS4954: UX - Fractional Shares");
                Assert.That(transactionPage.SharesToDistributeAsDecimal, Is.EqualTo(expectedAppreciationShares).Within(threeDigitsPrecision));
            }
            else if (!awardType.IsCashSettled())
                Assert.That(transactionPage.SharesToDistributeAsDecimal, Is.EqualTo(sharesToExercise).Within(threeDigitsPrecision));
            Assert.That(transactionPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Shares Exercised").ShareValueAsDecimal, Is.EqualTo(sharesToExercise).Within(0.00001));

            // Save as Settled in order to produce a security issuance
            transactionPage.Actions.SaveAsSettled();
            if (!awardType.IsCashSettled())
            {
                Assert.That(transactionPage.SecurityIssuanceRecords, Has.One.Items);
                Assert.That(transactionPage.SecurityIssuanceRecords.Single().IssuedShares, Is.EqualTo(sharesToExercise).Within(1e-8));

                // Check Distribution Method Shares on the Order Details page
                var orderPage = TransactionDetailsTabBar.OrderDetails();
                Assert.That(orderPage.DistributionMethodShares, Is.EqualTo(sharesToExercise).Within(1e-6));
            }

            // For a PNQ grant, check fields in the PNQ vesting event list
            if (awardType == AwardType.PNQ)
            {
                PnqVestingEvents.Load();
                PnqVestingEvents.Grid.FilterReset();
                PnqVestingEvents.Grid.FilterBy(PnqVestingEvents.Column.GrantNumber, grant.AwardNumber);
                Assert.That(PnqVestingEvents.Grid.Count, Is.EqualTo(1));
                var pnqVestingEventGridRow = PnqVestingEvents.Grid.GetData().Rows[0];
                Assert.That(pnqVestingEventGridRow.DecimalField(PnqVestingEvents.Column.SharesGranted), Is.EqualTo(sharesGranted).Within(threeDigitsPrecision));
                Assert.That(pnqVestingEventGridRow.DecimalField(PnqVestingEvents.Column.IncrementalShares), Is.EqualTo(0));
                Assert.That(pnqVestingEventGridRow.DecimalField(PnqVestingEvents.Column.PerformanceCancelledShares), Is.EqualTo(0));
            }

            // Check fields in the transaction list
            EquityTransactionsList.Load();
            EquityTransactionsList.FilterByGrantNumber(grant.AwardNumber);
            Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(1));
            var transactionGridRow = EquityTransactionsList.Grid.GetData().Rows[0];
            Assert.That(transactionGridRow.DecimalField(EquityTransactionsList.Column.SharesGranted), Is.EqualTo(sharesGranted).Within(threeDigitsPrecision));
            Assert.That(transactionGridRow.DecimalField(EquityTransactionsList.Column.EventShares), Is.EqualTo(sharesToExercise).Within(threeDigitsPrecision));

            // Check fields in the grant list
            GrantsList.Load();
            GrantsList.FilterReset();
            GrantsList.FilterByGrantNumber(grant.AwardNumber);
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
            var grantGridRow = GrantsList.Grid.GetData().Rows[0];
            Assert.That(grantGridRow.DecimalField(GrantsList.Column.SharesGranted), Is.EqualTo(sharesGranted).Within(threeDigitsPrecision));
            Assert.That(grantGridRow.DecimalField(GrantsList.Column.SharesVested), Is.EqualTo(sharesGranted).Within(threeDigitsPrecision));
            Assert.That(grantGridRow.DecimalField(GrantsList.Column.OptionsExercised), Is.EqualTo(sharesToExercise).Within(threeDigitsPrecision));
            Assert.That(grantGridRow.DecimalField(GrantsList.Column.ExercisableShares), Is.EqualTo(sharesGranted - sharesToExercise).Within(threeDigitsPrecision));
            Assert.That(grantGridRow.DecimalField(GrantsList.Column.Outstanding), Is.EqualTo(sharesGranted - sharesToExercise).Within(threeDigitsPrecision));

            // Check fields in the grant details
            var grantPage = GrantsList.Open(0);
            Assert.That(grantPage.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted).Within(threeDigitsPrecision));
            Assert.That(grantPage.VestedBalanceAsDecimal, Is.EqualTo(sharesGranted).Within(threeDigitsPrecision));
            Assert.That(grantPage.ExercisableSharesAsDecimal, Is.EqualTo(sharesGranted - sharesToExercise).Within(threeDigitsPrecision));
            Assert.That(grantPage.OutstandingSharesAsDecimal, Is.EqualTo(sharesGranted - sharesToExercise).Within(threeDigitsPrecision));
            Assert.That(grantPage.TotalExercisedAsDecimal, Is.EqualTo(sharesToExercise).Within(threeDigitsPrecision));
            Assert.That(grantPage.VestedExercisedAsDecimal, Is.EqualTo(sharesToExercise).Within(threeDigitsPrecision));

            var grantPageTransactionsTab = GrantDetailsTabBar.OpenTransactions();
            Assert.That(grantPageTransactionsTab.ExercisesGrid.Count, Is.EqualTo(1));
            var grantTransactionRow = grantPageTransactionsTab.ExercisesGrid.GetData().Rows[0];
            Assert.That(grantTransactionRow.DecimalField("Shares Exercised"), Is.EqualTo(sharesToExercise).Within(1e-12));

            if (!awardType.IsCashSettled())
            {
                // Check fields in the security transaction list
                SecurityTransactionsList.Load();
                SecurityTransactionsList.FilterByParticipantAndType(equityHolder.EquityHolderCode, IssueType.OptionExercise);
                Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));
                var securityTransactionGridRow = SecurityTransactionsList.Grid.GetData().Rows[0];
                Assert.That(securityTransactionGridRow.DecimalField(SecurityTransactionsList.Column.SharesIssued), Is.EqualTo(sharesToExercise).Within(threeDigitsPrecision));

                // Check fields in the security transaction details
                var securityTransactionPage = SecurityTransactionsList.Open(0);
                Assert.That(securityTransactionPage.SharesIssued, Is.EqualTo(sharesToExercise).Within(threeDigitsPrecision));
            }
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.PNQ/*, Ignore = "Bug 33253: Unable to perform an early exercise of a PNQ grant"*/)]
        public void EarlyExerciseFractionalShares(AwardType awardType)
        {
            const double threeDigitsPrecision = 0.001;
            var sharesGranted = StaticRandom.GetDecimal(10, 100);
            var sharesToExercise = StaticRandom.GetDecimal(5, sharesGranted);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var planEntity = Db.Database.BS__EMS_STOCK_OPTION_PLANS.Single(p => p.STOCKOPTIONPLANID == plan.Id);
            planEntity.SHAREPRECISION = 8;
            Db.Database.SaveChanges();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant with a fractional number of shares, all unvested
            var grant = (IStockOption)AwardFactory.CreateAward(
                awardType, equityHolder.Id, plan.Id,
                TestData.VestingTemplateId.OneYear, TestData.PerformanceCycleId.OneMonthCycle,
                DateTime.Today.AddMonths(-2));
            grant.AwardNumber = GetNextName();
            grant.SetSharesGranted(sharesGranted);
            grant.GrantPrice = 5;
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);
            grant.PlanProvisionOverride.AllowEarlyExercise = true;
            ApiClient.UpdateAward(grant);

            // Process vesting for PNQ
            if (awardType == AwardType.PNQ)
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(grant.AwardNumber, 100);
                ProcessPerformanceEvents.Load().PerformanceNqVesting(grant.AwardNumber);
            }

            // Process an early exercise of a fractional number of shares
            NewOptionExercisePage.Load();
            TransactionDetails transactionPage;
            try
            {
                transactionPage = NewOptionExercisePage.Process(equityHolder.EquityHolderCode, grant.AwardNumber, DateTime.Today, sharesToExercise, ExerciseStatus.Transacted);
            }
            catch (LoadableComponentException)
            {
                if (awardType == AwardType.PNQ && Alert.IsAlertDisplayed(Driver) && NewOptionExercisePage.GetGrant(grant.AwardNumber).SharesExercisableAsDecimal == 0)
                {
                    Assert.Inconclusive("Bug 33253: Unable to perform an early exercise of a PNQ grant");
                }
                throw;
            }
            // Check fields in the exercise details
            Assert.That(transactionPage.SharesExercisedAsDecimal, Is.EqualTo(sharesToExercise).Within(threeDigitsPrecision));
            Assert.That(transactionPage.SharesEarlyExercisedAsDecimal, Is.EqualTo(sharesToExercise).Within(threeDigitsPrecision));

            // Check fields in the grant list
            GrantsList.Load();
            GrantsList.FilterReset();
            GrantsList.FilterByGrantNumber(grant.AwardNumber);
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
            var grantGridRow = GrantsList.Grid.GetData().Rows[0];
            Assert.That(grantGridRow.DecimalField(GrantsList.Column.Outstanding), Is.EqualTo(sharesGranted - sharesToExercise).Within(threeDigitsPrecision));
            Assert.That(grantGridRow.DecimalField(GrantsList.Column.UnvestedBalance), Is.EqualTo(sharesGranted).Within(threeDigitsPrecision));
            Assert.That(grantGridRow.DecimalField(GrantsList.Column.OptionsExercised), Is.EqualTo(sharesToExercise).Within(threeDigitsPrecision));
            Assert.That(grantGridRow.DecimalField(GrantsList.Column.ExercisableShares), Is.EqualTo(sharesGranted - sharesToExercise).Within(threeDigitsPrecision));

            // Check fields in the grant details
            var grantPage = GrantsList.Open(0);
            Assert.That(grantPage.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted).Within(threeDigitsPrecision));
            Assert.That(grantPage.VestedBalanceAsDecimal, Is.EqualTo(0));
            Assert.That(grantPage.ExercisableSharesAsDecimal, Is.EqualTo(sharesGranted - sharesToExercise).Within(threeDigitsPrecision));
            Assert.That(grantPage.OutstandingSharesAsDecimal, Is.EqualTo(sharesGranted - sharesToExercise).Within(threeDigitsPrecision));
            Assert.That(grantPage.TotalExercisedAsDecimal, Is.EqualTo(sharesToExercise).Within(threeDigitsPrecision));
            Assert.That(grantPage.VestedExercisedAsDecimal, Is.EqualTo(0));
            Assert.That(grantPage.UnvestedExercisedAsDecimal, Is.EqualTo(sharesToExercise).Within(threeDigitsPrecision));
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.PNQ)]
        public void SurrenderFractionalShares(AwardType awardType)
        {
            const double threeDigitsPrecision = 0.001;
            var sharesGranted = StaticRandom.GetDecimal(15, 100);
            var sharesToExercise = StaticRandom.GetDecimal(10, sharesGranted);
            var sharesToSurrender = StaticRandom.GetDecimal(5, sharesToExercise);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant with a fractional number of shares, all vested 
            var grant = (IStockOption)AwardFactory.CreateAward(
                awardType, equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle,
                DateTime.Today.AddMonths(-2));
            grant.AwardNumber = GetNextName();
            grant.SetSharesGranted(sharesGranted);
            grant.GrantPrice = 5;
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            // Process vesting for PNQ
            if (awardType == AwardType.PNQ)
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(grant.AwardNumber, 100);
                ProcessPerformanceEvents.Load().PerformanceNqVesting(grant.AwardNumber);
            }

            // Exercise a fractional number of shares
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(grant.AwardNumber);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);
            NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.StockSwap);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.StockSwap);
            NewOptionExercisePage.SetSurrenderShares(sharesToSurrender);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(sharesToExercise);
            var transactionPage = NewOptionExercisePage.SaveExercise();

            // Check fields in the exercise details
            Assert.That(transactionPage.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted).Within(threeDigitsPrecision));
            Assert.That(transactionPage.SharesExercisedAsDecimal, Is.EqualTo(sharesToExercise).Within(threeDigitsPrecision));
            Assert.That(transactionPage.SurrenderedShares, Is.EqualTo(sharesToSurrender).Within(threeDigitsPrecision));
        }

        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.PNQ)]
        public void SellToCoverFractionalShares(AwardType awardType)
        {
            var sharesGranted = StaticRandom.GetDecimal(50, 100);
            var sharesToExercise = StaticRandom.GetDecimal(30, sharesGranted);
            var fmv = 33;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var planEntity = Db.Database.BS__EMS_STOCK_OPTION_PLANS.Single(p => p.STOCKOPTIONPLANID == plan.Id);
            planEntity.SHAREPRECISION = 8;
            Db.Database.SaveChanges();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant with a fractional number of shares, all vested 
            var grant = (IStockOption)AwardFactory.CreateAward(
                awardType, equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle,
                DateTime.Today.AddMonths(-2));
            grant.AwardNumber = GetNextName();
            grant.SetSharesGranted(sharesGranted);
            grant.GrantPrice = 5;
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            // Process vesting for PNQ
            if (awardType == AwardType.PNQ)
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(grant.AwardNumber, 100);
                ProcessPerformanceEvents.Load().PerformanceNqVesting(grant.AwardNumber);
            }

            // Exercise a fractional number of shares
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(grant.AwardNumber);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Modeled);
            NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.SellToCover);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.SellToCover);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(sharesToExercise);
            NewOptionExercisePage.EnterFmvForExerciseDate(fmv);
            NewOptionExercisePage.EnterSalePrice(fmv);
            var transactionPage = NewOptionExercisePage.SaveExercise();

            // Check fields in the exercise details
            var expectedSharesSold = transactionPage.TotalGrantPriceAsDecimal / fmv;
            var sharesSold = transactionPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Shares Sold").ShareValueAsDecimal;
            Assert.That(sharesSold, Is.EqualTo(expectedSharesSold).Within(1));
            Assume.That(sharesSold, Is.EqualTo(expectedSharesSold), "Fractional Shares");
        }

        [Test]
        public void FractionalDisqualifyingDisposition()
        {
            var sharesGranted = StaticRandom.GetDecimal(20, 100);
            var sharesToExercise = StaticRandom.GetDecimal(10, sharesGranted);
            var sharesToDispose = StaticRandom.GetDecimal(5, sharesToExercise);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant with a fractional number of shares, all vested 
            var grant = AwardFactory.CreateISO(
                equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.OneMonth,
                DateTime.Today.AddMonths(-2));
            grant.AwardNumber = GetNextName();
            grant.SetSharesGranted(sharesGranted);
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            // Exercise a fractional number of shares
            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(grant);
            exerciseSubmission.SharesToExercise = sharesToExercise;
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Settled;
            ApiClient.SubmitNewExercise(exerciseSubmission);

            // Add a disqualifying disposition and check the number of shares in the grid
            var grantTransactionsPage = new GrantDetailsTransactions(Driver, grant.AwardType, grant.Id, SecuredPage).Load();
            grantTransactionsPage.AddIsoDisqualifyingDisposition(DateTime.Today, 250, sharesToDispose, DispositionSource.Sale);
            Assert.That(grantTransactionsPage.IsoDisqualifyingDispositionsGrid.GetColumnOfDecimals("Shares Disposed").Single(), Is.EqualTo(sharesToDispose).Within(1e-12));
            grantTransactionsPage.Reload();
            Assert.That(grantTransactionsPage.IsoDisqualifyingDispositionsGrid.GetColumnOfDecimals("Shares Disposed").Single(), Is.EqualTo(sharesToDispose).Within(1e-12));
        }
    }
}
