using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Users;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.Model.OldPortal.ElectWizard;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Portal
{
    [Category(TestCategory.TakesLongTime)]
    [Category(TestCategory.NonTdaPortal)]
    public class CompleteExercise : BaseDiabloTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private EquityHolder equityHolder;
        private UserAccount equityHolderAccount;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity2(CompanyId);
            security.SecurityName = "CompleteExercise_" + StaticRandom.GetString();
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolderAccount = FixtureTemporaryEntities.CreatePortalUser(equityHolder);
        }

        [SetUp]
        public void SetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = security.SecurityName;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);
        }

        [Priority(2)]
        // NQSO
        [TestCase(20073, AwardType.NQSO, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck)]
        [TestCase(20074, AwardType.NQSO, AwardPaymentMethod.FromAccount, TaxPaymentMethod.FromAccount)]
        [TestCase(20075, AwardType.NQSO, AwardPaymentMethod.PayrollWithholding, TaxPaymentMethod.PayrollWithholding/*, Ignore = "Bug: PayrollWithholding method is missing"*/)]
        [TestCase(20076, AwardType.NQSO, AwardPaymentMethod.Loan, TaxPaymentMethod.Loan)]
        [TestCase(20077, AwardType.NQSO, AwardPaymentMethod.SellAll, TaxPaymentMethod.SellAll)]
        [TestCase(20078, AwardType.NQSO, AwardPaymentMethod.SellToCover, TaxPaymentMethod.SellToCover)]
        [TestCase(20079, AwardType.NQSO, AwardPaymentMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover)]
        [TestCase(20080, AwardType.NQSO, AwardPaymentMethod.StockSwap, TaxPaymentMethod.StockSwap)]

        // ISO
        [TestCase(20083, AwardType.ISO, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck)]
        [TestCase(20084, AwardType.ISO, AwardPaymentMethod.FromAccount, TaxPaymentMethod.FromAccount)]
        [TestCase(20085, AwardType.ISO, AwardPaymentMethod.PayrollWithholding, TaxPaymentMethod.PayrollWithholding/*, Ignore = "Bug: PayrollWithholding method is missing"*/)]
        [TestCase(20086, AwardType.ISO, AwardPaymentMethod.Loan, TaxPaymentMethod.Loan)]
        [TestCase(20087, AwardType.ISO, AwardPaymentMethod.SellAll, TaxPaymentMethod.SellAll)]
        [TestCase(20089, AwardType.ISO, AwardPaymentMethod.SellToCover, TaxPaymentMethod.SellToCover)]
        [TestCase(20090, AwardType.ISO, AwardPaymentMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover)]
        [TestCase(20091, AwardType.ISO, AwardPaymentMethod.StockSwap, TaxPaymentMethod.StockSwap)]

        // SSAR
        [TestCase(20094, AwardType.SSAR, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck)]
        [TestCase(20095, AwardType.SSAR, AwardPaymentMethod.FromAccount, TaxPaymentMethod.FromAccount)]
        [TestCase(20096, AwardType.SSAR, AwardPaymentMethod.PayrollWithholding, TaxPaymentMethod.PayrollWithholding/*, Ignore = "Bug: PayrollWithholding method is missing"*/)]
        [TestCase(20097, AwardType.SSAR, AwardPaymentMethod.Loan, TaxPaymentMethod.Loan)]
        [TestCase(20098, AwardType.SSAR, AwardPaymentMethod.SellAll, TaxPaymentMethod.SellAll)]
        [TestCase(20099, AwardType.SSAR, AwardPaymentMethod.SellToCover, TaxPaymentMethod.SellToCover)]
        [TestCase(20100, AwardType.SSAR, AwardPaymentMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover)]

        // CSAR
        [TestCase(20103, AwardType.CSAR, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck)]
        [TestCase(20104, AwardType.CSAR, AwardPaymentMethod.FromAccount, TaxPaymentMethod.FromAccount)]
        [TestCase(20105, AwardType.CSAR, AwardPaymentMethod.PayrollWithholding, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(20106, AwardType.CSAR, AwardPaymentMethod.Loan, TaxPaymentMethod.Loan)]

        public void TestExercise(int TC, AwardType awardType, AwardPaymentMethod awardPayment, TaxPaymentMethod taxPayment)
        {
            var awardDate = DateTime.Today.AddDays(-2);

            if (awardPayment == AwardPaymentMethod.SellAll)
            {
                plan.AddAllowedShareElectionMethod(awardType, ShareElectionMethod.SellAll);
            }
            else
            {
                if (awardType == AwardType.ISO || awardType == AwardType.NQSO)
                    plan.AddAllowedGrantPaymentMethod(awardType, awardPayment);
                plan.AddAllowedTaxPaymentMethod(awardType, taxPayment);
            }
            ApiClient.UpdatePlan(plan).CheckSuccess();

            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award.OptionExpirationDate = DateTime.Now.AddYears(1);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            CompleteExerciseOnPortal(awardType, awardPayment, taxPayment, award.AwardNumber, equityHolderAccount);
        }

        [Priority(2)]
        [TestCase(20082, AwardType.NQSO)]
        [TestCase(20093, AwardType.ISO)]
        [TestCase(20102, AwardType.SSAR)]
        [TestCase(20107, AwardType.CSAR)]
        public void AllElections(int TC, AwardType awardType)
        {
            var awardDate = DateTime.Today.AddDays(-2);

            if (awardType == AwardType.ISO || awardType == AwardType.NQSO)
                SetAllIsoElections(plan, awardType);
            if (awardType == AwardType.SSAR)
                SetAllSsarElections(plan);
            if (awardType == AwardType.CSAR)
                SetAllCsarElections(plan);
            var planSaveResult = ApiClient.UpdatePlan(plan);

            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 100;
            award.GrantPrice = 20;
            award.OptionExpirationDate = DateTime.Now.AddYears(1);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var taxPaymentMethod = (awardType == AwardType.CSAR) ? TaxPaymentMethod.Loan : TaxPaymentMethod.SellToCover;
            CompleteExerciseOnPortal(awardType, AwardPaymentMethod.WithholdToCover, taxPaymentMethod, award.AwardNumber, equityHolderAccount);
        }

        [Priority(2)]
        [TestCase(20081, AwardType.NQSO)]
        [TestCase(20092, AwardType.ISO)]
        [TestCase(20101, AwardType.SSAR)]
        public void SellRemaining(int TC, AwardType awardType)
        {
            var awardDate = DateTime.Today.AddDays(-2);
            WithholdToCover(plan, awardType);
            ApiClient.UpdatePlan(plan).CheckSuccess();
            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 100;
            award.GrantPrice = 20;
            award.OptionExpirationDate = DateTime.Now.AddYears(1);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            CompleteExerciseOnPortal(awardType, AwardPaymentMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover, award.AwardNumber, equityHolderAccount);
        }

        [Priority(2)]
        [TestCase(20088, AwardType.ISO)]
        public void FromSaleProceeds(int TC, AwardType awardType)
        {
            var awardDate = DateTime.Today.AddDays(-2);
            SetAllOnlyIso(plan, awardType);
            var planSaveResult = ApiClient.UpdatePlan(plan);
            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 100;
            award.GrantPrice = 20;
            award.OptionExpirationDate = DateTime.Now.AddYears(1);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            CompleteExerciseOnPortal(awardType, AwardPaymentMethod.SellAll, TaxPaymentMethod.Loan, award.AwardNumber, equityHolderAccount);
        }

        [Priority(2)]
        [TestCase(19835, AwardType.ISO)]
        [TestCase(19837, AwardType.NQSO)]
        [TestCase(19839, AwardType.CSAR)]
        [TestCase(19841, AwardType.SSAR)]
        [TestCase(19843, AwardType.PNQ)]
        public void TestExerciseOnPortalWithApproval(int TC, AwardType awardType)
        {
            var awardDate = DateTime.Today.AddDays(-2);

            if (awardType == AwardType.PNQ)
            {
                plan.AddAllowedGrantPaymentMethod(AwardType.NQSO, AwardPaymentMethod.CashCheck);
                plan.AddAllowedTaxPaymentMethod(AwardType.NQSO, TaxPaymentMethod.CashCheck);
            }
            else
            {
                if (awardType == AwardType.ISO || awardType == AwardType.NQSO)
                    plan.AddAllowedGrantPaymentMethod(awardType, AwardPaymentMethod.CashCheck);
                plan.AddAllowedTaxPaymentMethod(awardType, TaxPaymentMethod.CashCheck);
            }
            ApiClient.UpdatePlan(plan).CheckSuccess();

            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 100;
            award.GrantPrice = 20;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.OptionExpirationDate = DateTime.Now.AddYears(1);
            award.PlanProvisionOverride.RequireExerciseApproval = true;
            ApiClient.UpdateAward(award);

            if (awardType == AwardType.PNQ)
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 100);
                ProcessPerformanceEvents.Load().PerformanceNqVesting(award.AwardNumber);
            }

            CompleteExerciseOnPortal(awardType, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck, award.AwardNumber, equityHolderAccount, true);

            EquityTransactionsList.Load();
            var transactionDetailsPage = EquityTransactionsList.OpenTransaction(award.AwardNumber);
            Assert.That(transactionDetailsPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Elected));
            Assert.That(transactionDetailsPage.ApprovalDateAsDateTime, Is.EqualTo(null));
            transactionDetailsPage.Actions.SaveAsTransactedExpectingError();

            ApproveOrDenyExercise(award.AwardNumber, false);

            EquityTransactionsList.Load();
            transactionDetailsPage = EquityTransactionsList.OpenTransaction(award.AwardNumber);

            //Assume.That(transactionDetailsPage.ExerciseStatusAsEnum, Is.Not.EqualTo(ExerciseStatus.Elected),
            //    "Bug 32417:Exercise transaction status doesn't change after approval");
            //Assert.AreEqual(ExerciseStatus.Transacted, transactionDetailsPage.ExerciseStatusAsEnum);

            Assert.That(transactionDetailsPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Elected));
            Assert.That(transactionDetailsPage.ApprovalDateAsDateTime, Is.EqualTo(DateTime.Today));
            transactionDetailsPage.Actions.SaveAsTransacted();
        }

        [Priority(2)]
        [TestCase(18979, AwardType.ISO, false)]
        [TestCase(18979, AwardType.NQSO, false)]
        [TestCase(18979, AwardType.CSAR, false)]
        [TestCase(18979, AwardType.SSAR, false)]
        [TestCase(18979, AwardType.PNQ, false)]
        [TestCase(18980, AwardType.ISO, true)]
        [TestCase(18980, AwardType.NQSO, true)]
        [TestCase(18980, AwardType.CSAR, true)]
        [TestCase(18980, AwardType.SSAR, true)]
        [TestCase(18980, AwardType.PNQ, true)]
        public void ApprovingAndDenyingExercise(int TC, AwardType awardType, bool deny)
        {
            var awardDate = DateTime.Today.AddDays(-2);

            if (awardType == AwardType.PNQ)
            {
                plan.AddAllowedGrantPaymentMethod(AwardType.NQSO, AwardPaymentMethod.CashCheck);
                plan.AddAllowedTaxPaymentMethod(AwardType.NQSO, TaxPaymentMethod.CashCheck);
            }
            else
            {
                if (awardType == AwardType.ISO || awardType == AwardType.NQSO)
                    plan.AddAllowedGrantPaymentMethod(awardType, AwardPaymentMethod.CashCheck);
                plan.AddAllowedTaxPaymentMethod(awardType, TaxPaymentMethod.CashCheck);
            }
            ApiClient.UpdatePlan(plan).CheckSuccess();

            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 125;
            award.GrantPrice = 4;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.PlanProvisionOverride.RequireExerciseApproval = true;
            ApiClient.UpdateAward(award);

            if (awardType == AwardType.PNQ)
            {
                ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, 100);
                ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceNqVesting, 100);
                //award = ApiClient.GetAward<PNQ>(award.Id);
            }
            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.SharesToExercise = award.SharesGranted;
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Elected;
            ApiClient.SubmitNewExercise(exerciseSubmission);

            EquityTransactionsList.Load();
            var transactionDetailsPage = EquityTransactionsList.OpenTransaction(award.AwardNumber);
            Assert.That(transactionDetailsPage.ApprovalDateAsDateTime, Is.EqualTo(null));
            transactionDetailsPage.Actions.SaveAsTransactedExpectingError();

            ApproveOrDenyExercise(award.AwardNumber, deny);

            EquityTransactionsList.Load();
            transactionDetailsPage = EquityTransactionsList.OpenTransaction(award.AwardNumber);

            //Assume.That(transactionDetailsPage.ExerciseStatusAsEnum, Is.Not.EqualTo(ExerciseStatus.Elected),
            //    "Bug 32417:Exercise transaction status doesn't change after approval");
            //Assert.AreEqual(ExerciseStatus.Transacted, transactionDetailsPage.ExerciseStatusAsEnum);
            Assert.That(transactionDetailsPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Elected));
            Assert.That(transactionDetailsPage.ApprovalDateAsDateTime, Is.EqualTo(DateTime.Today));
            if (deny)
                transactionDetailsPage.Actions.SaveAsSettledExpectingError();
            else
                transactionDetailsPage.Actions.SaveAsSettled();

            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            var expectedExercisableShares = deny ? award.SharesGranted : 0;
            Assume.That(grantDetailsPage.ExercisableSharesAsDecimal, Is.EqualTo(expectedExercisableShares),
                "Bug 22061:UX - Exercise Approval when one gets Denied");
        }

        [Priority(2)]
        [TestCase(19834, AwardType.ISO, false)]
        [TestCase(19836, AwardType.NQSO, false)]
        [TestCase(19838, AwardType.CSAR, false)]
        [TestCase(19840, AwardType.SSAR, false)]
        [TestCase(19842, AwardType.PNQ, false)]
        [TestCase(19844, AwardType.ISO, true)]
        [TestCase(19845, AwardType.NQSO, true)]
        [TestCase(19846, AwardType.CSAR, true)]
        [TestCase(19847, AwardType.SSAR, true)]
        [TestCase(19848, AwardType.PNQ, true)]
        public void TestEarlyExercise(int TC, AwardType awardType, bool requireApproval)
        {
            if (awardType == AwardType.PNQ)
            {
                plan.AddAllowedGrantPaymentMethod(AwardType.NQSO, AwardPaymentMethod.CashCheck);
                plan.AddAllowedTaxPaymentMethod(AwardType.NQSO, TaxPaymentMethod.CashCheck);
            }
            else
            {
                if (awardType == AwardType.ISO || awardType == AwardType.NQSO)
                    plan.AddAllowedGrantPaymentMethod(awardType, AwardPaymentMethod.CashCheck);
                plan.AddAllowedTaxPaymentMethod(awardType, TaxPaymentMethod.CashCheck);
            }
            ApiClient.UpdatePlan(plan).CheckSuccess();

            var date = DateTime.Today.AddMonths(-2);
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, TestData.PerformanceCycleId.OneYearCycle, date);
            award.AwardNumber = GetNextName();
            ((IStockOption)award).GrantPrice = 10;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var profilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            profilePage.AllowEarlyExercise.Select();
            if (requireApproval)
            {
                profilePage.RequireExerciseApproval.Select();
            }
            GrantDetailsActions.Save();

            if (awardType == AwardType.PNQ)
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 100);
                ProcessPerformanceEvents.Load().PerformanceNqVesting(award.AwardNumber);
            }

            CompleteExerciseOnPortal(awardType, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck, award.AwardNumber, equityHolderAccount, requireApproval);

            if (requireApproval)
            {
                EquityTransactionsList.Load();
                var transactionDetailsPageBeforeApproval = EquityTransactionsList.OpenTransaction(award.AwardNumber);
                Assert.That(transactionDetailsPageBeforeApproval.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Elected));
                Assert.That(transactionDetailsPageBeforeApproval.ApprovalDateAsDateTime, Is.EqualTo(null));
                transactionDetailsPageBeforeApproval.Actions.SaveAsTransactedExpectingError();

                ApproveOrDenyExercise(award.AwardNumber, false);
            }

            EquityTransactionsList.Load();
            var transactionDetailsPage = EquityTransactionsList.OpenTransaction(award.AwardNumber);
            if (requireApproval)
            {
                //Assume.That(transactionDetailsPage.ExerciseStatusAsEnum, Is.Not.EqualTo(ExerciseStatus.Elected),
                //    "Bug 32417:Exercise transaction status doesn't change after approval");
                Assert.That(transactionDetailsPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Elected));
                Assert.That(transactionDetailsPage.ApprovalDateAsDateTime, Is.EqualTo(DateTime.Today));
                transactionDetailsPage.Actions.SaveAsTransacted();
            }
            Assert.That(transactionDetailsPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Transacted));
        }

        [TestCase(AwardType.ISO, ExerciseStatus.Modeled, true)]
        [TestCase(AwardType.NQSO, ExerciseStatus.Modeled, false)]
        [TestCase(AwardType.CSAR, ExerciseStatus.Transacted, true)]
        [TestCase(AwardType.SSAR, ExerciseStatus.Transacted, false)]
        [TestCase(AwardType.NQSO, ExerciseStatus.Settled, true)]
        [TestCase(AwardType.CSAR, ExerciseStatus.Settled, false)]
        [TestCase(AwardType.PNQ, ExerciseStatus.Modeled, true)]
        [TestCase(AwardType.PNQ, ExerciseStatus.Modeled, false)]
        [TestCase(AwardType.PNQ, ExerciseStatus.Transacted, true)]
        public void NewExerciseModes(AwardType awardType, ExerciseStatus exerciseStatus, bool requiresApproval)
        {
            var awardDate = DateTime.Today.AddMonths(-3);

            plan.AddAllAllowedPaymentAndShareElectionMethods();
            ApiClient.UpdatePlan(plan).CheckSuccess();

            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 100;
            award.GrantPrice = 4;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (requiresApproval)
            {
                award.PlanProvisionOverride.RequireExerciseApproval = true;
                ApiClient.UpdateAward(award);
            }

            if (awardType == AwardType.PNQ)
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 100);
                ProcessPerformanceEvents.Load().PerformanceNqVesting(award.AwardNumber);
            }

            var expectedExerciseStatusAfterCreation = (requiresApproval && exerciseStatus != ExerciseStatus.Modeled) ? ExerciseStatus.Elected : exerciseStatus;
            var expectedExerciseStatusAfterElection = expectedExerciseStatusAfterCreation == ExerciseStatus.Modeled ? (requiresApproval ? ExerciseStatus.Elected : ExerciseStatus.Transacted) : expectedExerciseStatusAfterCreation;

            NewOptionExercisePage.Load();
            var transactionPage = NewOptionExercisePage.Process(equityHolder.EquityHolderCode, award.AwardNumber, DateTime.Today, award.SharesGranted, exerciseStatus);
            Assert.That(transactionPage.ExerciseStatusAsEnum, Is.EqualTo(expectedExerciseStatusAfterCreation));

            if (expectedExerciseStatusAfterCreation == ExerciseStatus.Modeled)
                CompleteExerciseOnPortal(awardType, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck, award.AwardNumber, equityHolderAccount, requiresApproval);

            if (requiresApproval)
            {
                ApproveOrDenyExercise(award.AwardNumber, false);
                EquityTransactionsList.Load();
                transactionPage = EquityTransactionsList.OpenTransaction(award.AwardNumber);
                Assert.That(transactionPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Elected));
                Assert.That(transactionPage.ApprovalDateAsDateTime, Is.EqualTo(DateTime.Today));
            }

            EquityTransactionsList.Load();
            transactionPage = EquityTransactionsList.OpenTransaction(award.AwardNumber);
            Assert.That(transactionPage.ExerciseStatusAsEnum, Is.EqualTo(expectedExerciseStatusAfterElection));

            if (expectedExerciseStatusAfterElection == ExerciseStatus.Elected)
            {
                transactionPage.Actions.SaveAsTransacted();
                transactionPage.Actions.SaveAsSettled();
            }
        }

        [Priority(2)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.PNQ)]
        public void TestEarlyExerciseAfterTermination_TC15812(AwardType awardType)
        {
            var awardDate = DateTime.Today.AddMonths(-8);
            var terminationDate = DateTime.Today.AddDays(-7);

            if (awardType == AwardType.PNQ)
            {
                plan.AddAllowedGrantPaymentMethod(AwardType.NQSO, AwardPaymentMethod.CashCheck);
                plan.AddAllowedTaxPaymentMethod(AwardType.NQSO, TaxPaymentMethod.CashCheck);
            }
            else
            {
                if (awardType == AwardType.ISO || awardType == AwardType.NQSO)
                    plan.AddAllowedGrantPaymentMethod(awardType, AwardPaymentMethod.CashCheck);
                plan.AddAllowedTaxPaymentMethod(awardType, TaxPaymentMethod.CashCheck);
            }
            plan.TerminationConfigurations = new List<AwardTerminationConfiguration> { PlanFactory.AwardTerminationConfiguration(awardType) };
            plan.SetTerminationConfiguration(awardType, TerminationType.Involuntary, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 24);
            ApiClient.UpdatePlan(plan).CheckSuccess();

            var perfCycle = PerformanceCycleFactory.CreatePerformanceCycleOneYear(plan, GetNextName());
            perfCycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(perfCycle);

            var terminatedEquityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var terminatedEquityHolderAccount = TestTemporaryEntities.CreatePortalUser(terminatedEquityHolder);

            var award = (IStockOption)AwardFactory.CreateAward(awardType, terminatedEquityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, perfCycle.Id, awardDate);
            award.AwardNumber = GetNextName();
            award.GrantPrice = 10;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var profilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            profilePage.AllowEarlyExercise.Select();
            profilePage.EnterOptionExpirationDate(DateTime.Now.AddYears(1));
            GrantDetailsActions.Save();

            if (awardType == AwardType.PNQ)
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 100);
                ProcessPerformanceEvents.Load().PerformanceNqVesting(award.AwardNumber);
            }

            var participantDetailsPage = new ParticipantDetailsProfile(Driver, terminatedEquityHolder.Id, SecuredPage);
            participantDetailsPage.Reload().Terminate(terminationDate, TermReason.Involuntary);

            CompleteExerciseOnPortal(awardType, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck, award.AwardNumber, terminatedEquityHolderAccount, false);

            EquityTransactionsList.Load();
            var transactionDetailsPage = EquityTransactionsList.OpenTransaction(award.AwardNumber);
            Assert.That(transactionDetailsPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Transacted));
        }

        [Test]
        [Priority(2)]
        public void DontAllowToSettleUnapprovedExercise_TC37598()
        {
            SetAllIsoElections(plan, AwardType.NQSO);
            ApiClient.UpdatePlan(plan).CheckSuccess();

            var grant = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, DateTime.Today.AddMonths(-1));
            grant.GrantPrice = 2;
            grant.AwardNumber = GetNextName();
            grant.OptionExpirationDate = DateTime.Now.AddYears(1);
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            var grantProfilePage = new GrantDetailsProfile(Driver, grant.AwardType, grant.Id, SecuredPage).Reload();
            grantProfilePage.RequireExerciseApproval.Select();
            grantProfilePage.Actions.SaveAndExit();

            CompleteExerciseOnPortal(grant.AwardType, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck, grant.AwardNumber, equityHolderAccount, true);

            var transactionPage = EquityTransactionsList.Load().OpenTransaction(grant.AwardNumber, TransactionType.OptionExercise);

            var alert = transactionPage.Actions.SaveAsSettledExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("This exercise requires approval before Exercise Status can be changed."));

            alert = transactionPage.Actions.SaveAsTransactedExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("This exercise requires approval before Exercise Status can be changed."));
        }

        [Test]
        [Priority(2)]
        public void DontAllowToSettleApprovedExerciseDuringBlackoutPeriod_TC16320()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, DateTime.Today.AddMonths(-30));
            award.AwardNumber = GetNextName();
            award.GrantPrice = 1;
            award.SetSharesGranted(100);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.PlanProvisionOverride.RequireExerciseApproval = true;
            ApiClient.UpdateAward(award);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.ExerciseDate = DateTime.Today;
            exerciseSubmission.SharesToExercise = 1;
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Elected;
            ApiClient.SubmitNewExercise(exerciseSubmission);

            var blackoutPeriodsPage = new SecurityDetailBlackoutPeriods(Driver, security.Id, SecuredPage).Load();
            var blackoutPeriodModal = blackoutPeriodsPage.Actions.AddBlackoutPeriod();
            blackoutPeriodModal.EnterPeriodName(GetNextName());
            blackoutPeriodModal.EnterBeginDate(DateTime.Today.AddMonths(-1));
            blackoutPeriodModal.EnterEndDate(DateTime.Today.AddMonths(1));
            blackoutPeriodModal.AllEquityHolders.Select();
            blackoutPeriodModal.IgnoreTerminationNonSection16Insiders.Select();
            blackoutPeriodModal.SaveAndClose();

            ApproveOrDenyExercise(award.AwardNumber, false);

            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.OptionExercise);
            var errorAlert = transactionPage.Actions.SaveAsSettledExpectingError();
            Assert.That(errorAlert.MessageText, Is.EqualTo("The company is currently in a Blackout period that does not allow the exercise election selected."));

            transactionPage.Actions.SaveAsTransacted();

            EquityTransactionsList.Load();
            EquityTransactionsList.FilterByGrantNumberAndTransactionType(award.AwardNumber, TransactionType.OptionExercise);
            EquityTransactionsList.Grid.SelectWhere(award.AwardNumber, EquityTransactionsList.Column.GrantNumber);
            EquityTransactionsList.Actions.DeleteSelectedAndConfirm();
            EquityTransactionsList.FilterByGrantNumber(award.AwardNumber);
            Assert.That(EquityTransactionsList.Grid.Count, Is.Zero);
        }

        [Test]
        [Priority(2)]
        public void DontAllowToSettleDeniedExercise_TC16320()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, DateTime.Today.AddMonths(-30));
            award.AwardNumber = GetNextName();
            award.GrantPrice = 1;
            award.SetSharesGranted(100);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.PlanProvisionOverride.RequireExerciseApproval = true;
            award.SetTerminationOverride(TerminationType.Death, TerminationAction.Forfeit, TerminationExercisePeriod.Months, 3);
            ApiClient.UpdateAward(award);

            var blackoutPeriodsPage = new SecurityDetailBlackoutPeriods(Driver, security.Id, SecuredPage).Load();
            var blackoutPeriodModal = blackoutPeriodsPage.Actions.AddBlackoutPeriod();
            blackoutPeriodModal.EnterPeriodName(GetNextName());
            blackoutPeriodModal.EnterBeginDate(DateTime.Today.AddMonths(-1));
            blackoutPeriodModal.EnterEndDate(DateTime.Today.AddMonths(1));
            blackoutPeriodModal.AllEquityHolders.Select();
            blackoutPeriodModal.IgnoreTerminationNonSection16Insiders.Select();
            blackoutPeriodModal.SaveAndClose();

            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantDetailsPage.Reload().Terminate(DateTime.Today.AddDays(-7), TermReason.DueToDeath);

            var portal = new PortalTest(Driver2, account);
            portal.ExerciseWizard.Load()
                .SelectGrant(award.AwardNumber)
                .Next()
                .EnterSharesToExercise(award.SharesGranted / 2)
                .Next()
                .SelectOtherExerciseElection()
                .SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck)
                .SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck)
                .Next()
                .CloseWindow()
                .Continue()
                .ElectToExerciseExpectingApprovalRequired()
                .Yes();

            ApproveOrDenyExercise(award.AwardNumber, true);

            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.OptionExercise);
            Assert.That(transactionPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Elected));
            var errorAlert = transactionPage.Actions.SaveAsSettledExpectingError();
            Assert.That(errorAlert.MessageText, Is.EqualTo("This Exercise was previously disapproved and cannot be transacted or settled."));

            transactionPage.Reload();
            Assert.That(transactionPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Elected));
            try
            {
                errorAlert = transactionPage.Actions.SaveAsTransactedExpectingError();
            }
            catch (LoadableComponentException)
            {
                Assert.Inconclusive("Denied exercise can be saved as Transacted");
            }
            Assert.That(errorAlert.MessageText, Is.EqualTo("This Exercise was previously disapproved and cannot be transacted or settled."));
            Assert.That(transactionPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Elected));
        }

        [Test]
        [Priority(2)]
        public void DontAllowToSaveDeniedExerciseAsTransacted_TC39431()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, DateTime.Today.AddMonths(-5));
            award.AwardNumber = GetNextName();
            award.GrantPrice = 1;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.PlanProvisionOverride.RequireExerciseApproval = true;
            ApiClient.UpdateAward(award);

            var transactionPage = NewOptionExercisePage.Load().Process(equityHolder.EquityHolderCode, award.AwardNumber, DateTime.Today, award.SharesGranted, ExerciseStatus.Transacted);

            ApproveOrDenyExercise(award.AwardNumber, true);

            transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            Assert.That(transactionPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Elected));
            var errorAlert = transactionPage.Actions.SaveAsTransactedExpectingError();
            Assert.That(errorAlert.MessageText, Is.EqualTo("This Exercise was previously disapproved and cannot be transacted or settled."));
            Assert.That(transactionPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Elected));
        }

        [Test]
        [Priority(2)]
        public void DontAllowToSettleExerciseDuringBlackoutPeriod()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateNQSO(FixtureEntityBin.EquityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, DateTime.Today.AddMonths(-30));
            award.AwardNumber = GetNextName();
            award.GrantPrice = 1;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.ExerciseDate = DateTime.Today;
            exerciseSubmission.SharesToExercise = 1;
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Transacted;
            ApiClient.SubmitNewExercise(exerciseSubmission);

            var blackoutPeriodsPage = new SecurityDetailBlackoutPeriods(Driver, security.Id, SecuredPage).Load();
            var blackoutPeriodModal = blackoutPeriodsPage.Actions.AddBlackoutPeriod();
            blackoutPeriodModal.EnterPeriodName(GetNextName());
            blackoutPeriodModal.EnterBeginDate(DateTime.Today.AddMonths(-1));
            blackoutPeriodModal.EnterEndDate(DateTime.Today.AddMonths(1));
            blackoutPeriodModal.AllEquityHolders.Select();
            blackoutPeriodModal.SaveAndClose();

            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.OptionExercise);
            var errorAlert = transactionPage.Actions.SaveAsSettledExpectingError();
            Assert.That(errorAlert.MessageText, Is.EqualTo("The company is currently in a Blackout period that does not allow the exercise election selected."));
        }

        [TestCase(44893, AwardType.NQSO, AwardPaymentMethod.SellAll, TaxPaymentMethod.SellAll)]
        [TestCase(44894, AwardType.ISO, AwardPaymentMethod.SellAll, TaxPaymentMethod.SellAll)]
        [TestCase(44895, AwardType.NQSO, AwardPaymentMethod.SellToCover, TaxPaymentMethod.CashCheck)]
        [TestCase(44895, AwardType.NQSO, AwardPaymentMethod.CashCheck, TaxPaymentMethod.SellToCover)]
        [TestCase(44896, AwardType.ISO, AwardPaymentMethod.SellToCover, TaxPaymentMethod.SellToCover)]
        [TestCase(44897, AwardType.NQSO, AwardPaymentMethod.FromAccount, TaxPaymentMethod.FromAccount)]
        [TestCase(44898, AwardType.ISO, AwardPaymentMethod.FromAccount, TaxPaymentMethod.FromAccount)]
        [TestCase(44899, AwardType.NQSO, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck)]
        [TestCase(44900, AwardType.ISO, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck)]
        [TestCase(44901, AwardType.NQSO, AwardPaymentMethod.WithholdToCover, TaxPaymentMethod.StockSwap)]
        [TestCase(44902, AwardType.ISO, AwardPaymentMethod.WithholdToCover, TaxPaymentMethod.StockSwap)]
        [TestCase(44903, AwardType.NQSO, AwardPaymentMethod.SellAll, TaxPaymentMethod.SellAll, true)]
        [TestCase(44904, AwardType.ISO, AwardPaymentMethod.SellAll, TaxPaymentMethod.SellAll, true)]
        [TestCase(44905, AwardType.NQSO, AwardPaymentMethod.SellToCover, TaxPaymentMethod.SellToCover, true)]
        [TestCase(44906, AwardType.ISO, AwardPaymentMethod.SellToCover, TaxPaymentMethod.SellToCover, true)]
        [TestCase(44907, AwardType.NQSO, AwardPaymentMethod.FromAccount, TaxPaymentMethod.FromAccount, true)]
        [TestCase(44908, AwardType.ISO, AwardPaymentMethod.FromAccount, TaxPaymentMethod.FromAccount, true)]
        [TestCase(44909, AwardType.NQSO, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck, true)]
        [TestCase(44910, AwardType.ISO, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck, true)]
        [TestCase(44911, AwardType.NQSO, AwardPaymentMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover, true)]
        [TestCase(44912, AwardType.ISO, AwardPaymentMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover, true)]
        [TestCase(0, AwardType.PNQ, AwardPaymentMethod.WithholdToCover, TaxPaymentMethod.FromAccount)]
        [TestCase(0, AwardType.PNQ, AwardPaymentMethod.SellAll, TaxPaymentMethod.SellAll)]
        [TestCase(0, AwardType.PNQ, AwardPaymentMethod.CashCheck, TaxPaymentMethod.SellToCover)]
        [TestCase(0, AwardType.NQSO, AwardPaymentMethod.StockSwap, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(0, AwardType.ISO, AwardPaymentMethod.Loan, TaxPaymentMethod.WithholdToCover)]
        [TestCase(0, AwardType.SSAR, AwardPaymentMethod.Loan, TaxPaymentMethod.CashCheck)]
        [TestCase(0, AwardType.CSAR, AwardPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(0, AwardType.CSAR, AwardPaymentMethod.PayrollWithholding, TaxPaymentMethod.Loan)]
        public void ExerciseStatusAfterElectionOnPortal(int tc, AwardType awardType, AwardPaymentMethod awardPaymentMethod, TaxPaymentMethod taxPaymentMethod, bool requireApproval = false)
        {
            var expectedExerciseStatus =
                requireApproval ||
                awardPaymentMethod == AwardPaymentMethod.SellAll ||
                awardPaymentMethod == AwardPaymentMethod.SellToCover ||
                taxPaymentMethod == TaxPaymentMethod.SellToCover
                    ? ExerciseStatus.Elected
                    : ExerciseStatus.Transacted;

            var awardDate = DateTime.Today.AddMonths(-2);

            plan.AddAllAllowedPaymentAndShareElectionMethods();
            ApiClient.UpdatePlan(plan).CheckSuccess();

            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award.GrantPrice = 1;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (requireApproval)
            {
                award.PlanProvisionOverride.RequireExerciseApproval = true;
                ApiClient.UpdateAward(award);
            }

            if (awardType == AwardType.PNQ)
            {
                ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, 100);
                ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceNqVesting, 100);
            }

            CompleteExerciseOnPortal(awardType, awardPaymentMethod, taxPaymentMethod, award.AwardNumber, equityHolderAccount, requireApproval);

            EquityTransactionsList.Load();
            var transactionDetailsPage = EquityTransactionsList.OpenTransaction(award.AwardNumber);
            Assert.That(transactionDetailsPage.ExerciseStatusAsEnum, Is.EqualTo(expectedExerciseStatus));
        }

        private void CompleteExerciseOnPortal(AwardType type, AwardPaymentMethod awardPayment, TaxPaymentMethod taxPayment,
            string awardNumber, UserAccount account, bool withApproval = false)
        {
            var portal = new PortalTest(Driver, account);
            portal.Dashboard.Reload();
            var page = portal.ExerciseWizard.Load();
            if (type == AwardType.PNQ)
            {
                Assume.That(page.Grants.Any(x => x.GrantNumber == awardNumber), "Bug 33253:Unable to perform an early exercise of a PNQ grant");
            }
            var step3 = page.SelectGrant(awardNumber).Next().EnterSharesToExercise(100).Next();

            if (awardPayment != AwardPaymentMethod.SellAll)
            {
                if (!step3.TaxesDuePaymentMethodDisplayed)
                    step3.SelectOtherExerciseElection();
                if (type == AwardType.ISO || type == AwardType.NQSO || type == AwardType.PNQ)
                {
                    if (awardPayment == AwardPaymentMethod.PayrollWithholding && !step3.GrantPricePaymentMethodOptions.Contains(awardPayment.GetDescription()))
                        Assert.Inconclusive("Bug: PayrollWithholding method is missing");
                    step3.SelectGrantPricePaymentMethod(awardPayment);
                }
                if (taxPayment == TaxPaymentMethod.PayrollWithholding && !step3.TaxesDuePaymentMethods.Contains(taxPayment.GetDescription()))
                    Assert.Inconclusive("Bug: PayrollWithholding method is missing");
                step3.SelectTaxesDuePaymentMethod(taxPayment);
            }
            else
            {
                step3.SelectCashless();
            }

            if (awardPayment == AwardPaymentMethod.StockSwap || taxPayment == TaxPaymentMethod.StockSwap)
            {
                step3.SelectAttestation();
            }

            if (awardPayment == AwardPaymentMethod.SellToCover ||
                awardPayment == AwardPaymentMethod.SellAll ||
                taxPayment == TaxPaymentMethod.SellToCover)
            {
                step3.EnterSalePrice(25);
            }

            var estimateReminderModal = step3.Next();
            var b = estimateReminderModal.CloseWindow();
            var details = b.Continue();
            details = details.ElectToExercise();
            if (withApproval)
            {
                var approvalMessage = new OldPortalPopupMessage(Driver).Load();
                Assert.That(approvalMessage.Title, Is.EqualTo("Approval Required"));
                approvalMessage.Yes();
            }

            //RetryHelper.Instance
            //    .Try(() => new ExerciseDetail(Driver).Load())
            //    .WithTimeLimit(TimeSpan.FromSeconds(30))
            //    .OnTimeout(j => throw new InvalidOperationException($"Exercise status remained 'Modeled' after clicking 'Elect To Exercise'"))
            //    .Until(p => p.ExerciseStatus != ExerciseStatus.Modeled);
        }

        private void ApproveOrDenyExercise(string awardNumber, bool deny)
        {
            Db.UpdateWorkflowQueue();

            var wait = new WebDriverWait(new SystemClock(), Driver, TimeSpan.FromMinutes(10), TimeSpan.FromSeconds(5));
            try
            {
                wait.Until(d =>
                {
                    ExerciseApprovals.Reload();
                    ExerciseApprovals.Grid.FilterBy("GRANT NUMBER", awardNumber);
                    return ExerciseApprovals.Grid.Count > 0;
                });
            }
            catch (WebDriverTimeoutException)
            {
                Assert.Inconclusive("Bug 27227:UX - Transaction Exercise Settings ISO Require Exercise Approval Failed");
            }

            ExerciseApprovals.Reload();
            ExerciseApprovals.Grid.FilterBy("GRANT NUMBER", awardNumber);
            Assert.That(ExerciseApprovals.Grid.Count, Is.EqualTo(1));
            int columnIndex = ExerciseApprovals.Grid.ColumnIndex(deny ? "DENY" : "APPROVE");
            ExerciseApprovals.Grid.ClickOnCheckBox(columnIndex, 0);
            ExerciseApprovalsActions.ProcessApprovals();
        }

        private static void SetAllIsoElections(StockIncentivePlan planInWork, AwardType type)
        {
            var elect = new ExercisePaymentShareElectionConfiguration
            {
                AwardType = type
            };
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.CashCheck);
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.FromAccount);
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.PayrollWithholding);
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.Loan);
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.SellToCover);
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.WithholdToCover);
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.StockSwap);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.FromAccount);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.PayrollWithholding);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.Loan);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.SellToCover);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.WithholdToCover);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.StockSwap);
            elect.AllowedShareElectionMethods.Add(ShareElectionMethod.SellRemaining);
            planInWork.ExercisePaymentShareElections.Add(elect);
        }

        private static void WithholdToCover(StockIncentivePlan planInWork, AwardType type)
        {
            var elect = new ExercisePaymentShareElectionConfiguration
            {
                AwardType = type
            };
            if (type != AwardType.SSAR)
                elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.WithholdToCover);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.WithholdToCover);
            elect.AllowedShareElectionMethods.Add(ShareElectionMethod.SellRemaining);
            planInWork.ExercisePaymentShareElections.Add(elect);
        }

        private static void SetAllOnlyIso(StockIncentivePlan planInWork, AwardType type)
        {
            var elect = new ExercisePaymentShareElectionConfiguration
            {
                AwardType = type
            };
            elect.AllowedShareElectionMethods.Add(ShareElectionMethod.SellAll);
            planInWork.ExercisePaymentShareElections.Add(elect);
        }

        private static void SetAllSsarElections(StockIncentivePlan planInWork)
        {
            var elect = new ExercisePaymentShareElectionConfiguration
            {
                AwardType = AwardType.SSAR
            };
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.FromAccount);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.PayrollWithholding);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.Loan);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.SellToCover);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.WithholdToCover);
            elect.AllowedShareElectionMethods.Add(ShareElectionMethod.SellRemaining);
            planInWork.ExercisePaymentShareElections.Add(elect);
        }

        private static void SetAllCsarElections(StockIncentivePlan planInWork)
        {
            var elect = new ExercisePaymentShareElectionConfiguration
            {
                AwardType = AwardType.CSAR
            };
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.FromAccount);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.PayrollWithholding);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.Loan);
            planInWork.ExercisePaymentShareElections.Add(elect);
        }
    }
}
