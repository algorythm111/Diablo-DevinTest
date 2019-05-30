using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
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
    public class NewSeedCapitalConversionIssuance : BaseEmPage<NewSeedCapitalConversionIssuance>
    {
        private const string PATH = "/em/Administration/Transactions/SeedCapital";
        private const string FRAGMENT = "/Convert/Issuance";

        public static class Column
        {
            public static readonly string Id = "ID";
            public static readonly string Name = "NAME";
            public static readonly string ParticipantId = "PARTICIPANT ID";
            public static readonly string DebtId = "DEBT ID";
            public static readonly string PrincipalIssued = "PRINCIPAL ISSUED";
            public static readonly string IssueDate = "ISSUE DATE";
            public static readonly string InterestAccrued = "INTEREST ACCRUED";
            public static readonly string InterestStartDate = "INTEREST START DATE";
            public static readonly string CashResidual = "CASH RESIDUAL";
            public static readonly string InterestPaid = "INTEREST PAID";
            public static readonly string IssueStatus = "ISSUE STATUS";
            public static readonly string SecurityHolderCategory = "SECURITY HOLDER CATEGORY";
            public static readonly string DebtConverted = "DEBT CONVERTED";
            public static readonly string ConversionSecurity = "CONVERSION SECURITY";
            public static readonly string InterestRate = "INTEREST RATE";
            public static readonly string TotalConversionAmount = "TOTAL CONVERSION AMOUNT";
            public static readonly string DebtName = "DEBT NAME";
            public static readonly string FractionalSharePayoutType = "FRACTIONAL SHARE PAYOUT TYPE";
            public static readonly string EstimatedConversionShares = "ESTIMATED CONVERSION SHARES";
            public static readonly string SecurityName = "SECURITY NAME";
        }

        #region  Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.XPath, Using = "//button[contains(@ng-click, 'previousStep()')]")]
        private IWebElement backButton;

        [FindsBy(How = How.XPath, Using = "//button[contains(@ng-click, 'nextStep()')]")]
        private IWebElement nextButton;

        [FindsBy(How = How.CssSelector, Using = "[name='Issuance Selection'] .title-bar h1")]
        private IWebElement header;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement uiGridContainer;

#pragma warning restore 649, 169
        #endregion

        readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public NewSeedCapitalConversionIssuance(IWebDriver driver, ILoadableComponent parentPage = null)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, uiGridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            FragmentEqual(FRAGMENT);
            ElementDisplayed(header);
            ElementDisplayed(uiGridContainer);
            EnsureSpinnerInactive();

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
            Grid.Load();
        }

        public NewSeedCapitalConversionDetails Next()
        {
            nextButton.Click();
            return new NewSeedCapitalConversionDetails(driver).Load();
        }

        public NewSeedCapitalConversionIssuance SelectByParticipantCode(params string[] participantCodes)
        {
            foreach (var code in participantCodes)
            {
                Grid.FilterBy(Column.ParticipantId, code);
                Grid.SelectRow(0);
            }
            return this;
        }

        public NewSeedCapitalConversionIssuance SelectByDebtId(params string[] debtIds)
        {
            foreach (var id in debtIds)
            {
                Grid.FilterBy(Column.DebtId, id);
                Grid.SelectRow(0);
            }
            return this;
        }
    }
}
