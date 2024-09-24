namespace settings.utilities {
    export interface IGrantAttributeCreate {
        name: string,
        description: string,
        disable: boolean,
        listValue: boolean,
        dataTypeId: GrantAttributeDataTypeEnum,
        listOfValues: IGrantAttributeListOfValues[]
    }
    export interface IGrantAttributeUpdate extends IGrantAttributeCreate {
        id: number,
        deletedListOfValues: IGrantAttributeListOfValues[]
    }
    export interface IGrantAttributeGet extends IGrantAttributeUpdate {
        companyId: number,
        displayOrder: number,
        lastModDateTime: Date,
        lasModUserId: number,
        isDirty: boolean
    }

    export interface IGrantAttributeListOfValues {
        id: number,
        value: string,
        isValueUsed: boolean
    }

    export interface IGrantAttributeDataType {
        id: number,
        name: string
    }

    export enum GrantAttributeDataTypeEnum {
        Date = 1,
        Number = 2,
        Text = 3
    }

    export interface IGrantAttributeUpdateDisplayOrder {
        id: number,
        displayOrder: number
    }
}