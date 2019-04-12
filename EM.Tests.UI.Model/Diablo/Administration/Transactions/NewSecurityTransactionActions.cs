using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Details
{
    public class NewSecurityTransactionActions : ActionsMenu<NewSecurityTransactionActions>
    {
        public NewSecurityTransactionActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool ExitWithoutSavingDisplayed => IsDisplayedByText(ActionOptions.ExitWithoutSaving);

        public Alert TrySave()
        {
            ClickOnAction(ActionOptions.Save);
            Alert.WaitSpinning(driver);
            return new Alert(driver).Load();
        }

        public Alert Save()
        {
            ClickOnAction(ActionOptions.Save);
            return new Alert(driver).ExpectingSucccess().Load();
        }

        // Bug 32114:UX - New Security Transaction Actions Save And Exit does not return to Security Transactions list
        public SecurityTransactionsList SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveANDExit);
            new Alert(driver).ExpectingSucccess().Load();
            return new SecurityTransactionsList(driver).Load();
        }

        public SecurityTransactionsList ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            return new SecurityTransactionsList(driver).Load();
        }
    }
}
