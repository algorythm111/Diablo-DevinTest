namespace settings.utilities {
    export enum Action {
        ValidateForError = 1,
        ImportNoError = 2,
        ImportSkipError = 3,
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

    export interface FileType {
        id: number;
        type: string;
        fileName: string;
        connectorFileDataTypeId: number;
    }

    export interface LoadedFileNameElement extends Element {
        title: string;
    }

    export interface StateParams {
        fileType: FileType;
        fields: string[];
        file: Uint8Array;
    }

    export interface MappingField {
        id: number;
        fieldName: string;
        type: string;
        isRequired: boolean;
    }

    export interface ISettingsUtilitiesCustomImportGateway {
        getFileTypes: () => Promise<Primitive<FileType[]>>;
        getMappingFields: (fileTypeId: number) => Promise<Primitive<MappingField[]>>;
        saveLayout: (layout: CustomImportLayout) => Promise<ISaveResult>;
        issuerImport: (layoutId: number, file: Uint8Array) => Promise<ISaveResult>;
    }

    export interface TableRow {
        fieldName: string;
        selectedMappingField?: MappingField;
        updateWithNull: boolean;
    }
    
    export interface DemographicMappingField extends MappingField {
        isParticipantAttribute: boolean;
    }

    export interface CustomImportLayoutColumn {
        columnId: number;
        columnOrder: number;
        title: string;
        format: string;
        updateWithNull: boolean;
    }

    export interface CustomImportLayout {
        fileTypeId: number;
        layoutName: string;
        connectorFileDataTypeId: number;
        layoutColumns: CustomImportLayoutColumn[];
        operationType: CustomImportOperation;
    }

    export interface CustomImportOperationType {
        name: string;
        value: CustomImportOperation
    } 
}