using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Portal2
{
    public class Table<T> : BaseComponent, ITable<T> where T : BaseComponent
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "thead th")]
        private IList<IWebElement> headers;

        [FindsBy(How = How.CssSelector, Using = "tbody tr")]
        private IList<IWebElement> records;

#pragma warning restore 649
        #endregion

        private readonly IWebDriver driver;

        public Table(IWebElement element, IWebDriver driver)
            : base(element)
        {
            this.driver = driver;
        }

        public IReadOnlyList<Header> Headers => headers.Select(e => new Header(e)).ToList();
        public IReadOnlyList<T> Records => records.Select(e => (T)Activator.CreateInstance(typeof(T), e, driver)).ToList();
    }

    public interface ITable<out T>
    {
        IReadOnlyList<Header> Headers { get; }
        IReadOnlyList<T> Records { get; }
    }

    public class Header : BaseComponent
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "span")]
        private IWebElement span;

#pragma warning restore 649
        #endregion

        private IWebElement element;

        public Header(IWebElement element) : base(element)
        {
            this.element = element;
        }

        public string SortClass => span.GetAttribute("class");
        public string SortHeader => element.GetAttribute("tablesortheader");
        public string Text => element.Value();

        public bool IsSorted => !string.IsNullOrEmpty(SortClass);
        public bool IsSortedAscending => SortClass == "table-sort-ascent";
        public bool IsSortedDescending => SortClass == "table-sort-descent";

        public Header SortAscending()
        {
            if (!IsSortedAscending)
            {
                element.Click();
            }
            return this;
        }

        public Header SortDescending()
        {
            if (!IsSorted)
            {
                element.Click();
                element.Click();
            }
            else if (IsSortedAscending)
            {
                element.Click();
            }

            return this;
        }
    }
}

