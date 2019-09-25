using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Legacy.Exceptions;
using OpenQA.Selenium;
using System;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using System.Web;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Legacy
{
    public abstract class BaseLegacyPage<T> : BasePage<T>
        where T : BaseLegacyPage<T>
    {
        private static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(60);
        private static readonly Regex SuidRegex = new Regex(@"(?<=suid=)([0-9A-F]{32})", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public bool HasSUID => SuidRegex.IsMatch(driver.Url);
        public string SUID => SuidRegex.Match(driver.Url).Value;
        public LegacyNavBar NavBar { get; }

        protected BaseLegacyPage(IWebDriver driver)
            : this(driver, null, LoadTimeout, null) { }

        protected BaseLegacyPage(IWebDriver driver, ISearchContext searchContext)
            : this(driver, searchContext, LoadTimeout, null) { }

        protected BaseLegacyPage(IWebDriver driver, string parentWindowHandle)
            : this(driver, null, LoadTimeout, parentWindowHandle) { }

        protected BaseLegacyPage(IWebDriver driver, TimeSpan timeout)
            : this(driver, null, timeout, null) { }

        protected BaseLegacyPage(IWebDriver driver, ISearchContext searchContext, TimeSpan timeout)
            : this(driver, searchContext, timeout, null) { }

        protected BaseLegacyPage(IWebDriver driver, TimeSpan timeout, string parentWindowHandle)
            : this(driver, null, timeout, parentWindowHandle) { }

        protected BaseLegacyPage(IWebDriver driver, TimeSpan timeout, ILoadableComponent parentPage, string parentWindowHandle = null)
            : base(driver, null, timeout, parentPage, parentWindowHandle) { }

        protected BaseLegacyPage(IWebDriver driver, ISearchContext searchContext, TimeSpan timeout, string parentWindowHandle)
            : base(driver, searchContext, timeout, null, parentWindowHandle) { }

        protected BaseLegacyPage(IWebDriver driver, ISearchContext searchContext, TimeSpan timeout, ILoadableComponent parentPage = null, string parentWindowHandle = null)
            : base(driver, searchContext, timeout, parentPage, parentWindowHandle)
        {
            NavBar = new LegacyNavBar(driver);
        }

        protected override void HandleErrors()
        {
            if (new Uri(driver.Url).AbsolutePath == "/sys/sso/authfailed.aspx")
            {
                throw new AuthorizationFailedException();
            }
        }

        protected void Open(string path, NameValueCollection parameters = null)
        {
            var paramCollection = HttpUtility.ParseQueryString(String.Empty);

            if (parameters != null)
            {
                foreach (string key in parameters)
                {
                    paramCollection[key] = parameters[key];
                }
            }

            if (HasSUID)
            {
                paramCollection["suid"] = SUID;
            }

            driver.Open(path, null, paramCollection.ToString());
        }
    }
}
