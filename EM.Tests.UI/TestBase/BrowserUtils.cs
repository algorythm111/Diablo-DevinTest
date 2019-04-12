using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.IE;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.TestBase
{
    public static class BrowserUtils
    {
        private static readonly IDictionary<Browser, string[]> dictionary = new Dictionary<Browser, string[]>()
        {
            {Browser.Chrome, new [] {"Chrome", "Google", "Blink", "V8" } },
            {Browser.Firefox, new [] {"Firefox", "FF", "Mozilla", "Gecko", "Quantum", "SpiderMonkey" } },
            {Browser.Edge, new [] {"Edge", "Microsoft", "Chakra" } },
            {Browser.IE, new [] {"IE", "Internet", "Explorer", "Trident" } },
        };

        public static Browser FromString(string browserName)
        {
            var keyValue = dictionary
                .Where(x => x.Value.Any(s => browserName.IndexOf(s, StringComparison.OrdinalIgnoreCase) >= 0))
                .Select(x => (KeyValuePair<Browser, string[]>?)x)
                .FirstOrDefault();

            if (keyValue == null)
            {
                throw new ArgumentException($"Invalid browser name: {browserName}", nameof(browserName));
            }

            return keyValue.Value.Key;
        }

        public static Browser FromDriverType(Type driverType)
        {
            if (driverType == typeof(ChromeDriver)) return Browser.Chrome;
            else if (driverType == typeof(FirefoxDriver)) return Browser.Firefox;
            else if (driverType == typeof(InternetExplorerDriver)) return Browser.IE;
            else if (driverType == typeof(EdgeDriver)) return Browser.Edge;
            throw new NotSupportedException();
        }

        public static Type ToDriverType(this Browser browser)
        {
            switch (browser)
            {
                case Browser.Chrome: return typeof(ChromeDriver);
                case Browser.Firefox: return typeof(FirefoxDriver);
                case Browser.IE: return typeof(InternetExplorerDriver);
                case Browser.Edge: return typeof(EdgeDriver);
                default: throw new ArgumentException();
            }
        }
    }
}
