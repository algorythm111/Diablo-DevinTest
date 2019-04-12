using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Portal2
{
    public class Portal2Dashboard : Portal2BasePage<Portal2Dashboard>
    {
        private static readonly string FRAGMENT = "/dashboard";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.TagName, Using = "app-dashboard")]
        private IWebElement appdashboard;

        [FindsBy(How = How.Id, Using = "modeler-fmv")]
        private IWebElement modelerFmv;

        [FindsBy(How = How.CssSelector, Using = "app-dashboard table")]
        private IWebElement table;

        [FindsBy(How = How.CssSelector, Using = ".nv-pie")]
        private IList<IWebElement> slices;

        [FindsBy(How = How.CssSelector, Using = "app-dashboard > .card:nth-child(1)")]
        private IWebElement appOverview;

        [FindsBy(How = How.TagName, Using = "app-tasks")]
        private IWebElement appTasks;

        [FindsBy(How = How.TagName, Using = "app-activity")]
        private IWebElement appActivity;

        [FindsBy(How = How.TagName, Using = "app-news")]
        private IWebElement appNews;

        [FindsBy(How = How.CssSelector, Using = "app-tasks .list-row")]
        private IList<IWebElement> tasks;

        [FindsBy(How = How.CssSelector, Using = "app-news .list-row")]
        private IList<IWebElement> news;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public Portal2Dashboard(IWebDriver driver) : this(driver, null) { }

        public Portal2Dashboard(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            ElementDisplayed(appdashboard);

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                Open(FRAGMENT);
            }
        }

        public bool ModelerFmvDisplayed => modelerFmv.IsDisplayed();
        public bool OverviewDisplayed => appOverview.IsDisplayed();
        public bool ActivityDisplayed => appActivity.IsDisplayed();
        public bool ActionsDisplyed => appTasks.IsDisplayed();
        public bool NewsDisplayed => appNews.IsDisplayed();

        public Table<Row> Table => new Table<Row>(table, driver);

        public IList<Row> Data
        {
            get
            {
                var rows = Table.Records;
                return rows.Take(rows.Count - 1).ToList();
            }
        }

        public IList<NvSlice> Slices => slices.Select(e => new NvSlice(e, driver)).ToList();

        public IList<Task> Tasks => tasks.Select(e => new Task(e, driver)).ToList();
        public IList<NewsMessage> News => news.Select(e => new NewsMessage(e, driver)).ToList();

        public class Row : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(1) > div")]
            private IWebElement color;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(2)")]
            private IWebElement itemName;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(3)")]
            private IWebElement share;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(4) > span")]
            private IWebElement estimatedValue;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(5)")]
            private IWebElement modeledValue;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(6)")]
            private IWebElement percent;

#pragma warning restore 649
            #endregion

            private static Regex colorRegex = new Regex(@"(?<=\()[0-9\s,]+(?=\))", RegexOptions.Compiled | RegexOptions.Singleline);

            private IWebElement container;

            public Row(IWebElement container, IWebDriver driver)
                : base(container)
            {
                this.container = container;
            }

            public string BackgroundColor => color.GetCssValue("background-color");
            public string ColorAsString => colorRegex.Match(BackgroundColor).Value;
            public Color Color => ColorTranslator.FromHtml(ColorAsString);
            public string Item => itemName.Value();
            public string ShareAsString => share.Value();
            public string EstimatedValueAsString => estimatedValue.Value();
            public string ModeledValueAsString => modeledValue.Value();
            public string PercentAsString => percent.Value();

            public decimal Share => decimal.Parse(ShareAsString);
            public decimal EstimatedValue => decimal.Parse(EstimatedValueAsString, NumberStyles.Currency);
            public decimal ModeledValue => decimal.Parse(ModeledValueAsString, NumberStyles.Currency);
            public decimal Percent => decimal.Parse(PercentAsString.Replace(CultureInfo.CurrentCulture.NumberFormat.PercentSymbol, ""));
        }

        public class NvSlice : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.TagName, Using = "path")]
            private IWebElement path;

#pragma warning restore 649
            #endregion

            private IWebElement container;
            private IWebDriver driver;

            public NvSlice(IWebElement container, IWebDriver driver)
                : base(container)
            {
                this.container = container;
                this.driver = driver;
            }

            public string Path => path.GetAttribute("d");
            public string FillAsString => container.GetAttribute("fill");
            public string StrokeAsString => container.GetAttribute("stroke");
            public Color Fill => ColorTranslator.FromHtml(FillAsString);
            public Color Stroke => ColorTranslator.FromHtml(StrokeAsString);

            public NvTooltip Hover()
            {
                //TODO
                new Actions(driver).MoveToElement(container).Perform();
                return new NvTooltip(driver);
            }
        }

        public class NvTooltip : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = ".legend-color-guide > div")]
            private IWebElement colorElement;

            [FindsBy(How = How.CssSelector, Using = ".nvtooltip .key")]
            private IWebElement key;

            [FindsBy(How = How.CssSelector, Using = ".nvtooltip .value")]
            private IWebElement value;

#pragma warning restore 649
            #endregion

            private IWebDriver driver;

            public NvTooltip(IWebDriver driver)
                : base(driver)
            {
                this.driver = driver;
            }

            public string Key => key.Value();
            public string Value => value.Value();
            public Color Color => colorElement.BackgroundColor();
        }

        public class Task : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "app-tasks .list-row > div:nth-child(1)")]
            private IWebElement description;

            [FindsBy(How = How.CssSelector, Using = "app-tasks .list-row > div:nth-child(2)")]
            private IWebElement action;

#pragma warning restore 649
            #endregion

            public Task(IWebElement container, IWebDriver driver)
                : base(container)
            {

            }

            public string Description => description.Value();
            public string ActionText => action.Value();
        }

        public class NewsMessage : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "h5")]
            private IWebElement date;

            [FindsBy(How = How.CssSelector, Using = "h6")]
            private IWebElement messageName;

            [FindsBy(How = How.CssSelector, Using = "p.dashboard-reminders-text")]
            private IWebElement message;

#pragma warning restore 649
            #endregion

            public NewsMessage(IWebElement container, IWebDriver driver)
                : base(container)
            {

            }

            public string DateAsString => date.Value();
            public string MessageName => messageName.Value();
            public string Message => message.Value();

            public DateTime Date => DateTime.Parse(DateAsString);
        }
    }
}