(function () {
    angular.module("settings.esppplans").controller("settingsESPPPlansAccountingController", ctrlFn);
    ctrlFn.$inject = ["esppPlansService", "$scope", "validationService", "$state"];

    function ctrlFn(esppPlansService, $scope, validationService, $state) {
        var vm = this;
        vm.valSvc = validationService;
        vm.esppPlanService = esppPlansService;
        vm.esppPlanService.validationContext.activeForm = 'Accounting';
    }



})();