using log4net;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;

namespace EM.Tests.UI.Model.Components
{
    /// <summary>
    /// Fixes bug: https://github.com/SeleniumHQ/selenium/issues/4281
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class BasePage<T> : LoadableComponent<T>, IDisposable
        where T : BasePage<T>
    {
        protected readonly ILog log;
        protected readonly IWebDriver driver;
        protected readonly ISearchContext searchContext;

        private readonly IClock clock;
        private readonly TimeSpan timeout;
        private string parentWindowHandle;
        protected readonly ILoadableComponent parentPage;

        private TimeSpan sleepInterval = TimeSpan.FromMilliseconds(500); // TimeSpan.FromMilliseconds(200);

        protected BasePage(IWebDriver driver, TimeSpan timeout)
            : this(driver, null, timeout, null) { }

        protected BasePage(IWebDriver driver, ISearchContext searchContext, TimeSpan timeout)
            : this(driver, searchContext, timeout, null) { }

        protected BasePage(IWebDriver driver, TimeSpan timeout, string parentWindowHandle)
            : this(driver, null, timeout, parentWindowHandle) { }

        protected BasePage(IWebDriver driver, ISearchContext searchContext, TimeSpan timeout, string parentWindowHandle)
            : this(driver, searchContext, timeout, parentWindowHandle, new SystemClock()) { }

        protected BasePage(IWebDriver driver, ISearchContext searchContext, TimeSpan timeout, string parentWindowHandle, IClock clock = null)
            : this(driver, searchContext, timeout, null, parentWindowHandle, clock) { }

        protected BasePage(IWebDriver driver, ISearchContext searchContext, TimeSpan timeout, ILoadableComponent parentPage = null, string parentWindowHandle = null, IClock clock = null)
        {
            log = LogManager.GetLogger(GetType());

            if (driver == null)
            {
                throw new ArgumentNullException(nameof(driver));
            }

            this.searchContext = searchContext ?? driver;
            this.driver = driver;
            this.clock = clock ?? new SystemClock();
            this.timeout = timeout;
            this.parentWindowHandle = parentWindowHandle;
            this.parentPage = parentPage;

#pragma warning disable CS0618 // Type or member is obsolete
            PageFactory.InitElements(this.searchContext, (T)this);
#pragma warning restore CS0618 // Type or member is obsolete
        }

        public TimeSpan LoadTime { get; private set; }

        /// <summary>
        /// Gets or sets the time to sleep between each check of the load status of the component.
        /// </summary>
        public TimeSpan SleepInterval
        {
            get { return this.sleepInterval; }
            set { this.sleepInterval = value; }
        }

        /// <summary>
        /// Gets a value indicating whether the component is fully loaded.
        /// </summary>
        /// <remarks>
        /// When the component is loaded, this property will return true or false depending on
        /// the execution of <see cref="EvaluateLoadedStatus"/> to indicate the not loaded state.
        /// </remarks>
        protected new virtual bool IsLoaded
        {
            get
            {
                bool isLoaded = false;
                try
                {
                    isLoaded = this.EvaluateLoadedStatus();
                }
                catch (WebDriverException)
                {
                    return false;
                }
                catch (TargetInvocationException e) when (e.InnerException is WebDriverException)
                {
                    return false;
                }

                return isLoaded;
            }
        }

        [DebuggerStepThrough]
        /// <summary>
        /// Ensures that the component is currently loaded.
        /// </summary>
        /// <returns>The loaded component.</returns>
        /// <remarks>This is equivalent to the Get() method in Java version.</remarks>
        public override T Load()
        {
            DateTime start = this.clock.Now;

            if (this.IsLoaded)
            {
                log.Debug("The page is already loaded");
                return (T)this;
            }
            else
            {
                log.Debug("Trying to load");
                this.TryLoad();
            }

            DateTime end = this.clock.LaterBy(this.timeout);

            while (this.clock.IsNowBefore(end))
            {
                if (this.IsLoaded)
                {
                    LoadTime = clock.Now - start;
                    log.Info($"The page has been loaded in {LoadTime:ss\\.fff} seconds");
                    return (T)this;
                }

                this.HandleErrors();
                this.Wait();
            }

            if (this.IsLoaded)
            {
                LoadTime = clock.Now - start;
                log.Info($"The page has been loaded in {LoadTime:ss\\.fff} seconds");
                return (T)this;
            }
            else
            {
                string timeoutMessage = string.Format(CultureInfo.InvariantCulture, "Timed out after {0} seconds.", this.timeout.TotalSeconds);
                var timeoutException = new WebDriverTimeoutException(timeoutMessage);

                throw new LoadableComponentException(UnableToLoadMessage, timeoutException);
            }
        }

        public T Reload()
        {
            DateTime start = this.clock.Now;
            bool needRefresh;
            if (this.IsLoaded)
            {
                log.Debug("The page is already loaded");
                needRefresh = true;
            }
            else
            {
                var initialPath = new UriBuilder(driver.Url).Path;
                log.Debug($"Loading the page. Path before loading is: {initialPath}");
                this.Load();
                var newPath = new UriBuilder(driver.Url).Path;
                log.Debug($"Path after loading is {newPath}");
                needRefresh = newPath.Equals(initialPath, StringComparison.InvariantCultureIgnoreCase);
                if (!needRefresh)
                {
                    log.Debug("Path has changed. No need to refresh");
                }
            }

            if (needRefresh)
            {
                log.Debug("Refreshing...");
                driver.Navigate().Refresh();

                // In some drivers Refresh method returns before the browser intiated the operation.
                // Workaround is to pause the execution.
                // For Chrome 100 ms is enough, for Firefox is not.
                // Using 500 ms.
                Thread.Sleep(500);

                DateTime end = this.clock.LaterBy(this.timeout);

                while (this.clock.IsNowBefore(end))
                {
                    if (this.IsLoaded)
                    {
                        LoadTime = clock.Now - start;
                        log.Debug($"The page has been reloaded in {LoadTime:ss\\.fff} seconds");
                        return (T)this;
                    }

                    this.HandleErrors();
                    this.Wait();
                }

                if (this.IsLoaded)
                {
                    LoadTime = clock.Now - start;
                    log.Debug($"The page has been reloaded in {LoadTime:ss\\.fff} seconds");
                }
                else
                {
                    string timeoutMessage = string.Format(CultureInfo.InvariantCulture, "Timed out after {0} seconds.", this.timeout.TotalSeconds);
                    var timeoutException = new WebDriverTimeoutException(timeoutMessage);

                    throw new LoadableComponentException(UnableToLoadMessage, timeoutException);
                }
            }

            return (T)this;
        }

        /// <summary>
        /// Checks for well known error cases, which would mean that loading has finished, but an error
        /// condition was seen.
        /// </summary>
        /// <remarks>
        /// This method should be overridden so that expected errors can be automatically handled.
        /// </remarks>
        protected virtual void HandleErrors()
        {
        }

        protected override void HandleLoadError(WebDriverException ex)
        {
            base.HandleLoadError(ex);

            throw new InvalidOperationException("Load error", ex);
        }

        private void Wait()
        {
            Thread.Sleep(this.sleepInterval);
        }

        public virtual void Dispose()
        {
            if (parentWindowHandle != null)
            {
                log.Debug($"Closing current window and switching to {parentWindowHandle}");
                driver.Close();
                driver.SwitchTo().Window(parentWindowHandle);
                parentWindowHandle = null;
            }
        }

        protected void EnsureUrl(string path, string fragment)
        {
            var uriBuilder = new UriBuilder(driver.Url);

            if (path != null && !uriBuilder.Path.Equals(path, StringComparison.InvariantCultureIgnoreCase))
            {
                FormatUnableToLoadMessageAndThrow("Invalid path", $"Expected: {path}", $"Actual:   {uriBuilder.Path}", $"URL:      {uriBuilder}");
            }

            if (fragment != null)
            {
                var actualFragment = uriBuilder.Fragment;
                if (actualFragment.StartsWith("#")) actualFragment = actualFragment.Substring(1);
                if (!actualFragment.Equals(fragment, StringComparison.InvariantCultureIgnoreCase))
                {
                    FormatUnableToLoadMessageAndThrow("Invalid fragment", $"Expected: {fragment}", $"Actual:   {uriBuilder.Fragment}", $"URL:      {uriBuilder}");
                }
            }
        }

        protected void PathEqual(string path)
        {
            EnsureUrl(path, null);
        }

        protected void FragmentEqual(string fragment)
        {
            EnsureUrl(null, fragment);
        }

        protected void PathMatch(string pattern)
        {
            var actualUrl = driver.Url;
            var actualPath = new UriBuilder(actualUrl).Path;
            if (!new Regex(pattern).IsMatch(actualPath))
            {
                FormatUnableToLoadMessageAndThrow("Invalid path", $"Pattern:  {pattern}", $"Actual:   {actualPath}", $"URL:      {actualUrl}");
            }
        }

        protected void PathContains(string pathSubstring)
        {
            var actualUrl = driver.Url;
            var actualPath = new UriBuilder(actualUrl).Path;
            if (actualPath.IndexOf(pathSubstring, StringComparison.InvariantCultureIgnoreCase) < 0)
            {
                FormatUnableToLoadMessageAndThrow("Invalid path", $"Expected: {pathSubstring}", $"Actual:   {actualPath}", $"URL:      {actualUrl}");
            }
        }

        protected void FragmentMatch(string pattern)
        {
            var actualUrl = driver.Url;
            var actualFragment = new UriBuilder(actualUrl).Fragment;
            if (actualFragment.StartsWith("#")) actualFragment = actualFragment.Substring(1);
            if (!new Regex(pattern).IsMatch(actualFragment))
            {
                FormatUnableToLoadMessageAndThrow("Invalid fragment", $"Pattern:  {pattern}", $"Actual:   {actualFragment}", $"URL:      {actualUrl}");
            }
        }

        protected void FragmentContains(string fragmentSubstring)
        {
            var actualUrl = driver.Url;
            var actualFragment = new UriBuilder(actualUrl).Fragment;
            if (actualFragment.IndexOf(fragmentSubstring, StringComparison.InvariantCultureIgnoreCase) < 0)
            {
                FormatUnableToLoadMessageAndThrow("Invalid fragment", $"Expected: {fragmentSubstring}", $"Actual:   {actualFragment}", $"URL:      {actualUrl}");
            }
        }

        protected void EnsureElement(IWebElement element, Func<IWebElement, bool> condition, string message)
        {
            bool result = false;
            Exception exception = null;

            try
            {
                result = condition(element);
            }
            catch (Exception e) when (e is NotFoundException || e is StaleElementReferenceException ||
                (e is TargetInvocationException && e.InnerException is WebDriverException))
            {
                exception = e;
            }

            if (!result)
            {
                SetUnableToLoadMessageAndThrow(message, exception);
            }
        }

        protected void ElementDisplayed(IWebElement element)
        {
            EnsureElement(element, e => e.Displayed, "Element not displayed");
        }

        protected void ElementAttached(IWebElement element)
        {
            EnsureElement(element, e => e.Enabled, "Element not attached");
        }

        private void FormatUnableToLoadMessageAndThrow(string message, params string[] submessages)
        {
            var separator = Environment.NewLine + new String(' ', 4);
            var formattedMessage = $"{message}{separator}{string.Join(separator, submessages)}";
            SetUnableToLoadMessageAndThrow(formattedMessage);
        }

        protected internal void SetUnableToLoadMessageAndThrow(string message, Exception exception = null)
        {
            SetUnableToLoadMessage(message);
            throw new WebDriverException(UnableToLoadMessage, exception);
        }

        protected internal void SetUnableToLoadMessage(string message)
        {
            UnableToLoadMessage = $"[{GetType().Name}] {message}";
        }
    }
}