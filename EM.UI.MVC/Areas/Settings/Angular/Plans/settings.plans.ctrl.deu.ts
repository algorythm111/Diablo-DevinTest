(() => {
    interface IScope extends ng.IScope {
        deuForm: ng.IFormController,
    }

    class SettingsPlansDEUController {

        deuRateOptions = ["N/A", "Either Cash Or Stock", "Cash", "Stock"];
        deuVestingMethodOptions = ["Entire Schedule", "Remaining Schedule"];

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
            this.planService.validationContext.activeForm = 'DividendEquivalents';

            // validation
            this.$scope.$watch('deuForm.$valid', (value) => {
                if (!angular.isUndefined(value) && this.planService.isInitialized.initialized) {
                    this.planService.validationContext.deuForm = !!value;

                    //Force the field validation
                    if (this.planService.validationContext.persistTabErrors) {
                        this.valSvc.setFormDirty(this.$scope.deuForm);
                    }
                }
            });

            this.$scope.$on("manualValidation", (event, data) => {
                this.valSvc.setFormDirty(this.$scope.deuForm);
            });
        }
    }

    angular.module("settings.plans")
        .controller("settingsPlansDEUController", SettingsPlansDEUController);
})();