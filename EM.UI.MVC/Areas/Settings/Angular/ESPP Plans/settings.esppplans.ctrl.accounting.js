(function () {
    angular.module("settings.esppplans").controller("settingsESPPPlansAccountingController", ctrlFn);
    ctrlFn.$inject = ["esppPlansService", "$scope", "validationService", "$state"];

    function ctrlFn(esppPlansService, $scope, validationService, $state) {
        var vm = this;
        vm.valSvc = validationService;
        vm.esppPlanService = esppPlansService;
        vm.esppPlanService.validationContext.activeForm = 'Accounting';
        vm.currentState = $state;

        $scope.$watch(function () {
            return vm.currentState.current.name;
        },
            function () {
                if (vm.currentState.current.name) {
                    console.log("current state in acct: ", vm.currentState.current.name);
                    console.log("current context in acct: ", currentContext.get());
                }
            });
    }



})();