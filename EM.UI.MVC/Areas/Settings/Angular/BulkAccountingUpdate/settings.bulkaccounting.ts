namespace settings.bulkAccountingUpdate {
    export interface IParticipantAttributes {
        participantAttributeName: string,
        participantAttributeValues: any[],
        participantAttributeDropdownValues?: IParticipantAttributeValueDetails[];
        participantAttributeId: number,
        categoryDetails?: ICategoryDetails[];
    }
    export interface ICategoryDetails {
        id: number;
        name: string;
    }
    export interface IParticipantAttributeValueDetails {
        disabled: boolean;
        equityHolderAttributeValue: string;
    }
}