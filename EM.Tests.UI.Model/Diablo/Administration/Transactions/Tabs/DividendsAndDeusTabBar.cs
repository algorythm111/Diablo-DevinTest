using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class DividendsAndDeusTabBar : TabBar
    {
        /// <summary>
        /// Tab bar on Securities Details page
        /// </summary>
        /// <param name="driver"></param>
        public DividendsAndDeusTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool SummaryDisplayed => IsDisplayedByUiSref("Transactions.Dividends.Summary");
        public bool DetailDisplayed => IsDisplayedByUiSref("Transactions.Dividends.Detail");

        public DividendsAndDeusSummary OpenDevidendsSummary()
        {
            ClickTabByText("Summary");
            return new DividendsAndDeusSummary(driver).Load();
        }

        public DividendsAndDeusDetail OpenDevidendsDetail()
        {
            ClickTabByText("Detail");
            return new DividendsAndDeusDetail(driver).Load();
        }
    }
}
