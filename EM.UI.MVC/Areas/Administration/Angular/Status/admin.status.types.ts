interface ConnectorCompanyProfileBase {
    connectorType: any; //ConnectorType;
    connectorInterfaceType: any; //ConnectorInterfaceType;
    connectorId: number;
    connectorCompanyId: number;
    connectorCompanyName: string;
    enabled: boolean;
    importScheduleId?: number;
    importScheduleName: string;
    importScheduleFrequency: string;
    importScheduleStart: string | Date;
    importScheduleEnd: string;
    exportScheduleId: number;
    exportScheduleName: string;
    exportScheduleFrequency: string;
    exportScheduleStart: string | Date;
    exportScheduleEnd: string;
    inImplementation: boolean;
    taxLookupLocation: any; // TaxAddressApplication;
    enableESPP: boolean;
    exportNextAsOfDate: string;
    nextWindowApproved: boolean;
    connectorDataFilters: any[]; // List<ConnectorDataFilter> 
    exportFileDefinitions: ExportFileDefinition[];
    exportCount: number;
    importCount: number;
    externalMapCount: number;
    queueCount: number;
}

interface ConnectorCompanyBrokerProfile extends ConnectorCompanyProfileBase {
    automaticApproval: boolean;
    releaseLookbackDays: number;
    releaseLookForwardDays: number;
    connectorClientId: string;
    fileNamePrefix: string;
    fileNameCompanyIdentifier: string;
    enableRsReleaseLookbackAheadConfiguration: boolean;
    enableRsReleaseLookbackAheadExport: boolean;
    enableIncludeSentRecords: boolean;
    useBankedSharesModel: boolean;
    bofALEPNumber: string;
    brokerImportFileName: string;
    processInboundReleases: boolean;
    showEnableDisableExportsModal: boolean;
    connectorClientCompanyId: string;
}

interface ExportFileDefinition {
    connectorCompanyFileId: number;
    connectorFileId: number;
    fileName: string;
    description: string;
    isApproved: boolean;
    approvalDate?: Date;
    isIncluded: boolean;
    isOptional: boolean;
}

interface ConnectorCompanyFile {
    connectorCompanyFileId: number;
    fileName: string;
    included: boolean;
    includedInManual: boolean;
    transferType: string;
}

interface BrokerExportRequestDTO {
    connectorId: number;
    brokerId: number;
    exportType: string;
    asOfDate: Date;
    includePrevious: boolean;
    startDate?: Date;
    endDate?: Date;
    isDelta: boolean;
    includeFilters: boolean;
    esppFile?: boolean;
    selectedFileTypeId?: number;
    manualExportFileIds?: number[];
}