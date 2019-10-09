using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Components
{
    public abstract class BaseEmPage<T> : BasePage<T>
        where T : BaseEmPage<T>
    {
        private static readonly TimeSpan DefaultLoadTimeout = TimeSpan.FromSeconds(60);
        protected virtual string UrlIdRegexPattern => @"(?<=/)(\d|\d{5,})(?=([/#].*)?$)";
        private Lazy<Regex> UrlIdRegex => new Lazy<Regex>(() => new Regex(UrlIdRegexPattern, RegexOptions.Compiled));

        public NavBar NavBar { get; }
        public TitleBar TitleBar { get; }

        protected BaseEmPage(IWebDriver driver, TimeSpan timeout, ILoadableComponent parentPage = null, string parentWindowHandle = null)
            : this(driver, null, timeout, parentPage, parentWindowHandle) { }

        protected BaseEmPage(IWebDriver driver, ILoadableComponent parentPage = null, string parentWindowHandle = null)
            : this(driver, null, DefaultLoadTimeout, parentPage, parentWindowHandle) { }

        protected BaseEmPage(IWebDriver driver, string parentWindowHandle)
            : this(driver, null, DefaultLoadTimeout, null, parentWindowHandle) { }

        protected BaseEmPage(IWebDriver driver, TimeSpan timeout, string parentWindowHandle)
            : this(driver, null, timeout, null, parentWindowHandle) { }

        protected BaseEmPage(IWebDriver driver, ISearchContext searchContext, TimeSpan timeout, string parentWindowHandle)
            : this(driver, searchContext, timeout, null, parentWindowHandle) { }

        protected BaseEmPage(IWebDriver driver, ISearchContext searchContext, TimeSpan timeout, ILoadableComponent parentPage = null, string parentWindowHandle = null)
            : base(driver, searchContext, timeout, parentPage, parentWindowHandle)
        {
            NavBar = new NavBar(driver);
            TitleBar = new TitleBar(driver);
        }

        public Size BodySize => bodyElement.Size;

        public bool HasUrlId => UrlIdRegex.Value.IsMatch(driver.Url);
        public string IdAsString => UrlIdRegex.Value.Match(driver.Url).Value;
        public int Id => int.Parse(IdAsString);
        public IList<int> Ids => UrlIdRegex.Value.Matches(driver.Url).Cast<Match>().Select(m => int.Parse(m.Value)).ToList();

        public IList<IWebElement> PasswordElements => passwordElements;
        public IList<IWebElement> InputElements => inputElements;
        public IList<IWebElement> LabelElements => labelElements;
        public IList<IWebElement> ButtonElements => buttonElements;

        protected T EnterValue(IWebElement element, string value)
        {
            element.Set(value);
            return (T)this;
        }

        //public T EnterValue(IWebElement element, Enum value)
        //{
        //    element.Set(value.GetDescription());
        //    return (T)this;
        //}

        protected decimal GetDecimal(IWebElement element)
        {
            return decimal.Parse(element.Value(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands);
        }

        protected decimal? GetNullableDecimal(IWebElement element)
        {
            return element.Value() == "" ? (decimal?)null : GetDecimal(element);
        }

        protected T EnterDecimal(IWebElement element, decimal value)
        {
            return EnterValue(element, value.ToString("F"));
        }

        protected DateTime GetDate(IWebElement element)
        {
            return DiabloHelper.ParseDate(element.Value());
        }

        protected DateTime? GetNullableDate(IWebElement element)
        {
            string value = element.Value();
            return value == "" ? (DateTime?)null : DiabloHelper.ParseDate(value);
        }

        protected T EnterDate(IWebElement element, DateTime? value)
        {
            return EnterValue(element, value == null ? "" : DiabloHelper.Date(value.Value));
        }

        protected bool GetCheckBoxSelected(IWebElement element)
        {
            return new CheckboxElement(element).Selected;
        }

        protected T SetCheckBoxSelected(IWebElement element, bool value)
        {
            new CheckboxElement(element).SetSelect(value);
            return (T)this;
        }

        /// <summary>
        /// Gets a value indicating whether the component is fully loaded.
        /// </summary>
        /// <remarks>
        /// When the component is loaded, this property will return true or false depending on
        /// the execution of <see cref="EvaluateLoadedStatus"/> to indicate the not loaded state.
        /// </remarks>
        protected override bool IsLoaded
        {
            get
            {
                bool isLoaded = false;
                try
                {
                    isLoaded = this.EvaluateLoadedStatus();

                    if (isLoaded && driver.HasPendingRequests())
                    {
                        SetUnableToLoadMessage("HasPendingRequests");
                        return false;
                    }
                }
                catch (WebDriverException)
                {
                    return false;
                }
                catch (TargetInvocationException e) when (e.InnerException is WebDriverException)
                {
                    return false;
                }

                return isLoaded;
            }
        }

        /// <summary>
        /// Checks for well known error cases, which would mean that loading has finished, but an error
        /// condition was seen.
        /// </summary>
        /// <remarks>
        /// This method should be overridden so that expected errors can be automatically handled.
        /// </remarks>
        protected override void HandleErrors()
        {
            if (driver != null)
            {
                var errorPage = new ErrorPage(driver, null);
                if (errorPage.IsLoaded)
                {
                    throw new UnexpectedErrorException(errorPage.Header);
                }
            }
        }

        protected void EnsureSpinnerInactive()
        {
            if (DiabloHelper.IsSpinnerDisplayed(searchContext))
            {
                SetUnableToLoadMessageAndThrow("Spinner is displayed");
            }
        }

        #region Elements
#pragma warning disable 649
        [FindsBy(How = How.TagName, Using = "body")]
        private IWebElement bodyElement;

        [FindsBy(How = How.CssSelector, Using = "input[type='password']")]
        private IList<IWebElement> passwordElements;

        [FindsBy(How = How.CssSelector, Using = "input")]
        private IList<IWebElement> inputElements;

        [FindsBy(How = How.CssSelector, Using = "label")]
        private IList<IWebElement> labelElements;

        [FindsBy(How = How.CssSelector, Using = "button")]
        private IList<IWebElement> buttonElements;

#pragma warning restore 649
        #endregion
    }
}
