using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using System;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.OldPortal
{
    public abstract class BasePortalPage<T> : BasePage<T>
        where T : BasePortalPage<T>
    {
        private static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(60);
        private static readonly Regex suidRegex = new Regex(@"(?<=suid=)([0-9A-F]{32})", RegexOptions.Compiled | RegexOptions.Singleline);

        protected BasePortalPage(IWebDriver driver)
            : this(driver, null, LoadTimeout, null) { }

        protected BasePortalPage(IWebDriver driver, ISearchContext searchContext)
            : this(driver, searchContext, LoadTimeout, null) { }

        protected BasePortalPage(IWebDriver driver, string parentWindowHandle)
            : this(driver, null, LoadTimeout, parentWindowHandle) { }

        protected BasePortalPage(IWebDriver driver, TimeSpan timeout)
            : this(driver, null, timeout, null) { }

        protected BasePortalPage(IWebDriver driver, ISearchContext searchContext, TimeSpan timeout)
            : this(driver, searchContext, timeout, null) { }

        protected BasePortalPage(IWebDriver driver, TimeSpan timeout, string parentWindowHandle)
            : this(driver, null, timeout, parentWindowHandle) { }

        protected BasePortalPage(IWebDriver driver, ISearchContext searchContext, TimeSpan timeout, string parentWindowHandle)
            : base(driver, searchContext, timeout, parentWindowHandle)
        {
            NavBar = new PortalNavBar(driver);
        }

        public PortalNavBar NavBar { get; }

        public bool HasSUID => suidRegex.IsMatch(driver.Url);
        public string SUID => suidRegex.Match(driver.Url).Value;
    }
}
