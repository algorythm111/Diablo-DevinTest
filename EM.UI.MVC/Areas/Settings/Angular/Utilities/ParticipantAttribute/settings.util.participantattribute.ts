namespace settings.utilities {
    export interface IParticipantAttributeCreate {
        name: string,
        description: string,
        isTracked: string,
        securityMatrixEnabled: string,
        disable: string
    }
    export interface IParticipantAttributeGet extends IParticipantAttributeCreate {
        id: number,
        companyId: number,
        displayOrder: number,
        lastModDateTime: Date,
        lasModUserId: number
    }
}