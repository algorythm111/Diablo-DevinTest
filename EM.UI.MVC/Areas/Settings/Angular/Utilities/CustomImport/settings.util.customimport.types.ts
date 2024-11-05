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
    }

    export interface TableRow {
        fieldName: string;
        selectedMappingField?: MappingField;
        updateWithNull: boolean;
    }

    export interface GetMappingFieldResponse<T extends MappingField> {
        mappingFields: T[];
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
    }
}