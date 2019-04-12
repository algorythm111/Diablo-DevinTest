using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodsActions<T> : ActionsMenu<OfferingPeriodsActions<T>> where T : LoadableComponent<T>
    {
        public OfferingPeriodsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool NewGrantDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.SaveAndExit);
        public bool DeleteSelectedEnabled => IsEnabled(ActionOptions.ExitWithoutSaving);

        public T Save()
        {
            ClickOnAction(ActionOptions.Save);
            return ((T)Activator.CreateInstance(typeof(T), driver)).Load();
        }

        [Obsolete("Must not redirect to profile?")]
        public OfferingPeriodsDetailsProfile SaveExpectingProfile()
        {
            ClickOnAction(ActionOptions.Save);

            OfferingPeriodsDetailsProfile page = null;
            new WebDriverWait(driver, TimeSpan.FromSeconds(15)).Until(d =>
            {
                page = new OfferingPeriodsDetailsProfile(driver).Load();
                return page.HasUrlId;
            });

            return page.Load();
        }

        public T SaveExpectingError()
        {
            ClickOnAction(ActionOptions.Save);
            new Alert(driver).ExpectingError().Load();
            return ((T)Activator.CreateInstance(typeof(T), driver)).Load();
        }

        public OfferingPeriodsList SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new OfferingPeriodsList(driver).Load();
        }

        public OfferingPeriodsList ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            return new OfferingPeriodsList(driver).Load();
        }
    }
}
