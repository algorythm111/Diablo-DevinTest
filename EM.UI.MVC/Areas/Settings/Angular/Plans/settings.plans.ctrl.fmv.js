(function () {
    angular.module("settings.plans")
    .controller("settingsPlansFMVController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["planSvc", "$scope", "validationService"];

    function ctrlFn(planSvc, $scope, validationService) {

        this.basisOptions = ["Average", "Close", "Special"];
        this.priceDayOptions = ["Prior Day", "Transaction Day"];
        this.exchangeClosedRuleOptions = ["First Business Day Prior", "Next Business Day After"];

        var me = this;
        me.valSvc = validationService;
        me.planService = planSvc;
        me.planService.validationContext.activeForm = 'FMV';

        var pathArray = window.location.pathname.split('/');
        var planId = pathArray.pop();        

        if (planId === "Detail") {
            planSvc.loadDefaults();
        }
        else if (me.planService.planId !== planId) {
            planSvc.initializeData(planId);
        };

        // validation
        $scope.$watch('fmvForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                me.planService.validationContext.fmvForm = value;

                //Force the field validation
                if (me.planService.validationContext.persistTabErrors) {
                    me.valSvc.setFormDirty($scope.fmvForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            me.valSvc.setFormDirty($scope.fmvForm);
        });

    }
})();