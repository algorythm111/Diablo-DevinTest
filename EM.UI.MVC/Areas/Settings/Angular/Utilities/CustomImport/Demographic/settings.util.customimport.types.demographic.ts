namespace settings.utilities {
    export interface DemographicStateParams {
        fileName: string;
        fields: string[];
    }

    export interface DemographicMappingField {
        id: number;
        fieldName: string;
        type: string;
        isRequired: boolean;
        isParticipantAttribute: boolean;
    }

    export interface DemographicMappingFieldResponse {
        demographicMappingFields: DemographicMappingField[];
    }

    export interface ISettingsUtilitiesCustomImportDemographicGateway {
        getMappingFields: () => Promise<DemographicMappingFieldResponse>;
    }

    export interface ICustomImportDemographicService {
        getMappingFields: () => Promise<DemographicMappingFieldResponse>;
    }

    export interface DemographicTableRow {
        fieldName: string;
        selectedMappingField: string | object;
    }
}