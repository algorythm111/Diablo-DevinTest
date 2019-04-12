using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs
{
    public class ParticipantDetailsCompensation : BaseEmPage<ParticipantDetailsCompensation>
    {
        private const string PATH = "/em/Administration/Participants/Detail/{id}";
        private const string PATH_REGEXP = "(?i)/em/Administration/Participants/Detail/[\\d]+";
        private const string FRAGMENT = "/Compensation";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement taxyear;

        [FindsBy(How = How.Id)]
        private IWebElement ytdamount;

        [FindsBy(How = How.Id)]
        private IWebElement ytdsuppamount;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.setCompensation()']")]
        private IWebElement setCompensation;

        private IList<IWebElement> itemElements => driver.FindElements(By.XPath("//div[contains(@class, 'ui-grid-render-container-body')]//div[contains(@class, 'ui-grid-row')]"));

#pragma warning restore 649
        #endregion

        private readonly string id;
        private readonly ILoadableComponent parentPage;

        public ParticipantDetailsActions Actions { get; }

        public ParticipantDetailsCompensation(IWebDriver driver) : this(driver, null, null) { }

        public ParticipantDetailsCompensation(IWebDriver driver, string id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.id = id;
            this.parentPage = parentPage;

            Actions = new ParticipantDetailsActions(driver);
        }


        protected override bool EvaluateLoadedStatus()
        {
            if (getPath() != null && !driver.CurrentPathEqualsTo(getPath()))
            {
                UnableToLoadMessage = "[ParticipantDetailsCompensation] invalid path";
                return false;
            }

            else if (!driver.CurrentPathMatches(PATH_REGEXP))
            {
                UnableToLoadMessage = "[ParticipantDetailsCompensation] path does not match regexp";
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[ParticipantDetailsCompensation] invalid fragment";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ParticipantDetailsCompensation] spinner is displayed";
                return false;
            }

            driver.WaitForPendingRequestsAndDigestCycle();

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && getPath() != null)
            {
                parentPage.Load();
                driver.Open(getPath(), FRAGMENT);
            }
        }

        private string getPath()
        {
            if (!string.IsNullOrEmpty(id))
            {
                return PATH.Replace("{id}", id);
            }
            return null;
        }

        public ParticipantDetailsCompensation EnterTaxYear(string value)
        {
            taxyear.Set(value);
            return this;
        }

        public ParticipantDetailsCompensation EnterTaxYear(int value)
        {
            return EnterTaxYear(value.ToString());
        }

        public ParticipantDetailsCompensation EnterAmount(string value)
        {
            ytdamount.Set(value);
            return this;
        }

        public ParticipantDetailsCompensation EnterAmount(decimal value)
        {
            return EnterAmount(value.ToString());
        }

        public ParticipantDetailsCompensation EnterSuplementalAmount(string value)
        {
            ytdsuppamount.Set(value);
            return this;
        }

        public ParticipantDetailsCompensation EnterSuplementalAmount(decimal value)
        {
            return EnterSuplementalAmount(value.ToString());
        }

        public void ClickSet()
        {
            setCompensation.Click();
        }

        public ParticipantDetailsCompensation Set()
        {
            ClickSet();
            // new Alert(driver).ExpectingSucccess("Compensation not saved").Load(); // TODO alert message no longer appears upon adding Bug?
            return this;
        }

        public ParticipantDetailsCompensation Set(int year, decimal ytd, decimal supp)
        {
            EnterTaxYear(year);
            EnterAmount(ytd);
            EnterSuplementalAmount(supp);
            return Set();
        }

        public IReadOnlyList<Item> Items => itemElements.Select(e => new Item(e, driver)).ToList().AsReadOnly();


        public class Item : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(1)[role='gridcell']")]
            private IWebElement taxYear;

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(2)[role='gridcell']")]
            private IWebElement ytdAmount;

            [FindsBy(How = How.CssSelector, Using = "div:nth-child(3)[role='gridcell']")]
            private IWebElement ytdSupp;

#pragma warning restore 649
            #endregion

            private ISearchContext context;
            private IWebDriver driver;

            public Item(ISearchContext context, IWebDriver driver)
                : base(context)
            {
                this.context = context;
                this.driver = driver;
            }

            public string TaxYear => taxYear.Value();
            public int TaxYearAsInt => int.Parse(TaxYear);
            public string YtdAmount => ytdAmount.Value();
            public decimal YtdAmountAsDecimal => decimal.Parse(YtdAmount, NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands);
            public string YtdSupplementalAmount => ytdSupp.Value();
            public decimal YtdSupplementalAmountAsDecimal => decimal.Parse(YtdSupplementalAmount, NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands);

            public Item EnterTaxYear(string value)
            {
                EditCell(taxYear, value);
                return this;
            }

            public Item EnterYtdAmount(string value)
            {
                EditCell(ytdAmount, value);
                return this;
            }

            public Item EnterYtdAmount(decimal value)
            {
                return EnterYtdAmount(value.ToString());
            }

            public Item EnterYtdSupplementalAmount(string value)
            {
                EditCell(ytdSupp, value);
                return this;
            }

            public Item EnterYtdSupplementalAmount(decimal value)
            {
                return EnterYtdSupplementalAmount(value.ToString());
            }

            private void EditCell(IWebElement ytdAmount, string value)
            {
                ytdAmount.DoubleClick();
                var inputElement = new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d =>
                        context.FindElements(By.CssSelector("form > input")).FirstOrDefault()
                    );

                inputElement.SendKeys(value);
                inputElement.SendKeys(Keys.Enter);

                new WebDriverWait(driver, TimeSpan.FromSeconds(30)).Until(d =>
                        !Alert.IsSpinningAlertDisplayed(driver) &&
                        !DiabloHelper.HasPendingRequests(driver) &&
                        Alert.IsSuccessAlertDisplayed(driver)
                    );
            }
        }
    }
}
