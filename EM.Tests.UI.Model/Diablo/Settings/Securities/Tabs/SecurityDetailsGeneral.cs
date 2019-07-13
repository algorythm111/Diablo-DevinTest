using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.DTO.Securities;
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
    public class SecurityDetailsGeneral : SlowLoadableComponentEx<SecurityDetailsGeneral>
    {
        const string PATH_START = "/em/Settings/Securities/Detail";
        const string FRAGMENT = "/General";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.XPath, Using = "//select[contains(@ng-model, 'securityType')]")]
        IWebElement securityType;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'series')]")]
        IWebElement seriesClass;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'tickerSymbol')]")]
        IWebElement tickerSymbol;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'securityDetail.isin')]")]
        IWebElement isin;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'sequenceNumber')]")]
        IWebElement idNumber;

        [FindsBy(How = How.XPath, Using = "//select[contains(@ng-model, 'xiExchangeId')]")]
        IWebElement stockExchange;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'securityName')]")]
        IWebElement securityName;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'nextCertificateNumber')]")]
        IWebElement nextCertificateNumber;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'vm.dateModel')]")]
        IWebElement dateCreated;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'clientSecurityId')]")]
        IWebElement clientSecurityId;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'originalPrice')]")]
        IWebElement originalPrice;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'certificatePrefix')]")]
        IWebElement certificatePrefix;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'conversionPrice')]")]
        IWebElement conversionPrice;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'currentAuthorizedShares')]")]
        IWebElement currentAuthorizedShares;

        [FindsBy(How = How.XPath, Using = "//select[contains(@ng-model, 'conversionSecurityId')]")]
        IWebElement conversionSecurity;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'treasuryShares')]")]
        IWebElement treasuryShares;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'conversionShares')]")]
        IWebElement conversionShares;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'totalOutstandingShares')]")]
        IWebElement totalOutstandingShares;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'additionalConversionCostPerShare')]")]
        IWebElement additionalConversionCostPerShare;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'votingRights')]/..")]
        IWebElement votingRights;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'parValue')]")]
        IWebElement parValue;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'currentDividendRate')]")]
        IWebElement currentDividendRate;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'prinicipalSum')]")]
        IWebElement principalSum;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'currentDividendAmount')]")]
        IWebElement currentDividendAmount;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'interestRate')]")]
        IWebElement interestRate;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'termMonths')]")]
        IWebElement termInMonths;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'includeInBrokerInterface')]/..")]
        IWebElement includeInBrokerInterface;

        [FindsBy(How = How.XPath, Using = "//input[contains(@ng-model, 'generatedStockCertLink')]/..")]
        IWebElement generatedStockCertificateLink;

        [FindsBy(How = How.Id)]
        IWebElement defaultMarketPriceClose;

        [FindsBy(How = How.Id)]
        IWebElement defaultMarketPriceAverage;

#pragma warning restore 649
        #endregion

        readonly int id;
        readonly ILoadableComponent parentPage;
        readonly string path;

        private static readonly Regex UrlIdRegex = new Regex(@"/Settings/Securities/Detail/(\d+)#");
        public bool HasUrlId => UrlIdRegex.IsMatch(driver.Url);
        public int UrlId => int.Parse(UrlIdRegex.Match(driver.Url).Groups[1].Value);

        public SecurityDetailsGeneral(IWebDriver driver, ILineWriter output)
            : this(driver, output, -1, null) { }

        /// <summary>
        /// New Security page
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="output"></param>
        /// <param name="parentPage"></param>
        public SecurityDetailsGeneral(IWebDriver driver, ILineWriter output, ILoadableComponent parentPage)
            : this(driver, output, -1, parentPage) { }

        public SecurityDetailsGeneral(IWebDriver driver, ILineWriter output, int id, ILoadableComponent parentPage)
            : base(driver, output, TimeSpan.FromSeconds(30))
        {
            PageFactory.InitElements(driver, this);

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
            this.PathContains(driver, path);
            this.FragmentEqual(driver, FRAGMENT);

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
        public int CurrentAuthorizedSharesAsInt => int.Parse(CurrentAuthorizedShares, NumberStyles.AllowThousands);
        public string ConversionSecurity => conversionSecurity.Value();
        public string TreasuryShares => treasuryShares.Value();
        public int TreasurySharesAsInt => int.Parse(TreasuryShares, NumberStyles.AllowThousands);
        public string ConversionShares => conversionShares.Value();
        public int ConversionSharesAsInt => int.Parse(ConversionShares, NumberStyles.AllowThousands);
        public string TotalOutstandingShares => totalOutstandingShares.Value();
        public decimal TotalOutstandingSharesAsDecimal => decimal.Parse(TotalOutstandingShares);
        public string AdditionalConversionCostPerShare => additionalConversionCostPerShare.Value();
        public bool VotingRightsSelected => new CheckboxElement(votingRights).Selected;
        public string ParValue => parValue.Value();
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
        public SecurityDetailsGeneral SelectSecurityType(string text)
        {
            securityType.Set(text);
            return this;
        }

        public SecurityDetailsGeneral SelectSecurityType(SecurityType value)
        {
            return SelectSecurityType(value.GetDescription());
        }

        public SecurityDetailsGeneral EnterSeriesClass(string value)
        {
            seriesClass.Set(value);
            return this;
        }

        public SecurityDetailsGeneral EnterTickerSymbol(string value)
        {
            tickerSymbol.Set(value);
            return this;
        }

        public SecurityDetailsGeneral EnterIsin(string value)
        {
            isin.Set(value);
            return this;
        }

        public SecurityDetailsGeneral SelectStockExchange(string value)
        {
            stockExchange.Set(value);
            return this;
        }

        public SecurityDetailsGeneral EnterSecurityName(string value)
        {
            securityName.Set(value);
            return this;
        }

        public SecurityDetailsGeneral EnterNextCertificateNumber(string value)
        {
            nextCertificateNumber.Set(value);
            return this;
        }

        public SecurityDetailsGeneral EnterDateCreated(string value)
        {
            dateCreated.Set(value);
            return this;
        }

        public SecurityDetailsGeneral EnterDateCreated(DateTime value)
        {
            return EnterDateCreated(DiabloHelper.Date(value));
        }

        public SecurityDetailsGeneral EnterClientSecurityId(string value)
        {
            clientSecurityId.Set(value);
            return this;
        }

        public SecurityDetailsGeneral EnterOriginalPrice(string value)
        {
            originalPrice.Set(value);
            return this;
        }

        public SecurityDetailsGeneral EnterOriginalPrice(decimal value)
        {
            return EnterOriginalPrice(value.ToString());
        }

        public SecurityDetailsGeneral EnterCertificatePrefix(string value)
        {
            certificatePrefix.Set(value);
            return this;
        }

        public SecurityDetailsGeneral SelectVotingRights()
        {
            new CheckboxElement(votingRights).Select();
            return this;
        }

        public SecurityDetailsGeneral DeselectVotingRights()
        {
            new CheckboxElement(votingRights).Deselect();
            return this;
        }

        public SecurityDetailsGeneral EnterParValue(string value)
        {
            parValue.Set(value);
            return this;
        }

        public SecurityDetailsGeneral EnterParValue(decimal value)
        {
            return EnterParValue(value.ToString());
        }

        public SecurityDetailsGeneral EnterPrincipalSum(string value)
        {
            principalSum.Set(value);
            return this;
        }

        public SecurityDetailsGeneral EnterInterestRate(string value)
        {
            interestRate.Set(value);
            return this;
        }

        public SecurityDetailsGeneral EnterTermInMonths(string value)
        {
            termInMonths.Set(value);
            return this;
        }

        public SecurityDetailsGeneral SelectConversionSecurity(string value)
        {
            conversionSecurity.SelectOption(value);
            return this;
        }

        public SecurityDetailsGeneral SelectConversionSecurity(int id)
        {
            new SelectElement(conversionSecurity).SelectByValue("number:" + id);
            return this;
        }

        public SecurityDetailsGeneral EnterConversionPrice(string value)
        {
            conversionPrice.Set(value);
            return this;
        }

        public SecurityDetailsGeneral EnterConversionPrice(decimal value)
        {
            return EnterConversionPrice(value.ToString());
        }

        public SecurityDetailsGeneral EnterConversionShares(string value)
        {
            conversionShares.Set(value);
            return this;
        }

        public SecurityDetailsGeneral EnterConversionShares(int value)
        {
            return EnterConversionShares(value.ToString());
        }

        public SecurityDetailsGeneral EnterAdditionalConversionCostPerShare(string value)
        {
            additionalConversionCostPerShare.Set(value);
            return this;
        }

        public SecurityDetailsGeneral SelectIncludeInBrokerInterface()
        {
            new CheckboxElement(includeInBrokerInterface).Select();
            return this;
        }

        public SecurityDetailsGeneral DeselectIncludeInBrokerInterface()
        {
            new CheckboxElement(includeInBrokerInterface).Deselect();
            return this;
        }

        public SecurityDetailsGeneral SelectGeneratedStockCertificateLink()
        {
            new CheckboxElement(generatedStockCertificateLink).Select();
            return this;
        }

        public SecurityDetailsGeneral DeselectGeneratedStockCertificateLink()
        {
            new CheckboxElement(generatedStockCertificateLink).Deselect();
            return this;
        }

        public SecurityDetailsGeneral SelectDefaultMarketPrice(GeneralBasis value)
        {
            switch (value)
            {
                case GeneralBasis.Close: return SelectClosePrice();
                case GeneralBasis.Average: return SelectAveragePrice();
                default: throw new InvalidOperationException();
            }
        }

        public SecurityDetailsGeneral SelectClosePrice()
        {
            defaultMarketPriceClose.Click();
            return this;
        }

        public SecurityDetailsGeneral SelectAveragePrice()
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
        public bool AdditionalConversionCostPerShareEnabled => additionalConversionCostPerShare.IsEnabled();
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

        public SecurityDetailsGeneral EnterData(Security security, bool update = false)
        {
            if (security.SecurityType != null)
                SelectSecurityType((SecurityType)security.SecurityType);

            if (security.SecurityType != BusinessLogic.Securities.Enums.SecurityType.ConvertibleDebt)
                EnterSeriesClass(security.Series);

            EnterTickerSymbol(security.TickerSymbol);
            EnterIsin(security.ISIN);
            SelectStockExchange(security.StockExchange.Name);
            EnterSecurityName(security.SecurityName);

            if (security.NextCertificateNumber != null)
                EnterNextCertificateNumber(security.NextCertificateNumber.ToString());

            if (security.DateCreated != null)
                EnterDateCreated((DateTime)security.DateCreated);

            if (!update && OriginalPrice != null)
                EnterOriginalPrice(security.OriginalPrice.ToString());

            EnterCertificatePrefix(security.CertificatePrefix);

            if (security.SecurityType == BusinessLogic.Securities.Enums.SecurityType.PreferredStockConvertible ||
                security.SecurityType == BusinessLogic.Securities.Enums.SecurityType.ConvertibleDebt)
            {
                if (security.ConversionSecurityId != null)
                {
                    SelectConversionSecurity((int)security.ConversionSecurityId);
                }
            }

            if (security.VotingRights) SelectVotingRights();
            else DeselectVotingRights();

            if (security.SecurityType != BusinessLogic.Securities.Enums.SecurityType.ConvertibleDebt && security.ParValue != null)
                EnterParValue((decimal)security.ParValue);

            if (security.SecurityType == BusinessLogic.Securities.Enums.SecurityType.ConvertibleDebt)
            {
                EnterPrincipalSum(security.PrinicipalSum.GetValueOrDefault().ToString(CultureInfo.InvariantCulture));
                EnterInterestRate(security.InterestRate.GetValueOrDefault().ToString(CultureInfo.InvariantCulture));
                EnterTermInMonths(security.TermMonths.ToString());
            }

            if (security.IncludeInBrokerInterface) SelectIncludeInBrokerInterface();
            else DeselectIncludeInBrokerInterface();

            if (security.GeneratedStockCertLink) SelectGeneratedStockCertificateLink();
            else DeselectGeneratedStockCertificateLink();

            SelectDefaultMarketPrice(security.GeneralBasis);

            return this;
        }

        public void EnterData(SecurityDTO dto, bool update = false)
        {
            var convDebt = "Convertible Debt";
            SelectSecurityType(dto.SecurityType);
            if (dto.SecurityType != convDebt)
                EnterSeriesClass(dto.Series);
            EnterTickerSymbol(dto.TickerSymbol);
            EnterIsin(dto.ISIN ?? "");
            SelectStockExchange(dto.StockExchange.Name);
            EnterSecurityName(dto.SecurityName);
            EnterNextCertificateNumber(dto.NextCertificateNumber.ToString());
            if (dto.DateCreated != null)
                EnterDateCreated((DateTime)dto.DateCreated);
            if (!update)
                EnterOriginalPrice(dto.OriginalPrice.ToString());
            EnterCertificatePrefix(dto.CertificatePrefix);
            if (dto.SecurityType == "Preferred Stock - Convertible" || dto.SecurityType == convDebt)
                SelectConversionSecurity(dto.ConversionSecurityId == 67053 ? "Option Shares" : "Award Shares");
            if (dto.VotingRights)
                SelectVotingRights();
            else
                DeselectVotingRights();
            if (dto.SecurityType != convDebt)
                EnterParValue(dto.ParValue.GetValueOrDefault().ToString(CultureInfo.InvariantCulture));
            if (dto.SecurityType == convDebt)
            {
                EnterPrincipalSum(dto.PrinicipalSum.GetValueOrDefault().ToString(CultureInfo.InvariantCulture));
                EnterInterestRate(dto.InterestRate.GetValueOrDefault().ToString(CultureInfo.InvariantCulture));
                EnterTermInMonths(dto.TermMonths.ToString());
            }
            if (dto.IncludeInBrokerInterface)
                SelectIncludeInBrokerInterface();
            else
                DeselectIncludeInBrokerInterface();
            if (dto.GeneratedStockCertLink)
                SelectGeneratedStockCertificateLink();
            else
                DeselectGeneratedStockCertificateLink();
            if (dto.GeneralBasis.Equals("C"))
                SelectClosePrice();
            if (dto.GeneralBasis.Equals("A"))
                SelectAveragePrice();
        }
    }
}
