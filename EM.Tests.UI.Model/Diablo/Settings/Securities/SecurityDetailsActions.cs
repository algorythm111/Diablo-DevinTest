using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;

using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities
{
    public class SecurityDetailsActions : ActionsMenu<SecurityDetailsActions>
    {
        public SecurityDetailsActions(IWebDriver driver)
            : base(driver)
        {

        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool SaveAndExitDisplayed => IsDisplayedByText(ActionOptions.SaveAndExit);
        public bool ExitWithoutSavingDisplayed => IsDisplayedByText(ActionOptions.ExitWithoutSaving);

        public T Save<T>() where T : ILoadableComponent
        {
            ClickOnAction(ActionOptions.Save);
            DiabloHelper.WaitForUniversalSpinner(driver);
            var page = (T)Activator.CreateInstance(typeof(T), driver);
            return (T)page.Load();
        }

        public Alert Save()
        {
            ClickOnAction(ActionOptions.Save);
            Alert.WaitSpinning(driver);
            DiabloHelper.WaitForUniversalSpinner(driver);
            return new Alert(driver).ExpectingSucccess("Security not saved").Load();
        }

        public SecurityDetailGeneral SaveNew()
        {
            ClickOnAction(ActionOptions.Save);
            DiabloHelper.WaitForUniversalSpinner(driver);

            // Wait until the page reloads with a security ID in URL
            var securityDetailsPage = new SecurityDetailGeneral(driver, -1, null).Load();

            try
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(15)).Until(d => securityDetailsPage.Load().HasUrlId);
            }
            catch (WebDriverTimeoutException)
            {
                Alert.ThrowIfError(driver);
                throw;
            }

            return securityDetailsPage;
        }

        public Alert SaveExpectingError()
        {
            ClickOnAction(ActionOptions.Save);
            DiabloHelper.WaitForUniversalSpinner(driver);
            return new Alert(driver).ExpectingError().Load();
        }

        public SecuritiesList SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            DiabloHelper.WaitForUniversalSpinner(driver);

            try
            {
                return new SecuritiesList(driver).Load();
            }
            catch (InvalidOperationException)
            {
                Alert.ThrowIfError(driver);
                throw;
            }
        }

        public Alert SaveAndExitExpectingError()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            DiabloHelper.WaitForUniversalSpinner(driver);
            return new Alert(driver).ExpectingError().Load();
        }

        public SecuritiesList ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            return new SecuritiesList(driver).Load();
        }
    }
}
