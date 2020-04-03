"use strict";
(function () {
    'use strict';
    angular.module("devops.auditTable").service("devopsAuditTableGatewayService", headerControlFunction);
    headerControlFunction.$inject = ["$resource", "gatewaySvc", "$q"];
    function headerControlFunction($resource, gatewaySvc, $q) {
        var me = this;
        me.getAuditTableLookups = function (pageSize, pageNum, filters, sort) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/audit/audittablelookups', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            var promise = resource.query().$promise;
            return promise;
        };
        me.getAuditTableRecords = function (tableName, pageSize, pageNum, filters, sort) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/audit/audittablerecords', { tableName: tableName, page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            var promise = resource.query().$promise;
            return promise;
        };
        me.getDetailOfAuditById = function (id) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/audit/audittablerecords/:id/detail', { id: id });
            var promise = resource.query().$promise;
            return promise;
        };
    }
})();
//# sourceMappingURL=devops.auditTable.svc.gateway.js.map