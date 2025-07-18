namespace settings.plans {

    // reference data
    const terminationAwardTypes = ['ISO', 'NQSO', 'CSAR', 'SSAR', 'PNQ', 'RSA', 'RSP', 'RSU', 'PSU', 'PSS', 'CRSU', 'CPSU', 'PIU'];
    let namingRuleAwardTypes = ['ISO', 'NQSO', 'CSAR', 'SSAR', 'PNQ', 'RSA', 'RSP', 'RSU', 'PSU', 'PSS', 'CPSU', 'CRSU', 'PIU'];
    const optionPlanProvisions = ['ISO', 'NQSO', 'CSAR', 'SSAR', 'PNQ'];
    const grantTypes = { A: "After", B: "Before" };

    export class PlanService {
        private static readonly grantNumberIncrMax = 0xFFFFFFFF; // 32-bit integer max
        public planLevelNextGrantNumberMax = PlanService.grantNumberIncrMax;

        // we track which plan ID we are on
        planId = 0;
        isProposed = false;
        mergingAndAcquisationEnabled = false;
        // data structures of the whole plan    
        isInitialized = { initialized: false };
        securityList = [];
        vestingTemplateList = [] as IVestingTemplateSlice[];
        terminationTypes = [];
        planDetail = {} as IStockIncentivePlan;
        planReserveShareParameters = [];
        planReserveShares = [];
        planGrantNamingRules = [];
        planProvisions = [];
        planFMVDefinitions = [] as IFairMarketValueDefinition[];
        planRoundingRules = [];
        planTaxPaymentConfigs = [];
        planDEUConfigs = [];
        planTerminationConfigs = [] as IAwardTerminationConfiguration[];
        planExercisePaymentShareElections = [];
        planExercisePackageList = [];

        //UIFlags
        hasISO = false;
        hasNQSO = false;
        hasSSAR = false;
        hasCSAR = false;
        hasRSU = false;
        hasRSA = false;
        hasCRSU = false;
        hasPSS = false;
        hasPSU = false;
        hasCPSU = false;
        hasPNQ = false;
        hasStockOptions = false;
        hasPerformanceAwards = false;
        hasRestrictedAwards = false;
        enableResidualCarryForward = this.$localStorage.userProfileLocal.enableResidualCarryForward;
        accessRestrictionConfigurations = this.$localStorage.userProfileLocal.accessRestrictionConfigurations;
        enableRetirementEligibilityRule = this.$localStorage.userProfileLocal.enableRetirementEligibilityRule;

        // shared validation context
        validationContext = {
            activeForm: 'Profile', // which form are we looking at?
            persistTabErrors: false, // should the tabs stay an ugly red due to errors?
            profileForm: true,
            fmvForm: true,
            reForm: true,
            roundingForm: true,
            transactionsForm: true,
            accountingForm: true,
            termForm: true,
            profitInterestForm: true,
            rightsForm: true,
            deuForm: true,

            isValid: () => {
                return this.validationContext.profileForm
                    && this.validationContext.fmvForm
                    && this.validationContext.roundingForm
                    && this.validationContext.transactionsForm
                    && this.validationContext.accountingForm
                    && (this.validationContext.profitInterestForm || !this.planDetail.enablePiu)
                    && this.validationContext.termForm
                    && this.validationContext.deuForm
                    && this.validationContext.rightsForm
                    && this.validationContext.reForm;
            }
        }


        // RE Rules
        rules: IRule[];
        removedRules = [] as IRemovedRule[];
        newRules = [] as INewRule[];
        updatedRules = [] as IUpdatedRule[];
        planRulesCopy = [] as IPlanRule[];
        planRules = [] as IPlanRule[];
        participantAttributes = [] as IParticipantAttributes[];
        allRuleDetails = [] as IPlanRule[];
        //RecalculateRE flag
        toRecalculateRE = false;

        // RE Share Settings
        planRetirementEligibilitySetting: IPLanRetirementEligibilitySetting;
        planRetirementEligibilitySettingCopy: IPLanRetirementEligibilitySetting;
        eligibleShares = Object.keys(TranchesProRate)
            .filter(key => key)
            .map(key => ({ name: key, id: TranchesProRate[key] }));

        prorationSettings: ProrationSettings = {
            creditForPartialMonths: null,
            denominator: {
                endDate: null,
                endDateType: null,
                rounding: null,
                startDate: null,
                startDateType: null
            },
            includeEndDateInProrationPeriod: null,
            numerator:  {
                endDateType: null,
                rounding: null,
                startDate: null,
                startDateType: null
            },
            ratio: null,
            roundingBase: null,
            roundingRule: null,
            terminationDatePlusMonthsFlag: null,
            tranchesToProrate: null,
            usePerformancePeriodFlag: null,
            vestingOnProratedShares: null,
            constantProrationOf: null,
            creditForMonthOfServiceDay: null,
            monthsConstant: null,
            terminationDatePlusMonths: null
        };

        get showPIU() {
            return this.$localStorage.userProfileLocal.showPIU;
        }
        get showMergingAndAcquisation() {
            return this.$localStorage.userProfileLocal.mergingAndAcquisationEnabled
        }
        get sharePrecision() {
            return this.$localStorage.userProfileLocal.sharePrecision;
        }

        get isMulticurrencyEnabled() {
            return this.$localStorage.userProfileLocal.foreignExchangeRateEnabled
                && this.$localStorage.userProfileLocal.companyCurrencySettings.allowMultiCurrency
                && this.$localStorage.userProfileLocal.companyCurrencySettings?.currencies?.length > 0;
        }

        static readonly $inject = [
            'planGatewaySvc',
            '$q',
            '$localStorage',
            '$timeout'
        ];

        constructor(
            private readonly planGatewaySvc: PlanGetawayService,
            private readonly $q: ng.IQService,
            private readonly $localStorage: LocalStorageService,
            private readonly $timeout: ng.ITimeoutService,
        ) {

        }

        formatShareNumber() {
            return 'formatNumberLocale:' + this.sharePrecision;
        }

        // selected award types derived from source data
        selectedAwardTypes = () => {
            const awardTypes = [];
            this.planDetail.linkedAwardTypes.forEach((item) => {
                const exists = awardTypes.indexOf(item);
                if (exists === -1) {
                    awardTypes.push(item);
                }
            });

            return awardTypes;
        }

        // api calls
        getSecurityList() {
            const securityListPromise = this.planGatewaySvc.getSecurityListPromise();
            return securityListPromise;
        }

        getVestingTemplateList() {
            const promise = this.planGatewaySvc.getVestingTemplateListPromise();
            return promise;
        }

        getPlanList(includeProposed = false) {
            const planListPromise = this.planGatewaySvc.getPlanListPromise(includeProposed);
            return planListPromise;
        }

        getPlanDetail(planId) {
            const planDetailPromise = this.planGatewaySvc.getPlanDetailPromise(planId, this.isProposed);
            return planDetailPromise;
        }

        getPlanReserveShareParameters(planId) {
            const planReserveShareParametersPromise = this.planGatewaySvc.getPlanReserveShareParametersPromise(planId, this.isProposed);
            return planReserveShareParametersPromise;
        }

        getPlanReserveShares(planId) {
            const planReserveSharesPromise = this.planGatewaySvc.getPlanReserveSharesPromise(planId, this.isProposed);
            return planReserveSharesPromise;
        }

        getPlanGrantNamingRules(planId) {
            const planGrantNamingRulesPromise = this.planGatewaySvc.getPlanGrantNamingRulesPromise(planId, this.isProposed);
            return planGrantNamingRulesPromise;
        }

        getPlanProvisions(planId) {
            const planProvisionsPromise = this.planGatewaySvc.getPlanProvisionsPromise(planId, this.isProposed);
            return planProvisionsPromise;
        }

        getPlanFMVDefinitions(planId) {
            const planFMVDefinitionsPromise = this.planGatewaySvc.getPlanFMVDefinitionsPromise(planId);
            return planFMVDefinitionsPromise;
        }

        getPlanRoundingRules(planId) {
            const planRoundingRulesPromise = this.planGatewaySvc.getPlanRoundingRulesPromise(planId);
            return planRoundingRulesPromise;
        }

        getPlanTaxPaymentConfigs(planId) {
            const planTaxPaymentConfigsPromise = this.planGatewaySvc.getPlanTaxPaymentConfigsPromise(planId, this.isProposed);
            return planTaxPaymentConfigsPromise;
        }

        getPlanDEUConfigs(planId) {
            const planPlanDEUConfigsPromise = this.planGatewaySvc.getPlanDEUConfigsPromise(planId);
            return planPlanDEUConfigsPromise;
        }

        getPlanTerminationConfigs(planId) {
            const planTerminationConfigsPromise = this.planGatewaySvc.getPlanTerminationConfigsPromise(planId, this.isProposed);
            return planTerminationConfigsPromise;
        }

        getPlanExercisePaymentShareElections(planId) {
            const planExercisePaymentShareElectionsPromise = this.planGatewaySvc.getPlanExercisePaymentShareElectionsPromise(planId, this.isProposed);
            return planExercisePaymentShareElectionsPromise;
        }

        getPlanExercisePackageList() {
            const getPlanExercisePackageListPromise = this.planGatewaySvc.getPlanExercisePackageList();
            return getPlanExercisePackageListPromise;
        }

        getCompanyPlans() {
            const getCompanyRulesPromise = this.planGatewaySvc.getCompanyRules();
            return getCompanyRulesPromise;
        }

        getPlanRules() {
            const getPlanRulesPromise = this.planGatewaySvc.getPlanRules(this.planId);
            return getPlanRulesPromise;
        }

        getPourOverActivityTypes() {
            const getPourOverActivityTypesPromise = this.planGatewaySvc.getPourOverActivityTypes();
            return getPourOverActivityTypesPromise;
        }

        getPlanPourOver(planId) {
            const getPlanPourOverPromise = this.planGatewaySvc.getPlanPourOver(planId);
            return getPlanPourOverPromise;
        }

        savePlanRules() {
            const savePlanRulesPromise = this.planGatewaySvc.savePlanRule(this.newRules, this.updatedRules, this.removedRules, this.toRecalculateRE, this.planId, this.planRetirementEligibilitySetting);
            return savePlanRulesPromise;
        }

        updatePlan(plan) {
            const updatePromise = this.planGatewaySvc.updatePlan(plan);
            return updatePromise;
        }

        createPlan(plan) {
            const createPromise = this.planGatewaySvc.createPlan(plan);
            return createPromise;
        }

        createSharePoolPourOver(pourOver) {
            const createSharePoolPourOverPromise = this.planGatewaySvc.createSharePoolPourOver(pourOver);
            return createSharePoolPourOverPromise;
        }

        convertProposedPlan(plan: IStockIncentivePlan): ng.IPromise<ISaveResult> {
            return this.loadDefaults().then(() => {
                this.planRoundingRules.forEach((planRoundingRule) => {
                    const roundingParams = planRoundingRule.displayName.split(' ');
                    let roundingTreatment = roundingParams[3];
                    if (planRoundingRule.displayName.indexOf('Pay Out') > -1) roundingTreatment = 'Pay Out';
                    else if (planRoundingRule.displayName.indexOf('Place in Taxes') > -1) roundingTreatment = 'Place in Taxes';

                    if (planRoundingRule.roundingPurpose === 'Restricted Awards Tax Payment: Withhold to Cover' ||
                        planRoundingRule.roundingPurpose === 'Handling of DOWN Exercise Residual Amounts' ||
                        planRoundingRule.roundingPurpose === 'Handling of UP Exercise Residual Amounts') {

                        planRoundingRule.roundingRule = roundingParams[1] as RoundingRule;
                        planRoundingRule.roundingResidualTreatment = roundingTreatment as RoundingResidualTreatment;
                    }
                });
                plan.roundingRuleDefinitions = this.planRoundingRules;
                plan.fairMarketValueDefinitions = this.planFMVDefinitions;
                const createPromise = this.planGatewaySvc.convertProposedPlan(plan);
                return createPromise;
            });
        }

        deletePlan(planId, isProposed?: boolean) {
            const deletePromise = this.planGatewaySvc.deletePlan(planId, isProposed);
            return deletePromise;
        }

        // initialization entry point
        initializeData(planId: number) {
            if (this.isInitialized.initialized === true) {
                return Promise.resolve();
            }

            this.planId = planId;
            this.securityList = [];
            this.planDetail = {} as IStockIncentivePlan;
            this.planReserveShareParameters = [];
            this.planReserveShares = [];
            this.planGrantNamingRules = [];
            this.planProvisions = [];
            this.planFMVDefinitions = [];
            this.planRoundingRules = [{
                roundingPurpose: 'PIU Stock Distribution',
                roundingRule: RoundingRule.Standard54,
                roundingCategory: RoundingCategory.ShareCalculation,
                roundingResidualTreatment: RoundingResidualTreatment.Ignore,
                displayName: '',
                isDisabled: false
            }];
            this.planTaxPaymentConfigs = [];
            this.planDEUConfigs = [];
            this.planTerminationConfigs = [];
            this.planExercisePaymentShareElections = [];

            if (planId === 0) {
                return this.loadDefaults();
            } else {
                return this._initializeData();
            }
        }

        /** load default data for new plans */
        loadDefaults = () => {
            if (this.isInitialized.initialized === true) {
                return Promise.resolve();
            }
            const promises = [
                this.initializeSecurityList(),
                this.initializeVestingTemplateList(),
                this.initializeOptions(),
            ];
            if (this.enableRetirementEligibilityRule) {
                promises.push(this.initializeCompanyRules());
            }

            return this.$q.all(promises).then(() => {

                this.planId = -1;
                this.mergingAndAcquisationEnabled = this.showMergingAndAcquisation ? true : false;
                this.planDetail = {} as IStockIncentivePlan;
                this.planDetail.assumedVestingTemplate = angular.isArray(this.vestingTemplateList) ? this.vestingTemplateList[0] : void 0;
                this.planDetail.linkedAwardTypes = [];
                this.planDetail.companyPlanId = '';
                this.planDetail.pricingModel = 'Black Scholes Model';
                this.planDetail.effectiveDate = new Date();
                this.planDetail.preAdoptionExpenseAllocation = 'Straight-Line';
                this.planDetail.postAdoptionExpenseAllocationPerformanceAwards = 'Straight-Line';
                this.planDetail.postAdoptionExpenseAllocationNonPerformanceAwards = 'Straight-Line';
                this.planDetail.grantLifeModel = 'Single Life';
                this.planDetail.straightLineExpensingMethod = 'Greater Of Pure Or ModifiedSL';
                this.planDetail.grantNumberLevel = 'Plan Level';
                this.planDetail.grantNumberPrefixLevel = 'Plan Level';
                this.planDetail.grantNumberSuffixLevel = 'Plan Level';
                this.planDetail.planLevelNextGrantNumber = null;
                this.planDetail.planLevelGrantPrefix = '';
                this.planDetail.planLevelGrantSuffix = '';
                this.planDetail.computeFairValueForPerformanceAwardsAsOf = 'Grant Date';
                this.planDetail.amortizeExpenseAsOf = 'Grant Date';
                this.planDetail.grantDateMarketPriceType = 'Prior Day Market Price';
                this.planDetail.defaultGrantActionSetup = 'None';
                this.planDetail.whenToApplyDefaultRSTaxPaymentMethod = 'Time Of Grant';
                this.planDetail.exercisePackage = '';
                this.planDetail.sharePrecision = 0;
                this.planDetail.releaseTerm = {} as IReleaseTerm;
                this.planDetail.releaseTerm.releaseTermType = 'On Termination';
                this.planDetail.releaseTerm.releaseDate = new Date();
                this.planDetail.taxElectionText = {} as ITaxElectionText;
                this.planDetail.taxElectionText.initialTaxElectionText = 'Please select methods for payment of taxes on vesting/release dates and for distribution of shares. These elections will apply to this Restricted Award unless and until they are 1) updated by you or 2) your company determines it must change the elections to comply with statutory requirements or plan provisions.';
                this.planDetail.taxElectionText.changeTaxElectionText = 'Your current elections for payment of taxes on vesting/release dates and for distribution of shares from this Restricted Award are shown below.';
                this.planDetail.taxElectionText.submitTaxElectionText = 'By selecting Submit Elections, I agree that the company may process tax payments for my restricted awards as shown below.';
                this.planDetail.piuVestingType = PiuVestingType.TimeBased;
                this.planDetail.piuDistributionMethod = PiuDistributionMethod.Unspecified;
                this.planDetail.piuWithholdDistributionAtPayout = false;
                this.planDetail.piuReq100PctVesting = false;
                this.planDetail.piuCashDistAccountingType = PiuDistributionAccountingType.BlackScholesModel;
                this.planDetail.piuCashDistAccountingMethod = PiuDistributionAccountingMethod.Variable;
                this.planDetail.piuStockDistAccountingType = PiuDistributionAccountingType.BlackScholesModel;
                this.planDetail.piuStockDistAccountingMethod = PiuDistributionAccountingMethod.Variable;
                this.planRules = [];

                if (!this.planDetail.security && this.securityList && this.securityList[0]) {
                    this.planDetail.security = this.securityList[0];
                }

                this.planProvisions = [
                    { awardType: 'ISO', expirationYears: 10, expirationMonths: 0, expirationDays: 0, allowEarlyExercise: false, requireExerciseApproval: false },
                    { awardType: 'NQSO', expirationYears: 10, expirationMonths: 0, expirationDays: 0, allowEarlyExercise: false, requireExerciseApproval: false },
                    { awardType: 'CSAR', expirationYears: 10, expirationMonths: 0, expirationDays: 0, allowEarlyExercise: false, requireExerciseApproval: false },
                    { awardType: 'SSAR', expirationYears: 10, expirationMonths: 0, expirationDays: 0, allowEarlyExercise: false, requireExerciseApproval: false },
                    { awardType: 'PNQ', expirationYears: 10, expirationMonths: 0, expirationDays: 0, allowEarlyExercise: false, requireExerciseApproval: false }
                ];


                this.planReserveShareParameters = [];
               
                this.planGrantNamingRules = [];
                namingRuleAwardTypes.forEach((awardType) => {
                    if (this.showPIU || awardType != 'PIU') {
                        const rule = this.generateGrantNamingRule(awardType);
                        this.planGrantNamingRules.push(rule);
                    }
                });

                const planFMVDefinitions: IFairMarketValueDefinition[] = [
                    { fairMarketValueType: { valueType: 'Grant Price', fairMarketValueCategory: FmvCategory.Options }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: 'Payment Shares for Withhold to Cover and Stock Swap', fairMarketValueCategory: FmvCategory.Options }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: 'SAR Appreciation', fairMarketValueCategory: FmvCategory.Options }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: 'Taxable Compensation', fairMarketValueCategory: FmvCategory.Options }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: 'Grant Date FMV', fairMarketValueCategory: FmvCategory.RestrictedStock }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: 'Tax Payment Shares', fairMarketValueCategory: FmvCategory.RestrictedStock }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: 'Taxable Compensation', fairMarketValueCategory: FmvCategory.RestrictedStock }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: 'CRSU Gross Cash Value', fairMarketValueCategory: FmvCategory.RestrictedStock }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: 'CPSU Gross Cash Value', fairMarketValueCategory: FmvCategory.RestrictedStock }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                    { fairMarketValueType: { valueType: 'Executive Compensation Disclosure Transaction Gain Price', fairMarketValueCategory: FmvCategory.Proxy }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior }
                ];

                planFMVDefinitions.push(...this.getDefaultPiuFmvDefinitions());

                this.planFMVDefinitions = planFMVDefinitions;

                const planRoundingRules: IRoundingRuleDefinition[] = [
                    { roundingPurpose: 'Vesting', roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: '', isDisabled: false },
                    { roundingPurpose: 'Performance - Cancelled Shares', roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: '', isDisabled: false },
                    { roundingPurpose: 'Performance - Incremental Shares', roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: '', isDisabled: false },
                    { roundingPurpose: 'Performance Banking Model w/out Carry Forward', roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: '', isDisabled: false },
                    { roundingPurpose: 'Dividend Equivalent Shares', roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: '', isDisabled: false },
                    { roundingPurpose: 'SAR Appreciation Shares', roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: '', isDisabled: false },
                    { roundingPurpose: 'Taxable Events with Fractional Shares/Units/DEUs', roundingRule: RoundingRule.Standard54, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: '', isDisabled: false },
                    { roundingPurpose: 'PIU Stock Distribution', roundingRule: RoundingRule.Standard54, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: '', isDisabled: false },
                    { roundingPurpose: 'Option Grant Price Payment:  Withhold to Cover', roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.SharePayment, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: '', isDisabled: false },
                    { roundingPurpose: 'Option/SARs Tax Payment: Withhold to Cover', roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.SharePayment, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: '', isDisabled: false },
                    { roundingPurpose: 'Option Grant Price Payment: Stock Swap', roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.SharePayment, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: '', isDisabled: false },
                    { roundingPurpose: 'Option Tax Payment:  Stock Swap', roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.SharePayment, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: '', isDisabled: false },
                    { roundingPurpose: 'Handling of DOWN Exercise Residual Amounts', roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.SharePayment, roundingResidualTreatment: RoundingResidualTreatment.Collect, displayName: 'Round Down and Collect', isDisabled: false },
                    { roundingPurpose: 'Handling of UP Exercise Residual Amounts', roundingRule: RoundingRule.Up, roundingCategory: RoundingCategory.SharePayment, roundingResidualTreatment: RoundingResidualTreatment.PayOut, displayName: 'Round Up and Pay Out', isDisabled: false },
                    { roundingPurpose: 'Restricted Awards Tax Payment: Withhold to Cover', roundingRule: RoundingRule.Down, roundingCategory: RoundingCategory.SharePayment, roundingResidualTreatment: RoundingResidualTreatment.Collect, displayName: 'Round Down and Collect', isDisabled: false }
                ];

                if (this.$localStorage.userProfileLocal.enableEnhancedTermination) {
                    planRoundingRules.push({ roundingPurpose: 'Proration', roundingRule: RoundingRule.Standard54, roundingCategory: RoundingCategory.ShareCalculation, roundingResidualTreatment: RoundingResidualTreatment.Ignore, displayName: 'Proration', isDisabled: false })
                }

                this.planRoundingRules = planRoundingRules;

                this.planDEUConfigs = [
                    { awardType: 'RSU', dividendEquivalentType: 'N/A', dividendEquivalentVestingMethod: 'Entire Schedule' },
                    { awardType: 'CRSU', dividendEquivalentType: 'N/A', dividendEquivalentVestingMethod: 'Entire Schedule' },
                    { awardType: 'PSU', dividendEquivalentType: 'N/A', dividendEquivalentVestingMethod: 'Entire Schedule' },
                    { awardType: 'CPSU', dividendEquivalentType: 'N/A', dividendEquivalentVestingMethod: 'Entire Schedule' }
                ];

                const planTaxPaymentConfigs: ITaxPaymentConfiguration[] = [
                    { awardType: 'RSA', taxEvent: TaxEventType.RSAPSSRSP83bElection, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'PSS', taxEvent: TaxEventType.RSAPSSRSP83bElection, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'CPSU', taxEvent: TaxEventType.CPSUNormalVestingWithPayout, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'CRSU', taxEvent: TaxEventType.CRSUNormalVestingWithPayout, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'RSA', taxEvent: TaxEventType.NormalVestingWithRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'RSP', taxEvent: TaxEventType.NormalVestingWithRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'PSS', taxEvent: TaxEventType.NormalVestingWithRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'PSU', taxEvent: TaxEventType.NormalVestingWithRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'RSU', taxEvent: TaxEventType.NormalVestingWithRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'PSU', taxEvent: TaxEventType.VestingWithDeferral, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'RSU', taxEvent: TaxEventType.VestingWithDeferral, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'PSU', taxEvent: TaxEventType.DeferredRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'RSU', taxEvent: TaxEventType.DeferredRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'RSU', taxEvent: TaxEventType.RSUDSURetirementEligibilityDate, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'RSU', taxEvent: TaxEventType.RSUDSUVestWithDeferralAfterRetirementEligibilityDate, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'RSU', taxEvent: TaxEventType.RSUDSUVestWithReleaseAfterRetirementEligibilityDate, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'RSA', taxEvent: TaxEventType.RSARetirementEligibilityDate, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused },
                    { awardType: 'RSA', taxEvent: TaxEventType.RSAVestWithReleaseAfterRetirementEligibilityDate, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.Unused }
                ];

                planTaxPaymentConfigs.push(...this.getDefaultPiuTaxConfigurations());

                this.planTaxPaymentConfigs = planTaxPaymentConfigs;

                this.planExercisePaymentShareElections = [
                    { awardType: 'ISO', allowedGrantPaymentMethods: [], allowedTaxPaymentMethods: [], allowedShareElectionMethods: [] },
                    { awardType: 'NQSO', allowedGrantPaymentMethods: [], allowedTaxPaymentMethods: [], allowedShareElectionMethods: [] },
                    { awardType: 'CSAR', allowedGrantPaymentMethods: [], allowedTaxPaymentMethods: [], allowedShareElectionMethods: [] },
                    { awardType: 'SSAR', allowedGrantPaymentMethods: [], allowedTaxPaymentMethods: [], allowedShareElectionMethods: [] },
                    { awardType: 'PNQ', allowedGrantPaymentMethods: [], allowedTaxPaymentMethods: [], allowedShareElectionMethods: [] }
                ];

                this.clearUIFlags();
                this.setAwardGroupings();
            }).finally(() => this.isInitialized.initialized = true);
        }

        // data initialization
        private initializeSecurityList() {
            const promise = this.getSecurityList();
            promise.then((result: any[]) => {
                this.securityList = _.sortBy(result, 'securityName');
            });
            return promise;
        }

        private initializeOptions = () => {
            return this.planGatewaySvc.getOptions().then(x => {
                this.terminationTypes = x.terminationTypes;
                this.planTerminationConfigs = terminationAwardTypes
                    .map(awardType => this.generateTermConfig(awardType));
            });
        }

        private initializePlanDetail() {
            const promise = this.getPlanDetail(this.planId);
            promise.then((result) => {
                this.planDetail = result;
                this.isProposed = result.isProposed;
                this.mergingAndAcquisationEnabled = false;
                this.planLevelNextGrantNumberMax = Math.min((result.planLevelNextGrantNumber || 0) + PlanService.grantNumberIncrMax, Number.MAX_SAFE_INTEGER);
                this.planDetail.effectiveDate = new Date(result.effectiveDate);
                if (!this.planDetail.releaseTerm) {
                    this.planDetail.releaseTerm = {} as IReleaseTerm;
                    this.planDetail.releaseTerm.releaseDate = new Date();
                } else {

                    this.planDetail.releaseTerm.releaseDate = this.planDetail.releaseTerm.releaseTermType === 'Date' ? new Date(result.releaseTerm.releaseDate) : new Date();
                    this.planDetail.releaseTerm.releaseYears = this.planDetail.releaseTerm.releaseTermType === 'Years' ? this.planDetail.releaseTerm.releaseYears : 0;
                }
            });
            return promise;
        }

        private initializePlanReserveShareParameters() {
            const promise = this.getPlanReserveShareParameters(this.planId);
            promise.then((result) => {
                this.planReserveShareParameters = result.data;
                if (!this.planReserveShareParameters) {
                    this.planReserveShareParameters = [];
                }
                this.planReserveShareParameters.forEach((item) => {
                    // fix the date formatting from .net
                    item.asOfDate = new Date(item.asOfDate);
                });
            });
            return promise;
        }

        private initializePlanReserveShares() {
            const promise = this.getPlanReserveShares(this.planId);
            promise.then((result) => {
                this.planReserveShares = result.data;
                if (!this.planReserveShares) {
                    this.planReserveShares = [];
                }
                this.planReserveShares.forEach((item) => {
                    // fix the date formatting from .net
                    item.asOfDate = new Date(item.asOfDate);
                });
            });
            return promise;
        }

        private initializePlanGrantNamingRules() {
            const promise = this.getPlanGrantNamingRules(this.planId);
            promise.then((result) => {
                this.planGrantNamingRules = result.data;
                if (!this.planGrantNamingRules) {
                    this.planGrantNamingRules = [];
                }
                namingRuleAwardTypes.forEach((awardType) => {
                    let found = false;
                    for (let i = 0; i < this.planGrantNamingRules.length; i++) {
                        if (this.planGrantNamingRules[i].awardType === awardType) {
                            found = true;
                            break;
                        }
                    }
                    if (!found) {
                        const rule = this.generateGrantNamingRule(awardType);
                        this.planGrantNamingRules.push(rule);
                    }

                });
                namingRuleAwardTypes = namingRuleAwardTypes.filter(nr => nr != 'PIU' || this.showPIU);
                this.planGrantNamingRules = namingRuleAwardTypes
                    .map(awardType => this.planGrantNamingRules.find(nr => nr.awardType == awardType))
                    .filter(nr => nr);
            });
            return promise;
        }

        private initializePlanProvisions() {
            const promise = this.getPlanProvisions(this.planId);
            promise.then((result) => {
                this.planProvisions = optionPlanProvisions
                    .map(awardType => result.data.find(pp => pp.awardType == awardType))
                    .filter(pp => pp);
            });
            return promise;
        }

        private initializePlanFMVDefinitions(): ng.IPromise<void> {
            const promise: ng.IHttpPromise<IFairMarketValueDefinition[]> = this.getPlanFMVDefinitions(this.planId);
            return promise.then((result) => {

                // Ensure there are PIU-related FMV configs in this list
                for (let defaultFmvConfig of this.getDefaultPiuFmvDefinitions()) {
                    const found = _.filter(result.data, fc =>
                        fc.fairMarketValueType.valueType === defaultFmvConfig.fairMarketValueType.valueType);

                    if (found.length === 0) {
                        result.data.push(defaultFmvConfig);
                    }
                }

                this.planFMVDefinitions = result.data;
            });
        }

        private initializePlanRoundingRules(): ng.IPromise<void> {
            const promise: ng.IHttpPromise<IRoundingRuleDefinition[]> = this.getPlanRoundingRules(this.planId);
            return promise.then((result) => {

                // Ensure a PIU Stock Distribution Rounding Rule exists
                const found = _.filter(result.data, rule => rule.roundingPurpose === 'PIU Stock Distribution');

                if (found.length === 0) {
                    result.data.push({
                        roundingPurpose: 'PIU Stock Distribution',
                        roundingRule: RoundingRule.Standard54,
                        roundingCategory: RoundingCategory.ShareCalculation,
                        roundingResidualTreatment: RoundingResidualTreatment.Ignore,
                        displayName: '',
                        isDisabled: false
                    });
                }
                this.planRoundingRules = result.data;
                result.data.forEach((rule) => {
                    rule.isDisabled = false;
                    if (rule.roundingPurpose === 'Dividend Equivalent Shares' && this.enableResidualCarryForward) {
                        rule.isDisabled = true;
                    }
                });

            });
        }

        private initializePlanTaxPaymentConfigs(): ng.IPromise<void> {
            const promise: ng.IHttpPromise<ITaxPaymentConfiguration[]> = this.getPlanTaxPaymentConfigs(this.planId);
            return promise.then((result) => {

                // Ensure there are PIU-related tax configs in this list
                for (let defaultTaxConfig of this.getDefaultPiuTaxConfigurations()) {
                    const found = _.filter(result.data, tc =>
                        tc.awardType === defaultTaxConfig.awardType &&
                        tc.taxEvent === defaultTaxConfig.taxEvent &&
                        tc.piuVestingType === defaultTaxConfig.piuVestingType);

                    if (found.length === 0) {
                        result.data.push(defaultTaxConfig);
                    }
                }

                this.planTaxPaymentConfigs = result.data;
            });
        }

        private initializePlanDEUConfigs() {
            const promise = this.getPlanDEUConfigs(this.planId);
            promise.then((result) => {
                this.planDEUConfigs = result.data;

                this.planDEUConfigs.forEach((item) => {
                    if (item.hasOwnProperty('dividendEquivalentType') && !angular.isUndefined(item['dividendEquivalentType']) && item['dividendEquivalentType'] === 'Cash Payout') {
                        item['dividendEquivalentType'] = 'Cash';
                    }
                });

                if (result.data && this.planDetail.linkedAwardTypes) {
                    this.planDetail.linkedAwardTypes.push('DEU');
                }
            });
            return promise;
        }

        private initializePlanTerminationConfigs = () => {
            return this.$q.all([
                this.getPlanTerminationConfigs(this.planId),
                this.initializeOptions(),
            ]).then(x => {
                for (let atc of (x[0].data || []) as IAwardTerminationConfiguration[]) {
                    const atcidx = this.planTerminationConfigs.findIndex(t => t.awardType === atc.awardType);
                    if (atcidx > -1) {
                        for (let tc of atc.terminationConfigurations) {
                            const tcidx = this.planTerminationConfigs[atcidx].terminationConfigurations.findIndex(t => t.terminationTypeId === tc.terminationTypeId);
                            if (tcidx > -1) this.planTerminationConfigs[atcidx].terminationConfigurations[tcidx] = tc;
                        }
                    }
                }
            });
        }

        private initializePlanExercisePaymentShareElections() {
            const promise = this.getPlanExercisePaymentShareElections(this.planId);
            promise.then((result) => {
                this.planExercisePaymentShareElections = result.data;
                // sanitization of bad oracle data
                this.planExercisePaymentShareElections.forEach((mainItem) => {
                    if (mainItem.awardType === 'CSAR') {
                        const index = mainItem.allowedShareElectionMethods.indexOf('Sell All');
                        if (index !== -1) {
                            mainItem.allowedShareElectionMethods.splice(index, 1);
                        }
                    }
                });

            });
            return promise;
        }

        private initializeCompanyRules() {
            const promise = this.getCompanyPlans();
            promise.then((result: any[]) => {
                const res = [];
                for (let rule of result) {
                    const grantDetail = ((!rule.grantDateSelectionType) ? '' : grantTypes[rule.grantDateSelectionType]) + ' ' + ((!rule.grantDate) ? '' : rule?.grantDate);
                    res.push({
                        ruleUID: rule.ruleUID,
                        ruleId: rule.ruleId,
                        applyToRE: rule.applyToFRRE,
                        applyToTaxFicaRE: rule.applyToTaxationRE,
                        ageRange: (!rule.ageRangeFrom) ? '' : rule.ageRangeFrom + ' to ' + rule.ageRangeTo + (rule.ageRangeType == 'Y' ? ' Years' : (rule.ageRangeType == 'M' ? ' Months' : ' Days')),
                        yearsOfService: (rule.yearsOfServiceFrom === undefined || rule.yearsOfServiceFrom === null) ? '' : rule.yearsOfServiceFrom + ' to ' + rule.yearsOfServiceTo + (rule.yearsOfServiceType == 'Y' ? ' Years' : (rule.yearsOfServiceType == 'M' ? ' Months' : ' Days')),
                        grantHoldPeriod: (rule.grantHoldingPeriodFrom === undefined || rule.grantHoldingPeriodFrom === null) ? '' : rule.grantHoldingPeriodFrom + ' to ' + rule.grantHoldingPeriodTo + (rule.grantHoldingPeriodType == 'Y' ? ' Years' : (rule.grantHoldingPeriodType == 'M' ? ' Months' : ' Days')),
                        applicableGrantTypes: (!rule.companyRuleGrantTypeMappings) ? '' : rule.companyRuleGrantTypeMappings.map(y => y.awardTypeName).sort().join(', '),
                        ageDerivation: (!rule.ageRangeDerivation) ? '' : rule.ageRangeDerivation + (rule.ageRangeTypeDerivation == 'Y' ? ' Years' : (rule.ageRangeTypeDerivation == 'M' ? ' Months' : ' Days')),
                        yearsOfServiceDerivation: (rule.yearsOfServiceDerivation === undefined || rule.yearsOfServiceDerivation === null) ? '' : rule.yearsOfServiceDerivation + (rule.yearsOfServiceTypeDerivation == 'Y' ? ' Years' : (rule.yearsOfServiceTypeDerivation == 'M' ? ' Months' : ' Days')),
                        grantHoldingPeriodDerivation: (rule.grantHoldingPeriodDerivation === undefined || rule.grantHoldingPeriodDerivation === null) ? '' : rule.grantHoldingPeriodDerivation + (rule.grantHoldingPeriodTypeDerivation == 'Y' ? ' Years' : (rule.grantHoldingPeriodTypeDerivation == 'M' ? ' Months' : ' Days')),
                        grantDetails: grantDetail
                    });
                }
                this.rules = res;
                this.allRuleDetails = result;
            });
            return promise;
        }

        public initializePlanRules() {
            const promise = this.getPlanRules(); 
            this.planRules = [];

            promise.then((result: any) => {
                const rules = result.rules || [];

                const rulePromises = rules.map((rule) => {
                    const grantDetail =
                        (grantTypes[rule.companyRuleDTO?.grantDateSelectionType] || '') + ' ' +
                        (rule.companyRuleDTO?.grantDate || '');

                    const attributes = rule.companyRuleDTO?.participantAttributes || [];

                    const attributePromises = attributes.map(async (each) => {
                        const dropdownValues = await this.getSelectedCategoryValues(each.participantAttributeId);
                        const allDropdownValuesFromAPI = dropdownValues.map(val => ({
                            equityHolderAttributeValue: val.equityHolderAttributeValue,
                            disabled: false
                        }));

                        const unavailableValues = each.participantAttributeValues.filter(selectedVal =>
                            !allDropdownValuesFromAPI.some(apiVal =>
                                apiVal.equityHolderAttributeValue === selectedVal));

                        const unavailableDropdownValues = unavailableValues.map(val => ({
                            equityHolderAttributeValue: val,
                            disabled: true
                        }));

                        each.participantAttributeDropdownValues = [...allDropdownValuesFromAPI, ...unavailableDropdownValues];

                        each.participantAttributeValues = each.participantAttributeValues.map(selectedVal => {
                            const available = allDropdownValuesFromAPI.find(val =>
                                val.equityHolderAttributeValue === selectedVal);
                            return {
                                equityHolderAttributeValue: selectedVal,
                                disabled: !available
                            };
                        });

                        return each;
                    });

                    return Promise.all(attributePromises).then(resolvedAttributes => {
                        return {
                            ruleUID: rule.ruleUId,
                            ruleId: rule.companyRuleDTO?.ruleId,
                            priority: rule.priority,
                            applyToRE: rule.companyRuleDTO?.applyToFRRE,
                            applyToTaxFicaRE: rule.companyRuleDTO?.applyToTaxationRE,
                            ageRange: (!rule.companyRuleDTO?.ageRangeFrom) ? '' : rule.companyRuleDTO?.ageRangeFrom + ' to ' + rule.companyRuleDTO?.ageRangeTo + (rule.companyRuleDTO?.ageRangeType == 'Y' ? ' Years' : (rule.companyRuleDTO?.ageRangeType == 'M' ? ' Months' : ' Days')),
                            yearsOfService: (rule.companyRuleDTO?.yearsOfServiceFrom === undefined || rule.companyRuleDTO?.yearsOfServiceFrom === null) ? '' : rule.companyRuleDTO?.yearsOfServiceFrom + ' to ' + rule.companyRuleDTO?.yearsOfServiceTo + (rule.companyRuleDTO?.yearsOfServiceType == 'Y' ? ' Years' : (rule.companyRuleDTO?.yearsOfServiceType == 'M' ? ' Months' : ' Days')),
                            grantHoldPeriod: (rule.companyRuleDTO?.grantHoldingPeriodFrom === undefined || rule.companyRuleDTO?.grantHoldingPeriodFrom === null) ? '' : rule.companyRuleDTO?.grantHoldingPeriodFrom + ' to ' + rule.companyRuleDTO?.grantHoldingPeriodTo + (rule.companyRuleDTO?.grantHoldingPeriodType == 'Y' ? ' Years' : (rule.companyRuleDTO?.grantHoldingPeriodType == 'M' ? ' Months' : ' Days')),
                            applicableGrantTypes: (!rule.companyRuleDTO?.companyRuleGrantTypeMappings) ? '' : rule.companyRuleDTO?.companyRuleGrantTypeMappings.map(y => y.awardTypeName).sort().join(', '),
                            ageDerivation: (!rule.companyRuleDTO?.ageRangeDerivation) ? '' : rule.companyRuleDTO?.ageRangeDerivation + (rule.companyRuleDTO?.ageRangeTypeDerivation == 'Y' ? ' Years' : (rule.companyRuleDTO?.ageRangeTypeDerivation == 'M' ? ' Months' : ' Days')),
                            yearsOfServiceDerivation: (rule.companyRuleDTO?.yearsOfServiceDerivation === undefined || rule.companyRuleDTO?.yearsOfServiceDerivation === null) ? '' : rule.companyRuleDTO?.yearsOfServiceDerivation + (rule.companyRuleDTO?.yearsOfServiceTypeDerivation == 'Y' ? ' Years' : (rule.companyRuleDTO?.yearsOfServiceTypeDerivation == 'M' ? ' Months' : ' Days')),
                            grantHoldingPeriodDerivation: (rule.companyRuleDTO?.grantHoldingPeriodDerivation === undefined || rule.companyRuleDTO?.grantHoldingPeriodDerivation === null) ? '' : rule.companyRuleDTO?.grantHoldingPeriodDerivation + (rule.companyRuleDTO?.grantHoldingPeriodTypeDerivation == 'Y' ? ' Years' : (rule.companyRuleDTO?.grantHoldingPeriodTypeDerivation == 'M' ? ' Months' : ' Days')),
                            participantAttributes: resolvedAttributes,
                            grantDetails: grantDetail
                        };
                    });
                });

                Promise.all(rulePromises).then(finalRules => {
                    this.planRules = finalRules;
                    this.planRulesCopy = JSON.parse(JSON.stringify(finalRules));
                    this.planRetirementEligibilitySetting = result.retirementEligibilitySetting;
                    if (!this.planRetirementEligibilitySetting || !("tranchesProRate" in this.planRetirementEligibilitySetting)) {
                        this.planRetirementEligibilitySetting = {
                            tranchesProRate: "OnlyOutstanding" as TranchesProRate
                        } as IPLanRetirementEligibilitySetting;
                    }
                    this.planRetirementEligibilitySettingCopy = JSON.parse(JSON.stringify(result.retirementEligibilitySetting));
                    this.mapRESettingToProrationSetting();
                });
            });

            return promise;
        }

        private readonly mapRESettingToProrationSetting = () => {
            this.prorationSettings.constantProrationOf = this.planRetirementEligibilitySettingCopy.constantRatioOf ?? null;
            this.prorationSettings.ratio = this.planRetirementEligibilitySettingCopy.prorationType ?? null;
            this.prorationSettings.tranchesToProrate = this.planRetirementEligibilitySetting.tranchesProRateType ?? null;
            this.prorationSettings.numerator.rounding = this.planRetirementEligibilitySetting.numeratorRounding ?? null;
            this.prorationSettings.numerator.startDate = this.planRetirementEligibilitySetting.numeratorStartDate ?? null;
            this.prorationSettings.numerator.startDateType = this.planRetirementEligibilitySetting.numeratorStartDateType ?? null;
            this.prorationSettings.numerator.endDateType = this.planRetirementEligibilitySetting.numeratorEndDate ?? null;
            this.prorationSettings.denominator.rounding = this.planRetirementEligibilitySetting.denominatorRounding ?? null;
            this.prorationSettings.denominator.startDate = this.planRetirementEligibilitySetting.denominatorStartDate ?? null;
            this.prorationSettings.denominator.startDateType = this.planRetirementEligibilitySetting.denominatorStartDateType ?? null;
            this.prorationSettings.denominator.endDate = this.planRetirementEligibilitySetting.denominatorEndDate ?? null;
            this.prorationSettings.denominator.endDateType = this.planRetirementEligibilitySetting.denominatorEndDateType ?? null;
            this.prorationSettings.monthsConstant = this.planRetirementEligibilitySetting.monthsConstant ?? null;
            this.prorationSettings.includeEndDateInProrationPeriod = this.planRetirementEligibilitySetting.includeEndDateInProrationPeriod ?? false;
        }

        private initializePlanExercisePackages() {
            const promise = this.getPlanExercisePackageList();
            promise.then((result: any[]) => {
                this.planExercisePackageList = result;
                this.planExercisePackageList.unshift('-- None --');
            });
            return promise;
        }

        private initializeVestingTemplateList() {
            const promise = this.getVestingTemplateList();
            promise.then((result: IVestingTemplateSlice[]) => {
                this.vestingTemplateList = result;
            });
            return promise;
        }

        // synchronizer that will wait for all async promises to resolve
        private _initializeData = () => {
            const promises = [];
            promises.push(this.initializePlanDetail());
            promises.push(this.initializePlanReserveShareParameters());
            promises.push(this.initializePlanGrantNamingRules());
            promises.push(this.initializePlanProvisions());
            if (!this.isProposed) {
                promises.push(this.initializePlanFMVDefinitions());
                promises.push(this.initializePlanRoundingRules());
                promises.push(this.initializePlanDEUConfigs());
            } else {
                promises.push(this.initializeVestingTemplateList());
            }
            promises.push(this.initializePlanTaxPaymentConfigs());
            promises.push(this.initializePlanTerminationConfigs());
            promises.push(this.initializePlanExercisePaymentShareElections());
            promises.push(this.initializeSecurityList());
            promises.push(this.initializePlanReserveShares());
            promises.push(this.initializePlanExercisePackages());
            if (this.enableRetirementEligibilityRule) {
                promises.push(this.initializeCompanyRules());
                promises.push(this.initializePlanRules());
            }

            // everything in here will run after all data loads have finished
            return this.$q.all(promises)
                .then(x => x)
                .finally(() => this.isInitialized.initialized = true);
        }

        private setAwardGroupings() {
            if (this.hasISO || this.hasNQSO || this.hasCSAR || this.hasSSAR) {
                this.hasStockOptions = true;
            } else {
                this.hasStockOptions = false;
            }

            if (this.hasPSS || this.hasPSU || this.hasCPSU || this.hasPNQ) {
                this.hasPerformanceAwards = true;
            } else {
                this.hasPerformanceAwards = false;
            }

            if (this.hasRSU || this.hasRSA || this.hasCRSU) {
                this.hasRestrictedAwards = true;
            } else {
                this.hasRestrictedAwards = false;
            }
        }

        private clearUIFlags() {
            this.hasISO = false;
            this.hasNQSO = false;
            this.hasSSAR = false;
            this.hasCSAR = false;
            this.hasRSU = false;
            this.hasRSA = false;
            this.hasCRSU = false;
            this.hasPSS = false;
            this.hasPSU = false;
            this.hasCPSU = false;
            this.hasPNQ = false;
        }

        private setUIFlag(awardType) {
            if (awardType === 'ISO') {
                this.hasISO = true;
            }

            if (awardType === 'NQSO') {
                this.hasNQSO = true;
            }

            if (awardType === 'SSAR') {
                this.hasSSAR = true;
            }

            if (awardType === 'CSAR') {
                this.hasCSAR = true;
            }

            if (awardType === 'RSU') {
                this.hasRSU = true;
            }

            if (awardType === 'RSA') {
                this.hasRSA = true;
            }

            if (awardType === 'CRSU') {
                this.hasCRSU = true;
            }

            if (awardType === 'PSS') {
                this.hasPSS = true;
            }

            if (awardType === 'PSU') {
                this.hasPSU = true;
            }

            if (awardType === 'CPSU') {
                this.hasCPSU = true;
            }

            if (awardType === 'PNQ') {
                this.hasPNQ = true;
            }
        }

        private generateTermConfig(awardType: string) {
            return {
                awardType: awardType,
                terminationConfigurations: this.terminationTypes.map(x => ({
                    terminationAction: 'Forfeit',
                    terminationExercisePeriod: 'Days',
                    terminationExercisePeriodUnits: 0,
                    terminationTypeId: +x.id,
                    terminationReason: x.value,
                })),
            } as IAwardTerminationConfiguration;
        }

        private generateGrantNamingRule(awardType: string) {
            const rule = {
                awardType: awardType,
                nextNumber: null,
                prefix: '',
                suffix: ''
            }
            return rule;
        }

        private getDefaultPiuTaxConfigurations(): ITaxPaymentConfiguration[] {
            return [
                // PIU Tax default configurations
                { awardType: 'PIU', taxEvent: TaxEventType.CPSUNormalVestingWithPayout, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.PerformanceBased },
                { awardType: 'PIU', taxEvent: TaxEventType.NormalVestingWithRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.PerformanceBased },
                { awardType: 'PIU', taxEvent: TaxEventType.CRSUNormalVestingWithPayout, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.TimeBased },
                { awardType: 'PIU', taxEvent: TaxEventType.NormalVestingWithRelease, openElectionDaysBeforeTaxEvent: 1, closeElectionDaysBeforeTaxEvent: 1, defaultTaxPaymentMethod: '', defaultTaxPaymentMethodDuringBlackout: '', participantTaxPaymentElectionPermitted: false, piuVestingType: PiuVestingType.TimeBased }
            ];
        }

        private getDefaultPiuFmvDefinitions(): IFairMarketValueDefinition[] {
            return [
                // PIU FMV default configurations
                { fairMarketValueType: { valueType: 'PIU Grant Date FMV', fairMarketValueCategory: FmvCategory.ProfitInterest }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                { fairMarketValueType: { valueType: 'PIU Tax Payment Shares', fairMarketValueCategory: FmvCategory.ProfitInterest }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                { fairMarketValueType: { valueType: 'PIU Taxable Compensation', fairMarketValueCategory: FmvCategory.ProfitInterest }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                { fairMarketValueType: { valueType: 'PIU Gross Cash Value', fairMarketValueCategory: FmvCategory.ProfitInterest }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior },
                { fairMarketValueType: { valueType: 'Performance PIU Gross Cash Value', fairMarketValueCategory: FmvCategory.ProfitInterest }, basis: FmvBasis.Average, priceDay: PriceDay.PriorDay, exchangeClosedRule: ExchangeCloseRule.FirstBusinessDayPrior }
            ];
        }

        public getSelectedCategoryValues(categoryid) {
            const getSelectedCategorValuesPromise = this.planGatewaySvc.getSelectedCategoryValues(categoryid);
            return getSelectedCategorValuesPromise;
        }

    }

    (() => {
        angular.module('settings.plans').service('planSvc', PlanService);
    })();
}
