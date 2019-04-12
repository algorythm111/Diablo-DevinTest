using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Settings.Company
{
    public class CompanyActions : ActionsMenu<CompanyActions>
    {
        public CompanyActions(IWebDriver driver)
            : base(driver)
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

        public T Save<T>() where T : LoadableComponent<T>
        {
            ClickOnAction(ActionOptions.Save);
            Alert.WaitSpinning(driver);
            new Alert(driver).ExpectingSucccess().Load();
            return LoadPage<T>();
        }

        public DashboardPage SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new DashboardPage(driver).Load();
        }

        public DashboardPage ExitWithoutSave()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            return new DashboardPage(driver).Load();
        }
    }
}
