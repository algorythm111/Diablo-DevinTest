using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using static System.Globalization.NumberStyles;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class GrantDetailsProfile : BaseEmPage<GrantDetailsProfile>
    {
        private const string PATH = "/em/Administration/Grants/Detail/{type}/{id}";
        private const string PATH_REGEXP = "/em/Administration/Grants/Detail/[A-Z]{3,5}/[\\d]+";
        private const string FRAGMENT = "/Profile";

        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.XPath, Using = "//h1/a[contains(@href, '/Administration/Grants/Index')]")]
        private IWebElement grants;

        // Details
        [FindsBy(How = How.Id, Using = "participant")]
        private IWebElement participant;

        [FindsBy(How = How.Id, Using = "participantId")]
        private IWebElement participantId;

        [FindsBy(How = How.Id)]
        private IWebElement grantNumberPrefix;

        [FindsBy(How = How.Id, Using = "grantNumber")]
        private IWebElement grantNumber;

        [FindsBy(How = How.Id)]
        private IWebElement grantNumberSuffix;

        [FindsBy(How = How.Id, Using = "grantType")]
        private IWebElement grantType;

        [FindsBy(How = How.Id, Using = "grantDate")]
        private IWebElement grantDate;

        [FindsBy(How = How.Id, Using = "grantPrice")]
        private IWebElement grantPrice;

        [FindsBy(How = How.Id, Using = "purchasePrice")]
        private IWebElement purchasePrice;

        [FindsBy(How = How.Id, Using = "marketPrice")]
        private IWebElement marketPriceAtGrant;

        [FindsBy(How = How.Id, Priority = 0)]
        [FindsBy(How = How.Name, Priority = 1)]
        private IWebElement sharesGranted; // id changes. Why?

        [FindsBy(How = How.Name)]
        private IWebElement sharesAndOriginalGranted;

        [FindsBy(How = How.CssSelector, Using = ".control-label[for='sharesGranted']")]
        private IWebElement sharesGrantedLabel;

        [FindsBy(How = How.Id)]
        private IWebElement isoTaxAsNQSO;

        [FindsBy(How = How.Id, Using = "optionPlanList")]
        private IWebElement plan;

        [FindsBy(How = How.Id, Using = "vestingTemplate")]
        private IWebElement vestingTemplate;

        [FindsBy(How = How.Id, Using = "vestingStartDate")]
        private IWebElement vestingStartDate;

        [FindsBy(How = How.Id, Using = "grantStatus")]
        private IWebElement grantStatus;

        [FindsBy(How = How.Id)]
        private IWebElement shareBalance;

        [FindsBy(How = How.Id)]
        private IWebElement exercisableShares;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.grantService.grant.cancelledShares']")]
        private IWebElement cancelledShares;

        [FindsBy(How = How.Id)]
        private IWebElement totalExercised;

        [FindsBy(How = How.Id)]
        private IWebElement vestedExercised;

        [FindsBy(How = How.Id)]
        private IWebElement unvestedExercised;

        [FindsBy(How = How.Id)]
        private IWebElement vestedDeferred;

        [FindsBy(How = How.Id)]
        private IWebElement vestedReleased;

        [FindsBy(How = How.Id)]
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.grantService.grant.sharesVested']")]
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.grantService.grant.vestedShares']")] // 11/9/2017: old locator, will be removed
        private IWebElement vestedBalance;

        [FindsBy(How = How.Id, Using = "deu")]
        private IWebElement deuType;

        [FindsBy(How = How.Id)]
        private IWebElement sysEntryDate;

        [FindsBy(How = How.Id)]
        private IWebElement accountingCreateDate;

        [FindsBy(How = How.Id)]
        private IWebElement retEligDate;

        [FindsBy(How = How.Id)]
        private IWebElement optExpirationDate;

        [FindsBy(How = How.Id)]
        private IWebElement termDate;

        [FindsBy(How = How.Id)]
        private IWebElement exerExpirationDate;

        [FindsBy(How = How.Id)]
        private IWebElement linkedCancelledGrant;

        [FindsBy(How = How.Id)]
        private IWebElement linkedReGrant;

        [FindsBy(How = How.Id)]
        private IWebElement accountingMethod;

        [FindsBy(How = How.Id)]
        private IWebElement amortizeExpenseFrom;

        [FindsBy(How = How.Id)]
        private IWebElement suspendVestProcessing;

        [FindsBy(How = How.Id)]
        private IWebElement suspenseEffectiveDate;

        [FindsBy(How = How.Id)]
        private IWebElement suspenseReleaseDate;

        [FindsBy(How = How.Id)]
        private IWebElement grantComment;

        [FindsBy(How = How.Id)]
        private IWebElement awardLabels;

        [FindsBy(How = How.Id)]
        private IWebElement opted83b;

        [FindsBy(How = How.Id)]
        private IWebElement filingDate83b;

        // Online Grant Acceptance
        [FindsBy(How = How.Id)]
        private IWebElement grantPackage;

        [FindsBy(How = How.Id)]
        private IWebElement grantActionSetup;

        [FindsBy(How = How.Id)]
        private IWebElement grantActionStatus;

        [FindsBy(How = How.Id)]
        private IWebElement specialInstructions;

        [FindsBy(How = How.Id)]
        private IWebElement grantAcceptBy;

        [FindsBy(How = How.Id)]
        private IWebElement grantActionStatusChangedByName;

        [FindsBy(How = How.Id)]
        private IWebElement grantActionStatusChangedByID;

        [FindsBy(How = How.Id)]
        private IWebElement grantActionStatusChangeTimestmap;



        [FindsBy(How = How.Name, Using = "performanceType")]
        private IWebElement performanceType;

        [FindsBy(How = How.Id)]
        private IWebElement performanceSched;

        // Other Actions
        [FindsBy(How = How.XPath, Using = "//*[@id='allowEarlyExercise']/..")]
        private IWebElement allowEarlyExerciseCheckbox;

        [FindsBy(How = How.XPath, Using = "//*[@id='requireExerciseApproval']/..")]
        private IWebElement requireExerciseApprovalCheckbox;

        // Plan Provision Overrides

        [FindsBy(How = How.Id)]
        private IWebElement terminationActionVoluntary;

        [FindsBy(How = How.Id)]
        private IWebElement terminationActionInvoluntary;

        [FindsBy(How = How.Id, Using = "terminationActionFor Cause")]
        private IWebElement terminationActionForCause;

        [FindsBy(How = How.Id)]
        private IWebElement terminationActionRetirement;

        [FindsBy(How = How.Id)]
        private IWebElement terminationActionDisability;

        [FindsBy(How = How.Id)]
        private IWebElement terminationActionDeath;

        [FindsBy(How = How.Id)]
        private IWebElement terminationPeriodVoluntary;

        [FindsBy(How = How.Id)]
        private IWebElement terminationPeriodInvoluntary;

        [FindsBy(How = How.Id, Using = "terminationPeriodFor Cause")]
        private IWebElement terminationPeriodForCause;

        [FindsBy(How = How.Id)]
        private IWebElement terminationPeriodRetirement;

        [FindsBy(How = How.Id)]
        private IWebElement terminationPeriodDisability;

        [FindsBy(How = How.Id)]
        private IWebElement terminationPeriodDeath;

        [FindsBy(How = How.Id)]
        private IWebElement terminationUnitVoluntary;

        [FindsBy(How = How.Id)]
        private IWebElement terminationUnitInvoluntary;

        [FindsBy(How = How.Id, Using = "terminationUnitFor Cause")]
        private IWebElement terminationUnitForCause;

        [FindsBy(How = How.Id)]
        private IWebElement terminationUnitRetirement;

        [FindsBy(How = How.Id)]
        private IWebElement terminationUnitDisability;

        [FindsBy(How = How.Id)]
        private IWebElement terminationUnitDeath;

        [FindsBy(How = How.Id, Using = "releaseAtTerm")]
        private IWebElement releaseAtTermination;

        [FindsBy(How = How.Id, Using = "releaseDateAfterDefer")]
        private IWebElement releaseDateAfterDeferral;

        // Broker Settings

        [FindsBy(How = How.CssSelector, Using = "label[for='brokerCode.objectKey-1']")]
        private IWebElement hiddenFromParticipantLabel;

        private IList<IWebElement> grantCodes => driver.FindElements(By.CssSelector("[id^='grantCode.objectKey-']"));

        // Vesting, Release, Deferral, and Tax Event Processing Defaults

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'ctrl.grantService.grant.awardProcessingDefaults')]")]
        private IList<IWebElement> taxEvents;

#pragma warning restore 649, 169
        #endregion

        private readonly string type;
        private readonly string id;
        private readonly ILoadableComponent parentPage;
        private readonly string path;

        public bool Opted83bEnabled => opted83b.IsEnabled();

        public GrantDetailsActions Actions { get; }
        public GrantDetailsTabBar TabBar { get; }


        public GrantDetailsProfile(IWebDriver driver)
            : this(driver, null, null, null) { }

        public GrantDetailsProfile(IWebDriver driver, AwardType type, int id, ILoadableComponent parentPage)
            : this(driver, type.GetDescription(), id.ToString(), parentPage) { }

        public GrantDetailsProfile(IWebDriver driver, string type, string id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.type = type;
            this.id = id;
            this.parentPage = parentPage;

            Actions = new GrantDetailsActions(driver);
            TabBar = new GrantDetailsTabBar(driver);

            if (!string.IsNullOrEmpty(type) && !string.IsNullOrEmpty(id))
            {
                this.path = PATH.Replace("{type}", type).Replace("{id}", id);
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(participant);

            if (path != null && !driver.CurrentPathEqualsTo(path))
            {
                UnableToLoadMessage = "[GrantDetailsProfile] Invalid path";
                return false;
            }
            else if (!driver.CurrentPathMatches(PATH_REGEXP))
            {
                UnableToLoadMessage = "[GrantDetailsProfile] path does not match regexp";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[GrantDetailsProfile] Spinner is displayed";
                return false;
            }

            // added Apr 5, 2018
            // wait for /api/award/awardoptions
            if (string.IsNullOrWhiteSpace(Plan))
            {
                UnableToLoadMessage = "[GrantDetailsProfile] Plan is empty";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && path != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
        }

        // Online Grant Acceptance
        public string GrantPackage => grantPackage.Value();
        public string GrantActionSetup => grantActionSetup.Value();
        public GrantActionSetup GrantActionSetupAsEnum => GrantActionSetup.GetValueFromDescription<GrantActionSetup>();
        public string GrantActionStatus => grantActionStatus.Value();
        public GrantActionStatus GrantActionStatusAsEnum => GrantActionStatus.GetValueFromDescription<GrantActionStatus>();
        public string SpecialInstructions => specialInstructions.Value();
        public SpecialInstructions SpecialInstructionsAsEnum => SpecialInstructions.GetValueFromDescription<SpecialInstructions>();
        public string GrantAcceptByDate => grantAcceptBy.Value();
        public string GrantActionStatusChangedByName => grantActionStatusChangedByName.Value();
        public string GrantActionStatusChangedById => grantActionStatusChangedByID.Value();
        public string GrantActionStatusChangedDate => grantActionStatusChangeTimestmap.Value();
        public DateTime GrantActionStatusChangedDateAsDateTime => DiabloHelper.ParseDate(GrantActionStatusChangedDate);


        #region Setters

        public GrantDetailsProfile EnterGrantNumber(string value)
        {
            grantNumber.Set(value);
            return this;
        }

        public GrantDetailsProfile EnterGrantDate(string value)
        {
            grantDate.Set(value);
            return this;
        }

        public GrantDetailsProfile EnterGrantDate(DateTime value)
        {
            return EnterGrantDate(DiabloHelper.Date(value));
        }

        public GrantDetailsProfile EnterGrantPrice(string value)
        {
            grantPrice.Set(value);
            return this;
        }

        public GrantDetailsProfile EnterGrantPrice(decimal value)
        {
            return EnterGrantPrice(value.ToString());
        }

        public GrantDetailsProfile EnterPurchasePrice(string value)
        {
            purchasePrice.Set(value);
            return this;
        }

        public GrantDetailsProfile EnterPurchasePrice(decimal value)
        {
            return EnterPurchasePrice(value.ToString());
        }

        public GrantDetailsProfile EnterMarketPrice(string v)
        {
            marketPriceAtGrant.Set(v);
            return this;
        }

        public GrantDetailsProfile EnterMarketPrice(decimal value)
        {
            return EnterMarketPrice(value.ToString());
        }

        public GrantDetailsProfile SelectGrantPackageCode(string value)
        {
            grantPackage.Set(value);
            return this;
        }

        public GrantDetailsProfile SelectGrantActionSetup(string value)
        {
            grantActionSetup.Set(value);
            return this;
        }

        public GrantDetailsProfile SelectGrantActionSetup(GrantActionSetup value)
        {
            return SelectGrantActionSetup(value.GetDescription());
        }

        public GrantDetailsProfile SelectGrantActionStatus(string value)
        {
            grantActionStatus.Set(value);
            return this;
        }

        public GrantDetailsProfile SelectGrantActionStatus(GrantActionStatus value)
        {
            return SelectGrantActionStatus(value.GetDescription());
        }



        /// <summary>
        /// Enter SHARES GRANTED.
        /// The field is enabled for Pending grants only.
        /// </summary>
        /// <param name="value"></param>
        public GrantDetailsProfile EnterSharesGranted(string value)
        {
            sharesGranted.Set(value);
            return this;
        }

        public GrantDetailsProfile EnterSharesGranted(decimal value)
        {
            return EnterSharesGranted(value.ToString());
        }

        public GrantDetailsProfile SelectPlan(string value)
        {
            plan.Set(value);
            return this;
        }

        public GrantDetailsProfile SelectPlan(int value)
        {
            new SelectElement(plan).SelectByValue($"number:{value}");
            return this;
        }

        public GrantDetailsProfile SelectVestingTemplate(string value)
        {
            vestingTemplate.Set(value);
            return this;
        }

        public GrantDetailsProfile SelectVestingTemplate(int value)
        {
            new SelectElement(vestingTemplate).SelectByValue($"number:{value}");
            return this;
        }

        public GrantDetailsProfile SelectPerformanceCycle(string value)
        {
            performanceSched.Set(value);
            return this;
        }

        /// <summary>
        /// Select another Performance Cycle that is non selected now
        /// </summary>
        /// <returns></returns>
        public string ChangePerformanceCycle()
        {
            var cycle = PerformanceCycles.First(s => !s.Equals(PerformanceCycle));
            SelectPerformanceCycle(cycle);
            return cycle;
        }

        public GrantDetailsProfile EnterVestingStartDate(string value)
        {
            vestingStartDate.Set(value);
            return this;
        }

        public GrantDetailsProfile EnterVestingStartDate(DateTime value)
        {
            return EnterVestingStartDate(DiabloHelper.Date(value));
        }

        public GrantDetailsProfile EnterAccountingCreateDate(string value)
        {
            accountingCreateDate.Set(value);
            return this;
        }

        public GrantDetailsProfile EnterAccountingCreateDate(DateTime value)
        {
            return EnterAccountingCreateDate(DiabloHelper.Date(value));
        }

        public GrantDetailsProfile EnterRetirementEligibilityDate(string value)
        {
            retEligDate.Set(value);
            return this;
        }

        public GrantDetailsProfile EnterRetirementEligibilityDate(DateTime value)
        {
            return EnterRetirementEligibilityDate(DiabloHelper.Date(value));
        }

        public GrantDetailsProfile EnterOptionExpirationDate(string value)
        {
            optExpirationDate.Set(value);
            return this;
        }

        public GrantDetailsProfile EnterOptionExpirationDate(DateTime value)
        {
            return EnterOptionExpirationDate(DiabloHelper.Date(value));
        }

        public GrantDetailsProfile EnterExerciseExpirationDate(string value)
        {
            exerExpirationDate.Set(value);
            return this;
        }

        public GrantDetailsProfile EnterExerciseExpirationDate(DateTime value)
        {
            return EnterExerciseExpirationDate(DiabloHelper.Date(value));
        }

        public bool OptionExpirationDateDisplayed => optExpirationDate.IsDisplayed();

        public GrantDetailsProfile SelectAccountingMethod(string value)
        {
            accountingMethod.Set(value);
            return this;
        }

        public GrantDetailsProfile SelectAmortizeExpenseFrom(string value)
        {
            amortizeExpenseFrom.Set(value);
            return this;
        }

        public GrantDetailsProfile SelectAmortizeExpenseFrom(ExpenseStartType value)
        {
            return SelectAmortizeExpenseFrom(value.GetDescription());
        }

        public GrantDetailsProfile SelectPerformanceType(string value)
        {
            performanceType.Set(value);
            return this;
        }

        public GrantDetailsProfile Select83bElection(string value)
        {
            opted83b.SelectOptionOnceReady(value);
            return this;
        }

        public GrantDetailsProfile Select83bElection(bool value)
        {
            return Select83bElection(value ? "Yes" : "No");
        }

        public GrantDetailsProfile Enter83bFilingDate(string value)
        {
            filingDate83b.Set(value);
            return this;
        }

        public GrantDetailsProfile Enter83bFilingDate(DateTime value)
        {
            return Enter83bFilingDate(DiabloHelper.Date(value));
        }

        public CheckboxElement IsoTaxAsNqso => new CheckboxElement(isoTaxAsNQSO);

        // ---

        public GrantDetailsProfile SelectSuspendVestProcessing(string value)
        {
            suspendVestProcessing.Set(value);
            return this;
        }

        public GrantDetailsProfile SelectSuspendVestProcessing(AwardSuspensionType value)
        {
            return SelectSuspendVestProcessing(value.GetDescription());
        }

        public GrantDetailsProfile EnterSuspenseEffectiveDate(string value)
        {
            suspenseEffectiveDate.Set(value);
            return this;
        }

        public GrantDetailsProfile EnterSuspenseReleaseDate(string value)
        {
            suspenseReleaseDate.Set(value);
            return this;
        }

        public GrantDetailsProfile EnterGrantComment(string value)
        {
            grantComment.Set(value);
            return this;
        }

        public GrantDetailsProfile SelectLabel(params string[] values)
        {
            new MultiSelectPopup(awardLabels).Load().SelectByText(values);
            awardLabels.Click();
            return this;
        }

        public GrantDetailsProfile SetAwardLabels(params string[] values)
        {
            new MultiSelectPopup(awardLabels).Load().UncheckAll().SelectByText(values);
            awardLabels.Click();
            return this;
        }

        public GrantDetailsProfile EnterUserDefinedField(int index, string value)
        {
            grantCodes[index].Set(value);
            return this;
        }

        public GrantDetailsProfile EnterUserDefinedFields(IEnumerable<string> values)
        {
            foreach (var valueAndIndex in values.Select((Value, Index) => new { Value, Index }))
            {
                EnterUserDefinedField(valueAndIndex.Index, valueAndIndex.Value);
            }
            return this;
        }

        #endregion

        #region Readonly
        public bool NameReadonly => participant.IsReadOnly();
        public bool ParticipantIdReadonly => participantId.IsReadOnly();
        public bool GrantTypeReadonly => grantType.IsReadOnly();
        public bool GrantStatusReadonly => grantStatus.IsReadOnly();
        public bool SysEntryDateReadonly => sysEntryDate.IsReadOnly();
        public bool MarketPriceAtGrantReadonly => marketPriceAtGrant.IsReadOnly();
        #endregion

        #region Getters
        public string Name { get { return participant.Value(); } }
        public string ParticipantId { get { return participantId.Value(); } }
        public string GrantNumber
        {
            get
            {
                var n = grantNumber.Value();
                log.Debug($"GrantDetailsProfile.GrantNumber = {n}");
                return n;
            }
        }
        public string Prefix { get { return grantNumberPrefix.Value(); } }
        public string Suffix { get { return grantNumberSuffix.Value(); } }

        public string GrantType { get { return grantType.Value(); } }
        public AwardType AwardType => GrantType.GetValueFromDescription<AwardType>();
        public string GrantDate { get { return grantDate.Value(); } }
        public DateTime GrantDateAsDateTime { get { return DiabloHelper.ParseDate(GrantDate); } }
        public string GrantPrice { get { return grantPrice.Value(); } }
        public decimal GrantPriceAsDecimal { get { return decimal.Parse(GrantPrice); } }
        public string PurchasePrice { get { return purchasePrice.Value(); } }
        public string MarketPriceAtGrant { get { return marketPriceAtGrant.Value(); } }
        public decimal MarketPriceAtGrantAsDecimal { get { return decimal.Parse(MarketPriceAtGrant); } }

        public string SharesGranted { get { return sharesGranted.Value(); } }
        public decimal SharesGrantedAsDecimal => decimal.Parse(SharesGranted);
        public string SharesGrantedAndOriginalSharesGranted { get { return sharesAndOriginalGranted.Value(); } }
        public IList<decimal> SharesGrantedAndOriginalSharesGrantedAsDecimals => SharesGrantedAndOriginalSharesGranted.Split('/').Select(s => decimal.Parse(s.Trim(), AllowThousands | AllowDecimalPoint)).ToList();
        public string SharesGrantedLabel { get { return sharesGrantedLabel.Value(); } }
        public string Plan => plan.Value();
        public int PlanId => new SelectElement(plan).SelectedOption.GetAttribute("value").Replace("number:", "").ToInt();
        public bool VestingTemplateEnabled => vestingTemplate.Enabled;
        public string VestingTemplate { get { return vestingTemplate.Value(); } }
        public string ExercisableShares { get { return exercisableShares.Value(); } }
        public decimal ExercisableSharesAsDecimal => decimal.Parse(ExercisableShares);
        public string CancelledShares { get { return cancelledShares.Value(); } }
        public decimal CancelledSharesAsDecimal => decimal.Parse(CancelledShares);
        public string VestedDeferred { get { return vestedDeferred.Value(); } }
        public decimal VestedDeferredAsDecimal => decimal.Parse(VestedDeferred);
        public string VestedExercised => vestedExercised.Value();
        public decimal VestedExercisedAsDecimal => decimal.Parse(VestedExercised);
        public string UnvestedExercised => unvestedExercised.Value();
        public decimal UnvestedExercisedAsDecimal => decimal.Parse(UnvestedExercised);
        public string GrantStatus { get { return grantStatus.Value(); } }
        public GrantStatus GrantStatusAsEnum => GrantStatus.GetValueFromDescription<GrantStatus>();
        public string OutstandingShares { get { return shareBalance.Value(); } }
        public decimal OutstandingSharesAsDecimal => decimal.Parse(OutstandingShares);
        public string VestedBalance { get { return vestedBalance.Value(); } }
        public string TotalExercised => totalExercised.Value();
        public decimal TotalExercisedAsDecimal => decimal.Parse(TotalExercised);
        /// <summary>
        /// VESTED
        /// </summary>
        public decimal VestedBalanceAsDecimal => decimal.Parse(VestedBalance);
        public string VestedReleased { get { return vestedReleased.Value(); } }
        public decimal VestedReleasedAsDecimal => decimal.Parse(VestedReleased, AllowThousands | AllowDecimalPoint);
        public string DeuType => deuType.Value();
        public DividendEquivalentType DeuTypeAsEnum => DeuType.GetValueFromDescription<DividendEquivalentType>();
        public string PerformanceType { get { return performanceType.Value(); } }
        public PerformanceTreatmentType PerformanceTypeAsEnum => PerformanceType.GetValueFromDescription<PerformanceTreatmentType>();
        public string PerformanceCycle { get { return performanceSched.Value(); } }
        public bool PerformanceCycleEnabled { get { return performanceSched.Enabled; } }
        public List<string> PerformanceCycles => new SelectElement(performanceSched).Options.Select(e => e.Text).ToList();
        public string VestingStartDate { get { return vestingStartDate.Value(); } }
        public DateTime VestingStartDateAsDateTime => DiabloHelper.ParseDate(VestingStartDate);

        public string SysEntryDate { get { return sysEntryDate.Value(); } }
        public string AccountingCreateDate { get { return accountingCreateDate.Value(); } }
        public DateTime AccountingCreateDateAsDateTime => DiabloHelper.ParseDate(AccountingCreateDate);
        public string RetirementEligibilityDate => retEligDate.Value();
        public DateTime RetirementEligibilityDateAsDateTime { get { return DiabloHelper.ParseDate(RetirementEligibilityDate); } }
        public string OptionExpirationDate { get { return optExpirationDate.Value(); } }
        public DateTime OptionExpirationDateAsDateTime { get { return DiabloHelper.ParseDate(OptionExpirationDate); } }
        public string TerminationDate { get { return termDate.Value(); } }
        public string ExerciseExpirationDate { get { return exerExpirationDate.Value(); } }
        public DateTime ExerciseExpirationDateAsDateTime { get { return DiabloHelper.ParseDate(ExerciseExpirationDate); } }
        public string LinkedCancelledGrant { get { return linkedCancelledGrant.Value(); } }
        public string LinkedReGrant { get { return linkedReGrant.Value(); } }
        public string AccountingMethod { get { return accountingMethod.Value(); } }
        public string AmortizeExpenseFrom { get { return amortizeExpenseFrom.Value(); } }
        public ExpenseStartType AmortizeExpenseFromAsEnum => AmortizeExpenseFrom.GetValueFromDescription<ExpenseStartType>();
        public string SuspendVestProcessing { get { return suspendVestProcessing.Value(); } }
        public string SuspenseEffectiveDate => suspenseEffectiveDate.Value();
        public string SuspenseReleaseDate => suspenseReleaseDate.Value();

        public CheckboxElement AllowEarlyExercise => new CheckboxElement(allowEarlyExerciseCheckbox);

        public bool HiddenFromParticipantVisible => hiddenFromParticipantLabel.IsDisplayed();

        public GrantDetailsProfile ExercisableSharesDisplayed()
        {
            exercisableShares.WaitDisplayed();
            return this;
        }

        public GrantDetailsProfile ReleasedSharesDisplayed()
        {
            vestedReleased.WaitDisplayed();
            return this;
        }

        public CheckboxElement RequireExerciseApproval => new CheckboxElement(requireExerciseApprovalCheckbox);

        public string GrantComment => grantComment.Value();
        public IReadOnlyList<string> AwardLabels
        {
            get
            {
                var values = new MultiSelectPopup(awardLabels).Load().SelectedOptions;
                awardLabels.Click();
                return values;
            }
        }

        public TerminationAction TerminationAction(TermReason reason)
        {
            string actionDecription = TerminationActionElement(reason).Value();
            return actionDecription.GetValueFromDescription<TerminationAction>();
        }

        private IWebElement TerminationActionElement(TermReason reason)
        {
            switch (reason)
            {
                case TermReason.ForCause: return terminationActionForCause;
                case TermReason.Voluntary: return terminationActionVoluntary;
                case TermReason.Involuntary: return terminationActionInvoluntary;
                case TermReason.DueToDeath: return terminationActionDeath;
                case TermReason.DueToDisability: return terminationActionDisability;
                case TermReason.DueToRetirement: return terminationActionRetirement;
                default: throw new ArgumentException();
            }
        }

        public TerminationExercisePeriod TerminationExercisePeriod(TermReason reason)
        {
            string decription = TerminationExercisePeriodElement(reason).Value();
            return decription.GetValueFromDescription<TerminationExercisePeriod>();
        }

        private IWebElement TerminationExercisePeriodElement(TermReason reason)
        {
            switch (reason)
            {
                case TermReason.ForCause: return terminationPeriodForCause;
                case TermReason.Voluntary: return terminationPeriodVoluntary;
                case TermReason.Involuntary: return terminationPeriodInvoluntary;
                case TermReason.DueToDeath: return terminationPeriodDeath;
                case TermReason.DueToDisability: return terminationPeriodDisability;
                case TermReason.DueToRetirement: return terminationPeriodRetirement;
                default: throw new ArgumentException();
            }
        }

        public decimal TerminationPeriodUnits(TermReason reason)
        {
            return decimal.Parse(TerminationPeriodUnitsElement(reason).Value());
        }

        private IWebElement TerminationPeriodUnitsElement(TermReason reason)
        {
            switch (reason)
            {
                case TermReason.ForCause: return terminationUnitForCause;
                case TermReason.Voluntary: return terminationUnitVoluntary;
                case TermReason.Involuntary: return terminationUnitInvoluntary;
                case TermReason.DueToDeath: return terminationUnitDeath;
                case TermReason.DueToDisability: return terminationUnitDisability;
                case TermReason.DueToRetirement: return terminationUnitRetirement;
                default: throw new ArgumentException();
            }
        }

        public string ReleaseAtTermination => releaseAtTermination.Value();

        public string ReleaseDateAfterDeferral => releaseDateAfterDeferral.Value();

        public bool ReleaseDateAfterDeferralEnabled => releaseDateAfterDeferral.Enabled;

        public GrantDetailsProfile EnterReleaseDateAfterDeferral(string value)
        {
            releaseDateAfterDeferral.Set(value);
            return this;
        }

        public GrantDetailsProfile EnterReleaseDateAfterDeferral(DateTime value)
        {
            return EnterReleaseDateAfterDeferral(DiabloHelper.Date(value));
        }

        public GrantDetailsProfile SelectDeuType(DividendEquivalentType value)
        {
            deuType.Set(value.GetDescription());
            return this;
        }

        public string UserDefinedField(int index) => grantCodes[index].Value();
        public IList<string> UserDefinedFields => grantCodes.Select(e => e.Value()).ToList();
        public CheckboxElement UserDefinedFieldCheckBox(int index) => new CheckboxElement(grantCodes[index]);

        #endregion

        #region Plan Provision Overrides

        public GrantDetailsProfile SelectVoluntaryTerminationAction(string value)
        {
            new SelectElement(terminationActionVoluntary).SelectByText(value);
            return this;
        }

        public GrantDetailsProfile SelectInvoluntaryTerminationAction(string value)
        {
            new SelectElement(terminationActionInvoluntary).SelectByText(value);
            return this;
        }

        public GrantDetailsProfile SelectForCauseTerminationAction(string value)
        {
            new SelectElement(terminationActionForCause).SelectByText(value);
            return this;
        }

        public GrantDetailsProfile SelectRetirementTerminationAction(string value)
        {
            new SelectElement(terminationActionRetirement).SelectByText(value);
            return this;
        }

        public GrantDetailsProfile SelectDisabilityTerminationAction(string value)
        {
            new SelectElement(terminationActionDisability).SelectByText(value);
            return this;
        }

        public GrantDetailsProfile SelectDeathTerminationAction(string value)
        {
            new SelectElement(terminationActionDeath).SelectByText(value);
            return this;
        }

        public GrantDetailsProfile SelectTerminationAction(TermReason reason, TerminationAction action)
        {
            var strAction = action.GetDescription();
            switch (reason)
            {
                case TermReason.ForCause: return SelectForCauseTerminationAction(strAction);
                case TermReason.Voluntary: return SelectVoluntaryTerminationAction(strAction);
                case TermReason.Involuntary: return SelectInvoluntaryTerminationAction(strAction);
                case TermReason.DueToDeath: return SelectDeathTerminationAction(strAction);
                case TermReason.DueToDisability: return SelectDisabilityTerminationAction(strAction);
                case TermReason.DueToRetirement: return SelectRetirementTerminationAction(strAction);
                default: throw new ArgumentException();
            }
        }

        public GrantDetailsProfile SelectTerminationAction(TermReason reason, TerminationAction action, TerminationExercisePeriod period, decimal units)
        {
            var strAction = action.GetDescription();
            switch (reason)
            {
                case TermReason.ForCause:
                    terminationPeriodForCause.Set(period.GetDescription());
                    terminationUnitForCause.Set(units.ToString());
                    return SelectForCauseTerminationAction(strAction);
                case TermReason.Voluntary:
                    terminationPeriodVoluntary.Set(period.GetDescription());
                    terminationUnitVoluntary.Set(units.ToString());
                    return SelectVoluntaryTerminationAction(strAction);
                case TermReason.Involuntary:
                    terminationPeriodInvoluntary.Set(period.GetDescription());
                    terminationUnitInvoluntary.Set(units.ToString());
                    return SelectInvoluntaryTerminationAction(strAction);
                case TermReason.DueToDeath:
                    terminationPeriodDeath.Set(period.GetDescription());
                    terminationUnitDeath.Set(units.ToString());
                    return SelectDeathTerminationAction(strAction);
                case TermReason.DueToDisability:
                    terminationPeriodDisability.Set(period.GetDescription());
                    terminationUnitDisability.Set(units.ToString());
                    return SelectDisabilityTerminationAction(strAction);
                case TermReason.DueToRetirement:
                    terminationPeriodRetirement.Set(period.GetDescription());
                    terminationUnitRetirement.Set(units.ToString());
                    return SelectRetirementTerminationAction(strAction);
                default: throw new ArgumentException();
            }
        }

        #endregion


        public GrantsList ToGrants()
        {
            grants.Click();
            return new GrantsList(driver).Load();
        }

        [Obsolete("Use .Reload()")]
        public GrantDetailsProfile SaveAndRefresh()
        {
            new GrantDetailsActions(driver).Save();
            driver.Navigate().Refresh();
            return new GrantDetailsProfile(driver).Load();
        }

        /// <summary>
        /// Grant type taken from the url. Ex: "ISO", "NQSO", etc.
        /// </summary>
        public string UrlType => new Regex("(?<=Detail/)([A-Z]+)").Match(driver.Url).Value;

        public IReadOnlyList<TaxEventItem> TaxEvents => taxEvents.Select(e => new TaxEventItem(e)).ToList().AsReadOnly();

        public TaxEventItem GetTaxEvent(TransactionType transactionType)
        {
            return TaxEvents.FirstOrDefault(t => t.TransactionType.Equals(transactionType));
        }

        public class TaxEventItem : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'taxEvent')]")]
            private IWebElement taxEvent;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'election')]")]
            private IWebElement election;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'paymentMethod')]")]
            private IWebElement paymentMethod;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@id, 'shareElection')]")]
            private IWebElement shareElection;

#pragma warning restore 649
            #endregion

            private readonly ISearchContext context;

            public TaxEventItem(ISearchContext context)
                : base(context)
            {
                this.context = context;
            }

            public string TaxEvent => taxEvent.Value();
            public TransactionType TransactionType => TaxEvent.GetValueFromDescription<TransactionType>();

            public TaxEventItem SelectElection(string value)
            {
                new SelectElement(election).SelectByText(value);
                return this;
            }

            public TaxEventItem SelectElection(ElectionMethod value)
            {
                return SelectElection(value.GetDescription());
            }

            public string SelectedElection =>
                new SelectElement(election).SelectedOption.Text;

            public ElectionMethod SelectedElectionAsEnum =>
                SelectedElection.GetValueFromDescription<ElectionMethod>();

            public TaxEventItem SelectTaxPaymentMethod(string value)
            {
                new SelectElement(paymentMethod).SelectByText(value);
                return this;
            }

            public string SelectedTaxPaymentMethod =>
                new SelectElement(paymentMethod).SelectedOption.Text;

            public TaxPaymentMethod SelectedTaxPaymentMethodAsEnum =>
                SelectedTaxPaymentMethod.GetValueFromDescription<TaxPaymentMethod>();

            public TaxEventItem SelectTaxPaymentMethod(TaxPaymentMethod value)
            {
                return SelectTaxPaymentMethod(value.GetDescription());
            }

            public TaxEventItem SelectShareElection(string value)
            {
                new SelectElement(shareElection).SelectByText(value);
                return this;
            }

            public TaxEventItem SelectShareElection(ShareElectionMethod value)
            {
                return SelectShareElection(value.GetDescription());
            }

            public string SelectedShareElection =>
                new SelectElement(shareElection).SelectedOption.Text;

            public ShareElectionMethod SelectedShareElectionAsEnum =>
                SelectedShareElection.GetValueFromDescription<ShareElectionMethod>();
        }
    }
}