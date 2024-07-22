namespace settings.restrictions {
    export enum RestrictionType {
        Masking = 1,
        Filtering = 2,
        ReportRestriction = 3
    }
    export interface IUserRestriction {
        userId: number;
        name: string;
        maskId: number;
        filterId: number;
        reportRestrictionId: number;
        selected: boolean;
    }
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
        isAccordianOpen: boolean;
    }

    export interface IStaticCategory {
        id: number
        fieldName: string
        fieldType: string
        fieldSourceId: number
        values: IStaticAttributeValue[]
        selected: IStaticAttributeValue[]
        isAccordianOpen: boolean;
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
        isSelecetd: boolean
    }


    export interface IFieldLevelRestrictionFilter {
        filterId: number
        filterName: string
        lstPartcipantattributeval: IFieldLevelRestrictionFilterParAttributesDTO[]
        lstFieldValues: IFieldLevelRestrictionFilterFieldValuesDTO[]
    }
    export interface IFieldLevelRestrictionFilterParAttributesDTO {
        id: number
        participantAttributeId: number
        isSelected: boolean
        participantAttributeValue: string
    }
    export interface IFieldLevelRestrictionFilterFieldValuesDTO {
        id: number
        fieldId: number
        isSelected: boolean
        fieldValueId: number
    }

    export interface IReportRestrictionEntity {
        id: number;
        name: string;
        selected: boolean;
        isDeleted: string;
    }

}