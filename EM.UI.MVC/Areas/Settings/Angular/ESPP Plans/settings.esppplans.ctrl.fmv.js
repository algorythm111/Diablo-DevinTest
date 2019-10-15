(function () {
    angular.module("settings.esppplans")
        .controller("settingsESPPPlansFMVController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["esppPlansService", "$scope", "validationService", "isReadOnly"];
    function ctrlFn(esppPlansService, $scope, validationService, isReadOnly) {
        var vm = this;
        vm.valSvc = validationService;
        vm.planService = esppPlansService;
        vm.planService.validationContext.activeForm = 'FMV';
        vm.safeForReadOnly = isReadOnly.getReadOnly();

        // validation
        $scope.$watch('fmvForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.planService.validationContext.fmvForm = value;

                //Force the field validation
                if (vm.planService.validationContext.persistTabErrors) {
                    vm.valSvc.setFormDirty($scope.fmvForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.fmvForm);
        });


    }
})();