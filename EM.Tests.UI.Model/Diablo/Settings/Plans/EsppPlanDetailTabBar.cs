using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans
{
    public class EsppPlanDetailTabBar : TabBar
    {
        const string TAB_PROFILE = "Profile";
        const string TAB_ACCOUNTING = "Accounting";
        const string TAB_FMV = "FMV";
        const string TAB_ELECTION_SETTINGS = "Election Settings";
        const string TAB_RESERVE_SHARES = "Reserve Shares";

        public EsppPlanDetailTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool ProfileDisplayed => IsDisplayedByUiSref(TAB_PROFILE);
        public bool AccountingDisplayed => IsDisplayedByUiSref(TAB_ACCOUNTING);
        public bool FMVDisplayed => IsDisplayedByUiSref(TAB_FMV);
        public bool ElectionSettingsDisplayed => IsDisplayedByUiSref(TAB_ELECTION_SETTINGS);
        public bool ReserveSharesDisplayed => IsDisplayedByUiSref(TAB_RESERVE_SHARES);

        public EsppPlanDetailProfile OpenProfile()
        {
            ClickTabByText(TAB_PROFILE);
            return new EsppPlanDetailProfile(driver).Load();
        }

        public EsppPlanDetailFmv OpenFmv()
        {
            ClickTabByText(TAB_FMV);
            return new EsppPlanDetailFmv(driver).Load();
        }

        public EsppPlanDetailElectionSettings OpenElectionSettings()
        {
            ClickTabByText(TAB_ELECTION_SETTINGS);
            return new EsppPlanDetailElectionSettings(driver).Load();
        }
    }
}