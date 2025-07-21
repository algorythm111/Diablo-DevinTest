(() => {
    class AdminGrantsDetailsController {
        public loadingMarketPrice = false;
        public loadingRate = false;
        public isPerformanceCycleDisabled = true;
        public isPIULast = false;
        public newGrant = {};
        public employeeAwardAccountingMethods = ["Fixed", "Variable"];
        public asOfDateBuffer = new Date();

        static readonly $inject = [
            "grantService",
            "grantValidationService",
            "$scope",
            "validationService",
            "$timeout",
            "grantGateway",
            "$localStorage"
        ];

        constructor(
            public readonly grantService: GrantService, // used in html template!
            private readonly valSvc: GrantValidationService,
            private readonly $scope,
            private readonly validationService: ValidationService,
            private readonly $timeout: ng.ITimeoutService,
            private readonly grantGateway,
            private readonly $localStorage: LocalStorageService,
        ) {

            // validation
            this.$scope.$watch('newGrantDetailsForm.$valid', (value) => {

                if (angular.isDefined(value)) {
                    this.valSvc.validationContext.newGrantDetailsForm = value;

                    //Force the field validation
                    if (this.valSvc.validationContext.persistTabErrors) {
                        validationService.setFormDirty($scope.newGrantDetailsForm);
                    }
                }
            });

            this.$scope.$on("manualValidation", () => {
                validationService.setFormDirty($scope.newGrantDetailsForm);
            });
        }

        public show() {
            console.log(this.grantService);
        }

        public selectGrantPriceInputCurrency(isoSymbol: string) {
            this.grantService.grant.grantPriceInput.currency = isoSymbol;
        }

        public loadMarketPrice() {
            if (this.loadingMarketPrice
                || (this.grantService.useMulticurrencyLayout
                    && !(this.grantService.grant.stockExchangeCurrency
                        && this.grantService.grant.grantPriceInput.currency))) return;
            const planField = this.$scope.newGrantDetailsForm.stockIncentivePlan;
            const grantDateField = this.$scope.newGrantDetailsForm.grantDate;
            if (planField.$valid && grantDateField.$valid) {
                this.loadingMarketPrice = true;
                const marketPricePromise = this.grantService
                    .getMarketPrice(this.grantService.grant.grantDate, this.grantService.grant.planId, this.grantService.grant.awardType);
                marketPricePromise.then((result) => {
                    this.grantService.grant.marketPriceAtAward = result.value;
                    if (this.grantService.grant.awardType !== "PIU") {
                        this.grantService.grant.grantPrice = result.value;
                    }
                    if (this.grantService.useMulticurrencyLayout) {
                        this.loadingRate = true;
                        this.grantService.getExchangeRate(
                            this.grantService.grant.grantPriceInput.currency,
                            this.grantService.grant.stockExchangeCurrency,
                            this.grantService.grant.grantDate as Date
                        ).then(rate => this.grantService.grant.grantPriceInput.value = result.value / rate)
                            .catch(() => this.grantService.grant.grantPriceInput.value = null)
                            .finally(() => this.loadingRate = false);
                    }
                });
                marketPricePromise.finally(() => {
                    this.loadingMarketPrice = false;
                });
            } else {
                this.validationService.setFieldDirty(planField);
                this.validationService.setFieldDirty(grantDateField);
            }
        }

        public loadDefaultGrantAction() {

            if (this.grantService.grant.planId) {
                this.grantService.grant.HasRules =this.grantService.awardOptions.basePlans.filter(plan => plan.id == this.grantService.grant.planId)[0]?.hasRules;
                if (!this.grantService.grant.HasRules && this.grantService.grant.taxationRetirementEligible)
                    this.grantService.grant.taxationRetirementEligible = false;

                const plan = this.grantService.awardOptions.basePlans.find(plan => plan.id == this.grantService.grant.planId);
                if (this.grantService.showMergingAndAcquisation) {
                    this.grantService.grant.enableMergingAndAcquisation = plan.enableMergingAndAcquisation ? true : false;
                }
            }
            const index = this.grantService.awardOptions.grantTypes.findIndex(item => item === 'PIU');
            if (this.grantService.grant.planId && this.grantService.awardOptions.basePlans.filter(plan => plan.id == this.grantService.grant.planId)[0].enablePiu == 'N') {
                if (index >= 0)
                    this.grantService.awardOptions.grantTypes.splice(index, 1);
            }
            else {
                if (index < 0)
                    this.grantService.awardOptions.grantTypes.push('PIU');
            }

            this.grantService.grant.performanceCycleSegments = [];

            this.setNoSecurityCurrencyValidity(true);
            if (this.grantService.grant.planId) {
                const planPromise = this.grantGateway.getPlan(this.grantService.grant.planId);
                planPromise.then((result) => {
                    const plan = result;
                    if (plan && this.grantService.isMultiCurrencyEnabled) {
                        this.grantService.grant.stockExchangeCurrency = plan.security?.stockExchangeCurrency;
                        if (!this.grantService.grant.stockExchangeCurrency) {
                            this.setNoSecurityCurrencyValidity(false);
                        }

                        if (this.grantService.useMulticurrencyLayout) {
                            this.grantService.grant.grantPriceInput.currency = plan.planCurrency
                                || this.$localStorage.userProfileLocal.companyCurrencySettings.currencies[0].isoSymbol;
                            this.updateGrantPrice();
                        }
                    }
                    if (plan && plan.amortizeExpenseAsOf) {
                        this.grantService.grant.expenseStartType = plan.amortizeExpenseAsOf;
                    }
                    if (plan && plan.piuVestingType) {
                        this.grantService.grant.piuVestingType = plan.piuVestingType;
                    }
                    if (plan && plan.enablePiu) {
                        this.grantService.grant.enablePiu = plan.enablePiu;
                        this.grantService.enablePiu = plan.enablePiu;
                    } else {
                        this.grantService.grant.enablePiu = null;
                        this.grantService.enablePiu = null;
                    }
                    if (plan && plan.piuDistributionMethod) {
                        this.grantService.grant.piuDistributionMethod = plan.piuDistributionMethod;
                        this.grantService.piuPlanDistributionMethod = plan.piuDistributionMethod;
                    } else {
                        this.grantService.grant.piuDistributionMethod = null;
                        this.grantService.piuPlanDistributionMethod = null;
                    }
                    if (plan && plan.piuReq100PctVesting) {
                        this.grantService.grant.piuReq100PctVesting = plan.piuReq100PctVesting;
                    } else {
                        this.grantService.grant.piuReq100PctVesting = false;
                    }
                    if (plan && this.grantService.grant.awardType == "PIU") {
                        if (plan.piuDistributionMethod === "Cash" && plan.piuCashDistAccountingMethod && this.employeeAwardAccountingMethods.indexOf(plan.piuCashDistAccountingMethod) > -1) {
                            this.grantService.grant.employeeAwardAccountingMethod = plan.piuCashDistAccountingMethod;
                        } else if (plan.piuDistributionMethod === "Stock" && plan.piuStockDistAccountingMethod && this.employeeAwardAccountingMethods.indexOf(plan.piuStockDistAccountingMethod) > -1) {
                            this.grantService.grant.employeeAwardAccountingMethod = plan.piuStockDistAccountingMethod;
                        }
                    }
                    this.grantService.grant.grantActionSetup = plan.defaultGrantActionSetup;
                });
            }
        }

        public filterForSelectedPlan() {
            return (cycle) => {
                if (!this.grantService.grant.planId) {
                    return true;
                }
                return Object.keys(cycle.stockOptionPlans).indexOf(this.grantService.grant.planId.toString()) > -1;
            }
        }

        public performanceCycleSelector() {

            const templateId = this.grantService.grant.vestingTemplateId as number;
            let invalidTemplateId = true;
            let invalidPerformanceScheduleId = true;
            this.grantService.grant.performanceCycleSegments = [];

            if (this.grantService.grant.performanceAwardType === 'Multiplier' && templateId == null) {
                this.isPerformanceCycleDisabled = true;                
                this.grantService.grant.isHybridModel = false;
                this.grantService.grant.vestingTemplateId = this.grantService.grant.performanceScheduleId;
            }

            if (this.grantService.grant.performanceAwardType === 'Multiplier' && templateId >= 0) {

                this.isPerformanceCycleDisabled = true;
                this.grantService.grant.isHybridModel = false;
                this.grantService.grant.performanceScheduleId = templateId;
            }
            else if (this.grantService.grant.performanceAwardType === 'Banking') {

                this.grantService.grant.isHybridModel = false;
                this.isPerformanceCycleDisabled = false;

                // reset vesting template id if the id is not in the current option list. Doing so triggers the validation when click save.
                for (let i = 0, j = this.grantService.awardOptions.singleSegmentVestingTemplates.length; i < j; i++) {
                    if (this.grantService.grant.vestingTemplateId ===
                        this.grantService.awardOptions.singleSegmentVestingTemplates[i].id) {
                        invalidTemplateId = false;
                        break;
                    }
                }

                if (invalidTemplateId) {
                    this.grantService.grant.vestingTemplateId = null;
                }

                // reset performance schedule(cycle) id if the id is not in the current option list. Doing so triggers the validation when click save.
                for (let k = 0, m = this.grantService.awardOptions.performanceSchedules.length; k < m; k++) {
                    if (this.grantService.grant.performanceScheduleId ===
                        this.grantService.awardOptions.performanceSchedules[k].id) {
                        invalidPerformanceScheduleId = false;
                        break;
                    }
                }

                if (invalidPerformanceScheduleId) {
                    this.grantService.grant.performanceScheduleId = null;
                }
            }
            else if (this.grantService.grant.performanceAwardType === 'Hybrid' ) {
                this.grantService.grant.isHybridModel = true;
            }
        }

        /** On grantDate change */
        public resettingDates() {
            this.$timeout(() => {
                this.grantService.grant.vestingStartDate = angular.copy(this.grantService.grant.grantDate);
                this.grantService.grant.accountingCreateDate = angular.copy(this.grantService.grant.grantDate);
                this.updateGrantPrice();
            }, 0);
        }

        /** On grantType change */
        public resettingFields() {
            if (this.grantService.grant.awardType === 'PIU') {
                this.grantService.awardOptions.plans = this.grantService.awardOptions.basePlans.filter(plan => plan.enablePiu == 'Y');
                this.isPIULast = true;
            }
            else if (this.isPIULast) {
                this.grantService.awardOptions.plans = this.grantService.awardOptions.basePlans;
                this.isPIULast = false;
            }
            this.grantService.grant.performanceAwardType = null;
            this.grantService.grant.performanceScheduleId = null;
            this.grantService.grant.vestingTemplateId = null;
            this.grantService.grant.isHybridModel = false;
            this.grantService.grant.employeeAwardAccountingMethod = "Fixed";
            this.grantService.grant.taxationRetirementEligible = false;
            this.loadDefaultGrantAction();
        }

        public resetHybridPerfCycles() {
            if(this.grantService.grant.isHybridModel)
                this.grantService.grant.performanceCycleSegments = [];
        }
        

        /** On grant price input currency change */
        public changeGrantPriceInputCurrency(isoSymbol: string) {
            this.grantService.grant.grantPriceInput.currency = isoSymbol;
            const grantPriceInputControl = this.$scope.newGrantDetailsForm.grantPriceInput as ng.INgModelController;
            grantPriceInputControl.$setDirty();
            this.updateGrantPrice();
        }

        public calculateGrantPrice() {
            this.grantService.calculateGrantPrice(this.grantService.grant);
            this.setNoExchangeRateValidity(true);
        }

        public calculateExchangeRate() {
            this.grantService.calculateExchangeRate(this.grantService.grant);
            this.setNoExchangeRateValidity(true);
        }

        /** On grant price change */
        public updateGrantPrice() {
            this.loadingRate = true;
            this.grantService.changeGrantPriceInput(this.grantService.grant)
                .then(() => {
                    this.setNoExchangeRateValidity(true)
                })
                .catch((response: ng.IHttpResponse<never>) => {
                    if (response.status === 400) this.setNoExchangeRateValidity(false);
                })
                .finally(() => {
                    this.loadingRate = false;
                });
        }

        public isTaxationDateApplicable() {
            return this.grantService.enableRetirementEligibilityRule && this.grantService.grant.HasRules && ["ISO", "NQSO", "PNQ", "CSAR", "SSAR", "PIU", "PSU", "PSS", "CPSU"].indexOf(this.grantService.grant.awardType) < 0;
        }

        private setNoExchangeRateValidity(isValid: boolean) {

            if (!this.grantService.useMulticurrencyLayout) return;

            const validationErrorKey = "noExchangeRate";
            const planListControl = this.$scope.newGrantDetailsForm.stockIncentivePlan as ng.INgModelController;
            const grantDateControl = this.$scope.newGrantDetailsForm.grantDate as ng.INgModelController;
            const grantPriceInputControl = this.$scope.newGrantDetailsForm.grantPriceInput as ng.INgModelController;

            planListControl.$setValidity(validationErrorKey, isValid);
            grantDateControl.$setValidity(validationErrorKey, isValid);
            grantPriceInputControl.$setValidity(validationErrorKey, isValid);
        }

        private setNoSecurityCurrencyValidity(isValid: boolean) {
            const stockIncentivePlan = this.$scope.newGrantDetailsForm.stockIncentivePlan as ng.INgModelController;
            stockIncentivePlan.$setValidity("requireSecurityCurrency", isValid);
        }
    }

    angular.module('admin.grants').controller('adminGrantsDetailsController', AdminGrantsDetailsController);
})();