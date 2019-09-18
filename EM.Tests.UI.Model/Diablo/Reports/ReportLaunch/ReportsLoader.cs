using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    /// <summary>
    /// Interactive Report
    /// </summary>
    public class ReportsLoader : BaseEmPage<ReportsLoader>
    {
        private const string PATH = "/em/Reports/LoaderV1";

        #region Elements
#pragma warning disable 649

        // interactive box
        // titles
        [FindsBy(How = How.CssSelector, Using = ".js3_style_3")]
        private IWebElement companyName;

        [FindsBy(How = How.CssSelector, Using = "#interactive-modal [opt='MainMenu'][name='ToolbarBtn']")]
        private IWebElement menu;

        [FindsBy(How = How.Id)]
        private IWebElement toolbar_menuDiv;


        [FindsBy(How = How.TagName)]
        private IList<IWebElement> th;

        private IList<IWebElement> visibleHeaders => th.Where(e => e.IsDisplayed()).ToList();

        [FindsBy(How = How.Id)]
        private IWebElement overlay_more_menu_id;

        // Save As New Form
        [FindsBy(How = How.Id)]
        private IWebElement reportUserCode;

        [FindsBy(How = How.Id)]
        private IWebElement reportTitle;

        [FindsBy(How = How.Id)]
        private IWebElement reportCategory;

        [FindsBy(How = How.Id)]
        private IWebElement reportSubcategory;

        [FindsBy(How = How.Id)]
        private IWebElement btnSaveAs;

        [FindsBy(How = How.Id)]
        private IWebElement btnSaveAsNew;

#pragma warning restore 649
        #endregion

        public ReportsLoader(IWebDriver driver, string parentWindowHandle)
            : base(driver, TimeSpan.FromSeconds(90), parentWindowHandle)
        {
        }

        public static ReportsLoader Launch(IWebDriver driver, Action method)
        {
            var isDumb = driver.IsMicrosoft();
            var currentHandle = driver.CurrentWindowHandle;
            var newHandle = new PopupWindowFinder(driver, TimeSpan.FromSeconds(30)).Invoke(method);
            driver.SwitchTo().Window(newHandle);
            if (isDumb) System.Threading.Thread.Sleep(1000);
            driver.Manage().Window.Maximize();
            if (isDumb) System.Threading.Thread.Sleep(1000);
            return new ReportsLoader(driver, currentHandle).Load();
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(reportUserCode);
            this.ElementDisplayed(companyName);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = $"[{GetType().Name}] Spinner is displayed";
                return false;
            }

            if (driver.FindElements(By.XPath("//*[contains(@style, 'wait')]")).Any())
            {
                UnableToLoadMessage = $"[{GetType().Name}] contains(@style, 'wait')";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            // no-op
        }

        public ToolbarMenu Menu()
        {
            menu.InvokeOnceReady(e =>
            {
                e.Click();
                return e.ClassContains("actuateIV_start_active");
            }, 10);

            return new ToolbarMenu(toolbar_menuDiv)/*.Load()*/;
        }

        public IList<string> Headers => visibleHeaders.Select(e => e.Text).ToList().AsReadOnly();

        public ContextMenu OpenColumnContextMenu(int v)
        {
            visibleHeaders[v].InvokeOnceReady(e => new Actions(driver).Click(e).Perform(), 5);
            overlay_more_menu_id.ClickOnceReady(5);
            return new ContextMenu(driver).Load();
        }

        public ContextMenu OpenColumnContextMenu(string v)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(InvalidOperationException));
            wait.IgnoreExceptionTypes(typeof(TargetInvocationException));
            wait.IgnoreExceptionTypes(typeof(WebDriverException));
            wait.Until(d =>
            {
                d.FindElement(By.XPath($"//th[normalize-space()='{v}']")).Click();
                return true;
            });

            new WebDriverWait(driver, TimeSpan.FromSeconds(5))
                .Until(ExpectedConditions.ElementIsVisible(By.ClassName("actuateIV_overlaymenu")))
                .Click();

            return new ContextMenu(driver).Load();
        }

        public ReportsLoader AddColumn(int index, string name, string function, string expresion)
        {
            OpenColumnContextMenu(index)
                .ColumnNewComputed()
                .EnterColumnLabel(name)
                .SelectFunction(function)
                .EnterExpression(expresion)
                .Ok();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(typeof(TargetInvocationException));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            wait.Message = "AddColumn: " + name;
            wait.Until(d => Headers.Contains(name));
            return this;
        }

        public ReportsLoader DeleteColumn(string name)
        {
            OpenColumnContextMenu(name)
                .ColumnDelete()
                .Yes();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(typeof(TargetInvocationException));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            wait.Message = "DeleteColumn: " + name;
            wait.Until(d => !Headers.Contains(name));
            return this;
        }

        public ReportsLoader EnterReportTitle(string value)
        {
            reportTitle.Set(value);
            return this;
        }

        public string ReportCode => reportUserCode.Value();
        public string ReportTitle => reportTitle.Value();
        public string Category => reportCategory.Value();
        public string ReportSubcategory => reportSubcategory.Value();

        public bool SaveDisplayed => btnSaveAs.IsDisplayed();
        public bool SaveAsNewDisplayed => btnSaveAsNew.IsDisplayed();

        public ReportsLoader Save()
        {
            btnSaveAs.Click();
            new Alert(driver).ExpectingSuccess().Load();
            return this;
        }

        public ReportsLoader SaveAsNew()
        {
            btnSaveAsNew.Click();
            new Alert(driver).ExpectingSuccess().Load();
            return this;
        }
    }
}
