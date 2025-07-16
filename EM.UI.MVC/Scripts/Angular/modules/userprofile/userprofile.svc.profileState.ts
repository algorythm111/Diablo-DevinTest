class ProfileState {

    private static readonly userProfileLocal = "userProfileLocal";
    private static readonly userSession = "userSession";

    initialized = false;
    initializing = false;
    storage: UserProfileLocalStorage;

    // this service is used to hold the state of the current user
    // this should be extended to hold UI preferences when we implement that

    // must not save sensitive information to local storage!
    //public suid = "";
    //public userName = "";
    //public userId = 0;
    //public userEmail = "";

    public roleId = 0;
    public roleName = "";
    public brokerId = 0;
    public isCapTableAnalyticsCompany = false;
    public companyId = 0;
    public proxyCompanyId = 0;
    public proxyEquityholderId = 0;
    public clientCompanyId = "";
    public companyCount = 0;
    public roleCount = 0;
    public participantPortalChoice = 0;
    public companyName = "";
    public configCompanyName = "";
    public companyDateFormat = ""
    public companyCurrencySettings = null;
    public hasBoxApiKey = false;
    public version = "";
    public securityLevel = 0;
    public isValid = false;
    public lastload = null;
    public accessibleMenus = null;
    public connectorTypes = null;
    public legacyHRPC = false;
    public showBrokerJurisdiction = false;
    public showClassicExperienceSwitcher = false;
    public refreshTimestamp = "";
    public showChangePasswordLink = false;
    public readOnlyMenusPerRole = null;
    public deuPrecision;
    public hideEqhCode;
    public companyCity = "";
    public companyState = "";
    public certentEmployee = false;
    public certentSupport = false;
    public showChat = false;
    public defaultSchema = "";
    public publiclyTradedFlag = false;
    public netsuiteInternalId = 0;
    public channelPartnerId = 0;
    public hideInteractive = 'N';
    public hideInteractiveV1 = 'N';
    public enableLongShares = false;
    public enableSeedCapital = false;
    public enableTotango = false;
    public enablePGV = false;
    public sharePrecision = 0;
    public brokerPartner = null;
    public enableAuditUI = false;
    public showPIU = false;
    public foreignExchangeRateEnabled = false;
    public enhancedAccountingEnabled = false;
    public mergingAndAcquisationEnabled = false;
    public grantTransfersEnabled = false;
    public capTableAnalyticsEnabled = false;
    public esppTradeRestrictionsEnabled = false;
    public preClearanceEnabled = false;
    public dividendProcessingNextgenEnabled = false;
    public enableStatisticalVolatality = false;
    public exerciseAgreementType = "";
    public utxEnabled = false;
    public onBoardingEnabled = false;
    public fasOrIrsfExpenseRewrite = false;
    public enabledFeatures = [];
    public enableDocumentManagement = false;
    public setFMVWithDBJob = false;
    public enableRetirementEligibilityRule = false;
    public enabledHybridModel = false;
    public enablePeriodEndClose = false;
    public enabledTaxGroup = false;
    public fungibleSharePoolActivityTracking = false;
    public enabledTaxRateDriver = false;
    public maskingRestrictions = [];
    public accessRestrictionConfigurations = null;
    public enableResidualCarryForward = false;
    public esppReleaseDateLabelFlag = false;
    public walkMeUuid = '';
    public compLevelGrantNumGenFlag = false;
    public enableEnhancedTermination = false;
    public enableCustomExpensingDate = false;
    public enableEnhancedIsoAdjustment = false;
    public enhancedFinancialModelling = false;
    public enableBrokerFIXAwardConnection = false;
    public enableUseAlternateOutstandingForTransfers = false;

    private userSession = {} as UserSession;

    static readonly $inject = [
        "userProfileGateway",
        "$sessionStorage",
        "$q",
        "$localStorage",
    ];

    constructor(
        private readonly userProfileGateway: UserProfileGateway,
        private readonly $sessionStorage,
        private readonly $q: IQService,
        private readonly $localStorage,
    ) {
        if (this.$localStorage[ProfileState.userProfileLocal] == null) {
            this.$localStorage[ProfileState.userProfileLocal] = {};
        }
        this.storage = this.$localStorage[ProfileState.userProfileLocal] as UserProfileLocalStorage;
    }

    public get isReadOnly() {
        if (!this.storage) return false;

        if (this.storage.securityLevel <= 1) return true;

        const ctx = currentContext
            && angular.isFunction(currentContext.get)
            && currentContext.get();

        return ctx
            && angular.isArray(this.storage.readOnlyMenusPerRole)
            && this.storage.readOnlyMenusPerRole.indexOf(ctx) > -1;
    }

    public clear() {
        // must not save sensitive information to local storage!
        //this.suid = "";
        //this.userEmail = "";
        //this.userId = 0;
        //this.userName = "";

        this.roleId = 0;
        this.roleName = "";
        this.companyId = 0;
        this.brokerId = 0;
        this.companyName = "";
        this.configCompanyName = "";
        this.companyDateFormat = "";
        this.companyCurrencySettings = null;
        this.isCapTableAnalyticsCompany = false;
        this.proxyCompanyId = 0;
        this.proxyEquityholderId = 0;
        this.clientCompanyId = "";
        this.companyCount = 0;
        this.roleCount = 0;
        this.participantPortalChoice = 0;
        this.hasBoxApiKey = null;
        this.version = "";
        this.securityLevel = 0;
        this.isValid = false;
        this.lastload = null;
        this.accessibleMenus = null;
        this.connectorTypes = null;
        this.legacyHRPC = false;
        this.showBrokerJurisdiction = false;
        this.showClassicExperienceSwitcher = false;
        this.refreshTimestamp = "";
        this.showChangePasswordLink = false;
        this.readOnlyMenusPerRole = null;
        this.companyCity = "";
        this.companyState = "";
        this.certentEmployee = false;
        this.defaultSchema = "";
        this.publiclyTradedFlag = false;
        this.showChat = false;
        this.netsuiteInternalId = 0;
        this.channelPartnerId = 0;
        this.enableSeedCapital = false;
        this.enableTotango = false;
        this.enablePGV = false;
        this.certentSupport = false;
        this.sharePrecision = 0;
        this.brokerPartner = null;
        this.enableAuditUI = false;
        this.showPIU = false;
        this.preClearanceEnabled = false;
        this.enableStatisticalVolatality = false;
        this.foreignExchangeRateEnabled = false;
        this.enhancedAccountingEnabled = false;
        this.mergingAndAcquisationEnabled = false;
        this.grantTransfersEnabled = false;
        this.capTableAnalyticsEnabled = false;
        this.esppTradeRestrictionsEnabled = false;
        this.dividendProcessingNextgenEnabled = false;
        this.exerciseAgreementType = "";
        this.utxEnabled = false;
        this.onBoardingEnabled = false;
        this.fasOrIrsfExpenseRewrite = false;
        this.enableDocumentManagement = false;
        this.setFMVWithDBJob = false;
        this.enableRetirementEligibilityRule = false;
        this.enabledHybridModel = false;
        this.enablePeriodEndClose = false;
        this.enabledTaxGroup = false;
        this.fungibleSharePoolActivityTracking = false;
        this.enabledTaxRateDriver = false;
        this.maskingRestrictions = [];
        this.accessRestrictionConfigurations = null;
        this.enableResidualCarryForward = false;
        this.esppReleaseDateLabelFlag = false;
        this.walkMeUuid = '';
        this.compLevelGrantNumGenFlag = false;
        this.enableEnhancedTermination = false;
        this.enableCustomExpensingDate = false;
        this.enableEnhancedIsoAdjustment = false;
        this.enhancedFinancialModelling = false;
        this.enableBrokerFIXAwardConnection = false;
        this.enableUseAlternateOutstandingForTransfers = false;
    }

    public reload(forceReload: boolean) {
        const defer = this.$q.defer();
        this.initializing = true;
        let mustFetch = false;

        if (this.storage["isValid"] && !forceReload) {
            const lastLoad = new Date(this.storage["lastload"]);
            const lastLoadMs = lastLoad.getTime(); // gets time in milliseconds since 1/1/1970
            const nowDate = new Date();
            const nowDateMs = nowDate.getTime();
            if (lastLoadMs + 7200000 < nowDateMs) {
                // more than 2 hours has passed. reload!
                mustFetch = true;
            } else {
                this.loadStateFromCache();
                this.initializing = false;
                this.initialized = true;
                defer.resolve(true);
            }
        } else {
            mustFetch = true;
        }

        if (mustFetch || forceReload) {
            const actualPromise = this.userProfileGateway.getCurrentProfile();
            actualPromise.then(result => {
                this.userSession.loginId = result.userName;
                this.userSession.suid = result.suid;
                this.userSession.userEmail = result.userEmail;
                this.userSession.userId = result.userId;

                // must not save sensitive information to local storage!
                //this.suid = result.suid;
                //this.userEmail = result.userEmail;
                //this.userId = result.userId;
                //this.userName = result.userName;

                this.roleId = result.roleId;
                this.roleName = result.roleName;
                this.brokerId = result.brokerId;
                this.companyId = result.company.id;
                this.companyName = result.company.companyName;
                this.configCompanyName = result.configCompanyName;
                this.companyDateFormat = result.company.dateFormat;
                this.companyCurrencySettings = result.company.currencySettings;
                this.isCapTableAnalyticsCompany = result.company.isCapTableAnalyticsCompany;
                this.proxyCompanyId = result.proxyCompanyId;
                this.proxyEquityholderId = result.proxyEquityholderId;
                this.hasBoxApiKey = result.company.hasBoxApiKey;
                this.participantPortalChoice = result.company.participantPortalChoice;
                this.clientCompanyId = result.company.clientCompanyId;
                this.companyCount = result.companyCount;
                this.roleCount = result.roleCount;
                this.version = result.version;
                this.securityLevel = result.securityLevel;
                this.accessibleMenus = result.accessibleMenus;
                this.connectorTypes = result.company.connectorTypes;
                this.legacyHRPC = result.company.legacyHRPC;
                this.showBrokerJurisdiction = result.company.showBrokerJurisdiction;
                this.showClassicExperienceSwitcher = result.showClassicExperienceSwitcher;
                this.refreshTimestamp = !!result.refreshTimestamp ? new Date(Date.parse(result.refreshTimestamp)).toLocaleString() : '';
                this.showChangePasswordLink = result.showChangePasswordLink;
                this.readOnlyMenusPerRole = result.readonlyMenusForRole;
                this.deuPrecision = result.company.deuPrecision;
                this.hideEqhCode = result.company.hideEquityholderCode;
                this.certentEmployee = result.certentEmployee;
                this.defaultSchema = result.defaultSchema;
                this.publiclyTradedFlag = result.company.publiclyTradedFlag;
                this.channelPartnerId = result.company.channelPartnerId;
                this.showChat = result.company.showChat;
                this.netsuiteInternalId = result.company.netsuiteInternalId;
                this.enableSeedCapital = result.enableSeedCapital;
                this.enableTotango = result.enableTotango;
                this.enablePGV = result.company.enablePGV;
                this.sharePrecision = result.sharePrecision;
                if (result.company.companyAddress) {
                    this.companyCity = result.company.companyAddress.city;
                    this.companyState = result.company.companyAddress.state;
                }
                this.$localStorage.companyDateFormat = result.company.dateFormat;
                this.hideInteractive = result.company.hideInteractive;
                this.hideInteractiveV1 = result.company.hideInteractiveV1;
                this.enableLongShares = result.company.enableLongShares;
                this.brokerPartner = result.brokerPartner;
                this.certentSupport = result.certentSupport;
                this.enableAuditUI = result.enableAuditUI;
                this.showPIU = result.showPIU;
                this.preClearanceEnabled = result.preClearanceEnabled;
                this.enableStatisticalVolatality = result.enableStatisticalVolatality;
                this.foreignExchangeRateEnabled = result.foreignExchangeRateEnabled;
                this.enhancedAccountingEnabled = result.enhancedAccountingEnabled;
                this.mergingAndAcquisationEnabled = result.mergingAndAcquisationEnabled;
                this.grantTransfersEnabled = result.grantTransfersEnabled;
                this.capTableAnalyticsEnabled = result.capTableAnalyticsEnabled;
                this.esppTradeRestrictionsEnabled = result.esppTradeRestrictionsEnabled;
                this.dividendProcessingNextgenEnabled = result.dividendProcessingNextgenEnabled;
                this.exerciseAgreementType = result.exerciseAgreementType;
                this.utxEnabled = result.utxEnabled;
                this.onBoardingEnabled = result.onBoardingEnabled;
                this.fasOrIrsfExpenseRewrite = result.fasOrIrsfExpenseRewrite;
                this.enabledFeatures = result.enabledFeatures;
                this.enableDocumentManagement = result.enableDocumentManagement;
                this.setFMVWithDBJob = result.setFMVWithDBJob;
                this.enableRetirementEligibilityRule = result.enableRetirementEligibilityRule;
                this.maskingRestrictions = result.maskingRestrictions;

                let accessRestrictionConfigurations = {
                    maskedGroups: result.accessRestrictionConfigurations.filter(r => r.componentType == "Group" && r.restrictionType == "Mask").map(r => r.id),
                    maskedFields: result.accessRestrictionConfigurations.filter(r => r.componentType == "Field" && r.restrictionType == "Mask").map(r => r.id),
                    readonlyGroups: result.accessRestrictionConfigurations.filter(r => r.componentType == "Group" && r.restrictionType == "Readonly").map(r => r.id),
                    readonlyFields: result.accessRestrictionConfigurations.filter(r => r.componentType == "Field" && r.restrictionType == "Readonly").map(r => r.id)
                };
                this.accessRestrictionConfigurations = accessRestrictionConfigurations;

                this.enabledHybridModel = result.enabledHybridModel;
                this.enablePeriodEndClose = result.enablE_PERIOD_END_CLOSE;
                this.enabledTaxGroup = result.enabledTaxGroup;
                this.fungibleSharePoolActivityTracking = result.fungibleSharePoolActivityTracking;
                this.enhancedFinancialModelling = result.enhancedFinancialModelling;
                this.enabledTaxRateDriver = result.enabledTaxRateDriver;
                this.enableResidualCarryForward = result.company.enableResidualCarryForward;
                this.esppReleaseDateLabelFlag = result.company.esppReleaseDateLabelFlag;
                // TODO Temporary solution for a value to uniquely identify the current logged in user without exposing PII
                this.walkMeUuid = this.getHashCode(result.userId.toString());
                this.compLevelGrantNumGenFlag = result.company.compLevelGrantNumGenFlag;
                this.enableEnhancedTermination = result.enableEnhancedTermination;
                this.enableCustomExpensingDate = result.enableCustomExpensingDate;
                this.enableEnhancedIsoAdjustment = result.enableEnhancedIsoAdjustment;
                this.enableBrokerFIXAwardConnection = result.enableBrokerFIXAwardConnection;
                this.enableUseAlternateOutstandingForTransfers = result.enableUseAlternateOutstandingForTransfers;

                this.saveToCache();
                this.initializing = false;
                this.initialized = true;
                defer.resolve(true);
            });
            actualPromise.catch(err => {
                console.log(err);
                this.initializing = false;
                this.initialized = false;
                defer.reject(err);
            });
        }

        return defer.promise;
    }

    private loadStateFromCache() {
        // must not save sensitive information to local storage!
        //this.suid = this.storage["suid"];
        //this.userEmail = this.storage["userEmail"];
        //this.userId = this.storage["userId"];
        //this.userName = this.storage["userName"];

        this.roleId = this.storage["roleId"];
        this.roleName = this.storage["roleName"];
        this.companyId = this.storage["companyId"];
        this.brokerId = this.storage["brokerId"];
        this.companyName = this.storage["companyName"];
        this.configCompanyName = this.storage["configCompanyName"];
        this.companyDateFormat = this.storage["companyDateFormat"];
        this.companyCurrencySettings = this.storage["companyCurrencySettings"];
        this.isCapTableAnalyticsCompany = this.storage["isCapTableAnalyticsCompany"];
        this.proxyCompanyId = this.storage["proxyCompanyId"];
        this.proxyEquityholderId = this.storage["proxyEquityholderId"];
        this.clientCompanyId = this.storage["clientCompanyId"];
        this.companyCount = this.storage["companyCount"];
        this.roleCount = this.storage["roleCount"];
        this.participantPortalChoice = this.storage["participantPortalChoice"];
        this.hasBoxApiKey = this.storage["hasBoxApiKey"];
        this.version = this.storage["version"];
        this.securityLevel = this.storage["securityLevel"];
        this.showClassicExperienceSwitcher = this.storage["showClassicExperienceSwitcher"];
        this.refreshTimestamp = this.storage["refreshTimestamp"];
        this.showChangePasswordLink = this.storage["showChangePasswordLink"];
        this.readOnlyMenusPerRole = this.storage["readOnlyMenusPerRole"];
        this.deuPrecision = this.storage["deuPrecision"];
        this.hideEqhCode = this.storage["hideEqhCode"];
        this.companyCity = this.storage["companyCity"];
        this.companyState = this.storage["companyState"];
        this.certentEmployee = this.storage["certentEmployee"];
        this.publiclyTradedFlag = this.storage["publiclyTradedFlag"];
        this.showChat = this.storage["showChat"];
        this.defaultSchema = this.storage["defaultSchema"];
        this.netsuiteInternalId = this.storage["netsuiteInternalId"];
        this.channelPartnerId = this.storage["channelPartnerId"];
        this.hideInteractive = this.storage["hideInteractive"];
        this.hideInteractiveV1 = this.storage["hideInteractiveV1"];
        this.enableLongShares = this.storage["enableLongShares"];
        this.enableSeedCapital = this.storage["enableSeedCapital"];
        this.enableTotango = this.storage["enableTotango"];
        this.enablePGV = this.storage["enablePGV"];
        this.sharePrecision = this.storage["sharePrecision"];
        this.brokerPartner = this.storage["brokerPartner"];
        this.certentSupport = this.storage["certentSupport"];
        this.enableAuditUI = this.storage["enableAuditUI"];
        this.showPIU = this.storage["showPIU"];
        this.preClearanceEnabled = this.storage["preClearanceEnabled"];
        this.enableStatisticalVolatality = this.storage["enableStatisticalVolatality"];
        this.foreignExchangeRateEnabled = this.storage["foreignExchangeRateEnabled"];
        this.enhancedAccountingEnabled = this.storage["enhancedAccountingEnabled"];
        this.mergingAndAcquisationEnabled = this.storage["mergingAndAcquisationEnabled"];
        this.grantTransfersEnabled = this.storage["grantTransfersEnabled"];
        this.capTableAnalyticsEnabled = this.storage["capTableAnalyticsEnabled"];
        this.esppTradeRestrictionsEnabled = this.storage["esppTradeRestrictionsEnabled"];
        this.dividendProcessingNextgenEnabled = this.storage["dividendProcessingNextgenEnabled"];
        this.exerciseAgreementType = this.storage["exerciseAgreementType"];
        this.utxEnabled = this.storage["utxEnabled"];
        this.onBoardingEnabled = this.storage["onBoardingEnabled"];
        this.fasOrIrsfExpenseRewrite = this.storage["fasOrIrsfExpenseRewrite"];
        this.enabledFeatures = this.storage["enabledFeatures"];
        this.enableDocumentManagement = this.storage["enableDocumentManagement"];
        this.setFMVWithDBJob = this.storage["setFMVWithDBJob"];
        this.enableRetirementEligibilityRule = this.storage["enableRetirementEligibilityRule"];
        this.enabledHybridModel = this.storage["enabledHybridModel"];
        this.enablePeriodEndClose = this.storage["enablePeriodEndClose"];
        this.enabledTaxGroup = this.storage["enabledTaxGroup"];
        this.fungibleSharePoolActivityTracking= this.storage["fungibleSharePoolActivityTracking"];
        this.enabledTaxRateDriver = this.storage["enabledTaxRateDriver"];
        this.enableResidualCarryForward = this.storage["enableResidualCarryForward"];
        this.esppReleaseDateLabelFlag = this.storage["esppReleaseDateLabelFlag"];
        this.walkMeUuid = this.storage["walkMeUuid"];
        this.compLevelGrantNumGenFlag = this.storage["compLevelGrantNumGenFlag"];
        this.enableEnhancedTermination = this.storage["enableEnhancedTermination"];
        this.enableCustomExpensingDate = this.storage["enableCustomExpensingDate"];
        this.enableEnhancedIsoAdjustment = this.storage["enableEnhancedIsoAdjustment"];
        this.enhancedFinancialModelling = this.storage["enhancedFinancialModelling"];
        this.enableBrokerFIXAwardConnection = this.storage["enableBrokerFIXAwardConnection"];
        this.enableUseAlternateOutstandingForTransfers = this.storage["enableUseAlternateOutstandingForTransfers"]
    }

    public saveToCache() {
        this.encodeUserSession(this.userSession);

        // must not save sensitive information to local storage!
        //this.storage["suid"] = this.suid;
        //this.storage["userEmail"] = this.userEmail;
        //this.storage["userId"] = this.userId;
        //this.storage["userName"] = this.userName;

        this.storage["roleId"] = this.roleId;
        this.storage["roleName"] = this.roleName;
        this.storage["companyId"] = this.companyId;
        this.storage["brokerId"] = this.brokerId;
        this.storage["companyName"] = this.companyName;
        this.storage["configCompanyName"] = this.configCompanyName;
        this.storage["companyDateFormat"] = this.companyDateFormat;
        this.storage["companyCurrencySettings"] = this.companyCurrencySettings;
        this.storage["isCapTableAnalyticsCompany"] = this.isCapTableAnalyticsCompany;
        this.storage["proxyCompanyId"] = this.proxyCompanyId;
        this.storage["proxyEquityholderId"] = this.proxyEquityholderId;
        this.storage["clientCompanyId"] = String(this.clientCompanyId);
        this.storage["companyCount"] = this.companyCount;
        this.storage["roleCount"] = this.roleCount;
        this.storage["participantPortalChoice"] = this.participantPortalChoice;
        this.storage["hasBoxApiKey"] = this.hasBoxApiKey;
        this.storage["version"] = this.version;
        this.storage["securityLevel"] = this.securityLevel;
        this.storage["accessibleMenus"] = this.accessibleMenus;
        this.storage["isValid"] = true;
        this.storage["lastload"] = new Date().toUTCString();
        this.storage["connectorTypes"] = this.connectorTypes;
        this.storage["legacyHRPC"] = this.legacyHRPC;
        this.storage["showBrokerJurisdiction"] = this.showBrokerJurisdiction;
        this.storage["showClassicExperienceSwitcher"] = this.showClassicExperienceSwitcher;
        this.storage["refreshTimestamp"] = this.refreshTimestamp;
        this.storage["showChangePasswordLink"] = this.showChangePasswordLink;
        this.storage["readOnlyMenusPerRole"] = this.readOnlyMenusPerRole;
        this.storage["deuPrecision"] = this.deuPrecision;
        this.storage["hideEqhCode"] = this.hideEqhCode;
        this.storage["companyCity"] = this.companyCity;
        this.storage["companyState"] = this.companyState;
        this.storage["certentEmployee"] = this.certentEmployee;
        this.storage["publiclyTradedFlag"] = this.publiclyTradedFlag;
        this.storage["showChat"] = this.showChat;
        this.storage["defaultSchema"] = this.defaultSchema;
        this.storage["netsuiteInternalId"] = this.netsuiteInternalId;
        this.storage["channelPartnerId"] = this.channelPartnerId;
        this.storage["hideInteractive"] = this.hideInteractive;
        this.storage["hideInteractiveV1"] = this.hideInteractiveV1;
        this.storage["enableLongShares"] = this.enableLongShares;
        this.storage["enableSeedCapital"] = this.enableSeedCapital;
        this.storage["enableTotango"] = this.enableTotango;
        this.storage["enablePGV"] = this.enablePGV;
        this.storage["sharePrecision"] = this.sharePrecision;
        this.storage["brokerPartner"] = this.brokerPartner;
        this.storage["certentSupport"] = this.certentSupport;
        this.storage["enableAuditUI"] = this.enableAuditUI;
        this.storage["showPIU"] = this.showPIU;
        this.storage["preClearanceEnabled"] = this.preClearanceEnabled;
        this.storage["enableStatisticalVolatality"] = this.enableStatisticalVolatality;
        this.storage["foreignExchangeRateEnabled"] = this.foreignExchangeRateEnabled;
        this.storage["enhancedAccountingEnabled"] = this.enhancedAccountingEnabled;
        this.storage["mergingAndAcquisationEnabled"] = this.mergingAndAcquisationEnabled;
        this.storage["grantTransfersEnabled"] = this.grantTransfersEnabled;
        this.storage["capTableAnalyticsEnabled"] = this.capTableAnalyticsEnabled;
        this.storage["esppTradeRestrictionsEnabled"] = this.esppTradeRestrictionsEnabled;
        this.storage["dividendProcessingNextgenEnabled"] = this.dividendProcessingNextgenEnabled;
        this.storage["exerciseAgreementType"] = this.exerciseAgreementType;
        this.storage["utxEnabled"] = this.utxEnabled;
        this.storage["onBoardingEnabled"] = this.onBoardingEnabled;
        this.storage["fasOrIrsfExpenseRewrite"] = this.fasOrIrsfExpenseRewrite;
        this.storage["enabledFeatures"] = this.enabledFeatures;
        this.storage["enableDocumentManagement"] = this.enableDocumentManagement;
        this.storage["setFMVWithDBJob"] = this.setFMVWithDBJob;
        this.storage["enableRetirementEligibilityRule"] = this.enableRetirementEligibilityRule;
        this.storage["maskingRestrictions"] = this.maskingRestrictions;
        this.storage["accessRestrictionConfigurations"] = this.accessRestrictionConfigurations;
        this.storage["enabledHybridModel"] = this.enabledHybridModel;
        this.storage["enablePeriodEndClose"] = this.enablePeriodEndClose;
        this.storage["enabledTaxGroup"] = this.enabledTaxGroup;
        this.storage["fungibleSharePoolActivityTracking"] = this.fungibleSharePoolActivityTracking;
        this.storage["enabledTaxRateDriver"] = this.enabledTaxRateDriver;
        this.storage["enableResidualCarryForward"] = this.enableResidualCarryForward;
        this.storage["esppReleaseDateLabelFlag"] = this.esppReleaseDateLabelFlag;
        this.storage["walkMeUuid"] = this.walkMeUuid;
        this.storage["compLevelGrantNumGenFlag"] = this.compLevelGrantNumGenFlag;
        this.storage["enableEnhancedTermination"] = this.enableEnhancedTermination;
        this.storage["enableCustomExpensingDate"] = this.enableCustomExpensingDate;
        this.storage["enableEnhancedIsoAdjustment"] = this.enableEnhancedIsoAdjustment;
        this.storage["enhancedFinancialModelling"] = this.enhancedFinancialModelling;
        this.storage["enableBrokerFIXAwardConnection"] = this.enableBrokerFIXAwardConnection;
        this.storage["enableUseAlternateOutstandingForTransfers"] = this.enableUseAlternateOutstandingForTransfers;
    }

    public getUserSession() {
        const deferred = this.$q.defer<UserSession>();
        const userSession = this.decodeUserSession();
        if (userSession) {
            deferred.resolve(userSession);
        } else {
            this.reload(true).then(x => {
                const userSession = this.decodeUserSession();
                if (userSession) deferred.resolve(userSession);
                else deferred.reject();
            }).catch(x => {
                deferred.reject();
            });
        }

        return deferred.promise;
    }

    public clearUserSession() {
        delete this.$sessionStorage[ProfileState.userSession];
    }

    private encodeUserSession(userSession: UserSession) {
        const json = angular.toJson(userSession);
        this.$sessionStorage[ProfileState.userSession] = window.btoa(unescape(encodeURIComponent(json)));
    }

    private decodeUserSession() {
        const json = this.$sessionStorage[ProfileState.userSession];
        if (json) {
            return angular.fromJson(decodeURIComponent(escape(window.atob(json)))) as UserSession
        }
        return null;
    }

    /**
     * Simple hashing function that is mean to temporarily provide a unique
     * value based on the currently logged in user.
     */
    private getHashCode(value: string): string {
        if (typeof value !== 'string' || value.length === 0) {
            return '0';
        }

        let hash = 0;

        for (let index = 0; index < value.length; ++index) {
            const char = value.charCodeAt(index);
            hash = Number(((hash << 13) - hash) + char);
        }

        return `${hash}`;
    }
}

angular.module("userprofile").service("profileState", ProfileState);