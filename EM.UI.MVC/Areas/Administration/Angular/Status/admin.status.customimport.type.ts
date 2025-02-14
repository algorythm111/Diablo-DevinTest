namespace admin.status {
    export interface CustomImportMappingRow {
        columnOrder: number;
        title: string;
        selectedMappingField?: settings.utilities.MappingField;
        updateWithNull: boolean;
        selectedEquityHolderAttributeMappingField?: settings.utilities.EquityHolderAttributeMappingField;
    }
    export interface CImpLog {
        layoutId: number;
        fileType: settings.utilities.CustomImportLayoutDescriptor;
        actionType: settings.utilities.Action;
    }
    export interface CustomImportLayout {
        fileTypeId: number;
        layoutName: string;
        connectorFileId: number;
        layoutColumns: CustomImportLayoutColumn[];
        actionType: settings.utilities.Action;
        operationType: settings.utilities.CustomImportOperation;
    }
    export interface CustomImportLayoutColumn {
        columnId: number;
        columnOrder: number;
        title: string;
        updateWithNull: boolean;
    }
}