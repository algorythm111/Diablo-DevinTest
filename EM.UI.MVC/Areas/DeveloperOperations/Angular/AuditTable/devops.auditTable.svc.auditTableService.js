"use strict";
(function () {
    'use strict';
    angular.module("devops.auditTable").service("devopsAuditTableService", headerControlFunction);
    headerControlFunction.$inject = ["devopsAuditTableGatewayService"];
    function headerControlFunction(devopsAuditTableGatewayService) {
        var me = this;
        me.getAuditTableLookups = function (pageSize, pageNum, filters, sort) {
            var getPromise = devopsAuditTableGatewayService.getAuditTableLookups(pageSize, pageNum, filters, sort);
            return getPromise;
        };
        me.getAuditTableRecords = function (tableName, pageSize, pageNum, filters, sort) {
            var getPromise = devopsAuditTableGatewayService
                .getAuditTableRecords(tableName, pageSize, pageNum, filters, sort);
            return getPromise;
        };
        me.getDetailOfAuditById = function (id) {
            var getPromise = devopsAuditTableGatewayService.getDetailOfAuditById(id);
            return getPromise;
        };
    }
})();
//# sourceMappingURL=devops.auditTable.svc.auditTableService.js.map