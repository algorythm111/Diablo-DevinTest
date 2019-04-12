using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;

using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants
{
    public class ProcessEventsActions : ActionsMenu<ProcessEventsActions>
    {
        public ProcessEventsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public ConfirmDialog ProcessSelected()
        {
            driver.ScrollToTop();
            ClickOnAction(ActionOptions.ProcessSelected);
            return new ConfirmDialog(driver, 60).Load();
        }

        public EquityTransactionsList ProcessSelectedAndConfirm()
        {
            ProcessSelected().OkAndRedirect();
            return new EquityTransactionsList(driver).Load();
        }

        public GrantsList ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            return new GrantsList(driver, null).Load();
        }
    }
}
