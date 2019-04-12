using EM.Tests.UI.Model.Components;

using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.PerformanceCycles
{
    public class PerformanceCycleDetailsActions : ActionsMenu<PerformanceCycleDetailsActions>
    {
        public PerformanceCycleDetailsActions(IWebDriver driver) 
            : base(driver)
        {
        }

        public Alert Save()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new Alert(driver).ExpectingSucccess().Load();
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
