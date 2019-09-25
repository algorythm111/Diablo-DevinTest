using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class AccountingTabBar : TabBar
    {
        public AccountingTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        static class Tab
        {
            public const string AccountingSetup = "Accounting Setup";
            public const string CorporateTaxEntities = "Corporate Tax Entities";
            public const string EstimatedForfeitures = "Estimated Forfeitures";
            public const string FiscalPeriodSetup = "Fiscal Period Setup";
            public const string PerformanceSettings = "Performance Settings";
            public const string ValuationAssumptions = "Valuation Assumptions";
            public const string Modeling = "Modeling";
            public const string ForfeiturePercentage = "Forfeiture Percentage";
        }

        public bool AccountingSetupDisplayed => IsDisplayedByUiSref("AccountingSetup");
        public bool FiscalPeriodSetupDisplayed => IsDisplayedByUiSref("FiscalPeriodSetup");
        public bool CorporateTaxEntitiesDisplayed => IsDisplayedByUiSref("CorporateTaxEntities");
        public bool ExpectedForfeituresDisplayed => IsDisplayedByUiSref("ExpectedForfeitures");
        public bool ValuationAssumptionsDisplayed => IsDisplayedByUiSref("ValuationAssumptions");
        public bool EsppForfeiturePercentageDisplayed => IsDisplayedByUiSref("EsppForfeiturePercentage");
        public bool PerformanceSettingsDisplayed => IsDisplayedByUiSref("PerformanceSettings");
        public bool ModelingDisplayed => IsDisplayedByUiSref("Modeling");

        public AccountingSetup OpenAccountingSetup()
        {
            ClickTabByText(Tab.AccountingSetup);
            return new AccountingSetup(driver, null).Load();
        }

        public FiscalPeriodSetup OpenFiscalPeriodSetupTab()
        {
            ClickTabByText(Tab.FiscalPeriodSetup);
            return new FiscalPeriodSetup(driver, null).Load();
        }

        public CorporateTaxEntities OpenCorporateTaxEntitiesTab()
        {
            ClickTabByText(Tab.CorporateTaxEntities);
            return new CorporateTaxEntities(driver, null).Load();
        }

        public EstimatedForfeitures OpenEstimatedForfeituresTab()
        {
            ClickTabByText(Tab.EstimatedForfeitures);
            return new EstimatedForfeitures(driver, null).Load();
        }

        public ValuationAssumptions OpenValuationAssumptionsTab()
        {
            ClickTabByText(Tab.ValuationAssumptions);
            return new ValuationAssumptions(driver).Load();
        }

        public PerformanceSettings OpenPerformanceSettingsTab()
        {
            ClickTabByText(Tab.PerformanceSettings);
            return new PerformanceSettings(driver).Load();
        }

        public AccountingModeling OpenModeling()
        {
            ClickTabByText(Tab.Modeling);
            return new AccountingModeling(driver).Load();
        }

        public EsppValuationAssumptions OpenEsppValuationAssumptions()
        {
            ClickTabByText(Tab.ValuationAssumptions);
            return new EsppValuationAssumptions(driver).Load();
        }

        public EsppForfeiturePercentageList OpenEsppForfeiturePercentage()
        {
            ClickTabByText(Tab.ForfeiturePercentage);
            return new EsppForfeiturePercentageList(driver).Load();
        }
    }
}
