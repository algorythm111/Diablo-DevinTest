using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
namespace EM.Tests.UI.Model.Diablo.Administration.Status
{
    public class UploadStatus : BaseEmPage<UploadStatus>
    {
        private const string PATH = "/em/Administration/Status/Index";
        private const string FRAGMENT = "/UploadStatus";

        public static class Column
        {
            public static readonly string StartTime = "START TIME";
            public static readonly string EndTime = "END TIME";
            public static readonly string FileName = "FILE NAME";
            public static readonly string Source = "SOURCE";
            public static readonly string ErrorTypes = "ERROR TYPES";
            public static readonly string RecordsReadFromFile = "RECORDS READ FROM FILE";
            public static readonly string LoadingErrors = "LOADING ERRORS";
            public static readonly string RecordsProcessed = "RECORDS PROCESSED";
            public static readonly string RecordsUploaded = "RECORDS UPLOADED";
            public static readonly string RecordsRejected = "RECORDS REJECTED";
            public static readonly string TotalErrors = "TOTAL ERRORS";
            public static readonly string Duration = "DURATION";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-form='uploadStatusForm']")]
        private IWebElement uploadStatusForm;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public UploadStatusActions Actions { get; }

        public UploadStatus(IWebDriver driver)
            : this(driver, null) { }

        public UploadStatus(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.Grid = new UiGrid(driver, gridContainer);
            this.Actions = new UploadStatusActions(driver);
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
            Grid.Load();
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(uploadStatusForm);
            this.ElementDisplayed(gridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[UploadStatus] Spinner is displayed";
                return false;
            }

            return true;
        }

        public UploadStatus DeleteUploadLog(int index)
        {
            Grid.DeselectAll();
            Grid.SelectRow(index);
            Actions.DeleteSelected();
            return this;
        }
    }
}
