using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;


namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.LookupTables
{
    public class LookupTablesActions : ActionsMenu<LookupTablesActions>
    {
        public LookupTablesActions(IWebDriver Driver) 
            : base(Driver)
        {
        }

        public bool NewLookupDisplayed => IsDisplayedByText(ActionOptions.NewLookup);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);

        public LookupDetails NewLookup()
        {
            ClickOnAction(ActionOptions.NewLookup);
            return new LookupDetails(driver).Load();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public LookupTablesList DeleteAndConfirm()
        {
            // ? Should Alert return?
            ClickOnAction(ActionOptions.DeleteSelected);
            new ConfirmDialog(driver).Load().Ok();
            driver.WaitForDiabloSpinner(2, 60);
            return new LookupTablesList(driver, null).Load();
        }
    }
}
