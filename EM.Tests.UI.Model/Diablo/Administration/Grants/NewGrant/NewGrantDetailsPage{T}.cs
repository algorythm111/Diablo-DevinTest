using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using System.Threading;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.NewGrant
{
    /// <summary>
    /// Administration - Grants - Actions - New Grant - Second Tab: 2. GRANT DETAILS (XXX Grant Details)
    /// https://beta.easiadmin.com/em/Administration/Grants/Detail#/Details
    /// </summary>
    public abstract class NewGrantDetailsPageL<T> : BaseEmPage<T>
        where T : NewGrantDetailsPageL<T>
    {
        private static readonly string PATH = "/em/Administration/Grants/Detail";
        private static readonly string FRAGMENT = "/Details";

#pragma warning disable 649

        [FindsBy(How = How.XPath, Using = "//*[@ng-show='ctrl.grantService.grant.awardType']")]
        private IWebElement GrantDetailsTitle;

        [FindsBy(How = How.Id)]
        private IWebElement sharesGranted;

        [FindsBy(How = How.Id)]
        private IWebElement grantPrice;

        [FindsBy(How = How.Id)]
        private IWebElement marketPriceAtAward;

        //[FindsBy(How = How.XPath, Using = "//*[@ng-click='ctrl.loadMarketPriceClick()']")]
        [FindsBy(How = How.XPath, Using = "//*[@ng-click='ctrl.loadMarketPrice()']")]
        private IWebElement LoadMarketPrice;

        [FindsBy(How = How.Id)]
        private IWebElement purchasePrice;

        [FindsBy(How = How.XPath, Using = "//label[@for='dcup']")]
        private IWebElement DeferCertificateUntilPurchaseLabel;

        [FindsBy(How = How.Id, Using = "rdad")]
        private IWebElement releaseDateAfterDeferral;

        [FindsBy(How = How.XPath, Using = "//*[@id='releaseAtTermination']/..")]
        private IWebElement releaseAtTermination;

        [FindsBy(How = How.Id)]
        private IWebElement targetShares;

        [FindsBy(How = How.Id)]
        private IWebElement performanceTreatmentType;

        [FindsBy(How = How.Id)]
        private IWebElement performanceAwardType;

        [FindsBy(How = How.Id)]
        private IWebElement vestingTemplate;

        // enabled when PerformanceAwardType = banking
        [FindsBy(How = How.Id)]
        private IWebElement performanceCycleForBanking;

        [FindsBy(How = How.Id)]
        private IWebElement metricName;

        [FindsBy(How = How.Id)]
        private IWebElement minimumPerformanceFactor;

        [FindsBy(How = How.Id)]
        private IWebElement maximumPerformanceFactor;

        [FindsBy(How = How.Id)]
        private IWebElement awardLabels;

        [FindsBy(How = How.Id)]
        private IWebElement grantPackageCode;

        [FindsBy(How = How.Id)]
        private IWebElement grantActionSetup;

        [FindsBy(How = How.Id)]
        private IWebElement specialInstructions;

        [FindsBy(How = How.Id, Using = "awardLabels")]
        private IWebElement awardLabelsMultiselect;

        [FindsBy(How = How.Id, Using = "releaseAtTermination")]
        private IWebElement ReleaseAtTerminationCheckbox;

        [FindsBy(How = How.CssSelector, Using = "label[for='releaseAtTermination']")]
        private IWebElement ReleaseAtTerminationLabel;

#pragma warning restore 649

        protected NewGrantDetailsPageL(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
        }

        public abstract string GetGrantType();

        protected override bool EvaluateLoadedStatus()
        {
            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[NewGrantDetailsPageL] spinner is displayed";
                log.Debug(UnableToLoadMessage);
                return false;
            }
            if (!driver.CurrentPathEqualsTo(PATH))
            {
                UnableToLoadMessage = "[NewGrantDetailsPageL] Invalid path";
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[NewGrantDetailsPageL] Invalid fragment";
                return false;
            }

            if (!GrantDetailsTitle.Displayed)
            {
                UnableToLoadMessage = "[NewGrantDetailsPageL] GrantDetailsTitle is not displayed";
                return false;
            }

            var expected = GetGrantType();
            var actual = GrantDetailsText;
            if (!actual.Contains(expected))
            {
                UnableToLoadMessage = $"[NewGrantDetailsPageL] Invalid GrantDetails Title. Expected: {expected} Actual: {actual}";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            // no-op
        }

        // Displayed
        public bool IsGrantPackageCodeDisplayed => grantPackageCode.IsDisplayed();
        public bool IsGrantActionSetupDisplayed => grantActionSetup.IsDisplayed();
        public bool IsSpecialInstructionsDisplayed => specialInstructions.IsDisplayed();
        public bool IsAwardLabelsDisplayed => awardLabels.IsDisplayed();
        public bool IsMaximumPerfFactorPercentDisplayed => maximumPerformanceFactor.IsDisplayed();
        public bool IsMinimumPerfFactorPercentDisplayed => minimumPerformanceFactor.IsDisplayed();
        public bool IsMetricNameDisplayed => metricName.IsDisplayed();
        public bool IsPerformanceCycleDisplayed => performanceCycleForBanking.IsDisplayed();
        public bool IsPerformanceAwardTypeDisplayed => performanceAwardType.IsDisplayed();
        public bool IsTargetSharesDisplayed => targetShares.IsDisplayed();
        public bool IsPerformanceTreatmentTypeDisplayed => performanceTreatmentType.IsDisplayed();
        public bool IsSharesGrantedDisplayed => sharesGranted.IsDisplayed();
        public bool IsGrantPriceDisplayed => grantPrice.IsDisplayed();
        public bool IsMarketPriceAtAwardDisplayed => marketPriceAtAward.IsDisplayed();
        public bool IsLoadMarketPriceDisplayed => LoadMarketPrice.IsDisplayed();
        public bool IsPurchasePriceDisplayed => purchasePrice.IsDisplayed();
        public bool IsDeferCertificateUntilPurchaseLabelDisplayed => DeferCertificateUntilPurchaseLabel.IsDisplayed();
        public bool IsReleaseDateAfterDeferralDisplayed => releaseDateAfterDeferral.IsDisplayed();
        public bool IsReleaseAtTerminationDisplayed => releaseAtTermination.IsDisplayed();


        // Getters
        public string GrantDetailsText => GrantDetailsTitle.Text;
        public string SharesGrantedValue => sharesGranted.Value();
        public string GrantPriceValue => grantPrice.Value();
        public string GrantPackageCodeValue => grantPackageCode.Value();
        public string[] GrantPackageCodeOptions => new SelectElement(grantPackageCode).Options.Select(e => e.Text).ToArray();
        public string GrantActionSetupValue => grantActionSetup.Value();
        public string SpecialInstructionsValue => specialInstructions.Value();
        public string AwardLabelsValue => awardLabelsMultiselect.Value();
        public string GrantPrice => grantPrice.Value();
        public decimal GrantPriceAsDecimal => decimal.Parse(GrantPrice);
        public decimal MarketPriceAtGrant => GetDecimal(marketPriceAtAward);

        // Setters
        public T EnterGrantPrice(string value)
        {
            log.Debug($"NewGrantDetailsPageL.EnterGrantPrice({value})");
            grantPrice.Set(value);
            return (T)this;
        }

        public T EnterGrantPrice(decimal value)
        {
            return EnterGrantPrice(value.ToString());
        }

        public T SelectGrantPackageCode(string value)
        {
            new SelectElement(grantPackageCode).SelectByText(value);
            return (T)this;
        }

        public T SelectGrantActionSetup(string value)
        {
            new SelectElement(grantActionSetup).SelectByText(value);
            return (T)this;
        }

        public T SelectSpecialInstructions(string value)
        {
            new SelectElement(specialInstructions).SelectByText(value);
            return (T)this;
        }

        public T SetMarketPriceAtGrant(string value)
        {
            marketPriceAtAward.Set(value);
            return (T)this;
        }

        public T SetMarketPriceAtGrant(decimal value)
        {
            return SetMarketPriceAtGrant(value.ToString());
        }

        public T EnterSharesGranted(string value)
        {
            log.Debug($"NewGrantDetailsPageL.EnterSharesGranted({value})");
            sharesGranted.Set(value);
            return (T)this;
        }

        public T EnterSharesGranted(decimal value)
        {
            return EnterSharesGranted(value.ToString());
        }

        public T SelectPerformanceTreatmentType(string value)
        {
            new SelectElement(performanceTreatmentType).SelectByText(value);
            return (T)this;
        }

        public T SelectPerformanceTreatmentType(PerformanceTreatmentType value)
        {
            new SelectElement(performanceTreatmentType).SelectByValue("string:" + value.GetDescription());
            return (T)this;
        }

        public T SelectAnyPerformanceTreatmentType()
        {
            new SelectElement(performanceTreatmentType).SelectAny();
            return (T)this;
        }

        public T SelectPerformanceAwardType(string value)
        {
            new SelectElement(performanceAwardType).SelectByText(value);
            return (T)this;
        }

        public T SelectPerformanceAwardType(PerformanceAwardType value)
        {
            return SelectPerformanceAwardType(value.GetDescription());
        }

        public T SelectVestingTemplate(string value)
        {
            new SelectElement(vestingTemplate).SelectByText(value);
            return (T)this;
        }

        public T EnterReleaseDateAfterDeferral(string value)
        {
            releaseDateAfterDeferral.Set(value);
            return (T)this;
        }


        public T SetReleaseAtTermination(bool selected)
        {
            if (ReleaseAtTerminationCheckbox.Selected != selected)
            {
                ReleaseAtTerminationLabel.Click();
            }
            return (T)this;
        }

        public T SelectAnyPerformanceCycle()
        {
            new SelectElement(performanceCycleForBanking).SelectAny();
            return (T)this;
        }

        public T SelectPerformanceCycle(string value)
        {
            new SelectElement(performanceCycleForBanking).SelectByText(value);
            return (T)this;
        }

        public T SetMetricName(string value)
        {
            metricName.Set(value);
            return (T)this;
        }

        public T SetMinimumPerfFactor(string value)
        {
            minimumPerformanceFactor.Set(value);
            return (T)this;
        }

        public T SetMaximumPerfFactor(string value)
        {
            maximumPerformanceFactor.Set(value);
            return (T)this;
        }

        // ---

        public void ClickLoadMarketPrice()
        {
            LoadMarketPrice.Click();
            Thread.Sleep(100);
            LoadMarketPrice.WaitDisplayed();
        }
    }
}
