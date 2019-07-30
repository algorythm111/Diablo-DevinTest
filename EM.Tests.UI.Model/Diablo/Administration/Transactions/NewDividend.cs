using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class NewDividend : BaseEmPage<NewDividend>
    {
        const string PATH = "/EM/Administration/Transactions/Index";
        const string FRAGMENT = "/Transactions/NewDividend";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement identifier;

        [FindsBy(How = How.Id)]
        IWebElement recordDate;

        [FindsBy(How = How.Id)]
        IWebElement paymentDate;

        [FindsBy(How = How.Id)]
        IWebElement DividendEquivalent;

        [FindsBy(How = How.Id)]
        IWebElement Dividend;

        [FindsBy(How = How.Id)]
        IWebElement declarationDate;

        [FindsBy(How = How.Id)]
        IWebElement appliesToSecurity;

        [FindsBy(How = How.Id)]
        IWebElement security;

        [FindsBy(How = How.Id)]
        IWebElement appliesToGrant;

        [FindsBy(How = How.Id)]
        IWebElement plan;

        [FindsBy(How = How.Id)]
        IWebElement grant;

        [FindsBy(How = How.Id)]
        IWebElement stockPaymentMethod;

        [FindsBy(How = How.Id)]
        IWebElement cashPaymentMethod;

        [FindsBy(How = How.Id)]
        IWebElement cashPerShareCalcMethod;

        [FindsBy(How = How.Id)]
        IWebElement rateCalcMethod;

        [FindsBy(How = How.Id)]
        IWebElement cashAmount;

        [FindsBy(How = How.Id)]
        IWebElement underlyingSharesPurchasePrice;

        [FindsBy(How = How.Id)]
        IWebElement fmvForPurchaseDate;

        [FindsBy(How = How.Id)]
        IWebElement fmvForRecordDate;

        [FindsBy(How = How.Id)]
        IWebElement taxableCompFMV;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.getFmvForExerciseDate()']")]
        IWebElement getFmvForExerciseDate;

        // rounding standard
        [FindsBy(How = How.Id)]
        IWebElement roundDown;

        [FindsBy(How = How.Id)]
        IWebElement roundStandard54;

        [FindsBy(How = How.Id)]
        IWebElement roundUp;

        // deu

        [FindsBy(How = How.Id)]
        IWebElement deuPlan;

        [FindsBy(How = How.Id)]
        IWebElement deuGrantType;

        [FindsBy(How = How.Id)]
        IWebElement deuCashPaymentMethod;

        [FindsBy(How = How.Id)]
        IWebElement deuStockPaymentMethod;

        [FindsBy(How = How.Id)]
        IWebElement stockPaymentAmountPerUnit;

        [FindsBy(How = How.Id)]
        IWebElement deuFmvForExerciseDate;

        [FindsBy(How = How.Id)]
        IWebElement cashPaymentAmountPerUnit;

        [FindsBy(How = How.Id)]
        IWebElement calculateCashDivEquivOnVestedOnly;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public NewDividendActions Actions { get; }

        public NewDividend(IWebDriver driver) : this(driver, null) { }

        public NewDividend(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Actions = new NewDividendActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(identifier);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[NewDividend] Spinner is displayed";
                return false;
            }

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

        public string Identifier => identifier.Value();

        public NewDividend EnterIdentifier(string value)
        {
            identifier.Set(value);
            return this;
        }

        public NewDividend EnterRecordDate(string value)
        {
            recordDate.Set(value);
            return this;
        }

        public NewDividend EnterRecordDate(DateTime value)
        {
            return EnterRecordDate(DiabloHelper.Date(value));
        }

        public NewDividend EnterPaymentIssueDate(string value)
        {
            paymentDate.Set(value);
            return this;
        }

        public NewDividend EnterPaymentIssueDate(DateTime value)
        {
            return EnterPaymentIssueDate(DiabloHelper.Date(value));
        }

        public CheckboxElement TypeDeu => new CheckboxElement(DividendEquivalent);
        public CheckboxElement TypeDividend => new CheckboxElement(Dividend);
        public CheckboxElement AppliesToSecurity => new CheckboxElement(appliesToSecurity);
        public CheckboxElement AppliesToGrant => new CheckboxElement(appliesToGrant);

        public CheckboxElement PaymentMethodStock => new CheckboxElement(stockPaymentMethod);
        public CheckboxElement PaymentMethodCash => new CheckboxElement(cashPaymentMethod);
        public CheckboxElement CalculateMethodCasePerShare => new CheckboxElement(cashPerShareCalcMethod);
        public CheckboxElement CalculateMethodRate => new CheckboxElement(rateCalcMethod);
        public CheckboxElement CalculationPriceUnderlyingSharesPurchasePrice => new CheckboxElement(underlyingSharesPurchasePrice);
        public CheckboxElement CalculationPriceFmvForPurchaseDate => new CheckboxElement(fmvForPurchaseDate);

        public NewDividend SelectType(DividendOrDividendEquivalent value)
        {
            switch (value)
            {
                case DividendOrDividendEquivalent.Dividend:
                    TypeDividend.Select();
                    break;
                case DividendOrDividendEquivalent.DividendEquivalent:
                    TypeDeu.Select();
                    break;
                default:
                    throw new InvalidOperationException();
            }
            return this;
        }

        public NewDividend SelectCalculationMethod(CalculationMethod value)
        {
            switch (value)
            {
                case CalculationMethod.CashPerShare:
                    CalculateMethodCasePerShare.Select();
                    break;
                case CalculationMethod.Rate:
                    CalculateMethodRate.Select();
                    break;
                default:
                    throw new InvalidOperationException();
            }
            return this;
        }

        public NewDividend SelectPaymentMethod(DividendEquivalentType value)
        {
            switch (value)
            {
                case DividendEquivalentType.Cash:
                    PaymentMethodCash.Select();
                    break;
                case DividendEquivalentType.Stock:
                    PaymentMethodStock.Select();
                    break;
                default:
                    throw new InvalidOperationException();
            }
            return this;
        }

        public NewDividend SelectDividendAppliesTo(DividendAppliesTo value)
        {
            switch (value)
            {
                case DividendAppliesTo.Security:
                    AppliesToSecurity.Select();
                    break;
                case DividendAppliesTo.Grant:
                    AppliesToGrant.Select();
                    break;
                default:
                    throw new InvalidOperationException();
            }
            return this;
        }

        public NewDividend SelectRounding(RoundingRule value)
        {
            switch (value)
            {
                case RoundingRule.Down: return SelectRoundingDown();
                case RoundingRule.Up: return SelectRoundingUp();
                case RoundingRule.Standard54: return SelectRoundingStandard54();
                default:
                    throw new InvalidOperationException();
            }
        }

        public NewDividend SelectRoundingDown()
        {
            new CheckboxElement(roundDown).Select();
            return this;
        }

        public NewDividend SelectRoundingStandard54()
        {
            new CheckboxElement(roundStandard54).Select();
            return this;
        }

        public NewDividend SelectRoundingUp()
        {
            new CheckboxElement(roundUp).Select();
            return this;
        }

        public NewDividend EnterDeclarationDate(string value)
        {
            declarationDate.Set(value);
            return this;
        }

        public NewDividend EnterDeclarationDate(DateTime value)
        {
            return EnterDeclarationDate(DiabloHelper.Date(value));
        }

        public NewDividend SelectSecurity(string value)
        {
            security.Set(value);
            return this;
        }

        public NewDividend SelectPlan(string value)
        {
            plan.Set(value);
            return this;
        }

        public NewDividend SelectGrantType(string value)
        {
            grant.Set(value);
            return this;
        }

        public NewDividend SelectGrantType(AwardType value)
        {
            return SelectGrantType(value.GetDescription());
        }

        public NewDividend EnterCashAmount(string value)
        {
            cashAmount.Set(value);
            return this;
        }
        public NewDividend EnterCashAmount(decimal value)
        {
            return EnterCashAmount(value.ToString());
        }

        public string FmvForRecordDate => fmvForRecordDate.Value();
        public decimal FmvForRecordDateAsDecimal => decimal.Parse(FmvForRecordDate);

        public NewDividend EnterFmvForRecordDate(string value)
        {
            fmvForRecordDate.Set(value);
            return this;
        }

        public NewDividend EnterFmvForRecordDate(decimal value)
        {
            return EnterFmvForRecordDate(value.ToString());
        }

        public NewDividend LoadFmvForRecordDate()
        {
            getFmvForExerciseDate.ClickOnceReady();
            new WebDriverWait(driver, TimeSpan.FromSeconds(30)).Until(d =>
                getFmvForExerciseDate.ClassContains("fa-download") &&
                !getFmvForExerciseDate.ClassContains("fa-spin") &&
                !string.IsNullOrWhiteSpace(FmvForRecordDate)
            );
            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(30));
            return this;
        }

        public NewDividend EnterAmount(string value)
        {
            stockPaymentAmountPerUnit.Set(value);
            return this;
        }

        public NewDividend EnterAmount(decimal value)
        {
            return EnterAmount(value.ToString());
        }

        public NewDividend EnterFmvForExerciseDate(string value)
        {
            deuFmvForExerciseDate.Set(value);
            return this;
        }
        public NewDividend EnterFmvForExerciseDate(decimal value)
        {
            return EnterFmvForExerciseDate(value.ToString());
        }

        public NewDividend EnterCashPaymentAmountPerUnit(string value)
        {
            cashPaymentAmountPerUnit.Set(value);
            return this;
        }

        public NewDividend EnterCashPaymentAmountPerUnit(decimal value)
        {
            return EnterCashPaymentAmountPerUnit(value.ToString());
        }

        public NewDividend EnterTaxableCompFMV(string value)
        {
            taxableCompFMV.Set(value);
            return this;
        }

        public NewDividend EnterTaxableCompFMV(decimal value)
        {
            return EnterTaxableCompFMV(value.ToString());
        }

        // DEU
        public NewDividend SelectDeuPlan(string value)
        {
            deuPlan.Set(value);
            return this;
        }

        public NewDividend SelectDeuGrantType(string value)
        {
            deuGrantType.Set(value);
            return this;
        }

        public NewDividend SelectDeuGrantType(AwardType value)
        {
            return SelectDeuGrantType(value.GetDescription());
        }

        public NewDividend SelectDeuStockPaymentMethod()
        {
            new CheckboxElement(deuStockPaymentMethod).Select();
            return this;
        }

        public NewDividend SelectDeuStockPaymentMethodAndDismissWarning()
        {
            new CheckboxElement(deuStockPaymentMethod).Select();
            driver.DismissModalMessage();
            return this;
        }

        public NewDividend SelectDeuCashPaymentMethod()
        {
            new CheckboxElement(deuCashPaymentMethod).Select();
            return this;
        }

        public NewDividend SelectDeuPaymentMethod(DividendEquivalentType value)
        {
            switch (value)
            {
                case DividendEquivalentType.Cash:
                    return SelectDeuCashPaymentMethod();
                case DividendEquivalentType.Stock:
                    return SelectDeuStockPaymentMethodAndDismissWarning();
                default:
                    throw new InvalidOperationException();
            }
        }

        public CheckboxElement CalculateCashDesOnVestedOnly => new CheckboxElement(calculateCashDivEquivOnVestedOnly);

        // -- conv methods

        public NewDividendPreview CreateStockDeu(string identifier, DateTime recordDate, DateTime paymentDate, decimal amount, decimal fmv, bool calculateCashDesOnVestedOnly = false)
        {
            EnterIdentifier(identifier);
            EnterRecordDate(recordDate);
            EnterPaymentIssueDate(paymentDate);
            TypeDeu.Select();

            if (calculateCashDesOnVestedOnly) CalculateCashDesOnVestedOnly.Select();
            else CalculateCashDesOnVestedOnly.Deselect();

            SelectDeuStockPaymentMethodAndDismissWarning();
            EnterAmount(amount);
            EnterFmvForExerciseDate(fmv);

            return new NewDividendActions(driver).PreviewDividendDeuCreation();
        }

        public NewDividendPreview CreateCashDeu(string identifier, DateTime recordDate, DateTime paymentDate, decimal cashPaymentAmountPerUnit, bool calculateCashDesOnVestedOnly = false)
        {
            EnterIdentifier(identifier);
            EnterRecordDate(recordDate);
            EnterPaymentIssueDate(paymentDate);
            TypeDeu.Select();

            SelectDeuCashPaymentMethod();
            EnterCashPaymentAmountPerUnit(cashPaymentAmountPerUnit);

            if (calculateCashDesOnVestedOnly) CalculateCashDesOnVestedOnly.Select();
            else CalculateCashDesOnVestedOnly.Deselect();

            return new NewDividendActions(driver).PreviewDividendDeuCreation();

        }

        public NewDividendPreview CreateCashDividend(string identifier, DateTime recordDate, DateTime paymentDate, DateTime declarationDate, string security, decimal rate, decimal fmv)
        {
            EnterIdentifier(identifier);
            EnterRecordDate(recordDate);
            EnterPaymentIssueDate(paymentDate);
            TypeDividend.Select();
            EnterDeclarationDate(declarationDate);
            AppliesToSecurity.Select();
            SelectSecurity(security);
            PaymentMethodCash.Select();
            CalculateMethodRate.Select();
            EnterCashAmount(rate);
            CalculationPriceFmvForPurchaseDate.Select();
            EnterFmvForRecordDate(fmv);

            return new NewDividendActions(driver).Load().PreviewDividendDeuCreation();
        }

        public NewDividendPreview CreateCashDividend(string identifier, DateTime recordDate, DateTime paymentDate, DateTime declarationDate, string plan, AwardType awardType, decimal rate, decimal fmv)
        {
            EnterIdentifier(identifier);
            EnterRecordDate(recordDate);
            EnterPaymentIssueDate(paymentDate);
            TypeDividend.Select();
            EnterDeclarationDate(declarationDate);

            AppliesToGrant.Select();
            SelectPlan(plan);
            SelectGrantType(awardType);

            PaymentMethodCash.Select();
            CalculateMethodRate.Select();
            EnterCashAmount(rate);
            CalculationPriceFmvForPurchaseDate.Select();
            EnterFmvForRecordDate(fmv);

            return new NewDividendActions(driver).Load().PreviewDividendDeuCreation();
        }

        public NewDividendPreview CreateStockDividend(string identifier, DateTime recordDate, DateTime paymentDate, DateTime declarationDate, string security, decimal rate, decimal fmv, decimal taxableCompFmv)
        {
            EnterIdentifier(identifier);
            EnterRecordDate(recordDate);
            EnterPaymentIssueDate(paymentDate);
            TypeDividend.Select();
            EnterDeclarationDate(declarationDate);
            AppliesToSecurity.Select();
            SelectSecurity(security);
            PaymentMethodStock.Select();
            EnterTaxableCompFMV(taxableCompFmv);
            SelectRounding(RoundingRule.Standard54);
            CalculateMethodRate.Select();
            EnterCashAmount(rate);
            CalculationPriceFmvForPurchaseDate.Select();
            EnterFmvForRecordDate(fmv);

            return new NewDividendActions(driver).Load().PreviewDividendDeuCreation();
        }
    }
}
