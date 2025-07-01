namespace admin.grants {

    export interface IGrantPromise {
        grant: Promise<any>;
        taxableEvents: Promise<any>;
        securityTransactions: Promise<any>;
        dividendEquivalents: Promise<any>;
        exercises: Promise<any>;
        isodds: Promise<any>;
        piuRepurchaseEvents: ng.IHttpPromise<IPiuRepurchaseEventDTO[]>;
        dividendEquivalentsCashAccrued: ng.IHttpPromise<IDividendEquivalentCashAccruedDTO[]>;
        transfers: Promise<any>;
        taxGroups: Promise<any>;
    }

    export interface IVestingSchedule {
        id: number;
        awardId: number;
        shares: number;
        vestingStart: Date;
        isOriginal: boolean;
        isGAAPModified: boolean;
        isISONonComplicance: boolean;
        isAwardLocked: boolean,
        isPerformanceStockOptionsLocked: boolean;
        lockAll: boolean;
        grantType: string;
        vestingSegments: IVestingSegment[];
    }

    export interface IVestingSegment {
        segmentNumber: number;
        shares: Date;
        vestDate: Date;
        vestFrequency: string;
        datePerformanceFactorApplied: boolean;
        processed: boolean;
        noDeleteRequired: boolean;
        cancelledShares: number;
        totalDividends: number;
        retirementEligibleShares: number;
    }

    export interface IVestingTemplateDTO {
        description: string;
        id: number;
        isDefault: boolean;
        numberOfSegments: number;
        scheduleName: string;
        vestingTemplateSegments: IVestingTemplateSegmentDTO[];
    }

    export interface IVestingTemplateSegmentDTO {
        periodicUnitType: string;
        periodicUnits: number;
        segmentNumber: number;
        vestFrequency: string;
        vestingPercent: number;
    }

    export interface IDividendEquivalentConfiguration {
        awardType: string;
        dividendEquivalentType: string;
        dividendEquivalentVestingMethod: string;
    }

    export interface IGrantConstants {
        stockDeuType: string,
        cashDeuType: string,
        baseGrantType: {
            option: string,
            award: string,
            perfAward: string,
            perfOption: string
        },
        cancellationReason: {
            cancellation: string,
            expiration: string,
            performance: string,
            termination: string
        },
        expenseTreatments: { value: string, displayName: string }[],
            
        awardOrSecurityType: {
            iso: string,
            nqso: string,
            ssar: string,
            csar: string,
            rsa: string,
            rsp: string,
            rsu: string,
            crsu: string,
            pssb: string,
            psub: string,
            cpsub: string,
            pssm: string,
            psum: string,
            cpsum: string,
            pnq: string,
            piu: string
        }
    }

    export const enum GrantStatus {
        Pending = "Pending",
        Active = "Active",
        Cancelled = "Cancelled",
        Repriced = "Repriced",
        Replaced = "Replaced",
        Terminated = "Terminated",
        Forfeited = "Forfeited",
        Exercised = "Exercised",
        Inactive = "Inactive"
    }

    export const enum AwardType {
        ALL = "ALL",
        ISO = "ISO",
        NQSO = "NQSO",
        CSAR = "CSAR",
        SSAR = "SSAR",
        PNQ = "PNQ",
        CPSU = "CPSU",
        CRSU = "CRSU",
        PSS = "PSS",
        PSU = "PSU",
        RSA = "RSA",
        RSP = "RSP",
        RSU = "RSU",
        UKA = "UKA",
        UKU = "UKU",
        PSA = "PSA",
        DSU = "DSU",
        CPSUM = "CPSUM",
        CPSUB = "CPSUB",
        PSSB = "PSSB",
        PSSM = "PSSM",
        PSUM = "PSUM",
        PSUB = "PSUB",
        PIU = "PIU",
        SEC = "SEC",
        SAR = "SAR",
        RS = "RS",
        ISONQSO = "ISONQSO",
        OPTIONSARONLY = "OPTIONSARONLY"
    }

    export interface IPiuRepurchaseEventDTO {
        id: number;
        equityHolderId: number;
        awardId: number;
        repurchaseDate: Date,
        transactionType: string;
        processedEventDate: Date;
        scheduledDate: Date;
        sharesRepurchased: number;
        eventShares: number;
        repurchasePrice: number;
        repurchaseDateFmv: number;
        fmVonEventDate: number;
        RepurchaseCost: number;
        equityHolder: admin.participants.IEquityHolder;
        restrictedAward: IRestrictedAwardDto;
    }

    export interface IDividendEquivalentCashAccruedDTO {
        id: number;
        recordDate: Date,
        paymentDate: Date,
        vestDate: Date,
        targetCash: number;
        actualPerformanceFactor: number;
        cancelledCash: number;
        incrementalCash: number;
        earnedCash: number;
    }

    //TODO rename to IAward? 
    export interface IGrant {
        accountingCreateDate: string | Date,
        awardComment: string;
        awardExpirationDate: string | Date,
        awardLabels: Array<any>;
        awardNumber: string,
        awardProcessingDefaults: Array<any>;
        awardStatus: string;
        awardSuspensionType: string;
        awardType: admin.grants.AwardType,
        cancellations: any;
        cancelledShares: number,
        connectorKeyValues: Array<any>;
        stockExchangeCurrency: string;
        deferCertificateUntilPurchase: boolean;
        dividendEquivalents: Array<any>;
        dividendEquivalentsCashAccrued: any;
        dividendEquivalentType: any;
        dividenEquivalentIsStockDeuAvailable: boolean;
        employeeAwardAccountingMethod: string;
        enablePiu: any;
        equityHolder: IGrantEquityHolder;
        exercisableSharesVested: number,
        exerciseExpirationDate: string | Date,
        exerciseRequiresApproval: boolean;
        exercises: any;
        expirationDate: string | Date;
        transfers: any;
        expenseOverrides: Array<any>;
        expenseStartType: string;
        forfeitureMethod: string;
        fairValueOverrides: Array<any>;
        filingDate83b: string | Date,
        fmVatGrant: number,
        forfeitureRateOverrides: Array<any>;
        grantActionDate: string | Date,
        grantActionSetup: string;
        grantActionStatus: string;
        grantActionStatusChangedBy: any;
        grantActionStatusChangedByDate: string | Date,
        grantActionStatusChangedByName: any;
        grantCodes: Array<any>;
        grantDate: string | Date,
        grantIdModified: number,
        grantPackageCode: any;
        grantPrice: number,
        transferIn: number,
        transferOut: number,
        grantPriceInput: CurrencyInput,
        grantStatus: string,
        id: number,
        incrementalShares: number,
        isoDisqualifyingDispositions: any;
        linkedCancelledGrant: string;
        linkedGAAPModifiedCancelledOptions: Array<any>;
        linkedRegrant: string;
        marketPrice: number,
        marketPriceAtAward: number,
        maximumPerformanceFactor: number,
        minimumPerformanceFactor: number,
        mobilityEnabled: boolean;
        mobilitySetting: MobilitySetting;
        mobilityTaxItems: MobilityTaxItem[];
        opted83bElection: boolean;
        optionExpirationDate: string | Date,
        originalSharesAwarded: number,
        originalSharesGranted: number,
        originaVestingTemplateId: number | "",
        originialPerformanceScheduleId: number | "",
        performanceAwardType: any;
        performanceCycleSegments: Array<any>;
        performanceCycleSegmentsHybridCopy: Array<any>;
        performanceMetricSegments: Array<any>;
        performanceSchedule: any;
        performanceScheduleId: number | "",
        performanceTreatmentType: string;
        piuDistributionMethod: any;
        piuPerformanceTrueUpProcessedDate: string | Date,
        piuRepurchaseEvents: any;
        piuReq100PctVesting: boolean,
        piuVestingType: string,
        planId: number | "",
        planName: string,
        planProvisionOverride: any;
        purchasePrice: number,
        releaseAtTermination: boolean;
        releaseDateAfterDeferral: string | Date,
        repurchases: Array<any>;
        retirementEligibilityDate: string | Date,
        securityTransactions: any;
        servicePeriodOverrides: Array<any>;
        shareBalance: number,
        sharesCancelled: number,
        sharesCancelledDueToPerformance: number,
        sharesGranted: number,
        sharesScheduledToVest: number,
        sharesWithheldForTaxes: number,
        specialInstructions: string;
        supportsEarlyExercise: boolean;
        suspenseEffectiveDate: string | Date,
        suspenseReleaseDate: string | Date,
        systemEntryDate: string | Date,
        targetSharesGranted: number,
        taxableEvents: Array<any>;
        taxationREDate: string | Date,
        terminationDetails?: ITerminationDetail[];
        treatmentOfUnvestedSharesOnTerm: any;
        useCustomExpensingDate: boolean;
        doNotExpense: boolean;
        validationMessage: string;
        vestingScheduleId: number,
        vestingSchedules: Array<any>;
        vestingStartDate: string | Date,
        vestingTemplateId: number | "",
        isHybridModel: boolean;
        isPerformanceHybridEnabled: boolean;
        taxationRetirementEligible: boolean;
        ruleUid: number;
        taxationRuleUid: number;
        retirementEligibilityRuleName: string;
        taxationRetirementEligibilityRuleName: string;
        HasRules: boolean;
        transferData?: GrantTransferDetail;
        taxGroup?: string;
        cancellationExpenseTreatment?: CancellationExpenseTreatment;
        customExpensingDateFlag: string;
        customExpensingDates: Array<any>;
        expenseAllocation: string;
        straightLineExpensingMethod: string;
    }

    export interface ITerminationDetail {
        terminationDate?: string | Date;
        terminationAction?: ComplexTerminationAction;
        terminationReason?: LookupValue;
        flipTerminationType?: LookupValue;
        gracePeriod?: number | null;
        gracePeriodUnit?: string | null;
        expiration?: number | null;
        expirationUnit?: string | null;
    }

    export interface LookupValue {
        id: number;
        value: string;
        description?: string;
        parentLookupValue?: LookupValue;
    }
    
    type ComplexTerminationAction = 'A' | 'F' | 'C' | 'V' | '7';

    export interface GrantOverrideExtention {
        _expirationDateOverride: Date | string;
        _sharesToCancel: number;
        _terminationAction: string;
    }

    export interface GrantAttribute {
        attributeId: number;
        name: string;
        description: string;
        value: string;
        dataTypeId: settings.utilities.GrantAttributeDataTypeEnum;
        listValue: boolean;
        listOfValues?: Array<GrantAttributeListValue>;
        isDirty: boolean;
    }

    export interface GrantAttributeListValue {
        id: number;
        value: string;
    }
    export interface GrantTransferDetail {
        parentOptionId: number;
        parentAwardId: number;
        sharesTransferred: number;
        transferDate: Date;
        transferReason: string;
    }

    export interface CurrencyInput {
        value: number;
        currency: string;
        exchangeRate: number;
    }

    interface IGrantEquityHolder {
        id: number;
        displayName: string,
        equityHolderCode: string,
        equityHolderCompanyInfo?: any,
    }

    export interface IRestrictedAwardDto extends IGrant {
        // TODO: fill this in as needed
        grantPrice: number;
    }

    export interface IGrantRetirementEligibility {
        grantIds: number[];
        planId: number;
        isAward: boolean;
        isTaxRe: boolean;
    }

    export const enum GrantActionSetup {
        None = "None",
        Acknowledgement = "Acknowledgement",
        AcceptanceRequested = "AcceptanceRequested",
        AcceptanceRequired = "AcceptanceRequired"
    }

    export interface TransferorDetails {
        participantId: string;
        firstName: string,
        middleName: string,
        lastName: string,
    }

    export interface TransfereeDetails {
        participantId: string;
        participantName: string,
        sharesToTransfer: number,
        dividendsToTransfer: number
    }

    export interface TransferorGrantsDetail {
        grantNumber: string,
        grantType: string,
        grantDate: string,
        shareBalance: number,
        vestingScheduleId: number,
        sharesGranted: number,
        vestingSchedules: Array<any>,
        sharesToTransfer: number,
        dividendsToTransfer: number,
        transferees: Array<TransfereeDetails>,
        isAccordianOpen: boolean
    }

    // Status of Validity of TransferDetails
    export const enum TransferDetailStatus {
        ValidTransfer = "ValidTransfer",
        InvalidSegment = "InvalidSegment",
        InvalidDividendSegment = "InvalidDividendSegment",
        InvalidOutstanding = "InvalidOutstanding",
        ValidFullGrantTransfer = "ValidFullGrantTransfer",
        NegativeShareTransfer = "NegativeShareTransfer",
        NegativeDividendTransfer = "NegativeDividendTransfer",
        NoSharesTransfer = "NoSharesTransfer"
    }

    export interface TransferDetails {
        transferDate: Date,
        transferReason: string,
        fullGrantTransfer: boolean,
        transferorDetails: TransferorDetails
    }

    export const enum TransferType {
        FullGrantTransfer = "Full Grant Transfer",
        PartialGrantTransfer = "Partial Grant Transfer"
    }

    export const enum CancellationExpenseTreatment {
        Accelerate = 0,
        Reverse = 1,
        ContinuetoExpense = 2
    }

    export interface PerformanceCycle {
        id: number,
        cycleScheduleName: string,
        vestDate: Date
    }

    export interface PerformanceMetric {
        id: number,
        metricNumber: number,
        metricName: string,
        performanceScheduleId: number,
        metric: string
    }
}