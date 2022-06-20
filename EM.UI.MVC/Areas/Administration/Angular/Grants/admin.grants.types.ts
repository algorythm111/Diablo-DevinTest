namespace admin.grants {

    export interface IGrantService {
        // TODO: finish typing admin.grants.grantService
        grant: {
            piuRepurchaseEvents?: IPiuRepurchaseEventDTO[];
            dividendEquivalentsCashAccrued?: IDividendEquivalentCashAccruedDTO[]

            // Catch-all property. Remove once this interface is fully implemented
            [prop: string]: any;
        };
        formatShareNumber: () => string;
        deletePiuRepurchase: (eventId: number) => ng.IPromise<any>;
        isInitialized: {
            /**
             * @deprecated THIS PROPERTY IS SPELLED INCORRECTLY! Use 'initialized' instead
             */
            intialized: boolean; // TODO: this is spelled incorrectly, but it's EVERYWHERE. FIX IT then do regression testing...
            initialized: boolean; // This is the CORRECT property. Some consumers use this one.
        };

        // Catch-all property. Remove once this interface is fully implemented
        [prop: string]: any;
    }

    export interface IGrantPromise {
        grant: Promise<any>;
        taxableEvents: Promise<any>;
        securityTransactions: Promise<any>;
        dividendEquivalents: Promise<any>;
        exercises: Promise<any>;
        isodds: Promise<any>;
        piuRepurchaseEvents: ng.IHttpPromise<IPiuRepurchaseEventDTO[]>;
        dividendEquivalentsCashAccrued: ng.IHttpPromise<IDividendEquivalentCashAccruedDTO[]>;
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
        vestFreqency: string;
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
        expenseTreatments: string[],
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

    export interface IGrant {
        id: number,
        awardNumber: string,
        awardType: admin.grants.AwardType,
        grantDate: string | Date,
        grantStatus: string,
        planName: string,
        equityHolder: IGrantEquityHolder;
    }

    interface IGrantEquityHolder {
        displayName: string,
        equityHolderCode: string,
    }

    export interface IRestrictedAwardDto extends IGrant {
        // TODO: fill this in as needed
        grantPrice: number;
    }

    export const enum GrantActionSetup {
        None = "None",
        Acknowledgement = "Acknowledgement",
        AcceptanceRequested = "AcceptanceRequested",
        AcceptanceRequired = "AcceptanceRequired"
    }
}