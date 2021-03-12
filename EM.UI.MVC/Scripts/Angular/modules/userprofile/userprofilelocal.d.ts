interface BrokerPartner {
    companyId: number;
    companyName: string;
}

declare type UserProfileFeatures = 'ExerciseAgreementTypeSelection' | 'PlanExercisePackageForTransaction';

interface UserProfileLocalStorage {
    readonly accessibleMenus: string[];
    readonly brokerId: number;
    readonly brokerPartner: BrokerPartner;
    readonly certentEmployee: boolean;
    readonly certentSupport: boolean;
    readonly channelPartnerId: number;
    readonly clientCompanyId: string;
    readonly companyCity: string;
    readonly companyCount: number;
    readonly companyDateFormat: string;
    readonly companyId: number;
    readonly companyName: string;
    readonly companyState: string;
    readonly configCompanyName: string;
    readonly connectorTypes: string;
    readonly defaultSchema: string;
    readonly deuPrecision: number;
    readonly enableAuditUI: boolean;
    readonly enableLongShares: boolean;
    readonly enablePGV: boolean;
    readonly enablePendo: boolean;
    readonly enableSeedCapital: boolean;
    readonly enableStatisticalVolatality: boolean;
    readonly enableTotango: boolean;
    readonly hasBoxApiKey: boolean;
    readonly hideEqhCode: string;
    readonly hideInteractive: string;
    readonly hideInteractiveV1: string;
    readonly isCapTableAnalyticsCompany: boolean;
    readonly isValid: boolean;
    readonly lastload: Date | string;
    readonly legacyHRPC: boolean;
    readonly netsuiteInternalId: number;
    readonly participantPortalChoice: number;
    readonly proxyCompanyId: number;
    readonly proxyEquityholderId: number;
    readonly publiclyTradedFlag: boolean;
    readonly readOnlyMenusPerRole: string[];
    readonly roleCount: number;
    readonly roleId: number;
    readonly roleName: string;
    readonly rootDirectory: string;
    readonly securityLevel: number;
    readonly sharePrecision: number;
    readonly showBrokerJurisdiction: boolean;
    readonly showChangePasswordLink: boolean;
    readonly showChat: boolean;
    readonly showClassicExperienceSwitcher: boolean;
    readonly showPIU: false
    readonly suid: string;
    readonly userId: number;
    readonly userName: string;
    readonly version: string;
    readonly foreignExchangeRateEnabled: boolean;
    readonly capTableAnalyticsEnabled: boolean;
    readonly preClearanceEnabled: boolean;
    readonly esppTradeRestrictionsEnabled: boolean;
    readonly exerciseAgreementType: string;
    readonly utxEnabled: boolean;
    readonly enabledFeatures: UserProfileFeatures[];
}
