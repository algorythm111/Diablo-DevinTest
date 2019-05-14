using EM.Tests.Core;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Misc
{
    [Priority(2)]
    [Category(TestCategory.Bvt)]
    [Category(TestCategory.Smoke)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class NavigationSettings : BaseDiabloTest
    {
        [SetUp]
        public void OneTimeSetUp()
        {
            SecuredPage.Load();
        }

        [Test]
        public void NavBarSettingsCompany_TC30318()
        {
            NavBar.Company();
        }

        [Test]
        public void NavBarSettingsCompanyGeneral_TC30318()
        {
            NavBar.Company();
            CompanyTabBar.OpenGeneral();
        }

        [Test]
        public void NavBarSettingsCompanyBrokers()
        {
            NavBar.Company();
            CompanyTabBar.OpenBrokers();
        }

        [Test]
        public void NavBarSettingsCompanyConfigureParticipantPortal()
        {
            NavBar.Company();
            CompanyTabBar.OpenConfigureParticipantPortal();
        }

        [Test]
        public void NavBarSettingsSecurities()
        {
            NavBar.Securities();
        }

        [Test]
        public void NavBarSettingsPlans()
        {
            NavBar.Plans();
        }

        [Test]
        public void NavBarSettingsAccounting()
        {
            NavBar.Accounting();
        }

        [Test]
        public void NavBarSettingsAccountingAccountingSetup()
        {
            NavBar.Accounting();
            AccountingTabBar.OpenAccountingSetup();
        }

        [Test]
        public void NavBarSettingsAccountingFiscalPeriodSetup()
        {
            NavBar.Accounting();
            AccountingTabBar.OpenFiscalPeriodSetupTab();
        }

        [Test]
        public void NavBarSettingsAccountingCorporateTaxEntities()
        {
            NavBar.Accounting();
            AccountingTabBar.OpenCorporateTaxEntitiesTab();
        }

        [Test]
        public void NavBarSettingsAccountingEstimatedForfeitures()
        {
            NavBar.Accounting();
            AccountingTabBar.OpenEstimatedForfeituresTab();
        }

        [Test]
        public void NavBarSettingsAccountingValuationAssumptionsTab()
        {
            NavBar.Accounting();
            AccountingTabBar.OpenValuationAssumptionsTab();
        }

        [Test]
        public void NavBarSettingsAccountingPerformanceSettingsTab()
        {
            NavBar.Accounting();
            AccountingTabBar.OpenPerformanceSettingsTab();
        }

        [Test]
        public void NavBarSettingsAccountingModeling()
        {
            NavBar.Accounting();
            AccountingTabBar.OpenModeling();
        }

        [Test]
        public void NavBarSettingsUtilities_TC30318()
        {
            NavBar.Utilities();
        }

        [Test]
        public void NavBarSettingsUtilitiesUserAccounts()
        {
            NavBar.Utilities();
            UtilitiesTabBar.OpenUserAccounts();
        }

        [Test]
        public void NavBarSettingsUtilitiesLookupTables_TC30318()
        {
            NavBar.Utilities();
            UtilitiesTabBar.OpenLookupTables();
        }

        [Test]
        public void NavBarSettingsUtilitiesTaxItems()
        {
            NavBar.Utilities();
            UtilitiesTabBar.OpenTaxItems();
        }

        [Test]
        public void NavBarSettingsUtilitiesVestingTemplates()
        {
            NavBar.Utilities();
            UtilitiesTabBar.OpenVestingTemplates();
        }

        [Test]
        public void NavBarSettingsUtilitiesPerformanceCyclesList()
        {
            NavBar.Utilities();
            UtilitiesTabBar.OpenPerformanceCyclesList();
        }

        [Test]
        public void NavBarSettingsUtilitiesImporterTemplates()
        {
            NavBar.Utilities();
            UtilitiesTabBar.OpenImporterTemplates();
        }
    }
}
