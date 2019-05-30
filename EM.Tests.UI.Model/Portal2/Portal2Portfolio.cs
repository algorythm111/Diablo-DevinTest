using EM.BusinessLogic.Awards.Enums;
using EM.Entities.Helpers;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Globalization;

namespace EM.Tests.UI.Model.Portal2
{
    public class Portal2Portfolio : Portal2BasePage<Portal2Portfolio>
    {
        private static readonly string FRAGMENT = "/grants";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.TagName, Using = "app-portfolio")]
        private IWebElement appportfolio;


        [FindsBy(How = How.CssSelector, Using = "app-grants-listing-grid table")]
        private IWebElement stockOptions;

        [FindsBy(How = How.CssSelector, Using = "app-grants-awards-grid table")]
        private IWebElement restrictedAwards;

        [FindsBy(How = How.CssSelector, Using = "app-performance-options-grid table")]
        private IWebElement performanceOptions;

        [FindsBy(How = How.CssSelector, Using = "app-performance-awards-grid table")]
        private IWebElement performanceAwards;

        [FindsBy(How = How.CssSelector, Using = "app-cash-dividends-grid table")]
        private IWebElement cashDividends;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public Portal2Portfolio(IWebDriver driver) : this(driver, null) { }

        public Portal2Portfolio(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            ElementAttached(appportfolio);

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

        public Table<Award> StockOptions => new Table<Award>(stockOptions, driver);
        public Table<Award> RestrictedAwards => new Table<Award>(restrictedAwards, driver);
        public Table<PerformanceOption> PerformanceOptions => new Table<PerformanceOption>(performanceOptions, driver);
        public Table<PerformanceAward> PerformanceAwards => new Table<PerformanceAward>(performanceAwards, driver);
        public Table<CashDividend> CashDividends => new Table<CashDividend>(cashDividends, driver);

        public class Award : BaseComponent
        {

            #region Elements
#pragma warning disable 649, 169

            [FindsBy(How = How.XPath, Using = ".//a[contains(@id, 'btn-grant-exercise-')]")]
            private IWebElement btnGrantExercise;

            [FindsBy(How = How.XPath, Using = ".//a[contains(@id, 'btn-grant-accept-')]")]
            private IWebElement btnGrantAccept;

            [FindsBy(How = How.XPath, Using = ".//a[contains(@id, 'btn-tax-election-')]")]
            private IWebElement btnTaxElection;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(1)")]
            private IWebElement action;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@href, '#/grants/grant-details/')]")]
            private IWebElement grantNumber;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(3)")]
            private IWebElement grantDate;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(4)")]
            private IWebElement grantType;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(5)")]
            private IWebElement grantPrice;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(6)")]
            private IWebElement plan;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(7)")]
            private IWebElement granted;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(8)")]
            private IWebElement vested;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(9)")]
            private IWebElement exercised;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(10)")]
            private IWebElement exercisePending;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(11)")]
            private IWebElement cancelled;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(12)")]
            private IWebElement exercisable;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(13)")]
            private IWebElement unvested;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(14)")]
            private IWebElement currentMarketValue;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(15)")]
            private IWebElement vestedValue;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(16)")]
            private IWebElement unvestedValue;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(17)")]
            private IWebElement exercisableValue;

#pragma warning restore 649, 169
            #endregion

            private readonly IWebDriver driver;
            private readonly IWebElement element;

            public Award(IWebElement element, IWebDriver driver)
                : base(element)
            {
                this.element = element;
                this.driver = driver;
            }

            public string Action => action.Value();
            public string GrantNumber => grantNumber.Value();
            public string GrantDateAsString => grantDate.Value();
            public string GrantType => grantType.Value();
            public string GrantPriceAsString => grantPrice.Value();
            public string Plan => plan.Value();
            public string GrantedAsString => granted.Value();
            public string VestedAsString => vested.Value();
            public string ExercisedAsString => exercised.Value();
            public string ExercisePendingAsString => exercisePending.Value();
            public string CancelledAsString => cancelled.Value();
            public string ExercisableAsString => exercisable.Value();
            public string UnvestedAsString => unvested.Value();
            public string CurrentMarketValueAsString => currentMarketValue.Value();
            public string VestedValueAsString => vestedValue.Value();
            public string UnvestedValueAsString => unvestedValue.Value();
            public string ExercisableValueAsString => exercisableValue.Value();

            public DateTime GrantDate => DateTime.Parse(GrantDateAsString);
            public AwardType AwardType => new AwardEnumTranslator().TranslateAwardType(GrantType);
            public decimal GrantPrice => decimal.Parse(GrantPriceAsString, NumberStyles.Currency);
            public decimal Granted => decimal.Parse(GrantedAsString);
            public decimal Vested => decimal.Parse(VestedAsString);
            public decimal Exercised => decimal.Parse(ExercisedAsString);
            public decimal ExercisePending => decimal.Parse(ExercisePendingAsString);
            public decimal Cancelled => decimal.Parse(CancelledAsString);
            public decimal Exercisable => decimal.Parse(ExercisableAsString, NumberStyles.Currency);
            public decimal Unvested => decimal.Parse(UnvestedAsString, NumberStyles.Currency);
            public decimal CurrentMarketValue => decimal.Parse(CurrentMarketValueAsString, NumberStyles.Currency);
            public decimal VestedValue => decimal.Parse(VestedValueAsString, NumberStyles.Currency);
            public decimal UnvestedValue => decimal.Parse(UnvestedValueAsString, NumberStyles.Currency);
            public decimal ExercisableValue => decimal.Parse(ExercisableValueAsString, NumberStyles.Currency);

            public Portal2Wizard Exercise()
            {
                btnGrantExercise.Click();
                return new Portal2Wizard(driver).Load();
            }

            public void Accept()
            {
                btnGrantAccept.Click();
            }
        }


        public class PerformanceOption : BaseComponent
        {

            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(1)")]
            private IWebElement grantnumber;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(2)")]
            private IWebElement action;

            [FindsBy(How = How.XPath, Using = "//*[contains(@id, 'btn-grant-exercise-')]")]
            private IWebElement btnGrantExercise;

            [FindsBy(How = How.XPath, Using = "//*[contains(@id, 'btn-grant-accept-')]")]
            private IWebElement btnGrantAccept;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(3)")]
            private IWebElement granttype;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(4)")]
            private IWebElement grantdate;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(5)")]
            private IWebElement sharesgranted;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(6)")]
            private IWebElement unvested;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(7)")]
            private IWebElement exercised;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(8)")]
            private IWebElement exercisable;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(9)")]
            private IWebElement exerciseprice;

#pragma warning restore 649
            #endregion

            private readonly IWebDriver driver;
            private readonly IWebElement element;

            public PerformanceOption(IWebElement element, IWebDriver driver)
                : base(element)
            {
                this.element = element;
                this.driver = driver;
            }

            public string GrantNumber => grantnumber.Value();
            public string Action => action.Value();
            public string GrantType => granttype.Value();
            public string GrantDateAsString => grantdate.Value();
            public string SharesGrantedAsString => sharesgranted.Value();
            public string UnvestedAsString => unvested.Value();
            public string ExercisedAsString => exercised.Value();
            public string ExercisableAsString => exercisable.Value();
            public string ExercisepriceAsString => exerciseprice.Value();

            public DateTime GrantDate => DateTime.Parse(GrantDateAsString);
            public AwardType AwardType => new AwardEnumTranslator().TranslateAwardType(GrantType);
            public decimal SharesGranted => decimal.Parse(SharesGrantedAsString, NumberStyles.Currency);
            public decimal Unvested => decimal.Parse(UnvestedAsString);
            public decimal Exercised => decimal.Parse(ExercisedAsString);
            public decimal Exercisable => decimal.Parse(ExercisableAsString);
            public decimal ExercisePrice => decimal.Parse(ExercisepriceAsString, NumberStyles.Currency);

            public Portal2Wizard Exercise()
            {
                btnGrantExercise.Click();
                return new Portal2Wizard(driver).Load();
            }

            public void Accept()
            {
                btnGrantAccept.Click();
            }
        }


        public class PerformanceAward : BaseComponent
        {

            #region Elements
#pragma warning disable 649, 169

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(1)")]
            private IWebElement grantnumber;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(2)")]
            private IWebElement action;

            [FindsBy(How = How.XPath, Using = "//*[contains(@id, 'btn-grant-exercise-')]")]
            private IWebElement btnGrantExercise;

            [FindsBy(How = How.XPath, Using = "//*[contains(@id, 'btn-grant-accept-')]")]
            private IWebElement btnGrantAccept;

            [FindsBy(How = How.XPath, Using = "//*[contains(@id, 'btn-tax-election-')]")]
            private IWebElement btnTaxElection;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(3)")]
            private IWebElement granttype;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(4)")]
            private IWebElement grantdate;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(5)")]
            private IWebElement sharesgranted;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(6)")]
            private IWebElement earnableShares;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(7)")]
            private IWebElement exercised;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(8)")]
            private IWebElement deferredvested;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(9)")]
            private IWebElement sharescancelled;

#pragma warning restore 649, 169
            #endregion

            private readonly IWebDriver driver;
            private readonly IWebElement element;

            public PerformanceAward(IWebElement element, IWebDriver driver)
                : base(element)
            {
                this.element = element;
                this.driver = driver;
            }

            public string GrantNumber => grantnumber.Value();
            public string Action => action.Value();
            public string GrantType => granttype.Value();
            public string GrantDateAsString => grantdate.Value();
            public string SharesGrantedAsString => sharesgranted.Value();
            public string EarnableSharesAsString => earnableShares.Value();
            public string ExercisedAsString => exercised.Value();
            public string DeferredVestedAsString => deferredvested.Value();
            public string SharesCancelledAsString => sharescancelled.Value();

            public DateTime GrantDate => DateTime.Parse(GrantDateAsString);
            public AwardType AwardType => new AwardEnumTranslator().TranslateAwardType(GrantType);
            public decimal SharesGranted => decimal.Parse(SharesGrantedAsString, NumberStyles.Currency);
            public decimal EarnableShares => decimal.Parse(EarnableSharesAsString);
            public decimal Exercised => decimal.Parse(ExercisedAsString);
            public decimal DeferredVested => decimal.Parse(DeferredVestedAsString);
            public decimal SharesCancelled => decimal.Parse(SharesCancelledAsString);

            public Portal2Wizard Exercise()
            {
                btnGrantExercise.Click();
                return new Portal2Wizard(driver).Load();
            }

            public void Accept()
            {
                btnGrantAccept.Click();
            }
        }


        public class CashDividend : BaseComponent
        {
            public CashDividend(IWebElement context, IWebDriver driver)
                : base(context)
            {
            }
        }
    }
}