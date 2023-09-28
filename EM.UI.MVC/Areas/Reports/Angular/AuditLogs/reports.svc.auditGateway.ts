(function () {

    angular.module("reports.audit").service("auditGatewaySvc", gwFn);

    gwFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function gwFn($resource, gatewaySvc, $q) {
        var me = this;

        me.getColumnDefinitions = function (auditTableName) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/audit/columns', { auditTableName: auditTableName });
            return resource.query().$promise;
        };

        me.getAuditRecords = function (pageSize, page, rootNodeId, nodeId, filters, sort) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/audit/records', { pageSize: pageSize, page: page, rootNodeId: rootNodeId, nodeId: nodeId, filters: filters, sort: sort });
            return resource.query().$promise;
        };
        
        me.getCurrentRecord = function (nodeId, filters) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/audit/current', { nodeId: nodeId, filters: filters });
            return resource.query().$promise;
        };

        me.getAuditTypes = function() {
            var resource = gatewaySvc.createResource('/em/api/audit/types');
            return resource.query().$promise;
        };

        me.getTabCounts = function (nodeId, filters) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/audit/tabcount', { nodeId: nodeId, filters: filters });
            return resource.query().$promise;
        };
    }
})();