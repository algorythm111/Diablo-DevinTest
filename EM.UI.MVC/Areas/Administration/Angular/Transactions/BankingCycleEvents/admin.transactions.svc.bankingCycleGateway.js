"use strict";
(function () {
    angular.module("admin.transactions").service("bankingCycleGateway", serviceFn);
    serviceFn.$inject = ["gatewaySvc"];
    function serviceFn(gatewaySvc) {
        var me = this;
        me.getProcessedBankings = function () {
            var apiResource = gatewaySvc.createResource("/em/api/award/bankingevents");
            return apiResource.query().$promise;
        };
        me.resetBankingevents = function (bankingEventDTOs) {
            var apiResource = gatewaySvc.createResourceWithParams("/em/api/award/bankingevents/reset");
            return apiResource.update(bankingEventDTOs).$promise;
        };
    }
})();
//# sourceMappingURL=admin.transactions.svc.bankingCycleGateway.js.map