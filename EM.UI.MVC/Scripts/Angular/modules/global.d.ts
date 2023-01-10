interface Date {
    toZonelessString(): string;
}

declare function ContivioSetLogoUrl(...args: any[]);
declare function ContivioCustomizeEmailButton(...args: any[]);
declare function ContivioCustomizeCustomerNameField(...args: any[]);
declare function ContivioCustomizeCustomerEmailField(...args: any[]);
declare function ContivioCustomizeCustomerPhoneField(...args: any[]);
declare function ContivioAddAdditionalFields(...args: any[]);
declare function ContivioStartChat(...args: any[]);

declare function GetAvailableAgents(...args: any[]);

interface Document {
    [key: string]: any;
}

// declare const document: Document;

interface Window {
    [key: string]: any;
    pendo: any;
    totango: TotangoContext;
}

// declare const window: Window;
