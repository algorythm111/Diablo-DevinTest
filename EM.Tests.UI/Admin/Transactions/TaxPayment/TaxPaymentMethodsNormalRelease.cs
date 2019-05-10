using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions.TaxPayment
{
    [Category(TestCategory.TakesLongTime)]
    public class TaxPaymentMethodsNormalRelease : BaseDiabloTest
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
        [TestCase(19877, AwardType.PSSM, TaxPaymentMethod.CashCheck, DuringBlackout.NoBlackout)]
        [TestCase(19878, AwardType.PSSM, TaxPaymentMethod.CashCheck, DuringBlackout.Blackout)]
        [TestCase(19879, AwardType.PSSM, TaxPaymentMethod.FromAccount, DuringBlackout.NoBlackout)]
        [TestCase(19880, AwardType.PSSM, TaxPaymentMethod.FromAccount, DuringBlackout.Blackout)]
        [TestCase(19881, AwardType.PSSM, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(19882, AwardType.PSSM, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(19883, AwardType.PSSM, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(19884, AwardType.PSSM, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        [TestCase(19885, AwardType.PSSM, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(19886, AwardType.PSSM, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(19887, AwardType.PSSM, TaxPaymentMethod.WithholdToCover, DuringBlackout.NoBlackout)]
        [TestCase(19888, AwardType.PSSM, TaxPaymentMethod.WithholdToCover, DuringBlackout.Blackout)]
        [TestCase(19919, AwardType.PSUM, TaxPaymentMethod.CashCheck, DuringBlackout.NoBlackout)]
        [TestCase(19920, AwardType.PSUM, TaxPaymentMethod.CashCheck, DuringBlackout.Blackout)]
        [TestCase(19921, AwardType.PSUM, TaxPaymentMethod.FromAccount, DuringBlackout.NoBlackout)]
        [TestCase(19922, AwardType.PSUM, TaxPaymentMethod.FromAccount, DuringBlackout.Blackout)]
        [TestCase(19923, AwardType.PSUM, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(19924, AwardType.PSUM, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(19925, AwardType.PSUM, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(19926, AwardType.PSUM, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        [TestCase(19927, AwardType.PSUM, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(19928, AwardType.PSUM, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(19929, AwardType.PSUM, TaxPaymentMethod.WithholdToCover, DuringBlackout.NoBlackout)]
        [TestCase(19930, AwardType.PSUM, TaxPaymentMethod.WithholdToCover, DuringBlackout.Blackout)]
        [TestCase(19947, AwardType.RSA, TaxPaymentMethod.CashCheck, DuringBlackout.NoBlackout)]
        [TestCase(19948, AwardType.RSA, TaxPaymentMethod.CashCheck, DuringBlackout.Blackout)]
        [TestCase(19949, AwardType.RSA, TaxPaymentMethod.FromAccount, DuringBlackout.NoBlackout)]
        [TestCase(19950, AwardType.RSA, TaxPaymentMethod.FromAccount, DuringBlackout.Blackout)]
        [TestCase(19951, AwardType.RSA, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(19952, AwardType.RSA, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(19953, AwardType.RSA, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(19954, AwardType.RSA, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        [TestCase(19955, AwardType.RSA, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(19956, AwardType.RSA, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(19957, AwardType.RSA, TaxPaymentMethod.WithholdToCover, DuringBlackout.NoBlackout)]
        [TestCase(19958, AwardType.RSA, TaxPaymentMethod.WithholdToCover, DuringBlackout.Blackout)]
        [TestCase(19975, AwardType.RSP, TaxPaymentMethod.CashCheck, DuringBlackout.NoBlackout)]
        [TestCase(19976, AwardType.RSP, TaxPaymentMethod.CashCheck, DuringBlackout.Blackout)]
        [TestCase(19977, AwardType.RSP, TaxPaymentMethod.FromAccount, DuringBlackout.NoBlackout)]
        [TestCase(19978, AwardType.RSP, TaxPaymentMethod.FromAccount, DuringBlackout.Blackout)]
        [TestCase(19979, AwardType.RSP, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(19980, AwardType.RSP, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(19981, AwardType.RSP, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(19982, AwardType.RSP, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        [TestCase(19983, AwardType.RSP, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(19984, AwardType.RSP, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(19985, AwardType.RSP, TaxPaymentMethod.WithholdToCover, DuringBlackout.NoBlackout)]
        [TestCase(19986, AwardType.RSP, TaxPaymentMethod.WithholdToCover, DuringBlackout.Blackout)]
        [TestCase(20003, AwardType.RSU, TaxPaymentMethod.CashCheck, DuringBlackout.NoBlackout)]
        [TestCase(20004, AwardType.RSU, TaxPaymentMethod.CashCheck, DuringBlackout.Blackout)]
        [TestCase(20005, AwardType.RSU, TaxPaymentMethod.FromAccount, DuringBlackout.NoBlackout)]
        [TestCase(20006, AwardType.RSU, TaxPaymentMethod.FromAccount, DuringBlackout.Blackout)]
        [TestCase(20007, AwardType.RSU, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(20008, AwardType.RSU, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(20009, AwardType.RSU, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(20010, AwardType.RSU, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        [TestCase(20011, AwardType.RSU, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(20012, AwardType.RSU, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(20013, AwardType.RSU, TaxPaymentMethod.WithholdToCover, DuringBlackout.NoBlackout)]
        [TestCase(20014, AwardType.RSU, TaxPaymentMethod.WithholdToCover, DuringBlackout.Blackout)]
        public void DefaultTaxPaymentForNormalRelease(int tc, AwardType awardType, TaxPaymentMethod defaultTaxPaymentMethod, DuringBlackout duringBlackout)
        {
            if (duringBlackout == DuringBlackout.Blackout)
                CreateBlackout();
            UpdatePlanTaxPaymentConfiguration(awardType, TransactionType.FullRSTax, defaultTaxPaymentMethod, defaultTaxPaymentMethod);

            var award = CreateAward(awardType, DateTime.Today.AddMonths(-18));

            ProcessRelease(award.AwardNumber, awardType.IsPerformance());

            var actualTaxPaymentMethod = default(TaxPaymentMethod);
            try
            {
                actualTaxPaymentMethod = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax).TaxPaymentMethodAsEnum;
            }
            catch (TransactionNotFoundException)
            {
                if (duringBlackout == DuringBlackout.Blackout && defaultTaxPaymentMethod == TaxPaymentMethod.SellToCover)
                    Assume.That(actualTaxPaymentMethod, Is.EqualTo(defaultTaxPaymentMethod), "Bug 34178:Unable to process a Vest with Release event during blackout using Sell to Cover payment method");
            }
            Assert.That(actualTaxPaymentMethod, Is.EqualTo(defaultTaxPaymentMethod));
        }

        [Priority(2)]
        [Category(TestCategory.NonTdaPortal)]
        [TestCase(19919, AwardType.PSSM, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(19920, AwardType.PSSM, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(19919, AwardType.PSSM, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(19920, AwardType.PSSM, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(19931, AwardType.PSUM, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(19932, AwardType.PSUM, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(19931, AwardType.PSUM, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(19932, AwardType.PSUM, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(19959, AwardType.RSA, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(19960, AwardType.RSA, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(19959, AwardType.RSA, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(19960, AwardType.RSA, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(19987, AwardType.RSP, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(19988, AwardType.RSP, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(19987, AwardType.RSP, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(19988, AwardType.RSP, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        [TestCase(20015, AwardType.RSU, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.NoBlackout)]
        [TestCase(20016, AwardType.RSU, TaxPaymentMethod.WithholdToCover, TaxPaymentMethod.SellToCover, DuringBlackout.Blackout)]
        [TestCase(20015, AwardType.RSU, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.NoBlackout)]
        [TestCase(20016, AwardType.RSU, TaxPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, DuringBlackout.Blackout)]
        public void ElectedTaxPaymentForNormalRelease(int tc, AwardType awardType, TaxPaymentMethod defaultTaxPaymentMethod, TaxPaymentMethod electedTaxPaymentMethod, DuringBlackout duringBlackout)
        {
            if (duringBlackout == DuringBlackout.Blackout)
                CreateBlackout();
            UpdatePlanTaxPaymentConfiguration(awardType, TransactionType.FullRSTax, defaultTaxPaymentMethod, defaultTaxPaymentMethod);

            var award = CreateAward(awardType, DateTime.Today.AddMonths(-6));

            ElectTaxPaymentFromPortal(award.AwardNumber, electedTaxPaymentMethod);

            ProcessRelease(award.AwardNumber, awardType.IsPerformance());

            var actualTaxPaymentMethod = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax).TaxPaymentMethodAsEnum;
            if (duringBlackout == DuringBlackout.Blackout && electedTaxPaymentMethod == TaxPaymentMethod.SellToCover)
                Assume.That(actualTaxPaymentMethod, Is.EqualTo(electedTaxPaymentMethod), "Bug 34178:Unable to process a Vest with Release event during blackout using Sell to Cover payment method");
            Assert.That(actualTaxPaymentMethod, Is.EqualTo(electedTaxPaymentMethod));
        }

        [Priority(2)]
        [TestCase(AwardType.PSSM, TaxPaymentMethod.PayrollWithholding, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(AwardType.PSSM, TaxPaymentMethod.PayrollWithholding, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        [TestCase(AwardType.PSUM, TaxPaymentMethod.PayrollWithholding, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(AwardType.PSUM, TaxPaymentMethod.PayrollWithholding, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        [TestCase(AwardType.RSA, TaxPaymentMethod.PayrollWithholding, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(AwardType.RSA, TaxPaymentMethod.PayrollWithholding, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        [TestCase(AwardType.RSP, TaxPaymentMethod.PayrollWithholding, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(AwardType.RSP, TaxPaymentMethod.PayrollWithholding, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        [TestCase(AwardType.RSU, TaxPaymentMethod.PayrollWithholding, TaxPaymentMethod.Loan, DuringBlackout.NoBlackout)]
        [TestCase(AwardType.RSU, TaxPaymentMethod.PayrollWithholding, TaxPaymentMethod.Loan, DuringBlackout.Blackout)]
        public void DefaultTaxPaymentMethodsForNormalReleaseWithAndWithoutBlackout_TC17999(AwardType awardType, TaxPaymentMethod defaultTaxPaymentMethod, TaxPaymentMethod defaultTaxPaymentMethodDuringBlackout, DuringBlackout duringBlackout)
        {
            if (duringBlackout == DuringBlackout.Blackout)
                CreateBlackout();
            UpdatePlanTaxPaymentConfiguration(awardType, TransactionType.FullRSTax, defaultTaxPaymentMethod, defaultTaxPaymentMethodDuringBlackout);

            var award = CreateAward(awardType, DateTime.Today.AddMonths(-18));

            ProcessRelease(award.AwardNumber, awardType.IsPerformance());

            var actualTaxPaymentMethod = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax).TaxPaymentMethodAsEnum;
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

        private void ElectTaxPaymentFromPortal(string awardNumber, TaxPaymentMethod electedTaxPaymentMethod, bool is83b = false)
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

        private void ProcessRelease(string awardNumber, bool isPerformance)
        {
            if (isPerformance)
                ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(awardNumber, 100);
            else
                ProcessRsEventsPage.Load().Process(awardNumber, RsEventTypes.VestWithRelease);
        }

        public enum DuringBlackout { Blackout, NoBlackout }
    }
}
