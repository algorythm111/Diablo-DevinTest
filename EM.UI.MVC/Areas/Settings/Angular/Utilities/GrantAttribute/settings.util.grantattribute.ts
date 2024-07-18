namespace settings.utilities {
    export interface IGrantAttributeCreate {
        name: string,
        description: string,
        disable: boolean,
        listValue: boolean,
        dataTypeId: number,
        listOfValues: IGrantAttributeListOfValues[]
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

    export interface IGrantAttributeListOfValues {
        id: number,
        value: string
    }

    export interface IGrantAttributeDataType {
        id: number,
        code: string,
        name: string
    }
}