using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class LongSharesActions : ActionsMenu<LongSharesActions>
    {
        public LongSharesActions(IWebDriver driver) : base(driver)
        {
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public LongShares DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            return new LongShares(driver).Load();
        }
    }
}
