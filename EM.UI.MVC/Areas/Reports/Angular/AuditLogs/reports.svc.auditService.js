(function () {

    angular.module("reports.audit").service("auditSvc", svcFn);

    svcFn.$inject = ["auditGatewaySvc", "$state", "uiAlertsService"];
    function svcFn(auditGatewaySvc, $state, uiAlertsService) {
        var vm = this;
        vm.gateway = auditGatewaySvc;
        vm.isInitialized = false;
        vm.treePlugin = null;
        vm.rooteNodeId = null;
        vm.nodeSelected = null;
        vm.typeSelected = null;
        vm.treeSelected = null;
        vm.activeTab = null;
        vm.treeTypes = {};
        vm.filters = [];
        vm.filterValues = {};
        vm.defaultFilters = ['transdate', 'ahloginid', 'ahfirstname', 'ahlastname'];
        
        vm.nextStep = function() {
            uiAlertsService.clearAlerts();
            vm.removeBlankFilters();
            vm.activeTab = vm.nodeSelected.nodeDataItem.data;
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
                if (value && (vm.filters.includes(key) || vm.defaultFilters.includes(key))) {
                    tempFilterValues[key] = value;
                    //if (key.toLowerCase() !== 'transdate') {
                    //    tempFilterValues[key] = value;
                    //} else if (value[0] || value[1]) {
                    //    tempFilterValues[key] = value;
                    //}
                }
            });
            vm.filterValues = tempFilterValues;
        };

        vm.loadColumnDef = function (auditTableName) {
            return vm.gateway.getColumnDefinitions(auditTableName);
        };

        vm.loadAuditRecords = function (rootNodeId, nodeId, pageSize, pageNum, filters, sort) {
            return vm.gateway.getAuditRecords(pageSize, pageNum, rootNodeId, nodeId, filters, sort);
        };

        vm.loadAuditTypes = function () {
            return vm.gateway.getAuditTypes();
        };

        vm.loadTabCounts = function(nodeId, filters) {
            return vm.gateway.getTabCounts(nodeId, filters);
        };

        vm.loadCurrentRecord = function(nodeId, filters) {
            return vm.gateway.getCurrentRecord(nodeId, filters);
        };
    }
})();