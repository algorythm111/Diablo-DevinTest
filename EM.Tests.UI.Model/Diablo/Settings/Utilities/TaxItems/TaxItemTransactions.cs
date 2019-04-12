using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems
{
    public class TaxItemTransactions : BaseEmPage<TaxItemTransactions>
    {
        const string PATH = "/em/Settings/Utilities/Index";
        const string FRAGMENT = "/TaxItems/Transactions";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "div.master-item")]
        IList<IWebElement> transactionTypes;

        [FindsBy(How = How.CssSelector, Using = "div.detail-item")]
        IList<IWebElement> taxItems;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveTransactions()']")]
        IWebElement saveTransactions;

        [FindsBy(How = How.Id)]
        IWebElement selectAll;



#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;

        public TaxItemTransactions(IWebDriver driver)
            : this(driver, null) { }

        public TaxItemTransactions(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[TaxItemTransactions] Spinner is displayed";
                return false;
            }

            if (!TransactionTypesAsStrings.Any())
            {
                UnableToLoadMessage = "[TaxItemTransactions] !TransactionTypesAsStrings.Any()";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        public IReadOnlyCollection<string> TransactionTypesAsStrings => transactionTypes.Select(e => e.GetNodeText()).ToList().AsReadOnly();

        public IReadOnlyCollection<TransactionType> TransactionTypes => TransactionTypesAsStrings.Select(s => s.GetValueFromDescription<TransactionType>()).ToList().AsReadOnly();

        public TaxItemTransactions SelectTransactionType(TransactionType type)
        {
            var desc = type.GetDescription();
            var item = transactionTypes.FirstOrDefault(e => e.GetNodeText().Equals(desc));            
            if (item == null) throw new InvalidOperationException("No such TransactionType");
            item.ScrollIntoView();
            item.Click();
            return this;
        }

        public CheckboxElement SelectAll => new CheckboxElement(selectAll);

        public TaxItemTransactions SelectTaxItem(string taxName)
        {
            var item = taxItems.FirstOrDefault(e => e.Text.Split(new[] { " - " }, StringSplitOptions.None)[0].Equals(taxName));
            if (item == null) throw new InvalidOperationException("No such TaxItem");
            new CheckboxElement(item).Select();
            return this;
        }

        void ClickSaveTransactions()
        {
            saveTransactions.ScrollToCenter().Click();
        }

        public TaxItemTransactions SaveTransactions()
        {
            ClickSaveTransactions();
            new Alert(driver).ExpectingSucccess("Transactions not saved").Load();
            return new TaxItemTransactions(driver).Load();
        }

        public IReadOnlyList<Item> Items => taxItems.Select(e => new Item(e)).ToList().AsReadOnly();

        public class Item
        {
            private IWebElement container;

            public Item(IWebElement container)
            {
                this.container = container;
            }

            public string Label => new CheckboxElement(container).LabelText;

            public Item Select()
            {
                new CheckboxElement(container).Select();
                return this;
            }

            public Item Deselect()
            {
                new CheckboxElement(container).Deselect();
                return this;
            }

            public bool Selected => new CheckboxElement(container).Selected;
        }
    }
}
