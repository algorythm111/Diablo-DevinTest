(() => {

    interface IScope extends ng.IScope {
        accountingForm: ng.IFormController,
    }

    class SettingsPlansAccountingController {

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

        // Injection notation needed for proper minification
        static readonly $inject = [
            "planSvc",
            "$scope",
            "validationService",
        ];

        constructor(
            private readonly planService: settings.plans.PlanService,
            private readonly $scope: IScope,
            private readonly valSvc: ValidationService,
        ) {

            this.planService.validationContext.activeForm = 'Accounting';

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

            this.getCancellationExpenseTreatment();
        }

        //private getEnumValues<ICancellationExpenseTreatment>(enumType: ICancellationExpenseTreatment): { name: string, id: number }[] {
        //    return Object.keys(enumType)
        //        .filter(key => isNaN(Number(key)))
        //        .map(key => ({ name: key, id: (enumType as number)[key] }));
        //}

        private getCancellationExpenseTreatment() {
            this.cancellationExpenseTreatment = Object.keys(this.cancellationExpenseTreatmentEnum)
                .filter(key => isNaN(Number(key)))
                .map(key => ({ name: key, id: this.cancellationExpenseTreatmentEnum[key] }));
        }
    }

    angular.module("settings.plans")
        .controller("settingsPlansAccountingController", SettingsPlansAccountingController);

})();