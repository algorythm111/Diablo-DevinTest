using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.EsppDispositions
{
    public class EsppDispositionsDetailActions : ActionsMenu<EsppDispositionsDetailActions>
    {
        public EsppDispositionsDetailActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool SaveAndExitDisplayed => IsDisplayedByText(ActionOptions.SaveAndExit);
        public bool ExitWithoutSavingEnabled => IsEnabled(ActionOptions.ExitWithoutSaving);

        public EsppDispositionsDetail Save()
        {
            ClickOnAction(ActionOptions.Save);
            Alert.WaitSpinning(driver);
            return new EsppDispositionsDetail(driver).Load();

            //var detail = new EsppDispositionsDetail(driver);
            //new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d => detail.Load().HasUrlId);
            //return detail;
        }

        public void SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            throw new NotImplementedException();
        }

        public void ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            throw new NotImplementedException();
        }
    }
}
