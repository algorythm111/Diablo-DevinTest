(function () {
    angular.module("settings.plans")
    .controller("settingsPlansDEUController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["planSvc", "$scope", "validationService"];
    function ctrlFn(planSvc, $scope, validationService) {
        var me = this;

        // ng-options arrays for select elements
        this.deuRateOptions = ["N/A", "Either Cash Or Stock", "Cash", "Stock"];
        this.deuVestingMethodOptions = ["Entire Schedule", "Remaining Schedule"];
        
        me.valSvc = validationService;
        me.planService = planSvc;
        me.planService.validationContext.activeForm = 'DividendEquivalents';

        var pathArray = window.location.pathname.split('/');
        var planId = pathArray.pop();        

        if (planId === "Detail") {
            planSvc.loadDefaults();
        }
        else if (me.planService.planId !== planId) {
            planSvc.initializeData(planId);
        };

        // validation
        $scope.$watch('deuForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                me.planService.validationContext.deuForm = value;

                //Force the field validation
                if (me.planService.validationContext.persistTabErrors) {
                    me.valSvc.setFormDirty($scope.deuForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            me.valSvc.setFormDirty($scope.deuForm);
        });

    }
})();