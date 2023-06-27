(function() {
    angular.module("settings.plans")
        .controller("settingsPlansTerminationController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["planSvc", "$scope", "validationService", "uiAlertsService", "$uibModal"];
    function ctrlFn(planSvc, $scope, validationService, uiAlertsService, $uibModal) {
        var me = this;
        me.valSvc = validationService;
        me.planService = planSvc;
        me.planService.validationContext.activeForm = 'Termination';

        var pathArray = window.location.pathname.split('/');
        var planId = pathArray.pop();

        if (planId === "Detail") {
            planSvc.loadDefaults();
        } else if (me.planService.planId !== planId) {
            planSvc.initializeData(planId);
        }

        this.terminationExercisePeriodOptions = ["Days", "Months"];

        this.getTerminationActionOptions = function(terminationConfig) {
            var ngOptions = ["Forfeit", "Accelerate", "Continue Vest"];

            if (!!terminationConfig && terminationConfig.awardType === "PSU") {
                ngOptions.push("Prorate with Continue Vest");
            }

            return ngOptions;
        };

        $scope.prorateContinueVestAlert = function(value) {
            uiAlertsService.clearAlerts();
            if (value === "Prorate with Continue Vest")
                // new custom notification pop up
                $uibModal.open({
                    templateUrl: '/em/Areas/Settings/Angular/Plans/settings.plans.modal.prorateContinueVestConfirm.html',
                    controller: 'settingsplansprorateContinueVestConfirmController',
                    controllerAs: 'ctrl',
                    size: 'sm'
                });
        };

        me.filterPiusFromTermSettings = function() {
            var filtered = me.planService.planTerminationConfigs.filter(function(item) {
                return item.awardType !== 'PIU';
            });
            return filtered;
        };

        // validation
        $scope.$watch('termForm.$valid', function(value) {
            if (!angular.isUndefined(value)) {
                me.planService.validationContext.termForm = value;

                //Force the field validation
                if (me.planService.validationContext.persistTabErrors) {
                    me.valSvc.setFormDirty($scope.termForm);
                }
            }
        });

        $scope.$on("manualValidation", function(event, data) {
            me.valSvc.setFormDirty($scope.termForm);
        });

    }
})();