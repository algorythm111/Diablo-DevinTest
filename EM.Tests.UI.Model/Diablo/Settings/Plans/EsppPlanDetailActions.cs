using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs
{
    public class EsppPlanDetailActions<T> : ActionsMenu<EsppPlanDetailActions<T>> where T : LoadableComponent<T>
    {
        public EsppPlanDetailActions(IWebDriver Driver) : base(Driver)
        {
        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool SaveAndExitDisplayed => IsDisplayedByText(ActionOptions.SaveAndExit);
        public bool ExitWithoutSavingDisplayed => IsDisplayedByText(ActionOptions.ExitWithoutSaving);

        public EsppPlanDetailProfile Save()
        {
            ClickOnAction(ActionOptions.Save);

            EsppPlanDetailProfile page = null;
            new WebDriverWait(driver, TimeSpan.FromSeconds(15)).Until(d =>
            {
                page = new EsppPlanDetailProfile(driver).Load();
                return page.HasUrlId;
            });

            return page.Load();
        }

        public Alert SaveExpectingError()
        {
            ClickOnAction(ActionOptions.Save);
            return new Alert(driver).ExpectingError().Load();
        }

        public PlansList SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new PlansList(driver).Load();
        }
    }
}
