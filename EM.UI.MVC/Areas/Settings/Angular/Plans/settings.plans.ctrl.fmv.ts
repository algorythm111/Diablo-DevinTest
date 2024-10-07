(() => {

    interface IScope extends ng.IScope {
        fmvForm: ng.IFormController,
    }

    class SettingsPlansFMVController {
        basisOptions = ["Average", "Close", "Special"];
        priceDayOptions = ["Prior Day", "Transaction Day"];
        exchangeClosedRuleOptions = ["First Business Day Prior", "Next Business Day After"];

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
            this.planService.validationContext.activeForm = 'FMV';

            // validation
            this.$scope.$watch('fmvForm.$valid', (value) => {
                if (!angular.isUndefined(value) && this.planService.isInitialized.initialized) {
                    this.planService.validationContext.fmvForm = !!value;

                    //Force the field validation
                    if (this.planService.validationContext.persistTabErrors) {
                        this.valSvc.setFormDirty(this.$scope.fmvForm);
                    }
                }
            });

            this.$scope.$on("manualValidation", (event, data) => {
                this.valSvc.setFormDirty(this.$scope.fmvForm);
            });
        }
    }

    angular.module("settings.plans")
        .controller("settingsPlansFMVController", SettingsPlansFMVController);

})();