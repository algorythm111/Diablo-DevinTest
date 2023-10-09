"use strict";
(function () {
    angular.module("admin.transactions").service("pnqVestEventGateway", serviceFn);
    serviceFn.$inject = ["gatewaySvc"];
    function serviceFn(gatewaySvc) {
        var me = this;
        me.getpnqVestEvents = function (pageSize, pageNum, filters, sort) {
            var apiResource = gatewaySvc.createResourceWithParams("/em/api/award/pnqvestingevents", { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return apiResource.query().$promise;
        };
        me.resetPnqEvents = function (pnqIds) {
            var apiResource = gatewaySvc.createResourceWithParams("/em/api/award/pnqvestingevents/reset");
            return apiResource.update(pnqIds).$promise;
        };
    }
})();
//# sourceMappingURL=admin.transactions.svc.pnqVestEventGateway.js.map