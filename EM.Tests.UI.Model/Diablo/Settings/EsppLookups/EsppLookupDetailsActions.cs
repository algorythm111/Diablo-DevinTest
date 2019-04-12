using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;


namespace EM.Tests.UI.Model.Diablo.Settings.EsppLookups
{
    public class EsppLookupDetailsActions : ActionsMenu<EsppLookupDetailsActions>
    {
        public EsppLookupDetailsActions(IWebDriver Driver)
            : base(Driver)
        {
        }

        public EsppLookupDetails Save()
        {
            ClickOnAction(ActionOptions.Save);
            Alert.WaitSpinning(driver);
            return new EsppLookupDetails(driver).Load();
        }

        public EsppLookups SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            driver.WaitForDiabloSpinner();
            return new EsppLookups(driver).Load();
        }

        public Alert SaveAndExitExpectingError()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new Alert(driver).ExpectingError().Load();
        }

        public EsppLookups ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            return new EsppLookups(driver).Load();
        }

        public ConfirmDialog DeleteLookup()
        {
            ClickOnAction(ActionOptions.DeleteLookup);
            return new ConfirmDialog(driver).Load();
        }

        public EsppLookupDetails DeleteLookupAndConfirm()
        {
            DeleteLookup().Ok();
            return new EsppLookupDetails(driver).Load();
        }
    }
}
