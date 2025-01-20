(() => {
    interface IScope extends ng.IScope {
        profileForm: ng.IFormController,
    }

    class SettingsPlansProfileController {

        selectedAwardTypes = {} as any;

        // accordion controls
        profileSection = { open: true };
        reserveSharesSection = { open: true };
        reserveShareParametersSection = { open: true };
        grantNamingSection = { open: true };
        grantSettingsSection = { open: true };

        toggleAllText = 'Collapse All';

        // placeholders for adding data
        rspAwardType = null;
        rspAsOfDate = new Date();
        rspReserveFactor = 1;
        rspRoundingChoice = 'Down';
        rspApplyMaxPerf = false;
        rspReturnPerfCanc = false;
        rspDoNotDrawSharesFromReservePool = false;
        rshareAsOfDate: Date;
        rshareComment: string;
        rshareShares: number;
        grantActionSetups = ['None', 'Acknowledgement', 'Acceptance Requested', 'Acceptance Required'];
        currencySettings = {} as CurrencySettings;

        rspTypeOptions = ["ISO", "NQSO", "CSAR", "SSAR", "RSA", "RSP", "RSU", "PSU", "PSS", "PNQ", "CRSU", "CPSU", "DIV"];
        rspRoundingChoiceOptions = ["Down", "Standard 5/4", "Up"];

        get valSvc() {
            return this.validationService;
        }

        get planService() {
            return this.planSvc;
        }

        get isNextGrantNumberDisabled() {
            return this.$localStorage.userProfileLocal.compLevelGrantNumGenFlag;
        }

        private getCurrencySettings() {
            this.currencySettings.allowMultiCurrency = this.$localStorage.userProfileLocal?.companyCurrencySettings?.allowMultiCurrency;
            this.currencySettings.currencies = this.$localStorage.userProfileLocal?.companyCurrencySettings?.currencies;
            return this.currencySettings;
        }

        public static readonly $inject = [
            'planSvc',
            '$scope',
            'validationService',
            '$localStorage',
        ];

        constructor(
            private readonly planSvc: settings.plans.PlanService,
            private readonly $scope: IScope,
            private readonly validationService: ValidationService,
            private readonly $localStorage: LocalStorageService,
        ) {
            this.planService.validationContext.activeForm = 'Profile';

            // validation
            this.$scope.$watchGroup([
                () => this.$scope.profileForm?.$valid,
                () => this.planService.isInitialized.initialized
            ], (values: boolean[]) => {
                if (angular.isDefined(values[0]) && values[1]) {
                    this.planService.validationContext.profileForm = values[0];

                    //Force the field validation
                    if (this.planService.validationContext.persistTabErrors) {
                        this.valSvc.setFormDirty(this.$scope.profileForm);
                    }
                }
            });

            this.$scope.$on('manualValidation', (event, data) => this.valSvc.setFormDirty($scope.profileForm));
            this.setReserveSharesDefaults();
            this.getCurrencySettings();
        }

        toggleAll() {
            if (this.toggleAllText === 'Collapse All') {
                this.profileSection.open = this.reserveSharesSection
                    .open = this.reserveShareParametersSection
                        .open = this.grantNamingSection.open = this.grantSettingsSection.open = false;
                this.toggleAllText = 'Expand All';
            } else {
                this.profileSection.open = this.reserveSharesSection
                    .open = this.reserveShareParametersSection
                        .open = this.grantNamingSection.open = this.grantSettingsSection.open = true;
                this.toggleAllText = 'Collapse All';
            }
        }

        setReserveSharesDefaults() {
            this.rshareAsOfDate = new Date();
            this.rshareComment = '';
            this.rshareShares = 0;
        }

        addReserveShare() {
            const reserveShare = {
                asOfDate: this.rshareAsOfDate,
                comment: this.rshareComment,
                shares: this.rshareShares
            };

            const isDupe = this.rsAsOfDateDuplicate(reserveShare.asOfDate);

            if (!isDupe) {
                this.planService.planReserveShares.push(reserveShare);

                let curReserveShares = 0;
                let biggestDate = new Date(1900, 1, 1);
                const today = new Date();
                this.planService.planReserveShares.forEach((item) => {
                    if (item.asOfDate > biggestDate && item.asOfDate <= today) {
                        curReserveShares = item.shares;
                        biggestDate = item.asOfDate;
                    }
                });
                this.planService.planDetail.currentReserveShares = curReserveShares;

                this.setReserveSharesDefaults();

                this.$scope.profileForm.reserveShareComment.$setPristine();
                this.$scope.profileForm.reserveShareShares.$setPristine();
                this.$scope.profileForm.rsAsOfDate.$setPristine();
            }
        }

        deleteReserveShare(index) {
            this.planService.planReserveShares.splice(index, 1);
        }

        resetDoNotDrawShares() {
            this.rspDoNotDrawSharesFromReservePool = false;
        }

        addReserveShareParameter() {
            let rsp = {
                awardType: this.rspAwardType,
                asOfDate: this.rspAsOfDate,
                reserveFactor: this.rspReserveFactor,
                roundingRule: this.rspRoundingChoice,
                applyMaximumPerformanceFactor: this.rspApplyMaxPerf,
                returnPerformanceCancellations: this.rspReturnPerfCanc,
                doNotDrawSharesFromReservePool: this.rspDoNotDrawSharesFromReservePool
            }

            if (!this.isPerformanceAward(rsp.awardType)) {
                rsp.applyMaximumPerformanceFactor = false;
                rsp.returnPerformanceCancellations = false;
            }
           
            let isDupe = false;
            this.planService.planReserveShareParameters.forEach((item) => {
                if (item.awardType === rsp.awardType && item.asOfDate === rsp.asOfDate) {
                    isDupe = true;
                }
            });

            if (!isDupe) {
                this.planService.planReserveShareParameters.push(rsp);
                this.rspApplyMaxPerf = false;
                this.rspReturnPerfCanc = false;
            }

        }

        isPerformanceAward(awardType) {
            if (awardType === 'ISO') { return false; }
            if (awardType === 'NQSO') { return false; }
            if (awardType === 'CSAR') { return false; }
            if (awardType === 'SSAR') { return false; }
            if (awardType === 'RSA') { return false; }
            if (awardType === 'RSP') { return false; }
            if (awardType === 'RSU') { return false; }
            if (awardType === 'CRSU') { return false; }
            if (awardType === 'DIV') { return false; }
            return true;
        }

        isCashBasedGrant(awardType) {            
            if (awardType === 'CSAR') { return true; }           
            if (awardType === 'CRSU') { return true; }
            if (awardType === 'CPSU') { return true; }
            return false;
        }

        isReserveShareCommentInvalid() {
            return !this.$scope.profileForm?.reserveShareComment.$valid;
        }

        deleteReserveShareParameter(index) {
            this.planService.planReserveShareParameters.splice(index, 1);
        }

        shouldDisablePlanNamingPrefix() {
            if (this.planSvc.planDetail.planLevelGrantPrefix) {
                return false;
            }
            const exists = this.planSvc.planGrantNamingRules.some((rule) => {
                if (rule.prefix) {
                    return true;
                }
                return false;
            });
            if (exists) {
                return true;
            }
            return false;
        }

        shouldDisablePlanNamingSuffix() {
            if (this.planSvc.planDetail.planLevelGrantSuffix) {
                return false;
            }
            const exists = this.planSvc.planGrantNamingRules.some((rule) => {
                if (rule.suffix) {
                    return true;
                }
                return false;
            });
            if (exists) {
                return true;
            }
            return false;
        }

        // don't allow multiple reserve share parameters for the same as of date
        rsAsOfDateDuplicate(asOfDate) {
            asOfDate.setHours(0, 0, 0, 0);
            let isDupe = false;
            this.planService.planReserveShares.forEach((item) => {
                item.asOfDate.setHours(0, 0, 0, 0);
                if (item.asOfDate.valueOf() === asOfDate.valueOf()) {
                    isDupe = true;
                }
            });
            return isDupe;
        }
    }

    angular.module('settings.plans')
        .controller('settingsPlansProfileController', SettingsPlansProfileController);

})();
