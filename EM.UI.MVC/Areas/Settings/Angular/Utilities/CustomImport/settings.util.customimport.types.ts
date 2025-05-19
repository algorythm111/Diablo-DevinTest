namespace settings.utilities {
    export enum Action {
        ImportIfNoError = "A",
        ImportSkipError = "S",
        Validate = "V"
    }

    export enum InputFileType {
        Binary = 0,
        Text = 1,
    }

    export enum CustomImportOperation {
        Insert = 1,
        Update,
        InsertAndUpdate
    }

    export enum RequirementType {
        Key = "K",
        NotNull = "N",
        Optional = "O",
        OptionalOnInsertButNotNullOnUpdate = "U"
    }

    export interface ValidateResult {
        isValid: boolean;
        errorMessages: string[];
    }
    
    export enum TransferRequestType {
        Validate = "V",
        Import = "I"
    }

    export enum LayoutType {
        F = "F",
        C = "C"
    }

    export enum FileTypeConfigCode {
        ValidateForErrorsOnlyAction = "VALIDATE_FOR_ERRORS_ONLY_ACTION",
        ImportIfNoErrorsAction = "IMPORT_IF_NO_ERRORS_ACTION",
        ImportSkippingErrorsAction = "IMPORT_SKIPPING_ERRORS_ACTION",
        InsertImportType = "INSERT_IMPORT_TYPE",
        UpdateImportType = "UPDATE_IMPORT_TYPE",
        InsertAndUpdateImportType = "INSERT_AND_UPDATE_IMPORT_TYPE",
    }

    export interface FileTypeConfig {
        configCode: FileTypeConfigCode;
        enabled: boolean;
    }

    export interface FileType {
        id: number;
        type: string;
        fileName: string;
        connectorFileDataTypeId: number;
        categoryId: number;
        connectorFileId: number;
        configs: FileTypeConfig[];
        categoryDisplayName: string;
    }

    export interface LoadedFileNameElement extends Element {
        title: string;
    }

    export interface StateParams {
        fileType: FileType;
        fields: string[];
        file: Uint8Array;
        action: Action;
        fileName: string;
    }

    export interface MappingField {
        id: number;
        fieldName: string;
        type: string;
        requirementType: RequirementType;
        isEquityHolderAttribute?: boolean;
        selectedEquityHolderAttribute?: EquityHolderAttributeMappingField;
        isGrantAttribute?: boolean;
        selectedGrantAttribute?: GrantAttributeMappingField;
        isEquityHolderAttributeAsOfDate?: boolean;
        selectedEquityHolderAttributeAsOfDate?: EquityHolderAttributeMappingField;
    }

    export interface EquityHolderAttributeMappingField {
        id: number;
        name: string;
        description: string;
        isTracked: boolean;
        disable: boolean;
        displayOrder: number;
    }
    export interface GrantAttributeMappingField {
        id: number;
        name: string;
        description: string;        
    }
    export interface ISettingsUtilitiesCustomImportGateway {
        getFileTypes: () => Promise<Primitive<FileType[]>>;
        getMappingFields: (fileTypeId: number) => Promise<Primitive<MappingField[]>>;
        getCustomImportLayouts: () => Promise<Primitive<CustomImportLayoutDescriptor[]>>;
        getCustomImportLayoutsTable: () => Promise<DataResponse<CustomImportLayoutDescriptor[]>>;
        saveLayout: (layout: CustomImportLayout) => Promise<ISaveResult>;
        issuerImport: (request: ImportFileInfo) => Promise<ISaveResult>;
        updateConnectorCompanyFileName: (connectorCompanyFileId: number, fileNameTemplate: string) => Promise<ISaveResult>;
        deleteCustomImportLayout: (layoutId: number) => Promise<ISaveResult>;
        getCustomImportLayoutHistory: (connectorCompanyFileId: number) => Promise<DataResponse<CustomImportLayoutHistory[]>>;
    }

    export interface TableRow {
        fieldName: string;
        selectedMappingField?: MappingField;
        selectedEquityHolderAttributeMappingField?: EquityHolderAttributeMappingField;
        selectedEquityHolderAttributeAsOfDateMappingField?: EquityHolderAttributeMappingField;
        selectedGrantAttributeMappingField?: GrantAttributeMappingField;
        updateWithNull: boolean;
        format?: string;
    }

    export interface CustomImportLayoutColumn {
        columnId: number;
        equityHolderAttributeId?: number;
        grantAttributeId?: number;
        equityHolderAttributeIdAsOfDate?: number;
        columnOrder: number;
        title: string;
        format: string;
        updateWithNull: boolean; 
        isEquityHolderAttribute: boolean; 
        isEquityHolderAttributeAsOfDate: boolean;
        isGrantAttribute: boolean;
    }

    export interface CustomImportLayout {
        fileTypeId: number;
        layoutName: string;
        ignoredLines: string;
        connectorFileDataTypeId: number;
        connectorFileId: number;
        layoutColumns: CustomImportLayoutColumn[];
        actionType: Action;
        operationType: CustomImportOperation;
        fileNameTemplate: string;
    }

    export interface ImportFileInfo {
        layoutId: number;
        actionType: Action;
        fileContent: Uint8Array;
        fileName: string;
        connectorCompanyFileId: number;
    }

    export interface CustomImportOperationType {
        name: string;
        value: CustomImportOperation
    }

    export interface CustomImportLayoutDescriptor {
        cImpLayoutId: number;
        connectorCompanyFileId: number;
        name: string;
        fileTypeName: string;
        fileTypeId: number;
        configs: FileTypeConfig[];
        fileNameTemplate: string;
        importType: CustomImportOperation;
        importTypeName: string;
        actionType: Action;
        layoutType: string;
    }

    export interface ColumnMeta {
        displayName: string;
        key: string;
        isEditable: boolean;
        isRequired: boolean;
    }

    export interface RowBase {
        recNum: number;
        row: { [key: number]: string };
    }

    export interface ErrorRow extends RowBase {
        errors: string[];
    }

    export interface TransferErrorRows {
        isVerifiedOrSubmitted: boolean;
        columns: ColumnMeta[];
        rows: ErrorRow[];
    }

    export interface TransferEditRequest {
        requestType: TransferRequestType;
        items: RowBase[];
    }

    export interface CustomImportLayoutHistory {
        lastModDateTime: Date;
        lastModUser: string;
    }

    export interface CustomImportLayoutLog {
        connectorCompanyFileId: number;
        cImpLayoutName: string;
    }
}