using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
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

namespace EM.Tests.UI.Portal
{
    [Category(TestCategory.TakesLongTime)]
    [Category(TestCategory.NonTdaPortal)]
    public class TaxElection : BaseDiabloTest
    {
        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
            company.ParticipantPortalConfiguration.OtherSettings.ShowRSTaxElectionWizard = true;
            ApiClient.UpdateCompany(company).CheckSuccess();
        }

        [Priority(1)]
        [TestCase(17921, AwardType.CPSUB, TaxPaymentMethod.CashCheck)]
        [TestCase(17922, AwardType.CPSUB, TaxPaymentMethod.FromAccount)]
        [TestCase(17923, AwardType.CPSUB, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(17924, AwardType.CPSUB, TaxPaymentMethod.Loan)]
        [TestCase(17921, AwardType.CPSUM, TaxPaymentMethod.CashCheck)]
        [TestCase(17922, AwardType.CPSUM, TaxPaymentMethod.FromAccount)]
        [TestCase(17923, AwardType.CPSUM, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(17924, AwardType.CPSUM, TaxPaymentMethod.Loan)]
        [TestCase(17933, AwardType.CRSU, TaxPaymentMethod.CashCheck)]
        [TestCase(17935, AwardType.CRSU, TaxPaymentMethod.FromAccount)]
        [TestCase(17936, AwardType.CRSU, TaxPaymentMethod.PayrollWithholding)]
        public void TaxPaymentMethodElectionForRelease(int tc, AwardType awardType, TaxPaymentMethod taxPaymentMethod)
        {
            var awardNumber = GetNextName();
            var portalPassword = "Password11";
            var awardDate = DateTime.Today.AddMonths(-4);

            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
            company.ParticipantPortalConfiguration.OtherSettings.ShowRSTaxElectionWizard = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllTaxPaymentMethods();
            var taxPaymentConfiguration = plan.FindTaxPaymentConfigurations(awardType).Single();
            taxPaymentConfiguration.ParticipantTaxPaymentElectionPermitted = true;
            taxPaymentConfiguration.DefaultTaxPaymentMethod = TaxPaymentMethod.CashCheck;
            taxPaymentConfiguration.DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.CashCheck;
            taxPaymentConfiguration.OpenElectionDaysBeforeTaxEvent = 365;
            taxPaymentConfiguration.CloseElectionDaysBeforeTaxEvent = 1;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var perfCycle = PerformanceCycleFactory.CreatePerformanceCycleOneYear(plan, GetNextName());
            perfCycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(perfCycle);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, perfCycle.Id, awardDate);
            award.AwardNumber = awardNumber;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();
            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();

            portal.Portfolio.Load();
            var electionPage = portal.Portfolio.GetGrant(awardNumber).EditElection();
            electionPage.SelectTaxMethod(taxPaymentMethod);
            electionPage.Submit();

            new TaxableEventManager(Driver, SecuredPage).ProcessAllTaxableEvents(equityHolder.EquityHolderCode, awardType, award.AwardNumber);

            var transactionPage = EquityTransactionsList.Load().OpenTransaction(awardNumber);
            Assert.That(transactionPage.TaxPaymentMethodAsEnum, Is.EqualTo(taxPaymentMethod));
        }

        [TestCase(30467, AwardType.PSUM, 150)]
        [TestCase(30468, AwardType.PSUM, 50)]
        [TestCase(30469, AwardType.PSUM, 100)]
        [TestCase(30470, AwardType.PSUB, 150)]
        [TestCase(30471, AwardType.PSUB, 50)]
        [TestCase(30472, AwardType.PSUB, 100)]
        [Priority(1)]
        public void AcceptAndReleasePerformanceAward(int tc, AwardType awardType, decimal performanceFactor)
        {
            var portalPassword = "Password11";
            DateTime awardDate = DateTime.Today.AddMonths(-2);
            TaxPaymentMethod taxPaymentMethod = TaxPaymentMethod.PayrollWithholding;
            var sharesGranted = 200;
            var expectedSharesReleased = (sharesGranted * performanceFactor) / 100;

            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
            company.ParticipantPortalConfiguration.OtherSettings.ShowRSTaxElectionWizard = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllTaxPaymentMethods();
            var taxPaymentConfiguration = plan.FindTaxPaymentConfiguration(awardType, TransactionType.FullRSTax);
            taxPaymentConfiguration.ParticipantTaxPaymentElectionPermitted = true;
            taxPaymentConfiguration.DefaultTaxPaymentMethod = TaxPaymentMethod.CashCheck;
            taxPaymentConfiguration.DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.CashCheck;
            taxPaymentConfiguration.OpenElectionDaysBeforeTaxEvent = 365;
            taxPaymentConfiguration.CloseElectionDaysBeforeTaxEvent = 1;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var perfCycle = PerformanceCycleFactory.CreatePerformanceCycleOneYear(plan, GetNextName());
            perfCycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(perfCycle);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();

            var award = (PerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, perfCycle.Id, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award.GrantPackageCode = TestData.GrantPackageCode.Officers;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequired;
            award.MinimumPerformanceFactor = 50;
            award.MaximumPerformanceFactor = 150;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            OnlineGrantCommunications.Reload().ReleaseGrantsInPackageForViewing(award.GrantPackageCode, award.AwardNumber);

            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();

            portal.Portfolio.Load().GetGrant(award.AwardNumber).Accept().AcceptGrant(equityHolder.LastName);
            portal.Portfolio.Load().GetGrant(award.AwardNumber).EditElection().SelectTaxMethod(taxPaymentMethod).Submit();

            if (awardType.IsBankingModel())
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, performanceFactor);
                ProcessPerformanceEvents.Load().VestWithReleaseBanking(award.AwardNumber);
            }
            else
            {
                ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, performanceFactor);
            }

            var transactionPage = EquityTransactionsList.OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesReleased));
            Assert.That(transactionPage.TaxPaymentMethodAsEnum, Is.EqualTo(taxPaymentMethod));
        }

        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSP)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.CPSUM)]
        [Priority(2)]
        public void AvailableTaxPaymentMethodsInPlanSettings_TC29353(AwardType awardType)
        {
            var taxPaymentMethods = new[] { TaxPaymentMethod.CashCheck, TaxPaymentMethod.FromAccount };
            var awardNumber = GetNextName();
            var portalPassword = "Password11";
            var awardDate = DateTime.Today.AddDays(-14);

            TransactionType transactionType;
            if (awardType == AwardType.CRSU)
                transactionType = TransactionType.CRSUPayout;
            else if (awardType.StripPerformanceAwardType() == AwardType.CPSU)
                transactionType = TransactionType.CPSUPayout;
            else
                transactionType = TransactionType.FullRSTax;

            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
            company.ParticipantPortalConfiguration.OtherSettings.ShowRSTaxElectionWizard = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            var taxPaymentConfiguration = plan.FindTaxPaymentConfiguration(awardType, transactionType);
            taxPaymentConfiguration.ParticipantTaxPaymentElectionPermitted = true;
            taxPaymentConfiguration.DefaultTaxPaymentMethod = TaxPaymentMethod.CashCheck;
            taxPaymentConfiguration.DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.CashCheck;
            taxPaymentConfiguration.OpenElectionDaysBeforeTaxEvent = 1000;
            taxPaymentConfiguration.CloseElectionDaysBeforeTaxEvent = 1;
            taxPaymentConfiguration.TaxPaymentElectionChoices = new List<TaxPaymentMethod>(taxPaymentMethods);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            award.AwardNumber = awardNumber;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();
            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();

            portal.Portfolio.Load();
            var electionPage = portal.Portfolio.GetGrant(awardNumber).EditElection();
            Assert.That(electionPage.TaxMethods, Is.EquivalentTo(taxPaymentMethods));
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.PNQ)]
        [Priority(2)]
        public void ChangingAvailableTaxPaymentMethodsForOptionGrants_TC28966(AwardType awardType)
        {
            var awardNumber = GetNextName();
            var portalPassword = "Password11";
            var awardDate = DateTime.Today.AddMonths(-3);
            var planSettingsAwardType = awardType == AwardType.PNQ ? AwardType.NQSO : awardType;

            var allPaymentMethods = new List<TaxPaymentMethod> {
                TaxPaymentMethod.CashCheck,
                TaxPaymentMethod.FromAccount,
                TaxPaymentMethod.PayrollWithholding,
                TaxPaymentMethod.Loan
            };
            if (planSettingsAwardType != AwardType.CSAR)
            {
                allPaymentMethods.Add(TaxPaymentMethod.SellToCover);
                allPaymentMethods.Add(TaxPaymentMethod.WithholdToCover);
            }
            if (planSettingsAwardType == AwardType.NQSO || planSettingsAwardType == AwardType.ISO)
            {
                allPaymentMethods.Add(TaxPaymentMethod.StockSwap);
            }

            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
            company.ParticipantPortalConfiguration.OtherSettings.EnableExerciseVisibility = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            foreach (var paymentMethod in allPaymentMethods)
                plan.AddAllowedTaxPaymentMethod(planSettingsAwardType, paymentMethod);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, awardDate: awardDate);
            award.AwardNumber = awardNumber;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (awardType == AwardType.PNQ)
            {
                ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, 100);
                ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceNqVesting, 100);
            }

            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();
            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();

            var paymentMethodElectionPage = portal.ExerciseWizard.Load().SelectGrant(awardNumber).Next().EnterSharesToExercise(100).Next();
            var paymentMethodsInDropDown = paymentMethodElectionPage.TaxesDuePaymentMethods.Except(new[] { "-- Select --", "None" });
            var expectedPaymentMethodsInDropDown = allPaymentMethods.Select(m => m.GetDescription());
            Assume.That(paymentMethodsInDropDown, Does.Contain(TaxPaymentMethod.PayrollWithholding.GetDescription()),
                "Bug 34404:Cannot select the Payroll Withholding tax payment method for an ISO/NQSO/SSAR/PNQ grant exercise from the portal");
            Assert.That(paymentMethodsInDropDown, Is.EquivalentTo(expectedPaymentMethodsInDropDown));

            plan = ApiClient.GetPlan(plan.Id);
            plan.ExercisePaymentShareElections = new List<ExercisePaymentShareElectionConfiguration>();
            plan.AddAllowedTaxPaymentMethod(planSettingsAwardType, TaxPaymentMethod.CashCheck);
            ApiClient.UpdatePlan(plan).CheckSuccess();

            portal.LoginPage.Reload();
            paymentMethodElectionPage = portal.ExerciseWizard.Load().SelectGrant(awardNumber).Next().EnterSharesToExercise(100).Next();
            paymentMethodsInDropDown = paymentMethodElectionPage.TaxesDuePaymentMethods.Except(new[] { "-- Select --", "None" });
            expectedPaymentMethodsInDropDown = new[] { TaxPaymentMethod.CashCheck.GetDescription() };
            Assert.That(paymentMethodsInDropDown, Is.EquivalentTo(expectedPaymentMethodsInDropDown));
        }

        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSP)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.CPSUB)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.PSUB)]
        [Priority(2)]
        public void TaxPaymentElectionOnlyAvailableWithinElectionPeriod_TC18000(AwardType awardType)
        {
            var portalPassword = "Password11";
            var electionPeriodOpensInDays = 150;
            var electionPeriodClosesInDays = 130;
            var awardDate1 = DateTime.Today.AddYears(-1).AddDays(160);
            var awardDate2 = DateTime.Today.AddYears(-1).AddDays(140);
            var awardDate3 = DateTime.Today.AddYears(-1).AddDays(120);

            // Ensure that tax payment elections are allowed in company settings
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
            company.ParticipantPortalConfiguration.OtherSettings.ShowRSTaxElectionWizard = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllTaxPaymentMethods();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award vesting before the election period
            var award1 = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, null, awardDate1);
            award1.AwardNumber = GetNextName();
            award1 = TestTemporaryEntities.CreateAndGetAward(award1, true);

            // Create an award vesting within the election period
            var award2 = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, null, awardDate2);
            award2.AwardNumber = GetNextName();
            award2 = TestTemporaryEntities.CreateAndGetAward(award2, true);

            // Create an award vesting after the election period
            var award3 = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, null, awardDate3);
            award3.AwardNumber = GetNextName();
            award3 = TestTemporaryEntities.CreateAndGetAward(award3, true);

            // Set the election period in plan settings
            var planTransactionsPage = new PlanDetailsTransactions(Driver, plan.Id, SecuredPage).Reload();
            var taxPaymentConfigSections = planTransactionsPage.TaxPaymentConfigs.Where(c => c.Label == awardType.StripPerformanceAwardType().GetDescription());
            foreach (var taxPaymentConfigSection in taxPaymentConfigSections)
            {
                taxPaymentConfigSection.ParticipantCanChooseTaxPayment.Select();
                taxPaymentConfigSection.EnterElectionPeriodOpensDays(electionPeriodOpensInDays);
                taxPaymentConfigSection.EnterElectionPeriodClosesDays(electionPeriodClosesInDays);
                taxPaymentConfigSection.CashCheck.Select();
                taxPaymentConfigSection.FromAccount.Select();
            }
            planTransactionsPage.Actions.Save();

            // Log in as participant and open portfolio
            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();
            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();
            portal.Portfolio.Load();

            // Only the award that vests within the election period should have a "Tax Election" button
            Assert.That(portal.Portfolio.GetGrant(award1.AwardNumber).TaxElectionOrEditElectionDisplayed, Is.False);
            Assert.That(portal.Portfolio.GetGrant(award2.AwardNumber).TaxElectionOrEditElectionDisplayed, Is.True);
            Assert.That(portal.Portfolio.GetGrant(award3.AwardNumber).TaxElectionOrEditElectionDisplayed, Is.False);

            // Complete the tax payment election
            var electionPage = portal.Portfolio.GetGrant(award2.AwardNumber).EditElection();
            electionPage.SelectTaxMethod(TaxPaymentMethod.FromAccount);
            electionPage.Submit();
        }
    }
}
