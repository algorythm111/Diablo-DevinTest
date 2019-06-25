(function () {
    "use strict";

    angular.module("admin.comms").service("commsSeedCapGateway", SeedCapSvcFn);

    SeedCapSvcFn.$inject = ["gatewaySvc"];

    function SeedCapSvcFn(gatewaySvc) {
        var service = this;
        service.gatewaySvc = gatewaySvc;

        service.getSeedCapitalTransactionsAndOptionsByGrantPackageCodePromise =
            function (pageSize, page, asOfDate, grantPackageCode, filters, sort) {
                // TODO not sure if parsing asOfDate is necessary here; need to watch argument/values
                var parsedDate = asOfDate.toJSON().slice(0, 10),
                    // IE requires explicit json property names apparently
                    requestParams = {
                        asOfDate: parsedDate,
                        filters: filters,
                        page: page,
                        pageSize: pageSize,
                        sort: sort,
                        options: true
                    };
                return service.gatewaySvc.createResourceWithParams("/em/api/seedcapital/transactionsAndOptionsByGrantPackageCode/" + grantPackageCode, requestParams)
                    .query().$promise;
            };

        service.resetSeedCapitalStatus = function (id) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/seedcapital/reset/:id', { id: id });
            var putPromise = apiResource.update().$promise;
            return putPromise;
        };
    }
})();