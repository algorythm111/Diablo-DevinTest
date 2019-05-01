(function() {
    "use strict";

    newConversionGateway.$inject = ["gatewaySvc", "$q", "$resource"];
    angular.module("admin.transactions.seedcapital").service("newConversionGateway", newConversionGateway);

    var constants = {
        calculateAccruedInterestApi: "/em/api/seedcapital/transactions/calculate/interest/:id",
        createConversionTransactionApi: "/em/api/seedcapital/conversion",
        seedCapitalIssuancesApi: "/em/api/seedcapital/transactionsAndOptions",
        seedCapitalOptionsApi: "/em/api/seedcapital/options"
    };

    function newConversionGateway(gatewaySvc, $q, $resource) {
        this.$q = $q;
        this.$resource = $resource;
        this.gateway = gatewaySvc;
        this.propToArray = this.gateway.propToArray;

        var vm = this;

        vm.calculateInterestAccruedToDatePromise = function(id, asOfDate) {
            return vm.gateway.createResourceWithParams(constants.calculateAccruedInterestApi,
                { asOfDate: asOfDate, id: id }).query().$promise;
        };

        vm.convertToArray = function(object) {
            var result = [], property;
            if (typeof object === "undefined" || object === null) {
                return result;
            }

            for (property in object) {
                if (object.hasOwnProperty(property)) {
                    if (isNaN(property)) {
                        result.push({ id: property, value: object[property] });
                    } else {
                        result.push({ id: +property, value: object[property] });
                    }
                }
            }

            return result;
        };

        vm.createSeedCapitalConversionPromise = function(conversion) {
            return vm.gateway.createResource(constants.createConversionTransactionApi)
                .set(conversion).$promise;
        };

        vm.getSeedCapitalIssuancesPromise = function(pageSize, pageNumber, asOfDate, filters, sort) {
            var parsedDate = asOfDate.toJSON().slice(0, 10),
                // IE requires explicit json property names apparently
                requestParams = {
                    asOfDate: parsedDate,
                    filters: filters,
                    page: pageNumber,
                    pageSize: pageSize,
                    sort: sort
                };
            return vm.gateway.createResourceWithParams(constants.seedCapitalIssuancesApi, requestParams)
                .query().$promise;
        };

        vm.getSeedCapitalOptionsPromise = function() {
            return vm.gateway.createResource(constants.seedCapitalOptionsApi).query().$promise;
        };
    }
})();
