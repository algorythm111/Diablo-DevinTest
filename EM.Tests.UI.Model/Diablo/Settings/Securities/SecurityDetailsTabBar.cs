using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities
{
    public class SecurityDetailsTabBar : TabBar
    {
        private const string TAB_GENERAL = "General";
        private const string TAB_PRICES = "Prices";
        private const string TAB_AUTHORIZED_SHARES = "Authorized Shares";
        private const string TAB_SPLITS = "Splits";
        private const string TAB_BLACKOUT_PERIODS = "Blackout Periods";

        /// <summary>
        /// Tab bar on Securities Details page
        /// </summary>
        /// <param name="driver"></param>
        public SecurityDetailsTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool GeneralDisplayed => IsDisplayedByUiSref(TAB_GENERAL);
        public bool PricesDisplayed => IsDisplayedByUiSref(TAB_PRICES);
        public bool AuthorizedSharesDisplayed => IsDisplayedByUiSref("AuthorizedShares");
        public bool SplitsDisplayed => IsDisplayedByUiSref(TAB_SPLITS);
        public bool BlackoutPeriodsDisplayed => IsDisplayedByUiSref("BlackoutPeriods");

        /// <summary>
        /// Open 'General' tab
        /// </summary>
        /// <returns></returns>
        public SecurityDetailGeneral OpenGeneral()
        {
            ClickTabByText(TAB_GENERAL);
            return new SecurityDetailGeneral(driver).Load();
        }

        /// <summary>
        /// Open 'Prices' tab
        /// </summary>
        /// <returns></returns>
        public SecurityDetailPrices OpenPrices()
        {
            ClickTabByText(TAB_PRICES);
            return new SecurityDetailPrices(driver).Load();
        }

        /// <summary>
        /// Open 'Authorized Shares' tab
        /// </summary>
        /// <returns></returns>
        public SecurityDetailAuthorizedShares OpenAuthorizedShares()
        {
            ClickTabByText(TAB_AUTHORIZED_SHARES);
            return new SecurityDetailAuthorizedShares(driver, null, null).Load();
        }

        /// <summary>
        /// Open 'Splits' tap
        /// </summary>
        /// <returns></returns>
        public SecurityDetailSplits OpenSplits()
        {
            ClickTabByText(TAB_SPLITS);
            return new SecurityDetailSplits(driver).Load();
        }

        /// <summary>
        /// Open 'Blackout Periods' tap
        /// </summary>
        /// <returns></returns>
        public SecurityDetailBlackoutPeriods OpenBlackoutPeriods()
        {
            ClickTabByText(TAB_BLACKOUT_PERIODS);
            return new SecurityDetailBlackoutPeriods(driver).Load();
        }
    }
}
