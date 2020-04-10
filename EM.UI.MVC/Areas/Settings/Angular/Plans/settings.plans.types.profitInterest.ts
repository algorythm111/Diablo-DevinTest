namespace settings.plans.types.profitInterest {
    // TODO: The plan service needs to converted to TypeScript and expose an interface for other TS files to consume.
    //       Adding this local type definition for now.
    export interface IPlanService {
        /// Properties
        planId: number;
        planDetail: IPlanDetail;
        securityList: ISecurity[];

        // Functions
        loadDefaults: () => void;
        initializeData: (planId: number) => ng.IPromise<never> | boolean;
    }

    // TODO: incomplete type
    export interface IPlanDetail {
        id: number;
        companyId: number;
        planName: string;
        security: {
            id: number
        }
    }

    interface IStockExchangeDTO {
        exchangeId: string;
        marketOpenTime: Date;
        marketCloseTime: Date;
        MarketTimeZone: string
        XIExchangeId: string
        Name: string
    }

    export interface ISecurity {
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
}