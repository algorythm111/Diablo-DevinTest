using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs
{
    public class SecurityDetailSeedCapital : BaseEmPage<SecurityDetailSeedCapital>
    {
        private const string PATH_START = "/em/Settings/Securities/Detail";
        private const string FRAGMENT = "/SeedCapital";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='securityType'][ng-model='capital.securitiesService.securityDetail.securityType']")]
        private IWebElement securityType;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='securityName'][ng-model='capital.securitiesService.seedCapital.securityName']")]
        private IWebElement securityName;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='boardApprovalDate'][ng-model='vm.dateModel']")]
        private IWebElement boardApprovalDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='conversionSecurityId'][ng-model='capital.securitiesService.seedCapital.conversionSecurityId']")]
        private IWebElement conversionSecurityId;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='conversionPrice'][ng-model='capital.securitiesService.seedCapital.conversionPrice']")]
        private IWebElement conversionPrice;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='maxAuthorizedPrincipal'][ng-model='capital.securitiesService.seedCapital.maxAuthorizedPrincipal']")]
        private IWebElement maxAuthorizedPrincipal;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='discountPercentage'][ng-model='capital.securitiesService.seedCapital.discountPercentage']")]
        private IWebElement discountPercentage;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='valuationCap'][ng-model='capital.securitiesService.seedCapital.valuationCap']")]
        private IWebElement valuationCap;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='fractionalSharePayoutMethod'][ng-model='capital.securitiesService.seedCapital.fractionalSharePayoutMethod']")]
        private IWebElement fractionalSharePayoutMethod;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='interestRateVariesOverTime'][ng-model='capital.securitiesService.seedCapital.interestRate']")]
        private IWebElement interestRateVariesOverTime;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='interestPaymentMethod'][ng-model='capital.securitiesService.seedCapital.interestPaymentMethod']")]
        private IWebElement interestPaymentMethod;
        //[FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='defaultInterestStartDate'][ng-model='vm.dateModel']")]
        //private IWebElement defaultInterestStartDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='interestCalculationFrequency'][ng-model='capital.securitiesService.seedCapital.interestCalculationFrequency']")]
        private IWebElement interestCalculationFrequency;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='accrualDays'][ng-model='capital.securitiesService.seedCapital.accrualDays']")]
        private IWebElement accrualDays;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='debtMaturityDate'][ng-model='vm.dateModel']")]
        private IWebElement debtMaturityDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='additionalConversionCost'][ng-model='capital.securitiesService.seedCapital.additionalConversionCost']")]
        private IWebElement additionalConversionCost;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='preMoneyValuation'][ng-model='capital.securitiesService.seedCapital.preMoneyValuation']")]
        private IWebElement preMoneyValuation;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='postMoneyValuation'][ng-model='capital.securitiesService.seedCapital.postMoneyValuation']")]
        private IWebElement postMoneyValuation;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] [name='seedCapitalStartingNumber'][ng-model='capital.securitiesService.seedCapital.seedCapitalStartingNumber']")]
        private IWebElement seedCapitalStartingNumber;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] #capital.interestVariesOverTime[name='interestVariesOverTime'][ng-model='capital.securitiesService.seedCapital.interestRateVariesOverTime']")]
        private IWebElement interestVariesOverTime;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] #capital.interestCompounding[name='interestCompounding'][ng-model='capital.securitiesService.seedCapital.interestCompounding']")]
        private IWebElement interestCompounding;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='seedCapitalForm'] #capital.convertAccruedInterest[name='convertAccruedInterest'][ng-model='capital.securitiesService.seedCapital.convertAccruedInterest']")]
        private IWebElement convertAccruedInterest;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newVariableInterestRateForm'] [name='capital.newVariableInterestRateFrom'][ng-model='vm.dateModel']")]
        private IWebElement newVariableInterestRateFrom;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newVariableInterestRateForm'] [name='capital.newVariableInterestRateTo'][ng-model='vm.dateModel']")]
        private IWebElement newVariableInterestRateTo;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newVariableInterestRateForm'] #safeDebt_newVariableInterestRate[name='newVariableInterestRate'][ng-model='capital.newVariableInterestRate']")]
        private IWebElement safeDebt_newVariableInterestRate;

#pragma warning restore 649
        #endregion

        private string path;
        private int? id;
        private ILoadableComponent parentPage;

        public string SecurityType => securityType.Value();
        public SecurityType SecurityTypeAsEnum => securityType.Value().GetValueFromDescription<SecurityType>();
        public SecurityDetailSeedCapital SelectSecurityType(string value) => EnterValue(securityType, value);
        public SecurityDetailSeedCapital SelectSecurityType(SecurityType value) => EnterValue(securityType, value.GetDescription());
        public string SecurityName => securityName.Value();
        public SecurityDetailSeedCapital EnterSecurityName(string value) => EnterValue(securityName, value);
        public DateTime BoardApprovalDate => GetDate(boardApprovalDate);
        public SecurityDetailSeedCapital EnterBoardApprovalDate(DateTime value) => EnterDate(boardApprovalDate, value);
        public string ConversionSecurity => conversionSecurityId.Value();
        public SecurityDetailSeedCapital SelectConversionSecurity(string value) => EnterValue(conversionSecurityId, value);
        public string FractionalSharePayoutMethod => fractionalSharePayoutMethod.Value();
        public FractionalPayoutMethodType FractionalSharePayoutMethodAsEnum => fractionalSharePayoutMethod.Value().GetValueFromDescription<FractionalPayoutMethodType>();
        public SecurityDetailSeedCapital SelectFractionalSharePayoutMethod(string value) => EnterValue(fractionalSharePayoutMethod, value);
        public SecurityDetailSeedCapital SelectFractionalSharePayoutMethod(FractionalPayoutMethodType value) => EnterValue(fractionalSharePayoutMethod, value.GetDescription());
        public string InterestPaymentMethod => interestPaymentMethod.Value();
        public InterestPaymentMethodType InterestPaymentMethodAsEnum => interestPaymentMethod.Value().GetValueFromDescription<InterestPaymentMethodType>();
        public SecurityDetailSeedCapital SelectInterestPaymentMethod(string value) => EnterValue(interestPaymentMethod, value);
        public SecurityDetailSeedCapital SelectInterestPaymentMethod(InterestPaymentMethodType value) => EnterValue(interestPaymentMethod, value.GetDescription());
        //public DateTime DefaultInterestStartDate => GetDate(defaultInterestStartDate);
        //public SecurityDetailSeedCapital EnterDefaultInterestStartDate(DateTime value) => EnterDate(defaultInterestStartDate, value);
        public string InterestCalculationFrequency => interestCalculationFrequency.Value();
        public InterestCalculationFrequencyType InterestCalculationFrequencyAsEnum => interestCalculationFrequency.Value().GetValueFromDescription<InterestCalculationFrequencyType>();
        public SecurityDetailSeedCapital SelectInterestCalculationFrequency(string value) => EnterValue(interestCalculationFrequency, value);
        public SecurityDetailSeedCapital SelectInterestCalculationFrequency(InterestCalculationFrequencyType value) => EnterValue(interestCalculationFrequency, value.GetDescription());
        public string AccrualDays => accrualDays.Value();
        public AccrualDaysType AccrualDaysAsEnum => accrualDays.Value().GetValueFromDescription<AccrualDaysType>();
        public SecurityDetailSeedCapital SelectAccrualDays(string value) => EnterValue(accrualDays, value);
        public SecurityDetailSeedCapital SelectAccrualDays(AccrualDaysType value) => EnterValue(accrualDays, value.GetDescription());
        public DateTime DebtMaturityDate => GetDate(debtMaturityDate);
        public SecurityDetailSeedCapital EnterDebtMaturityDate(DateTime value) => EnterDate(debtMaturityDate, value);
        public bool InterestVariesOverTime => GetCheckBoxSelected(interestVariesOverTime);
        public SecurityDetailSeedCapital SetInterestVariesOverTime(bool value) => SetCheckBoxSelected(interestVariesOverTime, value);
        public bool InterestCompounding => GetCheckBoxSelected(interestCompounding);
        public SecurityDetailSeedCapital SetInterestCompounding(bool value) => SetCheckBoxSelected(interestCompounding, value);
        public bool ConvertAccruedInterest => GetCheckBoxSelected(convertAccruedInterest);
        public SecurityDetailSeedCapital SetConvertAccruedInterest(bool value) => SetCheckBoxSelected(convertAccruedInterest, value);
        public DateTime NewVariableInterestRateFrom => GetDate(newVariableInterestRateFrom);
        public SecurityDetailSeedCapital EnterNewVariableInterestRateFrom(DateTime value) => EnterDate(newVariableInterestRateFrom, value);
        public DateTime NewVariableInterestRateTo => GetDate(newVariableInterestRateTo);
        public SecurityDetailSeedCapital EnterNewVariableInterestRateTo(DateTime value) => EnterDate(newVariableInterestRateTo, value);

        public decimal ConversionPrice => GetDecimal(conversionPrice);
        public SecurityDetailSeedCapital EnterConversionPrice(decimal value) => EnterDecimal(conversionPrice, value);
        public decimal MaxAuthorizedPrincipal => GetDecimal(maxAuthorizedPrincipal);
        public SecurityDetailSeedCapital EnterMaxAuthorizedPrincipal(decimal value) => EnterDecimal(maxAuthorizedPrincipal, value);
        public decimal DiscountPercentage => GetDecimal(discountPercentage);
        public SecurityDetailSeedCapital EnterDiscountPercentage(decimal value) => EnterDecimal(discountPercentage, value);
        public decimal ValuationCap => GetDecimal(valuationCap);
        public SecurityDetailSeedCapital EnterValuationCap(decimal value) => EnterDecimal(valuationCap, value);
        public decimal InterestRate => GetDecimal(interestRateVariesOverTime);
        public SecurityDetailSeedCapital EnterInterestRate(decimal value) => EnterDecimal(interestRateVariesOverTime, value);
        public decimal AdditionalConversionCost => GetDecimal(additionalConversionCost);
        public SecurityDetailSeedCapital EnterAdditionalConversionCost(decimal value) => EnterDecimal(additionalConversionCost, value);
        public decimal PreMoneyValuation => GetDecimal(preMoneyValuation);
        public SecurityDetailSeedCapital EnterPreMoneyValuation(decimal value) => EnterDecimal(preMoneyValuation, value);
        public decimal PostMoneyValuation => GetDecimal(postMoneyValuation);
        public SecurityDetailSeedCapital EnterPostMoneyValuation(decimal value) => EnterDecimal(postMoneyValuation, value);
        public decimal SeedCapitalStartingNumber => GetDecimal(seedCapitalStartingNumber);
        public SecurityDetailSeedCapital EnterSeedCapitalStartingNumber(decimal value) => EnterDecimal(seedCapitalStartingNumber, value);
        public decimal SafeDebt_newVariableInterestRate => GetDecimal(safeDebt_newVariableInterestRate);
        public SecurityDetailSeedCapital EnterSafeDebt_newVariableInterestRate(decimal value) => EnterDecimal(safeDebt_newVariableInterestRate, value);

        public SecurityDetailsActions Actions => new SecurityDetailsActions(driver);

        public SecurityDetailSeedCapital(IWebDriver driver)
            : this(driver, null, null) { }

        public SecurityDetailSeedCapital(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.id = id;
            this.parentPage = parentPage;

            if (id.HasValue)
                this.path = id >= 0 ? $"{PATH_START}/{id}" : PATH_START;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && path != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(path);
            FragmentEqual(FRAGMENT);
            ElementDisplayed(conversionSecurityId);
            EnsureSpinnerInactive();

            return true;
        }
    }
}
