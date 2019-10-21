(function () {
    angular.module("settings.esppplans").controller("settingsESPPPlansAccountingController", ctrlFn);
    ctrlFn.$inject = ["esppPlansService", "$scope", "validationService", "isReadOnly"];

    function ctrlFn(esppPlansService, $scope, validationService, isReadOnly) {
        var vm = this;
        vm.valSvc = validationService;
        vm.esppPlanService = esppPlansService;
        vm.esppPlanService.validationContext.activeForm = 'Accounting';
        vm.safeForReadOnly = isReadOnly.getReadOnly();
        console.log("accounting context: " + currentContext.get());
        console.log("safeForReadOnly: " + vm.safeForReadOnly);
    }

})();