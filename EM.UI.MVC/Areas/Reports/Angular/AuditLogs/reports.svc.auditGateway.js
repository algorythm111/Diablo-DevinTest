(function () {

    angular.module("reports.audit").service("auditGatewaySvc", gwFn);

    gwFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function gwFn($resource, gatewaySvc, $q) {
        var me = this;

        me.getAuditHierarchy = function () {
            var getAuditHierarchyResource = gatewaySvc.createResource("/EM/api/audit/hierarch");
            return getAuditHierarchyResource.query().$promise;
        };
    }
})();