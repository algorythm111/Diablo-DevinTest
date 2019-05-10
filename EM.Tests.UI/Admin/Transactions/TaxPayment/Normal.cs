using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Users;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.Admin.Transactions.TaxPayment
{
    [Priority(2)]
    [Category(TestCategory.NonTdaPortal)]
    public class Normal : BaseDiabloTest
    {
        EquityHolder equityHolder;
        StockIncentivePlan plan;
        PortalTest portal;
        UserAccount userAccount;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = "NormalSetup_" + StaticRandom.GetString();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            userAccount = FixtureTemporaryEntities.CreatePortalUser(equityHolder);
        }

        [SetUp]
        public void SetUp()
        {
            portal = new PortalTest(Driver, userAccount);

            var company = ApiClient.GetCompany(CompanyId);
            if (!company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab)
            {
                company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
                company.ParticipantPortalConfiguration.OtherSettings.ShowRSTaxElectionWizard = true;
                ApiClient.UpdateCompany(company).CheckSuccess();
            }
        }

        [TestCase(20059, TaxPaymentMethod.CashCheck)]
        [TestCase(20061, TaxPaymentMethod.FromAccount)]
        [TestCase(20063, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(20065, TaxPaymentMethod.Loan)]
        [TestCase(20067, TaxPaymentMethod.SellToCover)]
        [TestCase(20069, TaxPaymentMethod.WithholdToCover)]
        [TestCase(20071, TaxPaymentMethod.WithholdToCover)]
        public void RsuVestingDeferralTest(int tc, TaxPaymentMethod method)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.RSU, "Vesting w/ Deferral", method, TaxPaymentMethod.SellToCover);
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddMonths(-10));
            award.AwardNumber = GetNextName();
            award.VestingTemplateId = TestData.VestingTemplateId.OneYear;
            award.ReleaseDateAfterDeferral = DateTime.Now.AddDays(-3);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethod(tc, portal, method, award.AwardNumber, 20071);
        }

        [TestCase(20003, TaxPaymentMethod.CashCheck)]
        [TestCase(20005, TaxPaymentMethod.FromAccount)]
        [TestCase(20007, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(20009, TaxPaymentMethod.Loan)]
        [TestCase(20011, TaxPaymentMethod.SellToCover)]
        [TestCase(20013, TaxPaymentMethod.WithholdToCover)]
        [TestCase(20015, TaxPaymentMethod.WithholdToCover)]
        public void RsuNormalTest(int tc, TaxPaymentMethod method)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.RSU, "Normal Vesting w/ Release", method, TaxPaymentMethod.SellToCover);
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddMonths(-10));
            award.AwardNumber = GetNextName();
            award.VestingTemplateId = TestData.VestingTemplateId.OneYear;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethod(tc, portal, method, award.AwardNumber, 20015);
        }

        // Issue 30062, 30063 -- fixed?
        [TestCase(19961, TaxPaymentMethod.CashCheck)]
        [TestCase(19963, TaxPaymentMethod.FromAccount)]
        [TestCase(19965, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(19967, TaxPaymentMethod.Loan)]
        public void Rsa83bTest(int tc, TaxPaymentMethod method)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.RSA, "RSA, PSS, RSP 83(b) Election", method, TaxPaymentMethod.Loan);
            var award = AwardFactory.CreateRSA(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddDays(-7));
            award.VestingTemplateId = TestData.VestingTemplateId.OneMonth;
            award.AwardNumber = GetNextName();
            award.Opted83bElection = true;
            award.FilingDate83b = DateTime.Now.AddDays(-7);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethodTo83bEvent(ProcessRsEventsPage, method, award.AwardNumber);
        }

        [TestCase(19933, TaxPaymentMethod.CashCheck)]
        [TestCase(19935, TaxPaymentMethod.FromAccount)]
        [TestCase(19937, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(19939, TaxPaymentMethod.Loan)]
        [TestCase(19941, TaxPaymentMethod.SellToCover)]
        [TestCase(19943, TaxPaymentMethod.WithholdToCover)]
        [TestCase(19945, TaxPaymentMethod.WithholdToCover)]
        public void PsuVestingDeferralTest(int tc, TaxPaymentMethod method)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.PSU, "Vesting w/ Deferral", method, TaxPaymentMethod.SellToCover);
            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddDays(-7));
            award.AwardNumber = GetNextName();
            award.ReleaseDateAfterDeferral = DateTime.Now.AddDays(-3);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethod(tc, portal, method, award.AwardNumber, 19945);
        }

        [TestCase(19947, TaxPaymentMethod.CashCheck)]
        [TestCase(19949, TaxPaymentMethod.FromAccount)]
        [TestCase(19951, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(19953, TaxPaymentMethod.Loan)]
        [TestCase(19955, TaxPaymentMethod.SellToCover)]
        [TestCase(19957, TaxPaymentMethod.WithholdToCover)]
        [TestCase(19959, TaxPaymentMethod.WithholdToCover)]
        public void RsaNormalTest(int TC, TaxPaymentMethod method)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.RSA, "Normal Vesting w/ Release", method, TaxPaymentMethod.SellToCover);
            var award = AwardFactory.CreateRSA(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddDays(-7));
            award.AwardNumber = GetNextName();
            award.VestingTemplateId = TestData.VestingTemplateId.OneMonth;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethod(TC, portal, method, award.AwardNumber, 19959);
        }


        [TestCase(TaxPaymentMethod.CashCheck, 19849)]
        [TestCase(TaxPaymentMethod.FromAccount, 19851)]
        [TestCase(TaxPaymentMethod.PayrollWithholding, 19853)]
        [TestCase(TaxPaymentMethod.Loan, 19855)]
        [TestCase(TaxPaymentMethod.SellToCover, 19857)]
        [TestCase(TaxPaymentMethod.WithholdToCover, 19859)]
        [TestCase(TaxPaymentMethod.WithholdToCover, 19861)]
        public void TransactionTaxPaymentCpsuNormalVesting(TaxPaymentMethod method, int TC)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.CPSU, "CPSU - Normal Vesting w/ Payout", method, TaxPaymentMethod.SellToCover);
            var award = AwardFactory.CreateCPSUB(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddDays(-7));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethod(TC, portal, method, award.AwardNumber, 19861);
        }

        [TestCase(19863, TaxPaymentMethod.CashCheck)]
        [TestCase(19865, TaxPaymentMethod.FromAccount)]
        [TestCase(19867, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(19869, TaxPaymentMethod.Loan)]
        [TestCase(19871, TaxPaymentMethod.SellToCover)]
        [TestCase(19873, TaxPaymentMethod.WithholdToCover)]
        [TestCase(19875, TaxPaymentMethod.WithholdToCover)]
        public void Crsu(int tc, TaxPaymentMethod method)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.CRSU, "CRSU - Normal Vesting w/ Payout", method, TaxPaymentMethod.SellToCover);
            var award = AwardFactory.CreateCRSU(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddDays(-7));
            award.AwardNumber = GetNextName();
            award.VestingTemplateId = TestData.VestingTemplateId.OneMonth;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethod(tc, portal, method, award.AwardNumber, 19875);
        }

        [TestCase(19877, TaxPaymentMethod.CashCheck)]
        [TestCase(19879, TaxPaymentMethod.FromAccount)]
        [TestCase(19881, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(19883, TaxPaymentMethod.Loan)]
        [TestCase(19885, TaxPaymentMethod.SellToCover)]
        [TestCase(19887, TaxPaymentMethod.WithholdToCover)]
        [TestCase(19889, TaxPaymentMethod.WithholdToCover)]
        public void Pss(int tc, TaxPaymentMethod method)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.PSS, "Normal Vesting w/ Release", method, TaxPaymentMethod.SellToCover);
            var award = AwardFactory.CreatePSSM(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddDays(-7));
            award.AwardNumber = GetNextName();
            award.VestingTemplateId = TestData.VestingTemplateId.OneMonth;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethod(tc, portal, method, award.AwardNumber, 19889);
        }

        [TestCase(19919, TaxPaymentMethod.CashCheck)]
        [TestCase(19921, TaxPaymentMethod.FromAccount)]
        [TestCase(19923, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(19925, TaxPaymentMethod.Loan)]
        [TestCase(19927, TaxPaymentMethod.SellToCover)]
        [TestCase(19929, TaxPaymentMethod.WithholdToCover)]
        [TestCase(19931, TaxPaymentMethod.WithholdToCover)]
        public void Psu(int tc, TaxPaymentMethod method)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.PSU, "Normal Vesting w/ Release", method, TaxPaymentMethod.SellToCover);
            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddDays(-7));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethod(tc, portal, method, award.AwardNumber, 19931);
        }

        [TestCase(19975, TaxPaymentMethod.CashCheck)]
        [TestCase(19977, TaxPaymentMethod.FromAccount)]
        [TestCase(19979, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(19981, TaxPaymentMethod.Loan)]
        [TestCase(19983, TaxPaymentMethod.SellToCover)]
        [TestCase(19985, TaxPaymentMethod.WithholdToCover)]
        [TestCase(19987, TaxPaymentMethod.WithholdToCover)]
        public void Rsp(int tc, TaxPaymentMethod method)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.RSP, "Normal Vesting w/ Release", method, TaxPaymentMethod.SellToCover);
            var award = AwardFactory.CreateRSP(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddDays(-7));
            award.AwardNumber = GetNextName();
            award.VestingTemplateId = TestData.VestingTemplateId.OneMonth;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethod(tc, portal, method, award.AwardNumber, 19987);
        }
    }
}
