using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;


namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.LookupTables
{
    public class LookupDetailsActions : ActionsMenu<LookupDetailsActions>
    {
        public LookupDetailsActions(IWebDriver Driver) 
            : base(Driver)
        {
        }

        public LookupDetails Save()
        {
            ClickOnAction(ActionOptions.Save);
            new Alert(driver).ExpectingSucccess().Load();
            return new LookupDetails(driver).Load();
        }

        public LookupTablesList SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            driver.WaitForDiabloSpinner();
            return new LookupTablesList(driver, null).Load();
        }

        public Alert SaveAndExitExpectingError()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new Alert(driver).ExpectingError().Load();
        }

        public LookupTablesList ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            return new LookupTablesList(driver, null).Load();
        }

        public ConfirmDialog DeleteLookup()
        {
            ClickOnAction(ActionOptions.DeleteLookup);
            return new ConfirmDialog(driver).Load();
        }

        public LookupDetails DeleteAndConfirm()
        {
            // ? Should Alert return?
            ClickOnAction(ActionOptions.DeleteLookup);
            new ConfirmDialog(driver).Load().Ok();
            return new LookupDetails(driver).Load();
        }
    }
}
