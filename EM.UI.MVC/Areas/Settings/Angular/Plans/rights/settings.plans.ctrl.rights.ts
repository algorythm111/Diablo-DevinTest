(() => {

    interface IScope extends ng.IScope {
        rightsForm: ng.IFormController;
    }

    class SettingsPlansRightsController implements ng.IController {

        public readonly yesNoOptions = [
            { value: true, label: 'Yes' },
            { value: false, label: 'No' }
        ];

        static readonly $inject = [
            "planSvc",
            "$scope",
            "validationService",
        ];

        constructor(
            public readonly planService: settings.plans.PlanService, // planService is referenced in html template 
            private readonly $scope: IScope,
            private readonly validationService: ValidationService,
        ) {
            this.planService.validationContext.activeForm = 'Rights';

            this.$scope.$watch('rightsForm.$valid', (value) => {
                if (!angular.isUndefined(value)) {
                    this.planService.validationContext.rightsForm = !!value;

                    //Force the field validation
                    if (this.planService.validationContext.persistTabErrors) {
                        this.validationService.setFormDirty($scope.rightsForm);
                    }
                }
            });

            $scope.$on("manualValidation", (event, data) => {
                this.validationService.setFormDirty($scope.rightsForm);
            });
        }

        get showAccelerationPercent() {
            return this.planService.planDetail.vestingAccelerates;
        }
    }

    angular.module("settings.plans")
        .controller("settingsPlansRightsController", SettingsPlansRightsController);
})();

