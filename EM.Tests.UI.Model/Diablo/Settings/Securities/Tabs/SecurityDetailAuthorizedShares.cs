using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs
{
    public class SecurityDetailAuthorizedShares : BaseEmPage<SecurityDetailAuthorizedShares>
    {
        private const string FRAGMENT = "/AuthorizedShares";

        #region Elements
#pragma warning disable 649

        // Add form elements
        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newAuthShareForm']//*[@name='authorizationDate']")]
        private IWebElement authorizationDate;

        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newAuthShareForm']//*[@ng-model='ctrl.authShare.shares']")]
        private IWebElement authorizedShares;

        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newAuthShareForm']//*[@ng-model='ctrl.authShare.comment']")]
        private IWebElement comment;

        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newAuthShareForm']//*[@ng-click='ctrl.addNew()']")]
        private IWebElement addNew;

        // List of added elements below the form
        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'securityDetail.authorizedShares')]")]
        private IList<IWebElement> Entries;

#pragma warning restore 649
        #endregion

        private int? id;
        private ILoadableComponent parentPage;

        private string Path() => $"/em/Settings/Securities/Detail" + (id == null ? "" : $"/{id}");

        public SecurityDetailAuthorizedShares(IWebDriver driver)
            : this(driver, null, null) { }

        /// <summary>
        /// Security Details / Authorized Shares tab
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="id"></param>
        /// <param name="parentPage"></param>
        public SecurityDetailAuthorizedShares(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.id = id;
            this.parentPage = parentPage;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && id != null)
            {
                parentPage.Load();
                driver.Open(Path(), FRAGMENT);
            }
        }

        // TODO: fails when id is null and doesn't print UnableToLoadMessage on load failure
        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(authorizationDate);

            if (!driver.CurrentPathMatches(Path()))
            {
                UnableToLoadMessage = "[AuthorizedShares] Invalid path";
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[AuthorizedShares] Invalid fragment";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[AuthorizedShares] Spinner is displayed";
                return false;
            }

            return true;
        }

        public bool DateFlagged => DiabloHelper.IsInvalid(authorizationDate);
        public bool AuthorizedSharesFlagged => DiabloHelper.IsInvalid(authorizedShares);

        public SecurityDetailAuthorizedShares EnterDate(string value)
        {
            authorizationDate.Set(value);
            return this;
        }

        public SecurityDetailAuthorizedShares EnterDate(DateTime value)
        {
            return EnterDate(DiabloHelper.Date(value));
        }

        public SecurityDetailAuthorizedShares EnterShares(string value)
        {
            authorizedShares.Set(value);
            return this;
        }

        public SecurityDetailAuthorizedShares EnterShares(decimal value)
        {
            return EnterShares(value.ToString());
        }

        public SecurityDetailAuthorizedShares EnterComment(string value)
        {
            comment.Set(value);
            return this;
        }

        public SecurityDetailAuthorizedShares AddNew()
        {
            addNew.Click();
            return this;
        }

        public SecurityDetailAuthorizedShares AddNew(DateTime date, decimal shares, string comment = null)
        {
            EnterDate(date);
            EnterShares(shares);
            if (comment != null) EnterComment(comment);
            return AddNew();
        }

        public Alert AddNewExpectingError()
        {
            addNew.Click();
            return new Alert(driver).ExpectingError().Load();
        }

        public IReadOnlyList<Item> Items => Entries.Select(e => new Item(e, driver)).ToList().AsReadOnly();

        public bool AddNewButtonDisplayed => addNew.IsDisplayed();

        public class Item : BaseComponent
        {

            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.Name, Using = "authorizationDate")]
            private IWebElement authorizationDate;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='authShare.shares']")]
            private IWebElement authorizedShares;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='authShare.comment']")]
            private IWebElement comment;

            [FindsBy(How = How.CssSelector, Using = ".error-msg")]
            private IWebElement error;

            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteShare($index)']")]
            private IWebElement delete;

#pragma warning restore 649
            #endregion

            private IWebDriver driver;
            private IWebElement container;

            public Item(IWebElement container, IWebDriver driver)
                : base(container)
            {
                this.container = container;
                this.driver = driver;
            }

            public string AuthorizationDate => authorizationDate.Value();
            public DateTime AuthorizationDateAsDateTime => DiabloHelper.ParseDate(AuthorizationDate);
            public string AuthorizationShares => authorizedShares.Value();
            public decimal AuthorizationSharesAsDecimal => decimal.Parse(AuthorizationShares);
            public string Comment => comment.Value();
            public bool ErrorMessageDisplayed => error.IsDisplayed();
            public string ErrorMessage => error.Value();

            public Item EnterDate(string value)
            {
                authorizationDate.Set(value);
                return this;
            }

            public Item EnterDate(DateTime value)
            {
                return EnterDate(DiabloHelper.Date(value));
            }

            public Item EnterShares(string value)
            {
                authorizedShares.Set(value);
                return this;
            }

            public Item EnterShares(decimal value)
            {
                return EnterShares(value.ToString());
            }

            public Item EnterComment(string value)
            {
                comment.Set(value);
                return this;
            }

            public void ClickDelete()
            {
                delete.Click();
            }

            public SecurityDetailAuthorizedShares DeleteAndConfirm()
            {
                ClickDelete();
                new ConfirmDialog(driver).Load().Ok();
                return new SecurityDetailAuthorizedShares(driver).Load();
            }

            public void ClickDeleteAndCancel()
            {
                ClickDelete();
                new ConfirmDialog(driver).Load().Cancel();
            }
        }
    }
}
