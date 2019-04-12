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

namespace EM.Tests.UI.TestBase
{
    [Parallelizable(ParallelScope.Self)]
    public abstract class BaseWebDriverTest
    {
        protected static ILog log = LogManager.GetLogger(typeof(BaseWebDriverTest));

        protected int CompanyId { get; }
        protected readonly TemporaryCompany temporaryCompany;

        protected IWebDriver Driver => lazyDriver.Value;
        protected IWebDriver Driver2 => lazyDriver2.Value;

        /// <summary>
        /// Stock Option Admin API client
        /// </summary>
        protected WebApiClient ApiClient => lazyApiClient.Value;

        /// <summary>
        /// ESPP Plan Admin API client
        /// </summary>
        protected WebApiClient EsppApiClient => lazyEsppApiClient.Value;
        protected DbSetup Db => lazyDbSetup.Value;
        protected TemporaryEntities FixtureTemporaryEntities => lazyFixtureTemporaryEntities.Value;
        protected TemporaryEntities EsppFixtureTemporaryEntities => lazyEsppFixtureTemporaryEntities.Value;
        protected TemporaryEntities TestTemporaryEntities => lazyTestTemporaryEntities.Value;
        protected TemporaryEntities EsppTestTemporaryEntities => lazyEsppTestTemporaryEntities.Value;

        private Lazy<IWebDriver> lazyDriver;
        private Lazy<IWebDriver> lazyDriver2;
        private Lazy<WebApiClient> lazyApiClient;
        private Lazy<WebApiClient> lazyEsppApiClient;
        private Lazy<DbSetup> lazyDbSetup;
        private Lazy<TemporaryEntities> lazyFixtureTemporaryEntities;
        private Lazy<TemporaryEntities> lazyEsppFixtureTemporaryEntities;
        private Lazy<TemporaryEntities> lazyTestTemporaryEntities;
        private Lazy<TemporaryEntities> lazyEsppTestTemporaryEntities;

        private string currentWindowHandle;
        private string currentWindowHandle2;

        private List<string> attachmentPaths;
        private Stopwatch currentTestStopwatch;

        protected BaseWebDriverTest(int companyId)
        {
            CompanyId = companyId;
            lazyDbSetup = new Lazy<DbSetup>(() => new DbSetup(EnvironmentManager.Instance.TestingEnvironment.ConnectionString, EnvironmentManager.Instance.TestingEnvironment.DefaultSchema));
        }

        protected BaseWebDriverTest(TemporaryCompany temporaryCompany) :
            this(temporaryCompany.CompanyId)
        {
            this.temporaryCompany = temporaryCompany;
        }

        [OneTimeSetUp]
        public void __baseTest_OneTimeSetUp()
        {
            lazyDriver = new Lazy<IWebDriver>(InitDriver);
            lazyDriver2 = new Lazy<IWebDriver>(InitDriver);

            log.Info($"===== Setting up test fixture: {GetType().FullName} =====");

            var user = EnvironmentManager.Instance.MultipleRolesRW;

            lazyApiClient = new Lazy<WebApiClient>(() => WebApiClient.Login(user.Name, user.Password, (int)LoginRole.StockOptionAdmin, CompanyId));
            lazyEsppApiClient = new Lazy<WebApiClient>(() => WebApiClient.Login(user.Name, user.Password, (int)LoginRole.ESPPPlanAdmin, CompanyId));
            lazyFixtureTemporaryEntities = new Lazy<TemporaryEntities>(() => new TemporaryEntities(ApiClient));
            lazyEsppFixtureTemporaryEntities = new Lazy<TemporaryEntities>(() => new TemporaryEntities(EsppApiClient));
        }

        [OneTimeTearDown]
        public void __baseTest_OneTimeTearDown()
        {
            try
            {
                if (lazyDriver.IsValueCreated) lazyDriver.Value.Quit();
                if (lazyDriver2.IsValueCreated) lazyDriver2.Value.Quit();
                if (lazyEsppFixtureTemporaryEntities.IsValueCreated) lazyEsppFixtureTemporaryEntities.Value.Dispose();
                if (lazyFixtureTemporaryEntities.IsValueCreated) lazyFixtureTemporaryEntities.Value.Dispose();
                if (lazyApiClient.IsValueCreated) lazyApiClient.Value.Dispose();
                if (lazyEsppApiClient.IsValueCreated) lazyEsppApiClient.Value.Dispose();

                if (temporaryCompany != null)
                    temporaryCompany.Dispose();
            }
            catch (Exception ex)
            {
                log.Error($"===== Failed to tear down test fixture: {GetType().FullName} =====", ex);
                throw;
            }
            log.Info($"===== Torn down test fixture: {GetType().FullName} =====");
        }

        [SetUp]
        public void __baseTest_SetUp()
        {
            TestOutputAppender.StartTestLog();

            attachmentPaths = new List<string>();
            currentTestStopwatch = Stopwatch.StartNew();

            lazyTestTemporaryEntities = new Lazy<TemporaryEntities>(() => new TemporaryEntities(ApiClient));
            lazyEsppTestTemporaryEntities = new Lazy<TemporaryEntities>(() => new TemporaryEntities(EsppApiClient));

            SaveCheckpointLog(GetLogFileName(TestContext.CurrentContext.Test.FullName, "SetUp.log"));

            GetCurrentWindowHandle(lazyDriver, out currentWindowHandle);
            GetCurrentWindowHandle(lazyDriver2, out currentWindowHandle2);

            log.Info($"----- Starting test: {TestContext.CurrentContext.Test.Name} -----");
            log.Debug($"Name           : {TestContext.CurrentContext.Test.Name}");
            log.Debug($"FullName       : {TestContext.CurrentContext.Test.FullName}");
            log.Debug($"MethodName     : {TestContext.CurrentContext.Test.MethodName}");
            log.Debug($"BaseUrl        : {EnvironmentManager.Instance.BaseUrl}");
            log.Debug($"Browser        : {EnvironmentManager.Instance.Browser}");
            log.Debug($"Local DateTime : {DateTime.Now} {TimeZone.CurrentTimeZone.StandardName}");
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
        public void __baseTest_TearDown()
        {
            var name = TestContext.CurrentContext.Test.FullName;
            log.Info($"----- Finished test: {name} -----");

            var outcomeArray = new[]
            {
                TestContext.CurrentContext.Result.Outcome.ToString(),
                TestContext.CurrentContext.Result.Message,
                TestContext.CurrentContext.Result.StackTrace,
            };
            var outcomeMessage = string.Join(Environment.NewLine, outcomeArray.Where(s => !string.IsNullOrWhiteSpace(s)));

            try
            {
                log.Debug(outcomeMessage);

                // requires references to PresentationFramework and WindowsBase
                log.Debug("WorkArea: " + System.Windows.SystemParameters.WorkArea);

                PrintBrowserInfo(lazyDriver, "Driver");
                PrintBrowserInfo(lazyDriver2, "Driver2");

                if (Failure)
                {
                    SaveDotNetLogs(GetLogFileName(name, "dotnet.log"));
                }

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

                    attachmentPaths.ForEach(s => TestContext.AddTestAttachment(s));
                }

                SwitchToAndCloseOtherWindows(lazyDriver, currentWindowHandle);
                SwitchToAndCloseOtherWindows(lazyDriver2, currentWindowHandle2);

                if (lazyEsppTestTemporaryEntities.IsValueCreated)
                {
                    lazyEsppTestTemporaryEntities.Value.Dispose();
                    lazyEsppTestTemporaryEntities = null;
                }

                if (lazyTestTemporaryEntities.IsValueCreated)
                {
                    lazyTestTemporaryEntities.Value.Dispose();
                    lazyTestTemporaryEntities = null;
                }
            }
            finally
            {
                var testLog = TestOutputAppender.FinishTestLog();
                if (SaveTestResults)
                {
                    var testLogFileName = GetLogFileName(name, "log");
                    File.WriteAllText(testLogFileName, testLog);
                    TestContext.AddTestAttachment(testLogFileName);
                }

                SaveCheckpointLog(GetLogFileName(name, "TearDown.log"), outcomeMessage.ToString());
            }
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

        protected void AddTestAttachment(string filePath)
        {
            attachmentPaths.Add(filePath);
        }

        protected int[] TestCaseNumbers => Regex.Matches(TestContext.CurrentContext.Test.Name, @"\d{5}").Cast<Match>().Select(m => int.Parse(m.Value)).ToArray();

        protected int TestCaseNumber => TestCaseNumbers.FirstOrDefault();

        /// <summary>
        /// Get random name based on current <see cref="TestCaseNumber"/>
        /// </summary>
        /// <returns></returns>
        protected string GetNextName()
        {
            var name = StaticRandom.GetString();
            if (TestCaseNumber != default(int))
            {
                name = "TC" + TestCaseNumber + "_" + name;
            }
            return name;
        }

        private void SaveDotNetLogs(string fileName)
        {
            try
            {
                var stopwatch = Stopwatch.StartNew();
                var logEntries = Db.GetDotNetLogs(currentTestStopwatch.Elapsed);
                log.Debug($"Retrieved {logEntries.Count} records from EMS_DOTNET_LOG in {stopwatch.Elapsed.TotalSeconds} seconds");

                if (logEntries.Any())
                {
                    log.Debug("SaveDotNetLogs file: " + fileName);
                    Directory.CreateDirectory(Path.GetDirectoryName(fileName));
                    File.WriteAllLines(fileName, logEntries.Select(x => x.ToString()));
                    TestContext.AddTestAttachment(fileName);
                }
            }
            catch (Exception e)
            {
                log.Error("SaveDotNetLogs Exception", e);
            }
        }

        protected bool Failure
        {
            get
            {
                return
                    TestContext.CurrentContext.Result.Outcome == ResultState.Failure ||
                    TestContext.CurrentContext.Result.Outcome == ResultState.Error ||
                    TestContext.CurrentContext.Result.Outcome == ResultState.Inconclusive;
            }
        }

        protected bool SaveTestResults
        {
            get
            {
#if DEBUG
                return true;
#else
                return Failure;
#endif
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
                        log.Debug("SaveScreenshot file: " + filename);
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

        private void SaveCheckpointLog(string fileName, string message = null)
        {
            string contents = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss.ffffff+0000");
            if (!string.IsNullOrEmpty(message))
                contents += "\n\n" + message;

            Directory.CreateDirectory(Path.GetDirectoryName(fileName));
            File.WriteAllText(fileName, contents);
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

        private const int MAX_PATH = 259;

        private static string GetLogFileName(string testName, string fileExtension)
        {
            var rootPath = EnvironmentManager.Instance.CurrentDirectory;
            var logsFolder = EnvironmentManager.Instance.LogsFolder;
            var fullPath = Path.Combine(rootPath, logsFolder);
            var baseName = GetSafeFilename(testName);
            var fileName = MakeFileName(baseName, fileExtension);
            var fullName = Path.Combine(fullPath, fileName);

            var over = fullName.Length - MAX_PATH;
            if (over > 0)
            {
                baseName = baseName.Substring(0, baseName.Length - over);
                fileName = MakeFileName(baseName, fileExtension);
                fullName = Path.Combine(fullPath, fileName);
            }

            return fullName;
        }

        private static string MakeFileName(string name, string extension)
        {
            return $"{name}.{extension}";
        }

        private static string GetSafeFilename(string filename)
        {
            var invalidFileNameChars = Path.GetInvalidFileNameChars();
            var invalidTfsFileNameChars = new[] { '#' }; // TFS 15.117.26912.0 + NUnit 3.11
            var invalidChars = invalidFileNameChars.Union(invalidTfsFileNameChars).ToArray();
            return string.Concat(filename.Split(invalidChars));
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
