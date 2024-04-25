namespace settings.restrictions {
    export interface IMaskingEntity {
        id: number;
        name: string;
        selected: boolean;
    }

    export interface IFilteringEntity {
        id: number;
        name: string;
        selected: boolean;
    }

    export interface Data {
        filters: IFilter[]
        attrCategory: IAttributeCategory[]
        staticattrCategory: IStaticCategory[]
    }

    export interface IFilter {
        filterId: number
        filterName: string
    }

    export interface IAttributeCategory {
        attributeCategoryId: number
        attributeCategoryName: string
        values: IParticipantAttributeValue[]
        selected: IParticipantAttributeValue[]

    }

    export interface IStaticCategory {
        id: number
        fieldName: string
        fieldType: string
        fieldSourceId: number
        values: IStaticAttributeValue[]
        selected: IStaticAttributeValue[]
    }

    export interface IStaticAttributeValue {
        fieldId: number
        fieldValue: number
        fieldName: string
        isSelecetd: boolean
    }

    export interface IParticipantAttributeValue {
        particpantAttributeId: number
        particpantAttributeName: string
        particpantAttributeValue: string
        source: string
        isSelecetd: boolean
    }


    export interface IFieldLevelRestrictionFilter {
        filterId: number;
        filterName: string;
        lstPartcipantattributeval: IFieldLevelRestrictionFilterParAttributesDTO[];
        lstFieldValues: IFieldLevelRestrictionFilterFieldValuesDTO[];
    }
    export interface IFieldLevelRestrictionFilterParAttributesDTO {
        id: number;
        participantAttributeId: number;
        isSelected: boolean;
        filterId: number;
        participanyattributevalue: string;

    }
    export interface IFieldLevelRestrictionFilterFieldValuesDTO {
        id: number;
        fieldId: number;
        filterId: number;
        isSelected: boolean;
        fieldValueId: number;
    }
}