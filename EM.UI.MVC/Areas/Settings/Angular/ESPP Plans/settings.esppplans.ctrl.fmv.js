(function () {
    angular.module("settings.esppplans")
        .controller("settingsESPPPlansFMVController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["esppPlansService", "$scope", "validationService"];
    function ctrlFn(esppPlansService, $scope, validationService) {
        var me = this;
        me.valSvc = validationService;
        me.planService = esppPlansService;
        me.planService.validationContext.activeForm = 'FMV';
        console.log(me.planService.planFMVDefinitions);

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