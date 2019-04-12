using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.PageObjects;
using System.Globalization;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Details
{
    public class TaxEntry : BaseComponent
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "div.col-sm-2:nth-child(1) input")]
        IWebElement taxItem;

        [FindsBy(How = How.CssSelector, Using = "div.col-sm-2:nth-child(2) input")]
        IWebElement appliesTo;

        [FindsBy(How = How.CssSelector, Using = "div.col-sm-2:nth-child(3) input")]
        IWebElement rateAmount;

        [FindsBy(How = How.CssSelector, Using = "input[ng-model='taxItem.annualSalaryLimit']")]
        IWebElement anualSalaryLimit;

        [FindsBy(How = How.CssSelector, Using = "input[ng-model='taxItem.additionalTax']")]
        IWebElement additionalTax;

        [FindsBy(How = How.CssSelector, Using = "input[ng-model='taxItem.cost']")]
        IWebElement cost;

        [FindsBy(How = How.CssSelector, Using = ".transactions-delete-tax-btn")]
        IWebElement deleteButton;

#pragma warning restore 649
        #endregion

        IWebElement element;
        IWebDriver driver;

        /// <summary>
        /// Tax Items
        /// </summary>
        /// <param name="element">Containing element</param>
        public TaxEntry(IWebElement element) : base(element)
        {
#pragma warning disable CS0618 // Type or member is obsolete
            PageFactory.InitElements(element, this);
#pragma warning restore CS0618 // Type or member is obsolete

            this.element = element;
            this.driver = element.GetDriver();
        }

        public string Item => taxItem.Value();
        public string AppliesTo => appliesTo.Value();
        public string RateAmount => rateAmount.Value();
        public decimal RateAmountAsDecimal => decimal.Parse(RateAmount.Replace("%", ""));
        public string AnualSalaryLimit => anualSalaryLimit.Value();
        public string AdditionalTax => additionalTax.Value();
        public decimal AdditionalTaxAsDecimal => decimal.Parse(AdditionalTax);

        public string Cost
        {
            get
            {
                var v = cost.Value();
                log.Debug("TaxEntry.Cost = " + v);
                return v;
            }
        }

        public decimal CostAsDecimal => decimal.Parse(Cost, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);

        public void ClickDelete()
        {
            log.Debug("TaxEntry.Delete()");
            deleteButton.ScrollToCenter().Click();

            /*
            new Actions(driver).MoveToElement(deleteButton).Perform();
            new Actions(driver).Click(deleteButton).Perform();
            */

            Alert.WaitSpinning(driver);
            DiabloHelper.WaitForDiabloSpinner(driver);
        }

        public TransactionDetails Delete()
        {
            ClickDelete();
            Alert.WaitSpinning(driver);
            DiabloHelper.WaitForUniversalSpinner(driver);
            new Alert(driver).ExpectingSucccess().Load();
            return new TransactionDetails(driver).Load();
        }

        public TaxEntry Focus()
        {
            //driver.ScrollToTop();
            element.ScrollToCenter();
            return this;
        }
    }
}
