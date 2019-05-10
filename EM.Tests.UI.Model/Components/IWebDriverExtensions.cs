using OpenQA.Selenium;
using OpenQA.Selenium.Internal;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Support.Extensions;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web;
using EM.Tests.Core.Configuration;

namespace EM.Tests.UI.Model.Components
{
    /// <summary>
    /// WebDriver extensions for Opening URLs with additional parameters and define equivalency/matching with defined template
    /// </summary>
    public static class IWebDriverExtensions
    {
        /// <summary>
        /// Open combined URL in driver instance (base url provided by EnvironmentManager, additional path, fragment and query - as params)
        /// </summary>
        /// <param name="driver">Driver instance</param>
        /// <param name="path">Path to open</param>
        /// <param name="fragment">Fragment</param>
        /// <param name="query">Query</param>
        /// <returns></returns>
        public static IWebDriver Open(this IWebDriver driver, string path, string fragment = null, string query = null)
        {
            var url = EnvironmentManager.Instance.BaseUrl;
            var builder = new UriBuilder(url);
            if (!string.IsNullOrEmpty(path)) builder.Path = path;
            if (!string.IsNullOrEmpty(fragment)) builder.Fragment = fragment;
            if (!string.IsNullOrEmpty(query)) builder.Query = query;
            var uri = builder.Uri.ToString();
            driver.Navigate().GoToUrl(uri);
            return driver;
        }

        /// <summary>
        /// Open URL with defined fragment/query for participant portal, where PATH is usually defined 
        /// </summary>
        /// <param name="driver">Driver instance</param>
        /// <param name="path">Path to open</param>
        /// <param name="fragment">Fragment</param>
        /// <returns></returns>
        public static IWebDriver OpenPortal(this IWebDriver driver, string fragment, string path = "/sys/ParticipantPortal/Default.html")
        {
            var uriBuilder = new UriBuilder(driver.Url);
            var query = uriBuilder.Query;
            var parameters = HttpUtility.ParseQueryString(query);
            var suid = parameters["suid"];
            string q = (suid != null) ? "suid=" + suid : "";
            return driver.Open(path, fragment, q);
        }

        /// <summary>
        /// Open URL using a POST request
        /// </summary>
        /// <param name="driver">Driver instance</param>
        /// <param name="path">Path to open</param>
        /// <param name="data">Form data</param>
        /// <returns></returns>
        public static IWebDriver Post(this IWebDriver driver, string path, IDictionary<string, string> data)
        {
            var script = @"
                var url = arguments[0];
                var params = arguments[1];
                var form = document.createElement('form');
                form.setAttribute('method', 'post');
                form.setAttribute('action', url);

                for(var key in params) {
                    if(params.hasOwnProperty(key)) {
                        var hiddenField = document.createElement('input');
                        hiddenField.setAttribute('type', 'hidden');
                        hiddenField.setAttribute('name', key);
                        hiddenField.setAttribute('value', params[key]);
                        form.appendChild(hiddenField);
                    }
                }

                document.body.appendChild(form);
                form.submit();
            ";

            var url = new Uri(new Uri(EnvironmentManager.Instance.BaseUrl), path).ToString();
            driver.ExecuteJavaScript(script, url, data);

            return driver;
        }

        /// <summary>
        /// Indicates whether current browser path equals to specified value
        /// </summary>
        /// <param name="driver">An IWebDriver instance</param>
        /// <param name="expected">The path to compare</param>
        /// <returns></returns>
        public static bool CurrentPathEqualsTo(this IWebDriver driver, string expected)
        {
            var current = new UriBuilder(driver.Url).Path;
            return current.Equals(expected, StringComparison.InvariantCultureIgnoreCase);
        }

        /// <summary>
        /// Indicates whether the regular expression finds a match in current browser URL 
        /// </summary>
        /// <param name="driver">An IWebDriver instance</param>
        /// <param name="pattern"><see cref="Regex"/> pattern</param>
        /// <returns>true if the regex pattern finds a match; otherwise, false.</returns>
        public static bool CurrentPathMatches(this IWebDriver driver, string pattern)
        {
            var current = new UriBuilder(driver.Url).Path;
            return new Regex(pattern).IsMatch(current);
        }

        /// <summary>
        /// Indicates whether current browser fragment equals to specified value
        /// </summary>
        /// <param name="driver">An IWebDriver instance</param>
        /// <param name="expected">The fragment to compare</param>
        /// <returns></returns>
        public static bool CurrentFragmentEqualsTo(this IWebDriver driver, string expected)
        {
            var current = new UriBuilder(driver.Url).Fragment;
            if (current.StartsWith("#")) current = current.Substring(1);
            return current.Equals(expected, StringComparison.InvariantCultureIgnoreCase);
        }

        /// <summary>
        /// Indicates whether current browser fragment contains specified value
        /// </summary>
        /// <param name="driver">An IWebDriver instance</param>
        /// <param name="expected">The fragment to compare</param>
        /// <returns></returns>
        public static bool CurrentFragmentContains(this IWebDriver driver, string expected)
        {
            var current = new UriBuilder(driver.Url).Fragment;
            if (current.StartsWith("#")) current = current.Substring(1);
            return current.Contains(expected);
        }

        public static IReadOnlyCollection<IWebElement> FindElementsBySubText(this IWebDriver driver, string text)
        {
            var xpath = $"//*[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), '{text.ToLower()}')]";
            return driver.FindElements(By.XPath(xpath));
        }

        /// <summary>
        /// Loading state of the document.
        /// </summary>
        /// <param name="driver"></param>
        /// <returns>Can be one of following: loading, interactive, complete</returns>
        public static string GetReadyState(this IWebDriver driver)
        {
            return driver.ExecuteJavaScript<string>("return document.readyState");
        }

        public static IWebDriver ScrollToTop(this IWebDriver driver)
        {
            driver.ExecuteJavaScript("window.scrollTo(0, 0)");
            return driver;
        }

        public static IWebDriver ScrollToBottom(this IWebDriver driver)
        {
            driver.ExecuteJavaScript("window.scrollTo(0, document.body.scrollHeight)");
            return driver;
        }

        public static string GetBrowserNameAndVersion(this IWebDriver driver)
        {
            var result = new List<string>();
            var caps = ((RemoteWebDriver)driver.Unwrap()).Capabilities;
            if (caps.HasCapability(CapabilityType.BrowserName))
            {
                result.Add(caps.GetCapability(CapabilityType.BrowserName).ToString());
            }
            if (caps.HasCapability(CapabilityType.Version))
            {
                result.Add(caps.GetCapability(CapabilityType.Version).ToString());
            }
            else if (caps.HasCapability(CapabilityType.BrowserVersion))
            {
                result.Add(caps.GetCapability(CapabilityType.BrowserVersion).ToString());
            }
            return string.Join(" ", result);
        }

        public static IWebDriver Unwrap(this IWebDriver driver)
        {
            var wrapped = driver as IWrapsDriver;
            if (wrapped != null)
            {
                return wrapped.WrappedDriver.Unwrap();
            }
            return driver;
        }

        public static bool IsChrome(this IWebDriver driver)
        {
            return GetUserAgent(driver).Contains("Chrome");
        }

        public static bool IsFirefox(this IWebDriver driver)
        {
            return GetUserAgent(driver).Contains("Firefox");
        }

        public static bool IsMicrosoft(this IWebDriver driver)
        {
            string userAgent = GetUserAgent(driver);
            return userAgent.Contains("Edge") || userAgent.Contains("MSIE") || userAgent.Contains("Trident");
        }

        public static bool IsInternetExplorer(this IWebDriver driver)
        {
            string userAgent = GetUserAgent(driver);
            return userAgent.Contains("MSIE") || userAgent.Contains("Trident");
        }

        public static bool IsEdge(this IWebDriver driver)
        {
            return GetUserAgent(driver).Contains("Edge");
        }

        private static string GetUserAgent(this IWebDriver driver)
        {
            try
            {
                return driver.ExecuteJavaScript<string>("return navigator.userAgent;");
            }
            catch (Exception)
            {
                // Some drivers will only execute JS once a page has been loaded. Since those
                // drivers aren't Firefox or IE, we don't worry about that here.
                //
                // Non-javascript-enabled HtmlUnit throws an UnsupportedOperationException here.
                // Let's just ignore that.
                return "";
            }
        }
    }
}
