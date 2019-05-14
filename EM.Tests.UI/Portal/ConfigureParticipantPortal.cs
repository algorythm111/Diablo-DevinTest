using EM.BusinessLogic.Awards;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using System;
using NUnit.Framework;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Users;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Plans;
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Taxes;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Portal
{
    [Category(TestCategory.NonTdaPortal)]
    public class ConfigureParticipantPortal : BaseDiabloTempCompanyTest
    {
        Security security;
        StockIncentivePlan plan;
        VestingTemplate vestingTemplate;
        EquityHolder equityHolder;
        UserAccount account;
        NQSO award;

        PortalTest Portal;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var companyRoleEntry = Db.Database.BS__EMS_COMPANY_ROLES.First(x => x.ROLEID == (int)LoginRole.StockOptionAdmin && x.COMPANYID == CompanyId);
            companyRoleEntry.USENEWUX = "Y"; // Use Diablo for the Stock Option Admin
            var companyExtendedEntry = Db.Database.EMS_COMPANY_EXTENDED.First(x => x.COMPANYID == CompanyId);
            companyExtendedEntry.PPTPORTALCHOICE = 2; // Use the new participant portal
            Db.Database.SaveChanges();

            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalChoice = 0; // 0 - New UI
            ApiClient.UpdateCompany(company).CheckSuccess();

            security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            vestingTemplate = VestingTemplateFactory.CreateOneMonth();
            vestingTemplate.Id = FixtureTemporaryEntities.CreateVestingTemplate(vestingTemplate);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            account = FixtureTemporaryEntities.CreatePortalUser(equityHolder);

            // crate grant
            var date = DateTime.Today;
            award = new NQSO
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = equityHolder,
                PlanId = plan.Id,
                SharesGranted = 200,
                GrantPrice = 100,
                VestingTemplateId = vestingTemplate.Id,
                OptionExpirationDate = date.AddYears(10),

                AwardNumber = StaticRandom.GetString()
            };

            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);
        }


        [SetUp]
        public void SetUp()
        {
            Portal = new PortalTest(Driver2, account);
            // Portal.Dashboard.Load();
        }

        // Portfolio

        [Test]
        public void ParticipantPortalConfigShowPortfolioTab()
        {
            CompanyConfigurePortal.Load();
            CompanyConfigurePortal.ShowDashboardTab = true;
            CompanyConfigurePortal.ShowPortfolioTab = true;
            CompanyActions.Save().Close();
            Portal.Dashboard.Reload();
            Assert.True(Portal.NavBar.PortfolioDisplayed);
        }

        [Test]
        public void ParticipantPortalConfigHidePortfolioTab()
        {
            CompanyConfigurePortal.Load();
            CompanyConfigurePortal.ShowDashboardTab = true;
            CompanyConfigurePortal.ShowPortfolioTab = false;
            CompanyActions.Save().Close();
            Portal.Dashboard.Reload();
            Assert.False(Portal.NavBar.PortfolioDisplayed);
        }

        // Transactions

        [Test]
        public void ParticipantPortalConfigShowTransactionsTab()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowDashboardTab = true;
            dashboardSettings.ShowTransactionsTab = true;
            CompanyActions.Save().Close();
            Portal.Dashboard.Reload();
            Assert.True(Portal.NavBar.TransactionsDisplayed);
        }

        [Test]
        public void ParticipantPortalConfigHideTransactionsTab()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowDashboardTab = true;
            dashboardSettings.ShowTransactionsTab = false;
            CompanyActions.Save().Close();
            Portal.Dashboard.Reload();
            Assert.False(Portal.NavBar.TransactionsDisplayed);
        }

        // SharesIssued

        [Test]
        public void ParticipantPortalConfigShowSharesIssuedTab()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowDashboardTab = true;
            dashboardSettings.ShowSharesIssuedTab = true;
            CompanyActions.Save().Close();
            Portal.Dashboard.Reload();
            Assert.True(Portal.NavBar.SharesDisplayed);
        }

        [Test]
        public void ParticipantPortalConfigHideSharesIssuedTab()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowDashboardTab = true;
            dashboardSettings.ShowSharesIssuedTab = false;
            CompanyActions.Save().Close();
            Portal.Dashboard.Reload();
            Assert.False(Portal.NavBar.SharesDisplayed);
        }

        // Statements
        // CustomDatesForStatements
        [Test]
        public void ParticipantPortalConfigShowCustomDatesForStatements()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowCustomDatesForStatements = true;
            dashboardSettings.ShowDocumentsTab = true;
            CompanyActions.Save().Close();

            Portal.Documents.Reload();
            Assert.True(Portal.Documents.ToStatementDisplayed());
        }

        [Test]
        public void ParticipantPortalConfigHideCustomDatesForStatements()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowCustomDatesForStatements = false;
            dashboardSettings.ShowDocumentsTab = true;
            CompanyActions.Save().Close();

            Portal.Documents.Reload();
            Assert.False(Portal.Documents.ToStatementDisplayed());
        }

        // PortfolioStatement

        [Test]
        public void ParticipantPortalConfigEnablePortfolioStatement()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowDocumentsTab = true;
            dashboardSettings.EnablePortfolioStatement = true;
            CompanyActions.Save().Close();

            Portal.Documents.Reload();
            Assert.True(Portal.Documents.PortfolioStatementDisplayed);
        }

        [Test]
        public void ParticipantPortalConfigDisablePortfolioStatement()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowDocumentsTab = true;
            dashboardSettings.EnablePortfolioStatement = false;
            CompanyActions.Save().Close();

            Portal.Documents.Reload();
            Assert.False(Portal.Documents.PortfolioStatementDisplayed);
        }

        // ParticipantHoldings

        [Test]
        public void ParticipantPortalConfigEnableParticipantHoldings()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowDocumentsTab = true;

            dashboardSettings.EnableParticipantHoldings = true;
            CompanyActions.Save().Close();

            Portal.Documents.Reload();
            Assert.True(Portal.Documents.HoldingStatementDisplayed());
        }

        [Test]
        public void ParticipantPortalConfigDisableParticipantHoldings()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowDocumentsTab = true;

            dashboardSettings.EnableParticipantHoldings = false;
            CompanyActions.Save().Close();

            Portal.Documents.Reload();
            Assert.False(Portal.Documents.HoldingStatementDisplayed());
        }

        // RestrictedBasedAwardTransaction

        [Test]
        public void ParticipantPortalConfigEnableRestrictedBasedAwardTransaction()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowDocumentsTab = true;

            dashboardSettings.EnableRestrictedBasedAwardTransaction = true;
            CompanyActions.Save().Close();

            Portal.Documents.Reload();
            Assert.True(Portal.Documents.RsAwardStatementDisplayed());
        }

        [Test]
        public void ParticipantPortalConfigDisableRestrictedBasedAwardTransaction()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowDocumentsTab = true;

            dashboardSettings.EnableRestrictedBasedAwardTransaction = false;
            CompanyActions.Save().Close();

            Portal.Documents.Reload();
            Assert.False(Portal.Documents.RsAwardStatementDisplayed());
        }

        // ExerciseStatement

        [Test]
        public void ParticipantPortalConfigEnableExerciseStatement()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowDocumentsTab = true;

            dashboardSettings.EnableExerciseStatement = true;
            CompanyActions.Save().Close();

            Portal.Documents.Reload();
            Assert.True(Portal.Documents.ExerciseStatementDisplayed);
        }

        [Test]
        public void ParticipantPortalConfigDisableExerciseStatement()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowDocumentsTab = true;

            dashboardSettings.EnableExerciseStatement = false;
            CompanyActions.Save().Close();

            Portal.Documents.Reload();
            Assert.False(Portal.Documents.ExerciseStatementDisplayed);
        }

        // TaxStatements

        [Test]
        public void ParticipantPortalConfigEnableTax()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowDocumentsTab = true;

            dashboardSettings.EnableTaxForm6039Form3922ESPPTransactions = true;
            dashboardSettings.EnableTaxForm6039Form3921ISOExercises = true;
            CompanyActions.Save().Close();

            Portal.Documents.Reload();
            Assert.True(Portal.Documents.TaxStatementsDisplayed());
        }

        [Test]
        public void ParticipantPortalConfigDisableTax()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowDocumentsTab = true;

            dashboardSettings.EnableTaxForm6039Form3922ESPPTransactions = false;
            dashboardSettings.EnableTaxForm6039Form3921ISOExercises = false;
            CompanyActions.Save().Close();

            Portal.Documents.Reload();
            Assert.False(Portal.Documents.TaxStatementsDisplayed());
        }

        // Dashboard
        // ChartWidget
        [Test]
        public void ParticipantPortalConfigShowChartWidget()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowChartWidget = true;
            CompanyActions.Save().Close();

            Portal.Dashboard.Reload();
            Assert.True(Portal.Dashboard.PieChartDisplayed);
        }

        [Test]
        public void ParticipantPortalConfigHideChartWidget()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowChartWidget = false;
            CompanyActions.Save().Close();

            Portal.Dashboard.Reload();
            Assert.False(Portal.Dashboard.PieChartDisplayed);
        }

        // ActionsWidget
        [Test]
        public void ParticipantPortalConfigShowActionsWidget()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowActionsWidget = true;
            CompanyActions.Save().Close();

            Portal.Dashboard.Reload();
            Assert.True(Portal.Dashboard.ActionsDisplayed);
        }

        [Test]
        public void ParticipantPortalConfigHideActionsWidget()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowActionsWidget = false;
            CompanyActions.Save().Close();

            Portal.Dashboard.Reload();
            Assert.False(Portal.Dashboard.ActionsDisplayed);
        }

        // Activity Widget
        [Test]
        public void ParticipantPortalConfigShowActivityWidget()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowActivityWidget = true;
            CompanyActions.Save().Close();

            Portal.Dashboard.Reload();
            Assert.True(Portal.Dashboard.ActivityDisplayed);
        }

        [Test]
        public void ParticipantPortalConfigHideActivityWidget()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowActivityWidget = false;
            CompanyActions.Save().Close();

            Portal.Dashboard.Reload();
            Assert.False(Portal.Dashboard.ActivityDisplayed);
        }

        // ShowNewsAndUpdatesWidget
        [Test]
        public void ParticipantPortalConfigShowNewsWidget()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowNewsAndUpdatesWidget = true;
            CompanyActions.Save().Close();

            Portal.Dashboard.Reload();
            Assert.True(Portal.Dashboard.NewsDisplayed);
        }

        [Test]
        public void ParticipantPortalConfigHideNewsWidget()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowNewsAndUpdatesWidget = false;
            CompanyActions.Save().Close();

            Portal.Dashboard.Reload();
            Assert.False(Portal.Dashboard.NewsDisplayed);
        }

        // DisplayEstimatedValueColumn
        [Test]
        public void ParticipantPortalConfigShowEstimatedValueColumn()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowChartWidget = true;
            dashboardSettings.DisplayEstimatedValueColumn = true;
            CompanyActions.Save().Close();

            Portal.Dashboard.Reload();
            Assert.True(Portal.Dashboard.EstimatedDisplayed);
        }

        [Test]
        public void ParticipantPortalConfigHideEstimatedValueColumn()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowChartWidget = true;
            dashboardSettings.DisplayEstimatedValueColumn = false;
            CompanyActions.Save().Close();

            Portal.Dashboard.Reload();
            Assert.False(Portal.Dashboard.EstimatedDisplayed);
        }

        [Test]
        [Priority(4)]
        public void ParticipantPortalConfigShowNoTabs_TC18464()
        {
            var dashboardSettings = CompanyConfigurePortal.Load();
            dashboardSettings.ShowDashboardTab = false;
            dashboardSettings.ShowPortfolioTab = false;
            dashboardSettings.ShowTransactionsTab = false;
            dashboardSettings.ShowSharesIssuedTab = false;
            dashboardSettings.ShowESPPTab = false;
            dashboardSettings.ShowDocumentsTab = false;
            CompanyActions.Save().Close();

            Portal.Dashboard.Reload();
            Assert.False(Portal.NavBar.DashboardDisplayed);
            Assert.False(Portal.NavBar.PortfolioDisplayed);
            Assert.False(Portal.NavBar.TransactionsDisplayed);
            Assert.False(Portal.NavBar.SharesDisplayed);
            Assert.False(Portal.NavBar.EsppDisplayed);
            Assert.False(Portal.NavBar.DocumentsDisplayed);
        }

        [TestCase(18001, AwardType.RSU, true, true)]
        [TestCase(18002, AwardType.RSU, true, false)]
        [TestCase(18002, AwardType.RSU, false, true)]
        [TestCase(18002, AwardType.RSU, false, false)]
        [Priority(2)]
        public void TaxPaymentMethodElectionPermitted(int tc, AwardType awardType, bool permittedInCompanySettings, bool permittedInPlanSettings)
        {
            var awardNumber = GetNextName();
            var portalPassword = "Password11";
            var awardDate = DateTime.Today.AddDays(-14);
            var expectedElectionPermitted = permittedInCompanySettings && permittedInPlanSettings;

            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowPortfolioTab = true;
            company.ParticipantPortalConfiguration.OtherSettings.ShowRSTaxElectionWizard = permittedInCompanySettings;
            ApiClient.UpdateCompany(company).CheckSuccess();

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.AddAllTaxPaymentMethods();
            var taxPaymentConfigurations = plan.FindTaxPaymentConfigurations(awardType);
            foreach (TaxPaymentConfiguration taxPaymentConfiguration in taxPaymentConfigurations.AsEnumerable())
            {
                taxPaymentConfiguration.ParticipantTaxPaymentElectionPermitted = permittedInPlanSettings;
                taxPaymentConfiguration.OpenElectionDaysBeforeTaxEvent = 365;
                taxPaymentConfiguration.CloseElectionDaysBeforeTaxEvent = 1;
            }
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestingTemplate.Id, null, awardDate);
            award.AwardNumber = awardNumber;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();
            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();
            var grantLine = portal.Portfolio.Load().GetGrant(awardNumber);
            var electionPermitted = grantLine.TaxElectionOrEditElectionDisplayed;
            Assert.That(electionPermitted, Is.EqualTo(expectedElectionPermitted));
        }
    }
}
