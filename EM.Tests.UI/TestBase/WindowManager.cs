using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Internal;
using OpenQA.Selenium.Support.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace EM.Tests.UI.TestBase
{
    public class WindowManager
    {
        private readonly IWebDriver driver;
        private readonly ChromeDevTools devTools;
        private readonly List<string> base64EncodedScreenshots;
        private IReadOnlyCollection<string> windowHandles;
        private string currentWindowHandle;

        private ScreenshotImageFormat? _screenshotImageFormat;
        private int? _quality;

        public WindowManager(IWebDriver driver)
        {
            this.driver = driver;

            var chromeDriver = Unwrap<ChromeDriver>(driver);
            if (chromeDriver != null)
            {
                devTools = new ChromeDevTools(chromeDriver);
            }

            base64EncodedScreenshots = new List<string>();
            ScreenshotImageFormat = ScreenshotImageFormat.Png;
        }

        public bool TakeFullSizeScreenshots { get; set; }

        public ScreenshotImageFormat ScreenshotImageFormat
        {
            get { return _screenshotImageFormat.Value; }
            set { _screenshotImageFormat = value; }
        }

        public int Quality
        {
            get { return _quality.Value; }
            set { _quality = value; }
        }

        public void RememberWindows()
        {
            currentWindowHandle = driver.CurrentWindowHandle;
            windowHandles = driver.WindowHandles;
        }

        public void RestoreWindows(bool captureScreenshots)
        {
            foreach (var windowHandle in driver.WindowHandles.Reverse())
            {
                driver.SwitchTo().Window(windowHandle);
                if (captureScreenshots)
                {
                    CaptureScreenshot();
                }
                if (!windowHandles.Contains(windowHandle))
                {
                    driver.Close();
                }
            }
            driver.SwitchTo().Window(currentWindowHandle);
        }

        public IReadOnlyCollection<string> SaveScreenshots(string fileNameMask)
        {
            var returnedFileNames = new List<string>();

            for (int i = 0; i < base64EncodedScreenshots.Count; i++)
            {
                var extension = i > 0 ? $"w{i}.{_screenshotImageFormat}" : $"{_screenshotImageFormat}";
                var fileName = Path.ChangeExtension(fileNameMask, extension);
                SaveScreenshot(base64EncodedScreenshots[i], fileName);
                base64EncodedScreenshots.RemoveAt(i);
                returnedFileNames.Add(fileName);
            }

            return returnedFileNames.AsReadOnly();
        }

        private void SaveScreenshot(string base64EncodedScreenshot, string fileName)
        {
            if (devTools == null)
            {
                new Screenshot(base64EncodedScreenshot).SaveAsFile(fileName, ScreenshotImageFormat);
            }
            else
            {
                byte[] byteArray = Convert.FromBase64String(base64EncodedScreenshot);
                using (MemoryStream imageStream = new MemoryStream(byteArray))
                {
                    using (FileStream fileStream = new FileStream(fileName, FileMode.Create))
                    {
                        imageStream.WriteTo(fileStream);
                    }
                }
            }
        }

        private void CaptureScreenshot()
        {
            string screenshot = null;
            if (devTools == null || !TakeFullSizeScreenshots)
            {
                screenshot = driver.TakeScreenshot().AsBase64EncodedString;
            }
            else
            {
                var imgFormat = ToDevToolsImageFormat(ScreenshotImageFormat);
                screenshot = devTools.CaptureFullSizeScreenshot(imgFormat, _quality).Data;
            }

            base64EncodedScreenshots.Add(screenshot);
        }

        private static ChromeDevTools.ImageFormat ToDevToolsImageFormat(ScreenshotImageFormat format)
        {
            ChromeDevTools.ImageFormat returnedFormat = ChromeDevTools.ImageFormat.Png;
            switch (format)
            {
                case ScreenshotImageFormat.Jpeg:
                    returnedFormat = ChromeDevTools.ImageFormat.Jpeg;
                    break;
            }
            return returnedFormat;
        }

        public static T Unwrap<T>(object driver)
        {
            if (driver is T)
            {
                return (T)driver;
            }

            var wrapped = driver as IWrapsDriver;
            if (wrapped != null)
            {
                return Unwrap<T>(wrapped.WrappedDriver);
            }
            return default(T);
        }
    }
}
