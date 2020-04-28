namespace settings.plans {
    // TODO: The plan service needs to converted to TypeScript and expose an interface for other TS files to consume.
    //       Incomplete type
    export interface IPlanService {
        /// Properties
        planId: number;
        planDetail: IStockIncentivePlanDTO;
        securityList: ISecurityDTO[];
        planRoundingRules: IRoundingRuleOption[]
        validationContext: {
            persistTabErrors: boolean;
            profitInterestForm: boolean;
        },
        planTaxPaymentConfigs: ITaxPaymentConfigurationDTO[];
        planTerminationConfigs: IAwardTerminationConfigurationDTO[];

        // Functions
        loadDefaults: () => void;
        initializeData: (planId: number) => ng.IPromise<never> | boolean;
    }

    export interface IStockIncentivePlanDTO {
        id: number;
        companyId: number;
        planName: string;
        planExpirationYears: number;
        currentReserveShares: number;
        security: ISecurityDTO;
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
        releaseTerm: IReleaseTermDTO;
        useSalePriceToCalcTaxableCompForSellAll: boolean;
        useSalePriceToCalcTaxableCompForSellToCover: boolean;
        terminationShouldAccelerateVesting: boolean;
        terminationAccelerationYears: number;
        sequenceNumber: number;
        taxElectionText: ITaxElectionTextDTO;
        linkedAwardTypes: string[];
        exercisePackage: string;
        sharePrecision: number;
        reserveShares: IReserveSharesDTO[];
        reserveSharesParameters: IReserveSharesParameterDTO[];
        grantNamingRules: IGrantNamingRuleDTO[];
        planProvisions: IPlanProvisionDTO[];
        fairMarketValueDefinitions: IFairMarketValueDefinitionDTO[];
        roundingRuleDefinitions: IRoundingRuleDefinitionDTO[];
        taxPaymentConfigurations: ITaxPaymentConfigurationDTO[];
        dividendEquivalentConfigurations: IDividendEquivalentConfigurationDTO[];
        terminationConfigurations: IAwardTerminationConfigurationDTO[];
        exercisePaymentShareElections: IExercisePaymentShareElectionConfigurationDTO[];
    }

    interface IReleaseTermDTO {
        // TODO
    }

    interface ITaxElectionTextDTO {
        // TODO
    }

    interface IReserveSharesDTO {
        // TODO
    }

    interface IReserveSharesParameterDTO {
        // TODO
    }

    interface IGrantNamingRuleDTO {
        // TODO
    }

    interface IPlanProvisionDTO {
        // TODO
    }

    interface IFairMarketValueDefinitionDTO {
        // TODO
    }

    interface IRoundingRuleDefinitionDTO {
        // TODO
    }

    export interface ITaxPaymentConfigurationDTO {
        //planSecurityHasBlackout: boolean;
        awardType: string;
        taxEvent: string;
        defaultTaxPaymentMethod: string;
        defaultTaxPaymentMethodDuringBlackout: string;
        //taxPaymentElectionChoices: string[];
        participantTaxPaymentElectionPermitted: boolean;
        openElectionDaysBeforeTaxEvent: number;
        closeElectionDaysBeforeTaxEvent: number;
    }

    interface IDividendEquivalentConfigurationDTO {
        // TODO
    }

    export interface ITerminationConfigurationDTO {
        terminationType: string;
        terminationAction: string;
        terminationExercisePeriod: string;
        terminationExercisePeriodUnits: number;
    }

    export interface IAwardTerminationConfigurationDTO {
        awardType: string;
        terminationConfigurations: ITerminationConfigurationDTO[];
    }

    interface IExercisePaymentShareElectionConfigurationDTO {
        // TODO
    }

    interface IStockExchangeDTO {
        exchangeId: string;
        marketOpenTime: Date;
        marketCloseTime: Date;
        MarketTimeZone: string
        XIExchangeId: string
        Name: string
    }

    export interface ISecurityDTO {
        id: number;
        securityType: string;
        series: string;
        tickerSymbol: string;
        isin: string;
        stockExchange: IStockExchangeDTO;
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
        generalBasis: string;
        sequenceNumber: number;
        displaySecurityName: string;
        marketPrices: IMarketPriceDTO[];
        blackoutPeriods: IBlackoutPeriodDTO[];
        volatilityRates: IVolatilityRateDTO[];
        stockSplits: IStockSplitDTO[];
        authorizedShares: IAuthorizedSharesDTO[];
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

    interface IMarketPriceDTO {
        // TODO
    }

    interface IBlackoutPeriodDTO {
        // TODO
    }

    interface IVolatilityRateDTO {
        // TODO
    }

    interface IStockSplitDTO {
        // TODO
    }

    interface IAuthorizedSharesDTO {
        // TODO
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

    export interface IRoundingRuleOption {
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
        BlackScholes = "Black Scholes Model",
        IntrinsicValue = "Intrinsic Value Method"
    }

    export enum PiuDistributionAccountingMethod {
        Variable = "Variable",
        Fixed = "Fixed"
    }
}