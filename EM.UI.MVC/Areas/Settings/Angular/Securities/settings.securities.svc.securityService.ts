namespace settings.securities {

    export class SecuritySvc {

        /** Constants used for populating select/option elements that are candidates for
          * moving to /em/api/securities/securityoptions response
          * @deprecated use enums instead
          */
        public static readonly constants = {
            accrualDaysTypes: [
                { id: "0", value: "" },
                { id: "1", value: "360" },
                { id: "2", value: "365" }
            ],
            // these should get moved to db in bs__lookup_value with a bs__lookup_category
            // legacy would need to be changed and existing data changed to the lookup category for all databases
            dividendsAccrualFrequencyTypes: [
                { id: "Annually", value: "Annually" },
                { id: "Semiannually", value: "Semiannually" },
                { id: "Quarterly", value: "Quarterly" },
                { id: "Monthly", value: "Monthly" },
                { id: "Daily", value: "Daily" },
                { id: "N/A", value: "NA" }
            ],
            // these should get moved to db in bs__lookup_value with a bs__lookup_category
            // legacy would need to be changed and existing data changed to the lookup category for all databases
            dividendsPaidUponTypes: [
                { id: "Neither", value: "Neither" },
                { id: "Liquidation", value: "Liquidation" },
                { id: "Conversion", value: "Conversion" },
                { id: "Both", value: "Both" }
            ],
            fractionalSharePayoutMethods: [
                { id: "1", value: "Cash Payout" }
            ],
            interestCalculationFrequencies: [
                { id: "0", value: "" },
                { id: "4", value: "Annually" },
                { id: "1", value: "Monthly" },
                { id: "2", value: "Quarterly" },
                { id: "3", value: "Semi-Annually" }
            ],
            interestPaymentMethods: [
                { id: "0", value: "" },
                { id: "1", value: "Accrued" },
                { id: "2", value: "Paid in Cash" }
            ]
        };
        public validationContext = {
            /** which form are we looking at? */
            activeForm: "General",
            authsharesForm: true,
            blackoutPeriodsForm: true,
            generalForm: true,
            isValid: () => {
                return (this.validationContext.activeForm === "SeedCapital"
                    ? this.validationContext.seedCapitalForm
                    : this.validationContext.generalForm
                    && this.validationContext.authsharesForm
                    && this.validationContext.pricesForm
                    && this.validationContext.splitsForm
                    && this.validationContext.blackoutPeriodsForm
                    && this.validationContext.rightsForm)
                    && (this.securityDetail.securityType.toLowerCase() === "convertible debt"
                        ? this.validationContext.newInterestRateScheduleForm
                        : true);
            },
            newVariableInterestRateForm: true,
            newInterestRateScheduleForm: true,
            /** should the tabs stay an ugly red due to errors? */
            persistTabErrors: false,
            seedCapitalForm: true,
            splitsForm: true,
            rightsForm: true,
            pricesForm: true,
        };

        // data structures of the whole security

        public isInitialized = { initialized: false };
        public securityDetail = {} as ISecurity;
        public securityCurrencyUpdateFlag = true;
        /** we track which security ID we are on */
        public securityId = 0;
        public securityOptions = {} as any;
        private companyCurrencyList = [];
        /** seedCapital is the object containing the model values related to SAFE/Convertible Debt */
        public seedCapital = {} as ISeedCapital;
        public isCreatingNewSecurity = false;
        public capTableAnalyticsEnabled: boolean;
        public VariableInterestRate: any;
        public isProposed = this.$location.search().proposed;

        private securityList = [];
        private sharePrecision: number;
        private accessibleMenus: any;

        /** Injection notation needed for proper minification */
        public static $inject = [
            "$localStorage",
            "$location",
            "$q",
            "$window",
            "gatewaySvc",
            "profileState",
            "roleEnum",
            "securityGatewaySvc",
            "seedCapitalGateway",
            "uiAlertsService",
            "variableInterestRate",
        ];

        constructor(
            private $localStorage: LocalStorageService,
            private $location: ng.ILocationService,
            private $q: ng.IQService,
            private $window: ng.IWindowService,
            private gatewaySvc: GatewayService,
            private profileState: any,
            private roleEnum: RoleEnum,
            private securityGatewaySvc: SecurityGatewaySvc,
            private seedCapitalGateway: SeedCapitalGateway,
            private uiAlertsService: uic.UiAlertsService,
            private variableInterestRate,
        ) {
            this.accessibleMenus = this.getAccessibleMenusFromLocalStorage();
            this.sharePrecision = this.$localStorage.userProfileLocal.sharePrecision;
            this.capTableAnalyticsEnabled = this.$localStorage.userProfileLocal.capTableAnalyticsEnabled
                && this.profileState.storage.roleId === this.roleEnum.Stock_Option_Admin;

            // VariableInterestRate constructor exposed on service object
            this.VariableInterestRate = this.variableInterestRate;
        }

        public get isMulticurrencyEnabled() {
            return this.$localStorage.userProfileLocal.foreignExchangeRateEnabled
                && this.$localStorage.userProfileLocal.companyCurrencySettings.allowMultiCurrency
                && this.$localStorage.userProfileLocal.companyCurrencySettings?.currencies?.length > 0;
        }

        public getSecurityCurencyFromCache() {
            var securityCurency = [];
            if (this.$localStorage.userProfileLocal.companyCurrencySettings?.currencies?.length > 0) {
                securityCurency = this.$localStorage.userProfileLocal.companyCurrencySettings.currencies
                    .map(curr => ({
                        id: curr.isoSymbol,
                        value: `${curr.isoSymbol} (${curr.symbol}) - ${curr.englishName}`
                    }));
            }
            return securityCurency;
        }

        public get isAuthorizedSharesTabAllowed() {
            return this.accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.AUTHORIZEDSHARES") >= 0;
        }

        public get isBlackoutPeriodsTabAllowed() {
            return this.accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.BLACKOUTPERIODS") >= 0;
        }

        public get isGeneralTabAllowed() {
            return this.accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.GENERAL") >= 0;
        }

        public get isPricesTabAllowed() {
            return this.accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.PRICES") >= 0;
        }

        public get isSeedCapitalGeneralTabAllowed() {
            return this.accessibleMenus.indexOf("SETTINGS.SECURITIES.SEEDCAPITAL.GENERAL") >= 0;
        }

        public get isSplitsTabAllowed() {
            return this.accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.SPLITS") >= 0;
        }

        public get isRightsTabAllowed() {
            return this.accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.RIGHTS") >= 0;
        }

        public navigateToSecurityDetails(securityOrSeedCapital: ISecurityOrSeedCapital): void {
            var path = `/em/Settings/Securities/Detail/${securityOrSeedCapital.id}`;
            var query = securityOrSeedCapital.isProposed ? '?proposed=true' : '';

            this.$window.location.href = path + query;
        }

        public formatShareNumber() {
            return 'formatNumberLocale:' + this.sharePrecision;
        }

        /**
         * Standard securities are saved in a different table from seed capital.
         * Do not allow changing an existing standard security to a seed capital or vice versa.
         * @param newTypeSelected
         * @param oldTypeSelected
         */
        public changeSecurityType(newTypeSelected: SecurityType, oldTypeSelected: SecurityType) {
            if (!this.isCreatingNewSecurity) {
                this.uiAlertsService.clearAlerts();
                if (this.isSeedCapitalSecurityType(newTypeSelected) != this.isSeedCapitalSecurityType(oldTypeSelected)) {
                    this.uiAlertsService.clearAndError(null, "These security types are not interchangeable");
                    this.securityDetail.securityType = oldTypeSelected;
                }
            }
        }

        public updateModelConversionPrice() {
            if (this.capTableAnalyticsEnabled) {
                if (this.isProposedEnabled()) {
                    this.seedCapital.conversionPrice = this.seedCapital.modelingConversionPrice;
                } else {
                    if (this.seedCapital.conversionPrice > 0) {
                        this.seedCapital.modelingConversionPrice =
                            parseFloat(this.seedCapital.conversionPrice.toFixed(6));
                    }
                }
            }
        }

        public isSeedCapitalSecurityType(securityType: SecurityType): boolean {
            return securityType == SecurityType.Safe || securityType == SecurityType.ConvertibleDebt;
        }

        public createBlackoutPeriod(blackout, securityId) {
            return this.securityGatewaySvc.createBlackoutPeriod(blackout, securityId);
        }

        public createConvertibleSecurity(seedCapital: ISeedCapital) {
            this.uiAlertsService.clearAlerts();
            return this.seedCapitalGateway.createConvertibleSecurity(seedCapital);
        }

        public createSecurity(security) {
            this.uiAlertsService.clearAlerts();
            // convert JS true false values to DB YN
            security.dividendsPaidNonConvertible = security.dividendsPaidNonConvertible ? "Y" : "N";
            if (security.securityType === SecurityType.PreferredStockConvertible) {
                security.dividendsPaidNonConvertible = "N";
            }
            if (security.securityType === SecurityType.PreferredStockNonConvertible) {
                security.dividendsPaidConvertible = "Neither";
            }

            return this.securityGatewaySvc.createSecurity(security);
        }

        public createSecurityMarketPrice(price) {
            return this.securityGatewaySvc.createSecurityMarketPrice(this.securityId, price);
        }

        public deleteBlackoutPeriod(securityId: number, periodId: number) {
            return this.securityGatewaySvc.deleteBlackoutPeriod(securityId, periodId);
        }

        public deleteSecurity(securityOrSeedCapital: ISecurityOrSeedCapital) {
            if (securityOrSeedCapital.securityType === SecurityType.Safe
                || securityOrSeedCapital.securityType === SecurityType.ConvertibleDebt) {
                return securityOrSeedCapital.isProposed
                    ? this.seedCapitalGateway.deleteProposedSeedCapital(securityOrSeedCapital.id)
                    : this.seedCapitalGateway.deleteSeedCapital(securityOrSeedCapital.id);
            } else {
                return securityOrSeedCapital.isProposed
                    ? this.securityGatewaySvc.deleteProposedSecurity(securityOrSeedCapital.id)
                    : this.securityGatewaySvc.deleteSecurity(securityOrSeedCapital.id);
            }
        }

        /**
         * Convert given proposed security or seed capital to a production (regular) security or seed capital
         * @param securityOrSeedCapital An entity to convert
         */
        public convertProposedSecurity(securityOrSeedCapital: ISecurityOrSeedCapital) {
            if (securityOrSeedCapital.securityType === SecurityType.Safe
                || securityOrSeedCapital.securityType === SecurityType.ConvertibleDebt) {
                return this.seedCapitalGateway.convertProposedSeedCapital(securityOrSeedCapital.id);
            } else {
                return this.securityGatewaySvc.convertProposedSecurity(securityOrSeedCapital.id);
            }
        }

        public deleteSecurityMarketPrice(securityId: number, priceDate) {
            return this.securityGatewaySvc.deleteSecurityMarketPrice(securityId, priceDate);
        }

        /**
         * Returns a promise that, when resolved, contains a combined array of all security
         * objects for the current company (common, preferred, convertible debt, SAFE, etc.)
         */
        public getAllSecuritiesList(roleId: number): IPromise<ISecurityOrSeedCapital[]> {
            var promises = [
                this.securityGatewaySvc.getSecurityListPromise(),
            ] as IPromise<ISecurityOrSeedCapital[]>[];

            // Get non-seed capital security types only if current role is ESPP Plan Admin or ESPP accounting admin
            if (roleId !== this.roleEnum.ESPP_Plan_Admin && roleId !== this.roleEnum.ESPP_ACCOUNTING_ADMIN) {
                promises.push(this.seedCapitalGateway.getSeedCapitalList());
            }

            if (this.capTableAnalyticsEnabled) {
                promises.push(this.securityGatewaySvc.getProposedSecurityListPromise());
                promises.push(this.seedCapitalGateway.getProposedSeedCapitalList());
            }

            var deferred = this.$q.defer() as angular.IDeferred<ISecurityOrSeedCapital[]>;

            this.$q.all(promises)
                .then(results => {
                    var result = results.reduce((a: ISecurityOrSeedCapital[], v) => a.concat(v), []);
                    result.sort((a, b) => a.sequenceNumber - b.sequenceNumber);
                    deferred.resolve(result);
                });

            return deferred.promise;
        }

        public getBlackoutPeriods(securityId: number) {
            return this.securityGatewaySvc.getBlackoutPeriods(securityId);
        }

        public getBlackoutPeriodDetails(securityId: number, periodId: number) {
            return this.securityGatewaySvc.getBlackoutPeriodDetails(securityId, periodId);
        }

        public getSecurityDetail(securityId: number, isProposed: boolean) {
            return isProposed
                ? this.securityGatewaySvc.getProposedSecurityDetailsPromise(securityId)
                : this.securityGatewaySvc.getSecurityDetailsPromise(securityId);
        }

        public getSecurityMarketPrices(securityId: number, page, pageSize, filters, sort) {
            return this.securityGatewaySvc.getSecurityMarketPrices(securityId, page, pageSize, filters, sort);
        }

        public getSecurityOptions() {
            return this.securityGatewaySvc.getSecurityOptions();
        }

        public initializeData(securityId: number) {
            if (this.isInitialized.initialized === true) {
                return;
            }
            this.securityId = securityId;
            this.securityList = [];
            if (securityId === 0) {
                this.loadDefaults();
            } else {
                this.initializeSecurityData(securityId);
            }
        }

        /** load default data for new plans */
        public loadDefaults() {
            if (this.isInitialized.initialized === true) {
                return;
            }

            this.securityId = -1;
            this.securityList = [];
            this.securityDetail = {
                authorizedShares: [],
                blackoutPeriods: [],
                marketPrices: [],
                securityType: "Common Stock",
                stockExchange: {},
                stockSplits: [],
                votingRights: false,
                participation: false,
                liquidationPreference: false,
                redemptionRights: false,
                dividendRights: false,
            } as settings.securities.ISecurity;

            // load seed capital, convertible security/debt/SAFE defaults
            this.loadConvertibleSecurityDefaults(this.seedCapital);
            this.companyCurrencyList = this.getSecurityCurencyFromCache();
            this.initializeSecurityOptions().then(() => {
                this.isInitialized.initialized = true;
            });
        }

        public saveStockSplits(securityId: number, splits) {
            return this.securityGatewaySvc.saveStockSplits(securityId, splits);
        }

        public updateSecurity(security: ISecurity) {
            this.uiAlertsService.clearAlerts();
            // convert JS true false values to DB YN
            security.dividendsPaidNonConvertible = security.dividendsPaidNonConvertible ? "Y" : "N";
            if (security.securityType === SecurityType.PreferredStockConvertible) {
                security.dividendsPaidNonConvertible = "N";
            }
            if (security.securityType === SecurityType.PreferredStockNonConvertible) {
                security.dividendsPaidConvertible = "Neither";
            }
            return this.securityGatewaySvc.updateSecurity(security);
        }

        public validateMarketPrices() {
            const marketPrices = this.securityDetail.marketPrices;
            if (!marketPrices || marketPrices.length === 0) {
                return true;
            }

            const seenDates = new Set<string>();

            const allPricesValid = marketPrices.every(price => {
                if (price.priceDate == null || !(price.priceDate instanceof Date) ||
                    price.highPrice < price.lowPrice || price.highPrice == null ||
                    price.lowPrice == null || price.closePrice == null) {
                    return false;
                }

                const dateString = price.priceDate.toISOString().split('T')[0]; // YYYY-MM-DD part only

                if (seenDates.has(dateString)) {
                    return false; // Date is not unique
                }
                seenDates.add(dateString);

                return true;
            });

            return allPricesValid;
        }

        public updateSecurityMarketPrice(securityId: number, price) {
            return this.securityGatewaySvc.updateSecurityMarketPrice(securityId, price);
        }

        /** synchronizer that will wait for all async promises to resolve */
        private initializeSecurityData(securityId: number) {
            this.isInitialized.initialized = false;

            var isSeedCapital = this.$location.path() === '/SeedCapital';
            var isProposed = this.$location.search().proposed === 'true';

            var promise = isSeedCapital
                ? this.initializeSeedCapitalDetail(securityId, isProposed)
                : this.initializeSecurityDetail(securityId, isProposed);

            this.companyCurrencyList = this.getSecurityCurencyFromCache();
            let deferredValue = this.$q.defer();
            this.$q.all([promise, this.initializeSecurityOptions()])
                .then(result => {
                    deferredValue.resolve(result);
                    this.isInitialized.initialized = true;
                });
            return deferredValue.promise;
        }

        private initializeSecurityDetail(securityId: number, isProposed: boolean) {
            return this.getSecurityDetail(securityId, isProposed)
                .then(result => {
                    if (result.data.dateCreated != null) {
                        result.data.dateCreated = new Date(result.data.dateCreated);
                    }
                    if (result.data.closedDate != null) {
                        result.data.closedDate = new Date(result.data.closedDate);
                    }
                    if (result.data.liquidationPrefBeginDate != null) {
                        result.data.liquidationPrefBeginDate = new Date(result.data.liquidationPrefBeginDate);
                    }
                    if (result.data.liquidationPrefExpirationDate != null) {
                        result.data.liquidationPrefExpirationDate = new Date(result.data.liquidationPrefExpirationDate);
                    }
                    if (result.data.redemptionBeginDate != null) {
                        result.data.redemptionBeginDate = new Date(result.data.redemptionBeginDate);
                    }
                    if (result.data.redemptionExpirationDate != null) {
                        result.data.redemptionExpirationDate = new Date(result.data.redemptionExpirationDate);
                    }
                    if (result.data.dividendStartDate != null) {
                        result.data.dividendStartDate = new Date(result.data.dividendStartDate);
                    }
                    if (result.data.dividendExpirationDate != null) {
                        result.data.dividendExpirationDate = new Date(result.data.dividendExpirationDate);
                    }
                    result.data.authorizedShares.forEach(function (share) {
                        share.authorizationDate = new Date(share.authorizationDate);
                    });
                    result.data.stockSplits.forEach(function (split) {
                        split.splitRecordDate = new Date(split.splitRecordDate);
                        split.approvalDate = new Date(split.approvalDate);
                        split.declarationDate = new Date(split.declarationDate);
                        split.exDate = new Date(split.exDate);
                        split.payableDate = new Date(split.payableDate);
                        if (split.processingEndDate) {
                            split.processingEndDate = new Date(split.processingEndDate);
                        }
                        if (split.processingBeginDate) {
                            split.processingBeginDate = new Date(split.processingBeginDate);
                        }
                    });
                    result.data.liquidationRightsSchedules.forEach(item => {
                        item.startDate = new Date(item.startDate);
                        if (item.expirationDate) item.expirationDate = new Date(item.expirationDate);
                    });
                    result.data.redemptionRightsSchedules.forEach(item => {
                        item.startDate = new Date(item.startDate);
                        if (item.expirationDate) item.expirationDate = new Date(item.expirationDate);
                    });
                    result.data.dividendRightsSchedules.forEach(item => {
                        item.startDate = new Date(item.startDate);
                        if (item.expirationDate) item.expirationDate = new Date(item.expirationDate);
                    });
                    // convert db YN values to JS true false
                    result.data.dividendsPaidNonConvertible =
                        (result.data.dividendsPaidNonConvertible === "Y") ? true : false;
                    // UI needs first letter cap, if in db all lower, convert here. exception: NA is all caps
                    result.data.dividendsPaidConvertible = result.data.dividendsPaidConvertible.capitalize();
                    if (result.data.dividendsAccrualFrequency === "na" ||
                        result.data.dividendsAccrualFrequency === "NA") {
                        result.data.dividendsAccrualFrequency = "NA";
                    } else {
                        result.data.dividendsAccrualFrequency = result.data.dividendsAccrualFrequency.capitalize();
                    }

                    // set db values based on security type selected
                    if (this.securityDetail.securityType === SecurityType.PreferredStockConvertible) {
                        this.securityDetail.dividendsPaidConvertible = this.securityOptions.dividendsPaidUponTypes.map(item => {
                            return item.value;
                        });
                        // set opposite type to "N"
                        this.securityDetail.dividendsPaidNonConvertible = "N";
                    }
                    if (this.securityDetail.securityType === SecurityType.PreferredStockNonConvertible) {
                        this.securityDetail.dividendsPaidNonConvertible =
                            (result.data.dividendsPaidNonConvertible === "Y") ? true : false;
                        // set opposite type to "N"
                        this.securityDetail.dividendsPaidConvertible = "Neither";
                    }
                    this.securityDetail = result.data;
                    this.securityDetail.minConversionPrice = this.securityDetail.securityType === SecurityType.PreferredStockConvertible ? 0.000001 : 0;
                    this.securityDetail.closedDate = this.securityDetail.closedDate === undefined ? this.securityDetail.dateCreated : this.securityDetail.closedDate;
                    this.securityCurrencyUpdateFlag = result.data.stockExchangeCurrency == undefined;
                }).catch(error => {
                    this.uiAlertsService.clearAndError(null, 'Error loading security data');
                });
        }

        private initializeSecurityOptions() {
            return this.getSecurityOptions()
                .then(result => {
                    this.securityOptions.branches = this.gatewaySvc.propToArray(result.branches);
                    this.securityOptions.conversionSecurities = this.gatewaySvc.propToArray(result.conversionSecurities);
                    this.securityOptions.departments = this.gatewaySvc.propToArray(result.departments);
                    this.securityOptions.dividendsAccrualFrequencyTypes = SecuritySvc.constants.dividendsAccrualFrequencyTypes;
                    this.securityOptions.dividendsPaidUponTypes = SecuritySvc.constants.dividendsPaidUponTypes;
                    this.securityOptions.experienceGroups = this.gatewaySvc.propToArray(result.experienceGroups);
                    this.securityOptions.sections = this.gatewaySvc.propToArray(result.sections);
                    this.securityOptions.securityTypes = this.customSortSecurityTypes(result.securityTypes);
                    this.securityOptions.stockExchanges = this.gatewaySvc.propToArray(result.stockExchanges);
                    this.securityOptions.titles = this.gatewaySvc.propToArray(result.titles);
                    this.securityOptions.accrualDaysTypes = SecuritySvc.constants.accrualDaysTypes;
                    this.securityOptions.fractionalSharePayoutMethods = SecuritySvc.constants.fractionalSharePayoutMethods;
                    this.securityOptions.interestCalculationFrequencies = SecuritySvc.constants.interestCalculationFrequencies;
                    this.securityOptions.interestPaymentMethods = SecuritySvc.constants.interestPaymentMethods;
                });
        }

        private initializeSeedCapitalDetail(securityId: number, isProposed: boolean) {
            var promise = isProposed
                ? this.seedCapitalGateway.getProposedSeedCapitalDetails(securityId)
                : this.seedCapitalGateway.getSeedCapitalDetails(securityId);

            return promise.then(response => {
                let model = this.mapResponseToSeedCapitalModelProperties(response);
                this.securityDetail.securityType = model.securityType;
                this.seedCapital = angular.copy(model, this.seedCapital);
            }).catch(e => {
                this.uiAlertsService.clearAndError(null, 'Error loading security details');
            });
        }

        private customSortSecurityTypes(data) {
            let retArr = [];
            // add non seed capital items to list first
            for (let prop in data) {
                if (data.hasOwnProperty(prop)) {
                    if (data[prop].toLowerCase().trim() !== "convertible debt" && data[prop].toLowerCase().trim() !== "safe")
                        retArr.push({ "id": prop, "value": data[prop] });
                }
            }
            // add seed capital items to list last, convertible debt first
            for (let prop in data) {
                if (data.hasOwnProperty(prop)) {
                    if (data[prop].toLowerCase().trim() === "convertible debt")
                        retArr.push({ "id": prop, "value": data[prop] });
                }
            }
            // add seed capital items to list last, safe last
            for (let prop in data) {
                if (data.hasOwnProperty(prop)) {
                    if (data[prop].toLowerCase().trim() === "safe")
                        retArr.push({ "id": prop, "value": data[prop] });
                }
            }
            return retArr;
        }

        /**
         * Utility function maps JSON data received from an HTTP request to a convertible security
         * model object for displaying in the user interface.
         * @param data An object containing seed capital data to populate the model with.
         * @returns An object representing the convertible security model.
         */
        private mapResponseToSeedCapitalModelProperties(data): ISeedCapital {
            let model = {
                accrualDays: data.accrualDays,
                additionalConversionCost: data.additionalConversionCost || null,
                boardApprovalDate: new Date(data.boardApprovalDate),
                companyId: data.companyId || null,
                conversionPrice: data.conversionPrice || null,
                conversionSecurityId: data.conversionSecurityId,
                convertAccruedInterest: data.convertAccruedInterest,
                debtMaturityDate: new Date(data.debtMaturityDate),
                discountPercentage: data.discountPercentage || null,
                fractionalSharePayoutMethod: data.fractionalSharePayoutMethod,
                id: data.id,
                interestCalculationFrequency: data.interestCalculationFrequency,
                interestCompounding: data.interestCompounding,
                interestPaymentMethod: data.interestPaymentMethod,
                interestRate: data.interestRate || null,
                interestRates: [],
                interestRateSchedules: data.interestRateSchedules,
                interestRateVariesOverTime: data.interestRateVariesOverTime,
                maxAuthorizedPrincipal: data.maxAuthorizedPrincipal || null,
                postMoneyValuation: data.postMoneyValuation || null,
                preMoneyValuation: data.preMoneyValuation || null,
                securityName: data.securityName,
                securityType: data.securityType,
                seedCapitalStartingNumber: data.seedCapitalStartingNumber,
                sequenceNumber: data.sequenceNumber || null,
                singleInterestRate: data.singleInterestRate,
                valuationCap: data.valuationCap || null,
                isProposed: !!data.isProposed,
                securityTypeId: data.securityTypeId,
                displaySecurityName: data.displaySecurityName,
                modelingConversionPrice: data.modelingConversionPrice || null,
            };

            for (let index = 0; index < data.interestRates.length; index++) {
                model.interestRates.unshift(new this.VariableInterestRate(new Date(data.interestRates[index].from),
                    new Date(data.interestRates[index].to), data.interestRates[index].rate,
                    data.interestRates[index].securityId));
            }

            if (model.interestRates.length > 0) {
                model.interestRates = model.interestRates.sort(this.VariableInterestRate.sorter);
            }

            for (let index = 0; index < model.interestRateSchedules.length; index++) {
                model.interestRateSchedules[index].startDate = new Date(model.interestRateSchedules[index].startDate);
                model.interestRateSchedules[index].expirationDate = model.interestRateSchedules[index].expirationDate ? new Date(model.interestRateSchedules[index].expirationDate) : null;
            }

            model.interestRateSchedules.sort((a, b) => a.interestRateScheduleId < b.interestRateScheduleId ? -1 : a.interestRateScheduleId > b.interestRateScheduleId ? 1 : 0)

            return model;
        }

        /**
         * Utility function sets up model defaults for seed capital, convertible debt, SAFE, etc.
         * security types.
         * @param {Object} model An object that will be used to create the seed capital model
         * properties and defaults on.
         */
        private loadConvertibleSecurityDefaults(model) {
            model.accrualDays = SecuritySvc.constants.accrualDaysTypes[0].value;
            model.additionalConversionCostPerShare = null;
            model.boardApprovalDate = null;
            model.conversionPrice = null;
            model.conversionSecurityId = null;
            model.convertAccruedInterest = false;
            model.debtMaturityDate = null;
            model.discountPercentage = null;
            model.fractionalSharePayoutMethod = SecuritySvc.constants.fractionalSharePayoutMethods[0].value;
            model.id = -1;
            model.interestCalculationFrequency = SecuritySvc.constants.interestCalculationFrequencies[0].value;
            model.interestCompounding = false;
            model.interestPaymentMethod = SecuritySvc.constants.interestPaymentMethods[0].value;
            model.interestRates = [];
            model.interestRateSchedules = [];
            model.interestRateVariesOverTime = false;
            model.maxAuthorizedPrincipal = null;
            model.postMoneyValuation = null;
            model.preMoneyValuation = null;
            model.securityName = "";
            model.securityType = "Convertible Debt";
            model.singleInterestRate = true;
            model.valuationCap = null;
            model.modelingConversionPrice = null;
        }

        /**
         * Retrieves the list of accessible menus/views from local storage.
         * @return An array of strings representing the names of menus/views that 
         * are accessible for the current user.
         */
        private getAccessibleMenusFromLocalStorage(): string[] {
            var accessibleMenus = (angular.isDefined(this.$localStorage.userProfileLocal) &&
                angular.isDefined(this.$localStorage.userProfileLocal.accessibleMenus))
                ? this.$localStorage.userProfileLocal.accessibleMenus
                : [];

            return accessibleMenus;
        }

        private isModelConversionPriceAllowed(): boolean {
            return this.capTableAnalyticsEnabled && this.$location.search().proposed !== 'true';
        }

        private isProposedEnabled(): boolean {
            return this.$location.search().proposed === 'true';
        }
    }

    (function () {
        angular.module("settings.securities")
            .service("securitySvc", SecuritySvc);
    })();
}
