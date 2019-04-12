using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class PnqVestingEventsActions : ActionsMenu<PnqVestingEventsActions>
    {
        public PnqVestingEventsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public PnqVestingEvents DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            return new PnqVestingEvents(driver).Load();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
