using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.OldPortal.Documents
{
    public class DocumentsPage : BaseEmPage<DocumentsPage>
    {
        private const string FRAGMENT = "/documents";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "div.txt-page-title")]
        private IWebElement pageTitle;

        [FindsBy(How = How.CssSelector, Using = "[ng-repeat='doc in displayedCollections.docs']")]
        private IList<IWebElement> accountDocuments;

        [FindsBy(How = How.CssSelector, Using = "[ng-show=\"model=='nodata'\"]")]
        private IWebElement noData;

        [FindsBy(How = How.Id)]
        private IWebElement fromdate;

        [FindsBy(How = How.Id)]
        private IWebElement todate;

        [FindsBy(How = How.CssSelector, Using = "[ng-if='!isFromDateValid']")]
        private IWebElement startDateMessage;

        [FindsBy(How = How.CssSelector, Using = "[ng-if='!isToDateValid']")]
        private IWebElement endDateMessage;

        [FindsBy(How = How.CssSelector, Using = "[ng-if='company.showRptPortfolioStatement'] a")]
        private IWebElement portfolioStatementlink;

        [FindsBy(How = How.CssSelector, Using = "[ng-if='company.showRptHoldingStatement'] a")]
        private IWebElement holdingStatmentlink;

        [FindsBy(How = How.CssSelector, Using = "div[ng-if*='taxStatements']")]
        private IWebElement taxStatements;

        [FindsBy(How = How.CssSelector, Using = "[ng-if='company.showRptRsuStatement'] a")]
        private IWebElement rsAwardStatementlink;

        [FindsBy(How = How.CssSelector, Using = "[ng-if='company.showRptExerciseStatement'] a")]
        private IWebElement exerciseStatementlink;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public DocumentsPage(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(15))
        {
            this.parentPage = parentPage;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.OpenPortal(FRAGMENT);
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PortalHelper.PortalPath);
            this.FragmentEqual(FRAGMENT);

            if (PortalHelper.IsPortalSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[Portal DocumentsPage] Spinner is displayed";
                return false;
            }

            if (pageTitle.Text != "Documents")
            {
                UnableToLoadMessage = "[Portal DocumentsPage] Invalid Title";
                return false;
            }

            if (!noData.IsDisplayed() && AccountDocuments.Count == 0)
            {
                UnableToLoadMessage = "[Portal DocumentsPage] AccountDocuments.Count == 0";
                return false;
            }

            return true;
        }

        // Statements
        public bool PortfolioStatementDisplayed => portfolioStatementlink.IsDisplayed();
        public bool ParticipantHoldingsStatementDisplayed => holdingStatmentlink.IsDisplayed();

        // TODO...

        public bool ExerciseStatementDisplayed => exerciseStatementlink.IsDisplayed();


        public bool FromStatementDisplayed()
        {
            try
            {
                fromdate.WaitDisplayed(2);
            }
            catch (WebDriverTimeoutException)
            {
                //
            }
            return fromdate.IsDisplayed();
        }
        public bool ToStatementDisplayed()
        {
            try
            {
                todate.WaitDisplayed(2);
            }
            catch (WebDriverTimeoutException)
            {
                //
            }
            return todate.IsDisplayed();
        }
        public string FromStatement
        {
            get
            {
                fromdate.WaitDisplayed(15);
                return fromdate.Value();
            }
            set
            {
                fromdate.WaitDisplayed(15);
                fromdate.Set(value);
            }
        }
        public string ToStatement
        {
            get
            {
                todate.WaitDisplayed(15);
                return todate.Value();
            }
            set
            {
                todate.WaitDisplayed(15);
                todate.Set(value);
            }
        }

        public string StartDateMessage => startDateMessage.Text;
        public string EndDateMessage => endDateMessage.Text;


        public bool HoldingStatementDisplayed()
        {
            return holdingStatmentlink.IsDisplayed();
        }
        public bool RsAwardStatementDisplayed()
        {
            return rsAwardStatementlink.IsDisplayed();
        }


        public bool TaxStatementsDisplayed()
        {
            return taxStatements.IsDisplayed();
        }

        public bool StartDateMessageDisplayed => startDateMessage.IsDisplayed();
        public bool EndDateMessageDisplayed => endDateMessage.IsDisplayed();

        public PortfolioStatementPage OpenPortfolioStatementPage()
        {
            var currentHandle = driver.CurrentWindowHandle;
            var newHandle = new PopupWindowFinder(driver, TimeSpan.FromSeconds(10)).Click(portfolioStatementlink);
            driver.SwitchTo().Window(newHandle);
            return new PortfolioStatementPage(driver, currentHandle).Load();
        }

        public HoldingsStatementPage OpenHoldingsStatementPage()
        {
            var currentHandle = driver.CurrentWindowHandle;
            var newHandle = new PopupWindowFinder(driver, TimeSpan.FromSeconds(10)).Click(holdingStatmentlink);
            driver.SwitchTo().Window(newHandle);
            return new HoldingsStatementPage(driver, currentHandle).Load();
        }

        public RestrictedAwardsStatementPage OpenRsStatementPage()
        {
            var currentHandle = driver.CurrentWindowHandle;
            var newHandle = new PopupWindowFinder(driver, TimeSpan.FromSeconds(10)).Click(rsAwardStatementlink);
            driver.SwitchTo().Window(newHandle);
            return new RestrictedAwardsStatementPage(driver, currentHandle).Load();
        }

        public ExerciseStatementPage OpenExerciseStatementPage()
        {
            var currentHandle = driver.CurrentWindowHandle;
            var newHandle = new PopupWindowFinder(driver, TimeSpan.FromSeconds(10)).Click(exerciseStatementlink);
            driver.SwitchTo().Window(newHandle);
            return new ExerciseStatementPage(driver, currentHandle).Load();
        }

        public IReadOnlyList<AccountDocument> AccountDocuments => accountDocuments.Select(e => new AccountDocument(e)).ToList().AsReadOnly();

        public AccountDocument GetAccountDocument(string name)
        {
            var accountDocuments = AccountDocuments;
            log.Debug($"DocumentsPage.GetAccountDocument({name}); accountDocuments.Count = {accountDocuments.Count}");
            return accountDocuments.FirstOrDefault(d => d.Name.Equals(name));
        }

        public class AccountDocument : BaseComponent
        {

            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = ":nth-child(1)")]
            private IWebElement nameElement;

            [FindsBy(How = How.CssSelector, Using = ":nth-child(2)")]
            private IWebElement descriptionElement;

            [FindsBy(How = How.CssSelector, Using = ":nth-child(3)")]
            private IWebElement typeElement;

            [FindsBy(How = How.CssSelector, Using = ":nth-child(4)")]
            private IWebElement updatedElement;

            [FindsBy(How = How.TagName, Using = "a")]
            private IWebElement viewElement;

#pragma warning restore 649
            #endregion

            public AccountDocument(ISearchContext context)
                : base(context)
            {
            }

            public string Name => nameElement.Value();
            public string Description => descriptionElement.Value();
            public string DocumentType => typeElement.Value();
            public string Updated => updatedElement.Value();
            public DateTime UpdatedAsDateTime => DiabloHelper.ParseDate(Updated);

            public void View()
            {
                viewElement.Click();
            }
        }
    }
}
