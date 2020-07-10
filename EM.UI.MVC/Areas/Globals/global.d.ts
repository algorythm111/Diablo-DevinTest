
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
    alerts: any[];
    addNew: (event: string, eventItem: string, errorMessage: string) => void;
    addNewAlert: (alert: IAlert) => void;
    createErrorAlert: (response: string | { status: number } | { data: { errors: any[] } }) => void;
    clearAlerts: () => void;
    createSavingAlert: () => void;
    createSavedAlert: () => void;
    clearAndError: (eventItem: any, errorMsg: string) => void;
    clearAndSaving: () => void;
    clearAndSuccess: (eventItem: any) => void;
}

interface IAlert {
    type: "info" | "success" | "danger" | "warning";
    message: string;
}

interface ISaveResult {
    successful: boolean;
    errors: string[];
    messages: string[],
    recordsChanged: number;
    createdIds: number[];
}

interface IConfirmFactoryData {
    title?: string;
    text?: string;
    ok?: string;
    cancel?: string;
}

// Type for the $confirm factory (angular-confirm)
interface IConfirmFactory {
    (data: IConfirmFactoryData, settings: ng.ui.bootstrap.IModalSettings): ng.IPromise<undefined>;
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

