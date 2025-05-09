namespace admin.status {
    export interface CustomImportMappingRow {
        columnOrder: number;
        format: string;
        title: string;
        selectedMappingField?: settings.utilities.MappingField;
        updateWithNull: boolean;
        selectedEquityHolderAttributeMappingField?: settings.utilities.EquityHolderAttributeMappingField;
        selectedEquityHolderAttributeAsOfDateMappingField?: settings.utilities.EquityHolderAttributeMappingField;
        selectedGrantAttributeMappingField?: settings.utilities.GrantAttributeMappingField;
    }
    export interface CImpLog {
        layoutId: number;
        fileType: settings.utilities.CustomImportLayoutDescriptor;
        actionType: settings.utilities.Action;
    }
    export interface CustomImportLayout {
        fileTypeId: number;
        fileNameTemplate: string
        connectorCompanyFileId: number
        layoutName: string;
        ignoredLines: string;
        connectorFileId: number;
        layoutColumns: CustomImportLayoutColumn[];
        actionType: settings.utilities.Action;
        operationType: settings.utilities.CustomImportOperation;
    }
    export interface CustomImportLayoutColumn {
        columnId: number;
        format: string;
        columnOrder: number;
        title: string;
        updateWithNull: boolean;
        equityHolderAttributeId: number
    }
}