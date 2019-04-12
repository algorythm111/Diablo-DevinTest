using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class GrantDetailsTabBar : TabBar
    {
        private const string TAB_PROFILE = "Profile";
        private const string TAB_VESTING_SCHEDULE = "Vesting Schedule";
        private const string TAB_PERFORMANCE = "Performance";
        private const string TAB_OVERRIDES = "Overrides";
        private const string TAB_TRANSACTIONS = "Transactions";
        private const string TAB_CANCELLATIONS= "Cancellations";

        /// <summary>
        /// Tab bar on Securities Details page
        /// </summary>
        /// <param name="driver"></param>
        public GrantDetailsTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool ProfileDisplayed => IsDisplayedByUiSref(TAB_PROFILE);
        public bool VestingScheduleDisplayed => IsDisplayedByUiSref("VestingSchedules");
        public bool OverridesDisplayed => IsDisplayedByUiSref(TAB_OVERRIDES);
        public bool TransactionsDisplayed => IsDisplayedByUiSref(TAB_TRANSACTIONS);
        public bool CancellationsDisplayed => IsDisplayedByUiSref(TAB_CANCELLATIONS);


        /// <summary>
        /// Open 'Profile' <see cref="GrantDetailsProfile"/> tab
        /// </summary>
        /// <returns></returns>
        public GrantDetailsProfile OpenProfile()
        {
            ClickTabByText(TAB_PROFILE);
            return new GrantDetailsProfile(driver).Load();
        }

        /// <summary>
        /// Open 'Vesting Schedule' tab
        /// </summary>
        /// <returns></returns>
        public GrantDetailsVestingSchedule OpenVestingSchedule()
        {
            ClickTabByText(TAB_VESTING_SCHEDULE);
            return new GrantDetailsVestingSchedule(driver).Load();
        }

        public GrantDetailsPerformance OpenPerformance()
        {
            ClickTabByText(TAB_PERFORMANCE);
            return new GrantDetailsPerformance(driver).Load();
        }

        public GrantDetailsOverrides OpenOverrides()
        {
            ClickTabByText(TAB_OVERRIDES);
            return new GrantDetailsOverrides(driver).Load();
        }

        public GrantDetailsTransactions OpenTransactions()
        {
            ClickTabByText(TAB_TRANSACTIONS);
            return new GrantDetailsTransactions(driver).Load();
        }

        /// <summary>
        /// Open 'Cancellations' tab
        /// </summary>
        /// <returns></returns>
        public GrantDetailsCancellations OpenCancellations()
        {
            ClickTabByText(TAB_CANCELLATIONS);
            return new GrantDetailsCancellations(driver).Load();
        }

    }
}
