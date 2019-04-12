using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;


namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.PerformanceCycles
{
    public class NewPerformanceCycleActions : ActionsMenu<NewPerformanceCycleActions>
    {
        public NewPerformanceCycleActions(IWebDriver driver) : base(driver)
        {
        }

        public PerformanceCyclesList SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new PerformanceCyclesList(driver, null).Load();
        }

        public Alert SaveAndExitExpectingError()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new Alert(driver).ExpectingError().Load();
        }

        public PerformanceCyclesList ExitWithoutSave()
        {
            ClickOnAction(ActionOptions.ExitWithoutSave);
            return new PerformanceCyclesList(driver, null).Load();
        }
    }
}
