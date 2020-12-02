declare namespace settings.securities {

    export interface ISecurityOrSeedCapital {
        id: number;
        securityType: SecurityType;
        isProposed: boolean;
        sequenceNumber: number;
        securityName: string;
    }

    export interface ISecurity extends ISecurityOrSeedCapital {
        displaySecurityName: string;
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
        participationIncludeDividendsInCap: boolean;
        dividendsPaidConvertible: string;
        dividendsPaidNonConvertible: string | boolean;
        currentAuthorizedShares: number;

        series: string;
        isin: string;
        nextCertificateNumber: number;
        originalPrice: number
        certificatePrefix: number

        authorizedShares: [];
        blackoutPeriods: [];
        marketPrices: [];
        stockSplits: [];
        stockExchange: any;

        liquidationRightsSchedules: ISecurtiySchedule[];
        redemptionRightsSchedules: ISecurtiySchedule[];
        dividendRightsSchedules: ISecurtiySchedule[];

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
        dividendRate: number;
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

    export interface ISeedCapital extends ISecurityOrSeedCapital {
        accrualDays: AccrualDaysType;
        additionalConversionCost?: number;
        boardApprovalDate: Date;
        companyId: number;
        conversionPrice: number;
        conversionSecurityId: number;
        convertAccruedInterest: boolean;
        debtMaturityDate?: Date;
        discountPercentage?: number;
        fractionalSharePayoutMethod: any; //FractionalPayoutMethodType;
        interestCalculationFrequency: any; //InterestCalculationFrequencyType;
        interestCompounding: boolean;
        interestPaymentMethod: any; //InterestPaymentMethodType;
        interestRate?: number;
        interestRates: any[]; // InterestRate[];
        interestRateVariesOverTime: boolean;
        maxAuthorizedPrincipal: number;
        postMoneyValuation?: number;
        preMoneyValuation?: number;
        securityTypeId: number;
        seedCapitalStartingNumber: number;
        valuationCap?: number;
    }

    export interface ISecurtiyOptions {
        conversionSecurities: { [K: number]: string }[];
        securityTypes: { [K: string]: string }[];
        stockExchanges: { [K: string]: string }[];
        departments: { [K: number]: string }[];
        branches: { [K: number]: string }[];
        titles: { [K: number]: string }[];
        sections: { [K: number]: string }[];
        experienceGroups: { [K: number]: string }[];
        dividendsPaidUponTypes: { [K: string]: string }[];
        dividendsAccrualFrequencyTypes: { [K: string]: string }[];
    }

    export interface ISecurtiySchedule {
        scheduleType: SecurtiyScheduleType,
        startDate: Date;
        expirationDate: Date;
        value: number;
    }

    export interface IConvertSeriesResult extends ISaveResult {
        proposedSeriesId: number;
    }

    const enum SecurtiyScheduleType {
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
        Cash = "Cash", // default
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
        PreferredStockConvertible = "Preferred Stock - Convertible",
        PreferredStockNonConvertible = "Preferred Stock - Nonconvertible",
        Safe = "SAFE",
    }

    const enum AccrualDaysType {
        ThreeSixty = "360",
        ThreeSixtyFive = "365",  // default
        //Unknown = null,
    }
}
