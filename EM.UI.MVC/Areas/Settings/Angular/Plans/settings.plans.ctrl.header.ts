namespace settings.plans {

    class SettingsPlansHeaderController {

        private readonly errorInvalidFields = 'There are missing fields required for save. See the tabs and fields indicated below.';
        private readonly errorPlanCurrecnyRequired = 'Plan Currency is required when Multicurrency is enabled.';

        private readonly clientBaseUrl = "/Settings/Plan/Detail";
        private readonly needsRedirection = window.location.href.indexOf('#/') === -1 || window.location.href.indexOf('#') + 2 >= window.location.href.split('?')[0].length;
        private readonly query = window.location.href.split('?').length == 2 ? window.location.href.split('?')[1] : '';
        private queryParams = this.query.split('&').reduce((params, pair) => {
            const [key, value] = pair.split('=');
            if (key) params[key] = value || true;
            return params;
        }, {});        

        private routeMapping = [
            { url: 'Profile', route: 'SETTINGS.PLANS.PLANDETAILS.GENERAL', enabled:() => this.generalTabVisible},
            { url: 'Accounting', route: 'SETTINGS.PLANS.PLANDETAILS.ACCOUNTING', enabled:() => this.accountingTabVisible},
            { url: 'FMV', route: 'SETTINGS.PLANS.PLANDETAILS.FMV', enabled:() => this.fmvTabVisible},
            { url: 'RetirementEligibility', route: 'SETTINGS.PLANS.PLANDETAILS.RETIREMENTELIGIBILITY', enabled:() => this.reTabVisible},
            { url: 'Rounding', route: 'SETTINGS.PLANS.PLANDETAILS.ROUNDING', enabled:() => this.roundingTabVisible},
            { url: 'DividendEquivalents', route: 'SETTINGS.PLANS.PLANDETAILS.DIVIDENDEQUIVALENTS', enabled:() => this.dividendEquivalentsTabVisible},
            { url: 'Transactions', route: 'SETTINGS.PLANS.PLANDETAILS.TRANSACTIONS', enabled:() => this.transactionsTabVisible},
            { url: 'Termination', route: 'SETTINGS.PLANS.PLANDETAILS.TERMINATION', enabled:() => this.terminationTabVisible},
            { url: 'ProfitInterest', route: 'SETTINGS.PLANS.PLANDETAILS.PROFITINTEREST', enabled:() => this.profitInterestTabVisible},
            { url: 'Rights', route: 'SETTINGS.PLANS.PLANDETAILS.RIGHTS', enabled:() => this.rightsTabVisible}
        ];  

        shouldExitAfterOperation = false;
        isNewPlan: boolean;
        isProposed: boolean;

        actionList: uic.types.ICallbackAction[] = [
            {
                displayName: 'Save',
                action: () => this.savePlan(),
                disabled: () => !this.planService.isInitialized.initialized,
                safeForReadOnly: false,
            },
            {
                displayName: 'Save & Exit',
                action: () => this.savePlanAndExit(),
                disabled: () => !this.planService.isInitialized.initialized,
                safeForReadOnly: false,
            },
            {
                displayName: 'Exit without Saving',
                action: () => this.exit(),
            }
        ];

        get planService() {
            return this.planSvc;
        }

        get localStorage() {
            return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

        get accessibleMenus() {
            return this.localStorage['accessibleMenus'];
        }

        get showPiuTab() {
            return this.localStorage.showPIU;
        }

        get combinedPlan(): IStockIncentivePlan {
            const isProposed = this.isNewPlan ? this.isProposed : this.planSvc.planDetail.isProposed;
            const combinedPlan = { ...this.planSvc.planDetail, isProposed } as IStockIncentivePlan;
            combinedPlan.reserveShares = this.planSvc.planReserveShares;
            combinedPlan.reserveSharesParameters = this.planSvc.planReserveShareParameters;
            combinedPlan.grantNamingRules = this.planSvc.planGrantNamingRules;
            combinedPlan.planProvisions = this.planSvc.planProvisions;
            combinedPlan.fairMarketValueDefinitions = this.planSvc.planFMVDefinitions;
            combinedPlan.roundingRuleDefinitions = this.planSvc.planRoundingRules;
            combinedPlan.taxPaymentConfigurations = this.planSvc.planTaxPaymentConfigs;
            combinedPlan.dividendEquivalentConfigurations = this.planSvc.planDEUConfigs;
            combinedPlan.terminationConfigurations = this.planSvc.planTerminationConfigs;
            combinedPlan.exercisePaymentShareElections = this.planSvc.planExercisePaymentShareElections;
            return combinedPlan;
        }

        get generalTabVisible() {
            return this.accessibleMenus.indexOf('SETTINGS.PLANS.PLANDETAILS.GENERAL') > -1;
        }

        get accountingTabVisible() {
            return this.accessibleMenus.indexOf('SETTINGS.PLANS.PLANDETAILS.ACCOUNTING') > -1
                && !this.isProposed
                && !this.planService.isProposed;
        }

        get fmvTabVisible() {
            return this.accessibleMenus.indexOf('SETTINGS.PLANS.PLANDETAILS.FMV') > -1
                && !this.isProposed
                && !this.planService.isProposed;
        }

        get reTabVisible() {
            return this.accessibleMenus.indexOf('SETTINGS.PLANS.PLANDETAILS.RETIREMENTELIGIBILITY') > -1
                && this.planService.planId > 0
                && !this.isProposed
                && !this.planService.isProposed;
        }

        get roundingTabVisible() {
            return this.accessibleMenus.indexOf('SETTINGS.PLANS.PLANDETAILS.ROUNDING') > -1
                && !this.isProposed
                && !this.planService.isProposed;
        }

        get dividendEquivalentsTabVisible() {
            return this.accessibleMenus.indexOf('SETTINGS.PLANS.PLANDETAILS.DIVIDENDEQUIVALENTS') > -1
                && !this.isProposed
                && !this.planService.isProposed;
        }

        get transactionsTabVisible() {
            return this.accessibleMenus.indexOf('SETTINGS.PLANS.PLANDETAILS.TRANSACTIONS') > -1;
        }

        get terminationTabVisible() {
            return this.accessibleMenus.indexOf('SETTINGS.PLANS.PLANDETAILS.TERMINATION') > -1;
        }

        get profitInterestTabVisible() {
            return this.accessibleMenus.indexOf('SETTINGS.PLANS.PLANDETAILS.PROFITINTEREST') > -1 && this.planSvc.planDetail.enablePiu;
        }

        get rightsTabVisible() {
            return this.accessibleMenus.indexOf('SETTINGS.PLANS.PLANDETAILS.RIGHTS') > -1;
        }

        static readonly $inject = [
            'planSvc',
            '$scope',
            'uiAlertsService',
            '$localStorage',
            '$state',
            'profileState',
            'roleEnum',
        ];

        constructor(
            private planSvc: PlanService,
            private $scope: ng.IScope,
            private uiAlertsService: uic.UiAlertsService,
            private $localStorage: LocalStorageService,
            private $state: ng.ui.IStateService,
            private profileState,
            private roleEnum: RoleEnum,
        ) {
            uiAlertsService.clearAlerts();

            // TODO: update this to use state params
            const pathArray = window.location.pathname.split('/');
            const planId = pathArray.pop();

            this.isNewPlan = this.getIsNewPlan(planId);
            this.isProposed = /proposed/.test(location.search);
            this.planSvc.isProposed = this.isProposed;

            if (planId === 'Detail') {
                planSvc.loadDefaults();
            }
            else if (this.planService.planId !== Number(planId)) {
                planSvc.initializeData(Number(planId));
            }

            this.redirectToTab();
        }
        
        redirectToTab(): void {
            if(window.location.href.indexOf(this.clientBaseUrl) > -1 && this.needsRedirection)
            {
                for (let x of this.routeMapping) {
                    if ((x.enabled === undefined || x.enabled()) && this.$localStorage?.userProfileLocal?.accessibleMenus?.indexOf(x.route) > -1) {
                        this.$state.go(x.url, this.queryParams);
                        break;  // Navigate to First Route
                    }
                }
            }
        }

        closeAlert(index) {
            this.uiAlertsService.closeAlert(index);
        };

        persistPlanRules() {
            if (this.$localStorage.userProfileLocal.enableRetirementEligibilityRule) {
                this.planService.planRules = this.planService.planRules.map((rule, index) => ({
                    ...rule,
                    priority: index + 1,
                }));

                this.planService.newRules = this.planService.planRules
                    .filter(r => {
                        return this.planService.planRulesCopy.findIndex(rc => r.ruleUID == rc.ruleUID) < 0;
                    })
                    .map(r => ({
                        ruleUID: r.ruleUID,
                        priority: r.priority,
                        stockOptionPlanId: this.planService.planId
                    }));

                this.planService.removedRules = this.planService.planRulesCopy
                    .filter(rc => {
                        return this.planService.planRules.findIndex(r => r.ruleUID == rc.ruleUID) < 0;
                    })
                    .map(r => ({
                        ruleUID: r.ruleUID,
                        stockOptionPlanId: this.planService.planId
                    }));

                this.planService.updatedRules = this.planService.planRules
                    .filter(r => {
                        return this.planService.planRulesCopy.findIndex(rc => r.ruleUID == rc.ruleUID && r.priority != rc.priority) > -1;
                    })
                    .map(r => ({
                        ruleUID: r.ruleUID,
                        priority: r.priority,
                        stockOptionPlanId: this.planService.planId
                    }));

                let planRESettingChanged = JSON.stringify(this.planService.planRetirementEligibilitySetting) !== JSON.stringify(this.planService.planRetirementEligibilitySettingCopy);

                if (planRESettingChanged == false && (this.planService.newRules.length === 0 && this.planService.updatedRules.length === 0 && this.planService.removedRules.length === 0 && this.planSvc.toRecalculateRE == false)) return;
                this.planService.planRetirementEligibilitySetting.planId = this.planService.planId;

                if (this.planService.planRetirementEligibilitySetting && this.planService.planRetirementEligibilitySetting.tranchesProRate === "Prorated") {
                    this.planService.planRetirementEligibilitySetting.tranchesProRateType = "Current Tranche";
                }
                const promise = this.planSvc.savePlanRules();
                this.uiAlertsService.addInfo('Saving Retirement Eligibility Rules...');
                promise.then(() => {
                    this.planService.newRules = [];
                    this.planService.updatedRules = [];
                    this.planService.removedRules = [];
                    this.planService.initializePlanRules().then(() => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.success(this.planSvc.toRecalculateRE ? 'Job has been submitted successfully!' : 'Rules updated successfully!');
                    });
                });
                promise.catch((err) => {
                    this.planService.initializePlanRules().then(() => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(err);
                    });
                    this.planService.newRules = [];
                    this.planService.updatedRules = [];
                    this.planService.removedRules = [];
                });
            }

        }

        persistPlan(shouldExit) {
            this.uiAlertsService.clearAlerts();

            // check validation
            const isValid = this.planService.validationContext.isValid();

            if (isValid) {
                this.planService.validationContext.persistTabErrors = false;
                this.shouldExitAfterOperation = shouldExit;

                this.uiAlertsService.addNewAlert({
                    type: 'info',
                    message: 'Saving...'
                });

                if (this.planService.planDetail.exercisePackage === '-- None --') {
                    this.planService.planDetail.exercisePackage = null;
                }

                // for the 3 rounding purposes below, the residualTreatment and/or rule are changing, so need to update those. 
                this.planSvc.planRoundingRules.forEach((planRoundingRule) => {
                    let roundingParams = planRoundingRule.displayName.split(' ');
                    let roundingTreatment = roundingParams[3];
                    if (planRoundingRule.displayName.indexOf('Pay Out') > -1) roundingTreatment = 'Pay Out';
                    else if (planRoundingRule.displayName.indexOf('Place in Taxes') > -1) roundingTreatment = 'Place in Taxes';

                    if (planRoundingRule.roundingPurpose === 'Restricted Awards Tax Payment: Withhold to Cover' ||
                        planRoundingRule.roundingPurpose === 'Handling of DOWN Exercise Residual Amounts' ||
                        planRoundingRule.roundingPurpose === 'Handling of UP Exercise Residual Amounts') {

                        planRoundingRule.roundingRule = roundingParams[1] as RoundingRule;
                        planRoundingRule.roundingResidualTreatment = roundingTreatment as RoundingResidualTreatment;
                    }
                });

                if (this.isNewPlan) {
                    this.createPlan();
                } else {
                    this.updatePlan();
                    this.persistPlanRules();
                    }

            } else {
                this.planService.validationContext.persistTabErrors = true;

                if (this.planService.isMulticurrencyEnabled && !this.planService.planDetail.planCurrency) {
                    this.uiAlertsService.addDanger(this.errorPlanCurrecnyRequired);
                }
                else {
                    this.uiAlertsService.addDanger(this.errorInvalidFields);
                }
                this.$scope.$broadcast('manualValidation', true);
            }

        }

        updatePlan() {

            // clear errors
            this.uiAlertsService.clearAlerts();

            // check validation
            const isValid = this.planService.validationContext.isValid();
            if (isValid) {
                this.planService.isInitialized.initialized = false;

                const promise = this.planSvc.updatePlan(this.combinedPlan);
                promise.then((resp) => {
                    const saveResult = (resp as ISaveResult);
                    if (saveResult.successful || saveResult.successfulWithWarnings) {
                        // reload the user profile to update max share precision for the session
                        this.profileState.reload(true).then(() => {
                            if (this.shouldExitAfterOperation) {
                                this.exit();
                                return;
                            }
                        });

                        // totango tacking
                        if (useTotango) {
                            totango.track('Update Plan', totangoModules.setting);
                        }
                        if (this.localStorage.securityLevel == 1 && this.localStorage.roleId == 22 && !this.isProposed) {
                            this.uiAlertsService.addNewAlert({
                                type: 'success',
                                message: 'Rights tab successfully updated'
                            });
                        }
                        else {
                            this.uiAlertsService.addNewAlert({
                                type: 'success',
                                message: 'Update successful'
                            });
                        }
                        if (saveResult.warnings) {
                            this.uiAlertsService.createWarningAlerts(saveResult.warnings);
                        }
                    } else {
                        this.uiAlertsService.clearAndErrors(null, (resp as ISaveResult).errors);
                    }
                });
                promise.catch((err) => {
                    this.uiAlertsService.createErrorAlert(err);
                });
                promise.finally(() => {
                    for (let i = 0; i < this.uiAlertsService.alerts.length; i += 1) {
                        if (this.uiAlertsService.alerts[i].message === 'Saving...') {
                            this.uiAlertsService.closeAlert(i);
                        }
                    }
                    this.planService.isInitialized.initialized = true;

                });
            } else {
                this.planService.validationContext.persistTabErrors = true;
                this.uiAlertsService.addNewAlert({
                    type: 'danger',
                    message: 'There are missing fields required for save. See the tabs and fields indicated below.'
                });
                this.$scope.$broadcast('manualValidation', true);
            }
        }

        createPlan() {
            this.planService.isInitialized.initialized = false;

            const promise = this.planSvc.createPlan(this.combinedPlan);
            promise.then(resp => {
                const saveResult = (resp as ISaveResult);
                if (saveResult.successful || saveResult.successfulWithWarnings) {
                    // reload the user profile to update max share precision for the session
                    this.profileState.reload(true).then(() => {
                        if (this.shouldExitAfterOperation) {
                            window.location.href = './Index';
                            return;
                        }

                        const url = this.isProposed
                            ? `/em/Settings/Plan/Detail/${resp.createdPlanId}?proposed=true#/${this.$state.current.name}`
                            : `/em/Settings/Plan/Detail/${resp.createdPlanId}#/${this.$state.current.name}`;

                        window.location.href = url;
                    });

                    const alert = {} as IAlert;

                    alert.message = 'Plan created successfully';
                    this.planService.planDetail.id = resp.createdPlanId;
                    this.planService.planDetail.sequenceNumber = resp.createdSequenceNumber;
                    this.isNewPlan = false;

                    // totango tacking
                    if (useTotango) {
                        totango.track('Update Plan', totangoModules.setting);
                    }

                    alert.type = 'success';
                    this.uiAlertsService.addNewAlert(alert);
                    if (saveResult.warnings) {
                        this.uiAlertsService.createWarningAlerts(saveResult.warnings);
                    }
                } else {
                    this.uiAlertsService.clearAndErrors(null, (resp as ISaveResult).errors);
                }

            });
            promise.catch((err) => {
                this.uiAlertsService.createErrorAlert(err);
            });
            promise.finally(() => {
                for (let i = 0; i < this.uiAlertsService.alerts.length; i += 1) {
                    if (this.uiAlertsService.alerts[i].message === 'Saving...') {
                        this.uiAlertsService.closeAlert(i);
                    }
                }
                this.planService.isInitialized.initialized = true;
            });
        }

        savePlan() {
            this.persistPlan(false);
        }

        savePlanAndExit() {
            this.persistPlan(true);
        }

        exit() {
            if (this.hasNoId()) {
                window.location.href = './Index';
            } else {
                window.location.href = '../Index';
            }

        }

        private getIsNewPlan(planId) {
            if (isNaN(planId)) {
                return true;
            } else if (planId > 0) {
                return false;
            }
            return true;
        }

        private hasNoId() {
            const currentPathArray = window.location.pathname.split('/');
            const pathId = Number(currentPathArray.pop());
            if (isNaN(pathId)) {
                return true;
            } else if (pathId > 0) {
                return false;
            }
            return true;
        }
    }

    (() => {
        angular.module('settings.plans')
            .controller('settingsPlansHeaderController', SettingsPlansHeaderController);

    })();

}
