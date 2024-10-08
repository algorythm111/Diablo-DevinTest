(() => {
    interface IScope extends ng.IScope {
        termForm: ng.IFormController,
        prorateContinueVestAlert: (value: string) => void,
    }

    class SettingsPlansTerminationController {

        terminationExercisePeriodOptions = ["Days", "Months"];

        // Injection notation needed for proper minification
        static readonly $inject = [
            "planSvc",
            "$scope",
            "validationService",
            "uiAlertsService",
            "$uibModal",
        ];

        constructor(
            private readonly planService: settings.plans.PlanService,
            private readonly $scope: IScope,
            private readonly valSvc: ValidationService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $uibModal: ng.ui.bootstrap.IModalService,
        ) {
            this.planService.validationContext.activeForm = 'Termination';

            this.$scope.prorateContinueVestAlert = (value: string) => {
                this.uiAlertsService.clearAlerts();
                if (value === "Prorate with Continue Vest")
                    // new custom notification pop up
                    this.$uibModal.open({
                        templateUrl: '/em/Areas/Settings/Angular/Plans/settings.plans.modal.prorateContinueVestConfirm.html',
                        controller: 'settingsplansprorateContinueVestConfirmController',
                        controllerAs: 'ctrl',
                        size: 'sm'
                    });
            };

            // validation
            this.$scope.$watch('termForm.$valid', (value) => {
                if (!angular.isUndefined(value) && this.planService.isInitialized.initialized) {
                    this.planService.validationContext.termForm = !!value;

                    //Force the field validation
                    if (this.planService.validationContext.persistTabErrors) {
                        this.valSvc.setFormDirty(this.$scope.termForm);
                    }
                }
            });

            this.$scope.$on("manualValidation", (event, data) => {
                this.valSvc.setFormDirty(this.$scope.termForm);
            });
        }

        getTerminationActionOptions = (terminationConfig) => {
            const ngOptions = ["Forfeit", "Accelerate", "Continue Vest"];

            if (terminationConfig?.awardType === "PSU") {
                ngOptions.push("Prorate with Continue Vest");
            }

            return ngOptions;
        };

        filterPiusFromTermSettings = () => {
            const filtered = this.planService.planTerminationConfigs.filter((item) => {
                return item.awardType !== 'PIU';
            });
            return filtered;
        };
    }

    angular.module("settings.plans").controller("settingsPlansTerminationController", SettingsPlansTerminationController);

})();