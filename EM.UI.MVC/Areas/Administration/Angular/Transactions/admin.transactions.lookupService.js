"use strict";
(function () {
    "use strict";
    angular.module("admin.transactions")
        .service("lookupService", lookupServiceFn);
    lookupServiceFn.$inject = ["gatewaySvc"];
    function lookupServiceFn(gatewaySvc) {
        var _self = this;
        _self.getCertificateLocations = function () {
            var resource = gatewaySvc.createResourceWithParams("/em/api/lookup/category/35");
            return resource.query().$promise;
        };
    }
})();
//# sourceMappingURL=admin.transactions.lookupService.js.map