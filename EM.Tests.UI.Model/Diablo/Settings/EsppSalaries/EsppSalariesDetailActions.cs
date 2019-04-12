using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;


namespace EM.Tests.UI.Model.Diablo.Settings
{
    public class EsppSalariesDetailActions : ActionsMenu<EsppSalariesDetailActions>
    {
        public EsppSalariesDetailActions(IWebDriver driver) : base(driver)
        {
        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool SaveAndExitDisplayed => IsDisplayedByText(ActionOptions.SaveAndExit);
        public bool ExitWithoutSavingDisplayed => IsDisplayedByText(ActionOptions.ExitWithoutSaving);

        public EsppSalariesDetail Save()
        {
            ClickOnAction(ActionOptions.Save);
            new Alert(driver).ExpectingSucccess().Load();
            return new EsppSalariesDetail(driver).Load();
        }

        public Alert SaveExpectingError()
        {
            ClickOnAction(ActionOptions.Save);
            return new Alert(driver).ExpectingError().Load();
        }

        public EsppSalaries SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new EsppSalaries(driver).Load();
        }

        public EsppSalaries ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            return new EsppSalaries(driver).Load();
        }
    }
}
