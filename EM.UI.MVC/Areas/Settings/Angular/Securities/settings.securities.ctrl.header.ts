namespace settings.securities {

    class SettingsSecuritiesHeaderController implements ng.IController {

        private readonly titleNewSecurity = "New Security";
        private readonly titleNewSeedCapital = "New Seed Capital";
        private readonly titleNewProposedSecurity = "New Proposed Security";
        private readonly titleNewProposedSeedCapital = "New Proposed Seed Capital";

        private readonly errorTickerSymbolRequired = "A Ticker Symbol is required when Security Name is not present.";
        private readonly errorInvalidFields = "There are missing or invalid fields required for save. See the tabs and fields indicated below.";
        private readonly errorGapsBetweenInterestRate = "There are gaps present between variable interest rate to/from dates.";
        private readonly errorConversionPriceMustBeGraeterThanZero = "'Conversion Price' must be greater than '0' and can only have maximum 6 decimals.";
        private readonly errorModelingConversionPriceMustBeGreaterThanZero = "'Modeling Conversion Price' must be greater than '0' and can only have maximum 6 decimals.";

        private readonly errorStockCurrecnyRequired = "Security Currency is required when Multicurrency is enabled.";
        public disabledBtnClass = "";

        private readonly clientBaseUrl = "/Settings/Securities/Detail";
        private readonly needsRedirection = window.location.href.indexOf('#/') === -1 || window.location.href.indexOf('#') + 2 >= window.location.href.split('?')[0].length;
        private readonly query = window.location.href.split('?').length == 2 ? window.location.href.split('?')[1] : '';
        private queryParams = this.query.split('&').reduce((params, pair) => {
            const [key, value] = pair.split('=');
            if (key) params[key] = value || true;
            return params;
        }, {});

        private readonly routeMapping = [
            { url: 'SeedCapital', route: 'SETTINGS.SECURITIES.SEEDCAPITAL.GENERAL', enabled: () => this.tabVisibility.seedCapitalGeneral() },
            { url: 'General', route: 'SETTINGS.SECURITIES.SECURITYDETAIL.GENERAL', enabled: () => this.tabVisibility.general() },
            { url: 'Prices', route: 'SETTINGS.SECURITIES.SECURITYDETAIL.PRICES', enabled: () => this.tabVisibility.prices() },
            { url: 'AuthorizedShares', route: 'SETTINGS.SECURITIES.SECURITYDETAIL.AUTHORIZEDSHARES', enabled: () => this.tabVisibility.authorizedShares() },
            { url: 'Splits', route: 'SETTINGS.SECURITIES.SECURITYDETAIL.SPLITS', enabled: () => this.tabVisibility.splits() },
            { url: 'BlackoutPeriods', route: 'SETTINGS.SECURITIES.SECURITYDETAIL.BLACKOUTPERIODS', enabled: () => this.tabVisibility.blackoutPeriods() },
            { url: 'BlackoutPeriods', route: 'SETTINGS.SECURITIES.SECURITYDETAIL.RIGHTS', enabled: () => this.tabVisibility.rights() }
        ];

        public actionList: uic.types.ICallbackAction[] = [
            {
                action: () => this.saveSecurity(false),
                displayName: "Save",
                safeForReadOnly: this.userProfile.roleId == this.roleEnum.Stock_Option_Admin,
                disabled: false
            },
            {
                action: () => this.saveSecurity(true),
                displayName: "Save & Exit",
                safeForReadOnly: this.userProfile.roleId == this.roleEnum.Stock_Option_Admin,
                disabled: false
            },
            {
                action: () => this.exit(),
                displayName: "Exit without Saving",
                disabled: false
            }
        ];

        /**
         * Functions that control what tabs are visible in certain situations
         */
        public tabVisibility = {
            authorizedShares: () => {
                return (!this.enableSeedCapitalView || !this.isSeedCapitalTypeSelected()) &&
                    this.securitySvc.isAuthorizedSharesTabAllowed;
            },
            blackoutPeriods: () => {
                return (!this.enableSeedCapitalView || !this.isSeedCapitalTypeSelected()) &&
                    this.securitySvc.isBlackoutPeriodsTabAllowed && !this.securitySvc.securityDetail.isProposed;
            },
            general: () => {
                return (!this.enableSeedCapitalView || !this.isSeedCapitalTypeSelected()) &&
                    this.securitySvc.isGeneralTabAllowed;
            },
            prices: () => {
                return (!this.enableSeedCapitalView || !this.isSeedCapitalTypeSelected()) &&
                    this.securitySvc.isPricesTabAllowed && !this.securitySvc.securityDetail.isProposed;
            },
            seedCapitalGeneral: () => {
                return this.enableSeedCapitalView && this.isSeedCapitalTypeSelected() &&
                    this.securitySvc.isSeedCapitalGeneralTabAllowed;
            },
            splits: () => {
                return (!this.enableSeedCapitalView || !this.isSeedCapitalTypeSelected()) &&
                    this.securitySvc.isSplitsTabAllowed && !this.securitySvc.securityDetail.isProposed;
            },
            rights: () => {
                return (!this.enableSeedCapitalView || !this.isSeedCapitalTypeSelected()) &&
                    this.isPreferredStockTypeSelected() && this.securitySvc.isRightsTabAllowed;
            }
        };

        public get title(): string {
            if (!this.securitySvc.isCreatingNewSecurity) {
                return this.securitySvc.securityDetail.securityName
                    || this.securitySvc.seedCapital.securityName;
            }

            if (this.getCurrentSecurityType() === SecurityType.PreferredStockNonConvertible ||
                this.getCurrentSecurityType() === SecurityType.PreferredStockConvertible) {
                return this.isProposed ? this.titleNewProposedSecurity : this.titleNewSecurity;
            }
            if (this.getCurrentSecurityType() === SecurityType.ConvertibleDebt) {
                return this.isProposed ? "New Proposed Convertible Debt" : "New Convertible Debt";
            }
            if (this.getCurrentSecurityType() === SecurityType.Safe) {
                return this.isProposed ? "New Proposed SAFE" : "New SAFE";
            }

            //if (this.isSeedCapitalTypeSelected()) {
            //    return this.isProposed ? this.titleNewProposedSeedCapital : this.titleNewSeedCapital;
            //}

            return this.isProposed ? this.titleNewProposedSecurity : this.titleNewSecurity;
        }

        /**
         * A property indicating if current Security or Seed Capital is proposed.
         * Returns undefined for production securities, this is to hide 'proposed=false' from the url.
         * @returns true when current security is proposed, undefined otherwise.
         * */
        public get isProposed() {
            return this.securitySvc.securityDetail.isProposed
                || this.securitySvc.seedCapital.isProposed ? true : undefined;
        }

        public get userProfile() {
            return this.$localStorage.userProfileLocal;
        }

        private enableSeedCapitalView: boolean;

        /**
         * Injection notation needed for proper minification
         */
        public static $inject = [
            "$localStorage",
            "$scope",
            "$state",
            "$stateParams",
            "$window",
            "roleEnum",
            "securitySvc",
            "uiAlertsService",
        ];

        constructor(
            private $localStorage: LocalStorageService,
            private $scope: ng.IScope,
            private $state: ng.ui.IStateService,
            private $stateParams: ng.ui.IStateParamsService,
            private $window: ng.IWindowService,
            private roleEnum: RoleEnum,
            private securitySvc: SecuritySvc,
            private uiAlertsService: uic.UiAlertsService,
        ) {
            var securityId = $window.location.pathname.split("/").pop();
            this.enableSeedCapitalView = this.shouldEnableSeedCapitalView(securityId);
            this.setValidationContextActiveForm();

            if (this.securitySvc.securityDetail.id > 0) {
                securityId = String(this.securitySvc.securityDetail.id);
                this.securitySvc.securityId = Number(securityId);
            }

            this.securitySvc.isCreatingNewSecurity = this.isNewSecurity(securityId);

            if (this.securitySvc.isCreatingNewSecurity) {
                this.securitySvc.loadDefaults();
                this.securitySvc.validationContext.generalForm = false;
            } else if (this.securitySvc.securityId != Number(securityId)) {
                this.securitySvc.initializeData(Number(securityId));
            }

            this.$scope.$watch(() => this.$state.current.name, (n, o) => this.onCurrentStateNameChange(n, o));
            this.$scope.$watch(() => this.getCurrentSecurityType(), (n, o) => this.onSecurityTypeChanged(n, o));
            this.$scope.$watch(() => this.$stateParams.proposed, proposed => {
                if (this.securitySvc.isCreatingNewSecurity) {
                    let isProposed = proposed ? true : undefined;
                    this.securitySvc.securityDetail.isProposed = isProposed;
                    this.securitySvc.seedCapital.isProposed = isProposed;
                }
            });

            this.redirectToTab();
        }

        public redirectToTab(): void {
            if (window.location.href.indexOf(this.clientBaseUrl) > -1 && this.needsRedirection) {
                for (let x of this.routeMapping) {
                    if ((x.enabled === undefined || x.enabled()) && this.$localStorage?.userProfileLocal?.accessibleMenus?.indexOf(x.route) > -1) {
                        this.$state.go(x.url, this.queryParams);
                        break;  // Navigate to First Route
                    }
                }
            }
        }

        public getTabCssClass(formName: string): string {
            if (this.securitySvc.validationContext.hasOwnProperty(formName)) {
                return this.securitySvc.validationContext[formName]
                    || !this.securitySvc.validationContext.persistTabErrors
                    ? ""
                    : "tab-title-error";
            }
            return "";
        }

        public isInitializing() {
            return !this.securitySvc.isInitialized.initialized;
        }

        private persistSecurity(shouldExit: boolean) {
            // clear errors
            this.uiAlertsService.clearAlerts();

            if (this.securitySvc.securityDetail.securityType == SecurityType.PreferredStockConvertible && this.securitySvc.securityDetail.conversionPrice < this.securitySvc.securityDetail.minConversionPrice) {
                this.securitySvc.validationContext.generalForm = false;
            }

            this.securitySvc.validationContext.pricesForm = this.securitySvc.validateMarketPrices();

            // check validation
            var isValid = this.securitySvc.validationContext.isValid();

            if (isValid) {
                this.securitySvc.validationContext.persistTabErrors = false;
                this.uiAlertsService.createSavingAlert();

                if (this.securitySvc.isCreatingNewSecurity) {
                    this.createSecurity(shouldExit);
                } else {
                    this.updateSecurity(shouldExit);
                }
            } else {
                this.securitySvc.validationContext.persistTabErrors = true;
                var message;

                if (!this.securitySvc.securityDetail.securityName
                    && !this.securitySvc.securityDetail.tickerSymbol) {
                    message = this.errorTickerSymbolRequired;
                }
                else if (this.securitySvc.securityDetail.conversionPrice < this.securitySvc.securityDetail.minConversionPrice) {
                    message = this.errorConversionPriceMustBeGraeterThanZero;
                }
                else if (this.securitySvc.capTableAnalyticsEnabled && this.securitySvc.securityDetail.conversionPrice <= 0 && this.securitySvc.securityDetail.modelingConversionPrice <= 0) {
                    message = this.errorModelingConversionPriceMustBeGreaterThanZero;
                }
                else {
                    message = this.errorInvalidFields;
                }
                if (this.securitySvc.isMulticurrencyEnabled
                    && !this.securitySvc.securityDetail.stockExchangeCurrency) {
                    message = this.errorStockCurrecnyRequired;
                }
                this.uiAlertsService.clearAndError("Security", message);
                this.$scope.$broadcast("manualValidation", true);
            }
        }

        private createSecurity(shouldExit: boolean) {
            var combinedSecurity = this.securitySvc.securityDetail;
            this.securitySvc.isInitialized.initialized = false;

            this.securitySvc.createSecurity(combinedSecurity)
                .then(response => {
                    this.uiAlertsService.clearAndSuccess('Security');
                    if (shouldExit) {
                        this.exit();
                        return;
                    }
                    this.securitySvc.isCreatingNewSecurity = false;
                    this.securitySvc.securityDetail.id = this.securitySvc.securityId = response.createdIds[0];
                    this.securitySvc.navigateToSecurityDetails(combinedSecurity);
                }).catch(error => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(error);
                }).finally(() => {
                    this.securitySvc.isInitialized.initialized = true;
                });
        }

        private updateSecurity(shouldExit: boolean) {
            var security = this.securitySvc.securityDetail;

            this.securitySvc.isInitialized.initialized = false;
            this.securitySvc.updateSecurity(security).then(() => {
                if (shouldExit) {
                    this.exit();
                    return;
                }
                this.uiAlertsService.clearAlerts();
                if (this.userProfile.securityLevel == 1 && this.userProfile.roleId == this.roleEnum.Stock_Option_Admin && !this.isProposed) {
                    this.uiAlertsService.addNewAlert({
                        type: 'success',
                        message: 'Rights tab successfully updated'
                    });
                }
                else {
                    this.uiAlertsService.createSavedAlert();
                }
                this.securitySvc.initializeData(security.id);
            }).catch(err => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(err);
            }).finally(() => {
                this.securitySvc.isInitialized.initialized = true;
            });
        }

        private persistConvertibleSecurity(shouldExit: boolean) {
            // clear errors
            this.uiAlertsService.clearAlerts();

            // check validation
            const gapsInInterestRatePeriods = this.securitySvc.seedCapital.interestRateVariesOverTime &&
                this.securitySvc.VariableInterestRate.containGaps(this.securitySvc.seedCapital.interestRates);

            const isValid = this.securitySvc.validationContext.isValid() && !gapsInInterestRatePeriods;

            // reset fields not related to safe if they were set while convertible debt selected
            if (this.securitySvc.securityDetail.securityType === SecurityType.Safe) {
                this.resetNonSafeFields();
            }

            if (isValid) {
                this.uiAlertsService.createSavingAlert();
                this.securitySvc.validationContext.persistTabErrors = false;
                this.createConvertibleSecurity(shouldExit);
            } else {
                this.securitySvc.validationContext.persistTabErrors = true;
                var eventItem = "Convertible Security";
                if (gapsInInterestRatePeriods) {
                    this.securitySvc.validationContext.newVariableInterestRateForm = false;
                    this.uiAlertsService.clearAndError(eventItem, this.errorGapsBetweenInterestRate);
                } else {
                    this.securitySvc.validationContext.seedCapitalForm = false;
                    this.uiAlertsService.clearAndError(eventItem, this.errorInvalidFields);
                }
                this.$scope.$broadcast("manualValidation", true);
            }
        }

        private createConvertibleSecurity(shouldExit: boolean) {
            var seedCapital = angular.extend(this.securitySvc.seedCapital,
                { securityType: this.securitySvc.securityDetail.securityType }) as ISeedCapital;
            this.securitySvc.isInitialized.initialized = false;

            this.securitySvc.createConvertibleSecurity(seedCapital)
                .then(response => {
                    const eventItem = 'Convertible Security';

                    if (!response.successful || !response.createdIds || !response.createdIds.length) {
                        this.uiAlertsService.clearAndErrors(eventItem, response.errors);
                        return;
                    }

                    this.uiAlertsService.clearAndSuccess(eventItem);

                    if (shouldExit) {
                        this.exit();
                        return;
                    }

                    seedCapital.id = response.createdIds[0];
                    this.securitySvc.navigateToSecurityDetails(seedCapital);
                }).catch(error => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(error);
                }).finally(() => {
                    this.securitySvc.isInitialized.initialized = true;
                });
        }

        private exit() {
            this.$window.location.href = this.securitySvc.isCreatingNewSecurity ? "Index" : "../Index";
        }

        private getCurrentSecurityType(): SecurityType {
            try {
                return this.securitySvc.securityDetail.securityType;
            } catch (error) {
                return null;
            }
        }

        private isSeedCapitalTypeSelected() {
            return this.getCurrentSecurityType() === SecurityType.ConvertibleDebt ||
                this.getCurrentSecurityType() === SecurityType.Safe;
        }

        private isPreferredStockTypeSelected() {
            return this.getCurrentSecurityType() === SecurityType.PreferredStockNonConvertible ||
                this.getCurrentSecurityType() === SecurityType.PreferredStockConvertible;
        }

        private onCurrentStateNameChange(newValue: string, oldValue: string) {
            if (oldValue === newValue) { return; }
            var newState = typeof newValue === "undefined" || newValue === null
                ? ""
                : newValue.trim().toLowerCase();

            switch (newState) {
                case "blackoutperiods": {
                    this.disabledBtnClass = "disabled-btn";
                    break;
                }
                case "prices": {
                    this.disabledBtnClass = (userProfile.roleId === this.roleEnum.ESPP_Plan_Admin) ? "disabled-btn" : "";
                    break;
                }
                case "splits": {
                    this.disabledBtnClass = this.securitySvc.isCreatingNewSecurity ? "" : "disabled-btn";
                    break;
                }
                default: {
                    this.disabledBtnClass = "";
                    break;
                }
            }
        }

        /**
         * Listens for changes to the this.securityService.securityDetail.securityType
         * @param newValue The current value of the security type
         * @param oldValue The previous value of the security type
         */
        private onSecurityTypeChanged(newValue: SecurityType, oldValue: SecurityType) {
            if (!oldValue || newValue === oldValue) return;

            const isOldSeedCapital = this.securitySvc.isSeedCapitalSecurityType(oldValue);
            const isNewSeedCapital = this.securitySvc.isSeedCapitalSecurityType(newValue);

            if (isOldSeedCapital === isNewSeedCapital) return;

            const params = { proposed: this.isProposed };
            const options = { reload: false };
            const state = this.enableSeedCapitalView && this.isSeedCapitalTypeSelected()
                ? 'SeedCapital'
                : 'General';

            this.$state.go(state, params, options);
        }

        private saveSecurity(shouldExit: boolean) {
            if (this.$state.current.name === "SeedCapital") {
                this.persistConvertibleSecurity(shouldExit);
            } else {
                this.persistSecurity(shouldExit);
            }
            this.securitySvc.securityCurrencyUpdateFlag = this.securitySvc.isCreatingNewSecurity || this.securitySvc.securityDetail.stockExchangeCurrency == undefined;
        }

        private resetNonSafeFields() {
            this.securitySvc.seedCapital.interestRate = null;
            this.securitySvc.seedCapital.interestPaymentMethod = null;
            this.securitySvc.seedCapital.debtMaturityDate = null;
            this.securitySvc.seedCapital.interestCalculationFrequency = null;
            this.securitySvc.seedCapital.accrualDays = null;
            this.securitySvc.seedCapital.interestCompounding = false;
            this.securitySvc.seedCapital.interestRateVariesOverTime = false;
            this.securitySvc.seedCapital.convertAccruedInterest = false;
        }

        private setValidationContextActiveForm() {
            // TODO should read stateName from $state rather than parsing the raw url
            var activeForm, stateName = this.$window.location.href.split("/").pop().trim().toLowerCase();

            switch (stateName) {
                case "authorizedshares": {
                    activeForm = "AuthorizedShares";
                    break;
                }
                case "blackoutperiods": {
                    activeForm = "BlackoutPeriods";
                    break;
                }
                case "general": {
                    activeForm = "General";
                    break;
                }
                case "prices": {
                    activeForm = "Prices";
                    break;
                }
                case "seedcapital": {
                    activeForm = "SeedCapital";
                    break;
                }
                case "splits": {
                    activeForm = "Splits";
                    break;
                }
                case "rights": {
                    activeForm = "Rights";
                    break;
                }
                default: {
                    activeForm = "General";
                    break;
                }
            }

            this.securitySvc.validationContext.activeForm = activeForm;
        }

        private isNewSecurity(securityId) {
            if (isNaN(securityId)) {
                return true;
            } else if (securityId > 0) {
                return false;
            }
            return true;
        }

        /**
         * Determines whether or not the Seed Capital view should be enabled given specified security ID.
         * @param securityId The unique ID of the current security if applicable.
         * @returns          true if the Seed Capital view should be allowed; otherwise, false.
         */
        private shouldEnableSeedCapitalView(securityId: number | string): boolean {
            if (angular.isUndefined(this.$localStorage.userProfileLocal) ||
                angular.isUndefined(this.$localStorage.userProfileLocal.enableSeedCapital) ||
                !this.$localStorage.userProfileLocal.enableSeedCapital) {
                return false;
            }

            // if current role is ESPP Plan Admin or ESPP accounting admin, disable the Seed Capital view
            if (this.$localStorage.userProfileLocal.roleId === this.roleEnum.ESPP_Plan_Admin
                || this.$localStorage.userProfileLocal.roleId === this.roleEnum.ESPP_ACCOUNTING_ADMIN) {
                return false;
            }

            if (angular.isUndefined(securityId) || securityId === null) {
                return true;
            }

            // These are unique identifiers for securities defined in the BS__EMS_SECURITIES table with
            // the "Convertible Debt" type prior to there being a separate Convertible Debt/Seed Capital
            // feature. Any prior existing security should be treated as regular securities; i.e. don't
            // open this security in the new convertible debt/security/SAFE controller and view
            // TODO Move this to a more suitable location and/or logic (localStorage, session, etc.)
            var existingConvertibleDebtSecurityIds = [27255, 27357, 49940, 67100];
            return existingConvertibleDebtSecurityIds.indexOf(Number(securityId)) < 0;
        }
    }

    (function () {
        angular.module("settings.securities")
            .controller("settingsSecurityHeaderController", SettingsSecuritiesHeaderController);
    })();
}
