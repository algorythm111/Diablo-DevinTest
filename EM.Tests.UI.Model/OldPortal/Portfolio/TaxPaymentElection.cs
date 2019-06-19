using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Model.Components;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.OldPortal.Portfolio
{
    public class TaxPaymentElection : BaseEmPage<TaxPaymentElection>
    {
        const string FRAGMENT_REGEX = @"/grants/tax-election/\d+/r/.+";
        const string FRAGMENT = "/grants/tax-election/{id}/r/";

        readonly string id;
        readonly ILoadableComponent parentPage;

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "div.txt-page-title")]
        IWebElement pageTitle;

        [FindsBy(How = How.CssSelector, Using = ".panelgrid-container td:nth-child(1) > .table-condensed tr:nth-child(1) > td:nth-child(2)")]
        IWebElement grantNumber;

        [FindsBy(How = How.Name)]
        IWebElement payMethod;

        [FindsBy(How = How.CssSelector, Using = "button.btn-default")]
        IWebElement cancelButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='submitElection()']")]
        IWebElement submitButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='reviewTax()']")]
        IWebElement reviewTax;

#pragma warning restore 649
        #endregion

        public TaxPaymentElection(IWebDriver driver)
            : this(driver, null, null) { }

        public TaxPaymentElection(IWebDriver driver, string id, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.id = id;
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PortalHelper.PortalPath);
            this.FragmentMatch(FRAGMENT_REGEX);
            this.ElementDisplayed(pageTitle);
            this.ElementDisplayed(grantNumber);

            if (pageTitle.Text != "Restricted Award Tax Payment Election")
            {
                UnableToLoadMessage = "[Portal TaxPaymentElection] Title not loaded";
                return false;
            }
            if (getFragment() != null && !driver.CurrentFragmentContains(getFragment()))
            {
                UnableToLoadMessage = "[Portal TaxPaymentElection] invalid fragment";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.OpenPortal(getFragment());
            }
        }

        public string GrantNumber => grantNumber.Value();

        private string getFragment()
        {
            if (!string.IsNullOrEmpty(id))
            {
                return FRAGMENT.Replace("{id}", id);
            }
            return null;
        }

        public IReadOnlyList<TaxPaymentMethod> TaxMethods => new SelectElement(payMethod).Options.Select(o => o.Text.GetValueFromDescription<TaxPaymentMethod>()).ToList();

        public TaxPaymentElection SelectTaxMethod(string method)
        {
            new SelectElement(payMethod).SelectByText(method);
            return this;
        }

        public TaxPaymentElection SelectTaxMethod(TaxPaymentMethod value)
        {
            return SelectTaxMethod(value.GetDescription());
        }

        public PortfolioPage Cancel()
        {
            cancelButton.Click();
            return new PortfolioPage(driver, null).Load();
        }

        public PortfolioPage Submit()
        {
            submitButton.Click();
            return new PortfolioPage(driver, null).Load();
        }

        // Actually - opened modal window, PageObject not done for it
        public void ReviewTaxClick()
        {
            reviewTax.Click();
            //return new PortfolioPage(driver, null).Load();
        }
    }
}
