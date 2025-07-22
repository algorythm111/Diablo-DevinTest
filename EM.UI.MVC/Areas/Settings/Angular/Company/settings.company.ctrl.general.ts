namespace settings.company {
    (() => {
        interface IScope extends ng.IScope {
            [key: string]: any;
        }

        class SettingsCompanyGeneral implements ng.IController {

            public companyProfileSection = { open: true };
            public primaryContactSection = { open: true };
            public generalSettingsSection = { open: true };
            public ftpSettingsSection = { open: true };
            public executiveCompSection = { open: true };
            public participantLabelsSection = { open: true };
            public grantLablesSection = { open: true };

            public enableEnhancedIsoAdjustment = false;

            public ftpDisabled = true;
            public toggleAllText = "Collapse All";

            public currencySelection: { [key: string]: boolean; } = {};

            static readonly $inject = [
                "$localStorage",
                "$scope",
                "$state",
                "companySvc",
                "roleEnum",
                "validationService",
                "uiAlertsService",
            ];

            constructor(
                private readonly $localStorage: LocalStorageService,
                private readonly $scope: IScope,
                private readonly $state: ng.ui.IStateService,
                private readonly companySvc: CompanySvc,
                private readonly roleEnum: RoleEnum,
                private readonly validationService: ValidationService,
                private uiAlertsService: uic.UiAlertsService,
            ) {
                const esppRoles = [
                    this.roleEnum.ESPP_Plan_Admin,
                    this.roleEnum.ESPP_REPORTS_ONLY,
                    this.roleEnum.ESPP_ACCOUNTING_ANONYMOUS,
                    this.roleEnum.ESPP_ACCOUNTING_ADMIN,
                ];

                if (esppRoles.indexOf(this.$localStorage.userProfileLocal.roleId as any) >= 0) {
                    currentContext.set("SETTINGS.COMPANY.ESPPGENERAL");
                    this.$state.go("ESPPGeneral");
                    return;
                }
                uiAlertsService.clearAlerts();
                this.companySvc.validationContext.activeForm = "General";

                const storage: UserProfileLocalStorage = $localStorage["userProfileLocal"];
                this.enableEnhancedIsoAdjustment = storage.enableEnhancedIsoAdjustment;

                //setting currentcontext as below,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
                currentContext.set("SETTINGS.COMPANY.GENERAL");

                // validation
                this.$scope.$watch('generalForm.$valid', (value: boolean) => {
                    if (!angular.isUndefined(value)) {
                        this.companySvc.validationContext.generalForm = value;

                        //Force the field validation
                        if (this.companySvc.validationContext.persistTabErrors) {
                            this.validationService.setFormDirty(this.$scope.generalForm);
                        }
                    }
                });

                this.$scope.$on("manualValidation", (event, data) => {
                    this.validationService.setFormDirty(this.$scope.generalForm);
                });
            }       

            public get isDeleteSelectedExchangeCurrencyDisplayed() {
                return Object.entries(this.currencySelection).some(
                    ([isoSymbol, isSelected]) => isSelected
                        && this.companySvc.company.currencySettings.currencies.some(x => x.isoSymbol === isoSymbol));
            }

            public get isNextGrantNumberDisabled() {
                return this.$localStorage.userProfileLocal.compLevelGrantNumGenFlag;
            }

            public get showUseAlternateOutstandingTransfers() {
                // show setting only when EnableGrantTransfer feature is active for this company
                return this.$localStorage.userProfileLocal.grantTransfersEnabled;
            }

            public get companyLevelNextGrantNumberMax() {
                return 0xFFFFFFFF; // 32-bit integer max
            }

            public isBaselineCurrency(isoSymbol: string) {
                return isoSymbol && this.getBaselineCurrencySymbol() === isoSymbol.toUpperCase();
            }

            public isCurrencyInUse(isoSymbol: string) {
                if (!isoSymbol)
                    return false;

                return this.companySvc.options.currencySymbolsInUse?.includes(isoSymbol.toUpperCase())
                    || this.isBaselineCurrency(isoSymbol);
            }

            public changeAllowMultiCurrency() {
                if (this.companySvc.company.currencySettings.allowMultiCurrency
                    && !this.companySvc.company.currencySettings.currencies?.length) {
                    this.changeBaselineCurrency(null);
                }
                if (this.companySvc.options?.multiCurrencyMessage && this.companySvc.company.currencySettings.allowMultiCurrency == false) {
                    this.companySvc.company.currencySettings.allowMultiCurrency = true;
                    this.uiAlertsService.danger(this.companySvc.options.multiCurrencyMessage);
                    
                }
                if (!this.companySvc.company.currency && this.companySvc.company.currencySettings.allowMultiCurrency == true) {
                    this.uiAlertsService.danger("Please select company currency before adding multicurrency");
                    this.companySvc.company.currencySettings.allowMultiCurrency = false;
                }
            }

            public changeCarryForwardResidual() {
                if (!this.companySvc.company.enableResidualCarryForward) {
                    this.companySvc.company.deuPrecision = this.companySvc.previousdeuPrecision;
                }                
                if (this.companySvc.previousCarryForwardResidual && !this.companySvc.company.enableResidualCarryForward) {
                    this.uiAlertsService.danger("Disabling Dividend Residual Capturing will lose existing Dividend Residual data and will not be available anymore");
                }
            }

            public disableDEUPrecisionOnResidual() {
                if (this.companySvc.company.enableResidualCarryForward) {
                    this.companySvc.company.deuPrecision = 0;
                    return true;
                }
                return false;
            }

            public changeBaselineCurrency(previousCountryCode: string) {
                const baselineCurrencySymbol = this.getBaselineCurrencySymbol();
                const currencies = this.companySvc.company.currencySettings.currencies;
                let ci = currencies.find(x => x.isoSymbol === baselineCurrencySymbol);
                if (ci) {
                    this.currencySelection[ci.isoSymbol] = false;
                } else {
                    ci = this.companySvc.options.exchangeCurrencies.find(x => x.isoSymbol === baselineCurrencySymbol);
                    if (ci) {
                        currencies.push(ci);
                        // remove the previous baseline currency
                        const previousBaselineCurrencySymbol = this.getCurrencySymbolByCountryCode(previousCountryCode);
                        if (previousBaselineCurrencySymbol !== baselineCurrencySymbol
                            && !this.companySvc.options.currencySymbolsInUse.includes(previousBaselineCurrencySymbol)) {
                            const i = currencies.findIndex(x => x.isoSymbol == previousBaselineCurrencySymbol);
                            if (i >= 0) {
                                currencies.splice(i, 1);
                            }
                        }
                    }
                }
            }

            public deleteSelectedExchangeCurrencies() {
                const array = this.companySvc.company.currencySettings.currencies;
                for (let i = array.length - 1; i >= 0; i--) {
                    const item = array[i]
                    if (this.currencySelection[item.isoSymbol]) {
                        this.currencySelection[item.isoSymbol] = false;
                        array.splice(i, 1);
                    }
                }
            }

            public toggleAll() {
                if (this.toggleAllText == "Collapse All") {
                    this.companyProfileSection.open = false;
                    this.primaryContactSection.open = false;
                    this.generalSettingsSection.open = false;
                    this.ftpSettingsSection.open = false;
                    this.executiveCompSection.open = false;
                    this.participantLabelsSection.open = false;
                    this.grantLablesSection.open = false;
                    this.toggleAllText = "Expand All";
                } else {
                    this.companyProfileSection.open = true;
                    this.primaryContactSection.open = true;
                    this.generalSettingsSection.open = true;
                    this.ftpSettingsSection.open = true;
                    this.executiveCompSection.open = true;
                    this.participantLabelsSection.open = true;
                    this.grantLablesSection.open = true;
                    this.toggleAllText = "Collapse All";
                }
            }

            public updateUrl() {
                var value = this.companySvc.company.webAddress;
                if (!~value.indexOf("http")) {
                    value = "http://" + value;
                }
                this.companySvc.company.webAddress = value;
            }

            private getBaselineCurrencySymbol() {
                const countryCode = this.companySvc.company.currency?.toLowerCase();
                return this.getCurrencySymbolByCountryCode(countryCode);
            }

            private getCurrencySymbolByCountryCode(countryCode: string) {
                const currencySymbols = this.companySvc.options.currencySymbols;
                return currencySymbols ? currencySymbols[countryCode?.toLowerCase()] : null;
            }
        }

        angular.module('settings.company').controller('settingsCompanyGeneral', SettingsCompanyGeneral);
    })();
}
