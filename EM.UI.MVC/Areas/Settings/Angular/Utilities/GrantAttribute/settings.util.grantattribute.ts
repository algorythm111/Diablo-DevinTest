namespace settings.utilities {
    export interface IGrantAttributeCreate {
        name: string,
        description: string,
        disable: string
    }
    export interface IGrantAttributeUpdate extends IGrantAttributeCreate {
        id: number
    }
    export interface IGrantAttributeGet extends IGrantAttributeCreate {
        id: number,
        companyId: number,
        displayOrder: number,
        lastModDateTime: Date,
        lasModUserId: number,
        isDirty: boolean
    }

    export interface IGrantAttributeUpdateDisplayOrder {
        id: number,
        displayOrder: number
    }
}