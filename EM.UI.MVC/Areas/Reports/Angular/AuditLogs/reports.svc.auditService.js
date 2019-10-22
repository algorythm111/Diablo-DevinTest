(function () {

    angular.module("reports.audit").service("auditSvc", svcFn);

    svcFn.$inject = ["auditGatewaySvc", "$uibModal", "uiAlertsService", "$http"];
    function svcFn(auditGatewaySvc, $uibModal, uiAlertsService, $http) {
        var me = this;
        me.gateway = auditGatewaySvc;

        me.loadAuditHierarchy = function () {
            return me.gateway.getAuditHierarchy();
        }
    }
})();