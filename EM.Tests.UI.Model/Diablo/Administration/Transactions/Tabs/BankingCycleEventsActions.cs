using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class BankingCycleEventsActions : ActionsMenu<BankingCycleEventsActions>
    {
        public BankingCycleEventsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public BankingCycleEvents DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            return new BankingCycleEvents(driver).Load();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
