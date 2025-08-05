(() => {

    interface IScope extends ng.IScope {
        accountingForm: ng.IFormController,
    }

    class SettingsPlansAccountingController {
        isEnchancedAccountingEnabled = false;        
        expenseAllocationOptions = ["Straight-Line", "Graded"];
        grantLifeModelOptions = ["Single Life", "Multiple Life"];
        pricingModelOptions = ["Black Scholes Model", "FASB Minimum Value Model"];
        cancellationExpenseTreatment: settings.plans.ICancellationExpenseTreatment[] = [];
        cancellationExpenseTreatmentEnum = settings.plans.CancellationExpenseTreatment;
        straightLineExpensingMethodOptions = [
            "Greater Of Pure Or ModifiedSL",
            "ISO/NQ Split Awards Use ModifiedSL",
            "All Awards Use Modified Straight Line"
        ];
        safeForReadOnly = false;
        public straightLineExpensingMethodDisabled: boolean = false;

        // Injection notation needed for proper minification
        static readonly $inject = [
            "planSvc",
            "$scope",
            "validationService",
            "$localStorage"
        ];

        constructor(
            private readonly planService: settings.plans.PlanService,
            private readonly $scope: IScope,
            private readonly valSvc: ValidationService,
            private readonly $localStorage: LocalStorageService
        ) {

            this.planService.validationContext.activeForm = 'Accounting';
            this.isEnchancedAccountingEnabled = this.$localStorage.userProfileLocal?.enhancedAccountingEnabled;
            // validation
            this.$scope.$watch('accountingForm.$valid', (value) => {
                if (!angular.isUndefined(value) && this.planService.isInitialized.initialized) {
                    this.planService.validationContext.accountingForm = !!value;

                    //Force the field validation
                    if (this.planService.validationContext.persistTabErrors) {
                        this.valSvc.setFormDirty(this.$scope.accountingForm);
                    }
                }
            });

            this.$scope.$on("manualValidation", (event, data) => {
                this.valSvc.setFormDirty(this.$scope.accountingForm);
            });

            this.$scope.$watch(
                () => this.planService.planDetail.calculateVolatilityDynamically,
                (newVal, oldVal) => {
                    if (newVal !== oldVal) {
                        if (!newVal) {
                            this.planService.planDetail.volatilityLookbackYears = null;
                        } else {
                            this.valSvc.setFormDirty(this.$scope.accountingForm.dynamicVolatilityLookbackYears);
                        }
                    }
                });

            this.$scope.$watchGroup([
                () => this.planService.planDetail.preAdoptionExpenseAllocation,
                () => this.planService.planDetail.postAdoptionExpenseAllocationNonPerformanceAwards,
                () => this.planService.planDetail.postAdoptionExpenseAllocationPerformanceAwards
            ], () => {
                this.checkAndResetStraightLineExpensingMethod();
            });


            this.getCancellationExpenseTreatment();

            this.safeForReadOnly = !this.planService.accessRestrictionConfigurations.readonlyGroups.includes(AccessRestrictionGroupComponents.PlanAccounting);
        }
        
        private getCancellationExpenseTreatment() {
            this.cancellationExpenseTreatment = Object.keys(this.cancellationExpenseTreatmentEnum)
                .filter(key => isNaN(Number(key)))
                .map(key => ({ name: key, id: this.cancellationExpenseTreatmentEnum[key] }));
        }

        private checkAndResetStraightLineExpensingMethod() {
            const plan = this.planService.planDetail;
            if (
                plan.preAdoptionExpenseAllocation === "Graded" &&
                plan.postAdoptionExpenseAllocationNonPerformanceAwards === "Graded" &&
                plan.postAdoptionExpenseAllocationPerformanceAwards === "Graded"
            ) {
                plan.straightLineExpensingMethod = "";
                this.straightLineExpensingMethodDisabled = true;
            } else {
                this.straightLineExpensingMethodDisabled = false;
            }
        }

    }

    angular.module("settings.plans")
        .controller("settingsPlansAccountingController", SettingsPlansAccountingController);

})();