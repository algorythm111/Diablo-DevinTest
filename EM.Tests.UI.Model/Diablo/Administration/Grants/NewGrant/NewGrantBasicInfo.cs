using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.Tests.Core.Extensions;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.NewGrant
{
    /// <summary>
    /// Administration - Grants - Actions - New Grant - Second Tab: 2. GRANT DETAILS (Basic Grant Info)
    /// https://beta.easiadmin.com/em/Administration/Grants/Detail#/Details
    /// </summary>
    public class NewGrantBasicInfo : BaseEmPage<NewGrantBasicInfo>
    {
        #region Elements
#pragma warning disable 649, 169

        // Back-Next buttons
        [FindsBy(How = How.XPath, Using = "//button[contains(@ng-click, 'previousStep()')]")]
        private IWebElement previousStep;

        [FindsBy(How = How.XPath, Using = "//button[contains(@ng-click, 'nextStep()')]")]
        private IWebElement nextStep;


        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newGrantDetailsForm']")]
        private IWebElement newGrantDetailsForm;

        // Basic Grant Info
        [FindsBy(How = How.Id)]
        private IWebElement grantType;

        [FindsBy(How = How.Id)]
        private IWebElement stockIncentivePlan;

        [FindsBy(How = How.Id)]
        private IWebElement grantDate;

        [FindsBy(How = How.Id)]
        private IWebElement vestingTemplate;

        [FindsBy(How = How.Id)]
        private IWebElement vestingDate;

        [FindsBy(How = How.Id)]
        private IWebElement accountingCreateDate;

        [FindsBy(How = How.Id)]
        private IWebElement awardLabels;

        [FindsBy(How = How.Id)]
        private IWebElement releaseAtTermination;

        [FindsBy(How = How.Id)]
        private IWebElement rdad;

        [FindsBy(How = How.Id)]
        private IWebElement grantPackageCode;

        [FindsBy(How = How.Id)]
        private IWebElement grantActionSetup;

        [FindsBy(How = How.Id)]
        private IWebElement specialInstructions;

        // Grant Details

        [FindsBy(How = How.XPath, Using = "//*[@ng-show='ctrl.grantService.grant.awardType']")]
        private IWebElement grantDetailsTitle;

        [FindsBy(How = How.Id)]
        private IWebElement sharesGranted;

        [FindsBy(How = How.Id)]
        private IWebElement grantPrice;

        [FindsBy(How = How.Id)]
        private IWebElement marketPriceAtAward;

        [FindsBy(How = How.Id, Using = "grantPrice")]
        [FindsBy(How = How.Id, Using = "marketPriceAtAward")]
        private IWebElement price;

        //[FindsBy(How = How.XPath, Using = "//*[@ng-click='ctrl.loadedMarketPrice()']")]
        //[FindsBy(How = How.XPath, Using = "//*[@ng-click='ctrl.loadMarketPriceClick()']")]
        [FindsBy(How = How.XPath, Using = "//*[@ng-click='ctrl.loadMarketPrice()']")]
        private IWebElement loadMarketPrice;

        [FindsBy(How = How.Id)]
        private IWebElement purchasePrice;

        [FindsBy(How = How.XPath, Using = "//label[@for='dcup']")]
        private IWebElement DeferCertificateUntilPurchaseLabel;

        [FindsBy(How = How.Id, Using = "rdad")]
        private IWebElement releaseDateAfterDeferral;

        [FindsBy(How = How.Id)]
        private IWebElement targetShares;

        [FindsBy(How = How.Id)]
        private IWebElement performanceTreatmentType;

        [FindsBy(How = How.Id)]
        private IWebElement performanceAwardType;

        // enabled when PerformanceAwardType = banking
        [FindsBy(How = How.Id)]
        private IWebElement performanceCycleForBanking;

        [FindsBy(How = How.Id)]
        private IWebElement metricName;

        [FindsBy(How = How.Id)]
        private IWebElement minimumPerformanceFactor;

        [FindsBy(How = How.Id)]
        private IWebElement maximumPerformanceFactor;

        [FindsBy(How = How.CssSelector, Using = "label[for='releaseAtTermination']")]
        private IWebElement ReleaseAtTerminationLabel;

#pragma warning restore 649, 169
        #endregion

        public NewGrantBasicInfo(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(newGrantDetailsForm);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[NewGrantBasicInfo] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            // Admin - Grants - New Crant - Select Participant - Grant Details
            // no-op
        }

        public AwardType GrantType => grantType.Value().GetValueFromDescription<AwardType>();
        public string StockIncentivePlan => stockIncentivePlan.Value();
        public string GrantDate => grantDate.Value();
        public DateTime GrantDateAsDateTime => DiabloHelper.ParseDate(GrantDate);
        public string VestingTemplate => vestingTemplate.Value();
        public IEnumerable<string> VestingTemplateOptions => new SelectElement(vestingTemplate).Options.Select(e => e.Text);
        public string VestingStartDate => vestingDate.Value();
        public DateTime VestingStartDateAsDateTime => DiabloHelper.ParseDate(VestingStartDate);
        public string AccountingCreateDate => accountingCreateDate.Value();
        public DateTime AccountingCreateDateAsDateTime => DiabloHelper.ParseDate(AccountingCreateDate);
        public string MarketPriceAtAward => marketPriceAtAward.Value();
        public string GrantPrice => grantPrice.Value();
        public string Price => price.Value();
        public decimal PriceAsDecimal => decimal.Parse(Price);
        public string SharesGranted => sharesGranted.Value();
        public decimal SharesGrantedAsDecimal => decimal.Parse(SharesGranted);
        public string ReleaseDateAfterDeferral => releaseDateAfterDeferral.Value();
        public DateTime ReleaseDateAfterDeferralAsDateTime => DiabloHelper.ParseDate(ReleaseDateAfterDeferral);

        public CheckboxElement ReleaseAtTermination => new CheckboxElement(releaseAtTermination);

        /// <summary>
        /// Select grant type by its text value from the dropdown
        /// </summary>
        public T SelectGrantType<T>()
            where T : NewGrantDetailsPageL<T>
        {
            var page = Activator.CreateInstance(typeof(T), driver);
            var grantDetails = page as T;
            if (grantDetails == null)
            {
                throw new ArgumentException();
            }

            var text = grantDetails.GetGrantType();
            new SelectElement(grantType).SelectByText(text);
            return grantDetails;
        }

        public NewGrantBasicInfo SelectGrantType(string grantType)
        {
            switch (grantType)
            {
                case "ISO": SelectIsoGrantType(); break;
                case "NQSO": SelectNqsoGrantType(); break;
                case "CSAR": SelectCsarGrantType(); break;
                case "SSAR": SelectSsarGrantType(); break;
                case "RSA": SelectRsaGrantType(); break;
                case "RSP": SelectRspGrantType(); break;
                case "RSU": SelectRsuGrantType(); break;
                case "CRSU": SelectCrsuGrantType(); break;
                case "PSS": SelectPssGrantType(); break;
                case "PSU": SelectPsuGrantType(); break;
                case "CPSU": SelectCpsuGrantType(); break;
                case "PNQ": SelectPnqGrantType(); break;
                default: throw new ArgumentException("Invalid grant type: " + grantType, nameof(grantType));
            }
            return this;
        }

        public NewGrantBasicInfo SelectGrantType(AwardType grantType)
        {
            switch (grantType)
            {
                case AwardType.ISO: SelectIsoGrantType(); break;
                case AwardType.NQSO: SelectNqsoGrantType(); break;
                case AwardType.CSAR: SelectCsarGrantType(); break;
                case AwardType.SSAR: SelectSsarGrantType(); break;
                case AwardType.RSA: SelectRsaGrantType(); break;
                case AwardType.RSP: SelectRspGrantType(); break;
                case AwardType.RSU: SelectRsuGrantType(); break;
                case AwardType.CRSU: SelectCrsuGrantType(); break;
                case AwardType.PSS: case AwardType.PSSB: case AwardType.PSSM: SelectPssGrantType(); break;
                case AwardType.PSU: case AwardType.PSUB: case AwardType.PSUM: SelectPsuGrantType(); break;
                case AwardType.CPSU: case AwardType.CPSUB: case AwardType.CPSUM: SelectCpsuGrantType(); break;
                case AwardType.PNQ: SelectPnqGrantType(); break;
                default: throw new ArgumentException("Invalid grant type: " + grantType.GetDescription(), nameof(grantType));
            }

            PerformanceAwardType performanceAwardType;
            switch (grantType)
            {
                case AwardType.ISO:
                case AwardType.NQSO:
                case AwardType.CSAR:
                case AwardType.SSAR:
                case AwardType.RSA:
                case AwardType.RSP:
                case AwardType.RSU:
                case AwardType.CRSU:
                case AwardType.PNQ:
                case AwardType.PSS:
                case AwardType.PSU:
                case AwardType.CPSU:
                    performanceAwardType = PerformanceAwardType.None;
                    break;
                case AwardType.PSSB:
                case AwardType.PSUB:
                case AwardType.CPSUB:
                    performanceAwardType = PerformanceAwardType.Banking;
                    break;
                case AwardType.PSSM:
                case AwardType.PSUM:
                case AwardType.CPSUM:
                    performanceAwardType = PerformanceAwardType.Multiplier;
                    break;
                default:
                    throw new ArgumentException("Invalid grant type: " + grantType.GetDescription(), nameof(grantType));
            }
            if (performanceAwardType != PerformanceAwardType.None)
                SelectPerformanceAwardType(performanceAwardType);

            return this;
        }

        public NewGrantIsoDetails SelectIsoGrantType()
        {
            return SelectGrantType<NewGrantIsoDetails>().Load();
        }

        public NewGrantNqsoDetails SelectNqsoGrantType()
        {
            return SelectGrantType<NewGrantNqsoDetails>().Load();
        }

        public NewGrantCsarDetails SelectCsarGrantType()
        {
            return SelectGrantType<NewGrantCsarDetails>().Load();
        }

        public NewGrantSsarDetails SelectSsarGrantType()
        {
            return SelectGrantType<NewGrantSsarDetails>().Load();
        }

        public NewGrantRsaDetails SelectRsaGrantType()
        {
            return SelectGrantType<NewGrantRsaDetails>().Load();
        }

        public NewGrantRspDetails SelectRspGrantType()
        {
            return SelectGrantType<NewGrantRspDetails>().Load();
        }

        public NewGrantRsuDetails SelectRsuGrantType()
        {
            return SelectGrantType<NewGrantRsuDetails>().Load();
        }

        public NewGrantCrsuDetails SelectCrsuGrantType()
        {
            return SelectGrantType<NewGrantCrsuDetails>().Load();
        }

        public NewGrantPssDetails SelectPssGrantType()
        {
            return SelectGrantType<NewGrantPssDetails>().Load();
        }

        public NewGrantPsuDetails SelectPsuGrantType()
        {
            return SelectGrantType<NewGrantPsuDetails>().Load();
        }

        public NewGrantCpsuDetails SelectCpsuGrantType()
        {
            return SelectGrantType<NewGrantCpsuDetails>().Load();
        }

        public NewGrantPnqDetails SelectPnqGrantType()
        {
            return SelectGrantType<NewGrantPnqDetails>().Load();
        }

        public void ClickBack()
        {
            log.Debug("Click Back");
            previousStep.Click();
        }

        private void ClickNext()
        {
            log.Debug("Click Next");
            nextStep.Click();
        }

        public Alert NextExpectingError()
        {
            ClickNext();
            return new Alert(driver).ExpectingError().Load();
        }

        public NewGrantConfirm Next()
        {
            ClickNext();
            return new NewGrantConfirm(driver).Load();
        }

        public NewGrantBasicInfo SelectPlan(string value)
        {
            new SelectElement(stockIncentivePlan).SelectByText(value);
            return this;
        }

        public NewGrantBasicInfo SelectPlan(int value)
        {
            new SelectElement(stockIncentivePlan).SelectByValue($"number:{value}");
            return this;
        }

        public NewGrantBasicInfo EnterGrantDate(string value)
        {
            grantDate.Set(value);
            return this;
        }

        public NewGrantBasicInfo EnterGrantDate(DateTime value)
        {
            return EnterGrantDate(DiabloHelper.Date(value));
        }

        public NewGrantBasicInfo SelectVestingTemplate(string value)
        {
            new SelectElement(vestingTemplate).SelectByText(value);
            return this;
        }

        public NewGrantBasicInfo SelectVestingTemplate(int value)
        {
            new SelectElement(vestingTemplate).SelectByValue($"number:{value}");
            return this;
        }

        public NewGrantBasicInfo SelectAnyVestingTemplate()
        {
            new SelectElement(vestingTemplate).SelectAny();
            return this;
        }

        public NewGrantBasicInfo EnterVestingStartDate(string value)
        {
            vestingDate.Set(value);
            return this;
        }

        public NewGrantBasicInfo EnterAccountingCreateDate(string value)
        {
            accountingCreateDate.Set(value);
            return this;
        }

        public NewGrantBasicInfo EnterAccountingCreateDate(DateTime value)
        {
            return EnterAccountingCreateDate(DiabloHelper.Date(value));
        }

        public NewGrantBasicInfo AddAwardLabel(string value)
        {
            new MultiSelectPopup(awardLabels).Load().SelectByText(value);
            return this;
        }

        public NewGrantBasicInfo EnterReleaseDateAfterDeferral(string value)
        {
            rdad.Set(value);
            return this;
        }

        // Field visibility
        public bool GrantTypeDisplayed => grantType.IsDisplayed();
        public bool StockIncentivePlanDisplayed => stockIncentivePlan.IsDisplayed();
        public bool GrantDateDisplayed => grantDate.IsDisplayed();
        public bool VestingTemplateDisplayed => vestingTemplate.IsDisplayed();
        public bool VestingDateDisplayed => vestingDate.IsDisplayed();
        public bool AccountingCreateDateDisplayed => accountingCreateDate.IsDisplayed();

        // Field valdation errors
        public bool GrantTypeFlagged => DiabloHelper.IsInvalid(grantType);
        public bool StockIncentivePlanFlagged => DiabloHelper.IsInvalid(stockIncentivePlan);
        public bool GrantDateFlagged => DiabloHelper.IsInvalid(grantDate);
        public bool VestingTemplateFlagged => DiabloHelper.IsInvalid(vestingTemplate);
        public bool VestingDateFlagged => DiabloHelper.IsInvalid(vestingDate);
        public bool AccountingCreateDateFlagged => DiabloHelper.IsInvalid(accountingCreateDate);

        public string GrantPackageCode
        {
            get { return grantPackageCode.Value(); }
            set { new SelectElement(grantPackageCode).SelectByText(value); }
        }

        public string GrantActionSetup
        {
            get { return grantActionSetup.Value(); }
            set { new SelectElement(grantActionSetup).SelectByText(value); }
        }

        public string SpecialInstructions
        {
            get { return specialInstructions.Value(); }
            set { new SelectElement(specialInstructions).SelectByText(value); }
        }

        public IReadOnlyCollection<string> GrantPackageCodes => grantPackageCode.Values();

        public NewGrantBasicInfo EnterSharesGranted(string value)
        {
            log.Debug($"NewGrantBasicInfo.EnterSharesGranted({value})");
            sharesGranted.Set(value);
            return this;
        }

        public NewGrantBasicInfo EnterSharesGranted(decimal value)
        {
            return EnterSharesGranted(value.ToString());
        }

        public NewGrantBasicInfo EnterGrantPrice(string value)
        {
            log.Debug($"NewGrantBasicInfo.EnterGrantPrice({value})");
            grantPrice.Set(value);
            return this;
        }

        public NewGrantBasicInfo EnterGrantPrice(decimal value)
        {
            return EnterGrantPrice(value.ToString());
        }

        public NewGrantBasicInfo EnterMarketPrice(string value)
        {
            log.Debug($"NewGrantBasicInfo.EnterMarketPrice({value})");
            marketPriceAtAward.Set(value);
            return this;
        }

        public NewGrantBasicInfo EnterMarketPrice(decimal value)
        {
            return EnterMarketPrice(value.ToString());
        }

        /// <summary>
        /// Enter Grant Price or Market Price At Award depending on grant type
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public NewGrantBasicInfo EnterPrice(string value)
        {
            log.Debug($"NewGrantBasicInfo.EnterPrice({value})");
            price.Set(value);
            return this;
        }

        public NewGrantBasicInfo EnterPrice(decimal value)
        {
            return EnterPrice(value.ToString());
        }


        public NewGrantBasicInfo SelectPerformanceTreatmentType(string value)
        {
            new SelectElement(performanceTreatmentType).SelectByText(value);
            return this;
        }

        public NewGrantBasicInfo SelectPerformanceTreatmentType(PerformanceTreatmentType value)
        {
            var str = (value == PerformanceTreatmentType.None) ? "?" : value.GetDescription();
            new SelectElement(performanceTreatmentType).SelectByValue($"string:{str}");
            return this;
        }

        public NewGrantBasicInfo SelectAnyPerformanceTreatmentType()
        {
            new SelectElement(performanceTreatmentType).SelectAny();
            return this;
        }

        public NewGrantBasicInfo SelectPerformanceAwardType(string value)
        {
            new SelectElement(performanceAwardType).SelectByText(value);
            return this;
        }

        public NewGrantBasicInfo SelectPerformanceAwardType(PerformanceAwardType value)
        {
            return SelectPerformanceAwardType(value.GetDescription());
        }


        public NewGrantBasicInfo SelectAnyPerformanceCycle()
        {
            new SelectElement(performanceCycleForBanking).SelectAny();
            return this;
        }

        public NewGrantBasicInfo SelectPerformanceCycle(string value)
        {
            new SelectElement(performanceCycleForBanking).SelectByText(value);
            return this;
        }


        public NewGrantBasicInfo EnterMetricName(string value)
        {
            metricName.Set(value);
            return this;
        }

        public NewGrantBasicInfo EnterMinimumPerfFactor(string value)
        {
            minimumPerformanceFactor.Set(value);
            return this;
        }

        public NewGrantBasicInfo EnterMinimumPerfFactor(decimal value)
        {
            return EnterMinimumPerfFactor(value.ToString());
        }

        public NewGrantBasicInfo EnterMaximumPerfFactor(string value)
        {
            maximumPerformanceFactor.Set(value);
            return this;
        }

        public NewGrantBasicInfo EnterMaximumPerfFactor(decimal value)
        {
            return EnterMaximumPerfFactor(value.ToString());
        }

        public decimal LoadMarketPrice()
        {
            loadMarketPrice.Click();
            System.Threading.Thread.Sleep(100);
            loadMarketPrice.WaitDisplayed(60);
            return PriceAsDecimal;
        }

        public NewGrantBasicInfo FillGrantDetails(
            AwardType awardType,
            decimal sharesGranted = 100,
            decimal grantPriceOrMarketPrice = 1,
            string cycleScheduleName = null,
            PerformanceTreatmentType performanceTreatmentType = PerformanceTreatmentType.Market,
            string metric = "metric")
        {
            EnterSharesGranted(sharesGranted);

            if (awardType.IsOptionGrant())
                EnterGrantPrice(grantPriceOrMarketPrice);
            else
                EnterMarketPrice(grantPriceOrMarketPrice);
            if (awardType.IsPerformance())
            {
                SelectPerformanceTreatmentType(performanceTreatmentType);
                if (awardType != AwardType.PNQ)
                    SelectPerformanceAwardType(awardType.GetPerformanceAwardType());
                if (awardType.IsBankingModel())
                    SelectPerformanceCycle(cycleScheduleName);
                else
                    EnterMetricName(metric);
            }

            return this;
        }
    }
}
