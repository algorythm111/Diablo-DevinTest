
declare var useTotango: boolean;
declare var usePendo: boolean;
declare var useContivio: boolean;
declare const totango: TotangoContext;
declare var totangoModules: ITotangoModules;
declare var userProfile: UserProfileLocalStorage;
declare var tinymce: TinyMCE;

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

// TODO find out how to use types from Content/node_modules/tinymce/tinymce.d.ts
// and remove this
interface TinyMCE {
    init: (input: any) => any;
    remove: (textarea: string) => any;
    get: (input: any) => any;
    editors: any[];
    util: any;
}

interface IAlert {
    type: "info" | "success" | "danger" | "warning";
    message: string;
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

/**
 * DEPRECATED! Use uiGrid.IUiGridConstants instead.
 * @deprecated
 */
interface IUIGridConstants {
    ASC: string;
    DESC: string;
}

interface ISaveResult {
    successful: boolean;
    successfulWithWarnings: boolean;
    errors: string[];
    messages: string[];
    warnings: string[];
    recordsChanged: number;
    createdIds: number[];
}

interface ISaveResultOfT<T> extends ISaveResult {
    value: T;
}

/**
 * Represents a response containing one or more data records and information on
 * pagination for use in custom list page component.
 */
interface PaginatedDataResponse<TData> {
    data: TData[];
    page: number;
    pageSize: number;
    returnedResults: number;
    statusCode: number;
    timestamp: Date | string;
    totalResults: number;
}

interface DataResponse<TData> {
    data: TData;
    page: number;
    pageSize: number;
    returnedResults: number;
    statusCode: number;
    timestamp: Date | string;
    totalResults: number;
}

interface LocalStorageService extends angular.local.storage.ILocalStorageService {
    readonly userProfileLocal: UserProfileLocalStorage;
}

/**
 * @see validation.svc.js (~/Scripts/Angular/modules/uicomponents/validation.svc.js)
 */
interface ValidationService {
    setFieldDirty: (field: angular.IFormController) => void;
    setFormDirty: (form: angular.IFormController) => void;
    setFormPristine: (form: angular.IFormController) => void;
}

declare var $uibModalInstance;