using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Reflection;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Components
{
    /// <summary>
    /// Extensions for 'page objects', used when page is loaded:
    /// 1) similar functionality to IWebDriver extensions for path/fragment matching 
    /// 2) similar to IWebElement extensions ElementDisplayed/Attached
    /// 3) UnableToLoadMessage message update
    /// </summary>
    public static class LoadableComponentExtensions
    {
        /// <summary>
        /// Check path equivalence
        /// </summary>
        /// <param name="page"></param>
        /// <param name="driver"></param>
        /// <param name="expectedPath"></param>
        public static void PathEqual(this ILoadableComponent page, IWebDriver driver, string expectedPath)
        {
            var actualUrl = driver.Url;
            var actualPath = new UriBuilder(actualUrl).Path;
            if (!actualPath.Equals(expectedPath, StringComparison.InvariantCultureIgnoreCase))
            {
                SetMessage(page, "Invalid path", $"Expected: {expectedPath}", $"Actual:   {actualPath}", $"URL:      {actualUrl}");
                throw new WebDriverException();
            }
        }

        /// <summary>
        /// Check matching path with template
        /// </summary>
        /// <param name="page"></param>
        /// <param name="driver"></param>
        /// <param name="pattern"></param>
        public static void PathMatch(this ILoadableComponent page, IWebDriver driver, string pattern)
        {
            var actualUrl = driver.Url;
            var actualPath = new UriBuilder(actualUrl).Path;
            if (!new Regex(pattern).IsMatch(actualPath))
            {
                SetMessage(page, "Invalid path", $"Pattern:  {pattern}", $"Actual:   {actualPath}", $"URL:      {actualUrl}");
                throw new WebDriverException();
            }
        }

        public static void PathContains(this ILoadableComponent page, IWebDriver driver, string pathSubstring)
        {
            var actualUrl = driver.Url;
            var actualPath = new UriBuilder(actualUrl).Path;
            if (actualPath.IndexOf(pathSubstring, StringComparison.InvariantCultureIgnoreCase) < 0)
            {
                SetMessage(page, "Invalid path", $"Expected: {pathSubstring}", $"Actual:   {actualPath}", $"URL:      {actualUrl}");
                throw new WebDriverException();
            }
        }

        /// <summary>
        /// Check fragment equivalence
        /// </summary>
        /// <param name="page"></param>
        /// <param name="driver"></param>
        /// <param name="expectedFragment"></param>
        public static void FragmentEqual(this ILoadableComponent page, IWebDriver driver, string expectedFragment)
        {
            var actualUrl = driver.Url;
            var actualFragment = new UriBuilder(actualUrl).Fragment;
            if (actualFragment.StartsWith("#")) actualFragment = actualFragment.Substring(1);
            if (!actualFragment.Equals(expectedFragment, StringComparison.InvariantCultureIgnoreCase))
            {
                SetMessage(page, "Invalid fragment", $"Expected: {expectedFragment}", $"Actual:   {actualFragment}", $"URL:      {actualUrl}");
                throw new WebDriverException();
            }
        }

        public static void FragmentMatch(this ILoadableComponent page, IWebDriver driver, string pattern)
        {
            var actualUrl = driver.Url;
            var actualFragment = new UriBuilder(actualUrl).Fragment;
            if (actualFragment.StartsWith("#")) actualFragment = actualFragment.Substring(1);
            if (!new Regex(pattern).IsMatch(actualFragment))
            {
                SetMessage(page, "Invalid fragment", $"Pattern:  {pattern}", $"Actual:   {actualFragment}", $"URL:      {actualUrl}");
                throw new WebDriverException();
            }
        }

        /// <summary>
        /// Check that fragment matching with template
        /// </summary>
        /// <param name="page"></param>
        /// <param name="driver"></param>
        /// <param name="fragmentSubstring"></param>
        public static void FragmentContains(this ILoadableComponent page, IWebDriver driver, string fragmentSubstring)
        {
            var actualUrl = driver.Url;
            var actualFragment = new UriBuilder(actualUrl).Fragment;
            if (actualFragment.IndexOf(fragmentSubstring, StringComparison.InvariantCultureIgnoreCase) < 0)
            {
                SetMessage(page, "Invalid fragment", $"Expected: {fragmentSubstring}", $"Actual:   {actualFragment}", $"URL:      {actualUrl}");
                throw new WebDriverException();
            }
        }

        /// <summary>
        /// Page extension, verified element presentance at page (used for page is loaded verification)
        /// </summary>
        /// <param name="page"></param>
        /// <param name="element"></param>
        public static void ElementDisplayed(this ILoadableComponent page, IWebElement element)
        {
            try
            {
                if (!element.Displayed)
                {
                    SetMessage(page, "Element not displayed");
                    throw new WebDriverException();
                }
            }
            catch (Exception e)
            {
                if (e is NotFoundException || e is StaleElementReferenceException || e is TargetInvocationException)
                {
                    SetMessage(page, e.Message);
                    throw new WebDriverException();
                }
                throw;
            }
        }

        public static void ElementAttached(this ILoadableComponent page, IWebElement element)
        {
            try
            {
                if (element.Enabled) { };
                return;
            }
            catch (Exception e)
            {
                if (e is NotFoundException || e is StaleElementReferenceException || e is TargetInvocationException)
                {
                    SetMessage(page, e.Message);
                    throw new WebDriverException();
                }
                throw;
            }
        }

        /// <summary>
        /// Update UnableToLoadMessage message
        /// </summary>
        /// <param name="page"></param>
        /// <param name="message"></param>
        /// <param name="submessages"></param>
        static void SetMessage(ILoadableComponent page, string message, params string[] submessages)
        {
            var newLine = System.Environment.NewLine;
            var indent = new String(' ', 4);
            var msg = $"[{page.GetType().Name}] {message}{newLine}{indent}{string.Join(newLine + indent, submessages)}";

            PropertyInfo propertyInfo = page.GetType().GetProperty("UnableToLoadMessage");
            propertyInfo.SetValue(page, Convert.ChangeType(msg, propertyInfo.PropertyType), null);
        }
    }
}
