using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Company
{
    public class CompanyGeneral : BaseEmPage<CompanyGeneral>
    {
        private const string PATH = "/em/Settings/Company/Index";
        private const string FRAGMENT = "/General";

        #region Elements
#pragma warning disable 649

        // Company Profile
        [FindsBy(How = How.Id, Using = "companyProfile.publiclyTraded")]
        private IWebElement PubliclyTradedCheckbox;
        [FindsBy(How = How.Id)]
        private IWebElement id;
        [FindsBy(How = How.Id)]
        private IWebElement companyName;
        [FindsBy(How = How.Id)]
        private IWebElement webAddress;
        [FindsBy(How = How.Id)]
        private IWebElement addressLine1;
        [FindsBy(How = How.Id)]
        private IWebElement addressLine2;
        [FindsBy(How = How.Id)]
        private IWebElement city;
        [FindsBy(How = How.Id)]
        private IWebElement state;
        [FindsBy(How = How.Id)]
        private IWebElement postalCode;

        // Primary Contact
        [FindsBy(How = How.Id)]
        private IWebElement pc_firstName;
        [FindsBy(How = How.Id)]
        private IWebElement pc_middleinitial;
        [FindsBy(How = How.Id)]
        private IWebElement pc_lastName;
        [FindsBy(How = How.Id)]
        private IWebElement pc_addressLine1;
        [FindsBy(How = How.Id)]
        private IWebElement pc_addressLine2;
        [FindsBy(How = How.Id)]
        private IWebElement pc_city;
        [FindsBy(How = How.Id)]
        private IWebElement pc_state;
        [FindsBy(How = How.Id)]
        private IWebElement pc_zip;
        [FindsBy(How = How.Id)]
        private IWebElement pc_phone;
        [FindsBy(How = How.Id)]
        private IWebElement pc_email;

        // General Settings
        [FindsBy(How = How.Id)]
        private IWebElement dateFormat;
        [FindsBy(How = How.Id)]
        private IWebElement currency;
        [FindsBy(How = How.Id)]
        private IWebElement transferAgentId;
        [FindsBy(How = How.Id)]
        private IWebElement dtcIdentifier;
        [FindsBy(How = How.Id)]
        private IWebElement cusip;
        [FindsBy(How = How.Id)]
        private IWebElement stateOfIncorporation;
        [FindsBy(How = How.Id)]
        private IWebElement revertSSOonTermination;
        [FindsBy(How = How.Id)]
        private IWebElement country;
        [FindsBy(How = How.Id)]
        private IWebElement taxId;
        [FindsBy(How = How.Id)]
        private IWebElement useBankingForIncremental;
        [FindsBy(How = How.Id)]
        private IWebElement fixTicker;
        [FindsBy(How = How.Id)]
        private IWebElement participantTaxLocation;
        [FindsBy(How = How.Id)]
        private IWebElement reportParametersOnCsv;

        [FindsBy(How = How.Id)]
        private IWebElement deuPrecision;

        // User-defined fields
        private IList<IWebElement> participantUDFElements => driver.FindElements(By.CssSelector("[id^=participantUDF]")).ToList();
        private IList<IWebElement> participantFlagUDFElements => driver.FindElements(By.CssSelector("[id^=participantFlagUDF]")).ToList();
        private IList<IWebElement> grantUDFElements => driver.FindElements(By.CssSelector("[id^=grantUDF]")).ToList();
        private IList<IWebElement> grantFlagUDFElements => driver.FindElements(By.CssSelector("[id^=grantFlagUDF]")).ToList();

        // FTP Settings
        [FindsBy(How = How.Id)]
        private IWebElement ftp_password;
        [FindsBy(How = How.Id)]
        private IWebElement ftp_expiration;
        [FindsBy(How = How.Id)]

        /*
        IWebElement ftp_host;
        [FindsBy(How = How.Id)]
        IWebElement ftp_login;
        [FindsBy(How = How.Id)]
        IWebElement passwordDbi;
        [FindsBy(How = How.XPath, Using = "//button[contains(Value()(),'TEST DBI FTP CONNECTION')]")]
        IWebElement DbiftpTest;
        */

        // Executinve Compensation Disclosure Information
        [FindsBy(How = How.Id)]
        private IWebElement useTaxableGainFMVFromTransaction;
        [FindsBy(How = How.Id)]
        private IWebElement useMarketPrice;
        [FindsBy(How = How.Id)]
        private IWebElement fmvBasis;
        [FindsBy(How = How.Id)]
        private IWebElement priceDay;
        [FindsBy(How = How.Id)]
        private IWebElement exchangeClosedRule;

#pragma warning restore 649
        #endregion

        private ILoadableComponent parentPage;
        public CompanyActions Actions { get; }

        public CompanyGeneral(IWebDriver driver)
            : this(driver, null) { }

        public CompanyGeneral(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Actions = new CompanyActions(driver);
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(dateFormat);
            this.ElementDisplayed(ftp_password);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = $"[{GetType().Name}] Spinner is displayed";
                return false;
            }

            return true;
        }

        // Company Profile
        public CheckboxElement PubliclyTraded => new CheckboxElement(PubliclyTradedCheckbox);
        public string CompanyId => id.Value();
        public string CompanyName => companyName.Value();
        public string WebSite => webAddress.Value();
        public string AddressLine1 => addressLine1.Value();
        public string AddressLine2 => addressLine2.Value();
        public string City => city.Value();
        public string State => state.Value();
        public string Zip => postalCode.Value();

        // Primary Contact
        public string PrimaryContactFirstName => pc_firstName.Value();
        public string PrimaryContactMiddleName => pc_middleinitial.Value();
        public string PrimaryContactLastName => pc_lastName.Value();
        public string PrimaryContactAddressLine1 => pc_addressLine1.Value();
        public string PrimaryContactAddressLine2 => pc_addressLine2.Value();
        public string PrimaryContactCity => pc_city.Value();
        public string PrimaryContactState => pc_state.Value();
        public string PrimaryContactZip => pc_zip.Value();
        public string PrimaryContactOfficePhone => pc_phone.Value();
        public string PrimaryContactEmail => pc_email.Value();

        // General Settings
        public string DateFormat => dateFormat.Value();
        public DateFormatEnum DateFormatAsEnum => DateFormat.GetValueFromDescription<DateFormatEnum>();
        public string Currency => currency.Value();
        public string TransferAgent => transferAgentId.Value();
        public string DtcIdentifier => dtcIdentifier.Value();
        public string Cusip => cusip.Value();
        public string StateOfIncorporation => stateOfIncorporation.Value();
        public string CountryOfIncorporation => country.Value();
        public string TaxId => taxId.Value();
        public bool TaxIdIsPasswordField => taxId.GetAttribute("type").Equals("password", StringComparison.InvariantCultureIgnoreCase);
        public string UseBankingForIncremental => useBankingForIncremental.Value();
        public bool UseBankingForIncrementalAsBool => new SelectElement(useBankingForIncremental).SelectedOption.GetAttribute("value") == "boolean:true";
        public string FixTicker => fixTicker.Value();
        public string ParticipantTaxLocation => participantTaxLocation.Value();
        public ParticipantTaxLocation ParticipantTaxLocationAsEnum => ParticipantTaxLocation.GetValueFromDescription<ParticipantTaxLocation>();
        public string ReportParametersOnCsv => reportParametersOnCsv.Value();
        public string DeuPrecision => deuPrecision.Value();
        public int DeuPrecisionAsInt => int.Parse(DeuPrecision);
        public CheckboxElement RevertSSOonTermination => new CheckboxElement(revertSSOonTermination);

        // User-defined fields
        public string[] ParticipantUDF => participantUDFElements.Select(x => x.Value()).ToArray();
        public CheckboxElement[] ParticipantFlagUDF => participantFlagUDFElements.Select(x => new CheckboxElement(x)).ToArray();
        public string[] GrantUDF => grantUDFElements.Select(x => x.Value()).ToArray();
        public CheckboxElement[] GrantFlagUDF => grantFlagUDFElements.Select(x => new CheckboxElement(x)).ToArray();

        // Ftp Settings
        public string FtpPassword => ftp_password.Value();
        public string FtpExpirationDate => ftp_expiration.Value();
        public bool FtpPasswordIsPasswordField => ftp_password.GetAttribute("type").Equals("password", StringComparison.InvariantCultureIgnoreCase);

        // Executive Compensation Disclosure Information
        public bool UseTaxableGainFmvFromTransactionSelected => useTaxableGainFMVFromTransaction.Selected;
        public bool UseMarketPrice => useMarketPrice.Selected;

        public string FmvBasis => fmvBasis.Value();
        public FMVBasis FMVBasis => FmvBasis.GetValueFromDescription<FMVBasis>();
        public string PriceDay => priceDay.Value();
        public PriceDay PriceDayAsEnum => PriceDay.GetValueFromDescription<PriceDay>();
        public string ExchangeClosedRule => exchangeClosedRule.Value();
        public ExchangeClosedRule ExchangeClosedRuleAsEnum => ExchangeClosedRule.GetValueFromDescription<ExchangeClosedRule>();

        // Company Profile
        public CompanyGeneral EnterWebSite(string value)
        {
            webAddress.Set(value);
            return this;
        }

        public CompanyGeneral EnterAddress1(string value)
        {
            addressLine1.Set(value);
            return this;
        }

        public CompanyGeneral EnterAddress2(string value)
        {
            addressLine2.Set(value);
            return this;
        }

        public CompanyGeneral EnterCity(string value)
        {
            city.Set(value);
            return this;
        }

        public CompanyGeneral SelectState(string value)
        {
            state.Set(value);
            return this;
        }

        public CompanyGeneral EnterZip(string value)
        {
            postalCode.Set(value);
            return this;
        }

        // Primary Contact

        public CompanyGeneral EnterPrimaryContactFirstName(string value)
        {
            pc_firstName.Set(value);
            return this;
        }

        public CompanyGeneral EnterPrimaryContactMiddleName(string value)
        {
            pc_middleinitial.Set(value);
            return this;
        }

        public CompanyGeneral EnterPrimaryContactLastName(string value)
        {
            pc_lastName.Set(value);
            return this;
        }

        public CompanyGeneral EnterPrimaryContactAddress1(string value)
        {
            pc_addressLine1.Set(value);
            return this;
        }
        public CompanyGeneral EnterPrimaryContactAddress2(string value)
        {
            pc_addressLine2.Set(value);
            return this;
        }

        public CompanyGeneral EnterPrimaryContactCity(string value)
        {
            pc_city.Set(value);
            return this;
        }

        public CompanyGeneral EnterPrimaryContactState(string value)
        {
            pc_state.Set(value);
            return this;
        }

        public CompanyGeneral EnterPrimaryContactZip(string value)
        {
            pc_zip.Set(value);
            return this;
        }

        public CompanyGeneral EnterPrimaryContactOfficePhone(string value)
        {
            pc_phone.Set(value);
            return this;
        }

        public CompanyGeneral EnterPrimaryContactEmail(string value)
        {
            pc_email.Set(value);
            return this;
        }

        // General Settings

        public CompanyGeneral SelectDateFormat(string value)
        {
            dateFormat.Set(value);
            return this;
        }

        public CompanyGeneral SelectDateFormat(DateFormatEnum value)
        {
            return SelectDateFormat(value.GetDescription());
        }

        public CompanyGeneral SelectCurrency(string value)
        {
            currency.Set(value);
            return this;
        }

        public CompanyGeneral SelectTransferAgent(string value)
        {
            transferAgentId.Set(value);
            return this;
        }

        public CompanyGeneral EnterDtcIdentifier(string value)
        {
            dtcIdentifier.Set(value);
            return this;
        }

        public CompanyGeneral EnterCusip(string value)
        {
            cusip.Set(value);
            return this;
        }

        public CompanyGeneral SelectStateOfIncorporation(string value)
        {
            stateOfIncorporation.Set(value);
            return this;
        }

        public CompanyGeneral SelectCountryOfIncorporation(string value)
        {
            country.Set(value);
            return this;
        }

        public CompanyGeneral EnterTaxId(string value)
        {
            taxId.Set(value);
            return this;
        }

        public CompanyGeneral SelectUseBankingForIncremental(string value)
        {
            useBankingForIncremental.Set(value);
            return this;
        }

        public CompanyGeneral SelectUseBankingForIncremental(bool value)
        {
            var val = $"boolean:{value}".ToLower();
            new SelectElement(useBankingForIncremental).SelectByValue(val);
            return this;
        }

        public CompanyGeneral SelectFixSecurityId(string value)
        {
            fixTicker.Set(value);
            return this;
        }

        public CompanyGeneral SelectParticipantTaxLocation(string value)
        {
            participantTaxLocation.Set(value);
            return this;
        }

        public CompanyGeneral SelectParticipantTaxLocation(ParticipantTaxLocation value)
        {
            return SelectParticipantTaxLocation(value.GetDescription());
        }

        public CompanyGeneral SelectReportParametersOnCsv(string value)
        {
            reportParametersOnCsv.Set(value);
            return this;
        }

        public CompanyGeneral EnterDeuPrecision(string value)
        {
            deuPrecision.Set(value);
            return this;
        }

        public CompanyGeneral EnterDeuPrecision(int value)
        {
            return EnterDeuPrecision(value.ToString());
        }

        // User-defined fields

        public CompanyGeneral EnterGrantUDF(int index, string value)
        {
            grantUDFElements[index].Set(value);
            return this;
        }

        public CompanyGeneral EnterGrantUDFs(IList<string> values)
        {
            for (int i = 0; i < grantUDFElements.Count; i++)
                grantUDFElements[i].Set(values[i]);
            return this;
        }

        public CompanyGeneral EnterParticipantUDF(int index, string value)
        {
            participantUDFElements[index].Set(value);
            return this;
        }

        public CompanyGeneral EnterParticipantUDFs(IList<string> values)
        {
            for (int i = 0; i < participantUDFElements.Count; i++)
                participantUDFElements[i].Set(values[i]);
            return this;
        }

        // Ftp Settings

        public CompanyGeneral EnterFtpPassword(string value)
        {
            ftp_password.Set(value);
            return this;
        }

        // Executive Compensation Disclosure Information

        public CompanyGeneral SelectUseTaxableGainFmvFromTransaction()
        {
            useTaxableGainFMVFromTransaction.Click();
            return this;
        }

        public CompanyGeneral SelectUseMarketPrice()
        {
            useMarketPrice.Click();
            return this;
        }

        public CompanyGeneral SelectBasis(string value)
        {
            fmvBasis.Set(value);
            return this;
        }

        public CompanyGeneral SelectBasis(FMVBasis value)
        {
            return SelectBasis(value.GetDescription());
        }

        public CompanyGeneral SelectPriceDay(string value)
        {
            priceDay.Set(value);
            return this;
        }

        public CompanyGeneral SelectPriceDay(PriceDay value)
        {
            return SelectPriceDay(value.GetDescription());
        }

        public CompanyGeneral SelectExchangeClosedRule(string value)
        {
            exchangeClosedRule.Set(value);
            return this;
        }

        public CompanyGeneral SelectExchangeClosedRule(ExchangeClosedRule value)
        {
            return SelectExchangeClosedRule(value.GetDescription());
        }
    }
}
