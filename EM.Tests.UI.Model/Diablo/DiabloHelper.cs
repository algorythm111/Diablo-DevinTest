using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.Tests.UI.Model.Components;
using log4net;
using Microsoft.VisualBasic.FileIO;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo
{
    public static class DiabloHelper
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(DiabloHelper));

        private const string DATE_FORMAT = "MM/dd/yyyy";

        public static readonly CultureInfo CULTURE = new CultureInfo("en-US", false);
        private static readonly By activeSpinnerLocator = By.CssSelector("treasure-overlay-spinner[class*='active']");
        private static readonly By refreshIconLocator = By.ClassName(".glyphicon-refresh-animate");
        private static readonly By mainScopeElementLocator = By.CssSelector(".certent-main-content>.ng-scope");
        private static readonly By pendoGuideBackdrop = By.CssSelector("._pendo-backdrop_");
        private static readonly By pendoGuideDismissButton = By.CssSelector("._pendo-guide-container_ .dismiss-button");
        private static readonly By pendoMessage = By.CssSelector("._pendo-guide-container_");
        private static readonly By pendoMessageBarDismissButton = By.CssSelector("._pendo-guide-container_ ._pendo-close-guide_");
        private static readonly By modalMessage = By.CssSelector(".modal-dialog");
        private static readonly By modalMessageOkButton = By.CssSelector(".modal:not(.in-add):not(.in-remove) .modal-dialog button[ng-click^='ctrl.ok']");

        /// <summary>
        /// Check weather the spinner is displayed
        /// </summary>
        /// <param name="searchContext">IWebElement or IWebDriver instance</param>
        /// <returns>True when there is a spinner, false otherwice</returns>
        public static bool IsSpinnerDisplayed(ISearchContext searchContext)
        {
            bool isDisplayed = searchContext.FindElements(activeSpinnerLocator).Any();
            log.Debug($"IsSpinnerDisplayed returned {isDisplayed}");
            return isDisplayed;
        }

        public static bool IsRefreshing(ISearchContext searchContext)
        {
            return searchContext.FindElements(refreshIconLocator).Any();
        }

        public static void WaitForRefresh(ISearchContext searchContext, int visibilityTimeout = 2, int hideTimeout = 30)
        {
            var wait = new DefaultWait<ISearchContext>(searchContext);
            wait.IgnoreExceptionTypes(typeof(WebDriverException));
            wait.Timeout = TimeSpan.FromSeconds(visibilityTimeout);
            wait.While(x => IsRefreshing(x));

            wait.Timeout = TimeSpan.FromSeconds(hideTimeout);
            wait.Until(x => !IsRefreshing(x));
        }

        /// <summary>
        /// Wait until spinner disappears
        /// </summary>
        /// <param name="driver">An IWebDriver instance</param>
        /// <param name="visibilityTimeoutInSeconds">Timeout until spinner is visible</param>
        /// <param name="hideTimeoutInSeconds">Timeout until spinner is not visible</param>
        public static void WaitForUniversalSpinner(IWebDriver driver, double visibilityTimeoutInSeconds = 2, double hideTimeoutInSeconds = 60)
        {
            log.Debug($"WaitForUniversalSpinner(visibilityTimeoutInSeconds = {visibilityTimeoutInSeconds}, hideTimeoutInSeconds = {hideTimeoutInSeconds})");
            // Wait until spinner appears. Ignore if it does not show in {visibilityTimeoutInSeconds}
            try
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(visibilityTimeoutInSeconds))
                .Until(d => IsSpinnerDisplayed(d));
                log.Debug("Spinner appeared");
            }
            catch (WebDriverTimeoutException)
            {
                log.Debug("Spinner didn't appear");
            }

            // Wait until spinner disappears
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(hideTimeoutInSeconds));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            wait.Message = "[WaitForUniversalSpinner] Wait until spinner disappears";
            wait.Until(d => !IsSpinnerDisplayed(d));
            log.Debug("Spinner disappeared");
        }

        public static void WaitForDiabloSpinner(this IWebDriver driver, int visibilityTimeoutInSeconds = 2, int hideTimeoutInSeconds = 60)
        {
            WaitForUniversalSpinner(driver, visibilityTimeoutInSeconds, hideTimeoutInSeconds);
        }

        public static bool HasPendingRequests(this IWebDriver driver)
        {
            const string script = @"
                try {
                    var returnCallback = arguments[1];
	                var scope = $(arguments[0]).scope();
                    var injector = $(arguments[0]).injector();
                    var http = injector.get('$http');
                    var timeout = injector.get('$timeout');

                    timeout(function() {
                        if(http.pendingRequests && http.pendingRequests.length)
                            timeout(function() {returnCallback(false);}, 100);
                        else
                            timeout(function() {returnCallback(true);}, 100);
                    }, 100);
	            }
	            catch(e) {
	                if (e.message)
	                    returnCallback(e.message);
	                else if (e.toString)
	                    returnCallback(e.toString());
	                else
	                    return returnCallback('');
	            }
            ";

            var mainScopeElements = driver.FindElements(mainScopeElementLocator);

            if (mainScopeElements.Any())
            {
                var result = ((IJavaScriptExecutor)driver).ExecuteAsyncScript(script, mainScopeElements.First());
                if (result is string)
                {
                    throw new InvalidOperationException((string)result);
                }
                return !(bool)result;
            }

            return false;
        }

        public static void WaitForPendingRequestsAndDigestCycle(this IWebDriver driver)
        {
            WaitForPendingRequestsAndDigestCycle(driver, TimeSpan.FromSeconds(60));
        }

        public static void WaitForPendingRequestsAndDigestCycle(this IWebDriver driver, TimeSpan timeout)
        {
            var stopwatch = Stopwatch.StartNew();
            new WebDriverWait(driver, timeout).Until(d => !HasPendingRequests(d));
            stopwatch.Stop();
            log.Debug($"[WaitForPendingRequestsAndDigestCycles] Finished in {stopwatch.ElapsedMilliseconds} ms");
        }

        public static void DismissPendoMessages(this IWebDriver driver)
        {
            var timeout = TimeSpan.FromSeconds(2);

            IEnumerable<IWebElement> closeButtons = new List<IWebElement>();
            try
            {
                var wait = new WebDriverWait(driver, timeout);
                wait.Until((d) =>
                {
                    closeButtons = driver.FindElements(pendoGuideDismissButton).
                        Concat(driver.FindElements(pendoMessageBarDismissButton)).
                        Where((e => e.IsDisplayed()));
                    return closeButtons.Any();
                });
                log.Debug("[DismissMessage] Pendo message appeared");
            }
            catch (WebDriverTimeoutException)
            {
                log.Debug("[DismissMessage] Pendo message didn't appear");
            }
            foreach (var closeButton in closeButtons)
            {
                closeButton.Click();
            }
            if (closeButtons.Any())
            {
                var wait = new WebDriverWait(driver, timeout)
                {
                    Message = "[DismissMessage] Wait until the message disappears"
                };
                wait.Until(d =>
                {
                    var messageElements = driver.FindElements(pendoGuideBackdrop).
                        Concat(driver.FindElements(pendoMessage)).
                        Where((e => e.IsDisplayed()));
                    return !messageElements.Any();
                });
                log.Debug("[DismissMessage] Pendo message disappeared");
            }
        }

        public static void DismissModalMessage(this IWebDriver driver)
        {
            DismissMessage(driver, modalMessage, modalMessageOkButton, TimeSpan.FromSeconds(2));
        }

        /// <summary>
        /// Determinates if there are invalid fields
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public static bool IsInvalidFields(ISearchContext context)
        {
            return context.FindElements(By.XPath("//*[contains(@class, '-invalid')]")).Any();
        }

        /// <summary>
        /// Returns a value representing whether the input is flagged as invalid
        /// </summary>
        /// <param name="element">Input or dropdown elements</param>
        /// <returns>true when the filed is flagged, false otherwise</returns>
        public static bool IsInvalid(IWebElement element)
        {
            return element.GetAttribute("class").Contains("-invalid");
        }

        /// <summary>
        /// Returns tomorrow's date as a string
        /// </summary>
        public static string Tomorrow()
        {
            return Date(DateTime.Today.AddDays(1));
        }

        /// <summary>
        /// Returns today's date as a string
        /// </summary>
        public static string Today()
        {
            return Date(DateTime.Today);
        }

        /// <summary>
        /// Returns yesterday's date as a string
        /// </summary>
        public static string Yesterday()
        {
            return Date(DateTime.Today.AddDays(-1));
        }

        public static DateFormatEnum GetDateFormat(IWebElement electionDate)
        {
            var value = electionDate.GetAttribute("uib-datepicker-popup");
            return ToDateFormatEnum(value);
        }

        /// <summary>
        /// Returns the specified date as a string in US format
        /// </summary>
        public static string Date(DateTime date, string dateFormat = DATE_FORMAT)
        {
            return date.ToString(DATE_FORMAT, CultureInfo.InvariantCulture);
        }

        public static DateTime ParseDate(string date)
        {
            return DateTime.Parse(date, CULTURE);
        }

        public static DateTime ParseDate(string date, DateFormatEnum dateFormatEnum)
        {
            return DateTime.ParseExact(date, ToDateFormatString(dateFormatEnum), CULTURE);
        }

        public static string ToDateFormatString(DateFormatEnum dateFormatEnum)
        {
            switch (dateFormatEnum)
            {
                case DateFormatEnum.Ddmmyyyy: return "dd/MM/yyyy";
                case DateFormatEnum.Mmddyyyy: return "MM/dd/yyyy";
                default: throw new ArgumentException(nameof(dateFormatEnum));
            }
        }

        public static DateFormatEnum ToDateFormatEnum(string dateFormatString)
        {
            switch (dateFormatString)
            {
                case "dd/MM/yyyy": return DateFormatEnum.Ddmmyyyy;
                case "MM/dd/yyyy": return DateFormatEnum.Mmddyyyy;
                default: throw new ArgumentException(nameof(dateFormatString));
            }
        }

        public static DateTime ParseDateTime(string date)
        {
            return DateTime.ParseExact(date, DATE_FORMAT + " HH:mm:ss", CULTURE);
        }

        public static bool TryParseDate(string s, out DateTime result)
        {
            return DateTime.TryParse(s, CULTURE, DateTimeStyles.None, out result);
        }

        public static List<string[]> CsvFromFile(string fileName, string delimiter = ",")
        {
            var lines = new List<string[]>();

            using (TextFieldParser parser = new TextFieldParser(fileName))
            {
                parser.SetDelimiters(delimiter);
                while (!parser.EndOfData)
                    lines.Add(parser.ReadFields());
            }

            return lines;
        }

        private static string GetDelimiter(ReportResponseFormat reportResponseFormat)
        {
            switch (reportResponseFormat)
            {
                case ReportResponseFormat.Csv: return ",";
                case ReportResponseFormat.Txt: return "\t";
                default: throw new ArgumentException();
            }
        }

        public static DataTable CsvToDataTable(string fileName, ReportResponseFormat reportResponseFormat = ReportResponseFormat.Csv)
        {
            var dataTable = new DataTable();
            var lines = CsvFromFile(fileName, GetDelimiter(reportResponseFormat));
            var length = lines.Max(x => x.Length);

            foreach (var line in lines)
            {
                if (dataTable.Columns.Count == 0)
                {
                    if (line.Length == length)
                    {
                        // Process headers
                        if (dataTable.Columns.Count == 0)
                        {
                            foreach (var field in line)
                            {
                                AddTableColumnPreventingDuplicates(dataTable, field);
                            }
                            continue;
                        }
                    }
                }
                else
                {
                    // Process rows
                    var row = dataTable.NewRow();
                    for (int i = 0; i < line.Count(); i++)
                    {
                        row[i] = line[i];
                    }
                    dataTable.Rows.Add(row);
                }
            }
            return dataTable;
        }

        public static DataTable CsvWithoutHeaderToDataTable(string fileName, params string[] columnNames)
        {
            var dataTable = new DataTable();
            foreach (var field in columnNames)
            {
                AddTableColumnPreventingDuplicates(dataTable, field);
            }
            using (TextFieldParser parser = new TextFieldParser(fileName))
            {
                parser.SetDelimiters(",");
                while (!parser.EndOfData)
                {
                    string[] fields = parser.ReadFields();

                    // skip info on top or bottom
                    if (fields.Count() <= 1) continue;

                    // Process rows
                    var row = dataTable.NewRow();
                    for (int i = 0; i < fields.Count(); i++)
                    {
                        row[i] = fields[i];
                    }
                    dataTable.Rows.Add(row);
                }
            }
            return dataTable;
        }

        public static decimal ApplyRounding(decimal value, RoundingRule rule)
        {
            switch (rule)
            {
                case RoundingRule.Down:
                    return decimal.Floor(value);
                case RoundingRule.Up:
                    return decimal.Ceiling(value);
                case RoundingRule.Standard54:
                    return decimal.Round(value, MidpointRounding.AwayFromZero);
                default:
                    throw new ArgumentException("Invalid rounding rule.");
            }
        }

        public static decimal ApplyPerformanceRounding(int value, decimal performance, RoundingRule incrementalRoundingRule, RoundingRule cancelledRoundingRule)
        {
            if (performance >= 100)
                return ApplyRounding(value * performance / 100, incrementalRoundingRule);
            else
                return value - ApplyRounding(value - value * performance / 100, cancelledRoundingRule);
        }

        private static void AddTableColumnPreventingDuplicates(DataTable resultsTable, string columnName)
        {
            for (int i = 0; true; i++)
            {
                var name = i == 0 ? columnName : $"{columnName} ({i})";
                if (!resultsTable.Columns.Contains(name))
                {
                    resultsTable.Columns.Add(name);
                    break;
                }
            }
        }

        private static void DismissMessage(IWebDriver driver, By messageBy, By closeButtonBy, TimeSpan timeout)
        {
            bool messageAppeared = false;
            try
            {
                var wait = new WebDriverWait(driver, timeout);
                wait.Until(ExpectedConditions.ElementToBeClickable(closeButtonBy));
                messageAppeared = true;
                log?.Debug("[DismissMessage] Message appeared");
            }
            catch (WebDriverTimeoutException)
            {
                log?.Debug("[DismissMessage] Message didn't appear");
            }
            if (messageAppeared)
            {
                driver.FindElements(closeButtonBy).Single().Click();
                var wait = new WebDriverWait(driver, timeout)
                {
                    Message = "[DismissMessage] Wait until the message disappears"
                };
                wait.Until(d => !d.FindElements(messageBy).Any());
                log?.Debug("[DismissMessage] Message disappeared");
            }
        }
    }
}
