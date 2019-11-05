(function () {

    angular.module("reports.audit").service("auditGatewaySvc", gwFn);

    gwFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function gwFn($resource, gatewaySvc, $q) {
        var me = this;

        me.getColumnDefinitions = function (tableName) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/audit/columns', { tableName: tableName });
            return resource.query().$promise;
        };

        me.getAuditRecords = function (tableName, columns, pageSize, page, filters, dataTypes) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/audit/records', { tableName: tableName, pageSize: pageSize, page: page, filters: filters, dataTypes: dataTypes });
            return resource.set(columns).$promise;
        };

        me.getAuditTypes = function() {
            var resource = gatewaySvc.createResource("/em/api/audit/types");
            return resource.query().$promise;
        }
    }
})();