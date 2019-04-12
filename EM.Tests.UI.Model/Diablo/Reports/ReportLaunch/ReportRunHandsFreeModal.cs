using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    public class ReportRunHandsFreeModal : Modal<ReportRunHandsFreeModal>
    {
        #region Elements
#pragma warning disable 649
        [FindsBy(How = How.Id)]
        private IWebElement includeCSV;

        [FindsBy(How = How.Id)]
        private IWebElement emailOnComplete;

        [FindsBy(How = How.Id)]
        private IWebElement emailAddress;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.close()']")]
        private IWebElement ctrlClose;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.run()']")]
        private IWebElement ctrlRun;
#pragma warning restore 649
        #endregion

        public ReportRunHandsFreeModal(IWebDriver driver)
            : base(driver, 15)
        {
        }

        public CheckboxElement IncludeCsv => new CheckboxElement(includeCSV);
        public CheckboxElement EmailOnComplete => new CheckboxElement(emailOnComplete);
        public string EmailAddress => emailAddress.Value();

        public ReportRunHandsFreeModal EnterEmailAddress(string value)
        {
            emailAddress.Set(value);
            return this;
        }

        public ReportLaunchPage Cancel()
        {
            ctrlClose.Click();
            WaitForClose();
            return new ReportLaunchPage(driver).Load();
        }

        public ReportLaunchPage Run()
        {
            ctrlRun.Click();
            WaitForClose();
            new Alert(driver).ExpectingSucccess().Load();
            return new ReportLaunchPage(driver).Load();
        }

        public ReportLaunchPage Run(bool includeCsv, bool emailWhenComplete, string emailAddress)
        {
            IncludeCsv.SetSelect(includeCsv);
            EmailOnComplete.SetSelect(emailWhenComplete);
            EnterEmailAddress(emailAddress);
            return Run();
        }
    }
}
