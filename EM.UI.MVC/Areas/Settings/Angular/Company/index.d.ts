interface Company {
    companyName: string;
    currency: string;
    currencySettings: CurrencySettings;
    ftpProfile: any;
    webAddress: any;
    participantPortalConfiguration: any;
    brokerId: any;
    companybrokers: Array<any>;
    enableResidualCarryForward: boolean;
    deuPrecision: any;
    companyLevelNextGrantNumber: number;
    useAlternateOutstandingTransfers: boolean;
}

interface CurrencySettings {
    allowMultiCurrency: boolean;
    exchangeRateBasis: "Close" | "Average" | "High" | "Low" | "Special";
    currencies: CurrencyInfo[];
    companyCurrency: string;
}

interface CurrencyInfo {
    isoSymbol: string;
    englishName: string;
    displayName: string;
    symbol: string;
}

interface CompanyOptionsDTO {
    dateFormats: { [key: string]: string };
    transferAgents: { [key: string]: string };
    states: { [key: string]: string };
    statesOfIncorporation: { [key: string]: string };
    countriesOfIncorporation: { [key: string]: string };
    currencies: { [key: string]: string };
    currencySymbols: { [key: string]: string };
    currencySymbolsInUse: Array<string>;
    multiCurrencyMessage: string;
    exchangeCurrencies: any[];
    fmvBasis: { [key: string]: string };
    priceDays: { [key: string]: string };
    exchangeClosedRules: { [key: string]: string };
    fixTickers: { [key: string]: string };
    participantTaxLocations: { [key: string]: string };
    possibleBrokers: { [key: string]: string };
    exerciseRule: { [key: string]: string };
    possibleMinPriceIncrement: { [key: string]: string };
    companyBrokers: any;
    hasSeedCapital: boolean;
    stcBufferAmountValues: number[];
}

interface CompanyOptions {
    dateformats: { id: number, value: string }[];
    transferagents: { id: number, value: string }[];
    states: { id: string, value: string }[];
    statesofincorporation: { id: number, value: string }[];
    countriesofincorporation: { id: number | string, value: string }[];
    currencies: { id: string, value: string }[];
    currencySymbols: { [key: string]: string };
    currencySymbolsInUse: Array<string>;
    multiCurrencyMessage: string;
    exchangeCurrencies: CurrencyInfo[];
    fmvbasis: { id: number, value: string }[];
    pricedays: { id: number, value: string }[];
    exchangeclosedrules: { id: number, value: string }[];
    fixtickers: { id: string, value: string }[];
    participanttaxlocations: { id: string, value: string }[];
    possiblebrokers: { id: number, value: string }[];
    exerciserule: { id: string, value: string }[];
    possibleMinPriceIncrement: { id: string, value: string }[];
    companybrokers: any;
    hasSeedCapital: boolean;
    stcBufferAmountValues: number[];

    useBankingForIncremental: { id: boolean, value: string }[];
    reportParametersOnCsv: { [key: string]: string };
    exchangeRateBasis: { [key: string]: string };
}
