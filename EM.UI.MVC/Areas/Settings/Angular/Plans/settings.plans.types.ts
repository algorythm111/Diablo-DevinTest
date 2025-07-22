namespace settings.plans {

    export interface IStockIncentivePlan {
        accelerationPercent?: number;
        amortizeExpenseAsOf: string;
        approvedByShareholders: boolean;
        assumedGrantPrice?: number;
        assumedVestingTemplate?: IVestingTemplateSlice;
        calculateVolatilityDynamically: boolean;
        cashExercisePermitted: boolean;
        companyId: number;
        companyPlanId: string;
        computeFairValueForPerformanceAwardsAsOf: string;
        currentReserveShares: number;
        defaultGrantActionSetup: string;
        dividendEquivalentConfigurations: IDividendEquivalentConfiguration[];
        effectiveDate: Date;
        exercisePackage: string;
        exercisePaymentShareElections: IExercisePaymentShareElectionConfiguration[];
        fairMarketValueDefinitions: IFairMarketValueDefinition[];
        grantDateMarketPriceType: string;
        grantLifeModel: string;
        grantNamingRules: IGrantNamingRule[];
        grantNumberLevel: string;
        grantNumberPrefixLevel: string;
        grantNumberSuffixLevel: string;
        id: number;
        isProposed: boolean;
        linkedAwardTypes: string[];
        participateInEarnings: boolean;
        piuCashDistAccountingMethod: PiuDistributionAccountingMethod;
        piuCashDistAccountingType: PiuDistributionAccountingType;
        piuDistributionMethod: PiuDistributionMethod;
        piuReq100PctVesting: boolean;
        piuStockDistAccountingMethod: PiuDistributionAccountingMethod;
        piuStockDistAccountingType: PiuDistributionAccountingType;
        piuVestingType: PiuVestingType;
        piuWithholdDistributionAtPayout: boolean;
        planExpirationYears: number;
        planLevelGrantPrefix: string;
        planlevelGrantSuffix: string;
        planLevelGrantSuffix: string;
        planLevelNextGrantNumber: number;
        planName: string;
        planProvisions: IPlanProvision[];
        postAdoptionExpenseAllocationNonPerformanceAwards: string;
        postAdoptionExpenseAllocationPerformanceAwards: string;
        preAdoptionExpenseAllocation: string;
        pricingModel: string;
        releaseTerm: IReleaseTerm;
        reserveShares: IReserveShares[];
        reserveSharesParameters: IReserveSharesParameter[];
        roundingRuleDefinitions: IRoundingRuleDefinition[];
        security: settings.securities.ISecurity;
        sequenceNumber: number;
        sharePrecision: number;
        straightLineExpensingMethod: string;
        taxElectionText: ITaxElectionText;
        taxPaymentConfigurations: ITaxPaymentConfiguration[];
        terminationAccelerationYears: number;
        terminationConfigurations: IAwardTerminationConfiguration[];
        terminationShouldAccelerateVesting: boolean;
        useDividendsInPricing: boolean;
        useSalePriceToCalcTaxableCompForSellAll: boolean;
        useSalePriceToCalcTaxableCompForSellToCover: boolean;
        vestingAccelerates: boolean;
        vestingOccurs: boolean;
        volatilityLookbackYears?: number;
        whenToApplyDefaultRSTaxPaymentMethod: string;
        enablePiu: boolean;
        enableMergingAndAcquisation: boolean;
        planCurrency: string;
        planRules: IPlanRule[];
        enableResidualCarryForward: boolean;
        enhancedAccountingFeatureEnabled: boolean;
        cancellationExpenseTreatment?: CancellationExpenseTreatment;
    }

    export interface IVestingTemplateSlice {
        id: number;
        scheduleName: string;
    }

    export interface IReleaseTerm {
        // TODO
        releaseYears: number;
        releaseTermType: any;
        releaseDate: Date;
    }

    export interface ITaxElectionText {
        // TODO
        submitTaxElectionText: string;
        changeTaxElectionText: string;
        initialTaxElectionText: string;
    }

    interface IReserveShares {
        // TODO
    }

    interface IReserveSharesParameter {
        // TODO
    }

    interface IGrantNamingRule {
        // TODO
    }

    interface IPlanProvision {
        // TODO
    }

    export type PaymentMethodTypes =
        "Cash/Check" |
        "From Account" |
        "Payroll Withholding" |
        "Loan" |
        "Sell to Cover" |
        "Withhold to Cover" |
        "Sell All";

    export type PaymentMethodTypeOptions = "" | PaymentMethodTypes;

    export enum TaxEventType {
        RSAPSSRSP83bElection = "RSA, PSS, RSP 83(b) Election",
        CPSUNormalVestingWithPayout = "Cash Payout Performance Based",
        CRSUNormalVestingWithPayout = "Cash Payout Time Based",
        NormalVestingWithRelease = "Normal Vesting w/ Release",
        VestingWithDeferral = "Vesting w/ Deferral",
        DeferredRelease = "Deferred Release",
        RSUDSURetirementEligibilityDate = "RSU/ DSU -  Retirement Eligibility Date",
        RSUDSUVestWithDeferralAfterRetirementEligibilityDate = "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date",
        RSUDSUVestWithReleaseAfterRetirementEligibilityDate = "RSU/ DSU - Vest w/Release after Retirement Eligibility Date",
        RSARetirementEligibilityDate = "RSA - Retirement Eligibility Date",
        RSAVestWithReleaseAfterRetirementEligibilityDate = "RSA - Vest w/Release after Retirement Eligibility Date",
        RSAVestWithDeferralAfterRetirementEligibilityDate = "RSA - Vest w/Deferral after Retirement Eligibility Date"
    }

    export interface ITaxPaymentConfiguration {
        //planSecurityHasBlackout: boolean;
        awardType: string;
        taxEvent: TaxEventType;
        defaultTaxPaymentMethod: string;
        defaultTaxPaymentMethodDuringBlackout: string;
        //taxPaymentElectionChoices: string[];
        participantTaxPaymentElectionPermitted: boolean;
        openElectionDaysBeforeTaxEvent: number;
        closeElectionDaysBeforeTaxEvent: number;
        piuVestingType: PiuVestingType;
    }

    interface IDividendEquivalentConfiguration {
        // TODO
    }

    export interface ITerminationConfiguration {
        terminationTypeId: number;
        terminationReason: string;
        terminationAction: string;
        terminationExercisePeriod: string;
        terminationExercisePeriodUnits: number;
    }

    export interface IAwardTerminationConfiguration {
        awardType: string;
        terminationConfigurations: ITerminationConfiguration[];
    }

    interface IExercisePaymentShareElectionConfiguration {
        // TODO
    }

    interface IStockExchange {
        exchangeId: string;
        marketOpenTime: Date;
        marketCloseTime: Date;
        MarketTimeZone: string
        XIExchangeId: string
        Name: string
    }

    interface IMarketPrice {
        // TODO
    }

    interface IBlackoutPeriod {
        // TODO
    }

    interface IVolatilityRate {
        // TODO
    }

    interface IStockSplit {
        // TODO
    }

    interface IAuthorizedShares {
        // TODO
    }

    export interface IPlan {
        id: number,
        planName: string,
        sequenceNumber: string,
        effectiveDate: string | Date,
        security: ISecurity
    }

    export interface ISecurity {
        securityName: string
    }

    export enum RoundingRule {
        Down = "Down",
        Standard54 = "Standard 5/4",
        Up = "Up"
    }

    export enum RoundingCategory {
        ShareCalculation = "Share Calculation",
        SharePayment = "Share Payment"
    }

    export enum RoundingResidualTreatment {
        Ignore = "Ignore",
        Collect = "Collect",
        PayOut = "Pay Out"
    }

    export enum FmvCategory {
        Options = "Options",
        Special = "Special",
        ESPP = "ESPP",
        Proxy = "Proxy",
        RestrictedStock = "Restricted Stock",
        ProfitInterest = "Profit Interest"
    }

    export enum FmvBasis {
        Average = "Average",
        Close = "Close",
        Special = "Special"
    }

    export enum PriceDay {
        PriorDay = "Prior Day",
        TransactionDay = "Transaction Day"
    }

    export enum ExchangeCloseRule {
        FirstBusinessDayPrior = "First Business Day Prior",
        NextBusinessDayAfter = "Next Business Day After"
    }

    export interface IFairMarketValueType {
        valueType: string;
        fairMarketValueCategory: FmvCategory;
    }

    export interface IFairMarketValueDefinition {
        fairMarketValueType: IFairMarketValueType;
        basis: FmvBasis;
        priceDay: PriceDay;
        exchangeClosedRule: ExchangeCloseRule;
    }

    export interface IRoundingRuleDefinition {
        roundingPurpose: string;
        roundingRule: RoundingRule;
        roundingCategory: RoundingCategory;
        roundingResidualTreatment: RoundingResidualTreatment;
        displayName: string;
        isDisabled: boolean;
    }

    export interface IPlanRuleMetaData {
        isAccordianOpen?: boolean;
    }

    export interface IRule {
        ruleUID: number,
        ruleId: string,
        ageRange?: string,
        yearsOfService?: string,
        grantHoldPeriod?: string,
        applicableGrantTypes?: string,
        applyToRE?: boolean,
        applyToTaxFicaRE?: boolean,
        ageDerivation?: string,
        yearsOfServiceDerivation?: string,
        grantHoldingPeriodDerivation?: string,
        participantAttributes?: IParticipantAttributes[]
    }

    export interface IParticipantAttributes {
        participantAttributeName: string,
        participantAttributeValues: string[],
        participantAttributeDropdownValues?: IParticipantAttributeValueDetails[],
        participantAttributeId: number,
    }
    export interface IParticipantAttributeValueDetails {
        disabled: boolean;
        equityHolderAttributeValue: string;
    }

    export interface IRemovedRule {
        ruleUID: number;
        stockOptionPlanId: number;
    }

    export interface INewRule {
        ruleUID: number;
        priority: number;
        stockOptionPlanId: number;
    }

    export interface IUpdatedRule {
        ruleUID: number;
        priority: number;
        stockOptionPlanId: number;
    }

    export interface IPlanRule extends IRule, IPlanRuleMetaData {
        priority: number;
    }

    export interface ICancellationExpenseTreatment {
        id: number,
        name: string
    }

    /*Interface for Plan Retirement Eligibility Setting*/
    export interface IPLanRetirementEligibilitySetting {
        planId: number;
        tranchesProRate: TranchesProRate;
        tranchesProRateType: TranchesToProrateType;
        prorationType: ProrationRatio;
        constantRatioOf: number;
        numeratorRounding: FractionRoundingType;
        numeratorStartDate: DateBeginWithType;
        numeratorStartDateType: ProrationFractionDateType;
        numeratorEndDate: ProrationFractionDateType;
        denominatorRounding: FractionRoundingType;
        denominatorStartDate: DateBeginWithType;
        denominatorStartDateType: ProrationFractionDateType;
        denominatorEndDate: DateEndWithType;
        denominatorEndDateType: ProrationFractionDateType;
        monthsConstant: number;
        includeEndDateInProrationPeriod: boolean;
    }
    export interface ISharePoolPourOverPlan {
        id: number;
        planName: string;
    }
    export interface ISharePoolPourOverActivityType {
        id: number;
        activityName: string;
    }
    export interface ISharePoolPlanPourOver {
        id: number;
        activityType: string;
        sourcePlanName: string;
        targetPlanName: string
    }

    export enum PiuDistributionMethod {
        Unspecified = "",
        Cash = "Cash",
        Stock = "Stock"
    }

    export enum PiuVestingType {
        Unused = "Unused",
        TimeBased = "Time Based",
        PerformanceBased = "Performance Based"
    }

    export enum TerminationAction {
        Forfeit = "Forfeit",
        Accelerate = "Accelerate",
        ContinueVest = "Continue Vest"
    }

    export enum TaxPayoutMethod {
        Unspecified = "",
        CashCheck = "Cash/Check",
        WithholdToCover = "Withhold to Cover"
    }

    export enum PiuDistributionAccountingType {
        BlackScholesModel = "Black Scholes Model",
        IntrinsicValueMethod = "Intrinsic Value Method"
    }

    export enum PiuDistributionAccountingMethod {
        Variable = "Variable",
        Fixed = "Fixed"
    }
    export enum CancellationExpenseTreatment {
        Accelerate = 0,
        Reverse = 1,
        "Continue to Expense" = 2
    }

    export enum SharesDistribution {
        "Last In First Out (LIFO)" = 1,
        "First In First Out (FIFO)" = 2,
        "Prorated" = 3
    }

    /** Enum for RE Eligible Shares */
    export enum TranchesProRate {
        OnlyOutstanding = "Only Outstanding (Vested Unreleased + Unvested)",
        OnlyNextVestingDate = "Only Next Vesting Date",
        Prorated = "Prorated"
    }
}
