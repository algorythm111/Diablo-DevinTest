using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class SecurityTransactionsRepurchaseSharesActions : ActionsMenu<SecurityTransactionsRepurchaseSharesActions>
    {
        public SecurityTransactionsRepurchaseSharesActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool ProcessRepurchaseDisplayed => IsDisplayedByText(ActionOptions.ProcessRepurchase);
        public bool ExitWithoutSavingDisplayed => IsDisplayedByText(ActionOptions.ExitWithoutSaving);

        public SecurityTransactionsRepurchaseShares ProcessRepurchase()
        {
            ClickOnAction(ActionOptions.ProcessRepurchase);
            new Alert(driver).ExpectingSucccess().Load();
            return new SecurityTransactionsRepurchaseShares(driver).Load();
        }

        public void ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            throw new NotImplementedException();
        }
    }
}
