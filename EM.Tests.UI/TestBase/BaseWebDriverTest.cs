using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Utilities.Extensions;
using log4net;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.Extensions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.TestBase
{
    public abstract class BaseWebDriverTest : BaseEmTest
    {
        protected static ILog log = LogManager.GetLogger(typeof(BaseWebDriverTest));

        protected IWebDriver Driver => lazyDriver.Value;
        protected IWebDriver Driver2 => lazyDriver2.Value;

        private Lazy<IWebDriver> lazyDriver;
        private Lazy<IWebDriver> lazyDriver2;

        private string currentWindowHandle;
        private string currentWindowHandle2;

        protected BaseWebDriverTest(int companyId)
            : base(companyId) { }

        protected BaseWebDriverTest(TemporaryCompany temporaryCompany)
            : base(temporaryCompany) { }

        [OneTimeSetUp]
        public void __baseWebDriverTest_OneTimeSetUp()
        {
            lazyDriver = new Lazy<IWebDriver>(InitDriver);
            lazyDriver2 = new Lazy<IWebDriver>(InitDriver);
        }

        [OneTimeTearDown]
        public void __baseWebDriverTest_OneTimeTearDown()
        {
            try
            {
                if (lazyDriver.IsValueCreated) lazyDriver.Value.Quit();
                if (lazyDriver2.IsValueCreated) lazyDriver2.Value.Quit();
            }
            catch (Exception ex)
            {
                log.Error($"===== Failed to tear down test fixture: {GetType().FullName} =====", ex);
                throw;
            }
            log.Info($"===== Torn down test fixture: {GetType().FullName} =====");
        }

        [SetUp]
        public void __baseWebDriverTest_SetUp()
        {
            GetCurrentWindowHandle(lazyDriver, out currentWindowHandle);
            GetCurrentWindowHandle(lazyDriver2, out currentWindowHandle2);
        }

        private void GetCurrentWindowHandle(Lazy<IWebDriver> lazyDriver, out string windowHandle)
        {
            windowHandle = null;
            if (lazyDriver.IsValueCreated)
            {
                windowHandle = lazyDriver.Value.CurrentWindowHandle;
            }
        }

        /// <summary>
        /// Take screenshot, save browser and test logs
        /// </summary>
        [TearDown]
        public void __baseWebDriverTest_TearDown()
        {
            var name = TestContext.CurrentContext.Test.FullName;

            // requires references to PresentationFramework and WindowsBase
            log.Debug("WorkArea: " + System.Windows.SystemParameters.WorkArea);

            PrintBrowserInfo(lazyDriver, "Driver");
            PrintBrowserInfo(lazyDriver2, "Driver2");

            if (SaveTestResults)
            {
                var screenshotFileName = GetLogFileName("Screenshot-" + name, "png");
                var screenshot2FileName = GetLogFileName("Screenshot2 " + name, "png");
                var browserLogFileName = GetLogFileName(name, "browser.log");
                var browser2LogFileName = GetLogFileName(name, "browser2.log");

                SaveScreenshot(lazyDriver, screenshotFileName);
                SaveScreenshot(lazyDriver2, screenshot2FileName);
                SaveBrowserLogs(lazyDriver, browserLogFileName);
                SaveBrowserLogs(lazyDriver2, browser2LogFileName);
            }

            SwitchToAndCloseOtherWindows(lazyDriver, currentWindowHandle);
            SwitchToAndCloseOtherWindows(lazyDriver2, currentWindowHandle2);
        }

        private static void SwitchToAndCloseOtherWindows(Lazy<IWebDriver> lazyDriver, string windowHandle)
        {
            if (windowHandle != null && lazyDriver.IsValueCreated && lazyDriver.Value.CurrentWindowHandle != windowHandle && lazyDriver.Value.WindowHandles.Contains(windowHandle))
            {
                foreach (var h in lazyDriver.Value.WindowHandles.Where(x => x != windowHandle))
                {
                    lazyDriver.Value.SwitchTo().Window(h).Close();
                }
                lazyDriver.Value.SwitchTo().Window(windowHandle);
            }
        }

        private void PrintBrowserInfo(Lazy<IWebDriver> lazyDriver, string name)
        {
            if (lazyDriver.IsValueCreated)
            {
                try
                {
                    IWebDriver driver = lazyDriver.Value;
                    System.Drawing.Size windowSize = driver.Manage().Window.Size;
                    string url = driver.Url;
                    log.Debug($"[{name}] {driver.Title} - {url} [{windowSize.Width}x{windowSize.Height}] / {driver.GetBrowserNameAndVersion()}");

                    if (!url.StartsWith("data:") && !url.StartsWith("about:"))
                    {
                        var sessionStorage = WebStorage.SessionStorage(driver);
                        var keySet = sessionStorage.KeySet();
                        var sessionStorageItems = new List<string>(keySet.Count);
                        foreach (var key in keySet)
                        {
                            var value = sessionStorage.GetItem(key).Truncate(80, "...");
                            sessionStorageItems.Add($"{key} : {value}");
                        }

                        var messageList = new List<string>() { $"Session Storage has {sessionStorageItems.Count()} items:" };
                        messageList.AddRange(sessionStorageItems);
                        log.Debug(string.Join(Environment.NewLine, messageList));
                    }
                }
                catch (Exception e)
                {
                    log.Error("PrintBrowserInfo Exception", e);
                }
            }
        }

        private void SaveScreenshot(Lazy<IWebDriver> lazyDriver, string fileName)
        {
            if (lazyDriver.IsValueCreated)
            {
                try
                {
                    var driver = lazyDriver.Value;
                    var currentWindowHandle = driver.CurrentWindowHandle;
                    var index = 0;

                    foreach (var windowHandle in driver.WindowHandles.Reverse())
                    {
                        driver.SwitchTo().Window(windowHandle);
                        Directory.CreateDirectory(Path.GetDirectoryName(fileName));

                        var filename = index > 0 ?
                            Path.ChangeExtension(fileName, $"w{index}{Path.GetExtension(fileName)}") : fileName;
                        log.Info("SaveScreenshot file: " + filename);
                        driver.TakeScreenshot().SaveAsFile(filename, ScreenshotImageFormat.Png);
                        TestContext.AddTestAttachment(filename);

                        index++;
                    }

                    driver.SwitchTo().Window(currentWindowHandle);
                }
                catch (Exception e)
                {
                    log.Error("SaveScreenshot Exception", e);
                }
            }
        }

        private void SaveBrowserLogs(Lazy<IWebDriver> lazyDriver, string fileName)
        {
            if (lazyDriver.IsValueCreated)
            {
                var driver = lazyDriver.Value;
                try
                {
                    var logs = driver.Manage().Logs.GetLog(LogType.Browser).Select(e => Regex.Unescape(e.ToString()));
                    log.Debug($"Retrieved {logs.Count()} browser log records");
                    if (logs.Any())
                    {
                        log.Debug("SaveBrowserLogs file: " + fileName);
                        Directory.CreateDirectory(Path.GetDirectoryName(fileName));
                        File.WriteAllLines(fileName, logs);
                        TestContext.AddTestAttachment(fileName);
                    }
                }
                catch (Exception e)
                {
                    log.Error("SaveBrowserLogs Exception", e);
                }
            }
        }

        private IWebDriver InitDriver()
        {
            Browser browser = BrowserUtils.FromString(EnvironmentManager.Instance.Browser);
            bool headlessMode = GetBrowserMode(browser) == BrowserMode.Headless;
            string downloadDir = EnvironmentManager.Instance.GetNewDownloadDirectory();
            IWebDriver webDriver = null;

            try
            {
                webDriver = DriverManager.Start(browser, headlessMode, downloadDir);
            }
            catch (WebDriverException e)
            {
                var restartTimeout = TimeSpan.FromSeconds(2);
                log.Error($"Could not start driver. Will try again in {restartTimeout.TotalSeconds} seconds", e);
                System.Threading.Thread.Sleep(restartTimeout.Milliseconds);
                webDriver = DriverManager.Start(browser, headlessMode, downloadDir);
            }
            var logableWebDriver = new LoggableWebDriver(webDriver);
            var webDriverDownloader = WebDriverDownloader.SetInstance(logableWebDriver, downloadDir);
            webDriverDownloader.OnFileDownloaded += (s, e) => AddTestAttachment(e.FileInfo.FullName);
            return logableWebDriver;
        }

        private BrowserMode GetBrowserMode(Browser browser)
        {
            // Read from settings
            BrowserMode browserMode;
            if (Enum.TryParse(EnvironmentManager.Instance.BrowserMode, true, out browserMode))
            {
                if (browserMode != BrowserMode.Default) return browserMode;
            }

            // Read from attribute
            var browserModeAttribute = GetType().GetCustomAttributes(typeof(BrowserModeAttribute), true)
                .Cast<BrowserModeAttribute>()
                .FirstOrDefault(a => a.Browser == Browser.All || a.Browser == browser);

            if (browserModeAttribute != null && browserModeAttribute.Mode != BrowserMode.Default)
            {
                return browserModeAttribute.Mode;
            }

#if DEBUG
            return BrowserMode.Gui;
#else
            return BrowserMode.Headless;
#endif
        }
    }
}
