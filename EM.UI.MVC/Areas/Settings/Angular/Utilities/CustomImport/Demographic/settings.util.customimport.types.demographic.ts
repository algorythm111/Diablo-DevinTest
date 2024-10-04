namespace settings.utilities {
    export interface DemographicMappingField extends MappingField {
        isParticipantAttribute: boolean;
    }

    export interface DemographicMappingFieldResponse {
        demographicMappingFields: DemographicMappingField[];
    }
}