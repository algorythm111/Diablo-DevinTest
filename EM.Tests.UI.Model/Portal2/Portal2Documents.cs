using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EM.Tests.UI.Model.Portal2
{
    public class Portal2Documents : Portal2BasePage<Portal2Documents>
    {
        private static readonly string FRAGMENT = "/documents";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.TagName, Using = "app-documents")]
        private IWebElement appdocuments;

        [FindsBy(How = How.CssSelector, Using = "app-doc-list tbody tr")]
        private IList<IWebElement> accountDocuments;

        // statements
        [FindsBy(How = How.CssSelector, Using = "[ng-if*='company.showRptPortfolioStatement ||']")] // TODO fix locator
        private IWebElement statementsCard;

        [FindsBy(How = How.CssSelector, Using = "[formcontrolname='startDate']")]
        private IWebElement startDate;

        [FindsBy(How = How.CssSelector, Using = "[formcontrolname='endDate']")]
        private IWebElement endDate;

        //statements list items
        [FindsBy(How = How.XPath, Using = "//tr[.//a[contains(@href, 'PortfolioStatement.aspx')]]")]
        private IWebElement portfolioStatement;

        [FindsBy(How = How.XPath, Using = "//tr[.//a[contains(@href, 'ACT_PART_HOLDINGS_EPORTAL')]]")]
        private IWebElement holdingStatement;

        [FindsBy(How = How.XPath, Using = "//tr[.//a[contains(@href, 'ACT_OPT_InMoney')]]")]
        private IWebElement optOutstandInTheMoneyStatement;

        [FindsBy(How = How.XPath, Using = "//tr[.//a[contains(@href, 'RSAwardTrxnStatement.aspx')]]")]
        private IWebElement rsuStatement;

        [FindsBy(How = How.XPath, Using = "//tr[.//a[contains(@href, 'ACT_RS_SUMM')]]")]
        private IWebElement releaseSummaryStatement;

        [FindsBy(How = How.XPath, Using = "//tr[.//a[contains(@href, 'ACT003')]]")]
        private IWebElement optionSARExercisesStatement;

        [FindsBy(How = How.XPath, Using = "//tr[.//a[contains(@href, 'ExerciseStatement.aspx')]]")]
        private IWebElement exerciseStatement;

        [FindsBy(How = How.XPath, Using = "//tr[.//a[contains(@href, 'ESPP_PART_SUM')]]")]
        private IWebElement esppPartSumStatement;

        // tax statements
        [FindsBy(How = How.XPath, Using = "//div[@class='card' and .//a[contains(@href, 'FormID=')]]")]
        private IWebElement taxStatementsCard;


#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public Portal2Documents(IWebDriver driver) : this(driver, null) { }

        public Portal2Documents(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(appdocuments);

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                Open(FRAGMENT);
            }
        }

        public IList<AccountDocument> AccountDocuments => accountDocuments.Select(e => new AccountDocument(e, driver)).ToList();

        public bool StatementsCardDisplayed => statementsCard.IsDisplayed();
        public bool TaxStatementsCardDisplayed => taxStatementsCard.IsDisplayed();

        public bool StartDateDisplayed => startDate.IsDisplayed();
        public bool EndDateDisplayed => endDate.IsDisplayed();

        public bool PortfolioStatementDisplayed => portfolioStatement.IsDisplayed();
        public bool HoldingStatementDisplayed => holdingStatement.IsDisplayed();
        public bool OptOutstandInTheMoneyStatementDisplayed => optOutstandInTheMoneyStatement.IsDisplayed();
        public bool RsuStatementDisplayed => rsuStatement.IsDisplayed();
        public bool ReleaseSummaryStatementDisplayed => releaseSummaryStatement.IsDisplayed();
        public bool OptionSARExercisesStatementDisplayed => optionSARExercisesStatement.IsDisplayed();
        public bool ExerciseStatementDisplayed => exerciseStatement.IsDisplayed();
        public bool EsppPartSumStatementDisplayed => esppPartSumStatement.IsDisplayed();

        public class AccountDocument : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(1)")]
            private IWebElement documentTitle;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(2)")]
            private IWebElement documentDescription;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(3)")]
            private IWebElement documentType;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(4)")]
            private IWebElement updated;

            [FindsBy(How = How.CssSelector, Using = "a")]
            private IWebElement view;

#pragma warning restore 649
            #endregion

            public AccountDocument(IWebElement container, IWebDriver driver)
                : base(container)
            {

            }

            public string DocumentTitle => documentTitle.Value();
            public string DocumentDescription => documentDescription.Value();
            public string DocumentType => documentType.Value();
            public string UpdatedAsString => updated.Value();
            public DateTime Updated => DateTime.Parse(UpdatedAsString);

            public void View()
            {
                view.Click();
            }
        }

        public class Statement : BaseComponent
        {
            #region Elements
#pragma warning disable 649
            [FindsBy(How = How.CssSelector, Using = "td:nth-child(1)")]
            private IWebElement name;

            [FindsBy(How = How.CssSelector, Using = "a")]
            private IWebElement view;

#pragma warning restore 649
            #endregion

            public Statement(IWebElement container, IWebDriver driver)
                : base(container)
            {

            }

            public string Name => name.Value();
            public bool ViewEnabled => view.IsDisplayed();

            public void View()
            {

            }
        }
    }
}