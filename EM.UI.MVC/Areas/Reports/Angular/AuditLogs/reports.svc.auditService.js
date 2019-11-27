(function () {

    angular.module("reports.audit").service("auditSvc", svcFn);

    svcFn.$inject = ["auditGatewaySvc", "$state", "uiAlertsService"];
    function svcFn(auditGatewaySvc, $state, uiAlertsService) {
        var vm = this;
        vm.gateway = auditGatewaySvc;
        vm.isInitialized = false;
        vm.treePlugin = null;
        vm.nodeSelected = null;
        vm.typeSelected = null;
        vm.treeSelected = null;
        vm.treeTypes = {};
        vm.filterTypes = {};
        vm.filterValues = {};
        
        vm.nextStep = function() {
            uiAlertsService.clearAlerts();
            vm.removeBlankFilters();
            $state.go("Records");
        };

        vm.previousStep = function() {
            uiAlertsService.clearAlerts();
            $state.go("Filters");
        };

        vm.hasFilterValues = function () {
            return Object.keys(vm.filterValues).length > 0;
        };

        vm.removeBlankFilters = function() {
            var tempFilterValues = {};
            angular.forEach(vm.filterValues, function (value, key) {
                if (value) {
                    tempFilterValues[key] = value;
                }
            });
            vm.filterValues = tempFilterValues;
        };

        vm.loadColumnDef = function () {
            return vm.gateway.getColumnDefinitions(vm.tableSelected);
        };

        vm.loadAuditRecords = function (pageSize, pageNum, filters, sort) {
            return vm.gateway.getAuditRecords(pageSize, pageNum, vm.nodeSelected.nodeDataItem.data.nodeId, JSON.stringify(filters), sort);
        };

        vm.loadAuditTypes = function () {
            return vm.gateway.getAuditTypes();
        };

        vm.loadTabCounts = function(filters) {
            return vm.gateway.getTabCounts(vm.nodeSelected.nodeDataItem.data.nodeId, filters);
        };


        vm.loadCurrentRecord = function (filters) {
            return vm.gateway.getCurrentRecord(vm.nodeSelected.nodeDataItem.data.nodeId, filters);
        }
    }
})();