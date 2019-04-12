using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs
{
    public class ParticipantDetailsTax : BaseEmPage<ParticipantDetailsTax>
    {
        private const string PATH = "/em/Administration/Participants/Detail/{id}";
        private const string PATH_REGEXP = "/em/Administration/Participants/Detail/[\\d]+";
        private const string FRAGMENT = "/Tax";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement taxyear;

        [FindsBy(How = How.Id)]
        private IWebElement taxitemlist;

        [FindsBy(How = How.Id)]
        private IWebElement ytdamount;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.setTaxWithholding()']")]
        private IWebElement setTaxWithholding;

        [FindsBy(How = How.XPath, Using = "//div[contains(@class, 'ui-grid-render-container-body')]//div[contains(@class, 'ui-grid-row')]")]
        private IList<IWebElement> itemElements;

#pragma warning restore 649
        #endregion

        private string id;
        private ILoadableComponent parentPage;

        public ParticipantDetailsActions Actions { get; }

        public ParticipantDetailsTax(IWebDriver driver, string id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.id = id;
            this.parentPage = parentPage;

            Actions = new ParticipantDetailsActions(driver);
        }


        protected override bool EvaluateLoadedStatus()
        {
            if (getPath() != null && !driver.CurrentPathEqualsTo(getPath()))
            {
                UnableToLoadMessage = "invalid path";
                return false;
            }
            else if (!driver.CurrentPathMatches(PATH_REGEXP))
            {
                UnableToLoadMessage = "path does not match regexp";
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "invalid fragment";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && getPath() != null)
            {
                parentPage.Load();
                driver.Open(getPath(), FRAGMENT);
            }
        }

        private string getPath()
        {
            if (!string.IsNullOrEmpty(id))
            {
                return PATH.Replace("{id}", id);
            }
            return null;
        }

        public ParticipantDetailsTax EnterTaxYear(string value)
        {
            taxyear.Set(value);
            return this;
        }

        public ParticipantDetailsTax EnterTaxYear(int value)
        {
            return EnterTaxYear(value.ToString());
        }

        public ParticipantDetailsTax SelectTaxItem(string value)
        {
            taxitemlist.Set(value);
            return this;
        }

        public IReadOnlyList<string> TaxItems => taxitemlist.Values();

        public ParticipantDetailsTax EnterYtdAmount(string value)
        {
            ytdamount.Set(value);
            return this;
        }

        public ParticipantDetailsTax EnterYtdAmount(int value)
        {
            return EnterYtdAmount(value.ToString());
        }

        protected void ClickAdd()
        {
            setTaxWithholding.Click();
        }

        /// <summary>
        /// Click on Add button and wait until a success <see cref="Alert"/> appears
        /// </summary>
        /// <returns></returns>
        public ParticipantDetailsTax Add()
        {
            ClickAdd();
            new Alert(driver).ExpectingSucccess("Tax Withholding item not saved").Load();
            return this;
        }

        public ParticipantDetailsTax Add(int year, string taxItem, int ytdAmount)
        {
            EnterTaxYear(year);
            SelectTaxItem(taxItem);
            EnterYtdAmount(ytdAmount);
            return Add();
        }

        public IReadOnlyList<Item> TaxWithholdings
        {
            get { return itemElements.Select(e => new Item(e)).ToList().AsReadOnly(); }
        }

        public Item GetItem(string name)
        {
            var item = TaxWithholdings.FirstOrDefault(t => t.TaxItem.Equals(name));
            if (item == null) throw new InvalidOperationException("No such Tax Withholding Item: " + name);
            return item;
        }

        public class Item : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(1)[role='gridcell']")]
            private IWebElement taxYear;

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(2)[role='gridcell']")]
            private IWebElement taxItem;

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(3)[role='gridcell']")]
            private IWebElement ytdAmount;

#pragma warning restore 649
            #endregion

            private ISearchContext context;

            public Item(ISearchContext context)
                : base(context)
            {
                this.context = context;
            }

            public string TaxYear => taxYear.Value();
            public int TaxYearAsInt => int.Parse(TaxYear);
            public string TaxItem => taxItem.Value();
            public string YtdAmount => ytdAmount.Value();
            public decimal YtdAmountAsDecimal => decimal.Parse(YtdAmount);
        }

        public ParticipantDetailsTax Add(int year, string taxItem, decimal amount)
        {
            EnterTaxYear(year.ToString());
            SelectTaxItem(taxItem);
            EnterYtdAmount(amount.ToString());
            return Add();
        }
    }
}
