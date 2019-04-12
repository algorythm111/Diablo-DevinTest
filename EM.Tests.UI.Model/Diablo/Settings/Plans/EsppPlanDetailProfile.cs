using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans
{
    public class EsppPlanDetailProfile : BaseEmPage<EsppPlanDetailProfile>
    {
        private const string PATH_START = "/em/Settings/EsppPlans/Detail";
        private const string FRAGMENT = "/Profile";

        #region Elements
#pragma warning disable 649

        // Plan Profile
        [FindsBy(How = How.Id)]
        private IWebElement planName;

        [FindsBy(How = How.Id)]
        private IWebElement planNumber;

        [FindsBy(How = How.CssSelector, Using = "[model='ctrl.esppPlanService.esppPlanDetail.clientPlanID']")]
        private IWebElement clientPlaId;

        [FindsBy(How = How.Id)]
        private IWebElement effectiveOn;

        [FindsBy(How = How.Id)]
        private IWebElement expiresOn;

        [FindsBy(How = How.Id)]
        private IWebElement esppSecurityList;

        [FindsBy(How = How.Id)]
        private IWebElement qualified423Plan;

        [FindsBy(How = How.Id)]
        private IWebElement useCertentForEligibility;

        [FindsBy(How = How.Id)]
        private IWebElement offeringDuration;

        [FindsBy(How = How.Id)]
        private IWebElement unitsDay;

        [FindsBy(How = How.Id)]
        private IWebElement unitsMonth;

        [FindsBy(How = How.Id)]
        private IWebElement rollForwardEnrollments;


        // Purchase and Contribution Details
        [FindsBy(How = How.Id)]
        private IWebElement discountRate;

        [FindsBy(How = How.Id)]
        private IWebElement ppDuration;

        [FindsBy(How = How.Id)]
        private IWebElement priceBasisList;

        [FindsBy(How = How.Id)]
        private IWebElement grantDateDefinitionList;

        // ...

#pragma warning restore 649
        #endregion

        private readonly int? id;
        private readonly ILoadableComponent parentPage;
        private readonly string path;

        public EsppPlanDetailActions<EsppPlanDetailProfile> Actions { get; }

        public EsppPlanDetailProfile(IWebDriver driver)
            : this(driver, null, null) { }

        public EsppPlanDetailProfile(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.id = id;
            this.parentPage = parentPage;
            this.path = id >= 0 ? PATH_START + "/" + id : id != null ? PATH_START : null;

            Actions = new EsppPlanDetailActions<EsppPlanDetailProfile>(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.FragmentEqual(FRAGMENT);
            if (path != null)
            {
                this.PathEqual(path);
            }
            this.ElementDisplayed(planName);
            this.ElementDisplayed(planNumber);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[EsppPlanDetailProfile] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && path != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
        }

        public bool PurchasePeriodDurationFlagged => DiabloHelper.IsInvalid(ppDuration);
        public bool DiscountRateFlagged => DiabloHelper.IsInvalid(discountRate);

        public string PlanName => planName.Value();
        public string PlanNumber => planNumber.Value();
        public int PlanNumberAsInt => int.Parse(PlanNumber);
        public string ClientPlaId => clientPlaId.Value();
        public string EffectiveOn => effectiveOn.Value();
        public DateTime EffectiveOnAsDateTime => DiabloHelper.ParseDate(EffectiveOn);
        public string ExpiresOn => expiresOn.Value();
        public DateTime ExpiresOnAsDateTime => DiabloHelper.ParseDate(ExpiresOn);
        public string EsppSecurityList => esppSecurityList.Value();
        public string Qualified423Plan => qualified423Plan.Value();
        public string UseCertentForEligibility => useCertentForEligibility.Value();

        // Offering Details
        public string OfferingDuration => offeringDuration.Value();
        public int OfferingDurationAsInt => int.Parse(OfferingDuration);
        public string UnitsDay => unitsDay.Value();
        public string UnitsMonth => unitsMonth.Value();
        public string RollForwardEnrollments => rollForwardEnrollments.Value();

        // Purchase and Contribution Details
        public string DiscountRate => discountRate.Value();
        public decimal DiscountRateAsDecimal => decimal.Parse(DiscountRate);
        public string PpDuration => ppDuration.Value();
        public int PpDurationAsInt => int.Parse(PpDuration);
        public ESPPPurchasePriceBasis PurchasePriceBasis => priceBasisList.Value().GetValueFromDescription<ESPPPurchasePriceBasis>();
        public EsppPlanDetailProfile SelectPriceBasisList(string value) => EnterValue(priceBasisList, value);
        public EsppPlanDetailProfile SelectPriceBasisList(ESPPPurchasePriceBasis value) => EnterValue(priceBasisList, value.GetDescription());

        //Plan Profile

        public EsppPlanDetailProfile EnterPlanName(string value)
        {
            planName.Set(value);
            return this;
        }

        public EsppPlanDetailProfile EnterPlanNumber(string value)
        {
            planNumber.Set(value);
            return this;
        }

        public EsppPlanDetailProfile EnterPlanNumber(int value)
        {
            return EnterPlanNumber(value.ToString());
        }

        public EsppPlanDetailProfile SelectSecurity(string value)
        {
            esppSecurityList.Set(value);
            return this;
        }

        public EsppPlanDetailProfile EnterEffectiveOn(string value)
        {
            effectiveOn.Set(value);
            return this;
        }

        public EsppPlanDetailProfile EnterEffectiveOn(DateTime value)
        {
            return EnterEffectiveOn(DiabloHelper.Date(value));
        }

        public EsppPlanDetailProfile EnterexpiresOn(string value)
        {
            expiresOn.Set(value);
            return this;
        }

        public EsppPlanDetailProfile EnterExpiresOn(DateTime value)
        {
            return EnterexpiresOn(DiabloHelper.Date(value));
        }

        public EsppPlanDetailProfile SelectQualified423Plan(string value)
        {
            qualified423Plan.Set(value);
            return this;
        }

        public EsppPlanDetailProfile SelectQualified423Plan(char value)
        {
            new SelectElement(qualified423Plan).SelectByValue(value.ToString());
            return this;
        }

        // Offering Details

        public EsppPlanDetailProfile EnterOfferingDuration(string value)
        {
            offeringDuration.Set(value);
            return this;
        }

        public EsppPlanDetailProfile EnterOfferingDuration(int value)
        {
            return EnterOfferingDuration(value.ToString());
        }

        public EsppPlanDetailProfile SelectOfferingPeriodUnitsDay()
        {
            unitsDay.Click();
            return this;
        }

        public EsppPlanDetailProfile SelectOfferingPeriodUnitsMonth()
        {
            unitsMonth.Click();
            return this;
        }

        // Purchase and Contribution Details

        public EsppPlanDetailProfile EnterDiscountRate(string value)
        {
            discountRate.Set(value);
            return this;
        }

        public EsppPlanDetailProfile EnterDiscountRate(decimal value)
        {
            return EnterDiscountRate(value.ToString());
        }

        public EsppPlanDetailProfile EnterPurchasePeriodDuration(string value)
        {
            ppDuration.Set(value);
            return this;
        }

        public EsppPlanDetailProfile EnterPurchasePeriodDuration(int value)
        {
            return EnterPurchasePeriodDuration(value.ToString());
        }
    }
}
