namespace settings.utilities {
    export interface IParticipantAttributeBase {
        name: string,
        description: string
    }
    export interface IParticipantAttributeCreate extends IParticipantAttributeBase {
        isTracked: boolean,
        securityMatrixEnabled: boolean,
        disable: boolean
    }
    export interface IParticipantAttributeUpdate extends IParticipantAttributeCreate {
        id: number
    }
    export interface IParticipantAttributeGet extends IParticipantAttributeBase {
        id: number,
        companyId: number,
        displayOrder: number,
        lastModDateTime: Date,
        lasModUserId: number,
        isDirty: boolean,
        isTracked: any,
        securityMatrixEnabled: any,
        disable: any
    }
}