namespace settings.plans {
    // TODO: The plan service needs to converted to TypeScript and expose an interface for other TS files to consume.
    //       Incomplete type
    export interface PlanService {
        /// Properties
        planId: number;
        planDetail: StockIncentivePlanDTO;
        securityList: SecurityDTO[];
        planRoundingRules: RoundingRuleDefinitionDTO[]
        validationContext: {
            persistTabErrors: boolean;
            profitInterestForm: boolean;
            isValid: () => boolean;
        },
        planTaxPaymentConfigs: TaxPaymentConfigurationDTO[];
        planTerminationConfigs: AwardTerminationConfigurationDTO[];
        planFMVDefinitions: FairMarketValueDefinitionDTO[];
        planReserveShares: ReserveSharesDTO[];
        planReserveShareParameters: ReserveSharesParameterDTO[];
        planGrantNamingRules: GrantNamingRuleDTO[];
        planProvisions: PlanProvisionDTO[];
        planDEUConfigs: [];
        planExercisePaymentShareElections: ExercisePaymentShareElectionConfigurationDTO[];
        isInitialized: { initialized: boolean; }

        // Functions
        loadDefaults: () => void;
        initializeData: (planId: number) => ng.IPromise<never> | boolean;
        formatShareNumber: () => string;
        getPlanList: () => ng.IPromise<any>;
        deletePlan: (planId: number) => ng.IPromise<any>;
        updatePlan: (plan) => ng.IPromise<any>;
        createPlan: (plan) => ng.IPromise<any>;
    }

    export interface StockIncentivePlanDTO {
        id: number;
        companyId: number;
        planName: string;
        planExpirationYears: number;
        currentReserveShares: number;
        security: SecurityDTO;
        effectiveDate: Date;
        pricingModel: string;
        useDividendsInPricing: boolean;
        preAdoptionExpenseAllocation: string;
        postAdoptionExpenseAllocationNonPerformanceAwards: string;
        postAdoptionExpenseAllocationPerformanceAwards: string;
        grantLifeModel: string;
        straightLineExpensingMethod: string;
        grantNumberLevel: string;
        grantNumberPrefixLevel: string;
        grantNumberSuffixLevel: string;
        planLevelGrantPrefix: string;
        planLevelNextGrantNumber: number;
        planlevelGrantSuffix: string;
        calculateVolatilityDynamically: boolean;
        volatilityLookbackYears?: number;
        companyPlanId: string;
        computeFairValueForPerformanceAwardsAsOf: string;
        amortizeExpenseAsOf: string;
        approvedByShareholders: boolean;
        grantDateMarketPriceType: string;
        defaultGrantActionSetup: string;
        participateInEarnings: boolean;
        whenToApplyDefaultRSTaxPaymentMethod: string;
        releaseTerm: ReleaseTermDTO;
        useSalePriceToCalcTaxableCompForSellAll: boolean;
        useSalePriceToCalcTaxableCompForSellToCover: boolean;
        terminationShouldAccelerateVesting: boolean;
        terminationAccelerationYears: number;
        sequenceNumber: number;
        taxElectionText: TaxElectionTextDTO;
        linkedAwardTypes: string[];
        exercisePackage: string;
        sharePrecision: number;
        cashExercisePermitted: boolean;
        vestingOccurs: boolean;
        vestingAccelerates: boolean;
        accelerationPercent?: number;

        reserveShares: ReserveSharesDTO[];
        reserveSharesParameters: ReserveSharesParameterDTO[];
        grantNamingRules: GrantNamingRuleDTO[];
        planProvisions: PlanProvisionDTO[];
        fairMarketValueDefinitions: FairMarketValueDefinitionDTO[];
        roundingRuleDefinitions: RoundingRuleDefinitionDTO[];
        taxPaymentConfigurations: TaxPaymentConfigurationDTO[];
        dividendEquivalentConfigurations: DividendEquivalentConfigurationDTO[];
        terminationConfigurations: AwardTerminationConfigurationDTO[];
        exercisePaymentShareElections: ExercisePaymentShareElectionConfigurationDTO[];
    }

    interface ReleaseTermDTO {
        // TODO
    }

    interface TaxElectionTextDTO {
        // TODO
    }

    interface ReserveSharesDTO {
        // TODO
    }

    interface ReserveSharesParameterDTO {
        // TODO
    }

    interface GrantNamingRuleDTO {
        // TODO
    }

    interface PlanProvisionDTO {
        // TODO
    }

    export enum TaxEventType {
        RSAPSSRSP83bElection = "RSA, PSS, RSP 83(b) Election",
        CPSUNormalVestingWithPayout = "Cash Payout Performance Based",
        CRSUNormalVestingWithPayout = "Cash Payout Time Based",
        NormalVestingWithRelease = "Normal Vesting w/ Release",
        VestingWithDeferral = "Vesting w/ Deferral",
        DeferredRelease = "Deferred Release",
        RSUDSURetirementEligibilityDate = "RSU/ DSU -  Retirement Eligibility Date",
        RSUDSUVestWithDeferralAfterRetirementEligibilityDate = "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date",
        RSUDSUVestWithReleaseAfterRetirementEligibilityDate = "RSU/ DSU - Vest w/Release after Retirement Eligibility Date"
    }

    export interface TaxPaymentConfigurationDTO {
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

    interface DividendEquivalentConfigurationDTO {
        // TODO
    }

    export interface TerminationConfigurationDTO {
        terminationType: string;
        terminationAction: string;
        terminationExercisePeriod: string;
        terminationExercisePeriodUnits: number;
    }

    export interface AwardTerminationConfigurationDTO {
        awardType: string;
        terminationConfigurations: TerminationConfigurationDTO[];
    }

    interface ExercisePaymentShareElectionConfigurationDTO {
        // TODO
    }

    interface StockExchangeDTO {
        exchangeId: string;
        marketOpenTime: Date;
        marketCloseTime: Date;
        MarketTimeZone: string
        XIExchangeId: string
        Name: string
    }

    export interface SecurityDTO {
        id: number;
        securityType: string;
        series: string;
        tickerSymbol: string;
        isin: string;
        stockExchange: StockExchangeDTO;
        securityName: string;
        nextCertificateNumber?: number;
        dateCreated?: Date;
        originalPrice?: number;
        certificatePrefix: string;
        currentAuthorizedShares: number;
        treasuryShares: number;
        totalOutstandingShares: number;
        votingRights: boolean;
        currentDividendRate: number;
        currentDividendAmount: number;
        clientSecurityId: string;
        includeInBrokerInterface: boolean;
        conversionPrice?: number;
        conversionSecurityId?: number;
        conversionShares?: number;
        additionalConversionCostPerShare?: number;
        parValue?: number;
        prinicipalSum?: number;
        interestRate?: number;
        termMonths?: number;
        generatedStockCertLink: boolean;
        defaultLongShareSecurity: boolean;
        generalBasis: string;
        sequenceNumber: number;
        displaySecurityName: string;
        marketPrices: MarketPriceDTO[];
        blackoutPeriods: BlackoutPeriodDTO[];
        volatilityRates: VolatilityRateDTO[];
        stockSplits: StockSplitDTO[];
        authorizedShares: AuthorizedSharesDTO[];
        closedDate?: Date;
        dividendsPaidConvertible: string;
        dividendsPaidNonConvertible: string;
        seniority: number;
        dividendCompounding: string;
        participation: string;
        dividendsAccrualFrequency: string;
        liquidationPrefMultiple: number;
        dividendYield: number;
        participationCapMultiple: number
        postMoneyValuation?: number;
        preMoneyValuation?: number;
    }

    interface MarketPriceDTO {
        // TODO
    }

    interface BlackoutPeriodDTO {
        // TODO
    }

    interface VolatilityRateDTO {
        // TODO
    }

    interface StockSplitDTO {
        // TODO
    }

    interface AuthorizedSharesDTO {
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

    export interface FairMarketValueTypeDTO {
        valueType: string;
        fairMarketValueCategory: FmvCategory;
    }

    export interface FairMarketValueDefinitionDTO {
        fairMarketValueType: FairMarketValueTypeDTO;
        basis: FmvBasis;
        priceDay: PriceDay;
        exchangeClosedRule: ExchangeCloseRule;
    }

    export interface RoundingRuleDefinitionDTO {
        roundingPurpose: string;
        roundingRule: RoundingRule;
        roundingCategory: RoundingCategory;
        roundingResidualTreatment: RoundingResidualTreatment;
        displayName: string;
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
}
