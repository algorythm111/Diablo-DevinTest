declare namespace settings.securities {

    export interface ISecurity {
        id: number;
        sequenceNumber: number;
        displaySecurityName: string;
        securityName: string;
        tickerSymbol: string;
        dateCreated: Date;
        currentAuthorizedShared: number;
        totalOutstandingShares: number;
        closedDate: Date;
        votingRights: boolean;
        votingMultiple: number;
        seniority: number;
        participation: boolean;
        participationCap: boolean;
        participationCapBasis: ParticipationCapBasis;
        participationCapMultiple: number;

        series: string;
        isin: string;
        nextCertificateNumber: number;
        originalPrice: number
        certificatePrefix: number

        authorizedShares: [];
        blackoutPeriods: [];
        marketPrices: [];
        stockSplits: [];
        securityType: SecurityType;
        stockExchange: any;

        liquidationRightsSchedule: ISecurtiyRightsSchedule[];
        redemptionRightsSchedule: ISecurtiyRightsSchedule[];
        dividendRightsSchedule: ISecurtiyRightsSchedule[];

        liquidationPreference: boolean;
        liquidationPrefMultiple: number;
        liquidationPrefBeginDate: Date;
        liquidationPrefExpirationDate: Date;
        liquidationPrefPricePerShare: number;
        liquidationPrefVariesOverTime: boolean;

        redemptionRights: boolean;
        redemptionMultiple: number;
        redemptionBeginDate: Date;
        redemptionExpirationDate: Date;
        redemptionVariesOverTime: boolean;

        dividendRights: boolean;
        dividendPayout: DividendPayout;
        dividendCompounding: any;
        currentDividendRate: any;
        dividendsAccrualFrequency: DividendsAccrualFrequencyType;
        dividendAccuralDays: any;
        dividendStartDate: Date;
        dividendExpirationDate: Date;
        dividendsPaidIn: DividendsPaidIn;
        dividendRateVariesOverTime: boolean;
        dividendPaidUponLiquidation: boolean;
        dividendPaidUponConversion: boolean;
        dividendPaidUponRedemption: boolean;
    }

    export interface ISecurtiyRightsSchedule {
        scheduleType: SecurtiyRightsScheduleType,
        startDate: Date;
        expirationDate: Date;
        value: number;
    }

    const enum SecurtiyRightsScheduleType {
        Liquidation = "Liquidation",
        Dividend = "Dividend",
        Redemption = "Redemption",
    }

    const enum ParticipationCapBasis {
        FixedPricePerShare = "Fixed Price Per Share", // default
        PercentageOfOriginalPrice = "Percentage of Original Price",
    }

    const enum DividendPayout {
        InterestAccrues = "Interest Accrues", // default
        InterestPaid = "Interest Paid",
    }

    const enum DividendsPaidIn {
        Cash = "Cash",
        Stock = "Stock",
    }

    const enum DividendsAccrualFrequencyType {
        Annually = "Annually",  // default
        Daily = "Daily",
        Monthly = "Monthly",
        NA = "NA",
        Quarterly = "Quarterly",
        SemiAnnually = "Semiannually",
    }

    const enum SecurityType {
        CommonStock = "Common Stock",
        ConvertibleDebt = "Convertible Debt",
        Safe = "SAFE",
        PreferredStockConvertible = "Preferred Stock - Convertible",
        PreferredStockNonConvertible = "Preferred Stock - Nonconvertible",
    }

    const enum AccrualDaysType {
        ThreeSixty = "360",
        ThreeSixtyFive = "365",
        //Unknown = null,
    }
}
