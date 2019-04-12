using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodsPurchasePeriodPurchases : BaseEmPage<OfferingPeriodsPurchasePeriodPurchases>
    {
        const string PATH_START = "/em/Administration/ESPPOfferingPeriods/Detail/";
        const string FRAGMENT_START = "/PurchasePeriods/";
        const string FRAGMENT_END = "/Purchases";

        public static class Column
        {
            public static readonly string Approved = "APPROVED";
            public static readonly string TotalContributions = "TOTAL CONTRIBUTIONS";
            public const string ParticipantId = "PARTICIPANT ID";
            public const string PurchasePrice = "PURCHASE PRICE";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Name, Using = "Purchases")]
        IWebElement purchases;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        public UiGrid Grid { get; }
        public OfferingPeriodsPurchasePeriodPurchasesActions Actions { get; }

        readonly ILoadableComponent parentPage;
        readonly int? offeringPeriodId;
        readonly int? purchasePeriodId;
        readonly string path;
        readonly string fragment;

        public OfferingPeriodsPurchasePeriodPurchases(IWebDriver driver)
            : this(driver, null, null, null) { }

        public OfferingPeriodsPurchasePeriodPurchases(IWebDriver driver, int? offeringPeriodIdId, int? purchasePeriodId, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.offeringPeriodId = offeringPeriodIdId;
            this.purchasePeriodId = purchasePeriodId;

            if (offeringPeriodIdId != null && purchasePeriodId != null)
            {
                this.path = $"{PATH_START}{offeringPeriodIdId}";
                this.fragment = $"{FRAGMENT_START}{purchasePeriodId}{FRAGMENT_END}";
            }

            Grid = new UiGrid(driver, gridContainer);
            Actions = new OfferingPeriodsPurchasePeriodPurchasesActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(purchases);

            if (offeringPeriodId.HasValue && offeringPeriodId.Value >= 0 && Ids[0] != offeringPeriodId)
            {
                UnableToLoadMessage = "[OfferingPeriodsPurchasePeriodProfile] Invalid offeringPeriodId";
                return false;
            }

            if (purchasePeriodId.HasValue && purchasePeriodId.Value >= 0 && Ids[1] != purchasePeriodId)
            {
                UnableToLoadMessage = "[OfferingPeriodsPurchasePeriodProfile] Invalid purchasePeriodId";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[OfferingPeriodsPurchasePeriodProfile] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && path != null && fragment != null)
            {
                parentPage.Load();
                driver.Open(path, fragment);
            }
            Grid.Load();
        }

    }
}
