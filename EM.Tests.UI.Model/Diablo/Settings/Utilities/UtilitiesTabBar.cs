using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.ImporterTemplates;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.LookupTables;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.PerformanceCycles;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.UserAccounts;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.VestingTemplates;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities
{
    public class UtilitiesTabBar : TabBar
    {
        private const string TAB_USER_ACCOUNTS = "User Accounts";
        private const string TAB_LOOKUP_TABLES = "Lookup Tables";
        private const string TAB_TAX_ITEMS = "Tax Items";
        private const string TAB_VESTING_SCHEDULES = "Vesting Schedules";
        private const string TAB_PERFORMANCE_CYCLES = "Performance Cycles";
        private const string TAB_IMPORTER_TEMPLATES = "Importer Templates";

        public UtilitiesTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool UserAccountsDisplayed => IsDisplayedByUiSref("UserAccounts");
        public bool LookupTablesDisplayed => IsDisplayedByUiSref("LookupTables");
        public bool TaxItemsDisplayed => IsDisplayedByUiSref("TaxItems");
        public bool VestingTemplatesDisplayed => IsDisplayedByUiSref("VestingTemplates");
        public bool PerformanceCyclesDisplayed => IsDisplayedByUiSref("PerformanceCycles");
        public bool ImporterTemplatesDisplayed => IsDisplayedByUiSref("ImporterTemplates");

        public UserAccountsList OpenUserAccounts()
        {
            ClickTabByText(TAB_USER_ACCOUNTS);
            return new UserAccountsList(driver).Load();
        }
        public LookupTablesList OpenLookupTables()
        {
            ClickTabByText(TAB_LOOKUP_TABLES);
            return new LookupTablesList(driver).Load();
        }

        public TaxItemsList OpenTaxItems()
        {
            ClickTabByText(TAB_TAX_ITEMS);
            return new TaxItemsList(driver).Load();
        }

        public VestingTemplatesList OpenVestingTemplates()
        {
            ClickTabByText(TAB_VESTING_SCHEDULES);
            return new VestingTemplatesList(driver).Load();
        }

        public PerformanceCyclesList OpenPerformanceCyclesList()
        {
            ClickTabByText(TAB_PERFORMANCE_CYCLES);
            return new PerformanceCyclesList(driver).Load();
        }

        public ImporterTemplatesPage OpenImporterTemplates()
        {
            ClickTabByText(TAB_IMPORTER_TEMPLATES);
            return new ImporterTemplatesPage(driver).Load();
        }
    }
}
