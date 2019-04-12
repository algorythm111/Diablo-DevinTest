using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs
{
    public class SecurityDetailSplits : BaseEmPage<SecurityDetailSplits>
    {
        private const string PATH_START = "/em/Settings/Securities/Detail";
        private const string FRAGMENT = "/Splits";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-form='splitsForm']")]
        private IWebElement splitsForm;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.requestNewSplit()']")]
        private IWebElement requestNew;

        // List items
        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'securityDetail.stockSplits')]")]
        private IList<IWebElement> stockSplits;

#pragma warning restore 649
        #endregion

        private string path;
        private int? id;
        private ILoadableComponent parentPage;

        public SecurityDetailSplits(IWebDriver driver)
            : this(driver, null, null) { }

        /// <summary>
        /// Settings > Securities > Security Detail > Splits tab
        /// </summary>
        public SecurityDetailSplits(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.id = id;
            this.parentPage = parentPage;

            if (id.HasValue) this.path = id >= 0 ? $"{PATH_START}/{id}" : PATH_START;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && path != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(splitsForm);
            if (path != null) this.PathEqual(path);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = $"[{GetType().Name}] Spinner is displayed";
                return false;
            }

            return true;
        }

        public bool RequestNewButtonDisplayed => requestNew.IsDisplayed();

        public SplitDetailsModal RequestNew()
        {
            requestNew.Click();
            return new SplitDetailsModal(driver).Load();
        }

        public IReadOnlyList<Item> Items => stockSplits.Select(e => new Item(e, driver)).ToList().AsReadOnly();

        public class Item : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.Name, Using = "authorizationDate")]
            private IWebElement authorizationDate;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='split.conversionFactorPostSplit']")]
            private IWebElement postSplit;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='split.conversionFactorPreSplit']")]
            private IWebElement preSplit;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='split.splitType']")]
            private IWebElement splitType;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='split.approvedForProcessing']")]
            private IWebElement approvedForProcessingCheckbox;

            [FindsBy(How = How.XPath, Using = "//label[contains(@for, 'approvedForProcessing')]")]
            private IWebElement approvedForProcessingLabel;

            [FindsBy(How = How.CssSelector, Using = "[ng-value^='split.processingBeginDate']")]
            private IWebElement processingBeginDate;

            [FindsBy(How = How.CssSelector, Using = "[ng-value^='split.processingEndDate']")]
            private IWebElement processingEndDate;

            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.editSplit(split, $index)']")]
            private IWebElement edit;

            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteSplit($index)']")]
            private IWebElement delete;

#pragma warning restore 649
            #endregion

            private IWebDriver driver;
            private IWebElement container;

            public Item(IWebElement container, IWebDriver driver)
                : base(container)
            {
                this.container = container;
                this.driver = driver;
            }

            public string RecordDateValue => authorizationDate.Value();
            public DateTime RecordDate => DiabloHelper.ParseDate(RecordDateValue);
            public string PostSplitValue => postSplit.Value();
            public decimal PostSplit => decimal.Parse(PostSplitValue);
            public string PreSplitValue => preSplit.Value();
            public decimal PreSplit => decimal.Parse(PreSplitValue);
            public string SplitTypeValue => splitType.Value();
            public bool IsApprovedForProcessingSelected => approvedForProcessingCheckbox.Selected;
            public string ProcessingStartValue => processingBeginDate.Value();
            public string ProcessingEndValue => processingEndDate.Value();

            public Item EnterDate(string value)
            {
                authorizationDate.Set(value);
                return this;
            }

            public Item EnterPostPlit(string value)
            {
                postSplit.Set(value);
                return this;
            }

            public Item EnterPreSplit(string value)
            {
                preSplit.Set(value);
                return this;
            }

            private void SetApprovedForProcessingSelected(bool selected)
            {
                if (IsApprovedForProcessingSelected != selected)
                {
                    approvedForProcessingLabel.Click();
                }
            }

            public Item SelectApprovedForProcessing()
            {
                SetApprovedForProcessingSelected(true);
                return this;
            }

            public Item DeselectApprovedForProcessing()
            {
                SetApprovedForProcessingSelected(false);
                return this;
            }

            public SplitDetailsModal Edit()
            {
                edit.Click();
                return new SplitDetailsModal(driver).Load();
            }

            public void ClickDelete()
            {
                delete.Click();
            }
        }
    }
}
