"use strict";
(function () {
    'use strict';
    angular.module('settings.util').controller('utilRuleListController', ctrlFn);
    ctrlFn.$inject = ["utilitiesMainSvc", "retirementEligibilitySvc", "$state", "uiAlertsService"];
    function ctrlFn(utilitiesMainSvc, retirementEligibilitySvc, $state, uiAlertsService) {
        var vm = this;
        vm.utilitiesMainService = utilitiesMainSvc;
        vm.datasourcepromise = retirementEligibilitySvc.getRules();
        uiAlertsService.clearAlerts();
        vm.selectedTaxItems = [];
        vm.pageName = "Rules";
        vm.spinner = {
            active: true
        };
        vm.columnDefs = [
            { field: 'name', displayName: 'NAME', visible: true }
        ];
        vm.viewDetail = function (rowEntity) {
            $state.go("RetirementEligibility.RuleDetails", { id: rowEntity.id });
        };
        vm.utilitiesMainService.isInitialized.intialized = true;
        vm.addNew = function () {
            $state.go("RetirementEligibility.RuleDetails");
        };
        vm.setRefreshAfterDelFn = function (directiveFn) {
            vm.refreshAfterDelDirFn = directiveFn;
        };
        vm.actionList = [
            {
                displayName: "Create New",
                action: vm.addNew,
                safeForReadOnly: false
            }
        ];
    }
})();
//# sourceMappingURL=settings.util.retirementeligibility.ctrl.ruleList.js.map