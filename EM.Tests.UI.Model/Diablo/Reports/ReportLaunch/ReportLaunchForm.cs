using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    public class ReportLaunchForm : BaseEmPage<ReportLaunchForm>
    {
        private const string PATH_START = "/em/Reports/LaunchFormReport/";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.reportService.runFormReport()']")]
        private IWebElement runFormReport;

        [FindsBy(How = How.Id)]
        private IWebElement form;

        [FindsBy(How = How.Id)]
        private IWebElement exerciseFromDate;

        [FindsBy(How = How.Id)]
        private IWebElement exerciseToDate;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        private readonly string formCode;

        public ReportLaunchForm(IWebDriver driver)
            : this(driver, null, null) { }

        public ReportLaunchForm(IWebDriver driver, ILoadableComponent parentPage, string formCode)
            : base(driver)
        {
            this.formCode = formCode;
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathContains(PATH_START);
            this.ElementAttached(form);
            this.ElementAttached(exerciseFromDate);
            this.ElementAttached(exerciseToDate);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = $"[{GetType().Name}] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && formCode != null)
            {
                parentPage.Load();
                driver.Open(PATH_START + formCode);
            }
        }

        public IReadOnlyList<string> Froms => form.Values();
        public string ExerciseFromDate => exerciseFromDate.Value();
        public string ExerciseToDate => exerciseToDate.Value();

        public void ViewForm()
        {
            runFormReport.Click();
            throw new NotImplementedException();
        }
    }
}
