using EM.BusinessLogic.Companies.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodsDetailsProfile : BaseEmPage<OfferingPeriodsDetailsProfile>
    {
        private const string PATH = "/em/Administration/ESPPOfferingPeriods/Detail/";
        private const string FRAGMENT = "/Profile";

        #region Elements
#pragma warning disable 649
        // Offering Period Profile
        [FindsBy(How = How.Id)]
        private IWebElement optionPlanList;

        [FindsBy(How = How.Id)]
        private IWebElement offeringPeriodNumber;

        [FindsBy(How = How.Id)]
        private IWebElement status;

        [FindsBy(How = How.Id)]
        private IWebElement activeEnrolled;

        [FindsBy(How = How.Id)]
        private IWebElement beginDate;

        [FindsBy(How = How.Id)]
        private IWebElement endDate;

        [FindsBy(How = How.Id)]
        private IWebElement offeringPeriodDuration;

        [FindsBy(How = How.Id)]
        private IWebElement fmvOnBeginDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.loadedFMVatGrant()']")]
        private IWebElement loadedFMVatGrant;

        [FindsBy(How = How.Id)]
        private IWebElement rollForwardEnrollments;

        [FindsBy(How = How.Id)]
        private IWebElement useCertentForEligibility;

        [FindsBy(How = How.Id)]
        private IWebElement offeringPeriodCode1;

        [FindsBy(How = How.Id)]
        private IWebElement offeringPeriodCode2;

        [FindsBy(How = How.Id)]
        private IWebElement subscriptionAgreement;


        // Purchase and Contribution Details
        [FindsBy(How = How.Id)]
        private IWebElement discountRate;

        [FindsBy(How = How.Id)]
        private IWebElement purchasePeriodDuration;

        [FindsBy(How = How.Id)]
        private IWebElement terminationContribTreatment;

        [FindsBy(How = How.Id)]
        private IWebElement offeringShareLimit;

        [FindsBy(How = How.Id)]
        private IWebElement purchaseShareLimit;

        [FindsBy(How = How.Id)]
        private IWebElement purchaseTotalCashContribLimit;

        [FindsBy(How = How.Id)]
        private IWebElement singleCashContribLimit;

        [FindsBy(How = How.Id)]
        private IWebElement purchaseAggregateShareLimit;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        private readonly string path;
        private readonly int? id;

        public OfferingPeriodsActions<OfferingPeriodsDetailsProfile> Actions { get; }

        public OfferingPeriodsDetailsProfile(IWebDriver driver) : this(driver, null, null) { }

        public OfferingPeriodsDetailsProfile(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.id = id;
            this.path = id == null ? PATH : PATH + id;

            Actions = new OfferingPeriodsActions<OfferingPeriodsDetailsProfile>(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathContains(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(optionPlanList);

            if (id.HasValue && id.Value >= 0 && id.Value != Id)
            {
                UnableToLoadMessage = "[OfferingPeriodsDetailsProfile] Invalid id";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[OfferingPeriodsDetailsProfile] Spinner is displayed";
                return false;
            }

            if (DiabloHelper.HasPendingRequests(driver))
            {
                UnableToLoadMessage = "[OfferingPeriodsDetailsProfile] HasPendingRequests";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && id != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
        }

        // Offering Period Profile
        public string Plan => optionPlanList.Value();
        public IReadOnlyList<string> Plans => optionPlanList.Values();
        public string OfferingPeriodNumber => offeringPeriodNumber.Value();
        public string Status => status.Value();
        public string BeginDate => beginDate.Value();
        public DateTime BeginDateAsDateTime => DiabloHelper.ParseDate(BeginDate);
        public string EndDate => endDate.Value();
        public DateFormatEnum BeginDateFormat => DiabloHelper.GetDateFormat(beginDate);
        public DateFormatEnum EndDateFormat => DiabloHelper.GetDateFormat(endDate);
        public string OfferingPeriodDuration => offeringPeriodDuration.Value();
        public decimal OfferingPeriodDurationAsDecimal => decimal.Parse(OfferingPeriodDuration);
        public string FmvOnBeginDate => fmvOnBeginDate.Value();
        public decimal FmvOnBeginDateAsDecimal => decimal.Parse(FmvOnBeginDate);
        public CheckboxElement RollForwardEnrollment => new CheckboxElement(rollForwardEnrollments);
        public CheckboxElement UseCertentForEligibility => new CheckboxElement(useCertentForEligibility);
        public string OfferingPeriodCode1 => offeringPeriodCode1.Value();
        public string OfferingPeriodCode2 => offeringPeriodCode2.Value();
        public string SubscriptionAgreement => subscriptionAgreement.Value();

        // Purchase and Contribution Details
        public string DiscountRate => discountRate.Value();
        public string PurchasePeriodDuration => purchasePeriodDuration.Value();
        public decimal PurchasePeriodDurationAsDecimal => decimal.Parse(PurchasePeriodDuration);
        public string TerminationContribTreatment => terminationContribTreatment.Value();
        public string OfferingShareLimit => offeringShareLimit.Value();
        public string PurchaseShareLimit => purchaseShareLimit.Value();
        public string PurchaseTotalCashContribLimit => purchaseTotalCashContribLimit.Value();
        public string SngleCashContribLimit => singleCashContribLimit.Value();
        public string PurchaseAggregateShareLimit => purchaseAggregateShareLimit.Value();


        public OfferingPeriodsDetailsProfile SelectPlan(string value)
        {
            optionPlanList.Set(value);
            return this;
        }

        public OfferingPeriodsDetailsProfile SelectOfferingPeriodNumber(string value)
        {
            offeringPeriodNumber.Set(value);
            return this;
        }

        public OfferingPeriodsDetailsProfile EnterBeginDate(string value)
        {
            beginDate.Set(value);
            return this;
        }

        public OfferingPeriodsDetailsProfile EnterBeginDate(DateTime value)
        {
            return EnterBeginDate(DiabloHelper.Date(value));
        }

        public OfferingPeriodsDetailsProfile EnterEndDate(string value)
        {
            endDate.Set(value);
            return this;
        }

        public OfferingPeriodsDetailsProfile EnterOfferingPeriodCode1(string value)
        {
            offeringPeriodCode1.Set(value);
            return this;
        }

        public OfferingPeriodsDetailsProfile EnterOfferingPeriodCode2(string value)
        {
            offeringPeriodCode2.Set(value);
            return this;
        }

        public OfferingPeriodsDetailsProfile SelectSubscriptionAgreement(string value)
        {
            subscriptionAgreement.Set(value);
            return this;
        }
    }
}
