using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Exceptions;
using log4net;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    /// <summary>
    /// Alert element. Usually appears at the top of the page.
    /// </summary>
    public class Alert : BasePage<Alert>
    {
        private new static readonly ILog log = LogManager.GetLogger(typeof(Alert));
        private static readonly TimeSpan timeout = TimeSpan.FromSeconds(30);

        private const string SUCCESS = "success";
        private const string DANGER = "danger";
        private const string WARNING = "warning";
        private const string INFO = "info";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "alert")]
        private IWebElement alert;

        [FindsBy(How = How.CssSelector, Using = ".alert .close")]
        private IWebElement closeLink;

        [FindsBy(How = How.CssSelector, Using = "i.fa-spinner")]
        private IWebElement spinner;

#pragma warning restore 649
        #endregion

        private bool expectingSuccess;
        private bool expectingError;
        private bool expectingWarning;
        private string message;

        public Alert(IWebDriver driver)
            : this(driver, timeout) { }

        public Alert(IWebDriver driver, TimeSpan timeout)
            : base(driver, timeout)
        {
        }

        private Alert(IWebDriver driver, ISearchContext searchContext)
            : base(driver, searchContext, TimeSpan.MinValue)
        {
        }

        protected override void ExecuteLoad()
        {
            // no-op. Alert cannot be opened directly
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(alert);

            if (expectingSuccess && !IsSuccess)
            {
                UnableToLoadMessage = message ?? $"Alert is not of Success type: {MessageText}";
                return false;
            }

            if (expectingError && !IsError)
            {
                UnableToLoadMessage = message ?? $"Alert is not of Error type: {MessageText}";
                return false;
            }

            if (expectingWarning && !IsWarning)
            {
                UnableToLoadMessage = message ?? $"Alert is not of Warning type: {MessageText}";
                return false;
            }

            return true;
        }

        public Alert ExpectingSucccess(string errorMessage = null)
        {
            expectingSuccess = true;
            message = errorMessage;
            return this;
        }

        public Alert ExpectingError(string errorMessage = null)
        {
            expectingError = true;
            message = errorMessage;
            return this;
        }

        public Alert ExpectingWarning(string errorMessage = null)
        {
            expectingWarning = true;
            message = errorMessage;
            return this;
        }

        public bool IsSuccess => alert.ClassContains(SUCCESS);
        public bool IsWarning => alert.ClassContains(WARNING);
        public bool IsError => alert.ClassContains(DANGER);
        public bool IsInfo => alert.ClassContains(INFO);
        public bool IsSpinning => spinner.IsDisplayed();

        /// <summary>
        /// Get alert text
        /// </summary>
        public string MessageText
        {
            get
            {
                var text = alert.Text;
                var index = text.IndexOf("×", StringComparison.Ordinal);
                return text.Substring(index + 1).Trim();
            }
        }

        /// <summary>
        /// Close the alert
        /// </summary>
        public void Close()
        {
            closeLink.Click();
        }

        public static void CloseAll(IWebDriver driver)
        {
            By closeButtonSelector = By.CssSelector(".alert .close");

            var closeButtons = driver.FindElements(closeButtonSelector);
            while (closeButtons.Any())
            {
                closeButtons.First().Click();
                closeButtons = driver.FindElements(closeButtonSelector);
            }
        }

        public static bool IsSpinningAlertDisplayed(IWebDriver driver)
        {
            By spinningAlertLocator = By.CssSelector(".alert i.fa-spinner");
            return driver.FindElements(spinningAlertLocator).Any(e => e.IsDisplayed());
        }

        public static bool IsSuccessAlertDisplayed(IWebDriver driver)
        {
            By successAlertLocator = By.CssSelector(".alert.alert-success");
            return driver.FindElements(successAlertLocator).Any(e => e.IsDisplayed());
        }

        public static bool IsAlertDisplayed(IWebDriver driver)
        {
            By successAlertLocator = By.CssSelector(".alert");
            return driver.FindElements(successAlertLocator).Any(e => e.IsDisplayed());
        }


        public static void WaitSpinning(IWebDriver driver, int visibilityTimeoutInSeconds = 2, int hideTimeoutInSeconds = 30)
        {
            log.Debug($"Alert.WaitSpinning(visibilityTimeoutInSeconds = {visibilityTimeoutInSeconds}, hideTimeoutInSeconds = {hideTimeoutInSeconds})");

            var alert = new Alert(driver, TimeSpan.FromSeconds(visibilityTimeoutInSeconds));
            try
            {
                alert.Load();
                log.Debug("Spinning alert appeared");
            }
            catch (LoadableComponentException)
            {
                log.Debug("Spinning alert didn't appear");
                return;
            }

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(hideTimeoutInSeconds));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            wait.Message = "[Alert.WaitSpinning] Wait until spinning alert disappears";
            wait.Until(d => !alert.IsLoaded || !alert.IsSpinning);
            log.Debug("Spinning alert disappeared");
        }

        public static IList<Alert> GetAlerts(IWebDriver driver)
        {
            var locator = By.CssSelector("[role='alert']");
            var elements = driver.FindElements(locator);
            return elements.Select(e => new Alert(driver, e)).ToList();
        }

        public static void ThrowIfError(IWebDriver driver)
        {
            var errorAlerts = GetAlerts(driver).Where(a => a.IsError);
            if (errorAlerts.Any())
                throw new AlertException(string.Join(Environment.NewLine, errorAlerts.Select(a => a.MessageText)));
        }
    }
}
