namespace settings.utilities {
    export interface ITransactionAttributeCreate {
        name: string,
        description: string,
        disable: boolean,
        dataTypeId: TransactionAttributeDataTypeEnum
    }
    export interface ITransactionAttributeUpdate extends ITransactionAttributeCreate {
        id: number
    }
    export interface ITransactionAttributeGet extends ITransactionAttributeUpdate {
        companyId: number,
        displayOrder: number,
        lastModDateTime: Date,
        lasModUserId: number,
        isDirty: boolean
    }

    export interface ITransactionAttributeDataType {
        id: number,
        name: string
    }

    export enum TransactionAttributeDataTypeEnum {
        Date = 1,
        Number = 2,
        Text = 3
    }

    export interface ITransactionAttributeUpdateDisplayOrder {
        id: number,
        displayOrder: number
    }
}