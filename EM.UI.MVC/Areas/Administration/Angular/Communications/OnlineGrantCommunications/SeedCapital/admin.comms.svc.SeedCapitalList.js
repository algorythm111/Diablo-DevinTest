"use strict";
(function () {
    "use strict";
    angular.module("admin.comms").service("commsSeedCapSvc", SeedCapSvcFn);
    SeedCapSvcFn.$inject = ["commsSeedCapGateway"];
    function SeedCapSvcFn(commsSeedCapGateway) {
        this.commsSeedCapGateway = commsSeedCapGateway;
        this.getSeedCapitalTransactionsAndOptionsByGrantPackageCode = function (pageSize, pageNumber, asOfDate, grantPackageCode, filters, sort) {
            return this.commsSeedCapGateway.getSeedCapitalTransactionsAndOptionsByGrantPackageCodePromise(pageSize, pageNumber, asOfDate, grantPackageCode, filters, sort);
        };
        this.resetSeedCapitalStatus = function (id) {
            return this.commsSeedCapGateway.resetSeedCapitalStatus(id);
        };
    }
})();
//# sourceMappingURL=admin.comms.svc.SeedCapitalList.js.map