using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Users;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Portal
{
    [Priority(2)]
    [Category(TestCategory.NonTdaPortal)]
    public class Statements : BaseDiabloTest
    {
        private UserAccount userAccount;
        private PortalTest Portal;
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            userAccount = FixtureTemporaryEntities.CreatePortalUser(equityHolder);
            Portal = new PortalTest(Driver, userAccount);
        }

        [Test]
        public void PortalStatementsDateFieldsTests()
        {
            string _reportfromdate = "1/1/2015";
            string _reporttodate = "12/31/2015";

            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowDocumentsTab = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowCustomDatesForStatements = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowPortfolioStatement = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowRestrictedBasedAwardTransaction = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowExerciseStatement = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowParticipantHoldings = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

            Portal.Documents.Reload();
            Assert.True(Portal.Documents.FromStatementDisplayed());
            Portal.Documents.FromStatement = "01-February-1900";
            Assert.That(Portal.Documents.FromStatement, Is.EqualTo("01-February-1900"));
            var todatevalue = Portal.Documents.ToStatement;
            var formatedTodate = DateTime.Today.Date.ToString("dd-MMMM-yyyy");
            Assert.That(formatedTodate, Is.EqualTo(todatevalue));

            //Test "View" links are enable
            Assert.True(Portal.Documents.PortfolioStatementDisplayed);
            Assert.True(Portal.Documents.HoldingStatementDisplayed());
            Assert.True(Portal.Documents.RsAwardStatementDisplayed());
            Assert.True(Portal.Documents.ExerciseStatementDisplayed);

            //fromdate validation
            Portal.Documents.FromStatement = "gdg";
            Assert.That(Portal.Documents.StartDateMessage, Is.EqualTo("Start Date is not formatted correctly"));

            //todate validation
            Portal.Documents.ToStatement = "dd";

            //Test "view" links are disable
            Assert.That(Portal.Documents.EndDateMessage, Is.EqualTo("End Date is not formmatted correctly"));
            Assert.False(Portal.Documents.PortfolioStatementDisplayed);
            Assert.False(Portal.Documents.HoldingStatementDisplayed());
            Assert.False(Portal.Documents.RsAwardStatementDisplayed());
            Assert.False(Portal.Documents.ExerciseStatementDisplayed);

            //Positive test
            Portal.Documents.FromStatement = _reportfromdate;
            Portal.Documents.ToStatement = _reporttodate;
            Assert.True(Portal.Documents.PortfolioStatementDisplayed);
            Assert.True(Portal.Documents.HoldingStatementDisplayed());
            Assert.True(Portal.Documents.RsAwardStatementDisplayed());
            Assert.True(Portal.Documents.ExerciseStatementDisplayed);
            Assert.False(Portal.Documents.StartDateMessageDisplayed);
            Assert.False(Portal.Documents.EndDateMessageDisplayed);
        }

        [Test]
        // Bug 32639:UX - UE upon running Exercise Statement and Portfolio Statement from Portal
        public void PortalStatementsPortfolioTest()
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowDocumentsTab = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowPortfolioStatement = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

            Portal.Documents.Reload();
            using (var portfolioPage = Portal.Documents.OpenPortfolioStatementPage())
            {
                Assert.That(portfolioPage.ReportName, Is.EqualTo("Equity Compensation Portfolio Statement"));
            }
        }

        [Test]
        public void PortalStatementsParticipantHoldingTest()
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowDocumentsTab = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowParticipantHoldings = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

            Portal.Documents.Reload();
            using (var report = Portal.Documents.OpenHoldingsStatementPage())
            {
                Assert.That(Driver.Title, Is.EqualTo("Participant Holdings"));
            }
        }

        [Test]
        public void PortalStatementsRsAwardTransactionTest()
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowDocumentsTab = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowRestrictedBasedAwardTransaction = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

            var award = AwardFactory.CreateRSU(equityHolder.Id, awardDate: DateTime.Today.AddYears(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithRelease, award.Id, award.AwardNumber, award.VestingStopDate.Value.AddDays(1)).CheckSuccess();

            Portal.Documents.Reload();
            using (var restrictedStatementsPage = Portal.Documents.OpenRsStatementPage())
            {
                Assert.That(Driver.Title, Is.EqualTo("Restricted-Based Award Transaction Statement"));
            }
        }

        [Test]
        // Bug 32639:UX - UE upon running Exercise Statement and Portfolio Statement from Portal
        public void PortalStatementsExerciseStatementTest()
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowDocumentsTab = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowExerciseStatement = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

            Portal.Documents.Reload();
            using (var exerciseStatement = Portal.Documents.OpenExerciseStatementPage())
            {
                Assert.That(exerciseStatement.NoDataMessage, Is.EqualTo("This report has no data."));
            }
        }

        [Test]
        [Priority(1)]
        public void PendingAwardInPortfolioStatement_TC32380()
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.TabsSettings.ShowDocumentsTab = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowExerciseStatement = true;
            ApiClient.UpdateCompany(company).CheckSuccess();

            var award = AwardFactory.CreateRSU(equityHolder.Id, vestingTemplateId: TestData.VestingTemplateId.OneYear, awardDate: DateTime.Today.AddMonths(-2));
            //award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            Portal.Documents.Reload();
            using (var statementPage = Portal.Documents.OpenPortfolioStatementPage())
            {
                var summaryLines = statementPage.GetSummaryLines();
                Assert.That(summaryLines.Select(l => l["Grant Number"]), Has.Some.EqualTo(award.AwardNumber));
            }

            var vestingSchedulePage = new GrantDetailsVestingSchedule(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var vestingScheduleModal = vestingSchedulePage.MaintenanceActions.ModifyVestingSchedule();
            vestingScheduleModal.Segments[0].EnterVestDate(vestingScheduleModal.Segments[0].VestDateAsDateTime.AddMonths(1));
            vestingScheduleModal.Save();

            Portal.Documents.Reload();
            using (var statementPage = Portal.Documents.OpenPortfolioStatementPage())
            {
                var summaryLines = statementPage.GetSummaryLines();
                Assert.That(summaryLines.Select(l => l["Grant Number"]), Has.Some.EqualTo(award.AwardNumber));
            }

        }
    }
}
