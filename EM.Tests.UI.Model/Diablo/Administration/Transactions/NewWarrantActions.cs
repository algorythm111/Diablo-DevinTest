using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;

using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Details
{
    public class NewWarrantActions : ActionsMenu<NewWarrantActions>
    {
        public NewWarrantActions(IWebDriver driver) 
            : base(driver)
        {
        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool ExitWithoutSavingDisplayed => IsDisplayedByText(ActionOptions.ExitWithoutSaving);

        public Warrants Save()
        {
            ClickOnAction(ActionOptions.Save);
            Warrants warrantsPage = new Warrants(driver).Load();
            new Alert(driver).ExpectingSucccess().Load();
            return warrantsPage;
        }        

        public Warrants ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            return new Warrants(driver).Load();
        }
    }
}
