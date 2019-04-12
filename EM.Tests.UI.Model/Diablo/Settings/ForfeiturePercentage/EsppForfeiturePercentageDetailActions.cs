using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;


namespace EM.Tests.UI.Model.Diablo.Settings.ForfeiturePercentage
{
    public class EsppForfeiturePercentageDetailActions : ActionsMenu<EsppForfeiturePercentageDetailActions>
    {
        public EsppForfeiturePercentageDetailActions(IWebDriver Driver) : base(Driver)
        {
        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool SaveAndExitDisplayed => IsDisplayedByText(ActionOptions.SaveAndExit);
        public bool ExitWithoutSavingDisplayed => IsDisplayedByText(ActionOptions.ExitWithoutSaving);

        public Alert Save()
        {
            ClickOnAction(ActionOptions.Save);
            DiabloHelper.WaitForUniversalSpinner(driver);
            return new Alert(driver).ExpectingSucccess().Load();
        }

        public Alert SaveExpectingError()
        {
            ClickOnAction(ActionOptions.Save);
            return new Alert(driver).ExpectingError().Load();
        }

    }
}
