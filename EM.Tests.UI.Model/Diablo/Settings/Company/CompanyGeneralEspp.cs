using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Company
{
    public class CompanyGeneralEspp : BaseEmPage<CompanyGeneralEspp>
    {
        private const string PATH = "/em/Settings/Company/Index";
        private const string FRAGMENT = "/ESPPGeneral";

        #region Elements
#pragma warning disable 649

        // General Settings
        [FindsBy(How = How.Id)]
        private IWebElement reportParametersOnCsv;

#pragma warning restore 649
        #endregion

        private ILoadableComponent parentPage;
        public CompanyActions Actions { get; }

        public CompanyGeneralEspp(IWebDriver driver)
            : this(driver, null) { }

        public CompanyGeneralEspp(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Actions = new CompanyActions(driver);
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            FragmentEqual(FRAGMENT);
            ElementDisplayed(reportParametersOnCsv);
            EnsureSpinnerInactive();

            return true;
        }

        public string ReportParametersOnCsv => reportParametersOnCsv.Value();

        public CompanyGeneralEspp SelectReportParametersOnCsv(string value)
        {
            reportParametersOnCsv.Set(value);
            return this;
        }
    }
}
