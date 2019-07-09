using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs
{
    public class HistoricalItems : Modal<HistoricalItems>
    {

#pragma warning disable 649

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'item in ctrl.historicalItems')]/div")]
        private IList<IWebElement> historicalItems;

#pragma warning restore 649

        public HistoricalItems(IWebDriver driver)
            : base(driver)
        {
        }

        /// <summary>
        /// Click on Save button and wait until modal is closed
        /// </summary>
        public void Save()
        {
            ClickSave();
        }

        public Alert ClickSaveExpectingAlert()
        {
            return base.ClickSaveExpectingAlert();
        }

        /// <summary>
        /// Click on Close button and wait until modal is closed
        /// </summary>
        public void Cancel()
        {
            ClickCancel();
        }

        public IReadOnlyList<Item> Items => historicalItems.Select(e => new Item(e)).ToList().AsReadOnly();

        public class Item : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "select[ng-model='item.value']")]
            [FindsBy(How = How.CssSelector, Using = "input[ng-model='item.value']")]
            private IWebElement itemValue;

            [FindsBy(How = How.CssSelector, Using = "input[type='checkbox']")]
            private IWebElement itemCheckbox;

            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.delete(item)']")]
            private IWebElement deleteButton;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, '-asof-')]")]
            private IWebElement asOf;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'STATUS-')]")]
            private IWebElement status;

#pragma warning restore 649
            #endregion

            private IWebElement container;

            public Item(IWebElement container)
                : base(container)
            {
                this.container = container;
            }

            public bool StatusEnabled => status.IsEnabled();
            public bool AsOfEnabled => asOf.IsEnabled();
            public bool DeleteEnabled => deleteButton.Enabled;

            public string Status => status.Value();
            public string AsOf => asOf.Value();
            public DateTime AsOfAsDateTime => DiabloHelper.ParseDate(AsOf);

            public string ItemValue => itemValue.Value();
            public decimal ItemValueAsDecimal => decimal.Parse(ItemValue);
            public CheckboxElement ItemCheckbox => new CheckboxElement(itemCheckbox);

            public Item SelectStatus(string value)
            {
                status.Set(value);
                return this;
            }

            public Item SetItemValue(string value)
            {
                itemValue.Set(value);
                return this;
            }

            public Item EnterAsOf(string value)
            {
                asOf.Set(value);
                return this;
            }

            public Item EnterAsOf(DateTime value)
            {
                return EnterAsOf(DiabloHelper.Date(value));
            }

            public void Delete()
            {
                deleteButton.ClickOnceReady();
            }
        }
    }
}
