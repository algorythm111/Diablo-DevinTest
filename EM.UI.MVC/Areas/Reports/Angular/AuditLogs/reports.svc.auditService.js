(function () {

    angular.module("reports.audit").service("auditSvc", svcFn);

    svcFn.$inject = ["auditGatewaySvc", "$state", "uiAlertsService"];
    function svcFn(auditGatewaySvc, $state, uiAlertsService) {
        var vm = this;
        vm.gateway = auditGatewaySvc;
        vm.isInitialized = false;
        vm.nodeSelected = null;
        vm.typeSelected = null;
        vm.treeSelected = null;
        vm.tableSelected = null;
        vm.treeTypes = {};
        vm.tableTypes = {};
        vm.filterTypes = {};
        vm.filterValues = {};

        vm.nextStep = function() {
            uiAlertsService.clearAlerts();
            $state.go("Records");
        };

        vm.previousStep = function() {
            uiAlertsService.clearAlerts();
            $state.go("Filters");
        };

        vm.loadColumnDef = function() {
            return vm.gateway.getColumnDefinitions(vm.tableSelected);
        };

        vm.loadAuditRecords = function (pageSize, pageNum, filters) {
            return vm.gateway.getAuditRecords(pageSize, pageNum, {
                 TableName: vm.tableSelected,
                 JoinInfo: null,
                 Filters: null
            },
            JSON.stringify(filters));
        }

        vm.loadAuditTypes = function() {
            return vm.gateway.getAuditTypes();
        }
    }
})();