using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class TransactionDetails : BaseEmPage<TransactionDetails>
    {
        private readonly string PATH = "/em/Administration/Transactions/Index";
        private readonly string FRAGMENT_START = "/Transactions/TransactionDetails/";

        public enum TransactionDetailsType
        {
            Unknown,

            /// <summary>
            /// Stock Option
            /// </summary>
            [Description("/Detail")]
            Detail,

            /// <summary>
            /// Restricted Stock
            /// </summary>
            [Description("/RSEvent")]
            RSEvent,

            /// <summary>
            /// Performance
            /// </summary>
            [Description("/PerformanceEvent")]
            PerformanceEvent
        }

        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.CssSelector, Using = "a[ui-sref='Transactions.EquityTransactions']")]
        private IWebElement equityTransactions;

        // Participant Details
        [FindsBy(How = How.Id)]
        private IWebElement participantId;
        [FindsBy(How = How.Id)]
        private IWebElement participantName;
        [FindsBy(How = How.Id)]
        private IWebElement participantStatus;
        [FindsBy(How = How.Id)]
        private IWebElement terminationDate;
        [FindsBy(How = How.Id)]
        private IWebElement participantRelationship;
        [FindsBy(How = How.Id)]
        private IWebElement participantTaxId;
        [FindsBy(How = How.Id)]
        private IWebElement participantAccountNumber;

        //  Grant Details
        [FindsBy(How = How.Id)]
        private IWebElement grantNumber;
        [FindsBy(How = How.Id)]
        private IWebElement grantDate;
        [FindsBy(How = How.Id)]
        private IWebElement grantType;
        [FindsBy(How = How.Id)]
        private IWebElement grantPrice;
        [FindsBy(How = How.Id)]
        private IWebElement sharesGranted;
        [FindsBy(How = How.Id)]
        private IWebElement plan;
        [FindsBy(How = How.Id)]
        private IWebElement earlyExerciseEarly;
        [FindsBy(How = How.Id)]
        private IWebElement eventDate;

        // Event Details

        [FindsBy(How = How.Id)]
        private IWebElement eventType;

        [FindsBy(How = How.Id)]
        private IWebElement scheduledDate;

        [FindsBy(How = How.Id)]
        private IWebElement eventShares;

        [FindsBy(How = How.Id)]
        private IWebElement ordinaryIncome;

        [FindsBy(How = How.Id)]
        private IWebElement sharesSold;

        [FindsBy(How = How.Id)]
        private IWebElement cashDistributed;

        [FindsBy(How = How.Id)]
        private IWebElement totalTaxesDue;

        [FindsBy(How = How.Id)]
        private IWebElement sharesWithheldforTaxes;

        [FindsBy(How = How.Id)]
        private IWebElement FMVOnEventDate;

        [FindsBy(How = How.Id)]
        private IWebElement DEShares;

        [FindsBy(How = How.Id)]
        private IWebElement grossShares;

        [FindsBy(How = How.Id)]
        private IWebElement sharesWithHeld;

        [FindsBy(How = How.Id)]
        private IWebElement sharesWithheldFmvOverride;

        [FindsBy(How = How.Id)]
        private IWebElement netSharesIssued;

        [FindsBy(How = How.Id)]
        private IWebElement performanceFactor;

        [FindsBy(How = How.Id)]
        private IWebElement incrementalShares;

        [FindsBy(How = How.Id)]
        private IWebElement performanceSharesCancelled;

        // Exercise Details
        [FindsBy(How = How.Id)]
        private IWebElement exerciseDate;
        [FindsBy(How = How.Id)]
        private IWebElement exerciseStatus;
        [FindsBy(How = How.Id)]
        private IWebElement sharesExercised;
        [FindsBy(How = How.Id)]
        private IWebElement sharesEarlyExercised;

        [FindsBy(How = How.Id)]
        private IWebElement sarAppreciationFMV;

        [FindsBy(How = How.Id)]
        private IWebElement sarAppreciationValue;

        [FindsBy(How = How.Id)]
        private IWebElement sarAppreciationShares;

        [FindsBy(How = How.Id)]
        private IWebElement dateElected;
        [FindsBy(How = How.Id)]
        private IWebElement approvalDate;
        [FindsBy(How = How.Id)]
        private IWebElement settlementDate;
        [FindsBy(How = How.Id)]
        private IWebElement clientExerciseId;
        [FindsBy(How = How.Id)]
        private IWebElement grantPriceMethod;
        [FindsBy(How = How.Id)]
        private IWebElement taxPaymentMethod;
        [FindsBy(How = How.Id)]
        private IWebElement shareElection;
        [FindsBy(How = How.Id)]
        private IWebElement surrender;
        [FindsBy(How = How.Id)]
        private IWebElement grantPriceSharePMTRounding;
        [FindsBy(How = How.Id)]
        private IWebElement taxSharePaymentRounding;
        [FindsBy(How = How.Id)]
        private IWebElement handlingOfUpResidual;
        [FindsBy(How = How.Id)]
        private IWebElement handlingOfDownResidual;
        [FindsBy(How = How.Id)]
        private IWebElement stockSwapPaymentMethod;
        [FindsBy(How = How.Id)]
        private IWebElement surrenderedShares;
        [FindsBy(How = How.Id)]
        private IWebElement salePrice;
        [FindsBy(How = How.Id)]
        private IWebElement grossProceeds;
        [FindsBy(How = How.Id)]
        private IWebElement feesAndCommissions;

        [FindsBy(How = How.Id)]
        private IWebElement shareToDistribute;

        [FindsBy(How = How.Id)]
        private IWebElement FMVOnExerciseDate;
        [FindsBy(How = How.Id)]
        private IWebElement witholdToCoverFMV;
        [FindsBy(How = How.Id)]
        private IWebElement stockSwapFMV;
        [FindsBy(How = How.Id)]
        private IWebElement totalGrantPrice;
        [FindsBy(How = How.Id)]
        private IWebElement valueOfSharesExercised;
        [FindsBy(How = How.Id)]
        private IWebElement sellRemainingTaxableGain;
        [FindsBy(How = How.Id, Using = "83bElection")]
        private IWebElement Election83;
        [FindsBy(How = How.Id, Using = "83BElectionDate")]
        private IWebElement ElectionDate;
        [FindsBy(How = How.Id)]
        private IWebElement attestation;
        [FindsBy(How = How.Id)]
        private IWebElement saleDate;
        [FindsBy(How = How.Id)]
        private IWebElement sellRemaining;

        [FindsBy(How = How.CssSelector, Using = "[is-open='ctrl.exerciseSettlementDetails.open']")]
        private IWebElement container;

        //  Taxes
        [FindsBy(How = How.Id)]
        private IWebElement newTaxItemId;

        [FindsBy(How = How.Id)]
        private IWebElement rate;

        [FindsBy(How = How.Id)]
        private IWebElement amount;

        [FindsBy(How = How.Id)]
        private IWebElement rateAmount;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.createTaxItem()'], [ng-click='ctrl.addNewTaxItem()']")]
        private IWebElement createTaxItem;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.reloadTaxItems()']")]
        private IWebElement reloadTaxItems;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'taxItem')]")]
        private IList<IWebElement> taxItems;

        // Exercise Settlement Details
        [FindsBy(How = How.CssSelector, Using = "table.table-striped tbody tr")]
        private IList<IWebElement> exerciseSettlementDetailsRecords;

        [FindsBy(How = How.CssSelector, Using = "[ng-repeat='transaction in ctrl.transactionSvc.exercise.transaction.securityTransactions']")]
        private IList<IWebElement> securityIssuanceRecordRecords;

#pragma warning restore 649, 169
        #endregion

        private readonly ILoadableComponent parentPage;
        private readonly int id;
        private readonly TransactionDetailsType type;
        private readonly string fragment;

        public TransactionDetailsActions<TransactionDetails> Actions { get; }

        public TransactionDetails(IWebDriver driver)
                : this(driver, -1, TransactionDetailsType.Unknown, null) { }

        public TransactionDetails(IWebDriver driver, int id, TransactionDetailsType type, ILoadableComponent parentPage)
                : base(driver)
        {
            this.parentPage = parentPage;
            this.id = id;
            this.type = type;

            if (id >= 0 && !type.Equals(TransactionDetailsType.Unknown))
            {
                fragment = FRAGMENT_START + id + type.GetDescription();
            }

            Actions = new TransactionDetailsActions<TransactionDetails>(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentContains(FRAGMENT_START);
            this.ElementDisplayed(participantId);
            this.ElementDisplayed(grantNumber);

            if (string.IsNullOrWhiteSpace(ParticipantId))
            {
                UnableToLoadMessage = "[TransactionDetails] ParticipantId is empty";
                return false;
            }

            if (string.IsNullOrWhiteSpace(GrantNumber))
            {
                UnableToLoadMessage = "[TransactionDetails] GrantNumber is empty";
                return false;
            }

            if (id >= 0)
            {
                if (!HasUrlId)
                {
                    UnableToLoadMessage = "[TransactionDetails] Missing UrlId";
                    return false;
                }

                if (Id != id)
                {
                    UnableToLoadMessage = "[TransactionDetails] Invalid UrlId";
                    return false;
                }
            }

            if (!type.Equals(TransactionDetailsType.Unknown) && !UrlType.Equals(type))
            {
                UnableToLoadMessage = "[TransactionDetails] Invalid TransactionDetailsType";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[TransactionDetails] Spinner is displayed";
                return false;
            }

            if (TotalTaxesDueDisplayed && string.IsNullOrWhiteSpace(TotalTaxesDue))
            {
                UnableToLoadMessage = "[TransactionDetails] TotalTaxesDue is displayed but empty";
                return false;
            }

            driver.WaitForPendingRequestsAndDigestCycle();

            log.Debug($"[TransactionDetails] TaxItems: {string.Join("; ", TaxItems.Select(x => x.Item))}");

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && fragment != null)
            {
                parentPage.Load();
                driver.Open(PATH, fragment);
            }
        }

        public TransactionDetailsType UrlType => UrlTypeAsString.GetValueFromDescription<TransactionDetailsType>();

        public string UrlTypeAsString => new Regex("(?<=TransactionDetails/\\d+)(/.+)").Match(driver.Url).Value;

        public EquityTransactionsList ToTransactions()
        {
            equityTransactions.Click();
            return new EquityTransactionsList(driver).Load();
        }

        // Participant Details
        public string ParticipantId => participantId.Value();
        public string ParticipantName => participantName.Value();
        public string ParticipantStatus => participantStatus.Value();
        public EquityHolderStatus ParticipantStatusAsEnum => ParticipantStatus.GetValueFromDescription<EquityHolderStatus>();
        public string TerminationDate => terminationDate.Value();
        public DateTime TerminationDateAsDateTime => DiabloHelper.ParseDate(TerminationDate);
        public string ParticipantRelationship => participantRelationship.Value();
        public string ParticipantTaxId => participantTaxId.Value();
        public string ParticipantAccountNumber => participantAccountNumber.Value();

        public string TotalGrantPrice => totalGrantPrice.Value();
        public decimal TotalGrantPriceAsDecimal => GetDecimal(totalGrantPrice);

        // Grant Details
        public string GrantNumber => grantNumber.Value();
        public string GrantDate => grantDate.Value();
        public string GrantType => grantType.Value();
        public string GrantPrice => grantPrice.Value();
        public decimal GrantPriceAsDecimal => decimal.Parse(GrantPrice);
        public string SharesGranted => sharesGranted.Value();
        public decimal SharesGrantedAsDecimal => decimal.Parse(SharesGranted);
        public string Plan => plan.Value();
        public string EarlyExerciseEarly => earlyExerciseEarly.Value();
        public string EventDate => eventDate.Value();
        public DateTime EventDateAsDateTime => DiabloHelper.ParseDate(EventDate);

        // Event Details
        public string EventType => eventType.Value();
        public bool ScheduledDateVisible => scheduledDate.IsDisplayed();
        public DateTime ScheduledDateAsDateTime => DiabloHelper.ParseDate(scheduledDate.Value());
        public string VestedReleased => eventShares.Value();
        public decimal VestedReleasedAsDecimal => decimal.Parse(VestedReleased, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);

        public string OrdinaryIncome
        {
            get
            {
                var value = ordinaryIncome.Value();
                log.Debug($"TransactionDetails.OrdinaryIncome = {value}");
                return value;
            }
        }

        public decimal OrdinaryIncomeAsDecimal => decimal.Parse(OrdinaryIncome);
        public bool TotalTaxesDueDisplayed => totalTaxesDue.IsDisplayed();
        public string TotalTaxesDue
        {
            get
            {
                var value = totalTaxesDue.Value();
                log.Debug($"TransactionDetails.TotalTaxesDue = {value}");
                return value;
            }
        }
        public decimal TotalTaxesDueAsDecimal => decimal.Parse(TotalTaxesDue);

        // Exercise Detail

        public string ExerciseDate { get { return exerciseDate.Value(); } set { exerciseDate.Set(value); } }
        public DateTime ExerciseDateAsDateTime => DiabloHelper.ParseDate(ExerciseDate);
        public TransactionDetails EnterExerciseDate(DateTime value) => EnterDate(exerciseDate, value);
        public string ExerciseStatus => exerciseStatus.Value();
        public ExerciseStatus ExerciseStatusAsEnum => ExerciseStatus.GetValueFromDescription<ExerciseStatus>();

        public string SharesExercised => sharesExercised.Value();
        public decimal SharesExercisedAsDecimal => decimal.Parse(SharesExercised);
        public TransactionDetails EnterSharesExercised(decimal value)
        {
            sharesExercised.Set(value.ToString());
            return this;
        }

        public string SharesEarlyExercised => sharesEarlyExercised.Value();
        public decimal SharesEarlyExercisedAsDecimal => decimal.Parse(SharesEarlyExercised);
        public bool SharesEarlyExercisedDisplayed => sharesEarlyExercised.IsDisplayed();

        public string ClientExerciseId => clientExerciseId.Value();

        public string SarAppreciationFMV => sarAppreciationFMV.Value();
        public decimal SarAppreciationFMVAsDecimal => decimal.Parse(SarAppreciationFMV);
        public string SarAppreciationValue => sarAppreciationValue.Value();
        public decimal SarAppreciationValueAsDecimal => decimal.Parse(SarAppreciationValue);
        public string SarAppreciationShares => sarAppreciationShares.Value();
        public decimal SarAppreciationSharesAsDecimal => decimal.Parse(SarAppreciationShares);

        public string GrantPriceMethod => grantPriceMethod.Value();
        public AwardPaymentMethod GrantPriceMethodAsEnum => GrantPriceMethod.GetValueFromDescription<AwardPaymentMethod>();
        public string TaxPaymentMethod => taxPaymentMethod.Value();
        public TaxPaymentMethod TaxPaymentMethodAsEnum => TaxPaymentMethod.GetValueFromDescription<TaxPaymentMethod>();
        public string ShareElection => shareElection.Value();
        public string StockSwapPaymentMethod => stockSwapPaymentMethod.Value();
        public decimal SurrenderedShares => decimal.Parse(surrenderedShares.Value());

        public string SalePrice => salePrice.Value();
        public decimal SalePriceAsDecimal => decimal.Parse(SalePrice);
        public bool SalePriceEnabled => salePrice.Enabled;
        public TransactionDetails EnterSalePrice(decimal value)
        {
            salePrice.Set(value.ToString());
            return this;
        }

        public string SharesToDistribute => shareToDistribute.Value();
        public decimal SharesToDistributeAsDecimal => decimal.Parse(SharesToDistribute);

        public decimal StockSwapFMVAsDecimal => decimal.Parse(StockSwapFMV);

        public string GrantPriceShareRounding => grantPriceSharePMTRounding.Value();
        public TransactionDetails SelectGrantPriceShareRounding(RoundingRule roundingRule)
        {
            grantPriceSharePMTRounding.Set(roundingRule.GetDescription());
            return this;
        }

        public string TaxShareRounding => taxSharePaymentRounding.Value();
        public TransactionDetails SelectTaxShareRounding(RoundingRule roundingRule)
        {
            taxSharePaymentRounding.Set(roundingRule.GetDescription());
            return this;
        }

        public string HandlingOfUpResidual => handlingOfUpResidual.Value();
        public TransactionDetails SelectHandlingOfUpResidual(RoundingResidualTreatment residualTreatment)
        {
            handlingOfUpResidual.Set(residualTreatment.GetDescription());
            return this;
        }

        public string HandlingOfDownResidual => handlingOfDownResidual.Value();
        public TransactionDetails SelectHandlingOfDownResidual(RoundingResidualTreatment residualTreatment)
        {
            handlingOfDownResidual.Set(residualTreatment.GetDescription());
            return this;
        }

        // ---
        public string SaleDate => saleDate.Value();

        // Taxes
        public IReadOnlyList<string> TaxItemNames => new SelectElement(newTaxItemId).Options.Select(e => e.Text).ToList().AsReadOnly();

        public TransactionDetails FocusTaxItemsSection()
        {
            createTaxItem.ScrollToCenter();
            return this;
        }

        public TransactionDetails SelectTaxItemName(string value)
        {
            new SelectElement(newTaxItemId).SelectByText(value);
            return this;
        }

        public TransactionDetails SelectRateType()
        {
            driver.ScrollToTop();
            rate.Click();
            return this;
        }

        public TransactionDetails SelectAmoutType()
        {
            driver.ScrollToTop();
            amount.Click();
            return this;
        }

        public TransactionDetails SelectTaxType(TaxItemType taxItemType)
        {
            switch (taxItemType)
            {
                case TaxItemType.Rate: return SelectRateType();
                case TaxItemType.Amount: return SelectAmoutType();
                default: throw new ArgumentException(nameof(taxItemType));
            }
        }

        public TransactionDetails EnterRateAmount(string value)
        {
            rateAmount.Set(value);
            return this;
        }

        public void ClickAddTaxItem()
        {
            driver.ScrollToTop();
            createTaxItem.Click();
        }

        public TransactionDetails AddTaxItem()
        {
            ClickAddTaxItem();
            Alert.WaitSpinning(driver);
            new Alert(driver).ExpectingSuccess().Load();
            return new TransactionDetails(driver).Load();
        }

        public TransactionDetails AddTaxItem(string taxItemName, TaxItemType taxItemType, decimal rateOrAmount)
        {
            SelectTaxItemName(taxItemName);
            SelectTaxType(taxItemType);
            EnterRateAmount(rateOrAmount.ToString());
            return AddTaxItem();
        }

        public Alert AddTaxItemExpectingError()
        {
            ClickAddTaxItem();
            return new Alert(driver).ExpectingError().Load();
        }

        private void ClickReloadTaxItem()
        {
            reloadTaxItems.ScrollToCenter();
            reloadTaxItems.Click();
        }

        public bool ReloadTaxItemsButtonEnabled => reloadTaxItems.Enabled;

        public TransactionDetails ReloadTaxItems()
        {
            ClickReloadTaxItem();
            Alert.WaitSpinning(driver);
            //new Alert(driver).ExpectingSucccess().Load();
            return new TransactionDetails(driver).Load();
        }

        public Alert ReloadTaxItemExpectingError()
        {
            ClickReloadTaxItem();
            return new Alert(driver).ExpectingError().Load();
        }

        public IReadOnlyList<TaxEntry> TaxItems => taxItems.Select(e => new TaxEntry(e)).ToList().AsReadOnly();

        public string WithholdToCoverFMV => witholdToCoverFMV.Value();
        public decimal WithholdToCoverFMVAsDecimal => decimal.Parse(WithholdToCoverFMV);
        public TransactionDetails EnterWithholdToCoverFMV(decimal value)
        {
            witholdToCoverFMV.Set(value.ToString());
            return this;
        }


        public string StockSwapFMV => stockSwapFMV.Value();
        // Need to 
        public string FmvOnExerciseDate => FMVOnExerciseDate.Value();

        public string FmvOnEventDate => FMVOnEventDate.Value();
        public decimal FmvOnEventDateAsDecimal => decimal.Parse(FmvOnEventDate, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);

        public TransactionDetails EnterFmvOnExerciseDate(string value)
        {
            FMVOnExerciseDate.Set(value);
            return this;
        }

        public TransactionDetails EnterFmvOnExerciseDate(decimal value)
        {
            return EnterFmvOnExerciseDate(value.ToString());
        }

        public decimal FmvOnExerciseDateAsDecimal => decimal.Parse(FmvOnExerciseDate);

        public decimal DeShares => decimal.Parse(DEShares.Value(), NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);

        public decimal GrossShares => decimal.Parse(grossShares.Value(), NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);

        public decimal WitholdToCoverFmvAsDecimal => decimal.Parse(WithholdToCoverFMV);

        public string ApprovalDate => approvalDate.Value();
        public DateTime? ApprovalDateAsDateTime => GetNullableDate(approvalDate);

        public string SettlementDate => settlementDate.Value();
        public DateTime SettlementDateAsDateTime => DiabloHelper.ParseDate(SettlementDate);
        public bool SettlementDateReadOnly => settlementDate.IsReadOnly();

        public TransactionDetails EnterSettlementDate(DateTime value)
        {
            settlementDate.Set(DiabloHelper.Date(value));
            return this;
        }

        public IReadOnlyList<ExerciseSettlementDetailsRecord> ExerciseSettlementDetailsRecords =>
            exerciseSettlementDetailsRecords.Select(e => new ExerciseSettlementDetailsRecord(e)).ToList().AsReadOnly();

        public IReadOnlyList<SecurityIssuanceRecord> SecurityIssuanceRecords =>
            securityIssuanceRecordRecords.Select(e => new SecurityIssuanceRecord(e)).ToList().AsReadOnly();

        public string SharesWithheldForTaxes => sharesWithheldforTaxes.Value();
        public decimal SharesWithheldForTaxesAsDecimal => decimal.Parse(SharesWithheldForTaxes, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);

        public string SharesWithheld => sharesWithHeld.Value();
        public decimal SharesWithheldAsDecimal => decimal.Parse(SharesWithheld);

        public string SharesWithheldFmvOverride => sharesWithheldFmvOverride.Value();
        public decimal SharesWithheldFmvOverrideAsDecimal => decimal.Parse(SharesWithheldFmvOverride, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);

        public string NetSharesIssued => netSharesIssued.Value();
        public decimal NetSharesIssuedAsDecimal => decimal.Parse(NetSharesIssued, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);

        public string PerformanceFactor => performanceFactor.Value();
        public decimal PerformanceFactorAsDecimal => decimal.Parse(PerformanceFactor, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);

        public string IncrementalShares => incrementalShares.Value();
        public decimal IncrementalSharesAsDecimal => decimal.Parse(IncrementalShares, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);

        public string PerformanceSharesCancelled => performanceSharesCancelled.Value();
        public decimal PerformanceSharesCancelledAsDecimal => decimal.Parse(PerformanceSharesCancelled, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);

        public string SharesSold => sharesSold.Value();
        public decimal SharesSoldAsDecimal => decimal.Parse(SharesSold, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);
        public void EnterSharesSold(decimal value) => sharesSold.Set(value.ToString());
    }

    public class ExerciseSettlementDetailsRecord : BaseComponent
    {

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "td:nth-child(1)")]
        private IWebElement name;

        [FindsBy(How = How.CssSelector, Using = "td:nth-child(2)")]
        private IWebElement cashValue;

        [FindsBy(How = How.CssSelector, Using = "td:nth-child(3)")]
        private IWebElement shareValue;

#pragma warning restore 649
        #endregion

        private readonly IWebElement container;

        public ExerciseSettlementDetailsRecord(IWebElement container)
            : base(container)
        {
            this.container = container;
        }

        public string Name => name.Value();
        public string CashValue => cashValue.Value();
        public decimal CashValueAsDecimal => decimal.Parse(CashValue, NumberStyles.Currency | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);
        public string ShareValue => shareValue.Value();
        public decimal ShareValueAsDecimal => decimal.Parse(ShareValue);

        public ExerciseSettlementDetailsRecord Focus()
        {
            //container.Focus();
            container.ScrollIntoView();
            return this;
        }

        public static implicit operator string(ExerciseSettlementDetailsRecord r)
        {
            return r.Name + " " + r.CashValue + " " + r.ShareValue;
        }
    }

    public class SecurityIssuanceRecord : BaseComponent
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "div:nth-child(1)")]
        private IWebElement security;

        [FindsBy(How = How.CssSelector, Using = "div:nth-child(2)")]
        private IWebElement certificateNumber;

        [FindsBy(How = How.CssSelector, Using = "div:nth-child(3)")]
        private IWebElement registeredName;

        [FindsBy(How = How.CssSelector, Using = "div:nth-child(4)")]
        private IWebElement issueType;

        [FindsBy(How = How.CssSelector, Using = "div:nth-child(5)")]
        private IWebElement source;

        [FindsBy(How = How.CssSelector, Using = "div:nth-child(6)")]
        private IWebElement issuedShares;

        [FindsBy(How = How.CssSelector, Using = "div:nth-child(7)")]
        private IWebElement issueDate;

        [FindsBy(How = How.CssSelector, Using = "div:nth-child(8)")]
        private IWebElement sharePrice;

        [FindsBy(How = How.CssSelector, Using = "div:nth-child(9)")]
        private IWebElement transferredStatus;

#pragma warning restore 649
        #endregion

        private readonly IWebElement container;

        public SecurityIssuanceRecord(IWebElement container)
            : base(container)
        {
            this.container = container;
        }

        public string Security => security.GetNodeText().Trim();
        public string CertificateNumber => certificateNumber.GetNodeText().Trim();
        public string RegisteredName => registeredName.GetNodeText().Trim();
        public string IssueType => issueType.GetNodeText().Trim();
        public string Source => source.GetNodeText().Trim();
        public decimal IssuedShares => decimal.Parse(issuedShares.GetNodeText().Trim());
        public DateTime IssueDate => DiabloHelper.ParseDate(issueDate.GetNodeText().Trim());
        public decimal SharePrice => decimal.Parse(sharePrice.GetNodeText().Trim(), NumberStyles.Currency);
        public string TransferredStatus => transferredStatus.GetNodeText().Trim();
    }
}
