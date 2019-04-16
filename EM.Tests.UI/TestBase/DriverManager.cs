using EM.Tests.UI.Model.Components;
using log4net;
using Microsoft.Win32;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.IE;
using OpenQA.Selenium.Remote;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;

namespace EM.Tests.UI.TestBase
{
    public static class DriverManager
    {
        /// <summary>
        /// The size of the browser window in headless mode
        /// </summary>
        public static Size WindowSize = new Size(1920, 1080);  // Full HD

        private static readonly ILog log = LogManager.GetLogger(typeof(DriverManager));

        private static object chromeDriverServiceLock = new object();
        private static ChromeDriverService _chromeDriverService;

        public static RemoteWebDriver Start(Browser browser, bool headlessMode = false, string downloadPath = null)
        {
            log.Debug($"Creating driver: {browser}, headless: {headlessMode}, download path: {downloadPath}");

            RemoteWebDriver driver;
            switch (browser)
            {
                case Browser.Chrome:
                    driver = StartChrome(headlessMode, downloadPath);
                    break;
                case Browser.Edge:
                    driver = StartEdge();
                    break;
                case Browser.Firefox:
                    driver = StartFirefox(headlessMode, downloadPath);
                    break;
                case Browser.IE:
                    driver = StartInternetExplorer();
                    break;
                default: throw new NotSupportedException();
            }

            log.Info($"Created driver: {driver.GetBrowserNameAndVersion()}, windows size: {driver.Manage().Window.Size}, headless: {headlessMode}, download path: {downloadPath}");

            return driver;
        }

        public static void StopChromeDriverService()
        {
            if (_chromeDriverService != null)
            {
                log.Debug($"Disposing ChromeDriverService listening on {_chromeDriverService.ServiceUrl}");
                _chromeDriverService.Dispose();
            }
        }

        private static InternetExplorerDriver StartInternetExplorer()
        {
            // Turn Off Pop-up Blocker
            Registry.SetValue(@"HKEY_CURRENT_USER\SOFTWARE\Microsoft\Internet Explorer\New Windows", "PopupMgr", "no");

            // Disable password caching
            // Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Internet Settings", "DisablePasswordCaching", 0x00000001);

            var options = new InternetExplorerOptions
            {
                IntroduceInstabilityByIgnoringProtectedModeSettings = true,
                InitialBrowserUrl = "about:blank",
                EnableNativeEvents = true,
                IgnoreZoomLevel = true,
                EnsureCleanSession = true,
                ElementScrollBehavior = InternetExplorerElementScrollBehavior.Bottom,
                //BrowserCommandLineArguments = "-k",
            };
            var driver = new InternetExplorerDriver(options);
            Thread.Sleep(2000);
            driver.Manage().Window.Maximize();
            Thread.Sleep(2000);

            return driver;
        }

        private static EdgeDriver StartEdge()
        {
            var options = new EdgeOptions
            {
                StartPage = "about:blank",
                AcceptInsecureCertificates = true,
                PageLoadStrategy = PageLoadStrategy.Normal,
                UseInPrivateBrowsing = true,
                UnhandledPromptBehavior = UnhandledPromptBehavior.Dismiss,
            };

            options.AddAdditionalCapability(CapabilityType.DisableOverlappedElementCheck, true);
            options.AddAdditionalCapability("InPrivate", true);

            foreach (var process in Process.GetProcessesByName("MicrosoftEdge"))
            {
                try
                {
                    process.Kill();
                }
                catch (Exception) { }
            }

            var driver = new EdgeDriver(options);
            driver.Manage().Window.Maximize();
            Thread.Sleep(2000);

            return driver;
        }

        private static FirefoxDriver StartFirefox(bool headlessMode, string downloadDirectory = null)
        {
            var options = new FirefoxOptions();
            options.AcceptInsecureCertificates = true;
            options.SetPreference("pdfjs.disabled", true);  // disable the built-in PDF viewer
            options.AddAdditionalCapability("moz:webdriverClick", false, true);

            if (downloadDirectory != null)
            {
                options.SetPreference("browser.download.folderlist", 2);
                options.SetPreference("browser.helperApps.neverAsk.saveToDisk", "blob, application/pdf, text/csv, image/jpeg, image/png, image/gif, image/bmp, image/tiff");
                options.SetPreference("browser.download.dir", downloadDirectory);
                options.SetPreference("browser.download.manager.showWhenStarting", false);
                options.SetPreference("browser.download.useDownloadDir", true);
            }

            if (headlessMode)
            {
                options.AddArguments("--headless");
                //options.AddArguments("--height 1920");
                //options.AddArguments("--width 1080");
            }

            var driver = new FirefoxDriver(options);

            if (headlessMode)
            {
                driver.Manage().Window.Size = WindowSize;
            }
            else
            {
                driver.Manage().Window.Maximize();
            }

            return driver;
        }

        private static ChromeDriverService ChromeDriverService
        {
            get
            {
                if (_chromeDriverService == null)
                {
                    lock (chromeDriverServiceLock)
                    {
                        if (_chromeDriverService == null)
                        {
                            _chromeDriverService = ChromeDriverService.CreateDefaultService();
                            _chromeDriverService.Start();
                            log.Debug($"Created ChromeDriverService listening on {_chromeDriverService.ServiceUrl}");
                        }
                    }
                }
                return _chromeDriverService;
            }
        }

        private static RemoteWebDriver StartChrome(bool headlessMode, string downloadDirectory = null)
        {
            var options = new ChromeOptions();

            if (headlessMode)
            {
                options.AddArgument("headless");
                options.AddArgument($"window-size={WindowSize.Width},{WindowSize.Height}");
                //options.AddArgument("disable-dev-tools");
            }

            // Start browser maximized
            options.AddArguments("start-maximized");
            options.AddArguments("allow-file-access-from-files");
            // chromeOptions.AddArguments("disable-web-security");
            options.AddArguments("--always-authorize-plugins=true");
            options.AddArguments("chrome.switches", "--disable-extensions");
            options.AddExcludedArgument("ignore-certifcate-errors");

            // Experimental. Supposed to resolve random session crashes. Added 23-NOV-2018
            // Uncommented again on 03-Apr-2019
            options.AddArgument("no-sandbox");

            // Turn OFF 'save password?' popup
            options.AddUserProfilePreference("credentials_enable_service", false);
            options.AddUserProfilePreference("password_manager_enabled", false);

            //set download location
            if (downloadDirectory != null)
            {
                options.AddUserProfilePreference("download.prompt_for_download", false);
                options.AddUserProfilePreference("download.directory_upgrade", true);
                options.AddUserProfilePreference("download.default_directory", downloadDirectory);
            }

            // Use Chrome from development channel if installed
            var channels = new string[] { "Chrome Canary", "Chrome Dev", "Chrome Beta", };
            var binaryLocations = channels.Select(s => Path.Combine(ProgramFilesx86(), $@"Google\{s}\Application\chrome.exe"));
            var binaryLocation = binaryLocations.FirstOrDefault(s => File.Exists(s));
            if (binaryLocation != null)
            {
                options.BinaryLocation = binaryLocation;
            }

            var driver = new RemoteWebDriver(ChromeDriverService.ServiceUrl, options);

            if (downloadDirectory != null)
            {
                // TODO remove this when Google/Selenium fix Chrome file downloading in headless mode
                // see https://bugs.chromium.org/p/chromium/issues/detail?id=696481
                var chromeDevTools = new ChromeDevTools(driver);
                try
                {
                    chromeDevTools.SetDownloadBehavior(ChromeDevTools.DownloadBehavior.Allow, downloadDirectory);
                    //chromeDevTools.SetIgnoreCertificateErrors(true);
                    var cmdLine = chromeDevTools.GetBrowserCommandLine();
                    log.Debug(string.Join(" ", cmdLine.Arguments));
                }
                catch (TargetInvocationException e)
                {
                    log.Error("Error setting download behavior", e);
                }
            }

            return driver;
        }

        private static string ProgramFilesx86()
        {
            if (8 == IntPtr.Size
                || (!String.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("PROCESSOR_ARCHITEW6432"))))
            {
                return System.Environment.GetEnvironmentVariable("ProgramFiles(x86)");
            }

            return System.Environment.GetEnvironmentVariable("ProgramFiles");
        }
    }
}
