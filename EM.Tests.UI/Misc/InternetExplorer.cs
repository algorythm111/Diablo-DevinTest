using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Data;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc
{
    [Category(TestCategory.IE)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class InternetExplorer : BaseDiabloTest
    {
        // Bug 35740:UX - occasionally templateSessionStorage not initialized in IE11

        [ExcludeBrowser(Browser.IE, "Not supported by UiGrid component (test issue)")]
        [Test]
        [Priority(2)]
        public void GrantCreateISO_TC24283()
        {
            var awardDate = DateTime.Today;
            var planName = FixtureEntityBin.Plan.BusinessObject.PlanName;
            var vestingTemplateName = FixtureEntityBin.VestingTemplateCliff.BusinessObject.ScheduleName;
            var sharesGranted = 100;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = planName,
                VestingTemplate = vestingTemplateName,
                GrantDate = DiabloHelper.Date(awardDate),
                SharesGranted = sharesGranted.ToString(),
            };

            grantManager.CreateIso();
            var profile = grantManager.ActivateAndOpen();

            Assert.That(profile.Plan, Is.EqualTo(planName));
            Assert.That(profile.ParticipantId, Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(profile.GrantDateAsDateTime, Is.EqualTo(awardDate));
            Assert.That(profile.VestingTemplate, Is.EqualTo(vestingTemplateName));
            Assert.That(profile.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted));
        }

        // Bug 33742:UX - reports not opening in Microsoft Edg
        [Priority(2)]
        [TestCase(ReportsEnum.AccountingEntriesRSbyDepartment)]
        [TestCase(ReportsEnum.RestrictedAwardStatus)]
        [TestCase(ReportsEnum.VestingSchedule)]
        [TestCase(ReportsEnum.ParticipantHoldingsAll)]
        //TODO add TestCase report: Participant Holdings (User Defined)
        [TestCase(ReportsEnum.GrantsbyTransactionDate)]
        [TestCase(ReportsEnum.PlanReconciliationDetail)]
        [TestCase(ReportsEnum.CommonEquivalentsDetailAllOthers)]
        [TestCase(ReportsEnum.RestrictedStockFairValuebyAwardType)]
        [TestCase(ReportsEnum.DisclosureOptionSummary)]
        [TestCase(ReportsEnum.DisclosureRSAwardSummary)]
        //TODO add TestCase report: User Defined > Participant Award Statement (Cullen/Frost Bankers)
        [TestCase(ReportsEnum.ExerciseConfirmationStatement)]
        [TestCase(ReportsEnum.StockOptionDailyTransactionRecap)]
        [TestCase(ReportsEnum.OptionsOutstanding)]
        public void ReportRunStandard_TC28074(ReportsEnum report)
        {
            ReportsLauncher launch;
            try
            {
                launch = ReportsManager.RunStandard(report);
            }
            catch (UnexpectedErrorException)
            {
                if (report == ReportsEnum.DisclosureOptionSummary)
                    Assert.Inconclusive("Bug 36684: Disclosure - Option Summary report fails with Unexpected Error when there is a grant with fractional shares");
                throw;
            }

            Assert.That(launch.CompanyName, Is.EqualTo(CompanyName));
            Assert.That(launch.ReportCode, Is.EqualTo(report.Code()));
            Assert.That(launch.ReportName, Is.EqualTo(report.Name()));
        }

        [Test]
        [Priority(1)]
        public void PrintSummaryInPeerGroupVolatilityShouldProduceReport_TC28591()
        {
            // Reset Peer Group Profile
            var peerGroupProfileList = ApiClient.GetPeerGroupProfile();
            foreach (var peerGroupProfile in peerGroupProfileList)
                ApiClient.DeletePeerGroupProfileTicker(peerGroupProfile.PeerGroupCalcTicker.PeerGroupTickerId).CheckSuccess();

            ApiClient.AddProfileTicker("find", "NOK").CheckSuccess();
            var peerGroupProfileId = ApiClient.GetPeerGroupProfile().Single().Id;
            ApiClient.UpdatePeerGroupProfile(peerGroupProfileId, 100).CheckSuccess();

            // Create Peer Group Volatility
            var volatility = AccountingFactory.CreatePeerGroupVolatility(CompanyId);
            volatility = TestTemporaryEntities.CreateAndGetPeerGroupVolatility(volatility);

            // Run test
            ValuationAssumptions.Load();
            ValuationAssumptions.ExpandAll();
            var modal = ValuationAssumptions.OpenPeerGroupVolatilityRateCalculation(0);
            var report = modal.PrintSummary();

            Assert.Multiple(() =>
            {
                Assert.That(report.NoElementsDisplayed, Is.False);
                Assert.That(report.ReportCode, Is.EqualTo("PeerGrp_Vol_Calc"));
                Assert.That(report.ReportName, Is.EqualTo("Peer Group Volatility Calculation"));
                Assert.That(report.CompanyName, Is.EqualTo(CompanyName));
            });
        }

        [Test]
        [Priority(2)]
        public void ParticipantListLoads_TC30315()
        {
            ParticipantsList.Load();
        }

        [Test]
        [Priority(2)]
        public void GrantListLoads_TC30315()
        {
            GrantsList.Load();
        }

        [Test]
        [Priority(2)]
        public void TransactionListLoads_TC30315()
        {
            EquityTransactionsList.Load();
        }
    }
}
