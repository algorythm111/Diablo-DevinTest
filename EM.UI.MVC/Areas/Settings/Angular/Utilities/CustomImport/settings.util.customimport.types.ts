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
        type: string;
        fileName: string;
    }

    export interface LoadedFileNameElement extends Element {
        title: string;
    }

    export interface StateParams {
        fileName: string;
        fields: string[];
    }

    export interface MappingField {
        id: number;
        fieldName: string;
        type: string;
        isRequired: boolean;
    }

    export interface ISettingsUtilitiesCustomImportGateway {
        getDemographicMappingFields: () => Promise<GetMappingFieldResponse<DemographicMappingField>>;
    }

    export interface TableRow {
        fieldName: string;
        selectedMappingField: string | object;
    }

    export interface GetMappingFieldResponse<T extends MappingField> {
        mappingFields: T[];
    }
    
    export interface DemographicMappingField extends MappingField {
        isParticipantAttribute: boolean;
    }
}