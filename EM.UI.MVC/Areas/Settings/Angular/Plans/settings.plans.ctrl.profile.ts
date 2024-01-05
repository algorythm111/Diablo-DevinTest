namespace settings.plans {

    class SettingsPlansProfileController {

        selectedAwardTypes = {} as any;

        // accordion controls
        profileSection = {
            open: true
        };
        reserveSharesSection = {
            open: true
        };
        reserveShareParametersSection = {
            open: true
        };
        grantNamingSection = {
            open: true
        };
        grantSettingsSection = {
            open: true
        };
        retirementEligibilitySection = {
            open: true
        };
        
        toggleAllText = 'Collapse All';

        // placeholders for adding data
        rspAwardType = null;
        rspAsOfDate = new Date();
        rspReserveFactor = 1;
        rspRoundingChoice = 'Down';
        rspApplyMaxPerf = false;
        rspReturnPerfCanc = false;
        rshareAsOfDate: Date;
        rshareComment: string;
        rshareShares: number;
        grantActionSetups = ['None', 'Acknowledgement', 'Acceptance Requested','Acceptance Required'];
        currencySettings = {} as CurrencySettings;
        //#region ng-options

        rspTypeOptions = ["ISO", "NQSO", "CSAR", "SSAR", "RSA", "RSP", "RSU", "PSU", "PSS", "PNQ", "CRSU", "SPSU", "DIV"];
        rspRoundingChoiceOptions = ["Down", "Standard 5/4", "Up"];

        //#endregion

        get valSvc() {
            return this.validationService;
        }

        get planService() {
            return this.planSvc;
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
            private planSvc: PlanService,
            private $scope,
            private validationService: ValidationService,
            private readonly $localStorage: LocalStorageService,
        ) {
            this.planService.validationContext.activeForm = 'Profile';
            /*const pathArray = window.location.pathnathis.split('/');
            const planId = pathArray.pop();		

            if (planId === 'Detail') {
                planSvc.loadDefaults();
            }
            else if (this.planService.planId !== planId) {
                planSvc.initializeData(planId);
            };*/

            // validation
            $scope.$watch('profileForm.$valid', (value) => {
                if (!angular.isUndefined(value)) {
                    this.planService.validationContext.profileForm = value;

                    //Force the field validation
                    if (this.planService.validationContext.persistTabErrors) {
                        this.valSvc.setFormDirty($scope.profileForm);
                    }
                }
            });

            $scope.$on('manualValidation', (event, data) => this.valSvc.setFormDirty($scope.profileForm));
            this.setReserveSharesDefaults();
            this.getCurrencySettings();

        }

        toggleAll() {
            if (this.toggleAllText === 'Collapse All') {
                this.profileSection.open = this.reserveSharesSection
                    .open = this.reserveShareParametersSection
                    .open = this.grantNamingSection.open = this.grantSettingsSection
                    .open = this.retirementEligibilitySection.open = false;
                this.toggleAllText = 'Expand All';
            } else {
                this.profileSection.open = this.reserveSharesSection
                    .open = this.reserveShareParametersSection
                    .open = this.grantNamingSection.open = this.grantSettingsSection
                    .open = this.retirementEligibilitySection.open = true;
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

        addReserveShareParameter() {
            const rsp = {
                awardType: this.rspAwardType,
                asOfDate: this.rspAsOfDate,
                reserveFactor: this.rspReserveFactor,
                roundingRule: this.rspRoundingChoice,
                applyMaximumPerformanceFactor: this.rspApplyMaxPerf,
                returnPerformanceCancellations: this.rspReturnPerfCanc
            }

            if (!this.isPerformanceAward(rsp.awardType)) {
                rsp.applyMaximumPerformanceFactor = false;
                rsp.returnPerformanceCancellations = false;
            }

            let isDupe = false;
            this.planService.planReserveShareParameters.forEach(function (item) {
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

        isReserveShareCommentInvalid() {
            return !this.$scope.profileForm.reserveShareComment.$valid;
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

        shouldDisablePlanNamingNumber() {

            if (this.planSvc.planDetail.planLevelNextGrantNumber) {
                return false;
            }
            const exists = this.planSvc.planGrantNamingRules.some((rule) => {
                if (rule.nextNumber) {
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
    (function () {
        angular.module('settings.plans')
            .controller('settingsPlansProfileController', SettingsPlansProfileController);

    })();
}