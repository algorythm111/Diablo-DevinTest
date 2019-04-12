(function () {
    angular.module("settings.esppplans").controller("settingsESPPPlansAccountingController", ctrlFn);
    ctrlFn.$inject = ["esppPlansService", "$scope", "validationService"];

    function ctrlFn(esppPlansService, $scope, validationService) {
        var me = this;
        me.valSvc = validationService;
        me.esppPlanService = esppPlansService;
        me.esppPlanService.validationContext.activeForm = 'Accounting';
    }

})();