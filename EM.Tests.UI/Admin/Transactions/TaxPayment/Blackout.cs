using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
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
    public class Blackout : BaseDiabloTest
    {
        private PortalTest portal;
        private Security security;
        private StockIncentivePlan plan;
        private EquityHolder equityHolder;
        private UserAccount userAccount;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var blackoutStart = new DateTime(1990, 1, 1);
            var blackoutEnd = new DateTime(2036, 1, 1);
            var name = "Blackout_" + StaticRandom.GetString();

            security = new Security
            {
                SecurityName = name,
                GeneralBasis = GeneralBasis.Average,
                SecurityType = SecurityType.CommonStock,
                CompanyId = CompanyId,
                ConversionSecurityId = 8798,
                OriginalPrice = 15,
                PrinicipalSum = 10m,
                InterestRate = 2.2m,
                TermMonths = 12,
                IncludeInBrokerInterface = false
            };
            //security.AddBlackoutPeriod(blackoutStart, blackoutEnd);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            var blackoutPeriod = SecurityFactory.CreateBlackoutPeriod(GetNextName(), blackoutStart, blackoutEnd);
            ApiClient.CreateBlackout(security.Id, blackoutPeriod);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = security.SecurityName;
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

        [TestCase(19850, TaxPaymentMethod.CashCheck)]
        [TestCase(19852, TaxPaymentMethod.FromAccount)]
        [TestCase(19854, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(19856, TaxPaymentMethod.Loan)]
        [TestCase(19858, TaxPaymentMethod.SellToCover)]
        [TestCase(19860, TaxPaymentMethod.WithholdToCover)]
        [TestCase(19862, TaxPaymentMethod.WithholdToCover)]
        public void CpsuNormalBlackoutTest(int tc, TaxPaymentMethod method)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.CPSU, "CPSU - Normal Vesting w/ Payout", method, TaxPaymentMethod.SellToCover);
            var award = AwardFactory.CreateCPSUB(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddDays(-7));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethod(tc, portal, method, award.AwardNumber, 19862);
        }


        [TestCase(19864, TaxPaymentMethod.CashCheck)]
        [TestCase(19866, TaxPaymentMethod.FromAccount)]
        [TestCase(19868, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(19870, TaxPaymentMethod.Loan)]
        [TestCase(19872, TaxPaymentMethod.SellToCover)]
        [TestCase(19874, TaxPaymentMethod.WithholdToCover)]
        [TestCase(19876, TaxPaymentMethod.WithholdToCover)]
        public void CrsuNormalBlackoutTest(int tc, TaxPaymentMethod method)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.CRSU, "CRSU - Normal Vesting w/ Payout", method, TaxPaymentMethod.SellToCover);
            var award = AwardFactory.CreateCRSU(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddDays(-7));
            award.AwardNumber = GetNextName();
            award.VestingTemplateId = TestData.VestingTemplateId.OneMonth;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethod(tc, portal, method, award.AwardNumber, 19876);
        }

        [TestCase(19934, TaxPaymentMethod.CashCheck)]
        [TestCase(19936, TaxPaymentMethod.FromAccount)]
        [TestCase(19938, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(19940, TaxPaymentMethod.Loan)]
        [TestCase(19942, TaxPaymentMethod.SellToCover)]
        [TestCase(19944, TaxPaymentMethod.WithholdToCover)]
        [TestCase(19946, TaxPaymentMethod.WithholdToCover)]
        public void PsuVestingDeferralBlackoutTest(int TC, TaxPaymentMethod method)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.PSU, "Vesting w/ Deferral", method, TaxPaymentMethod.SellToCover);
            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddDays(-7));
            award.AwardNumber = GetNextName();
            award.ReleaseDateAfterDeferral = DateTime.Now.AddDays(-3);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethod(TC, portal, method, award.AwardNumber, 19946);
        }

        [TestCase(19890, TaxPaymentMethod.WithholdToCover)]
        public void PssNormalBlackoutTest(int tc, TaxPaymentMethod method)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.PSS, "Normal Vesting w/ Release", method, TaxPaymentMethod.SellToCover);
            var award = AwardFactory.CreatePSSM(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddDays(-7));
            award.AwardNumber = GetNextName();
            award.VestingTemplateId = TestData.VestingTemplateId.OneMonth;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethod(tc, portal, method, award.AwardNumber, 19890);
        }

        // [ActiveBug("Issue 30062, 30063")] -- fixed?
        [TestCase(19962, TaxPaymentMethod.CashCheck)]
        [TestCase(19964, TaxPaymentMethod.FromAccount)]
        [TestCase(19966, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(19968, TaxPaymentMethod.Loan)]
        public void Rsa83bBlackoutTest(int tc, TaxPaymentMethod method)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.RSA, "RSA, PSS, RSP 83(b) Election", method, TaxPaymentMethod.Loan);
            var award = AwardFactory.CreateRSA(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddDays(-7));
            award.AwardNumber = GetNextName();
            award.VestingTemplateId = TestData.VestingTemplateId.OneMonth;
            award.Opted83bElection = true;
            award.FilingDate83b = DateTime.Now.AddDays(-7);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethodTo83bEvent(ProcessRsEventsPage, method, award.AwardNumber);
        }

        [TestCase(20060, TaxPaymentMethod.CashCheck)]
        [TestCase(20062, TaxPaymentMethod.FromAccount)]
        [TestCase(20064, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(20066, TaxPaymentMethod.Loan)]
        [TestCase(20068, TaxPaymentMethod.SellToCover)]
        [TestCase(20070, TaxPaymentMethod.WithholdToCover)]
        [TestCase(20072, TaxPaymentMethod.WithholdToCover)]
        public void RsuVestingDeferralTest(int tc, TaxPaymentMethod method)
        {
            RestrictedStatic.PlanPreparation(ApiClient, plan.Id, AwardType.RSU, "Vesting w/ Deferral", method, TaxPaymentMethod.SellToCover);
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, awardDate: DateTime.Now.AddMonths(-10));
            award.AwardNumber = GetNextName();
            award.ReleaseDateAfterDeferral = DateTime.Now.AddDays(-3);
            award.VestingTemplateId = TestData.VestingTemplateId.OneYear;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            RestrictedStatic.TestMethod(tc, portal, method, award.AwardNumber, 20072);
        }
    }
}
