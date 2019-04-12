using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Model.Diablo.Reports
{
    public class BatchQueue : BaseEmPage<BatchQueue>
    {
        private const string PATH = "/em/Reports/Batch/Index";
        private const string FRAGMENT = "/Queue";

        public static class Column
        {
            public static readonly string JobNumber = "JOB NUMBER";
            public static readonly string ReportName = "REPORT NAME";
            public static readonly string DateTimeReportSubmitted = "DATE TIME REPORT SUBMITTED";
            public static readonly string Status = "STATUS";
            public static readonly string DownloadFile = "DOWNLOAD FILE";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='grid.appScope.downloadFile(row.entity.jobId, 1); $event.stopPropagation();']")]
        private IList<IWebElement> downloadButtons;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='grid.appScope.deleteFile(row.entity, 1)']")]
        private IList<IWebElement> deleteFileButtons;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public BatchQueue(IWebDriver driver)
            : this(driver, null) { }

        public BatchQueue(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[BatchQueue] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        public string DownloadFile(int i)
        {
            return WebDriverDownloader.GetInstance(driver).InvokeDownload(() => downloadButtons[i].Click());
        }

        public BatchQueue DeleteFile(int i)
        {
            deleteFileButtons[i].ScrollIntoView(false).Click();
            return new BatchQueue(driver).Load();
        }
    }
}
