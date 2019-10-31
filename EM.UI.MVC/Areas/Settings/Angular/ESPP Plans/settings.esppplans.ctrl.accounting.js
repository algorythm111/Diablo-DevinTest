(function () {
    angular.module("settings.esppplans").controller("settingsESPPPlansAccountingController", ctrlFn);
    ctrlFn.$inject = ["esppPlansService", "$scope", "validationService"];

    function ctrlFn(esppPlansService, $scope, validationService) {
        var vm = this;
        vm.valSvc = validationService;
        vm.esppPlanService = esppPlansService;
        vm.esppPlanService.validationContext.activeForm = 'Accounting';
    }



})();