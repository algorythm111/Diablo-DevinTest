declare const moment: any;
declare var useTotango: boolean;
declare var usePendo: boolean;
declare var useContivio: boolean;
declare const totango: TotangoContext;
declare var totangoModules: ITotangoModules;
declare var userProfile: UserProfileLocalStorage;
declare var tinymce: TinyMCE;

interface Navigator {
    msSaveBlob?: (one: any, two: any) => any;
    msSaveOrOpenBlob?: (...params: any[]) => any;
}

declare const enum AccessRestrictionGroupComponents {
    AccountingSetup = 1169,
    CorporateTaxEntities = 1170,
    AccountingESPPForfeiturePercent = 1171,
    AccountingEstimatedForfeitures = 1173,
    AccountingFiscalPeriodSetup = 1174,
    AccountingDataLockdown = 1175,
    AccountingPerformanceSettings = 1177,
    AccountingPeriodEndAndCloseManagement = 1178,
    AccountingValuationAssumptions = 1180,
    GrantDetails = 1064,
    GrantOverride = 1059,
    GrantCancellation = 1052,
    GrantTransfer = 1380,
    GrantActionNewGrant = 1310,
    GrantActionDeleteSelected = 1320,
    GrantActionActivateGrant = 1330,
    GrantActionProcessRSEvent = 1350,
    GrantActionPerformPerformanceEvent = 1360,
    GrantActionNewPIUEvent = 1370,
    PlanAccounting = 1209,
    ESPPPlanAccounting = 1199,
    ParticipantActionNewParticipant = 2011,
    ParticipantActionBulkEdit = 2013,
    ParticipantActionDeleteSelected = 2015
}

declare const enum AccessRestrictionFieldComponents {
    GrantDetailsAccountingMethod = 10000,
    GrantDetailsAmortizationExpenseFrom = 10010,
    GrantDetailsAccountingCreateDate = 10020,
    GrantDetailsRetirementEligibility = 10030,
    GrantDetailsForfeitureMethod = 10040,
    GrantDetailsCancellationExpenseTreatment = 10100

}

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

/** EM.DTO.Common.PrimitiveDTO */
interface Primitive<T> {
    value: T;
}
interface PrimitiveData<T> {
    data: T;
}

/**
 * Represents a response containing one or more data records and information on
 * pagination for use in custom list page component.
 */
interface PaginatedDataResponse<TData> extends BaseDataResponse {
    data: TData[];
}

interface DataResponse<TData> extends BaseDataResponse {
    data: TData;
}

interface BaseDataResponse {
    page: number;
    pageSize: number;
    returnedResults: number;
    statusCode: number;
    timestamp: Date | string;
    totalResults: number;
}

interface LocalStorageService extends ngStorage.StorageService {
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
declare var ej;
declare var actuate: any;
declare var ActiveXObject: any;
declare var dundas: any;