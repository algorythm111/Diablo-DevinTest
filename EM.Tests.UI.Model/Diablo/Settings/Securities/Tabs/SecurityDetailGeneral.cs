using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs
{
    public class SecurityDetailGeneral : BaseEmPage<SecurityDetailGeneral>
    {
        private const string PATH_START = "/em/Settings/Securities/Detail";
        private const string FRAGMENT = "/General";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.XPath, Using = "//select[contains(@ng-model, 'securityType')]")]
        private IWebElement securityType;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'series')]")]
        private IWebElement seriesClass;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'tickerSymbol')]")]
        private IWebElement tickerSymbol;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'securityDetail.isin')]")]
        private IWebElement isin;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'sequenceNumber')]")]
        private IWebElement idNumber;

        [FindsBy(How = How.XPath, Using = "//select[contains(@ng-model, 'xiExchangeId')]")]
        private IWebElement stockExchange;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'securityName')]")]
        private IWebElement securityName;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'nextCertificateNumber')]")]
        private IWebElement nextCertificateNumber;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'vm.dateModel')]")]
        private IWebElement dateCreated;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'clientSecurityId')]")]
        private IWebElement clientSecurityId;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'originalPrice')]")]
        private IWebElement originalPrice;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'certificatePrefix')]")]
        private IWebElement certificatePrefix;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'conversionPrice')]")]
        private IWebElement conversionPrice;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'currentAuthorizedShares')]")]
        private IWebElement currentAuthorizedShares;

        [FindsBy(How = How.XPath, Using = "//select[contains(@ng-model, 'conversionSecurityId')]")]
        private IWebElement conversionSecurity;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'treasuryShares')]")]
        private IWebElement treasuryShares;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'conversionShares')]")]
        private IWebElement conversionShares;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'totalOutstandingShares')]")]
        private IWebElement totalOutstandingShares;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'additionalConversionCost')]")]
        private IWebElement additionalConversionCost;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'votingRights')]/..")]
        private IWebElement votingRights;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'parValue')]")]
        private IWebElement parValue;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'currentDividendRate')]")]
        private IWebElement currentDividendRate;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'prinicipalSum')]")]
        private IWebElement principalSum;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'currentDividendAmount')]")]
        private IWebElement currentDividendAmount;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'interestRate')]")]
        private IWebElement interestRate;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'termMonths')]")]
        private IWebElement termInMonths;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'includeInBrokerInterface')]/..")]
        private IWebElement includeInBrokerInterface;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'generatedStockCertLink')]/..")]
        private IWebElement generatedStockCertificateLink;

        [FindsBy(How = How.Id)]
        private IWebElement defaultMarketPriceClose;

        [FindsBy(How = How.Id)]
        private IWebElement defaultMarketPriceAverage;

#pragma warning restore 649
        #endregion

        private readonly int id;
        private readonly ILoadableComponent parentPage;
        private readonly string path;

        public SecurityDetailGeneral(IWebDriver driver)
            : this(driver, -1, null) { }

        /// <summary>
        /// New Security page
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="parentPage"></param>
        public SecurityDetailGeneral(IWebDriver driver, ILoadableComponent parentPage)
            : this(driver, -1, parentPage) { }

        public SecurityDetailGeneral(IWebDriver driver, int id, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.id = id;
            this.parentPage = parentPage;

            this.path = (id < 0) ? PATH_START : PATH_START + "/" + id;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathContains(path);
            this.FragmentEqual(FRAGMENT);

            if (!SecurityTypes.Any())
            {
                UnableToLoadMessage = "!SecurityTypes.Any()";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[SecurityDetailsGeneral] Spinner is displayed";
                return false;
            }

            if (HasUrlId && string.IsNullOrEmpty(SecurityName))
            {
                UnableToLoadMessage = "[SecurityDetailsGeneral] HasUrlId && string.IsNullOrEmpty(SecurityName)";
                return false;
            }

            if (id >= 0 && Id != id)
            {
                UnableToLoadMessage = "[SecurityDetailsGeneral] Invalid ID";
                return false;
            }

            return true;
        }

        // getters
        public string SecurityType => securityType.Value();
        public IReadOnlyList<string> SecurityTypes => securityType.Values();
        public bool SecurityTypeDisplayed => securityType.IsDisplayed();
        public string SeriesClass => seriesClass.Value();
        public string TickerSymbol => tickerSymbol.Value();
        public string Isin => isin.Value();
        public string IdNumber => idNumber.Value();
        public string StockExchange => stockExchange.Value();
        public string SecurityName => securityName.Value();
        public string NextCertificateNumber => nextCertificateNumber.Value();
        public string DateCreated => dateCreated.Value();
        public DateTime DateCreatedAsDateTime => DiabloHelper.ParseDate(DateCreated);
        public string ClientSecurityId => clientSecurityId.Value();
        public string OriginalPrice => originalPrice.Value();
        public decimal OriginalPriceAsDecimal => decimal.Parse(OriginalPrice);
        public string CertificatePrefix => certificatePrefix.Value();
        public string ConversionPrice => conversionPrice.Value();
        public string CurrentAuthorizedShares => currentAuthorizedShares.Value();
        public decimal CurrentAuthorizedSharesAsDecimal => decimal.Parse(CurrentAuthorizedShares);
        public string ConversionSecurity => conversionSecurity.Value();
        public string TreasuryShares => treasuryShares.Value();
        public decimal TreasurySharesAsDecimal => decimal.Parse(TreasuryShares);
        public string ConversionShares => conversionShares.Value();
        public decimal ConversionSharesAsDecimal => decimal.Parse(ConversionShares);
        public string TotalOutstandingShares => totalOutstandingShares.Value();
        public decimal TotalOutstandingSharesAsDecimal => decimal.Parse(TotalOutstandingShares);
        public string AdditionalConversionCost => additionalConversionCost.Value();
        public bool VotingRightsSelected => new CheckboxElement(votingRights).Selected;
        public string ParValue => parValue.Value();
        public int ParValueAsInt => int.Parse(ParValue);
        public string CurrentDividendRate => currentDividendRate.Value();
        public string PrincipalSum => principalSum.Value();
        public string CurrentDividendAmount => currentDividendAmount.Value();
        public string InterestRate => interestRate.Value();
        public string TermInMonths => termInMonths.Value();
        public bool IncludeInBrokerInterfaceSelected => new CheckboxElement(includeInBrokerInterface).Selected;
        public bool GeneratedStockCertificateLinkSelected => new CheckboxElement(generatedStockCertificateLink).Selected;
        public bool DefaultMarketPriceCloseSelected => defaultMarketPriceClose.Selected;
        public bool DefaultMarketPriceAverageSelected => defaultMarketPriceAverage.Selected;

        // setters
        public SecurityDetailGeneral SelectSecurityType(string text)
        {
            securityType.Set(text);
            return this;
        }

        public SecurityDetailGeneral SelectSecurityType(SecurityType value)
        {
            return SelectSecurityType(value.GetDescription());
        }

        public SecurityDetailSeedCapital SelectConvertibleDebtSecurityType()
        {
            securityType.Set(BusinessLogic.Securities.Enums.SecurityType.ConvertibleDebt.GetDescription());
            return new SecurityDetailSeedCapital(driver).Load();
        }

        public SecurityDetailSeedCapital SelectSafeSecurityType()
        {
            securityType.Set(BusinessLogic.Securities.Enums.SecurityType.Safe.GetDescription());
            return new SecurityDetailSeedCapital(driver).Load();
        }

        public SecurityDetailGeneral EnterSeriesClass(string value)
        {
            seriesClass.Set(value);
            return this;
        }

        public SecurityDetailGeneral EnterTickerSymbol(string value)
        {
            tickerSymbol.Set(value);
            return this;
        }

        public SecurityDetailGeneral EnterIsin(string value)
        {
            isin.Set(value);
            return this;
        }

        public SecurityDetailGeneral SelectStockExchange(string value)
        {
            stockExchange.Set(value);
            return this;
        }

        public SecurityDetailGeneral EnterSecurityName(string value)
        {
            securityName.Set(value);
            return this;
        }

        public SecurityDetailGeneral EnterNextCertificateNumber(string value)
        {
            nextCertificateNumber.Set(value);
            return this;
        }

        public SecurityDetailGeneral EnterDateCreated(string value)
        {
            dateCreated.Set(value);
            return this;
        }

        public SecurityDetailGeneral EnterDateCreated(DateTime value)
        {
            return EnterDateCreated(DiabloHelper.Date(value));
        }

        public SecurityDetailGeneral EnterClientSecurityId(string value)
        {
            clientSecurityId.Set(value);
            return this;
        }

        public SecurityDetailGeneral EnterOriginalPrice(string value)
        {
            originalPrice.Set(value);
            return this;
        }

        public SecurityDetailGeneral EnterOriginalPrice(decimal value)
        {
            return EnterOriginalPrice(value.ToString());
        }

        public SecurityDetailGeneral EnterCertificatePrefix(string value)
        {
            certificatePrefix.Set(value);
            return this;
        }

        public SecurityDetailGeneral SelectVotingRights()
        {
            new CheckboxElement(votingRights).Select();
            return this;
        }

        public SecurityDetailGeneral DeselectVotingRights()
        {
            new CheckboxElement(votingRights).Deselect();
            return this;
        }

        public SecurityDetailGeneral EnterParValue(string value)
        {
            parValue.Set(value);
            return this;
        }

        public SecurityDetailGeneral EnterParValue(decimal value)
        {
            return EnterParValue(value.ToString());
        }

        public SecurityDetailGeneral EnterPrincipalSum(string value)
        {
            principalSum.Set(value);
            return this;
        }

        public SecurityDetailGeneral EnterInterestRate(string value)
        {
            interestRate.Set(value);
            return this;
        }

        public SecurityDetailGeneral EnterTermInMonths(string value)
        {
            termInMonths.Set(value);
            return this;
        }

        public SecurityDetailGeneral SelectConversionSecurity(string value)
        {
            conversionSecurity.Set(value);
            return this;
        }

        public SecurityDetailGeneral SelectConversionSecurity(int id)
        {
            new SelectElement(conversionSecurity).SelectByValue("number:" + id);
            return this;
        }

        public SecurityDetailGeneral EnterConversionPrice(string value)
        {
            conversionPrice.Set(value);
            return this;
        }

        public SecurityDetailGeneral EnterConversionPrice(decimal value)
        {
            return EnterConversionPrice(value.ToString());
        }

        public SecurityDetailGeneral EnterConversionShares(string value)
        {
            conversionShares.Set(value);
            return this;
        }

        public SecurityDetailGeneral EnterConversionShares(decimal value)
        {
            return EnterConversionShares(value.ToString());
        }

        public SecurityDetailGeneral EnterConversionShares(int value)
        {
            return EnterConversionShares(value.ToString());
        }

        public SecurityDetailGeneral EnterAdditionalConversionCost(string value)
        {
            additionalConversionCost.Set(value);
            return this;
        }

        public SecurityDetailGeneral SelectIncludeInBrokerInterface()
        {
            new CheckboxElement(includeInBrokerInterface).Select();
            return this;
        }

        public SecurityDetailGeneral DeselectIncludeInBrokerInterface()
        {
            new CheckboxElement(includeInBrokerInterface).Deselect();
            return this;
        }

        public SecurityDetailGeneral SelectGeneratedStockCertificateLink()
        {
            new CheckboxElement(generatedStockCertificateLink).Select();
            return this;
        }

        public SecurityDetailGeneral DeselectGeneratedStockCertificateLink()
        {
            new CheckboxElement(generatedStockCertificateLink).Deselect();
            return this;
        }

        public SecurityDetailGeneral SelectDefaultMarketPrice(GeneralBasis value)
        {
            switch (value)
            {
                case GeneralBasis.Close: return SelectClosePrice();
                case GeneralBasis.Average: return SelectAveragePrice();
                default: throw new InvalidOperationException();
            }
        }

        public SecurityDetailGeneral SelectClosePrice()
        {
            defaultMarketPriceClose.Click();
            return this;
        }

        public SecurityDetailGeneral SelectAveragePrice()
        {
            defaultMarketPriceAverage.Click();
            return this;
        }

        public bool TickerSymbolFlagged => DiabloHelper.IsInvalid(tickerSymbol);
        public bool OriginalPriceFlagged => DiabloHelper.IsInvalid(originalPrice);

        // 'is enabled' getters
        public bool SeriesClassEnabled => seriesClass.IsEnabled();
        public bool TickerSymbolEnabled => tickerSymbol.IsEnabled();
        public bool IdNumberEnabled => idNumber.IsEnabled();
        public bool StockExchangeEnabled => stockExchange.IsEnabled();
        public bool SecurityNameEnabled => securityName.IsEnabled();
        public bool NextCertificateNumberEnabled => nextCertificateNumber.IsEnabled();
        public bool DateCreatedEnabled => dateCreated.IsEnabled();
        public bool ClientSecurityIdEnabled => clientSecurityId.IsEnabled();
        public bool OriginalPriceEnabled => originalPrice.IsEnabled();
        public bool CertificatePrefixEnabled => certificatePrefix.IsEnabled();
        public bool ConversionPriceEnabled => conversionPrice.IsEnabled();
        public bool CurrentAuthorizedSharesEnabled => currentAuthorizedShares.IsEnabled();
        public bool ConversionSecurityEnabled => conversionSecurity.IsEnabled();
        public bool TreasurySharesEnabled => treasuryShares.IsEnabled();
        public bool ConversionSharesEnabled => conversionShares.IsEnabled();
        public bool TotalOutstandingSharesEnabled => totalOutstandingShares.IsEnabled();
        public bool AdditionalConversionCostEnabled => additionalConversionCost.IsEnabled();
        public bool ParValueEnabled => parValue.IsEnabled();
        public bool CurrentDividendRateEnabled => currentDividendRate.IsEnabled();
        public bool PrincipalSumEnabled => principalSum.IsEnabled();
        public bool CurrentDividendAmountEnabled => currentDividendAmount.IsEnabled();
        public bool InterestRateEnabled => interestRate.IsEnabled();
        public bool TermInMonthsEnabled => termInMonths.IsEnabled();
        public bool IncludeInBrokerInterfaceEnabled => includeInBrokerInterface.IsEnabled();
        public bool GeneratedStockCertificateLinkEnabled => generatedStockCertificateLink.IsEnabled();
        public bool DefaultMarketPriceCloseEnabled => defaultMarketPriceClose.IsEnabled();
        public bool DefaultMarketPriceAverageEnabled => defaultMarketPriceAverage.IsEnabled();
    }
}
