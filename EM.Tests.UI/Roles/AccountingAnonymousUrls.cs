using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Roles
{
    public class AccountingAnonymousUrls : BaseDiabloTest
    {
        public AccountingAnonymousUrls()
            : base(LoginRole.AccountingAnonymous, true) { }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            SecuredPage.Load();
        }

        [TearDown]
        public void TearDown()
        {
            // navigate back to logged in page to prevent the new login sequence. Saves lots of time.
            Driver.Navigate().Back();
        }

        [Priority(2)]
        [TestCase("/em/Administration/Transactions/Index#/Transactions/SecurityTransactions")]
        [TestCase("/em/Administration/Transactions/Index#/Transactions/Warrants")]
        [TestCase("/em/Administration/Transactions/Index#/Transactions/BankingCycleEvents")]

        [TestCase("/em/Administration/Status/Index")]
        [TestCase("/em/Administration/Status/Index#/ExerciseApprovals")]
        [TestCase("/em/Administration/Status/Index#/UploadStatus")]
        [TestCase("/em/Administration/Status/Index#/Section16EventLog")]
        [TestCase("/em/Administration/Status/Index#/Orders")]

        [TestCase("/em/Administration/Communication/Index")]
        [TestCase("/em/Administration/Communication/Index#/DocumentLibrary")]
        [TestCase("/em/Administration/Communication/Index#/NotificationCenter/Dashboard")]
        [TestCase("/em/Administration/Communication/Index#/OGC")]

        // [TestCase("/em/Reports/Index")]
        // [TestCase("/em/Reports/Batch/Index")]
        // [TestCase("/em/Reports/Batch/Index#/Admin")]
        // [TestCase("/em/Reports/Batch/Index#/Admin/Details/0")] // new batch report
        // [TestCase("/em/Reports/Batch/Index#/Queue")]

        [TestCase("/em/Settings/Plan/Index")]
        [TestCase("/em/Settings/Plan/Index#/Profile")]

        // [TestCase("/em/Settings/Accounting/Index")]
        // [TestCase("/em/Settings/Accounting/Index#/AccountingSetup")]
        // [TestCase("/em/Settings/Accounting/Index#/FiscalPeriodSetup")]
        // [TestCase("/em/Settings/Accounting/Index#/CorporateTaxEntities")]
        // [TestCase("/em/Settings/Accounting/Index#/ExpectedForfeitures")]
        // [TestCase("/em/Settings/Accounting/Index#/ValuationAssumptions")]
        // [TestCase("/em/Settings/Accounting/Index#/PerformanceSettings")]
        // [TestCase("/em/Settings/Accounting/Index#/Modeling")]

        [TestCase("/em/Settings/Utilities/Index")]
        [TestCase("/em/Settings/Utilities/Index#/UserAccounts")]
        [TestCase("/em/Settings/Utilities/Index#/LookupTables")]
        [TestCase("/em/Settings/Utilities/Index#/TaxItems")]
        [TestCase("/em/Settings/Utilities/Index#/VestingSchedules")]
        [TestCase("/em/Settings/Utilities/Index#/PerformanceCycles")]
        [TestCase("/em/Settings/Utilities/Index#/ImporterTemplates")]

        // Bug 29046: UX - some pages are accessible by typing its URL Reports Only Read Write
        [TestCase("/em/Administration/Participants/Index")]
        [TestCase("/em/Administration/Participants/Detail")] // new participant
        [TestCase("/em/Administration/Participants/Detail/3737035")] //Calresien

        [TestCase("/em/Administration/Grants/Index")]
        [TestCase("/em/Administration/Grants/Detail#/Grantees")] // new grant
        [TestCase("/em/Administration/Grants/ViewProcessEvents#/RS")]
        [TestCase("/em/Administration/Grants/ViewProcessEvents#/Performance")]
        [TestCase("/em/Administration/Grants/Detail/NQSO/7372135")]

        [TestCase("/em/Administration/Transactions/Index")]
        [TestCase("/em/Administration/Transactions/Index#/Transactions")]
        [TestCase("/em/Administration/Transactions/Index#/Transactions/Dividends/Summary")]
        [TestCase("/em/Administration/Transactions/Index#/Transactions/NewTransaction")]

        [TestCase("/em/Administration/Communication/Index#/DocumentLibrary/Details/0")] // New Document
        [TestCase("/em/Administration/Communication/Index#/NotificationCenter/CustomNotifications")]

        [TestCase("/em/Settings/Securities/Index")]
        [TestCase("/em/Settings/Securities/Index#/General")]
        [TestCase("/em/Settings/Securities/Detail/67503")] // Option Shares

        [TestCase("/em/Settings/Company/Index")]
        [TestCase("/em/Settings/Company/Index#/General")]
        [TestCase("/em/Settings/Company/Index#/BrokerList")]
        [TestCase("/em/Settings/Company/Index#/ConfigureParticipantPortal")]

        [TestCase("/em/Settings/Plan/Detail/74993#/Profile")] // Option Plan

        [TestCase("/em/Settings/Utilities/Index#/LookupTables/Details/")] // New Lookup
        [TestCase("/em/Settings/Utilities/Index#/TaxItems/Details/")] // New Tax Item
        [TestCase("/em/Settings/Utilities/Index#/VestingSchedules/Details/")] // New Vesting Schedule
        [TestCase("/em/Settings/Utilities/Index#/PerformanceCycles/NewPerfcycle")] // new Performance Cycle
        public void RoleAccountingAnonymousShouldShowUnauthorized_TC(string p)
        {
            var page = new ErrorPage(Driver, p);

            Assume.That(page.Load, Throws.Nothing,
                "Bug 29046:UX - some pages are accessible by typing its URL Reports Only Read Write");

            Assume.That(page.Header, Is.EqualTo("Unauthorized"),
                "Bug 29046:UX - some pages are accessible by typing its URL Reports Only Read Write");

            Assume.That(page.Message, Does.Contain("Your current credentials do not have access to this page"),
                "Bug 29046:UX - some pages are accessible by typing its URL Reports Only Read Write");
        }
    }
}
