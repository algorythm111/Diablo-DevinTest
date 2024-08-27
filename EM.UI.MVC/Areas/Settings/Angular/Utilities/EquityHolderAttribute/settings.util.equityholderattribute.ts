namespace settings.utilities {
    export interface IEquityHolderAttributeBase {
        name: string,
        description: string
    }
    export interface IEquityHolderAttributeCreate extends IEquityHolderAttributeBase {
        isTracked: boolean,
        securityMatrixEnabled: boolean,
        disable: boolean
    }
    export interface IEquityHolderAttributeUpdate extends IEquityHolderAttributeCreate {
        id: number
    }
    export interface IEquityHolderAttributeGet extends IEquityHolderAttributeCreate {
        id: number,
        companyId: number,
        displayOrder: number,
        lastModDateTime: Date,
        lasModUserId: number,
        isDirty: boolean
    }
}