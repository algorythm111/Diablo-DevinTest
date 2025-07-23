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
        sharePoolPlanPourOverSection = { open: true };
        grantNamingSection = { open: true };
        grantSettingsSection = { open: true };
        sharePourOverEffectiveDate = new Date(Date.now());
        sharePoolPourOver = 'N';
        isSharePourOverEffectiveDateError = false;
        sharePoolPourOverActivityType = null;
        sharePoolPourOverPlan = null;
        sharePoolPourOverActivityTypes = [] as settings.plans.ISharePoolPourOverActivityType[];
        sharePoolPourOverActivityTypeWithoutRemainingShares = [] as settings.plans.ISharePoolPourOverActivityType[];
        sharePoolPourOverActivityAll = [] as settings.plans.ISharePoolPourOverActivityType[];
        sharePoolPourOverPlans = [] as settings.plans.ISharePoolPourOverPlan[];
        sharePoolSelfPourOverPlan = [] as settings.plans.ISharePoolPourOverPlan[];
        sharePoolWithoutSelfPlan = [] as settings.plans.ISharePoolPourOverPlan[];
        sharePoolPlanPourOverList = [] as settings.plans.ISharePoolPlanPourOver[];
        toggleAllText = 'Collapse All';
        removeValueFromActivityType = "Remaining shares available for granting";
        sharePoolPourOverSourcePlanId: number;
        fungibleSharePoolActivityTracking: boolean;
        isSharePoolLoading: boolean = false;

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
        gridOptions: uiGrid.IGridOptionsOf<any>;
        public sharePourcolumnDefs: uiGrid.IColumnDef[] = [
            { field: 'effectiveDate', displayName: 'EFFECTIVE DATE', visible: true, width: 300, enableColumnMenu: false, enableCellEdit: false, cellFilter: 'companyDate', filterCellFiltered: true },
            {
                field: 'pourOverTreatment', displayName: 'POUR OVER TREATMENT', visible: true, width: 300, enableColumnMenu: false, enableCellEdit: false,
                cellTemplate: '<div class="ui-grid-cell-contents">{{ row.entity.pourOverTreatment === "Y" ?"Pour Over" : "Return Shares To Pool" }}</div>'
            },
            { field: 'activityType', displayName: 'ACTIVITY TYPE', visible: true, width: 300, enableColumnMenu: false, enableCellEdit: false },
            { field: 'targetPlanName', displayName: 'PLAN', visible: true, enableColumnMenu: false, width: 300, enableCellEdit: false }
        ];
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
            'uiAlertsService',
            'uiGridConstants'
        ];

        constructor(
            private readonly planSvc: settings.plans.PlanService,
            private readonly $scope: IScope,
            private readonly validationService: ValidationService,
            private readonly $localStorage: LocalStorageService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly uiGridConstants: uiGrid.IUiGridConstants
        ) {
            this.planService.validationContext.activeForm = 'Profile';
            uiAlertsService.clearAlerts();

            this.fungibleSharePoolActivityTracking = this.$localStorage.userProfileLocal.fungibleSharePoolActivityTracking;
            if (this.fungibleSharePoolActivityTracking) {
                this.loadSharePoolPourOverData();
            }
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

        changeSharePlanPourOver() {
            this.sharePoolPourOverPlan = null;
            this.sharePoolPourOverActivityType = null;
            if (this.sharePoolPourOver === 'Y') {
                this.sharePoolPourOverPlans = this.sharePoolWithoutSelfPlan;
                this.sharePoolPourOverActivityTypes = this.sharePoolPourOverActivityAll;
            } else if (this.sharePoolPourOver === 'R' && this.sharePoolPourOverPlans.length > 0) {
                this.sharePoolPourOverPlans = this.sharePoolSelfPourOverPlan;
                this.sharePoolPourOverPlan = this.sharePoolPourOverPlans[0].id;
                this.sharePoolPourOverActivityTypes = this.sharePoolPourOverActivityTypeWithoutRemainingShares;
            }
        }
        loadSharePoolPourOverData() {
            const planListPromise = this.planService.getPlanList();
            planListPromise.then((response: any) => {
                const valueToRemove = this.$scope.profileForm.planName.$modelValue;
                if (valueToRemove == undefined) {
                    this.fungibleSharePoolActivityTracking = false;
                    return;
                }
                const indexToRemove = response.findIndex(element => element.planName === valueToRemove);
                if (indexToRemove > -1) {
                    
                    this.sharePoolPourOverSourcePlanId = response[indexToRemove].id;
                    this.sharePoolSelfPourOverPlan.push(response[indexToRemove]);
                    response.splice(indexToRemove, 1);
                }
                this.sharePoolPourOverPlans = response;
                this.sharePoolWithoutSelfPlan = response;
                if (this.sharePoolPourOverSourcePlanId != null) {
                    const getPlanPourOverPromise = this.planService.getPlanPourOver(this.sharePoolPourOverSourcePlanId);
                    getPlanPourOverPromise.then((result: any) => {
                        this.sharePoolPlanPourOverList = result.data;
                        this.gridOptions.data = this.sharePoolPlanPourOverList;
                    }).catch((response) => {
                        this.uiAlertsService.danger(response);
                    });
                }
            }).catch((response) => {
                this.uiAlertsService.danger(response);
            });

            const activityTypesPromise = this.planService.getPourOverActivityTypes();
            activityTypesPromise.then((response) => {
                this.sharePoolPourOverActivityTypes = response.data;
                this.sharePoolPourOverActivityAll = response.data;
                const index = response.data.findIndex(element => element.activityName === this.removeValueFromActivityType);
                if (index > -1) {
                    // Using a loop to push records into sharePoolPourOverActivityTypeWithoutRemainingShares variable
                    for (const record of response.data) {
                        if (record.activityName !== this.removeValueFromActivityType) {
                            this.sharePoolPourOverActivityTypeWithoutRemainingShares.push(record);
                        }
                    }
                }

            }).catch((response) => {
                this.uiAlertsService.danger(response);
            });

            this.gridOptions = {
                columnDefs: this.sharePourcolumnDefs,
                enableSelectAll: false,
                enableCellEditOnFocus: false,
                enableHorizontalScrollbar: this.uiGridConstants.scrollbars.NEVER,
                onRegisterApi: function (gridApi) {
                    this.gridApi = gridApi;
                }
            };
        }

        toggleAll() {
            if (this.toggleAllText === 'Collapse All') {
                this.profileSection.open = this.reserveSharesSection
                    .open = this.reserveShareParametersSection
                        .open = this.grantNamingSection.open = this.grantSettingsSection.open = this.sharePoolPlanPourOverSection.open = false;
                this.toggleAllText = 'Expand All';
            } else {
                this.profileSection.open = this.reserveSharesSection
                    .open = this.reserveShareParametersSection
                        .open = this.grantNamingSection.open = this.grantSettingsSection.open = this.sharePoolPlanPourOverSection.open = true;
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
        changeSharePourOverEffectiveDate() {
            if (moment(this.$scope.profileForm.sharePourOverEffectiveDate.$modelValue).format('MM/DD/YYYY') < moment(new Date()).format('MM/DD/YYYY')) {
                this.$scope.profileForm.sharePourOverEffectiveDate.$setValidity('invalidFutureDate', false);
                this.isSharePourOverEffectiveDateError = true;
            }
            else {
                this.$scope.profileForm.sharePourOverEffectiveDate.$setValidity('invalidFutureDate', true);
                this.isSharePourOverEffectiveDateError = false;
            }
        }
        addSharePoolPourOver() {
            this.isSharePoolLoading = true;
            const pourOverToCreate = {
                effectiveDate: moment(this.sharePourOverEffectiveDate).format('MM/DD/YYYY'),
                pourOverTreatment: this.sharePoolPourOver,
                activityTypeId: this.sharePoolPourOverActivityType,
                sourcePlanId: this.sharePoolPourOverSourcePlanId,
                targetPlanId: this.sharePoolPourOverPlan
            };

            this.planService.createSharePoolPourOver(pourOverToCreate)
                .then((response: any) => {
                    if (response.data.successful) {
                        return this.planService.getPlanPourOver(this.sharePoolPourOverSourcePlanId);
                    } else {
                        this.uiAlertsService.danger(response?.data?.errors[0]);
                    }
                })
                .then((result: any) => {
                    if (result != undefined) {
                        this.sharePoolPlanPourOverList = result.data;
                        this.gridOptions.data = this.sharePoolPlanPourOverList;
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addSuccess('Share poured over successfully.');
                    }
                })
                .catch((response) => {
                    this.uiAlertsService.danger(response);
                })
                .finally(() => {
                    this.isSharePoolLoading = false;
                    this.sharePoolPourOver = 'N';
                    this.sharePoolPourOverActivityType = null;
                    this.sharePoolPourOverPlan = null;
                    this.sharePourOverEffectiveDate = new Date();
                });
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
