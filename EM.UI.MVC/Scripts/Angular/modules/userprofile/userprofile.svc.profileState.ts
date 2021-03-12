(function () {
    angular.module("userprofile").service("profileState", svcFn);

    svcFn.$inject = ["gatewaySvc", "$q", "$localStorage"];
    function svcFn(gatewaySvc, $q, $localStorage) {
        const me = this;
        me.initialized = false;
        me.initializing = false;
        if ($localStorage["userProfileLocal"] === undefined || $localStorage["userProfileLocal"] === null) {
            $localStorage["userProfileLocal"] = {};
        }
        me.storage = $localStorage["userProfileLocal"] as UserProfileLocalStorage;

        // this service is used to hold the state of the current user
        // this should be extended to hold UI preferences when we implement that
        me.userName = "";
        me.userId = 0;
        me.roleId = 0;
        me.roleName = "";
        me.brokerId = 0;
        me.isCapTableAnalyticsCompany = false;
        me.companyId = 0;
        me.proxyCompanyId = 0;
        me.proxyEquityholderId = 0;
        me.clientCompanyId = 0;
        me.companyCount = 0;
        me.roleCount = 0;
        me.participantPortalChoice = 0;
        me.suid = "";
        me.companyName = "";
        me.configCompanyName = "";
        me.userEmail = "";
        me.hasBoxApiKey = false;
        me.rootDirectory = ""; //<- get
        me.version = "";
        me.securityLevel = 0;
        me.companyCity = "";
        me.companyState = "";
        me.certentEmployee = false;
        me.certentSupport = false;
        me.showChangePasswordLink = false;
        me.showChat = false;
        me.defaultSchema = "";
        me.publiclyTradedFlag = false;
        me.netsuiteInternalId = "";
        me.channelPartnerId = 0;
        me.hideInteractive = 'N';
        me.hideInteractiveV1 = 'N';
        me.enableLongShares = 'N';
        me.enablePendo = true;
        me.enableSeedCapital = false;
        me.enableTotango = false;
        me.enablePGV = false;
        me.sharePrecision = 0;
        me.brokerPartner = null;
        me.enableAuditUI = false;
        me.showPIU = false;
        me.foreignExchangeRateEnabled = false;
        me.capTableAnalyticsEnabled = false;
        me.esppTradeRestrictionsEnabled = false;
        me.preClearanceEnabled = false;
        me.exerciseAgreementType = "";
        me.utxEnabled = false;
        me.onBoardingEnabled = false;
        me.enabledFeatures = [];

        me.clear = function () {
            me.userName = "";
            me.userId = 0;
            me.roleId = 0;
            me.roleName = "";
            me.companyId = 0;
            me.brokerId = 0;
            me.companyName = "";
            me.configCompanyName = "";
            me.companyDateFormat = "";
            me.isCapTableAnalyticsCompany = false;
            me.proxyCompanyId = 0;
            me.proxyEquityholderId = 0;
            me.clientCompanyId = 0;
            me.companyCount = 0;
            me.roleCount = 0;
            me.suid = "";
            me.participantPortalChoice = 0;
            me.rootDirectory = "";
            me.hasBoxApiKey = null;
            me.version = "";
            me.userEmail = "";
            me.securityLevel = 0;
            me.isValid = false;
            me.lastload = null;
            me.accessibleMenus = null;
            me.connectorTypes = null;
            me.legacyHRPC = false;
            me.showBrokerJurisdiction = false;
            me.showClassicExperienceSwitcher = false;
            me.showChangePasswordLink = false;
            me.readOnlyMenusPerRole = null;
            me.companyCity = "";
            me.companyState = "";
            me.certentEmployee = false;
            me.defaultSchema = "";
            me.publiclyTradedFlag = false;
            me.showChat = false;
            me.netsuiteInternalId = "";
            me.channelPartnerId = 0;
            me.enablePendo = true;
            me.enableSeedCapital = false;
            me.enableTotango = false;
            me.enablePGV = false;
            me.certentSupport = false;
            me.sharePrecision = 0;
            me.brokerPartner = null;
            me.enableAuditUI = false;
            me.showPIU = false;
            me.preClearanceEnabled = false;
            me.enableStatisticalVolatality = false;
            me.foreignExchangeRateEnabled = false;
            me.capTableAnalyticsEnabled = false;
            me.esppTradeRestrictionsEnabled = false;
            me.exerciseAgreementType = "";
            me.utxEnabled = false;
            me.onBoardingEnabled = false;
        }

        me.reload = function (forceReload) {
            const defer = $q.defer();
            me.initializing = true;
            let mustFetch = false;

            if (me.storage["isValid"] && !forceReload) {
                const lastLoad = new Date(me.storage["lastload"]);
                const lastLoadMs = lastLoad.getTime(); // gets time in milliseconds since 1/1/1970
                const nowDate = new Date();
                const nowDateMs = nowDate.getTime();
                if (lastLoadMs + 7200000 < nowDateMs) {
                    // more than 2 hours has passed. reload!
                    mustFetch = true;
                } else {
                    loadStateFromCache();
                    me.initializing = false;
                    me.initialized = true;
                    defer.resolve(true);
                }
            } else {
                mustFetch = true;
            }

            if (mustFetch || forceReload) {
                const profileResource = gatewaySvc.createResource("/EM/api/account/profile");
                const actualPromise = profileResource.query().$promise;
                actualPromise.then(function (result) {
                    me.userName = result.userName;
                    me.userId = result.userId;
                    me.userEmail = result.userEmail;
                    me.roleId = result.roleId;
                    me.roleName = result.roleName;
                    me.brokerId = result.brokerId;
                    me.companyId = result.company.id;
                    me.companyName = result.company.companyName;
                    me.configCompanyName = result.configCompanyName;
                    me.companyDateFormat = result.company.dateFormat;
                    me.isCapTableAnalyticsCompany = result.company.isCapTableAnalyticsCompany;
                    me.proxyCompanyId = result.proxyCompanyId;
                    me.proxyEquityholderId = result.proxyEquityholderId;
                    me.suid = result.suid;
                    me.hasBoxApiKey = result.company.hasBoxApiKey;
                    me.participantPortalChoice = result.company.participantPortalChoice;
                    me.rootDirectory = result.rootDirectory;
                    me.clientCompanyId = result.company.clientCompanyId;
                    me.companyCount = result.companyCount;
                    me.roleCount = result.roleCount;
                    me.version = result.version;
                    me.securityLevel = result.securityLevel;
                    me.accessibleMenus = result.accessibleMenus;
                    me.connectorTypes = result.company.connectorTypes;
                    me.legacyHRPC = result.company.legacyHRPC;
                    me.showBrokerJurisdiction = result.company.showBrokerJurisdiction;
                    me.showClassicExperienceSwitcher = result.showClassicExperienceSwitcher;
                    me.showChangePasswordLink = result.showChangePasswordLink;
                    me.readOnlyMenusPerRole = result.readonlyMenusForRole;
                    me.deuPrecision = result.company.deuPrecision;
                    me.hideEqhCode = result.company.hideEquityholderCode;
                    me.certentEmployee = result.certentEmployee;
                    me.defaultSchema = result.defaultSchema;
                    me.publiclyTradedFlag = result.company.publiclyTradedFlag;
                    me.channelPartnerId = result.company.channelPartnerId;
                    me.showChat = result.company.showChat;
                    me.netsuiteInternalId = result.company.netsuiteInternalId;
                    me.enablePendo = result.enablePendo;
                    me.enableSeedCapital = result.enableSeedCapital;
                    me.enableTotango = result.enableTotango;
                    me.enablePGV = result.company.enablePGV;
                    me.sharePrecision = result.sharePrecision;
                    if (result.company.companyAddress) {
                        me.companyCity = result.company.companyAddress.city;
                        me.companyState = result.company.companyAddress.state;
                    }
                    $localStorage.companyDateFormat = result.company.dateFormat;
                    me.hideInteractive = result.company.hideInteractive;
                    me.hideInteractiveV1 = result.company.hideInteractiveV1;
                    me.enableLongShares = result.company.enableLongShares;
                    me.brokerPartner = result.brokerPartner;
                    me.certentSupport = result.certentSupport;
                    me.enableAuditUI = result.enableAuditUI;
                    me.showPIU = result.showPIU;
                    me.preClearanceEnabled = result.preClearanceEnabled;
                    me.enableStatisticalVolatality = result.enableStatisticalVolatality;
                    me.foreignExchangeRateEnabled = result.foreignExchangeRateEnabled;
                    me.capTableAnalyticsEnabled = result.capTableAnalyticsEnabled;
                    me.esppTradeRestrictionsEnabled = result.esppTradeRestrictionsEnabled;
                    me.exerciseAgreementType = result.exerciseAgreementType;
                    me.utxEnabled = result.utxEnabled;
                    me.onBoardingEnabled = result.onBoardingEnabled;
                    me.enabledFeatures = result.enabledFeatures;
                    saveToCache();
                    me.initializing = false;
                    me.initialized = true;
                    defer.resolve(true);
                });
                actualPromise.catch(function (err) {
                    console.log(err);
                    me.initializing = false;
                    me.initialized = false;
                    defer.reject(err);
                });
            }

            return defer.promise;
        }

        function loadStateFromCache() {
            me.userName = me.storage["userName"];
            me.userId = me.storage["userId"];
            me.roleId = me.storage["roleId"];
            me.roleName = me.storage["roleName"];
            me.companyId = me.storage["companyId"];
            me.brokerId = me.storage["brokerId"];
            me.companyName = me.storage["companyName"];
            me.configCompanyName = me.storage["configCompanyName"];
            me.userEmail = me.storage["userEmail"];
            me.companyDateFormat = me.storage["companyDateFormat"];
            me.isCapTableAnalyticsCompany = me.storage["isCapTableAnalyticsCompany"];
            me.proxyCompanyId = me.storage["proxyCompanyId"];
            me.proxyEquityholderId = me.storage["proxyEquityholderId"];
            me.clientCompanyId = me.storage["clientCompanyId"];
            me.companyCount = me.storage["companyCount"];
            me.roleCount = me.storage["roleCount"];
            me.suid = me.storage["suid"];
            me.participantPortalChoice = me.storage["participantPortalChoice"];
            me.rootDirectory = me.storage["rootDirectory"];
            me.hasBoxApiKey = me.storage["hasBoxApiKey"];
            me.version = me.storage["version"];
            me.securityLevel = me.storage["securityLevel"];
            me.showClassicExperienceSwitcher = me.storage["showClassicExperienceSwitcher"];
            me.showChangePasswordLink = me.storage["showChangePasswordLink"];
            me.readOnlyMenusPerRole = me.storage["readOnlyMenusPerRole"];
            me.deuPrecision = me.storage["deuPrecision"];
            me.hideEqhCode = me.storage["hideEqhCode"];
            me.companyCity = me.storage["companyCity"];
            me.companyState = me.storage["companyState"];
            me.certentEmployee = me.storage["certentEmployee"];
            me.publiclyTradedFlag = me.storage["publiclyTradedFlag"];
            me.showChat = me.storage["showChat"];
            me.defaultSchema = me.storage["defaultSchema"];
            me.netsuiteInternalId = me.storage["netsuiteInternalId"];
            me.channelPartnerId = me.storage["channelPartnerId"];
            me.hideInteractive = me.storage["hideInteractive"];
            me.hideInteractiveV1 = me.storage["hideInteractiveV1"];
            me.enableLongShares = me.storage["enableLongShares"];
            me.enablePendo = me.storage["enablePendo"];
            me.enableSeedCapital = me.storage["enableSeedCapital"];
            me.enableTotango = me.storage["enableTotango"];
            me.enablePGV = me.storage["enablePGV"];
            me.sharePrecision = me.storage["sharePrecision"];
            me.brokerPartner = me.storage["brokerPartner"];
            me.certentSupport = me.storage["certentSupport"];
            me.enableAuditUI = me.storage["enableAuditUI"];
            me.showPIU = me.storage["showPIU"];
            me.preClearanceEnabled = me.storage["preClearanceEnabled"];
            me.enableStatisticalVolatality = me.storage["enableStatisticalVolatality"];
            me.foreignExchangeRateEnabled = me.storage["foreignExchangeRateEnabled"];
            me.capTableAnalyticsEnabled = me.storage["capTableAnalyticsEnabled"];
            me.esppTradeRestrictionsEnabled = me.storage["esppTradeRestrictionsEnabled"];
            me.exerciseAgreementType = me.storage["exerciseAgreementType"];
            me.utxEnabled = me.storage["utxEnabled"];
            me.onBoardingEnabled = me.storage["onBoardingEnabled"];
            me.enabledFeatures = me.storage["enabledFeatures"];
        }

        function saveToCache() {
            me.storage["userName"] = me.userName;
            me.storage["userEmail"] = me.userEmail;
            me.storage["userId"] = me.userId;
            me.storage["roleId"] = me.roleId;
            me.storage["roleName"] = me.roleName;
            me.storage["companyId"] = me.companyId;
            me.storage["brokerId"] = me.brokerId;
            me.storage["companyName"] = me.companyName;
            me.storage["configCompanyName"] = me.configCompanyName;
            me.storage["companyDateFormat"] = me.companyDateFormat;
            me.storage["isCapTableAnalyticsCompany"] = me.isCapTableAnalyticsCompany;
            me.storage["proxyCompanyId"] = me.proxyCompanyId;
            me.storage["proxyEquityholderId"] = me.proxyEquityholderId;
            me.storage["clientCompanyId"] = me.clientCompanyId;
            me.storage["companyCount"] = me.companyCount;
            me.storage["roleCount"] = me.roleCount;
            me.storage["suid"] = me.suid;
            me.storage["participantPortalChoice"] = me.participantPortalChoice;
            me.storage["rootDirectory"] = me.rootDirectory;
            me.storage["hasBoxApiKey"] = me.hasBoxApiKey;
            me.storage["version"] = me.version;
            me.storage["securityLevel"] = me.securityLevel;
            me.storage["accessibleMenus"] = me.accessibleMenus;
            me.storage["isValid"] = true;
            me.storage["lastload"] = new Date().toUTCString();
            me.storage["connectorTypes"] = me.connectorTypes;
            me.storage["legacyHRPC"] = me.legacyHRPC;
            me.storage["showBrokerJurisdiction"] = me.showBrokerJurisdiction;
            me.storage["showClassicExperienceSwitcher"] = me.showClassicExperienceSwitcher;
            me.storage["showChangePasswordLink"] = me.showChangePasswordLink;
            me.storage["readOnlyMenusPerRole"] = me.readOnlyMenusPerRole;
            me.storage["deuPrecision"] = me.deuPrecision;
            me.storage["hideEqhCode"] = me.hideEqhCode;
            me.storage["companyCity"] = me.companyCity;
            me.storage["companyState"] = me.companyState;
            me.storage["certentEmployee"] = me.certentEmployee;
            me.storage["publiclyTradedFlag"] = me.publiclyTradedFlag;
            me.storage["showChat"] = me.showChat;
            me.storage["defaultSchema"] = me.defaultSchema;
            me.storage["netsuiteInternalId"] = me.netsuiteInternalId;
            me.storage["channelPartnerId"] = me.channelPartnerId;
            me.storage["hideInteractive"] = me.hideInteractive;
            me.storage["hideInteractiveV1"] = me.hideInteractiveV1;
            me.storage["enableLongShares"] = me.enableLongShares;
            me.storage["enablePendo"] = me.enablePendo;
            me.storage["enableSeedCapital"] = me.enableSeedCapital;
            me.storage["enableTotango"] = me.enableTotango;
            me.storage["enablePGV"] = me.enablePGV;
            me.storage["sharePrecision"] = me.sharePrecision;
            me.storage["brokerPartner"] = me.brokerPartner;
            me.storage["certentSupport"] = me.certentSupport;
            me.storage["enableAuditUI"] = me.enableAuditUI;
            me.storage["showPIU"] = me.showPIU;
            me.storage["preClearanceEnabled"] = me.preClearanceEnabled;
            me.storage["enableStatisticalVolatality"] = me.enableStatisticalVolatality;
            me.storage["foreignExchangeRateEnabled"] = me.foreignExchangeRateEnabled;
            me.storage["capTableAnalyticsEnabled"] = me.capTableAnalyticsEnabled;
            me.storage["esppTradeRestrictionsEnabled"] = me.esppTradeRestrictionsEnabled;
            me.storage["exerciseAgreementType"] = me.exerciseAgreementType;
            me.storage["utxEnabled"] = me.utxEnabled;
            me.storage["onBoardingEnabled"] = me.onBoardingEnabled;
            me.storage["enabledFeatures"] = me.enabledFeatures;
        }

    }
})();
