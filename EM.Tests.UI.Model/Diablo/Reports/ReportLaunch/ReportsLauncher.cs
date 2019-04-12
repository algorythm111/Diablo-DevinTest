using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Exceptions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    public class ReportsLauncher : BaseEmPage<ReportsLauncher>
    {
        private const string PATH = "/em/Reports/Launcher";
        private static readonly TimeSpan REPORT_POPUP_TIMEOUT = TimeSpan.FromSeconds(180); // was 60
        private static readonly Regex reportDateRangeRegex = new Regex(@"(?<=Report Date Range:\s?|As-Of-Date\s?=\s?)([\d/]+)[\s-]+([\d/]+)", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.XPath, Using = "//h2[text()='Unexpected Error']")]
        private IWebElement unexpectedErrorH2;

        [FindsBy(How = How.TagName)]
        private IWebElement body;

        [FindsBy(How = How.CssSelector, Using = ".company:nth-child(1)")]
        [FindsBy(How = How.CssSelector, Using = ".modal-header .row > .col-sm-6 > h5.text-center:nth-child(1)")]
        [FindsBy(How = How.TagName, Using = "h3")] //TODO old locator, remove?
        private IWebElement companyName;

        [FindsBy(How = How.CssSelector, Using = ".report-table > .row h4")]
        private IWebElement noElements;

        [FindsBy(How = How.CssSelector, Using = ".company:nth-child(2)")]
        [FindsBy(How = How.CssSelector, Using = "h4.modal-title")] //TODO old locator, remove?
        private IWebElement reportName;

        [FindsBy(How = How.ClassName, Using = "title-parameters")]
        [FindsBy(How = How.TagName, Using = "h5")] //TODO old locator, remove?
        private IWebElement titleParameters;

        [FindsBy(How = How.ClassName, Using = "title-date")]
        [FindsBy(How = How.CssSelector, Using = "h6.text-left")] //TODO old locator, remove?
        private IWebElement titleDate;

        [FindsBy(How = How.ClassName, Using = "title-report-code")]
        [FindsBy(How = How.CssSelector, Using = "h6.text-right")] //TODO old locator, remove?
        private IWebElement titleReportCode;

        [FindsBy(How = How.CssSelector, Using = "tr.is-summary td:last-of-type")]
        private IList<IWebElement> summaries;

        [FindsBy(How = How.CssSelector, Using = "tr:not(.is-summary)")]
        private IList<IWebElement> dataRows;

        [FindsBy(How = How.CssSelector, Using = "td")]
        private IList<IWebElement> dataCells;

        [FindsBy(How = How.CssSelector, Using = "table.table")]
        private IList<IWebElement> tables;

        [FindsBy(How = How.ClassName, Using = "report-table-header")]
        private IList<IWebElement> reportTableHeaders;

#pragma warning restore 649
        #endregion

        public ReportsLauncher(IWebDriver driver, string parentWindowHandle)
            : base(driver, parentWindowHandle)
        {
        }

        public static ReportsLauncher Launch(IWebDriver Driver, Action method)
        {
            var isDumb = Driver.IsMicrosoft();
            var currentHandle = Driver.CurrentWindowHandle;
            var newHandle = new PopupWindowFinder(Driver, REPORT_POPUP_TIMEOUT).Invoke(method);
            Driver.SwitchTo().Window(newHandle);
            if (isDumb) System.Threading.Thread.Sleep(1000);
            Driver.Manage().Window.Maximize();
            if (isDumb) System.Threading.Thread.Sleep(1000);
            return new ReportsLauncher(Driver, currentHandle).Load();
        }

        protected override bool EvaluateLoadedStatus()
        {
            //this.PathEqual(driver, PATH);
            this.ElementDisplayed(companyName);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ReportsLauncher] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            // no-op
        }

        protected override void HandleErrors()
        {
            base.HandleErrors();

            if (unexpectedErrorH2.IsDisplayed())
            {
                throw new UnexpectedErrorException();
            }
        }

        public IReadOnlyList<string> ReportTableHeaders => reportTableHeaders.Select(e => e.Value()).ToList().AsReadOnly();
        public IReadOnlyList<TableItem> Tables => tables.Select(e => new TableItem(e, driver)).ToList().AsReadOnly();

        public DataTable Data
        {
            get
            {
                var table = new DataTable();
                foreach (var t in Tables)
                {
                    table.Merge(t.Data);
                }
                return table;
            }
        }

        public List<IWebElement> Summaries => summaries.ToList();

        public string CompanyName => companyName.Text;

        public string ReportName => reportName.Text;

        public string TitleParametersAsString => titleParameters.Text;

        public string NoElementsText => noElements.Text;

        public bool NoElementsDisplayed => noElements.IsDisplayed();

        public string ReportRunDate => titleDate.Text.Replace("Report Run: ", "");
        public DateTime ReportRunDateAsDateTime => DiabloHelper.ParseDate(ReportRunDate);

        public string ReportCode => titleReportCode.Text.Replace("Report Nbr: ", "");

        public bool HasReportDateRange => reportDateRangeRegex.IsMatch(body.Value());
        public string ReportFrom => reportDateRangeRegex.Match(body.Value()).Groups[1].Value;
        public string ReportTo => reportDateRangeRegex.Match(body.Value()).Groups[2].Value;
        public DateTime ReportFromAsDateTime => DiabloHelper.ParseDate(ReportFrom);
        public DateTime ReportToAsDateTime => DiabloHelper.ParseDate(ReportTo);

        public bool Contains(string substring)
        {
            log.Debug($"ReportsLauncher.Contains({substring})");
            return driver.FindElements(By.XPath($"//*[contains(text(), '{substring}')]")).Any();
        }

        public List<IWebElement> GetReportColumnValues(int columnIndex)
        {
            List<IWebElement> result = new List<IWebElement>();
            foreach (var item in dataRows)
            {
                var list = item.FindElements(By.CssSelector("td"));
                if (list.Count > 0)
                    result.Add(list[columnIndex]);
            }
            return result;
        }

        public List<IWebElement> GetReportCells()
        {
            List<IWebElement> result = new List<IWebElement>();
            foreach (var item in dataCells)
            {
                result.Add(item);
            }
            return result;
        }

        public IReadOnlyList<string> GetColumn(string name)
        {
            var precedingHeadersXpath = $"(//th[contains(normalize-space(),'{name}')])[1]/preceding-sibling::*";
            int columnIndex = driver.FindElements(By.XPath(precedingHeadersXpath)).Count;
            var xpath = $"//td[{columnIndex + 1}]";
            return driver.FindElements(By.XPath(xpath)).Select(e => e.Text).ToList().AsReadOnly();
        }

        public IReadOnlyList<string> GetColumns(string name)
        {
            var tableLocator = By.XPath("//table[not(ancestor::td)]");
            var predicate = string.Join(" and ", name.Split(' ').Select(x => $"contains(normalize-space(),'{x}')"));
            var headerLocator = By.XPath($"(.//th[{predicate}])");
            var precedingHeadersLocator = By.XPath($"(.//th[{predicate}])[1]/preceding-sibling::*");

            var result = new List<string>();
            var tables = driver.FindElements(tableLocator);
            log.Debug($"Report shows {tables.Count} table(s)");
            foreach (var table in tables)
            {
                if (table.FindElements(headerLocator).Any())
                {
                    int columnIndex = table.FindElements(precedingHeadersLocator).Count;
                    var valuesLocator = By.XPath($"./tbody/tr/td[position()={columnIndex + 1} and not(*)]");
                    var values = table.FindElements(valuesLocator).Select(e => e.Text);
                    result.AddRange(values);
                }
            }

            log.Debug($"Columns '{name}' ({result.Count} items): {string.Join(", ", result)}");
            return result.AsReadOnly();
        }

        public class TableItem
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.TagName, Using = "th")]
            private IList<IWebElement> ths;

            [FindsBy(How = How.CssSelector, Using = "tbody > tr")]
            private IList<IWebElement> trs;

#pragma warning restore 649
            #endregion

            private IWebDriver driver;

            public TableItem(ISearchContext context, IWebDriver driver)
            {
#pragma warning disable CS0618 // Type or member is obsolete
                PageFactory.InitElements(context, this);
#pragma warning restore CS0618 // Type or member is obsolete
                this.driver = driver;
            }

            public IReadOnlyList<string> Columns => ths.Select(e => e.Value().Replace("\r\n", " ")).ToList().AsReadOnly();

            public ReportsLauncher OpenReport(int columnIndex, int rowIndex)
            {
                var tr = trs[columnIndex];
                var td = tr.FindElements(By.CssSelector("td"))[rowIndex];
                var a = td.FindElement(By.TagName("a"));
                return Launch(driver, () => a.Click());
            }

            public DataTable Data
            {
                get
                {
                    var dataTable = new DataTable();

                    foreach (var column in Columns)
                    {
                        int duplicateColumnIndex = 0;
                        var suffix = "";
                        while (dataTable.Columns.Contains(column + suffix))
                        {
                            duplicateColumnIndex++;
                            suffix = $"[{duplicateColumnIndex}]";
                        }
                        dataTable.Columns.Add(new DataColumn(column + suffix));
                    }

                    foreach (var tr in trs)
                    {
                        var row = dataTable.NewRow();
                        var tds = tr.FindElements(By.TagName("td"));
                        for (int i = 0; i < tds.Count; i++)
                        {
                            row[i] = tds[i].Value();
                        }
                        dataTable.Rows.Add(row);
                    }
                    return dataTable;
                }
            }
        }
    }
}
