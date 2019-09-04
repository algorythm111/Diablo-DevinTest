using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using System.ComponentModel;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs
{
    public class PlanDetailsTabBar : TabBar
    {
        public PlanDetailsTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool GeneralDisplayed => IsDisplayedByUiSref("Profile");
        public bool AccountingDisplayed => IsDisplayedByUiSref("Accounting");
        public bool FMVDisplayed => IsDisplayedByUiSref("FMV");
        public bool RoundingDisplayed => IsDisplayedByUiSref("Rounding");
        public bool DividendEquivalentsDisplayed => IsDisplayedByUiSref("DividendEquivalents");
        public bool TransactionsDisplayed => IsDisplayedByUiSref("Transactions");
        public bool TerminationDisplayed => IsDisplayedByUiSref("Termination");


        public PlanDetailsGeneral OpenGeneral()
        {
            ClickTabByText(PlanTabsEnum.General.GetDescription());
            return new PlanDetailsGeneral(driver).Load();
        }

        public PlanDetailsAccounting OpenAccounting()
        {
            ClickTabByText(PlanTabsEnum.Accounting.GetDescription());
            return new PlanDetailsAccounting(driver).Load();
        }

        public PlanDetailsFmv OpenFmv()
        {
            ClickTabByText(PlanTabsEnum.Fmw.GetDescription());
            return new PlanDetailsFmv(driver).Load();
        }

        public PlanDetailsRounding OpenRounding()
        {
            ClickTabByText(PlanTabsEnum.Rounding.GetDescription());
            return new PlanDetailsRounding(driver).Load();
        }

        public PlanDetailsDividendEquivalents OpenDividends()
        {
            ClickTabByText(PlanTabsEnum.DividendEquivalents.GetDescription());
            return new PlanDetailsDividendEquivalents(driver).Load();
        }

        public PlanDetailsTransactions OpenTransactions()
        {
            ClickTabByText(PlanTabsEnum.Transactions.GetDescription());
            return new PlanDetailsTransactions(driver, null, null).Load();
        }

        public PlanDetailsTermination OpenTermination()
        {
            ClickTabByText(PlanTabsEnum.Termination.GetDescription());
            return new PlanDetailsTermination(driver, null, null).Load();
        }

        public enum PlanTabsEnum
        {
            [Description("General")]
            General,
            [Description("Accounting")]
            Accounting,
            [Description("FMV")]
            Fmw,
            [Description("Precision/Rounding")]
            Rounding,
            [Description("Dividend Equivalents")]
            DividendEquivalents,
            [Description("Transactions")]
            Transactions,
            [Description("Termination")]
            Termination
        }
    }
}
