using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;

namespace EM.Tests.UI.Model.Diablo.Reports
{
    public class BatchDetails : BaseEmPage<BatchDetails>
    {
        const string PATH = "/em/Reports/Batch/Index";
        const string FRAGMENT = "/Admin/Details/";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveBatchReport()']")]
        IWebElement saveBatchReport;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveSelectedReportEntry()']")]
        IWebElement saveSelectedReportEntry;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.removeFromBatch()']")]
        IWebElement removeFromBatch;

        [FindsBy(How = How.Id)]
        IWebElement companyName;

        [FindsBy(How = How.Id)]
        IWebElement batchName;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'ctrl.batchReportSvc.batchReport.reports')]")]
        IList<IWebElement> reports;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addNewReports(ctrl.batchReportSvc.batchReport.reports.length+1)']")]
        IWebElement addReports;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        IWebElement gridContainer;

        [FindsBy(How = How.XPath, Using = "//*[./label[normalize-space()='GRANT TYPE:']]/multiselect")]
        IWebElement grantType;

        //checkboxes
        [FindsBy(How = How.Id)]
        private IWebElement appendJobNumberInName;
        [FindsBy(How = How.Id)]
        private IWebElement prefixClientCompanyIdInName;
        [FindsBy(How = How.Id)]
        private IWebElement includeFiscalPeriodInName;
        [FindsBy(How = How.Id)]
        private IWebElement includePlanFasParamReport;
        [FindsBy(How = How.Id)]
        private IWebElement includeDateInName;
        [FindsBy(How = How.Id)]
        private IWebElement ftpReport;

        // details
        [FindsBy(How = How.Id)]
        private IWebElement createPDF;

        [FindsBy(How = How.Id)]
        private IWebElement createCSV;

#pragma warning restore 649
        #endregion

        public UiGrid Grid { get; }

        readonly ILoadableComponent parentPage;
        readonly int id;

        public BatchDetails(IWebDriver driver)
            : this(driver, -1, null) { }

        public BatchDetails(IWebDriver driver, int id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.id = id;

            Grid = new UiGrid(driver, gridContainer);
        }


        protected override void ExecuteLoad()
        {
            if (parentPage != null && id >= 0)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT + id);
            }
            // New Batch report has no grid, thus not calling Grid.Load();
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentContains(FRAGMENT);
            this.ElementDisplayed(companyName);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[BatchDetails] spinner is displayed";
                return false;
            }

            if (id >= 0 && !id.Equals(Id))
            {
                UnableToLoadMessage = "[BatchDetails] Invalid Id";
                return false;
            }

            if (string.IsNullOrEmpty(CompanyName))
            {
                UnableToLoadMessage = "[BatchDetails] string.IsNullOrEmpty(CompanyName)";
                return false;
            }

            return true;
        }

        public CheckboxElement AppendJobInName => new CheckboxElement(appendJobNumberInName);
        public CheckboxElement PrefixClientCoIdInName => new CheckboxElement(prefixClientCompanyIdInName);
        public CheckboxElement IncludeFiscalPeriodInName => new CheckboxElement(includeFiscalPeriodInName);
        public CheckboxElement IncludePlanFasParameterInReport => new CheckboxElement(includePlanFasParamReport);
        public CheckboxElement IncludeDateInName => new CheckboxElement(includeDateInName);
        public CheckboxElement FtpTheReports => new CheckboxElement(ftpReport);

        public string CompanyName => companyName.Value();

        public string BatchName => batchName.Value();

        public BatchDetails EnterBatchName(string value)
        {
            batchName.Set(value);
            return this;
        }

        public IReadOnlyList<string> Reports => reports.Select(e => e.Value()).ToList().AsReadOnly();

        public BatchDetails Save()
        {
            saveBatchReport.ScrollIntoView(false).Click();
            var page = new BatchDetails(driver).Load();
            page.Grid.Load();
            return page;
        }

        public BatchDetails SaveSelectedReportEntry()
        {
            saveSelectedReportEntry.Click();
            return Load();
        }

        public BatchDetails RemoveFromBatch()
        {
            removeFromBatch.Click();
            new WebDriverWait(driver, TimeSpan.FromSeconds(15))
            {
                Message = "RemoveFromBatch: alert is spinning"
            }.Until(d => !new Alert(d).IsSpinning);
            Grid.Load();
            return Load();
        }

        public void SelectGrantType(AwardType grantTypes)
        {
            SelectGrantType(grantTypes.GetDescription());
        }

        public void SelectGrantType(params string[] grantTypes)
        {
            new MultiSelectPopup(grantType).Load().SelectByText(grantTypes);
        }

        public IReadOnlyList<string> SelectedGrantTypes()
        {
            return new MultiSelectPopup(grantType).Load().SelectedOptions;
        }


        public BatchDetails AddReports()
        {
            addReports.Click();
            Grid.Load();
            return Load();
        }

        public BatchDetails SelectReport(string name)
        {
            var item = reports.FirstOrDefault(e => e.Value().Equals(name));
            if (item == null) throw new InvalidOperationException("No such report: " + name);
            item.Click();
            return Load();
        }

        public CheckboxElement CreateCsv => new CheckboxElement(createCSV);
        public CheckboxElement CreatePdf => new CheckboxElement(createPDF);


        public static class Column
        {
            public static readonly string ReportName = "REPORT NAME";
            public static readonly string Category = "CATEGORY";
            public static readonly string Subcategory = "SUBCATEGORY";
        }
    }
}
