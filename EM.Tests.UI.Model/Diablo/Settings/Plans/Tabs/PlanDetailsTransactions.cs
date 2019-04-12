using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs
{
    public class PlanDetailsTransactions : BaseEmPage<PlanDetailsTransactions>
    {
        private const string PATH = "/em/Settings/Plan/Detail";
        private const string FRAGMENT = "/Transactions";

        #region Elements
#pragma warning disable 649

        // Tax Payment

        [FindsBy(How = How.Id)]
        private IWebElement securityList;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'planTaxPaymentConfigs')]")]
        private IList<IWebElement> planTaxPaymentConfigs;


        // Exercise Settings
        [FindsBy(How = How.Id)]
        private IWebElement isoAllowEarlyExercise;

        [FindsBy(How = How.Id)]
        private IWebElement isoRequireExerciseApproval;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoAllowEarlyExercise;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoRequireExerciseApproval;

        [FindsBy(How = How.Id)]
        private IWebElement csarAllowEarlyExercise;

        [FindsBy(How = How.Id)]
        private IWebElement csarRequireExerciseApproval;

        [FindsBy(How = How.Id)]
        private IWebElement ssarAllowEarlyExercise;

        [FindsBy(How = How.Id)]
        private IWebElement ssarRequireExerciseApproval;

        [FindsBy(How = How.Id)]
        private IWebElement pnqAllowEarlyExercise;

        [FindsBy(How = How.Id)]
        private IWebElement pnqRequireExerciseApproval;


        // Exercise Payment + Share Elections
        // NQSO
        [FindsBy(How = How.Id)]
        private IWebElement nqsoGrantPaymentCashCheck;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoGrantPaymentFromAccount;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoGrantPaymentPayrollWithholding;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoGrantPaymentLoan;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoGrantPaymentSellToCover;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoGrantPaymentWithholdToCover;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoGrantPaymentStockSwap;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoTaxPaymentCashCheck;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoTaxPaymentFromAccount;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoTaxPaymentPayrollWithholding;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoTaxPaymentLoan;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoTaxPaymentSellToCover;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoTaxPaymentWithholdToCover;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoTaxPaymentStockSwap;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoShareELectionSellAll;

        [FindsBy(How = How.Id)]
        private IWebElement nqsoShareELectionSellRemaining;

        // ISO
        [FindsBy(How = How.Id)]
        private IWebElement isoGrantPaymentCashCheck;

        [FindsBy(How = How.Id)]
        private IWebElement isoGrantPaymentFromAccount;

        [FindsBy(How = How.Id)]
        private IWebElement isoGrantPaymentPayrollWithholding;

        [FindsBy(How = How.Id)]
        private IWebElement isoGrantPaymentLoan;

        [FindsBy(How = How.Id)]
        private IWebElement isoGrantPaymentSellToCover;

        [FindsBy(How = How.Id)]
        private IWebElement isoGrantPaymentWithholdToCover;

        [FindsBy(How = How.Id)]
        private IWebElement isoGrantPaymentStockSwap;

        [FindsBy(How = How.Id)]
        private IWebElement isoTaxPaymentCashCheck;

        [FindsBy(How = How.Id)]
        private IWebElement isoTaxPaymentFromAccount;

        [FindsBy(How = How.Id)]
        private IWebElement isoTaxPaymentPayrollWithholding;

        [FindsBy(How = How.Id)]
        private IWebElement isoTaxPaymentLoan;

        [FindsBy(How = How.Id)]
        private IWebElement isoTaxPaymentSellToCover;

        [FindsBy(How = How.Id)]
        private IWebElement isoTaxPaymentWithholdToCover;

        [FindsBy(How = How.Id)]
        private IWebElement isoTaxPaymentStockSwap;

        [FindsBy(How = How.Id)]
        private IWebElement isoFromSaleProceeds;

        [FindsBy(How = How.Id)]
        private IWebElement isoShareElectionSellRemaining;

        // SSAR
        [FindsBy(How = How.Id)]
        private IWebElement ssarTaxPaymentCashCheck;

        [FindsBy(How = How.Id)]
        private IWebElement ssarTaxPaymentFromAccount;

        [FindsBy(How = How.Id)]
        private IWebElement ssarTaxPaymentPayrollWithholding;

        [FindsBy(How = How.Id)]
        private IWebElement ssarTaxPaymentLoan;

        [FindsBy(How = How.Id)]
        private IWebElement ssarTaxPaymentSellToCover;

        [FindsBy(How = How.Id)]
        private IWebElement ssarTaxPaymentWHTC;

        [FindsBy(How = How.Id)]
        private IWebElement ssarShareElectionSellAll;

        [FindsBy(How = How.Id)]
        private IWebElement ssarShareElectionRemaining;

        // CSAR
        [FindsBy(How = How.Id)]
        private IWebElement csarTaxPaymentCashCheck;

        [FindsBy(How = How.Id)]
        private IWebElement csarTaxPaymentFromAccount;

        [FindsBy(How = How.Id)]
        private IWebElement csarTaxPaymentPayrollWithholding;

        [FindsBy(How = How.Id)]
        private IWebElement csarTaxPaymentLoan;

        // RS Portal Configuration
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.planService.planDetail.taxElectionText.initialTaxElectionText']")]
        private IWebElement initialTaxElectionText;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.planService.planDetail.taxElectionText.changeTaxElectionText']")]
        private IWebElement changeTaxElectionText;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.planService.planDetail.taxElectionText.submitTaxElectionText']")]
        private IWebElement submitTaxElectionText;

        //Restricted Stock Deferrals
        [FindsBy(How = How.Id)]
        private IWebElement terminationOnTerm;

        [FindsBy(How = How.Id)]
        private IWebElement terminationOnDate;

        [FindsBy(How = How.Id)]
        private IWebElement terminationInYears;

        [FindsBy(How = How.Id)]
        private IWebElement restrictedStockDeferralOnDate;

        [FindsBy(How = How.Id)]
        private IWebElement releaseTermYears;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        private readonly int? planId;
        private readonly string path;

        public PlanDetailsActions Actions { get; }

        public PlanDetailsTransactions(IWebDriver driver, ILoadableComponent parentPage)
            : this(driver, null, parentPage) { }

        public PlanDetailsTransactions(IWebDriver driver, int? planId, ILoadableComponent parentPage)
            : base(driver)
        {
            this.planId = planId;
            this.parentPage = parentPage;

            Actions = new PlanDetailsActions(base.driver);

            this.path = (planId != null) ? PATH + "/" + planId : PATH;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.FragmentEqual(FRAGMENT);
            this.PathEqual(path);
            this.ElementDisplayed(securityList);
            EnsureSpinnerInactive();

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
        }

        // Exercise Settings
        public CheckboxElement IsoAllowEarlyExercise => new CheckboxElement(isoAllowEarlyExercise);
        public CheckboxElement IsoRequireExerciseApproval => new CheckboxElement(isoRequireExerciseApproval);
        public CheckboxElement NqsoAllowEarlyExercise => new CheckboxElement(nqsoAllowEarlyExercise);
        public CheckboxElement NqsoRequireExerciseApproval => new CheckboxElement(nqsoRequireExerciseApproval);
        public CheckboxElement CsarAllowEarlyExercise => new CheckboxElement(csarAllowEarlyExercise);
        public CheckboxElement CsarRequireExerciseApproval => new CheckboxElement(csarRequireExerciseApproval);
        public CheckboxElement SsarAllowEarlyExercise => new CheckboxElement(ssarAllowEarlyExercise);
        public CheckboxElement SsarRequireExerciseApproval => new CheckboxElement(ssarRequireExerciseApproval);
        public CheckboxElement PnqAllowEarlyExercise => new CheckboxElement(pnqAllowEarlyExercise);
        public CheckboxElement PnqRequireExerciseApproval => new CheckboxElement(pnqRequireExerciseApproval);

        // Tax Payment
        public List<TaxPaymentConfig> TaxPaymentConfigs => planTaxPaymentConfigs.Select(e => new TaxPaymentConfig(e)).ToList();

        public TaxPaymentConfig TaxPaymentConfig(string label)
        {
            return TaxPaymentConfigs.FirstOrDefault(c => c.Label.Equals(label));
        }

        // Exercise Payment + Share Elections
        // NQSO
        public CheckboxElement NqsoGrantCashCheck => new CheckboxElement(nqsoGrantPaymentCashCheck);
        public CheckboxElement NqsoGrantFromAccount => new CheckboxElement(nqsoGrantPaymentFromAccount);
        public CheckboxElement NqsoGrantPayrollWithholding => new CheckboxElement(nqsoGrantPaymentPayrollWithholding);
        public CheckboxElement NqsoGrantLoan => new CheckboxElement(nqsoGrantPaymentLoan);
        public CheckboxElement NqsoGrantSellToCover => new CheckboxElement(nqsoGrantPaymentSellToCover);
        public CheckboxElement NqsoGrantWithholdToCover => new CheckboxElement(nqsoGrantPaymentWithholdToCover);
        public CheckboxElement NqsoGrantStockSwap => new CheckboxElement(nqsoGrantPaymentStockSwap);
        public CheckboxElement NqsoTaxCashCheck => new CheckboxElement(nqsoTaxPaymentCashCheck);
        public CheckboxElement NqsoTaxFromAccount => new CheckboxElement(nqsoTaxPaymentFromAccount);
        public CheckboxElement NqsoTaxPayrollWithholding => new CheckboxElement(nqsoTaxPaymentPayrollWithholding);
        public CheckboxElement NqsoTaxLoan => new CheckboxElement(nqsoTaxPaymentLoan);
        public CheckboxElement NqsoTaxSellToCover => new CheckboxElement(nqsoTaxPaymentSellToCover);
        public CheckboxElement NqsoTaxWithholdToCover => new CheckboxElement(nqsoTaxPaymentWithholdToCover);
        public CheckboxElement NqsoTaxStockSwap => new CheckboxElement(nqsoTaxPaymentStockSwap);
        public CheckboxElement NqsoSellAll => new CheckboxElement(nqsoShareELectionSellAll);
        public CheckboxElement NqsoSellRemaining => new CheckboxElement(nqsoShareELectionSellRemaining);

        // ISO
        public CheckboxElement IsoGrantCashCheck => new CheckboxElement(isoGrantPaymentCashCheck);
        public CheckboxElement IsoGrantFromAccount => new CheckboxElement(isoGrantPaymentFromAccount);
        public CheckboxElement IsoGrantPayrollWithholding => new CheckboxElement(isoGrantPaymentPayrollWithholding);
        public CheckboxElement IsoGrantLoan => new CheckboxElement(isoGrantPaymentLoan);
        public CheckboxElement IsoGrantSellToCover => new CheckboxElement(isoGrantPaymentSellToCover);
        public CheckboxElement IsoGrantWithholdToCover => new CheckboxElement(isoGrantPaymentWithholdToCover);
        public CheckboxElement IsoGrantStockSwap => new CheckboxElement(isoGrantPaymentStockSwap);
        public CheckboxElement IsoTaxCashCheck => new CheckboxElement(isoTaxPaymentCashCheck);
        public CheckboxElement IsoTaxFromAccount => new CheckboxElement(isoTaxPaymentFromAccount);
        public CheckboxElement IsoTaxPayrollWithholding => new CheckboxElement(isoTaxPaymentPayrollWithholding);
        public CheckboxElement IsoTaxLoan => new CheckboxElement(isoTaxPaymentLoan);
        public CheckboxElement IsoTaxSellToCover => new CheckboxElement(isoTaxPaymentSellToCover);
        public CheckboxElement IsoTaxWithholdToCover => new CheckboxElement(isoTaxPaymentWithholdToCover);
        public CheckboxElement IsoTaxStockSwap => new CheckboxElement(isoTaxPaymentStockSwap);
        public CheckboxElement IsoSellAll => new CheckboxElement(isoFromSaleProceeds);
        public CheckboxElement IsoSellRemaining => new CheckboxElement(isoShareElectionSellRemaining);

        // SSAR
        public CheckboxElement SsarTaxCashCheck => new CheckboxElement(ssarTaxPaymentCashCheck);
        public CheckboxElement SsarTaxFromAccount => new CheckboxElement(ssarTaxPaymentFromAccount);
        public CheckboxElement SsarTaxPayrollWithholding => new CheckboxElement(ssarTaxPaymentPayrollWithholding);
        public CheckboxElement SsarTaxLoan => new CheckboxElement(ssarTaxPaymentLoan);
        public CheckboxElement SsarTaxSellToCover => new CheckboxElement(ssarTaxPaymentSellToCover);
        public CheckboxElement SsarTaxWithholdToCover => new CheckboxElement(ssarTaxPaymentWHTC);
        public CheckboxElement SsarSellAll => new CheckboxElement(ssarShareElectionSellAll);
        public CheckboxElement SsarSellRemaining => new CheckboxElement(ssarShareElectionRemaining);

        // CSAR
        public CheckboxElement CsarTaxCashCheck => new CheckboxElement(csarTaxPaymentCashCheck);
        public CheckboxElement CsarTaxFromAccount => new CheckboxElement(csarTaxPaymentFromAccount);
        public CheckboxElement CsarTaxPayrollWithholding => new CheckboxElement(csarTaxPaymentPayrollWithholding);
        public CheckboxElement CsarTaxLoan => new CheckboxElement(csarTaxPaymentLoan);

        // RS Portal Configuration
        public string InitialTaxElectionText { get { return initialTaxElectionText.Value(); } set { initialTaxElectionText.Set(value); } }
        public string ChangeTaxElectionText { get { return changeTaxElectionText.Value(); } set { changeTaxElectionText.Set(value); } }
        public string SubmitTaxElectionText { get { return submitTaxElectionText.Value(); } set { submitTaxElectionText.Set(value); } }

        // Restricted Stock Deferrals
        public CheckboxElement TerminationOnTerm => new CheckboxElement(terminationOnTerm);
        public CheckboxElement TerminationOnDate => new CheckboxElement(terminationOnDate);
        public CheckboxElement TerminationInYears => new CheckboxElement(terminationInYears);
        public string RestrictedStockDeferralOnDate { get { return restrictedStockDeferralOnDate.Value(); } set { restrictedStockDeferralOnDate.Set(value); } }
        public string ReleaseTermYears { get { return releaseTermYears.Value(); } set { releaseTermYears.Set(value); } }
    }

    public class TaxPaymentConfig : BaseComponent
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "label.ng-binding")]
        private IWebElement label;

        [FindsBy(How = How.CssSelector, Using = "[class='col-sm-3 top-buffer10 ng-binding']")]
        private IWebElement name;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='taxConfig.defaultTaxPaymentMethod']")]
        private IWebElement defaultTaxPaymentMethod;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='taxConfig.defaultTaxPaymentMethodDuringBlackout']")]
        private IWebElement defaultTaxPaymentMethodDuringBlackout;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='taxConfig.participantTaxPaymentElectionPermitted']")]
        private IWebElement participantTaxPaymentElectionPermitted;

        [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'taxPaymentElectionChoices') and contains(@id, 'Cash/Check')]")]
        private IWebElement taxPaymentElectionChoicesCashCheck;

        [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'taxPaymentElectionChoices') and contains(@id, 'Loan')]")]
        private IWebElement taxPaymentElectionChoicesLoan;

        [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'taxPaymentElectionChoices') and contains(@id, 'From Account')]")]
        private IWebElement taxPaymentElectionChoicesFromAccount;

        [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'taxPaymentElectionChoices') and contains(@id, 'Payroll Withholding')]")]
        private IWebElement taxPaymentElectionChoicesPayrollWithholding;

        [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'taxPaymentElectionChoices') and contains(@id, 'Sell to Cover')]")]
        private IWebElement taxPaymentElectionChoicesSellToCover;

        [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'taxPaymentElectionChoices') and contains(@id, 'Withhold to Cover')]")]
        private IWebElement taxPaymentElectionChoicesWithholdToCover;

        [FindsBy(How = How.Id)]
        private IWebElement electionperiodOpensDays;

        [FindsBy(How = How.Id)]
        private IWebElement electionperiodClosesDays;

#pragma warning restore 649
        #endregion


        public TaxPaymentConfig(ISearchContext container)
            : base(container)
        {
        }

        public string Label => label.Text;

        public string Name => name.Value();

        public TaxPaymentConfig SelectDefaultTaxPaymentMethod(string value)
        {
            new SelectElement(defaultTaxPaymentMethod).SelectByText(value);
            return this;
        }

        public TaxPaymentConfig SelectDefaultTaxPaymentMethod(TaxPaymentMethod value)
        {
            return SelectDefaultTaxPaymentMethod(value.GetDescription());
        }

        public TaxPaymentConfig SelectDefaultTaxPaymentMethodDuringBlackout(string value)
        {
            new SelectElement(defaultTaxPaymentMethodDuringBlackout).SelectByText(value);
            return this;
        }

        public TaxPaymentConfig SelectDefaultTaxPaymentMethodDuringBlackout(TaxPaymentMethod value)
        {
            return SelectDefaultTaxPaymentMethodDuringBlackout(value.GetDescription());
        }

        /// <summary>
        /// ParticipantTaxPaymentElectionPermitted
        /// </summary>
        public CheckboxElement ParticipantCanChooseTaxPayment => new CheckboxElement(participantTaxPaymentElectionPermitted);
        public CheckboxElement CashCheck => new CheckboxElement(taxPaymentElectionChoicesCashCheck);
        public CheckboxElement Loan => new CheckboxElement(taxPaymentElectionChoicesLoan);
        public CheckboxElement SellToCover => new CheckboxElement(taxPaymentElectionChoicesSellToCover);
        public CheckboxElement FromAccount => new CheckboxElement(taxPaymentElectionChoicesFromAccount);
        public CheckboxElement PayrollWithholding => new CheckboxElement(taxPaymentElectionChoicesPayrollWithholding);
        public CheckboxElement WithholdToCover => new CheckboxElement(taxPaymentElectionChoicesWithholdToCover);

        public string ElectionPeriodOpens => electionperiodOpensDays.Value();
        public string ElectionPeriodCloses => electionperiodClosesDays.Value();

        public TaxPaymentConfig EnterElectionPeriodOpensDays(string value)
        {
            electionperiodOpensDays.Set(value);
            return this;
        }

        public TaxPaymentConfig EnterElectionPeriodOpensDays(int value)
        {
            return EnterElectionPeriodOpensDays(value.ToString());
        }

        public TaxPaymentConfig EnterElectionPeriodClosesDays(string value)
        {
            electionperiodClosesDays.Set(value);
            return this;
        }

        public TaxPaymentConfig EnterElectionPeriodClosesDays(int value)
        {
            return EnterElectionPeriodClosesDays(value.ToString());
        }
    }
}
