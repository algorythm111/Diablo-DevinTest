using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    /// <summary>
    /// Page object for 'Stock Option Excercise' page
    /// </summary>
    public class NewOptionExercisePage : BaseEmPage<NewOptionExercisePage>
    {
        private const string PATH = "/em/Administration/Transactions/Index";
        private const string FRAGMENT = "/Transactions/NewTransaction";

        #region Elements
#pragma warning disable 649

        //Buttons
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveClick()']")]
        private IWebElement saveExercise;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.exitWithoutSaving()']")]
        private IWebElement exitWithoutSaving;


        // When participant is not selected yet
        [FindsBy(How = How.Id)]
        private IWebElement participants;


        // When participant is already selected
        [FindsBy(How = How.CssSelector, Using = "[ng-if='!ctrl.isParticipantEditable']")]
        private IWebElement selectedParticipant;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.startEditingParticipant()']")]
        private IWebElement startEditingParticipant;


        //Participant info fields
        [FindsBy(How = How.Id)]
        private IWebElement participantId;

        [FindsBy(How = How.Id)]
        private IWebElement participantName;

        [FindsBy(How = How.Id)]
        private IWebElement participantStatus;

        [FindsBy(How = How.Id)]
        private IWebElement terminationDate;


        // Form
        [FindsBy(How = How.Id)]
        private IWebElement exerciseDate;

        [FindsBy(How = How.Id)]
        private IWebElement sharesToExercise;

        [FindsBy(How = How.Id)]
        private IWebElement grantPricePaymentMethod;

        [FindsBy(How = How.Id)]
        private IWebElement fmvForExerciseDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-show='ctrl.loadingFmvForExerciseDate']")]
        private IWebElement loadingFmvForExerciseDate;

        [FindsBy(How = How.Id)]
        private IWebElement sharesToSurrender;

        [FindsBy(How = How.Id)]
        private IWebElement saleDate;

        [FindsBy(How = How.Id)]
        private IWebElement attestation;

        [FindsBy(How = How.Id)]
        private IWebElement surrender;

        [FindsBy(How = How.Id)]
        private IWebElement sellRemaining;

        [FindsBy(How = How.Id)]
        private IWebElement taxesDuePaymentMethod;

        [FindsBy(How = How.Id)]
        private IWebElement salePrice;

        [FindsBy(How = How.Id)]
        private IWebElement fmvForSharePayment;

        [FindsBy(How = How.XPath, Using = "//ul[contains(@id, 'typeahead') and contains(@class, 'dropdown-menu') and @role='listbox' and @style and li]")]
        private IWebElement ListOfPossibleParticipants;

        [FindsBy(How = How.XPath, Using = "//*[@id='83bElection']/..")]
        private IWebElement b83Election;

        [FindsBy(How = How.Id)]
        private IWebElement electionDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-repeat='grant in ctrl.grantOptions track by $index']")]
        private IList<IWebElement> grantOptions;

        [FindsBy(How = How.CssSelector, Using = ".card-body>.row:not([ng-repeat]) .form-group>label[for='']")]
        private IList<IWebElement> grantHeaders;

        [FindsBy(How = How.CssSelector, Using = "[ng-if='ctrl.participant && ctrl.exercisingFromStorage']")]
        private IWebElement grantFromStorage;
#pragma warning restore 649
        #endregion


        private readonly ILoadableComponent parentPage;


        public NewOptionExercisePage(IWebDriver driver)
            : this(driver, null) { }

        /// <summary>
        /// Transactions > Stock Option Exercise
        /// /em/Administration/Transactions/Index#/Transactions/NewTransaction
        /// </summary>
        /// <param name="driver"></param>
        public NewOptionExercisePage(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);

            if (!saveExercise.IsDisplayed())
            {
                UnableToLoadMessage = "[NewOptionExercisePage] Save Exercise button is not displayed";
                return false;
            }

            // At least one of these elements should be displayed
            if (!participants.IsDisplayed() && !exerciseDate.IsDisplayed())
            {
                UnableToLoadMessage = "[NewOptionExercisePage] Participant and exerciseDate are not displayed";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[NewOptionExercisePage] Spinner is displayed";
                return false;
            }

            log.Debug($"participants.IsDisplayed() == {participants.IsDisplayed()}");
            log.Debug($"exerciseDate.IsDisplayed() == {exerciseDate.IsDisplayed()}");
            log.Debug($"startEditingParticipant.IsDisplayed() == {startEditingParticipant.IsDisplayed()}");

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

        public string SelectedParticipant => selectedParticipant.Value();
        public string ParticipantId => participantId.Value();
        public string ParticipantName => participantName.Value();
        public string ParticipantStatus => participantStatus.Value();
        public string TerminationDate => terminationDate.Value();

        public string ExerciseDate => exerciseDate.Value();
        public string SharesToExercise => sharesToExercise.Value();
        public string GrantPricePaymentMethod => grantPricePaymentMethod.Value();
        public string TaxesDuePaymentMethod => taxesDuePaymentMethod.Value();
        public string FmvForExerciseDate
        {
            get
            {
                var v = fmvForExerciseDate.Value();
                log.Debug($"NewOptionExercisePage.FmvForExerciseDate = {v}");
                return v;
            }
        }

        public decimal FmvForExerciseDateAsDecimal => decimal.Parse(FmvForExerciseDate, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);
        public string ElectionDate => electionDate.Value();

        public bool ExerciseDateFlagged => DiabloHelper.IsInvalid(exerciseDate);
        public bool SharesToExerciseFlagged => DiabloHelper.IsInvalid(sharesToExercise);
        public bool GrantPricePaymentMethodFlagged => DiabloHelper.IsInvalid(grantPricePaymentMethod);
        public bool TaxesDuePaymentMethodFlagged => DiabloHelper.IsInvalid(taxesDuePaymentMethod);
        public bool FmvForExerciseDateFlagged => DiabloHelper.IsInvalid(fmvForExerciseDate);

        public CheckboxElement B83Election => new CheckboxElement(b83Election);
        public CheckboxElement AttestationBox => new CheckboxElement(attestation);
        public CheckboxElement SurrenderBox => new CheckboxElement(surrender);

        public bool GrantPricePaymentMethodDisplayed => grantPricePaymentMethod.IsDisplayed();
        public bool TaxPricePaymentMethodDisplayed => taxesDuePaymentMethod.IsDisplayed();
        public IReadOnlyList<string> GrantPricePaymentMethodOptions => new SelectElement(grantPricePaymentMethod).Options.Select(o => o.Text).ToList().AsReadOnly();
        public IReadOnlyList<string> TaxPricePaymentMethodOptions => new SelectElement(taxesDuePaymentMethod).Options.Select(o => o.Text).ToList().AsReadOnly();
        public IReadOnlyList<string> TaxesDuePaymentMethods => taxesDuePaymentMethod.Values();
        public IReadOnlyList<string> GrantPricePaymentMethods => grantPricePaymentMethod.Values();
        public IReadOnlyList<TaxPaymentMethod> TaxesDuePaymentMethodsAsEnum => TaxesDuePaymentMethods.Select(s => s.GetValueFromDescription<TaxPaymentMethod>()).ToList().AsReadOnly();
        public IReadOnlyList<AwardPaymentMethod> GrantPricePaymentMethodsAsEnum => GrantPricePaymentMethods.Select(s => s.GetValueFromDescription<AwardPaymentMethod>()).ToList().AsReadOnly();


        public Item GrantFromStorage => new Item(grantFromStorage, driver);
        public IReadOnlyList<Item> Items => grantOptions.Select(e => new Item(e, driver)).ToList().AsReadOnly();
        public IReadOnlyList<string> ItemHeaders => grantHeaders.Select(e => e.GetNodeText()).ToList().AsReadOnly();


        public NewOptionExercisePage EnterSalePrice(string value)
        {
            salePrice.Set(value);
            return this;
        }

        public NewOptionExercisePage EnterSalePrice(decimal value)
        {
            return EnterSalePrice(value.ToString());
        }

        public NewOptionExercisePage EnterSaleDate(string value)
        {
            saleDate.Set(value);
            return this;
        }

        public NewOptionExercisePage EnterSaveDate(DateTime value)
        {
            return EnterSaleDate(DiabloHelper.Date(value));
        }

        public NewOptionExercisePage EnterFmvForSharePayment(string value)
        {
            fmvForSharePayment.Set(value);
            return this;
        }

        public NewOptionExercisePage EnterFmvForSharePayment(decimal value)
        {
            return EnterFmvForSharePayment(value.ToString());
        }

        /// <summary>
        /// Optional fields filler (common case): set value as NULL if you need to avoid field interaction
        /// </summary>
        /// <param name="taxesPaymentMethod">taxesPaymentMethod</param>
        /// <param name="salePrice">salePrice</param>
        /// <param name="fmvForSharePayment">fmvForSharePayment</param>
        /// <param name="attestationLabelClick">attestationLabelClick</param>
        public NewOptionExercisePage OptionalFieldsFill(string taxesPaymentMethod, decimal? salePrice, decimal? fmvForSharePayment, bool attestationLabelClick = false)
        {
            if (taxesPaymentMethod != null)
            {
                SelectTaxesDuePaymentMethod(taxesPaymentMethod);
            }
            if (salePrice != null)
            {
                EnterSalePrice(salePrice.ToString());
            }
            if (fmvForSharePayment != null)
            {
                this.fmvForSharePayment.Set(fmvForSharePayment.ToString());
            }
            if (attestationLabelClick)
            {
                AttestationBox.Select();
            }
            return this;
        }

        /// <summary>
        /// Set value for surrender shares if selected
        /// </summary>
        /// <param name="surrShares"></param>
        public NewOptionExercisePage SetSurrenderShares(decimal surrShares)
        {
            new RadioButton(surrender).Select();
            sharesToSurrender.Set(surrShares.ToString());
            return this;
        }

        [Obsolete]
        /// <summary>
        /// Set value for Sell remaining if selected
        /// </summary>
        public NewOptionExercisePage SellRemaining()
        {
            new RadioButton(sellRemaining).Select();
            return this;
        }

        /// <summary>
        /// Common mandatory fields filler for Stock Option Excercise page
        /// </summary>
        /// <param name="exerciseDate">Exercise Date</param>
        /// <param name="sharesToExercise">Shares To Exercise</param>
        /// <param name="mode">Exercise Mode</param>
        /// <param name="paymentMethod">Grant Price Payment Method</param>
        /// <param name="fmvDate">Fmv For Exercise Date</param>
        public NewOptionExercisePage MandatoryFieldsValuesInput(string exerciseDate, string sharesToExercise, ExerciseStatus mode, string paymentMethod, decimal fmvDate)
        {
            EnterExerciseDate(exerciseDate);
            EnterSharesToExercise(sharesToExercise);
            SelectExerciseMode(mode);
            if (paymentMethod != null)
            {
                SelectGrantPricePaymentMethod(paymentMethod);
            }
            EnterFmvForExerciseDate(fmvDate);
            return this;
        }

        /// <summary>
        /// Fields filler for CSAR transactions (Stock Option Excercise page)
        /// </summary>
        /// <param name="exerciseDate"></param>  
        /// <param name="shares"></param>   
        /// <param name="mode"></param>
        public NewOptionExercisePage CsarTransactionFormFill(string exerciseDate, int shares, ExerciseStatus mode, string taxPayment, decimal fmvDate)
        {
            EnterExerciseDate(exerciseDate);
            EnterSharesToExercise(shares.ToString());
            SelectExerciseMode(mode);
            if (taxPayment != null) SelectTaxesDuePaymentMethod(taxPayment);
            EnterFmvForExerciseDate(fmvDate);
            return this;
        }

        private void ClickSaveExercise()
        {
            driver.ScrollToTop();
            saveExercise.Click();
        }

        private void ClickExitWithoutSaving()
        {
            driver.ScrollToTop();
            exitWithoutSaving.Click();
        }

        /// <summary>
        /// Click on 'Save Exercise' button expecting success
        /// </summary>
        /// <returns>Equity Transactions List page</returns>
        public TransactionDetails SaveExercise()
        {
            ClickSaveExercise();
            return new TransactionDetails(driver).Load();
        }

        /// <summary>
        /// Click on Save Exercise expecting error
        /// </summary>
        /// <returns></returns>
        public Alert SaveExerciseExpectingError()
        {
            ClickSaveExercise();
            return new Alert(driver).ExpectingError().Load();
        }

        public EquityTransactionsList ExitWithoutSaving()
        {
            ClickExitWithoutSaving();
            return new EquityTransactionsList(driver, parentPage).Load();
        }

        public TransactionDetails SaveExercise(DateTime exerciseDate, decimal sharesToExercise, ExerciseStatus exerciseMode, AwardPaymentMethod paymentMethod, TaxPaymentMethod taxPaymentMethod)
        {
            EnterExerciseDate(exerciseDate);
            EnterSharesToExercise(sharesToExercise);
            SelectExerciseMode(exerciseMode);
            SelectGrantPricePaymentMethod(paymentMethod);
            SelectTaxesDuePaymentMethod(taxPaymentMethod);
            return SaveExercise();
        }

        public TransactionDetails Process(
            string equityHolderCode,
            string awardNumber = null,
            DateTime? exerciseDate = null,
            decimal? sharesToExercise = null,
            ExerciseStatus? exerciseMode = null,
            AwardPaymentMethod? paymentMethod = null,
            TaxPaymentMethod? taxPaymentMethod = null,
            decimal? fmvForExerciseDate = null,
            decimal? salePrice = null,
            StockSwapMethod? stockSwapMethod = null)
        {
            SetParticipant(equityHolderCode);

            Item grantItem;
            if (awardNumber != null)
            {
                grantItem = GetGrant(awardNumber);
            }
            else
            {
                grantItem = Items.First();
                awardNumber = grantItem.GrantNumber;
            }
            SelectGrant(awardNumber);

            if (exerciseDate == null)
                exerciseDate = DateTime.Today;
            EnterExerciseDate(exerciseDate.Value);

            if (sharesToExercise == null)
                sharesToExercise = grantItem.SharesExercisableAsDecimal;
            EnterSharesToExercise(sharesToExercise.Value);

            if (exerciseMode == null)
                exerciseMode = ExerciseStatus.Transacted;
            SelectExerciseMode(exerciseMode.Value);

            var awardType = grantItem.AwardType;

            if (paymentMethod == null)
            {
                if (awardType == AwardType.SSAR)
                    paymentMethod = AwardPaymentMethod.Undefined;
                else
                    paymentMethod = AwardPaymentMethod.CashCheck;
            }
            if (awardType != AwardType.CSAR)
                SelectGrantPricePaymentMethod(paymentMethod.Value);

            if (paymentMethod != AwardPaymentMethod.FromSaleProceeds)
            {
                if (taxPaymentMethod == null)
                {
                    taxPaymentMethod = TaxPaymentMethod.CashCheck;
                }
                SelectTaxesDuePaymentMethod(taxPaymentMethod.Value);
            }

            if (fmvForExerciseDate != null)
            {
                EnterFmvForExerciseDate(fmvForExerciseDate.Value);
            }

            if (paymentMethod == AwardPaymentMethod.FromSaleProceeds || paymentMethod == AwardPaymentMethod.SellToCover || taxPaymentMethod == TaxPaymentMethod.SellToCover)
            {
                if (salePrice == null)
                    salePrice = FmvForExerciseDateAsDecimal;
                EnterSalePrice(salePrice.Value);
            }

            if (paymentMethod == AwardPaymentMethod.StockSwap || taxPaymentMethod == TaxPaymentMethod.StockSwap)
            {
                if (stockSwapMethod == null)
                    stockSwapMethod = StockSwapMethod.Attestation;
                SelectStockSwapMethod(stockSwapMethod.Value);
                if (stockSwapMethod == StockSwapMethod.Surrender)
                    SetSurrenderShares(1);
            }

            return SaveExercise();
        }

        public bool ParticipantSelected => startEditingParticipant.IsDisplayed();

        public NewOptionExercisePage EnterParticipant(string value)
        {
            //participants.Set(value);
            participants.SendKeys(Keys.Control + "a");
            participants.SendKeys(Keys.Backspace);
            participants.SendKeys(value);
            ListOfPossibleParticipants.WaitDisplayed(60);
            participants.SendKeys(Keys.Enter);
            DiabloHelper.WaitForUniversalSpinner(driver);
            return this;
        }

        public NewOptionExercisePage StartEditingParticipant()
        {
            startEditingParticipant.Click();
            participantId.WaitDisplayed();
            return this;
        }

        /// <summary>
        /// Enter or re-enter participant even when it's already selected
        /// </summary>
        /// <param name="value">Substring of participant name or code</param>
        /// <returns></returns>
        public NewOptionExercisePage SetParticipant(string value)
        {
            if (ParticipantSelected) StartEditingParticipant();
            return EnterParticipant(value);
        }

        /// <summary>
        /// Select grant
        /// </summary>
        /// <param name="awardNumber"></param>
        /// <returns></returns>
        public NewOptionExercisePage SelectGrant(string awardNumber)
        {
            GetGrant(awardNumber).Select();
            new WebDriverWait(driver, TimeSpan.FromSeconds(30))
                .Until(d => !DiabloHelper.IsSpinnerDisplayed(d));

            return this;
        }

        public Item GetGrant(string awardNumber)
        {
            var item = Items.FirstOrDefault(x => x.GrantNumber == awardNumber);

            if (item == null)
            {
                throw new AwardNotFoundException("[NewOptionExercisePage] No grant with number: " + awardNumber);
            }

            return item;
        }

        public NewOptionExercisePage EnterExerciseDate(string value)
        {
            // Bug 33322:UX - FMV For Exercise Date on the Stock Option Exercise page sometimes displayes value for a wrong date
            //exerciseDate.Set(value);

            var value1 = value.Substring(0, value.Length - 1);
            var value2 = value.Substring(value.Length - 1);
            exerciseDate.SetValue(value1);
            exerciseDate.SendKeys(Keys.End);
            exerciseDate.SendKeys(value2);

            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(30));

            new WebDriverWait(driver, TimeSpan.FromSeconds(10))
                .While(d => IsLoadingFmvForExerciseDate);

            new WebDriverWait(driver, TimeSpan.FromSeconds(30))
                .Until(d => !IsLoadingFmvForExerciseDate && !string.IsNullOrEmpty(FmvForExerciseDate));

            return this;
        }

        public bool IsLoadingFmvForExerciseDate
        {
            get
            {
                var v = loadingFmvForExerciseDate.ClassContains("active");
                log.Debug($"NewOptionExercisePage.IsLoadingFmvForExerciseDate = {v}");
                return v;
            }
        }

        public NewOptionExercisePage EnterExerciseDate(DateTime value)
        {
            return EnterExerciseDate(DiabloHelper.Date(value));
        }

        public NewOptionExercisePage EnterSharesToExercise(string value)
        {
            log.Debug($"NewOptionExercisePage.EnterSharesToExercise({value})");
            sharesToExercise.Set(value);
            return this;
        }

        public NewOptionExercisePage EnterSharesToExercise(decimal value)
        {
            return EnterSharesToExercise(value.ToString());
        }

        public NewOptionExercisePage SelectExerciseMode(string mode)
        {
            driver.FindElement(By.XPath($"//label[@for='{mode.ToLower()}']")).ClickOnceReady();
            return this;
        }

        public NewOptionExercisePage SelectExerciseMode(ExerciseStatus value)
        {
            return SelectExerciseMode(value.GetDescription());
        }

        public NewOptionExercisePage SelectGrantPricePaymentMethod(string value)
        {
            grantPricePaymentMethod.Set(value);
            return this;
        }

        public NewOptionExercisePage SelectGrantPricePaymentMethod(AwardPaymentMethod value)
        {
            var description =
                value == AwardPaymentMethod.FromSaleProceeds ? "Cashless" :
                value == AwardPaymentMethod.Undefined ? "Other" :
                value.GetDescription();
            return SelectGrantPricePaymentMethod(description);
        }

        public NewOptionExercisePage SelectTaxesDuePaymentMethod(string value)
        {
            taxesDuePaymentMethod.Set(value);
            return this;
        }

        public NewOptionExercisePage SelectTaxesDuePaymentMethod(TaxPaymentMethod value)
        {
            return SelectTaxesDuePaymentMethod(value.GetDescription());
        }

        public NewOptionExercisePage EnterFmvForExerciseDate(string value)
        {
            log.Debug($"NewOptionExercisePage.EnterFmvForExerciseDate({value})");

            new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d => !IsLoadingFmvForExerciseDate);

            fmvForExerciseDate.Set(value);
            return this;
        }

        public NewOptionExercisePage EnterFmvForExerciseDate(decimal value)
        {
            return EnterFmvForExerciseDate(value.ToString());
        }

        public NewOptionExercisePage SelectStockSwapMethod(StockSwapMethod stockSwapMethod)
        {
            if (stockSwapMethod == StockSwapMethod.Attestation)
                AttestationBox.Select();
            else if (stockSwapMethod == StockSwapMethod.Surrender)
                SurrenderBox.Select();
            else
                throw new ArgumentException("Invalid value of stockSwapMethod");

            return this;
        }

        public NewOptionExercisePage Select83bElection()
        {
            new CheckboxElement(b83Election).Select();
            return this;
        }

        public NewOptionExercisePage Deselect83bElection()
        {
            new CheckboxElement(b83Election).Deselect();
            return this;
        }

        public NewOptionExercisePage EnterElectionDate(string value)
        {
            electionDate.Set(value);
            return this;
        }

        public class Item : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.XPath, Using = ".//input[contains(@id, 'select-')]/..")]
            private IWebElement selectChbx;

            [FindsBy(How = How.CssSelector, Using = "div.col-sm-1:nth-of-type(2) .form-group p.ng-binding")]
            private IWebElement grantNumber;

            [FindsBy(How = How.CssSelector, Using = "div.col-sm-1:nth-of-type(3) .form-group p.ng-binding")]
            private IWebElement grantType;

            [FindsBy(How = How.CssSelector, Using = "div.col-sm-1:nth-of-type(4) .form-group p.ng-binding")]
            private IWebElement grantDate;

            [FindsBy(How = How.CssSelector, Using = "div.col-sm-1:nth-of-type(5) .form-group p.ng-binding")]
            private IWebElement sharesGranted;

            [FindsBy(How = How.CssSelector, Using = "div.col-sm-1:nth-of-type(6) .form-group p.ng-binding")]
            private IWebElement sharesPrice;

            [FindsBy(How = How.CssSelector, Using = "div.col-sm-1:nth-of-type(7) .form-group p.ng-binding")]
            private IWebElement sharesVested;

            [FindsBy(How = How.CssSelector, Using = "div.col-sm-1:nth-of-type(8) .form-group p.ng-binding")]
            private IWebElement sharesCancelled;

            [FindsBy(How = How.CssSelector, Using = "div.col-sm-1:nth-of-type(9) .form-group p.ng-binding")]
            private IWebElement sharesExercisable;

#pragma warning restore 649
            #endregion

            private readonly IWebDriver driver;
            private readonly IWebElement container;

            public Item(IWebElement container, IWebDriver driver)
                : base(container)
            {
                this.container = container;
                this.driver = driver;
            }

            public bool Selected
            {
                get { return selectChbx.GetAttribute("class").Contains("ng-valid-parse"); }
            }

            public void Select()
            {
                selectChbx.Click();
            }

            public string GrantNumber => grantNumber.Value();
            public string GrantType => grantType.Value();
            public AwardType AwardType => GrantType.GetValueFromDescription<AwardType>();
            public string GrantDate => grantDate.Value();
            public string SharesGranted => sharesGranted.Value();
            public decimal SharesGrantedAsDecimal => decimal.Parse(SharesGranted);
            public string SharesPrice => sharesPrice.Value();
            public string SharesVested => sharesVested.Value();
            public decimal SharesVestedAsDecimal => decimal.Parse(SharesVested);
            public string SharesCancelled => sharesCancelled.Value();
            public decimal SharesCancelledAsDecimal => decimal.Parse(SharesCancelled);
            public string SharesExercisable => sharesExercisable.Value();
            public decimal SharesExercisableAsDecimal => decimal.Parse(SharesExercisable);
        }
    }
}
