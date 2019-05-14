using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Securities;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions.TaxPayment
{
    [Category(TestCategory.TakesLongTime)]
    public class TaxPaymentMethods : BaseDiabloTest
    {
        private StockIncentivePlan Plan { get; set; }
        private Security Security { get; set; }
        private EquityHolder EquityHolder { get; set; }

        [SetUp]
        public void SetUp()
        {
            var company = ApiClient.GetCompany(CompanyId);
            if (!company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab || !company.ParticipantPortalConfiguration.OtherSettings.ShowRSTaxElectionWizard)
            {
                company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
                company.ParticipantPortalConfiguration.OtherSettings.ShowRSTaxElectionWizard = true;
                ApiClient.UpdateCompany(company);
            }

            Security = SecurityFactory.CreateSecurity(CompanyId);
            Security.AddMarketPrices(DateTime.Today.AddDays(600), 1200);
            Security.Id = TestTemporaryEntities.CreateSecurity(Security);

            Plan = PlanFactory.CreateStockIncentivePlan(CompanyId, Security.Id);
            Plan.Id = TestTemporaryEntities.CreatePlan(Plan);

            EquityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            EquityHolder.Id = TestTemporaryEntities.CreateEquityHolder(EquityHolder);
        }

        [Priority(2)]
        [TestCase(19905, AwardType.PSUM, TaxPaymentMethod.CashCheck, DuringBlackout.NoBlackout)]
        [TestCase(19906, AwardType.PSUM, TaxPaymentMethod.CashCheck, DuringBlackout.Blackout)]
        [TestCase(19907, AwardType.PSUM, TaxPaymentMethod.FromAccount, DuringBlackout.NoBlackout)]
        [TestCase(19908, AwardType.PSUM, TaxPaymentMethod.FromAccount, DuringBlackout.Blackout)]
        [TestCase(19909, AwardType.PSUM, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(19910, AwardType.PSUM, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(19911, AwardType.PSUM, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(19912, AwardType.PSUM, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        [TestCase(19913, AwardType.PSUM, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(19914, AwardType.PSUM, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(19915, AwardType.PSUM, TaxPaymentMethod.WithholdToCover, DuringBlackout.NoBlackout)]
        [TestCase(19916, AwardType.PSUM, TaxPaymentMethod.WithholdToCover, DuringBlackout.Blackout)]
        [TestCase(19989, AwardType.RSU, TaxPaymentMethod.CashCheck, DuringBlackout.NoBlackout)]
        [TestCase(19990, AwardType.RSU, TaxPaymentMethod.CashCheck, DuringBlackout.Blackout)]
        [TestCase(19991, AwardType.RSU, TaxPaymentMethod.FromAccount, DuringBlackout.NoBlackout)]
        [TestCase(19992, AwardType.RSU, TaxPaymentMethod.FromAccount, DuringBlackout.Blackout)]
        [TestCase(19993, AwardType.RSU, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(19994, AwardType.RSU, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(19995, AwardType.RSU, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(19996, AwardType.RSU, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        [TestCase(19997, AwardType.RSU, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(19998, AwardType.RSU, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(19999, AwardType.RSU, TaxPaymentMethod.WithholdToCover, DuringBlackout.NoBlackout)]
        [TestCase(20000, AwardType.RSU, TaxPaymentMethod.WithholdToCover, DuringBlackout.Blackout)]
        public void DefaultTaxPaymentForDeferredRelease(int tc, AwardType awardType, TaxPaymentMethod defaultTaxPaymentMethod, DuringBlackout duringBlackout)
        {
            if (duringBlackout == DuringBlackout.Blackout)
                CreateBlackout();
            UpdatePlanTaxPaymentConfiguration(awardType, TransactionType.RSTaxAtRelease, defaultTaxPaymentMethod, defaultTaxPaymentMethod);

            var award = CreateAward(awardType, DateTime.Today.AddMonths(-18));
            award.ReleaseDateAfterDeferral = DateTime.Today.AddMonths(-1);
            ApiClient.UpdateAward(award);

            ProcessDeferredRelease(award.AwardNumber, awardType.IsPerformance(), false);

            var actualTaxPaymentMethod = default(TaxPaymentMethod);
            EquityTransactionsList.Load();
            try
            {
                actualTaxPaymentMethod = EquityTransactionsList.OpenTransaction(award.AwardNumber, TransactionType.RSTaxAtRelease).TaxPaymentMethodAsEnum;
            }
            catch (Exception exc) when (exc is TransactionNotFoundException || exc is InvalidOperationException)
            {
                if (duringBlackout == DuringBlackout.Blackout && defaultTaxPaymentMethod == TaxPaymentMethod.SellToCover)
                    Assume.That(actualTaxPaymentMethod, Is.EqualTo(defaultTaxPaymentMethod), "Bug 34038:Unable to complete a Deferred Release event during blackout using Sell to Cover payment method");
            }
            Assert.That(actualTaxPaymentMethod, Is.EqualTo(defaultTaxPaymentMethod));
        }

        [Priority(2)]
        [Category(TestCategory.NonTdaPortal)]
        [TestCase(19917, AwardType.PSUM, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(19918, AwardType.PSUM, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(19917, AwardType.PSUM, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(19918, AwardType.PSUM, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(20001, AwardType.RSU, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(20002, AwardType.RSU, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(20001, AwardType.RSU, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(20002, AwardType.RSU, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        public void ElectedTaxPaymentForDeferredRelease(int tc, AwardType awardType, TaxPaymentMethod defaultTaxPaymentMethod, TaxPaymentMethod electedTaxPaymentMethod, DuringBlackout duringBlackout)
        {
            if (duringBlackout == DuringBlackout.Blackout)
                CreateBlackout();
            UpdatePlanTaxPaymentConfiguration(awardType, TransactionType.RSTaxAtRelease, defaultTaxPaymentMethod, defaultTaxPaymentMethod);

            var award = CreateAward(awardType, DateTime.Today.AddMonths(-18));
            award.ReleaseDateAfterDeferral = DateTime.Today.AddMonths(1);
            ApiClient.UpdateAward(award);

            ElectTaxPaymentFromPortal(award.AwardNumber, electedTaxPaymentMethod);

            // Tax election can only be made before the release date, 
            // but a deferred release can only be processed after that date. 
            // So, in order to test tax election for a deferred release, we do the following:
            // 1. Create an award with the release date in the future
            // 2. Submit tax election
            // 3. Change the release date to one in the past
            // 4. Process a deferred release
            award = (IRestrictedAward)ApiClient.GetAward(award.AwardType, award.Id);
            award.ReleaseDateAfterDeferral = DateTime.Today.AddMonths(-1);
            ApiClient.UpdateAward(award);

            ProcessDeferredRelease(award.AwardNumber, awardType.IsPerformance(), false);

            var actualTaxPaymentMethod = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.RSTaxAtRelease).TaxPaymentMethodAsEnum;
            if (duringBlackout == DuringBlackout.Blackout && electedTaxPaymentMethod == TaxPaymentMethod.SellToCover)
                Assume.That(actualTaxPaymentMethod, Is.EqualTo(electedTaxPaymentMethod), "Bug 34038:Unable to complete a Deferred Release event during blackout using Sell to Cover payment method");
            Assert.That(actualTaxPaymentMethod, Is.EqualTo(electedTaxPaymentMethod));
        }

        [Priority(2)]
        [TestCase(19969, AwardType.RSA, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(19970, AwardType.RSA, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(19971, AwardType.RSA, TaxPaymentMethod.WithholdToCover, DuringBlackout.NoBlackout)]
        [TestCase(19972, AwardType.RSA, TaxPaymentMethod.WithholdToCover, DuringBlackout.Blackout)]
        [TestCase(19969, AwardType.RSA, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(19970, AwardType.RSA, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(19971, AwardType.RSA, TaxPaymentMethod.FromAccount, DuringBlackout.NoBlackout)]
        [TestCase(19972, AwardType.RSA, TaxPaymentMethod.FromAccount, DuringBlackout.Blackout)]
        [TestCase(19891, AwardType.PSSM, TaxPaymentMethod.CashCheck, DuringBlackout.Blackout)]
        [TestCase(19892, AwardType.PSSM, TaxPaymentMethod.CashCheck, DuringBlackout.NoBlackout)]
        [TestCase(19893, AwardType.PSSM, TaxPaymentMethod.FromAccount, DuringBlackout.Blackout)]
        [TestCase(19894, AwardType.PSSM, TaxPaymentMethod.FromAccount, DuringBlackout.NoBlackout)]
        [TestCase(19895, AwardType.PSSM, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(19896, AwardType.PSSM, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(19897, AwardType.PSSM, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        [TestCase(19898, AwardType.PSSM, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(19899, AwardType.PSSM, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(19900, AwardType.PSSM, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(19901, AwardType.PSSM, TaxPaymentMethod.WithholdToCover, DuringBlackout.Blackout)]
        [TestCase(19902, AwardType.PSSM, TaxPaymentMethod.WithholdToCover, DuringBlackout.NoBlackout)]
        public void DefaultTaxPaymentFor83b(int tc, AwardType awardType, TaxPaymentMethod defaultTaxPaymentMethod, DuringBlackout duringBlackout)
        {
            Assume.That(defaultTaxPaymentMethod != TaxPaymentMethod.SellToCover && defaultTaxPaymentMethod != TaxPaymentMethod.WithholdToCover, "TODO: Why are SellToCover/WithholdToCover unavailable for 83(b) events?");

            if (duringBlackout == DuringBlackout.Blackout)
                CreateBlackout();
            UpdatePlanTaxPaymentConfiguration(awardType, TransactionType._83bElection, defaultTaxPaymentMethod, defaultTaxPaymentMethod);

            var award = CreateAward(awardType, DateTime.Today.AddMonths(1));
            award.Opted83bElection = true;
            ApiClient.UpdateAward(award);

            Process83bEvent(awardType, award.AwardNumber);

            var actualTaxPaymentMethod = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType._83bElection).TaxPaymentMethodAsEnum;
            Assert.That(actualTaxPaymentMethod, Is.EqualTo(defaultTaxPaymentMethod));
        }

        [Priority(2)]
        [Category(TestCategory.NonTdaPortal)]
        [TestCase(19973, AwardType.RSA, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(19974, AwardType.RSA, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(19973, AwardType.RSA, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(19974, AwardType.RSA, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(19903, AwardType.PSSM, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(19904, AwardType.PSSM, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(19903, AwardType.PSSM, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(19904, AwardType.PSSM, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        public void ElectedTaxPaymentFor83b(int tc, AwardType awardType, TaxPaymentMethod defaultTaxPaymentMethod, TaxPaymentMethod electedTaxPaymentMethod, DuringBlackout duringBlackout)
        {
            Assume.That(defaultTaxPaymentMethod != TaxPaymentMethod.SellToCover && defaultTaxPaymentMethod != TaxPaymentMethod.WithholdToCover, "TODO: Why are SellToCover/WithholdToCover unavailable for 83(b) events?");
            Assume.That(electedTaxPaymentMethod != TaxPaymentMethod.SellToCover && electedTaxPaymentMethod != TaxPaymentMethod.WithholdToCover, "TODO: Why are SellToCover/WithholdToCover unavailable for 83(b) events?");

            if (duringBlackout == DuringBlackout.Blackout)
                CreateBlackout();
            UpdatePlanTaxPaymentConfiguration(awardType, TransactionType._83bElection, defaultTaxPaymentMethod, defaultTaxPaymentMethod);

            var award = CreateAward(awardType, DateTime.Today.AddMonths(1));
            award.Opted83bElection = true;
            ApiClient.UpdateAward(award);

            ElectTaxPaymentFromPortal(award.AwardNumber, electedTaxPaymentMethod, is83b: true);

            Process83bEvent(awardType, award.AwardNumber);

            var actualTaxPaymentMethod = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType._83bElection).TaxPaymentMethodAsEnum;
            Assert.That(actualTaxPaymentMethod, Is.EqualTo(electedTaxPaymentMethod));
        }

        [Priority(2)]
        [TestCase(20017, AwardType.RSU, TaxPaymentMethod.CashCheck, DuringBlackout.NoBlackout)]
        [TestCase(20018, AwardType.RSU, TaxPaymentMethod.CashCheck, DuringBlackout.Blackout)]
        [TestCase(20019, AwardType.RSU, TaxPaymentMethod.FromAccount, DuringBlackout.NoBlackout)]
        [TestCase(20020, AwardType.RSU, TaxPaymentMethod.FromAccount, DuringBlackout.Blackout)]
        [TestCase(20021, AwardType.RSU, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(20022, AwardType.RSU, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(20023, AwardType.RSU, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(20024, AwardType.RSU, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        [TestCase(20025, AwardType.RSU, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(20026, AwardType.RSU, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(20027, AwardType.RSU, TaxPaymentMethod.WithholdToCover, DuringBlackout.NoBlackout)]
        [TestCase(20028, AwardType.RSU, TaxPaymentMethod.WithholdToCover, DuringBlackout.Blackout)]
        public void DefaultTaxPaymentForRetirementEligibilityDate(int tc, AwardType awardType, TaxPaymentMethod defaultTaxPaymentMethod, DuringBlackout duringBlackout)
        {
            Assume.That(defaultTaxPaymentMethod != TaxPaymentMethod.SellToCover && defaultTaxPaymentMethod != TaxPaymentMethod.WithholdToCover, "TODO: Why are SellToCover/WithholdToCover unavailable for RE Date events?");

            if (duringBlackout == DuringBlackout.Blackout)
                CreateBlackout();
            UpdatePlanTaxPaymentConfiguration(awardType, TransactionType.RSUREDate, defaultTaxPaymentMethod, defaultTaxPaymentMethod);

            var award = CreateAward(awardType, DateTime.Today.AddMonths(-6));
            award.RetirementEligibilityDate = DateTime.Today.AddMonths(-1);
            award.SetTerminationOverride(TerminationType.Retirement, TerminationAction.ContinueVest, TerminationExercisePeriod.Days, 1);
            ApiClient.UpdateAward(award);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.RetirementEligibility);
            var actualTaxPaymentMethod = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.RSUREDate).TaxPaymentMethodAsEnum;
            Assert.That(actualTaxPaymentMethod, Is.EqualTo(defaultTaxPaymentMethod));
        }

        [Priority(2)]
        [Category(TestCategory.NonTdaPortal)]
        [TestCase(20029, AwardType.RSU, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(20030, AwardType.RSU, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(20029, AwardType.RSU, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(20030, AwardType.RSU, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        public void ElectedTaxPaymentForRetirementEligibilityDate(int tc, AwardType awardType, TaxPaymentMethod defaultTaxPaymentMethod, TaxPaymentMethod electedTaxPaymentMethod, DuringBlackout duringBlackout)
        {
            Assume.That(defaultTaxPaymentMethod != TaxPaymentMethod.SellToCover && defaultTaxPaymentMethod != TaxPaymentMethod.WithholdToCover, "TODO: Why are SellToCover/WithholdToCover unavailable for RE Date events?");
            Assume.That(electedTaxPaymentMethod != TaxPaymentMethod.SellToCover && electedTaxPaymentMethod != TaxPaymentMethod.WithholdToCover, "TODO: Why are SellToCover/WithholdToCover unavailable for RE Date events?");

            if (duringBlackout == DuringBlackout.Blackout)
                CreateBlackout();
            UpdatePlanTaxPaymentConfiguration(awardType, TransactionType.RSUREDate, defaultTaxPaymentMethod, defaultTaxPaymentMethod);

            var award = CreateAward(awardType, DateTime.Today.AddMonths(-6));
            award.RetirementEligibilityDate = DateTime.Today.AddMonths(1);
            award.SetTerminationOverride(TerminationType.Retirement, TerminationAction.ContinueVest, TerminationExercisePeriod.Days, 1);
            ApiClient.UpdateAward(award);

            ElectTaxPaymentFromPortal(award.AwardNumber, electedTaxPaymentMethod);

            award = (IRestrictedAward)ApiClient.GetAward(award.AwardType, award.Id);
            award.RetirementEligibilityDate = DateTime.Today.AddMonths(-1);
            ApiClient.UpdateAward(award);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.RetirementEligibility);
            var actualTaxPaymentMethod = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.RSUREDate).TaxPaymentMethodAsEnum;
            Assert.That(actualTaxPaymentMethod, Is.EqualTo(electedTaxPaymentMethod));
        }

        [Priority(2)]
        [TestCase(20045, AwardType.RSU, TaxPaymentMethod.CashCheck, DuringBlackout.NoBlackout)]
        [TestCase(20046, AwardType.RSU, TaxPaymentMethod.CashCheck, DuringBlackout.Blackout)]
        [TestCase(20047, AwardType.RSU, TaxPaymentMethod.FromAccount, DuringBlackout.NoBlackout)]
        [TestCase(20048, AwardType.RSU, TaxPaymentMethod.FromAccount, DuringBlackout.Blackout)]
        [TestCase(20049, AwardType.RSU, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(20050, AwardType.RSU, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(20051, AwardType.RSU, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(20052, AwardType.RSU, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        [TestCase(20053, AwardType.RSU, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(20054, AwardType.RSU, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(20055, AwardType.RSU, TaxPaymentMethod.WithholdToCover, DuringBlackout.NoBlackout)]
        [TestCase(20056, AwardType.RSU, TaxPaymentMethod.WithholdToCover, DuringBlackout.Blackout)]
        public void DefaultTaxPaymentForVestWithReleaseAfterRetirementEligibilityDate(int tc, AwardType awardType, TaxPaymentMethod defaultTaxPaymentMethod, DuringBlackout duringBlackout)
        {
            Assume.That(defaultTaxPaymentMethod != TaxPaymentMethod.SellToCover && defaultTaxPaymentMethod != TaxPaymentMethod.WithholdToCover, "TODO: Why are SellToCover/WithholdToCover unavailable for RE Date events?");

            if (duringBlackout == DuringBlackout.Blackout)
                CreateBlackout();
            UpdatePlanTaxPaymentConfiguration(awardType, TransactionType.RSUREVestWRel, defaultTaxPaymentMethod, defaultTaxPaymentMethod);

            var award = CreateAward(awardType, DateTime.Today.AddMonths(-6));
            award.RetirementEligibilityDate = DateTime.Today.AddMonths(-1);
            award.SetTerminationOverride(TerminationType.Retirement, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 60);
            ApiClient.UpdateAward(award);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.RetirementEligibility);
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.RetirementEligibilityWithRelease);
            var actualTaxPaymentMethod = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.RSUREVestWRel).TaxPaymentMethodAsEnum;
            Assert.That(actualTaxPaymentMethod, Is.EqualTo(defaultTaxPaymentMethod));
        }

        [Priority(1)]
        [Category(TestCategory.NonTdaPortal)]
        [TestCase(20057, AwardType.RSU, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(20058, AwardType.RSU, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(20057, AwardType.RSU, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(20058, AwardType.RSU, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        public void ElectedTaxPaymentForVestWithReleaseAfterRetirementEligibilityDate(int tc, AwardType awardType, TaxPaymentMethod defaultTaxPaymentMethod, TaxPaymentMethod electedTaxPaymentMethod, DuringBlackout duringBlackout)
        {
            Assume.That(defaultTaxPaymentMethod != TaxPaymentMethod.SellToCover && defaultTaxPaymentMethod != TaxPaymentMethod.WithholdToCover, "TODO: Why are SellToCover/WithholdToCover unavailable for RE Date events?");
            Assume.That(electedTaxPaymentMethod != TaxPaymentMethod.SellToCover && electedTaxPaymentMethod != TaxPaymentMethod.WithholdToCover, "TODO: Why are SellToCover/WithholdToCover unavailable for RE Date events?");

            if (duringBlackout == DuringBlackout.Blackout)
                CreateBlackout();
            UpdatePlanTaxPaymentConfiguration(awardType, TransactionType.RSUREVestWRel, defaultTaxPaymentMethod, defaultTaxPaymentMethod);

            var award = CreateAward(awardType, DateTime.Today.AddMonths(-6));
            award.RetirementEligibilityDate = DateTime.Today.AddMonths(-1);
            award.SetTerminationOverride(TerminationType.Retirement, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 60);
            ApiClient.UpdateAward(award);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.RetirementEligibility);

            ElectTaxPaymentFromPortal(award.AwardNumber, electedTaxPaymentMethod, isAfterRetirementEligibility: true);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.RetirementEligibilityWithRelease);

            var actualTaxPaymentMethod = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.RSUREVestWRel).TaxPaymentMethodAsEnum;
            Assert.That(actualTaxPaymentMethod, Is.EqualTo(electedTaxPaymentMethod));
        }

        [Priority(2)]
        [TestCase(20031, AwardType.RSU, TaxPaymentMethod.CashCheck, DuringBlackout.NoBlackout)]
        [TestCase(20032, AwardType.RSU, TaxPaymentMethod.CashCheck, DuringBlackout.Blackout)]
        [TestCase(20033, AwardType.RSU, TaxPaymentMethod.FromAccount, DuringBlackout.NoBlackout)]
        [TestCase(20034, AwardType.RSU, TaxPaymentMethod.FromAccount, DuringBlackout.Blackout)]
        [TestCase(20035, AwardType.RSU, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(20036, AwardType.RSU, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(20037, AwardType.RSU, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(20038, AwardType.RSU, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        [TestCase(20039, AwardType.RSU, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(20040, AwardType.RSU, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(20041, AwardType.RSU, TaxPaymentMethod.WithholdToCover, DuringBlackout.NoBlackout)]
        [TestCase(20042, AwardType.RSU, TaxPaymentMethod.WithholdToCover, DuringBlackout.Blackout)]
        //[Ignore("Bug 33617:Unable to process Vest With Deferral After Retirement Eligibility")]
        public void DefaultTaxPaymentForVestWithDeferralAfterRetirementEligibilityDate(int tc, AwardType awardType, TaxPaymentMethod defaultTaxPaymentMethod, DuringBlackout duringBlackout)
        {
            Assume.That(defaultTaxPaymentMethod != TaxPaymentMethod.SellToCover && defaultTaxPaymentMethod != TaxPaymentMethod.WithholdToCover, "TODO: Why are SellToCover/WithholdToCover unavailable for RE Date events?");

            if (duringBlackout == DuringBlackout.Blackout)
                CreateBlackout();
            UpdatePlanTaxPaymentConfiguration(awardType, TransactionType.RSUREVestWDef, defaultTaxPaymentMethod, defaultTaxPaymentMethod);

            var award = CreateAward(awardType, DateTime.Today.AddMonths(-18));
            award.RetirementEligibilityDate = DateTime.Today.AddMonths(-15);
            award.ReleaseDateAfterDeferral = DateTime.Today.AddMonths(-1);
            award.SetTerminationOverride(TerminationType.Retirement, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 60);
            ApiClient.UpdateAward(award);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.RetirementEligibility);
            ProcessDeferredRelease(award.AwardNumber, false, true);
            var actualTaxPaymentMethod = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.RSUREVestWDef).TaxPaymentMethodAsEnum;
            Assert.That(actualTaxPaymentMethod, Is.EqualTo(defaultTaxPaymentMethod));
        }

        [Priority(2)]
        [Category(TestCategory.NonTdaPortal)]
        [TestCase(20043, AwardType.RSU, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(20044, AwardType.RSU, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(20043, AwardType.RSU, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(20044, AwardType.RSU, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        //[Ignore("Bug 33617:Unable to process Vest With Deferral After Retirement Eligibility")]
        public void ElectedTaxPaymentForVestWithDeferralAfterRetirementEligibilityDate(int tc, AwardType awardType, TaxPaymentMethod defaultTaxPaymentMethod, TaxPaymentMethod electedTaxPaymentMethod, DuringBlackout duringBlackout)
        {
            Assume.That(defaultTaxPaymentMethod != TaxPaymentMethod.SellToCover && defaultTaxPaymentMethod != TaxPaymentMethod.WithholdToCover, "TODO: Why are SellToCover/WithholdToCover unavailable for RE Date events?");
            Assume.That(electedTaxPaymentMethod != TaxPaymentMethod.SellToCover && electedTaxPaymentMethod != TaxPaymentMethod.WithholdToCover, "TODO: Why are SellToCover/WithholdToCover unavailable for RE Date events?");

            if (duringBlackout == DuringBlackout.Blackout)
                CreateBlackout();
            UpdatePlanTaxPaymentConfiguration(awardType, TransactionType.RSUREVestWDef, defaultTaxPaymentMethod, defaultTaxPaymentMethod);

            var award = CreateAward(awardType, DateTime.Today.AddMonths(-18));
            award.RetirementEligibilityDate = DateTime.Today.AddMonths(-15);
            award.ReleaseDateAfterDeferral = DateTime.Today.AddMonths(1);
            award.SetTerminationOverride(TerminationType.Retirement, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 60);
            ApiClient.UpdateAward(award);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.RetirementEligibility);

            ElectTaxPaymentFromPortal(award.AwardNumber, electedTaxPaymentMethod, isAfterRetirementEligibility: true);

            ProcessDeferredRelease(award.AwardNumber, false, true);
            var actualTaxPaymentMethod = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.RSUREVestWDef).TaxPaymentMethodAsEnum;
            Assert.That(actualTaxPaymentMethod, Is.EqualTo(defaultTaxPaymentMethod));
        }

        private void CreateBlackout()
        {
            var blackout = SecurityFactory.CreateBlackoutPeriod(GetNextName(), DateTime.Today.AddYears(-2), DateTime.Today.AddYears(2));
            ApiClient.CreateBlackout(Security.Id, blackout).CheckSuccess();

            //var blackoutPeriodsPage = new SecurityDetailBlackoutPeriods(Driver, Security.Id, SecuredPage).Load();
            //var modal = blackoutPeriodsPage.Actions.AddBlackoutPeriod();
            //modal.EnterPeriodName(GetNextName());
            //modal.EnterBeginDate(DateTime.Today.AddYears(-2));
            //modal.EnterEndDate(DateTime.Today.AddYears(2));
            //modal.AllEquityHolders.Select();
            //modal.SaveAndClose();
        }

        private void UpdatePlanTaxPaymentConfiguration(AwardType awardType, TransactionType transactionType, TaxPaymentMethod defaultTaxPaymentMethod, TaxPaymentMethod defaultTaxPaymentMethodDuringBlackout)
        {
            Plan.AddAllTaxPaymentMethods();
            var taxPaymentConfiguration = Plan.FindTaxPaymentConfiguration(awardType, transactionType);
            taxPaymentConfiguration.ParticipantTaxPaymentElectionPermitted = true;
            if (taxPaymentConfiguration.TaxPaymentElectionChoices.Contains(defaultTaxPaymentMethod))
                taxPaymentConfiguration.DefaultTaxPaymentMethod = defaultTaxPaymentMethod;
            else
                taxPaymentConfiguration.DefaultTaxPaymentMethod = TaxPaymentMethod.CashCheck;
            if (taxPaymentConfiguration.TaxPaymentElectionChoices.Contains(defaultTaxPaymentMethodDuringBlackout))
                taxPaymentConfiguration.DefaultTaxPaymentMethodDuringBlackout = defaultTaxPaymentMethodDuringBlackout;
            else
                taxPaymentConfiguration.DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.CashCheck;
            taxPaymentConfiguration.OpenElectionDaysBeforeTaxEvent = 365;
            taxPaymentConfiguration.CloseElectionDaysBeforeTaxEvent = 1;
            ApiClient.UpdatePlan(Plan);
        }

        private void ElectTaxPaymentFromPortal(string awardNumber, TaxPaymentMethod electedTaxPaymentMethod, bool is83b = false, bool isAfterRetirementEligibility = false)
        {
            var portalPassword = "Password11";
            var account = ApiClient.GetUserAccountDetails(EquityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();
            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();
            var portfolio = portal.Portfolio.Reload();
            if (is83b)
            {
                Assume.That(portfolio.GetGrant(awardNumber).TaxElectionOrEditElectionDisplayed, "Bug 34014:UX - \"Tax Election\" button doesn't appear in Portfolio for 83(b) events");
            }
            if (isAfterRetirementEligibility)
            {
                Assume.That(portfolio.GetGrant(awardNumber).TaxElectionOrEditElectionDisplayed, "Bug 33617:Unable to process Vest With Deferral After Retirement Eligibility");
            }
            var electionPage = portfolio.GetGrant(awardNumber).EditElection();
            electionPage.SelectTaxMethod(electedTaxPaymentMethod);
            electionPage.Submit();
        }

        private IRestrictedAward CreateAward(AwardType awardType, DateTime awardDate)
        {
            var vestingTemplateId = ApiClient.GetVestingTemplates().Single(t => t.ScheduleName == TestData.VestingTemplateName.Cliff5Years).Id;
            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, EquityHolder.Id, Plan.Id, vestingTemplateId, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            return award;
        }

        private void ProcessDeferredRelease(string awardNumber, bool isPerformance, bool withRetirementEligibility)
        {
            if (withRetirementEligibility)
            {
                ProcessRsEventsPage.Load();
                ProcessRsEventsPage.SelectEventType(RsEventTypes.RetirementEligibilityWithDeferral);
                ProcessRsEventsPage.EnterGrantNumber(awardNumber);
                ProcessRsEventsPage.ViewRecordsOrNoRecords();
                Assume.That(!ProcessRsEventsPage.NoRecordsDisplayed && ProcessRsEventsPage.GridDisplayed, "Bug 33617:Unable to process Vest With Deferral After Retirement Eligibility");
                ProcessRsEventsPage.ProcessAllRecords();
            }
            else
            {
                if (isPerformance)
                    ProcessPerformanceEvents.Load().VestWithDeferralMultiplier(awardNumber, 100);
                else
                    ProcessRsEventsPage.Load().Process(awardNumber, RsEventTypes.VestWithDeferral);
                if (isPerformance)
                    ProcessPerformanceEvents.Load().DeferredRelease(awardNumber);
                else
                    ProcessRsEventsPage.Load().Process(awardNumber, RsEventTypes.DeferredRelease);
            }
        }

        private void Process83bEvent(AwardType awardType, string awardNumber)
        {
            if (awardType.StripPerformanceAwardType() == AwardType.PSS)
            {
                try
                {
                    ProcessRsEventsPage.Load().Process(awardNumber, RsEventTypes.Event83b);
                }
                catch (AwardNotFoundException)
                {
                    Assert.Inconclusive("Bug 25628:UX - PSS Release : With 83b Election fails to show up in the Event Details");
                }
            }
            else
            {
                ProcessRsEventsPage.Load().Process(awardNumber, RsEventTypes.Event83b);
            }
        }

        public enum DuringBlackout { Blackout, NoBlackout }
    }
}
