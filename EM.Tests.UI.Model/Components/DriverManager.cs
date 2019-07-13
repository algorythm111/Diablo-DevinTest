using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.IE;
using OpenQA.Selenium.Remote;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;

namespace EM.Tests.UI.Model.Components
{
    public static class DriverManager
    {
        public static InternetExplorerDriver StartInternetExplorer()
        {
            var options = new InternetExplorerOptions
            {
                IntroduceInstabilityByIgnoringProtectedModeSettings = true,
                InitialBrowserUrl = "about:blank",
                EnableNativeEvents = true,
                IgnoreZoomLevel = true,
                EnsureCleanSession = true,
                ElementScrollBehavior = InternetExplorerElementScrollBehavior.Bottom,
                BrowserCommandLineArguments = "-k",
            };
            return new InternetExplorerDriver(options);
        }

        public static EdgeDriver StartEdge()
        {
            var options = new EdgeOptions
            {
                AcceptInsecureCertificates = true,
                PageLoadStrategy = PageLoadStrategy.Normal,
                UseInPrivateBrowsing = true,
                UnhandledPromptBehavior = UnhandledPromptBehavior.Dismiss,
            };

            options.AddAdditionalCapability(CapabilityType.DisableOverlappedElementCheck, true);
            options.AddAdditionalCapability("InPrivate", true);

            foreach (var process in Process.GetProcessesByName("MicrosoftEdge"))
            {
                process.Kill();
            }

            var driver = new EdgeDriver(options);
            driver.Manage().Window.Maximize();
            return driver;
        }

        public static FirefoxDriver StartFirefox()
        {
            var downloadDirectory = EnvironmentManager.Instance.GetNewDownloadDirectory();
            var options = new FirefoxOptions();
            options.AcceptInsecureCertificates = true;

#if !DEBUG
            options.AddArguments("--headless");
            //options.AddArguments("--height 1920");
            //options.AddArguments("--width 1080");
#endif

            options.SetPreference("browser.download.folderlist", 2);
            options.SetPreference("browser.helperApps.neverAsk.saveToDisk", "blob, application/pdf, text/csv, image/jpeg, image/png, image/gif, image/bmp, image/tiff");
            options.SetPreference("browser.download.dir", downloadDirectory);
            options.SetPreference("browser.download.manager.showWhenStarting", false);
            options.SetPreference("browser.download.useDownloadDir", true);
            options.SetPreference("pdfjs.disabled", true);  // disable the built-in PDF viewer

            options.AddAdditionalCapability("moz:webdriverClick", false, true);


            var driver = new FirefoxDriver(options);

#if DEBUG
            driver.Manage().Window.Maximize();
#else
            driver.Manage().Window.Size = new System.Drawing.Size(1920, 1080);
#endif

            downloadPaths[driver.GetHashCode()] = downloadDirectory;

            return driver;
        }

        public static ChromeDriver StartChrome(bool forceGuiMode = false)
        {
            var downloadDirectory = EnvironmentManager.Instance.GetNewDownloadDirectory();
            var options = new ChromeOptions();

#if !DEBUG
            if (!forceGuiMode)
            {
                options.AddArgument("headless");
                options.AddArgument("window-size=1920,1080"); // FHD
                options.AddArgument("disable-dev-tools");
            }
#endif

            // Start browser maximized
            options.AddArguments("start-maximized");
            options.AddArguments("allow-file-access-from-files");
            // chromeOptions.AddArguments("disable-web-security");
            options.AddArguments("--always-authorize-plugins=true");
            options.AddArguments("chrome.switches", "--disable-extensions");
            options.AddExcludedArgument("ignore-certifcate-errors");

            // Turn OFF 'save password?' popup
            options.AddUserProfilePreference("credentials_enable_service", false);
            options.AddUserProfilePreference("password_manager_enabled", false);

            //set download location
            options.AddUserProfilePreference("download.prompt_for_download", false);
            options.AddUserProfilePreference("download.directory_upgrade", true);
            options.AddUserProfilePreference("download.default_directory", downloadDirectory);

            // Use Chrome from development channel if installed
            var channels = new string[] { "Chrome Canary", "Chrome Dev", "Chrome Beta", };
            var binaryLocations = channels.Select(s => Path.Combine(ProgramFilesx86(), $@"Google\{s}\Application\chrome.exe"));
            var binaryLocation = binaryLocations.FirstOrDefault(s => File.Exists(s));
            if (binaryLocation != null)
            {
                options.BinaryLocation = binaryLocation;
            }

            var driver = new ChromeDriver(options);

            // TODO remove this when Google/Selenium fix Chrome file downloading in headless mode
            // see https://bugs.chromium.org/p/chromium/issues/detail?id=696481
            var chromeDevTools = new ChromeDevTools(driver);
            try
            {
                chromeDevTools.SetDownloadBehavior(ChromeDevTools.DownloadBehavior.Allow, downloadDirectory);
            }
            catch (TargetInvocationException) { }

            downloadPaths[driver.GetHashCode()] = downloadDirectory;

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

        private static Dictionary<int, string> downloadPaths = new Dictionary<int, string>();

        public static string GetDownloadPath(IWebDriver driver)
        {
            string path = null;
            downloadPaths.TryGetValue(driver.GetHashCode(), out path);
            return path;
        }
    }
}
