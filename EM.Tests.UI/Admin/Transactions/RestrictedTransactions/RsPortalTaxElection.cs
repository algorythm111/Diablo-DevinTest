using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions.RestrictedTransactions
{
    [Category(TestCategory.NonTdaPortal)]
    public class RsPortalTaxElection : BaseDiabloTest
    {
        [TestCase(30463, TaxPaymentMethod.WithholdToCover, false, false)]
        [TestCase(30464, TaxPaymentMethod.FromAccount, false, true)]
        [TestCase(30465, TaxPaymentMethod.SellToCover, true, false)]
        [TestCase(30466, TaxPaymentMethod.PayrollWithholding, true, true)]
        [Priority(1)]
        public void RsuAcceptAndElectTaxPaymentAndRelease(int tc, TaxPaymentMethod taxPaymentMethod, bool retirementEligibility, bool withDeferral)
        {
            var awardNumber = GetNextName();
            var portalPassword = "Password11";
            AwardType awardType = AwardType.RSU;
            var awardDate = DateTime.Today.AddYears(-2).AddMonths(-6);
            var retirementEligibilityDate = awardDate.AddMonths(1);
            var releaseDateAfterDeferral = awardDate.AddMonths(3);
            var grantActionSetup = GrantActionSetup.AcceptanceRequired;
            var grantPackageCode = TestData.GrantPackageCode.Officers;

            TransactionType transactionType;
            if (retirementEligibility)
            {
                if (withDeferral)
                    transactionType = TransactionType.RSUREVestWDef;
                else
                    transactionType = TransactionType.RSUREVestWRel;
            }
            else
            {
                if (withDeferral)
                    transactionType = TransactionType.RSTaxAtDeferral;
                else
                    transactionType = TransactionType.FullRSTax;
            }

            // Ensure that tax payment elections are allowed in company settings
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
            company.ParticipantPortalConfiguration.OtherSettings.ShowRSTaxElectionWizard = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

            // Create a plan that allows tax payment elections for the appropriate transaction type
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllTaxPaymentMethods();
            var taxPaymentConfiguration = plan.FindTaxPaymentConfiguration(awardType, transactionType);
            taxPaymentConfiguration.ParticipantTaxPaymentElectionPermitted = true;
            taxPaymentConfiguration.DefaultTaxPaymentMethod = TaxPaymentMethod.CashCheck;
            taxPaymentConfiguration.DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.CashCheck;
            taxPaymentConfiguration.OpenElectionDaysBeforeTaxEvent = 999;
            taxPaymentConfiguration.CloseElectionDaysBeforeTaxEvent = 1;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an RSU award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = awardNumber;
            award.GrantActionSetup = grantActionSetup;
            award.GrantPackageCode = grantPackageCode;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            if (retirementEligibility)
            {
                award.RetirementEligibilityDate = retirementEligibilityDate;
                award.SetTerminationOverride(TerminationType.Retirement, TerminationAction.ContinueVest, TerminationExercisePeriod.Days, 1);
            }
            if (withDeferral)
                award.ReleaseDateAfterDeferral = releaseDateAfterDeferral;
            ApiClient.UpdateAward(award);

            // Process a Retirement Eligibility Date event
            if (retirementEligibility)
                ProcessRsEventsPage.Reload().CompleteEvent(RsEventTypes.RetirementEligibility, awardNumber);

            // Release the award for acceptance
            OnlineGrantCommunications.Reload().ReleaseGrantsInPackageForViewing(grantPackageCode, awardNumber);

            // Open the portal
            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();
            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();

            // Accept the award
            portal.Portfolio.Load().Accept(awardNumber, equityHolder.LastName);

            // Perform a tax payment election
            var electionPage = portal.Portfolio.Load().GetGrant(awardNumber).EditElection();
            if (taxPaymentMethod == TaxPaymentMethod.SellToCover)
                Assume.That(electionPage.TaxMethods, Does.Contain(taxPaymentMethod), "Bug 34109:Sell to Cover and Withhold to Cover are unavailable as default payment methods for \"Vest w/Release after Retirement Eligibility Date\" in plan settings");
            electionPage.SelectTaxMethod(taxPaymentMethod);
            electionPage.Submit();

            // Release shares
            if (retirementEligibility)
            {
                if (withDeferral)
                {
                    ProcessRsEventsPage.Load();
                    ProcessRsEventsPage.SelectEventType(RsEventTypes.RetirementEligibilityWithDeferral);
                    ProcessRsEventsPage.EnterGrantNumber(awardNumber);
                    ProcessRsEventsPage.ViewRecordsOrNoRecords();
                    Assume.That(!ProcessRsEventsPage.NoRecordsDisplayed && ProcessRsEventsPage.GridDisplayed, "Bug 33617:Unable to process Vest With Deferral After Retirement Eligibility");
                    ProcessRsEventsPage.ProcessAllRecords();
                }
                else
                    ProcessRsEventsPage.Load().Process(awardNumber, RsEventTypes.RetirementEligibilityWithRelease);
            }
            else
            {
                if (withDeferral)
                {
                    ProcessRsEventsPage.Load().Process(awardNumber, RsEventTypes.VestWithDeferral);
                    ProcessRsEventsPage.Load().Process(awardNumber, RsEventTypes.DeferredRelease);
                }
                else
                    ProcessRsEventsPage.Load().Process(awardNumber, RsEventTypes.VestWithRelease);
            }

            // Open one of the release transactions
            EquityTransactionsList.Load().FilterByGrantNumber(award.AwardNumber);
            EquityTransactionsList.Grid.FilterBy(EquityTransactionsList.Column.EventType, transactionType.GetDescription());
            var transactionPage = EquityTransactionsList.OpenTransactionDetails();

            // Verify ordinary income
            Assert.That(transactionPage.VestedReleasedAsDecimal * transactionPage.FmvOnEventDateAsDecimal, Is.EqualTo(transactionPage.OrdinaryIncomeAsDecimal));
        }

        [TestCase(30461, false)]
        [TestCase(30462, true)]
        [Priority(1)]
        public void RsaAcceptAndElectTaxPaymentAndRelease(int tc, bool with83b)
        {
            var awardNumber = GetNextName();
            var portalPassword = "Password11";
            AwardType awardType = AwardType.RSA;
            var awardDate = DateTime.Today.AddYears(-2).AddMonths(-6);
            var grantActionSetup = GrantActionSetup.AcceptanceRequired;
            var grantPackageCode = TestData.GrantPackageCode.Officers;
            var transactionType = with83b ? TransactionType._83bElection : TransactionType.FullRSTax;
            var eventType = with83b ? RsEventTypes.Event83b : RsEventTypes.VestWithRelease;
            var defaultTaxPaymentMethodFor83b = TaxPaymentMethod.FromAccount;
            var taxPaymentMethod = TaxPaymentMethod.Loan;

            // Ensure that tax payment elections are allowed in company settings
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
            company.ParticipantPortalConfiguration.OtherSettings.ShowRSTaxElectionWizard = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

            // Create a plan that allows tax payment elections for the appropriate transaction type
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllTaxPaymentMethods();
            var taxPaymentConfiguration = plan.FindTaxPaymentConfiguration(awardType, TransactionType.FullRSTax);
            taxPaymentConfiguration.ParticipantTaxPaymentElectionPermitted = true;
            taxPaymentConfiguration.DefaultTaxPaymentMethod = TaxPaymentMethod.CashCheck;
            taxPaymentConfiguration.DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.CashCheck;
            taxPaymentConfiguration.OpenElectionDaysBeforeTaxEvent = 999;
            taxPaymentConfiguration.CloseElectionDaysBeforeTaxEvent = 1;
            taxPaymentConfiguration = plan.FindTaxPaymentConfiguration(awardType, TransactionType._83bElection);
            taxPaymentConfiguration.ParticipantTaxPaymentElectionPermitted = true;
            taxPaymentConfiguration.DefaultTaxPaymentMethod = defaultTaxPaymentMethodFor83b;
            taxPaymentConfiguration.DefaultTaxPaymentMethodDuringBlackout = defaultTaxPaymentMethodFor83b;
            taxPaymentConfiguration.OpenElectionDaysBeforeTaxEvent = 999;
            taxPaymentConfiguration.CloseElectionDaysBeforeTaxEvent = 1;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an RSA award
            var award = AwardFactory.CreateRSA(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = awardNumber;
            award.GrantActionSetup = grantActionSetup;
            award.GrantPackageCode = grantPackageCode;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            if (with83b)
            {
                award.Opted83bElection = true;
                award.FilingDate83b = awardDate.AddDays(10);
                ApiClient.UpdateAward(award);
            }

            // Release the award for acceptance
            OnlineGrantCommunications.Load().ReleaseGrantsInPackageForViewing(grantPackageCode, awardNumber);

            // Open the portal
            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();
            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();

            // Accept the award
            portal.Portfolio.Load().Accept(awardNumber, equityHolder.LastName);

            // Perform a tax payment election
            var electionPage = portal.Portfolio.Load().GetGrant(awardNumber).EditElection();
            electionPage.SelectTaxMethod(taxPaymentMethod);
            electionPage.Submit();

            // Release shares
            ProcessRsEventsPage.Reload().Process(awardNumber, eventType);

            // Open the transaction
            EquityTransactionsList.Load().FilterByGrantNumber(award.AwardNumber);
            EquityTransactionsList.Grid.FilterBy(EquityTransactionsList.Column.EventType, transactionType.GetDescription());
            var transactionPage = EquityTransactionsList.OpenTransactionDetails();

            // Verify ordinary income and tax payment method
            Assert.That(transactionPage.OrdinaryIncomeAsDecimal, Is.EqualTo(transactionPage.VestedReleasedAsDecimal * transactionPage.FmvOnEventDateAsDecimal));
            if (with83b)
                Assume.That(transactionPage.TaxPaymentMethodAsEnum, Is.Not.EqualTo(defaultTaxPaymentMethodFor83b),
                    "Bug 33996:Unable to elect tax payment method on the portal for an RSA award with 83(b) election");
            Assert.That(transactionPage.TaxPaymentMethodAsEnum, Is.EqualTo(taxPaymentMethod));
        }

        [TestCase(false)]
        [TestCase(true)]
        [Priority(2)]
        public void RsuAllowAndForbidTaxElectionInPlanSettings_TC20710(bool allowElection)
        {
            var awardNumber = GetNextName();
            var portalPassword = "Password11";
            AwardType awardType = AwardType.RSU;
            var awardDate = DateTime.Today.AddYears(-2).AddMonths(-6);
            var transactionType = TransactionType.FullRSTax;

            // Ensure that tax payment elections are allowed in company settings
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
            company.ParticipantPortalConfiguration.OtherSettings.ShowRSTaxElectionWizard = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

            // Create a plan that allows or forbids tax payment election for Vest With Release
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllTaxPaymentMethods();
            var taxPaymentConfiguration = plan.FindTaxPaymentConfiguration(awardType, transactionType);
            taxPaymentConfiguration.ParticipantTaxPaymentElectionPermitted = allowElection;
            taxPaymentConfiguration.DefaultTaxPaymentMethod = TaxPaymentMethod.WithholdToCover;
            taxPaymentConfiguration.DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.WithholdToCover;
            taxPaymentConfiguration.OpenElectionDaysBeforeTaxEvent = 999;
            taxPaymentConfiguration.CloseElectionDaysBeforeTaxEvent = 1;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an RSU award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = awardNumber;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the portal
            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();
            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();

            // Open portfolio and see if the Edit Election button is there
            var canEditElection = portal.Portfolio.Load().GetGrant(awardNumber).EditElectionDisplayed;
            Assert.That(canEditElection, Is.EqualTo(allowElection));
        }

        [TestCase(AwardType.RSU, TaxPaymentMethod.CashCheck)]
        [TestCase(AwardType.RSU, TaxPaymentMethod.FromAccount)]
        [TestCase(AwardType.RSU, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(AwardType.RSU, TaxPaymentMethod.Loan)]
        [TestCase(AwardType.RSU, TaxPaymentMethod.SellToCover)]
        [TestCase(AwardType.RSU, TaxPaymentMethod.WithholdToCover)]
        [TestCase(AwardType.RSA, TaxPaymentMethod.CashCheck)]
        [TestCase(AwardType.RSA, TaxPaymentMethod.FromAccount)]
        [TestCase(AwardType.RSA, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(AwardType.RSA, TaxPaymentMethod.Loan)]
        [TestCase(AwardType.RSA, TaxPaymentMethod.SellToCover)]
        [TestCase(AwardType.RSA, TaxPaymentMethod.WithholdToCover)]
        [Priority(1)]
        public void TerminationAfterElection_TC30601(AwardType awardType, TaxPaymentMethod taxPaymentMethod)
        {
            var awardNumber = GetNextName();
            //var portalPassword = "Password11";
            var awardDate = DateTime.Today.AddYears(-2).AddMonths(-6);
            var grantActionSetup = GrantActionSetup.AcceptanceRequired;
            var transactionType = TransactionType.FullRSTax;

            // Ensure that tax payment elections are allowed in company settings
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
            company.ParticipantPortalConfiguration.OtherSettings.ShowRSTaxElectionWizard = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

            // Create a plan that allows tax payment elections for Vest With Release
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllTaxPaymentMethods();
            var taxPaymentConfiguration = plan.FindTaxPaymentConfiguration(awardType, transactionType);
            taxPaymentConfiguration.ParticipantTaxPaymentElectionPermitted = true;
            taxPaymentConfiguration.DefaultTaxPaymentMethod = TaxPaymentMethod.CashCheck;
            taxPaymentConfiguration.DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.CashCheck;
            taxPaymentConfiguration.OpenElectionDaysBeforeTaxEvent = 999;
            taxPaymentConfiguration.CloseElectionDaysBeforeTaxEvent = 1;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);
            //equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var lookup = LookupFactory.CreateLookup(LookupCategory.GrantPackageCode, GetNextName(), GetNextName());
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate: awardDate);
            award.AwardNumber = awardNumber;
            award.GrantActionSetup = grantActionSetup;
            award.GrantPackageCode = lookup.Value;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetTerminationOverride(TerminationType.Involuntary, TerminationAction.Accelerate, TerminationExercisePeriod.Days, 0);
            ApiClient.UpdateAward(award);

            // Release the award for acceptance
            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.ReleaseGrantsInPackageForViewing(lookup.Value, awardNumber);

            // Open the portal
            //var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            //ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();
            var portal = new PortalTest(Driver2, account);
            portal.LoginPage.Load();

            // Accept the award
            portal.Portfolio.Load().Accept(awardNumber, equityHolder.LastName);

            // Perform a tax payment election
            var electionPage = portal.Portfolio.Load().GetGrant(awardNumber).EditElection();
            electionPage.SelectTaxMethod(taxPaymentMethod);
            electionPage.Submit();

            // Terminate the participant
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantDetailsPage.Reload().Terminate(DateTime.Today, TermReason.Involuntary);

            // Release shares
            ProcessRsEventsPage.Load().Process(awardNumber, RsEventTypes.VestWithRelease);

            // Open one of the release transactions
            EquityTransactionsList.Load().FilterByGrantNumberAndTransactionType(award.AwardNumber, transactionType);
            var transactionPage = EquityTransactionsList.OpenTransactionDetails();

            // Verify tax payment method
            Assert.That(transactionPage.TaxPaymentMethodAsEnum, Is.EqualTo(taxPaymentMethod));
        }
    }
}
