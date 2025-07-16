/** EM.DTO.Brokers.BrokerPartnerDTO */
interface BrokerPartner {
    companyId: number;
    companyName: string;
}

/** enum EM.DTO.Users.UserProfileFeatures */
declare type UserProfileFeatures = 'ExerciseAgreementTypeSelection' | 'PlanExercisePackageForTransaction';

interface UserProfileLocalStorage extends Storage, UserProfileDTO {
    companyCity: string;
    companyDateFormat: string;
    companyCurrencySettings: CurrencySettings;
    companyId: number;
    companyName: string;
    companyState: string;
    connectorTypes: string;
    deuPrecision: number;
    enableLongShares: boolean;
    enablePGV: boolean;
    hasBoxApiKey: boolean;
    hideEqhCode: string;
    hideInteractive: string;
    hideInteractiveV1: string;
    isCapTableAnalyticsCompany: boolean;
    isValid: boolean;
    lastload: Date | string;
    legacyHRPC: boolean;
    netsuiteInternalId: number;
    participantPortalChoice: number;
    publiclyTradedFlag: boolean;
    readOnlyMenusPerRole: string[];
    showBrokerJurisdiction: boolean;
    showChat: boolean;
    esppReleaseDateLabelFlag: boolean;
    compLevelGrantNumGenFlag: boolean;
}

/** EM.DTO.Users.UserProfileDTO */
interface UserProfileDTO {
    userName: string; //PII
    userId: number; //PII
    userEmail: string; //PII
    roleId: number;
    roleName: string;
    brokerId: number;
    proxyCompanyId: number;
    proxyEquityholderId: number;
    suid: string; //PII
    company: BasicCompanyDTO;
    configCompanyName: string;
    /** how many companies the user has access to */
    companyCount: number;
    /** how many roles the user has access to */
    roleCount: number;
    version: string;
    securityLevel: number;
    accessibleMenus: string[];
    showClassicExperienceSwitcher: boolean;
    refreshTimestamp: string;
    showChangePasswordLink: boolean;
    readonlyMenusForRole: string[];
    defaultSchema: string;
    certentEmployee: boolean;
    enableSeedCapital: boolean;
    enableTotango: boolean;
    sharePrecision: number;
    brokerPartner: BrokerPartner;
    certentSupport: boolean;
    enableAuditUI: boolean;
    showPIU: boolean;
    enableStatisticalVolatality: boolean;
    foreignExchangeRateEnabled: boolean;
    grantTransfersEnabled: boolean;
    preClearanceEnabled: boolean;
    esppTradeRestrictionsEnabled: boolean;
    capTableAnalyticsEnabled: boolean;
    dividendProcessingNextgenEnabled: boolean;
    exerciseAgreementType: string;
    utxEnabled: boolean;
    onBoardingEnabled: boolean;
    fasOrIrsfExpenseRewrite: boolean;
    enableDocumentManagement: boolean;
    setFMVWithDBJob: boolean;
    enabledFeatures: UserProfileFeatures[];
    enableRetirementEligibilityRule: boolean;
    enabledHybridModel: boolean;
    fungibleSharePoolActivityTracking: boolean
    enablE_PERIOD_END_CLOSE: boolean;
    enabledTaxGroup: boolean;
    enabledTaxRateDriver: boolean;
    enhancedAccountingEnabled: boolean;
    mergingAndAcquisationEnabled: boolean;
    maskingRestrictions: string[];
    accessRestrictionConfigurations: any;
    enableEnhancedTermination: boolean;
    enableCustomExpensingDate: boolean;
    enableEnhancedIsoAdjustment: boolean;
    enhancedFinancialModelling: boolean;
    enableBrokerFIXAwardConnection: boolean;
    enableUseAlternateOutstandingForTransfers: boolean;
}

/** EM.DTO.Companies.BasicCompanyDTO */
interface BasicCompanyDTO {
    id: number;
    companyName: string;
    dateFormat: string;
    clientCompanyId: string;
    participantPortalChoice: number;
    hasBoxApiKey: boolean;
    connectorTypes: string[];
    legacyHRPC: boolean;
    showBrokerJurisdiction: boolean;
    deuPrecision: number;
    companyAddress: Address;
    currencySettings: CurrencySettings;
    channelPartnerId: number;
    hideEquityholderCode: string;
    isCapTableAnalyticsCompany: boolean;
    publiclyTradedFlag: boolean;
    showChat: boolean;
    netsuiteInternalId: number;
    hideInteractive: string;
    hideInteractiveV1: string;
    enablePGV: boolean;
    enableLongShares: boolean;
    enableResidualCarryForward: boolean;
    esppReleaseDateLabelFlag: boolean;
    compLevelGrantNumGenFlag: boolean;
}

/** EM.DTO.Common.AddressDTO */
interface Address {
    id: number;
    addressLine1: string;
    addressLine2: string;
    addressLine3: string;
    addressLine4: string;
    city: string;
    state: string;
    stateCode: string;
    district: string;
    postalCode: string;
    country: string;
    countryCode: string;
    phone: string;
    cellPhone: string;
    fax: string;
    addressType: string;
    asOfDate: Date;
}

interface UserSession {
    loginId: string;
    suid: string;
    userEmail: string;
    userId: number;
}