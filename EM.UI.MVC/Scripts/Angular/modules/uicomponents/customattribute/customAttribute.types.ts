namespace uic {
    /** Interface for Participant Attribute Filter Information */
    export interface IParticipantAttributes {
        participantAttributeName: string,
        participantAttributeValues: IParticipantAttributeValueDetails[],
        participantAttributeDropdownValues?: IParticipantAttributeValueDetails[];
        participantAttributeId: number,
        categoryDetails?: ICategoryDetails[];
    }

    /** Interface for Grant Attribute Filter Information */
    export interface IGrantAttributes {
        grantAttributeName: string,
        grantAttributeValues: IGrantAttributeValueDetails[],
        grantAttributeDropdownValues?: IGrantAttributeValueDetails[];
        grantAttributeId: number,
        grantCategoryDetails?: ICategoryDetails[];
    }
    /** Interface for Participant Attribute Category Details */
    export interface ICategoryDetails {
        id: number;
        name: string;
    }
    /** Interface for Participant Attribute value details */
    export interface IParticipantAttributeValueDetails {
        disabled: boolean;
        equityHolderAttributeValue: string;
    }
    /** Interface for Grant Attribute value details */
    export interface IGrantAttributeValueDetails {
        disabled: boolean;
        grantAttributeValue: string;
    }
}