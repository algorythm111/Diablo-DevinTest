using EM.DTO.Securities;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using FluentValidation;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs
{
    public class AuthorizedShares : SlowLoadableComponentEx<AuthorizedShares>
    {
        string PATH(string secId) => $"/em/Settings/Securities/Detail{secId}";
        const string FRAGMENT = "/AuthorizedShares";

        #region Elements
#pragma warning disable 649

        // Add form elements
        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newAuthShareForm']//*[@name='authorizationDate']")]
        IWebElement authorizationDate;

        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newAuthShareForm']//*[@ng-model='ctrl.authShare.shares']")]
        IWebElement authorizedShares;

        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newAuthShareForm']//*[@ng-model='ctrl.authShare.comment']")]
        IWebElement comment;

        [FindsBy(How = How.XPath, Using = "//*[@ng-form='newAuthShareForm']//*[@ng-click='ctrl.addNew()']")]
        IWebElement addNew;

        // List of added elements below the form
        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'securityDetail.authorizedShares')]")]
        IList<IWebElement> Entries;

#pragma warning restore 649
        #endregion

        private string id;
        private ILoadableComponent parentPage;

        public AuthorizedShares(IWebDriver driver, ILineWriter output) : this(driver, output, null, null) { }

        /// <summary>
        /// Security Details / Authorized Shares tab
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="output"></param>
        /// <param name="id"></param>
        /// <param name="parentPage"></param>
        public AuthorizedShares(IWebDriver driver, ILineWriter output, string id, ILoadableComponent parentPage)
            : base(driver, output, TimeSpan.FromSeconds(30))
        {
            PageFactory.InitElements(driver, this);

            this.id = id;
            this.parentPage = parentPage;
        }
        string Nuller(string value)
        {
            if (value == null)
                return value;
            return "/" + value;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && PATH(Nuller(id)) != null)
            {
                parentPage.Load();
                driver.Open(PATH(Nuller(id)), FRAGMENT);
            }
        }

        // TODO: fails when id is null and doesn't print UnableToLoadMessage on load failure
        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(authorizationDate);

            if (!driver.CurrentPathMatches(PATH(Nuller(id))))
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

            output.WriteLine("[AuthorizedShares] Loaded!");
            return true;
        }

        public bool DateFlagged => DiabloHelper.IsInvalid(authorizationDate);
        public bool AuthorizedSharesFlagged => DiabloHelper.IsInvalid(authorizedShares);

        public AuthorizedShares EnterDate(string value)
        {
            authorizationDate.Set(value);
            return this;
        }

        public AuthorizedShares EnterDate(DateTime value)
        {
            return EnterDate(DiabloHelper.Date(value));
        }

        public AuthorizedShares EnterShares(string value)
        {
            authorizedShares.Set(value);
            return this;
        }

        public AuthorizedShares EnterShares(decimal value)
        {
            return EnterShares(value.ToString());
        }

        public AuthorizedShares EnterComment(string value)
        {
            comment.Set(value);
            return this;
        }

        public AuthorizedShares AddNew()
        {
            addNew.Click();
            return this;
        }

        public AuthorizedShares AddNew(DateTime date, decimal shares, string comment = null)
        {
            EnterDate(date);
            EnterShares(shares);
            if (comment != null) EnterComment(comment);
            return AddNew();
        }

        public Alert AddNewExpectingError()
        {
            addNew.Click();
            return new Alert(driver, output).ExpectingError().Load();
        }

        public IReadOnlyList<Item> Items
        {
            get
            {
                return Entries.Select(e => new Item(e, driver, output)).ToList();
            }
        }

        public bool AddNewButtonDisplayed { get { return addNew.IsDisplayed(); } }

        public AuthorizedShares EnterData(SecurityDTO dto)
        {

            var authorizedShare = dto.AuthorizedShares.FirstOrDefault();
            if (authorizedShare != null)
            {
                EnterDate(authorizedShare.AuthorizationDate);
                authorizedShares.ClearAndSendKey(authorizedShare.Shares.ToString(CultureInfo.InvariantCulture));
                comment.ClearAndSendKey(authorizedShare.Comment);
            }
            AddNew();
            return this;
        }

        public void UpdateData(SecurityDTO dto)
        {
            var authorizedShare = dto.AuthorizedShares.FirstOrDefault();
            if (authorizedShare != null)
            {
                Items.First().EnterDate(authorizedShare.AuthorizationDate);
                Items.First().EnterShares(authorizedShare.Shares);
                Items.First().EnterComment(authorizedShare.Comment);
            }
        }

        public class Item
        {
#pragma warning disable 649
            [FindsBy(How = How.Name, Using = "authorizationDate")]
            IWebElement authorizationDate;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='authShare.shares']")]
            IWebElement authorizedShares;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='authShare.comment']")]
            IWebElement comment;

            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteShare($index)']")]
            IWebElement delete;
#pragma warning restore 649

            IWebDriver driver;
            IWebElement container;
            ILineWriter output;

            public Item(IWebElement container, IWebDriver driver, ILineWriter output)
            {
                PageFactory.InitElements(container, this);
                this.container = container;
                this.driver = driver;
                this.output = output;
            }

            public string AuthorizationDate => authorizationDate.Value();
            public DateTime AuthorizationDateAsDateTime => DiabloHelper.ParseDate(AuthorizationDate);
            public string AuthorizationShares => authorizedShares.Value();
            public decimal AuthorizationSharesAsDecimal => decimal.Parse(AuthorizationShares);
            public string Comment => comment.Value();

            public Item EnterDate(string value)
            {
                authorizationDate.ClearAndSendKey(value);
                return this;
            }

            public Item EnterDate(DateTime value)
            {
                return EnterDate(DiabloHelper.Date(value));
            }

            public Item EnterShares(string value)
            {
                authorizedShares.ClearAndSendKey(value);
                return this;
            }

            public Item EnterShares(decimal value)
            {
                return EnterShares(value.ToString());
            }

            public Item EnterComment(string value)
            {
                comment.ClearAndSendKey(value);
                return this;
            }

            public void ClickDelete()
            {
                delete.Click();
            }

            public AuthorizedShares DeleteAndConfirm()
            {
                ClickDelete();
                new ConfirmDialog(driver, output).Load().Ok();
                return new AuthorizedShares(driver, output).Load();
            }

            public void ClickDeleteAndCancel()
            {
                ClickDelete();
                new ConfirmDialog(driver, output).Load().Cancel();
            }
        }

        public string FirstItemAuthorizationDateValue { get { return Items.First().AuthorizationDate; } }
        public string FirstItemAuthorizationSharesValue { get { return Items.First().AuthorizationShares; } }
        public string FirstItemCommentValue { get { return Items.First().Comment; } }
    }

    public class AuthorizedSharesSaveValidator : AbstractValidator<AuthorizedShares>
    {
        public AuthorizedSharesSaveValidator(SecurityDTO dto)
        {
            var authorizeShare = dto.AuthorizedShares.FirstOrDefault();
            if (authorizeShare != null)
            {
                RuleFor(x => x.FirstItemAuthorizationDateValue).Equal(DiabloHelper.Date(authorizeShare.AuthorizationDate));
                RuleFor(x => x.FirstItemAuthorizationSharesValue).Equal(authorizeShare.Shares.ToString("#,##"));
                RuleFor(x => x.FirstItemCommentValue).Equal(authorizeShare.Comment);
            }
        }
    }
}
