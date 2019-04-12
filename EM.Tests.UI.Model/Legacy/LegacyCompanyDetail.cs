using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Specialized;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Legacy
{
    public class LegacyCompanyDetail : BaseLegacyPage<LegacyCompanyDetail>
    {
        private const string PATH = "/sys/system_admin/companydetail.aspx";
        private static readonly Regex CompanyIdRegex = new Regex(@"(?<=c=)([0-9]{6,})", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        #region Elements
#pragma warning disable 649

        // Actions
        [FindsBy(How = How.Id, Using = "CancelButton")]
        private IWebElement cancelButton;

        [FindsBy(How = How.Id, Using = "SaveChangesButton")]
        private IWebElement saveChangesButton;

        [FindsBy(How = How.Id, Using = "btnBrokerTransDetails")]
        private IWebElement btnBrokerTransDetails;

        [FindsBy(How = How.Id, Using = "DeleteButton")]
        private IWebElement deleteButton;

        [FindsBy(How = How.Id, Using = "delete_company_ConfirmButton")]
        private IWebElement delete_company_ConfirmButton;

        [FindsBy(How = How.Id, Using = "DeleteAwards")]
        private IWebElement deleteAwards;

        [FindsBy(How = How.Id, Using = "DeleteFiscal")]
        private IWebElement deleteFiscal;

        [FindsBy(How = How.Id, Using = "DeleteParticipants")]
        private IWebElement deleteParticipants;

        [FindsBy(How = How.Id, Using = "DeleteFVO")]
        private IWebElement deleteFVO;

        [FindsBy(How = How.Id, Using = "DeleteESPP")]
        private IWebElement deleteESPP;

        [FindsBy(How = How.Id, Using = "lbBranding")]
        private IWebElement lbBranding;

        [FindsBy(How = How.Id, Using = "lbAnalytics")]
        private IWebElement lbAnalytics;


        [FindsBy(How = How.CssSelector, Using = "#BodyTable > tbody > tr:nth-child(1) > td > font[color='red'] > b")]
        private IWebElement errorMsg;

        // Company Information

        [FindsBy(How = How.Id)]
        private IWebElement txtCompanyName;

        [FindsBy(How = How.Id)]
        private IWebElement txtClientCompID;

        [FindsBy(How = How.Id)]
        private IWebElement txtFTPPassword;



        [FindsBy(How = How.Id)]
        private IWebElement txtSessionTimeOut;

        [FindsBy(How = How.Id)]
        private IWebElement lnkApplySessionTimeout;

        [FindsBy(How = How.Id)]
        private IWebElement overrideFtpPasswordExpire;

        [FindsBy(How = How.Id)]
        private IWebElement netsuiteCaseNumber;

        // EASi Extras Setup

        // Accounting/Stock Information
        [FindsBy(How = How.Id)]
        private IWebElement txtFiscalYearEnd;

        [FindsBy(How = How.Id)]
        private IWebElement txtFedTaxBracket;


        // Primary Contact    

        [FindsBy(How = How.Id)]
        private IWebElement txtPCFirstName;

        [FindsBy(How = How.Id)]
        private IWebElement txtPCLastName;

#pragma warning restore 649
        #endregion

        private int? companyId;
        private ILoadableComponent parentPage;

        public LegacyCompanyDetail(IWebDriver driver)
            : this(driver, null, null)
        { }


        public LegacyCompanyDetail(IWebDriver driver, int? companyId, ILoadableComponent parentPage)
            : base(driver)
        {
            this.companyId = companyId;
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            ElementDisplayed(txtSessionTimeOut);

            if (companyId.HasValue && companyId.Value != CompanyId)
            {
                SetUnableToLoadMessageAndThrow("Invalid companyId");
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && companyId.HasValue)
            {
                parentPage.Load();
                Open(PATH, new NameValueCollection() { { "c", companyId.ToString() } });
            }
        }

        public int CompanyId => int.Parse(CompanyIdRegex.Match(driver.Url).Value);

        public string ErrorMessage => errorMsg.Value();

        public string CompanyName => txtCompanyName.Value();
        public string ClientCompanyId => txtClientCompID.Value();
        public string FiscalYearEnd => txtFiscalYearEnd.Value();
        public decimal EffectiveTaxRate => decimal.Parse(txtFedTaxBracket.Value());
        public string PCFirstName => txtPCFirstName.Value();
        public string PCLastName => txtPCLastName.Value();

        // Actions

        public LegacyCompanyList ExitWithoutSaving()
        {
            cancelButton.Click();
            return new LegacyCompanyList(driver).Load();
        }

        public LegacyCompanyList SaveAndExit()
        {
            saveChangesButton.Click();
            return new LegacyCompanyList(driver).Load();
        }

        public LegacyCompanyDetail SaveAndExitExpectingError()
        {
            saveChangesButton.Click();

            new WebDriverWait(driver, TimeSpan.FromSeconds(12)).Until(d => errorMsg.IsDisplayed() && ErrorMessage != "");

            return new LegacyCompanyDetail(driver).Load();
        }

        public void BrokerTransDetails()
        {
            btnBrokerTransDetails.Click();
            throw new NotImplementedException();
        }

        public LegacyCompanyList Delete()
        {
            deleteButton.Click();
            delete_company_ConfirmButton.ClickOnceReady();
            return new LegacyCompanyList(driver).Load();
        }

        public void DeleteAwardsAction()
        {
            deleteAwards.Click();
            throw new NotImplementedException();
        }

        public void DeleteFiscalPeriod()
        {
            deleteFiscal.Click();
            throw new NotImplementedException();
        }

        public void DeleteParticipants()
        {
            deleteParticipants.Click();
            throw new NotImplementedException();
        }

        public void DeleteFVO()
        {
            deleteFVO.Click();
            throw new NotImplementedException();
        }

        public void DeleteEspp()
        {
            deleteESPP.Click();
            throw new NotImplementedException();
        }

        public void Branding()
        {
            lbBranding.Click();
            throw new NotImplementedException();
        }

        public void Analytics()
        {
            lbAnalytics.Click();
            throw new NotImplementedException();
        }

        // Company Information

        public LegacyCompanyDetail EnterCompanyName(string value)
        {
            txtCompanyName.Set(value);
            return this;
        }

        public LegacyCompanyDetail EnterClientCompanyId(string value)
        {
            txtClientCompID.Set(value);
            return this;
        }

        public LegacyCompanyDetail EnterFtpPassword(string value)
        {
            txtFTPPassword.Set(value);
            return this;
        }

        public LegacyCompanyDetail EnterSessionTimeout(string value)
        {
            txtSessionTimeOut.Set(value);
            return this;
        }

        public LegacyCompanyDetail ApplySessionTimeout()
        {
            lnkApplySessionTimeout.Click();
            return new LegacyCompanyDetail(driver).Load();
        }

        public LegacyCompanyDetail SelectOverrideFtpPasswordExpiration(bool value)
        {
            if (overrideFtpPasswordExpire.Selected != value)
                overrideFtpPasswordExpire.Click();
            return this;
        }

        public LegacyCompanyDetail EnterNetsuiteCaseNumber(string value)
        {
            netsuiteCaseNumber.Set(value);
            return this;
        }

        // Accounting/Stock Information
        public LegacyCompanyDetail EntertFiscalYearEnd(string value)
        {
            txtFiscalYearEnd.Set(value);
            return this;
        }

        public LegacyCompanyDetail EnterEffectiveTaxRate(decimal value)
        {
            txtFedTaxBracket.Set(value.ToString());
            return this;
        }

        // Primary Contact    
        public LegacyCompanyDetail EntertPrimaryContactFirstName(string value)
        {
            txtPCFirstName.Set(value);
            return this;
        }

        public LegacyCompanyDetail EntertPrimaryContactLastName(string value)
        {
            txtPCLastName.Set(value);
            return this;
        }
    }
}
