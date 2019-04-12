using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs
{
    public class PlanDetailsActions : ActionsMenu<PlanDetailsActions>
    {
        public PlanDetailsActions(IWebDriver driver) : base(driver)
        {
        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool SaveAndExitDisplayed => IsDisplayedByText(ActionOptions.SaveAndExit);
        public bool ExitWithoutSavingDisplayed => IsDisplayedByText(ActionOptions.ExitWithoutSaving);

        public Alert Save()
        {
            ClickOnAction(ActionOptions.Save);
            return new Alert(driver).ExpectingSucccess().Load();
        }

        public Alert SaveExpectingError()
        {
            ClickOnAction(ActionOptions.Save);
            return new Alert(driver).ExpectingError().Load();
        }

        public PlanDetailsGeneral SaveOnCreate()
        {
            ClickOnAction(ActionOptions.Save);
            // new Alert(Driver).ExpectingSucccess().Load();
            return new PlanDetailsGeneral(driver).ExpectingUrlId().Load();
        }

        public PlansList SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new PlansList(driver).Load();
        }
    }
}
