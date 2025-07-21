declare namespace settings.securities {

    export interface MarketPrice {
        priceDate: Date;
        highPrice: number;
        lowPrice: number;
        closePrice: number;
        specialPrice: number;
    }

    export interface ISecurityOrSeedCapital {
        displaySecurityName: string;
        id: number;
        isProposed: boolean;
        securityName: string;
        securityType: SecurityType;
        sequenceNumber: number;
    }

    export interface ISecurity extends ISecurityOrSeedCapital {
        tickerSymbol: string;
        dateCreated: Date;
        currentAuthorizedShared: number;
        totalOutstandingShares: number;
        closedDate: Date;
        votingRights: boolean;
        votingMultiple: number;
        seniority: number;
        liquidationPrefMultiple: number;
        participation: boolean;
        participationCap: boolean;
        participationCapBasis: ParticipationCapBasis;
        participationCapMultiple: number;
        participationIncludeDividendsInCap: boolean;
        dividendsPaidConvertible: string;
        dividendsPaidNonConvertible: string | boolean;
        conversionPrice: number;
        minConversionPrice: number;
        currentAuthorizedShares: number;
        modelingConversionPrice: number;

        currentDividendRate: any;
        currentDividendAmount: any;
        termMonths: any;

        series: string;
        isin: string;
        nextCertificateNumber: number;
        originalPrice: number
        certificatePrefix: number

        authorizedShares: [];
        blackoutPeriods: [];
        marketPrices: MarketPrice[];
        stockSplits: [];
        stockExchange: any;

        liquidationRightsSchedules: ISecurtiySchedule[];
        redemptionRightsSchedules: ISecurtiySchedule[];
        dividendRightsSchedules: ISecurtiySchedule[];

        liquidationPreference: boolean;
        liquidationRightsPreference: LiquidationRightsPreference;
        liquidationPrefPricePerShare: number;

        redemptionRights: boolean;
        redemptionOriginalIssuePercent: number;

        dividendRights: boolean;
        dividendPayout: DividendPayout;
        dividendsAccrualFrequency: DividendsAccrualFrequencyType;
        dividendAccrualDays: AccrualDaysType;

        dividendPaidUponLiquidation: boolean;
        dividendPaidUponConversion: boolean;
        dividendPaidUponRedemption: boolean;
        dividendRate: number;

        dividendCompounding: boolean;
        dividendsPaidIn: DividendsPaidIn;
        dividendPaymentPriceCalc: PaymentPriceCalculation;
        dividendFixedValuePerShare: number;
        stockExchangeCurrency: string;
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
        interestRateSchedules: any[];
        interestRateVariesOverTime: boolean;
        maxAuthorizedPrincipal: number;
        postMoneyValuation?: number;
        preMoneyValuation?: number;
        securityTypeId: number;
        seedCapitalStartingNumber: number;
        singleInterestRate: boolean;
        valuationCap?: number;
        modelingConversionPrice: number;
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

    const enum LiquidationRightsPreference {
        FixedMultiple = "Fixed Multiple %",
        FixedPricePerShare = "Fixed Price Per Share",
        PreferenceVariesOverTime = "Preference % Varies Over Time",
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

    const enum PaymentPriceCalculation {
        FixedValue = "Fixed Value", // default
        FmvOfCommonAtPayout = "FMV of Common at Payout",
        ConversionPrice = "Conversion Price",
    }
}
