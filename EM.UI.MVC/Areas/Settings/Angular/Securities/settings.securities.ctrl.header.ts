namespace settings.securities {

    class SettingsSecuritiesHeaderController implements ng.IController {

        private readonly titleNewSecurity = "New Security";
        private readonly titleNewSeedCapital = "New Seed Capital";
        private readonly titleNewProposedSecurity = "New Proposed Security";
        private readonly titleNewProposedSeedCapital = "New Proposed Seed Capital";

        private readonly errorTickerSymbolRequired = "A Ticker Symbol is required when Security Name is not present.";
        private readonly errorInvalidFields = "There are missing or invalid fields required for save. See the tabs and fields indicated below.";
        private readonly errorGapsBetweenInterestRate = "There are gaps present between variable interest rate to/from dates.";

        public disabledBtnClass = "";

        public actionList: uic.types.ICallbackAction[] = [
            {
                action: () => this.saveSecurity(false),
                displayName: "Save",
                safeForReadOnly: false,
                disabled: false
            },
            {
                action: () => this.saveSecurity(true),
                displayName: "Save & Exit",
                safeForReadOnly: false,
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
                    this.isAuthorizedSharesTabAllowed();
            },
            blackoutPeriods: () => {
                return (!this.enableSeedCapitalView || !this.isSeedCapitalTypeSelected()) &&
                    this.isBlackoutPeriodsTabAllowed() && !this.securitySvc.securityDetail.isProposed;
            },
            general: () => {
                return (!this.enableSeedCapitalView || !this.isSeedCapitalTypeSelected()) &&
                    this.isGeneralTabAllowed();
            },
            prices: () => {
                return (!this.enableSeedCapitalView || !this.isSeedCapitalTypeSelected()) &&
                    this.isPricesTabAllowed() && !this.securitySvc.securityDetail.isProposed;
            },
            seedCapitalGeneral: () => {
                return this.enableSeedCapitalView && this.isSeedCapitalTypeSelected() &&
                    this.isSeedCapitalGeneralTabAllowed();
            },
            splits: () => {
                return (!this.enableSeedCapitalView || !this.isSeedCapitalTypeSelected()) &&
                    this.isSplitsTabAllowed() && !this.securitySvc.securityDetail.isProposed;
            },
            rights: () => {
                return (!this.enableSeedCapitalView || !this.isSeedCapitalTypeSelected()) &&
                    this.isPreferredStockTypeSelected() && this.isRightsTabAllowed();
            }
        };

        public get title(): string {
            if (!this.securitySvc.isCreatingNewSecurity) {
                return this.securitySvc.securityDetail.securityName
                    || this.securitySvc.seedCapital.securityName;
            }

            if (this.isSeedCapitalTypeSelected()) {
                return this.isProposed ? this.titleNewProposedSeedCapital : this.titleNewSeedCapital;
            }

            return this.isProposed ? this.titleNewProposedSecurity : this.titleNewSecurity;
        }

        /**
         * A property indicating if current Security or Seed Capital is proposed.
         * Returns undefined for production securities, this is to hide 'proposed=false' from the url.
         * @returns true when proposed, undefined otherwise.
         * */
        public get isProposed() {
            return this.securitySvc.securityDetail.isProposed
                || this.securitySvc.seedCapital.isProposed ? true : undefined;
        }

        private enableSeedCapitalView: boolean;
        private accessibleMenus: any;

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
            private uiAlertsService: IUiAlertsService,
        ) {
            this.accessibleMenus = this.getAccessibleMenusFromLocalStorage(this.$localStorage);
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

            this.$scope.$watch(() => this.getCurrentStateName(), (n, o) => this.onCurrentStateNameChange(n, o));
            this.$scope.$watch(() => this.getCurrentSecurityType(), (n, o) => this.onSecurityTypeChanged(n, o));
            this.$scope.$watch(() => this.$stateParams.proposed, proposed => {
                if (this.securitySvc.isCreatingNewSecurity) {
                    let isProposed = proposed ? true : undefined;
                    this.securitySvc.securityDetail.isProposed = isProposed;
                    this.securitySvc.seedCapital.isProposed = isProposed;
                }
            });
        }

        private createSecurity(shouldExit: boolean) {
            var combinedSecurity = this.securitySvc.securityDetail;
            this.securitySvc.isInitialized.initialized = false;

            this.securitySvc.createSecurity(combinedSecurity)
                .then(response => {
                    if (shouldExit) {
                        this.exit();
                    }
                    this.securitySvc.isCreatingNewSecurity = false;
                    this.securitySvc.securityDetail.id = this.securitySvc.securityId = response.createdIds[0];
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createSavedAlert();
                    this.securitySvc.navigateToSecurityDetails(combinedSecurity);
                }).catch(error => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(error);
                }).finally(() => {
                    this.securitySvc.isInitialized.initialized = true;
                });
        };

        public getTabCssClass(formName: string): string {
            if (this.securitySvc.validationContext.hasOwnProperty(formName)) {
                return this.securitySvc.validationContext[formName]
                    || !this.securitySvc.validationContext.persistTabErrors
                    ? ""
                    : "tab-title-error";
            }
            return "";
        };

        public isInitializing() {
            return !this.securitySvc.isInitialized.initialized;
        };

        private persistSecurity(shouldExit: boolean) {
            // clear errors
            this.uiAlertsService.clearAlerts();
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
                var message = !this.securitySvc.securityDetail.securityName
                    && !this.securitySvc.securityDetail.tickerSymbol
                    ? this.errorTickerSymbolRequired
                    : this.errorInvalidFields;
                this.uiAlertsService.clearAndError("Security", message);
                this.$scope.$broadcast("manualValidation", true);
            }
        };

        private updateSecurity(shouldExit: boolean) {
            this.securitySvc.isInitialized.initialized = false;
            var combinedSecurity = this.securitySvc.securityDetail;
            console.log(combinedSecurity);

            var promise = this.securitySvc.updateSecurity(combinedSecurity);
            promise.then(() => {
                if (shouldExit) {
                    this.exit();
                }
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavedAlert();
                this.securitySvc.initializeData(combinedSecurity.id);
            });
            promise.catch(err => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(err);
            });
            promise.finally(() => {
                this.securitySvc.isInitialized.initialized = true;
            });
        };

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
                    } else {
                        seedCapital.id = response.createdIds[0];
                        this.securitySvc.navigateToSecurityDetails(seedCapital);
                    }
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

        private getCurrentStateName() {
            return this.$state.current.name;
        }

        private isSeedCapitalTypeSelected() {
            return this.getCurrentSecurityType() === SecurityType.ConvertibleDebt ||
                this.getCurrentSecurityType() === SecurityType.Safe;
        }

        private isPreferredStockTypeSelected() {
            return this.getCurrentSecurityType() === SecurityType.PreferredStockNonConvertible ||
                this.getCurrentSecurityType() === SecurityType.PreferredStockConvertible;
        }

        private isAuthorizedSharesTabAllowed() {
            return this.accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.AUTHORIZEDSHARES") >= 0;
        }

        private isBlackoutPeriodsTabAllowed() {
            return this.accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.BLACKOUTPERIODS") >= 0;
        }

        private isGeneralTabAllowed() {
            return this.accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.GENERAL") >= 0;
        }

        private isPricesTabAllowed() {
            return this.accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.PRICES") >= 0;
        }

        private isSeedCapitalGeneralTabAllowed() {
            return this.accessibleMenus.indexOf("SETTINGS.SECURITIES.SEEDCAPITAL.GENERAL") >= 0;
        }

        private isSplitsTabAllowed() {
            return this.accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.SPLITS") >= 0;
        }

        private isRightsTabAllowed() {
            return this.accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.RIGHTS") >= 0;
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
            const stateTarget = this.enableSeedCapitalView && this.isSeedCapitalTypeSelected()
                ? 'SeedCapital'
                : 'General';

            const stateParams = { proposed: this.isProposed };
            const stateOptions = { reload: false };

            this.$state.go(stateTarget, stateParams, stateOptions);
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

        private saveSecurity(shouldExit: boolean) {
            if (this.securitySvc.validationContext.activeForm === "SeedCapital") {
                this.persistConvertibleSecurity(shouldExit);
            } else {
                this.persistSecurity(shouldExit);
            }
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

        /**
         * Retrieves the list of accessible menus/views from local storage.
         * @param $localStorage The angular local storage service where the list of accessible
         * menus/views is stored.
         * @return {Array<string>} An array of strings representing the names of menus/views that 
         * are accessible for the current user.
         */
        private getAccessibleMenusFromLocalStorage($localStorage: LocalStorageService): string[] {
            var accessibleMenus = (angular.isDefined($localStorage.userProfileLocal) &&
                angular.isDefined($localStorage.userProfileLocal.accessibleMenus))
                ? $localStorage.userProfileLocal.accessibleMenus
                : [];

            return accessibleMenus;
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
            return !existingConvertibleDebtSecurityIds.includes(Number(securityId));
        }
    }

    (function () {
        angular.module("settings.securities")
            .controller("settingsSecurityHeaderController", SettingsSecuritiesHeaderController);
    })();
}
