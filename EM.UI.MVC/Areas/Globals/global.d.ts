
declare var useTotango: boolean;
declare var usePendo: boolean;
declare var useContivio: boolean;
declare const totango: TotangoContext;
declare var totangoModules: ITotangoModules;

interface ITotangoModules {
    dashboard: string,
    grant: string,
    participant: string,
    report: string,
    setting: string
}

interface TotangoContext {
    track: (area: string, module: string) => void;
}

interface IUiAlertsService {
    addNew: (event: any, eventItem: any, errorMessage: any) => void;
    addNewAlert: (alert: IAlert) => void;
    createErrorAlert: (response: any) => void;
    clearAlerts: () => void;
    createSavingAlert: () => void;
}

interface IAlert {
    type: string;
    message: string;
}

interface IEnumDetail<T> {
    description: string;
    enum: T;
}

// FILL THIS OUT AS PROPERTIES ARE NEEDED
interface IUIGridConstants {
    ASC: string;
    DESC: string;
}

interface ISaveResult {
    successful: boolean;
    errors: string[];
    messages: string[];
    warnings: string[];
    recordsChanged: number;
    createdIds: number[];
}

interface ISaveResultOfT<T> extends ISaveResult {
    value: T;
}

