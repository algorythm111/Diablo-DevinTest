using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodsPurchasePeriodProfile : BaseEmPage<OfferingPeriodsPurchasePeriodProfile>
    {
        private const string PATH_START = "/em/Administration/ESPPOfferingPeriods/Detail/";
        private const string FRAGMENT_START = "/PurchasePeriods/";
        private const string FRAGMENT_END = "/Profile";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.save()']")]
        private IWebElement ctrlSave;

        // Purchase Period Profile
        [FindsBy(How = How.Id)]
        private IWebElement planName;

        [FindsBy(How = How.Id)]
        private IWebElement offeringPeriod;

        [FindsBy(How = How.Id)]
        private IWebElement purchasePeriodNumber;

        [FindsBy(How = How.Id)]
        private IWebElement beginDate;

        [FindsBy(How = How.Id)]
        private IWebElement endDate;

        [FindsBy(How = How.Id)]
        private IWebElement purchaseDate;

        [FindsBy(How = How.Id)]
        private IWebElement settleMentDate;

        [FindsBy(How = How.Id)]
        private IWebElement fairMarketValueAtGrant;

        [FindsBy(How = How.Id)]
        private IWebElement purchaseDateFMV;

        [FindsBy(How = How.Id)]
        private IWebElement aggPurchaseDateShareLimit;

        [FindsBy(How = How.Id)]
        private IWebElement purchaseDateShareLimit;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.loadedFMVatGrant()']")]
        private IWebElement loadedFMVatGrant;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.loadingPurchaseDateFMV()']")]
        private IWebElement loadingPurchaseDateFMV;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        private readonly int? offeringPeriodId;
        private readonly int? purchasePeriodId;
        private readonly string path;
        private readonly string fragment;

        public OfferingPeriodsPurchasePeriodProfile(IWebDriver driver)
            : this(driver, null, null, null) { }

        public OfferingPeriodsPurchasePeriodProfile(IWebDriver driver, int? offeringPeriodIdId, int? purchasePeriodId, ILoadableComponent parentPage)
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
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(aggPurchaseDateShareLimit);

            if (offeringPeriodId.HasValue && offeringPeriodId.Value >= 0 && OfferingPeriodId != offeringPeriodId.Value)
            {
                UnableToLoadMessage = "[OfferingPeriodsPurchasePeriodProfile] Invalid offeringPeriodId";
                return false;
            }

            if (purchasePeriodId.HasValue && purchasePeriodId.Value >= 0 && PurchasePeriodId != purchasePeriodId.Value)
            {
                UnableToLoadMessage = "[OfferingPeriodsPurchasePeriodProfile] Invalid purchasePeriodId";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[OfferingPeriodsPurchasePeriodProfile] Spinner is displayed";
                return false;
            }

            //if (DiabloHelper.HasPendingRequests(driver))
            //{
            //    UnableToLoadMessage = "[OfferingPeriodsPurchasePeriodProfile] HasPendingRequests";
            //    return false;
            //}

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && path != null && fragment != null)
            {
                parentPage.Load();
                driver.Open(path, fragment);
            }
        }

        public int OfferingPeriodId => Ids[0];
        public int PurchasePeriodId => Ids[1];

        public bool BeginDateReadOnly => beginDate.IsReadOnly();
        public bool EndDateReadOnly => endDate.IsReadOnly();
        public bool PurchaseDateReadOnly => purchaseDate.IsReadOnly();
        public bool SettlementDateReadOnly => settleMentDate.IsReadOnly();

        // Purchase Period Profile
        public string PlanName => planName.Value();
        public string OfferingPeriod => offeringPeriod.Value();
        public string PurchasePeriodNumber => purchasePeriodNumber.Value();
        public string BeginDate => beginDate.Value();
        public DateTime BeginDateAsDateTime => DiabloHelper.ParseDate(BeginDate);
        public string EndDate => endDate.Value();
        public DateTime EndDateAsDateTime => DiabloHelper.ParseDate(EndDate);
        public string PurchaseDate => purchaseDate.Value();
        public DateTime PurchaseDateAsDateTime => DiabloHelper.ParseDate(PurchaseDate);
        public string SettleMentDate => settleMentDate.Value();
        public DateTime SettleMentDateAsDateTime => DiabloHelper.ParseDate(SettleMentDate);
        public string FmvOnBeginDate => fairMarketValueAtGrant.Value();
        public string FmvOnPurchaseDate => purchaseDateFMV.Value();
        public string AggPurchaseDateShareLimit => aggPurchaseDateShareLimit.Value();
        public string PurchaseDateShareLimit => purchaseDateShareLimit.Value();

        public OfferingPeriodsPurchasePeriodProfile Save()
        {
            ctrlSave.Click();
            return new OfferingPeriodsPurchasePeriodProfile(driver).Load();
        }

        public OfferingPeriodsPurchasePeriodProfile LoadFmvOnBeginDate()
        {
            loadedFMVatGrant.Click();
            DiabloHelper.WaitForRefresh(driver);
            return this;
        }

        public OfferingPeriodsPurchasePeriodProfile LoadFmvOnPurchaseDate()
        {
            loadingPurchaseDateFMV.Click();
            DiabloHelper.WaitForRefresh(driver);
            return this;
        }
    }
}
