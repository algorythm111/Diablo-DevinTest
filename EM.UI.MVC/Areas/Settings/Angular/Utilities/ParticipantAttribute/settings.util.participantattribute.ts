namespace settings.utilities {
    export interface IParticipantAttributeCreate {
        name: string,
        description: string,
        isTracked: string,
        securityMatrixEnabled: string,
        disable: string
    }
    export interface IParticipantAttributeUpdate extends IParticipantAttributeCreate {
        id: number
    }
    export interface IParticipantAttributeGet extends IParticipantAttributeCreate {
        id: number,
        companyId: number,
        displayOrder: number,
        lastModDateTime: Date,
        lasModUserId: number,
        isDirty: boolean
    }
}