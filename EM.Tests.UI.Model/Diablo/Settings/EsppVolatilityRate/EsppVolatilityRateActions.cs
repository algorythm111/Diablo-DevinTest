using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;


namespace EM.Tests.UI.Model.Diablo.Settings.EsppVolatilityRate
{
    public class EsppVolatilityRateActions : ActionsMenu<EsppVolatilityRateActions>
    {
        public EsppVolatilityRateActions(IWebDriver Driver) : base(Driver)
        {
        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool SaveAndExitDisplayed => IsDisplayedByText(ActionOptions.SaveAndExit);
        public bool ExitWithoutSavingDisplayed => IsDisplayedByText(ActionOptions.ExitWithoutSaving);

        public EsppVolatilityRate Save()
        {
            ClickOnAction(ActionOptions.Save);
            return new EsppVolatilityRate(driver).Load();
        }

        public Alert SaveExpectingError()
        {
            ClickOnAction(ActionOptions.Save);
            return new Alert(driver).ExpectingError().Load();
        }

    }
}
