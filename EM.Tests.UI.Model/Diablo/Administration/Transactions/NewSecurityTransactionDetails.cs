using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class NewSecurityTransactionDetails : BaseEmPage<NewSecurityTransactionDetails>
    {
        const string PATH = "/EM/Administration/Transactions/Index";
        const string FRAGMENT = "/Transactions/SecurityTransactions/NewTransaction/CompleteDetails";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement certificateNumber;

        [FindsBy(How = How.Id)]
        IWebElement securityIssued;

        [FindsBy(How = How.Id)]
        IWebElement certificatePrefix;

        [FindsBy(How = How.Id)]
        IWebElement issueDate;

        [FindsBy(How = How.Id)]
        IWebElement sharePrice;

        [FindsBy(How = How.Id)]
        IWebElement sharesIssued;

        [FindsBy(How = How.Id)]
        IWebElement issueType;

        [FindsBy(How = How.Id)]
        IWebElement comment;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;

        public NewSecurityTransactionDetails(IWebDriver driver)
            : this(driver, null) { }

        public NewSecurityTransactionDetails(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(certificateNumber);

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        public string CertificatePrefix => certificatePrefix.Value();
        public string CertificateNumber => certificateNumber.Value();
        public string IssueType => issueType.Value();

        // ---

        public NewSecurityTransactionDetails EnterCertificateNumber(string value)
        {
            certificateNumber.Set(value);
            return this;
        }

        public NewSecurityTransactionDetails SelectSecurityIssued(string value)
        {
            securityIssued.Set(value);
            return this;
        }

        public NewSecurityTransactionDetails EnterIssueDate(string value)
        {
            issueDate.Set(value);
            return this;
        }

        public NewSecurityTransactionDetails EnterIssueDate(DateTime value)
        {
            return EnterIssueDate(DiabloHelper.Date(value));
        }

        public NewSecurityTransactionDetails EnterSharePrice(string value)
        {
            sharePrice.Set(value);
            return this;
        }

        public NewSecurityTransactionDetails EnterSharePrice(decimal value)
        {
            return EnterSharePrice(value.ToString());
        }

        public NewSecurityTransactionDetails EnterSharesIssued(string value)
        {
            sharesIssued.Set(value);
            return this;
        }

        public NewSecurityTransactionDetails EnterSharesIssued(int value)
        {
            return EnterSharesIssued(value.ToString());
        }

        public NewSecurityTransactionDetails EnterComment(string value)
        {
            comment.Set(value);
            return this;
        }
    }
}
