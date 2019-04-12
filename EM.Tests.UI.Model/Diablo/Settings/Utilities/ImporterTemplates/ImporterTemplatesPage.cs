using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.ImporterTemplates
{
    /// <summary>
    /// Settings > Utilities > Importer Templates
    /// </summary>
    public class ImporterTemplatesPage : BaseEmPage<ImporterTemplatesPage>
    {
        private const string PATH = "/em/Settings/Utilities/Index";
        private const string FRAGMENT = "/ImporterTemplates";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public ImporterTemplatesPage(IWebDriver driver) : this(driver, null) { }

        public ImporterTemplatesPage(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(15))
        {
            this.parentPage = parentPage;
            this.Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            FragmentEqual(FRAGMENT);
            EnsureSpinnerInactive();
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

        public string Download(int index)
        {
            return WebDriverDownloader.GetInstance(driver).InvokeDownload(() => Grid.ClickOnButtonInGrid(4, index));
        }

        public static class Column
        {
            public const string TemplateType = "TEMPLATE TYPE";
            public const string TemplateName = "TEMPLATE NAME";
            public const string FileName = "FILE NAME";
            public const string Abstract = "ABSTRACT";
            public const string Action = "ACTION";
        }
    }
}
