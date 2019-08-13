using EM.BusinessLogic.Awards.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    public class EMTestDrive : BaseDiabloTest
    {
        public EMTestDrive()
            : base(LoginRole.EmTestDrive, true)
        {
        }

        [Test]
        [Priority(1)]
        public void NavigationBar_TC28548()
        {
            DashboardPage.Load();
            Assert.True(NavBar.DashboardDisplayed, "DashboardDisplayed");
            Assert.True(NavBar.AdministrationDisplayed, "AdministrationDisplayed");
            Assert.True(NavBar.ReportsDisplayed, "ReportsDisplayed");
            Assert.True(NavBar.SettingsDisplayed, "SettingsDisplayed");
            Assert.True(NavBar.HelpMenuDisplayed, "HelpMenuDisplayed");

            NavBar.ExpandAdministration();
            Assert.True(NavBar.ParticipantsDisplayed, "ParticipantsDisplayed");
            Assert.True(NavBar.GrantsDisplayed, "GrantsDisplayed");
            Assert.True(NavBar.TransactionsDisplayed, "TransactionsDisplayed");
            Assert.True(NavBar.StatusDisplayed, "StatusDisplayed");
            Assert.False(NavBar.CommunicationsDisplayed, "CommunicationsDisplayed");

            NavBar.ExpandReports();
            Assert.True(NavBar.RunReportsDisplayed, "RunReportsDisplayed");
            Assert.True(NavBar.BatchReportingDisplayed, "BatchReportingDisplayed");

            NavBar.ExpandSettings();
            Assert.True(NavBar.CompanyDisplayed, "CompanyDisplayed");
            Assert.True(NavBar.SecuritiesDisplayed, "SecuritiesDisplayed");
            Assert.True(NavBar.PlansDisplayed, "PlansDisplayed");
            Assert.True(NavBar.AccountingDisplayed, "AccountingDisplayed");
            Assert.True(NavBar.UtilitiesDisplayed, "UtilitiesDisplayed");

            NavBar.ExpandHelp();
            Assert.True(NavBar.HelpDisplayed, "HelpDisplayed");
            Assert.True(NavBar.SupportDisplayed, "SupportDisplayed");
        }

        /// <summary>
        /// Settings > Utilities > User Accounts is not visible	
        /// </summary>
        [Priority(1)]
        [Test]
        public void UtilitiesTabs_TC28548()
        {
            DashboardPage.Load();
            NavBar.ExpandSettings().OpenUtilitiesExpectingLookupTables();
            Assert.False(UtilitiesTabBar.UserAccountsDisplayed, "UtilitiesTabBar.UserAccountsDisplayed");
            Assert.True(UtilitiesTabBar.LookupTablesDisplayed, "UtilitiesTabBar.LookupTablesDisplayed");
            Assert.True(UtilitiesTabBar.TaxItemsDisplayed, "UtilitiesTabBar.TaxItemsDisplayed");
            Assert.True(UtilitiesTabBar.VestingTemplatesDisplayed, "UtilitiesTabBar.TaxItemsDisplayed");
            Assert.True(UtilitiesTabBar.PerformanceCyclesDisplayed, "UtilitiesTabBar.PerformanceCyclesDisplayed");
            Assert.True(UtilitiesTabBar.ImporterTemplatesDisplayed, "UtilitiesTabBar.ImporterTemplatesDisplayed");
        }

        /// <summary>
        /// Reports > Run Report >  
        /// User Login, Role and Access Summary report, Name and Address List report	
        /// None of these reports are found when searched for in Report Title.
        /// </summary>
        [Priority(1)]
        [TestCase("User Login, Role and Access Summary")]
        [TestCase("Name and Address List")]
        [TestCase("Reset Login IDs and Passwords")]
        public void ReportNotVisible_TC28548(string reportName)
        {
            ReportsList.Load().FilterByTitle(reportName);
            Assert.That(ReportsList.Grid.Count, Is.EqualTo(0));
        }

        [Test]
        [Priority(2)]
        public void CanOpenParticipantDetails_TC31876()
        {
            ParticipantsList.Load();
            ParticipantsList.FilterReset();
            ParticipantsList.FilterById(TestData.EquityHolderCode.Aveers);

            Assume.That(() => ParticipantsList.Open(0), Throws.Nothing, "Bug 32948:UX - EM Test Drive role - Unable to open the Participant Profile page");
        }

        /// <summary>
        /// Navigate to Administration  Participants step into participant	No Save, Save and Exit, Delete Selected
        /// </summary>
        [Test]
        [Priority(1)]
        public void ParticipantActionsHasNoSaveItems_TC28548()
        {
            var participantDetailsProfile = new ParticipantDetailsProfile(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage);
            Assume.That(participantDetailsProfile.Load, Throws.Nothing, "Bug 32948:UX - EM Test Drive role - Unable to open the Participant Profile page");

            participantDetailsProfile.Load();
            ParticipantDetailsActions.Load();
            Assume.That(ParticipantDetailsActions.SaveDisplayed, Is.False,
                "Bug 28570:UX - EM Test Drive role - Save and Delete Actions for Grants and Participants are displayed");
            Assume.That(ParticipantDetailsActions.SaveAndExitDisplayed, Is.False,
                "Bug 28570:UX - EM Test Drive role - Save and Delete Actions for Grants and Participants are displayed");
        }

        [Test]
        [Priority(1)]
        public void ParticipantDetailsActionsHasNoDeleteItem_TC28548()
        {
            ParticipantsList.Load();
            ParticipantsListActions.Load();
            Assume.That(ParticipantsListActions.DeleteSelectedDisplayed, Is.False,
                "Bug 28570: UX - EM Test Drive role - Save and Delete Actions for Grants and Participants are displayed");
        }

        /// <summary>
        /// Navigate to Admin Grants Step into grant	 
        /// No Save, Save and Exit, Delete Selected
        /// </summary>
        [Test]
        [Priority(1)]
        public void GrantDetailsActionsHasNoSaveItems_TC28548()
        {
            new GrantDetailsProfile(Driver, AwardType.ISO, FixtureEntityBin.Iso.Id, SecuredPage).Load();
            GrantDetailsActions.Load();
            Assume.That(GrantDetailsActions.SaveDisplayed, Is.False,
                "Bug 28570:UX - EM Test Drive role - Save and Delete Actions for Grants and Participants are displayed");
            Assume.That(GrantDetailsActions.SaveAndExitDisplayed, Is.False,
                "Bug 28570:UX - EM Test Drive role - Save and Delete Actions for Grants and Participants are displayed");
        }

        [Test]
        [Priority(1)]
        public void GrantListActionsHasNoDeleteItem_TC28548()
        {
            GrantsList.Load();
            GrantsListActions.Load();
            Assume.That(GrantsListActions.DeleteSelectedDisplayed, Is.False,
                "Bug 28570:UX - EM Test Drive role - Save and Delete Actions for Grants and Participants are displayed");
        }

        /// <summary>
        /// Settings > Accounting > Valuation Assumptions > Peer Group Profile	
        /// Attempt to change the weighting percentage for a peer group not able to change no edit button populates.
        /// </summary>
        [Test]
        [Priority(1)]
        public void WeightingPercentageForPeerGroupIsNotEditable_TC28548()
        {
            var columns = new[] {
                ValuationAssumptions.PeerGroupProfileGridColumn.Number,
                ValuationAssumptions.PeerGroupProfileGridColumn.Ticker,
                ValuationAssumptions.PeerGroupProfileGridColumn.CompanyName,
                ValuationAssumptions.PeerGroupProfileGridColumn.StockExchange,
                ValuationAssumptions.PeerGroupProfileGridColumn.WeightingPercent,
            };

            ValuationAssumptions.Load();
            ValuationAssumptions.ExpandAll();
            var grid = ValuationAssumptions.PeerGroupProfileGrid;
            var count = grid.Count;
            Assert.That(count, Is.GreaterThan(0));

            for (int i = 0; i < count; i++)
            {
                foreach (var column in columns)
                {
                    Assume.That(grid.IsEditable(column, i), Is.False,
                        "Bug 33844:UX - Valuation Assumptions tables are editable for EM Test Driver role");
                }
            }

            Assert.Multiple(() =>
            {
                for (int i = 0; i < count; i++)
                {
                    foreach (var column in columns)
                    {
                        Assert.That(grid.IsEditable(column, i), Is.False, () => $"IsEditable : Column: '{column}', Row: {i}");
                    }
                }
            });
        }

        [TestCase(ReportsEnum.OptionsGranted)]
        [Priority(1)]
        public void ReportRun_TC28323(ReportsEnum reportEnum)
        {
            var report = ReportsManager.RunStandard(reportEnum);

            Assert.Multiple(() =>
            {
                Assert.That(report.ReportCode, Is.EqualTo(reportEnum.Code()));
                Assert.That(report.ReportName, Is.EqualTo(reportEnum.Name()));
                Assert.That(report.CompanyName, Is.EqualTo(CompanyName));
                Assert.That(report.TitleParametersAsString, Is.Not.Empty);
            });
        }
    }
}