(function () {
    angular.module("settings.esppplans").controller("settingsESPPPlansAccountingController", ctrlFn);
    ctrlFn.$inject = ["esppPlansService", "$scope", "validationService"];

    function ctrlFn(esppPlansService, $scope, validationService) {
        var vm = this;
        vm.valSvc = validationService;
        vm.esppPlanService = esppPlansService;
        vm.esppPlanService.validationContext.activeForm = 'Accounting';
        vm.safeForReadOnly = !esppPlansService.accessRestrictionConfigurations.readonlyGroups.includes(AccessRestrictionGroupComponents.ESPPPlanAccounting);

        vm.blackScholesCalcTypeItems = [
            "Type A",
            "Type B"
        ];

        vm.accountingChoiceItems = [
            "Graded Amortization",
            "Modified Straight-Line Amortization",
            "Pure Straight-Line Amortization"
        ];
    }



})();