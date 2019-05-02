(function() {
    "use strict";

    newConversionGateway.$inject = ["gatewaySvc", "$q", "$resource"];
    angular.module("admin.transactions.seedcapital").service("newConversionGateway", newConversionGateway);

    /**
     * Web API route value constants.
     */
    var constants = {
        calculateAccruedInterestApi: "/em/api/seedcapital/transactions/calculate/interest/:id",
        createConversionTransactionsApi: "/em/api/seedcapital/conversions",
        seedCapitalIssuancesApi: "/em/api/seedcapital/transactionsAndOptions",
        seedCapitalOptionsApi: "/em/api/seedcapital/options"
    };

    /** @constructor */
    function newConversionGateway(gatewaySvc, $q, $resource) {
        this.$q = $q;
        this.$resource = $resource;
        this.gateway = gatewaySvc;
        this.propToArray = this.gateway.propToArray;
    }

    newConversionGateway.prototype.calculateInterestAccruedToDatePromise = function(id, asOfDate) {
        return this.gateway.createResourceWithParams(constants.calculateAccruedInterestApi,
            { asOfDate: asOfDate, id: id }).query().$promise;
    };

    newConversionGateway.prototype.convertToArray = function(object) {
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

    newConversionGateway.prototype.createSeedCapitalConversionsPromise = function(conversions) {
        return this.gateway.createResource(constants.createConversionTransactionsApi)
            .set(conversions).$promise;
    };

    newConversionGateway.prototype.getSeedCapitalIssuancesPromise = function(pageSize, pageNumber, asOfDate, filters, sort) {
        var parsedDate = asOfDate.toJSON().slice(0, 10),
            // IE requires explicit json property names apparently
            requestParams = {
                asOfDate: parsedDate,
                filters: filters,
                page: pageNumber,
                pageSize: pageSize,
                sort: sort
            };
        return this.gateway.createResourceWithParams(constants.seedCapitalIssuancesApi, requestParams)
            .query().$promise;
    };

    newConversionGateway.prototype.getSeedCapitalOptionsPromise = function() {
        return this.gateway.createResource(constants.seedCapitalOptionsApi).query().$promise;
    };
})();
