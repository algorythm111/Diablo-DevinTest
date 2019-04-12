using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class NewPurchaseModal : Modal<NewPurchaseModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement purchaseDate;

        [FindsBy(How = How.Id)]
        IWebElement settlementDate;

        [FindsBy(How = How.Id)]
        IWebElement purchasePrice;

#pragma warning restore 649
        #endregion

        public NewPurchaseModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(purchaseDate);
            this.ElementDisplayed(purchasePrice);

            return base.EvaluateLoadedStatus();
        }

        public string PurchaseDate => purchaseDate.Value();
        public string SettlementDate => settlementDate.Value();
        public string PurchasePrice => purchasePrice.Value();
        public decimal PurchasePriceAsDecimal => GetDecimal(purchasePrice);

        public NewPurchaseModal EnterPurchaseDate(string value)
        {
            purchaseDate.Set(value);
            return this;
        }

        public NewPurchaseModal EnterPurchaseDate(DateTime value)
        {
            return EnterPurchaseDate(DiabloHelper.Date(value));
        }

        public NewPurchaseModal EnterSettlementDate(string value)
        {
            settlementDate.Set(value);
            return this;
        }

        public NewPurchaseModal EnterSettlementDate(DateTime value)
        {
            return EnterSettlementDate(DiabloHelper.Date(value));
        }

        public NewPurchaseModal EnterPurchasePrice(string value)
        {
            purchasePrice.Set(value);
            return this;
        }

        public NewPurchaseModal EnterPurchasePrice(decimal value)
        {
            return EnterPurchasePrice(value.ToString());
        }

        public OfferingPeriodsPurchasePeriodPurchases Preview()
        {
            ClickSave();
            return new OfferingPeriodsPurchasePeriodPurchases(driver).Load();
        }

        public OfferingPeriodsPurchasePeriodPurchases Preview(DateTime purchaseDate, DateTime settlementDate, decimal purchasePrice)
        {
            EnterPurchaseDate(purchaseDate);
            EnterSettlementDate(settlementDate);
            EnterPurchasePrice(purchasePrice);
            return Preview();
        }

        public OfferingPeriodsPurchasePeriodPurchases Cancel()
        {
            ClickCancel();
            return new OfferingPeriodsPurchasePeriodPurchases(driver).Load();
        }
    }
}
