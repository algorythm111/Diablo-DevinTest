namespace admin.grants {

    export interface IGrantPromise {
        grant: Promise<any>;
        taxableEvents: Promise<any>;
        securityTransactions: Promise<any>;
        dividendEquivalents: Promise<any>;
        exercises: Promise<any>;
        isodds: Promise<any>;
        piuRepurchaseEvents: Promise<unknown>;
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
}