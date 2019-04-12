(function () {
    "use strict";

    newIssuanceGateway.$inject = ["gatewaySvc", "$q"];
    angular.module("admin.transactions.seedcapital").service("newIssuanceGateway", newIssuanceGateway);

    var constants = {
        awardOptionsApi: "/em/api/award/awardoptions",
        createSeedCapitalTransactionsApi: "/em/api/seedcapital/transactions",
        equityholderOptionsApi: "/em/api/equityholder/options",
        equityholdersListApi: "/em/api/equityholders",
        securityOptionsApi: "/em/api/securities/securityoptions",
        seedCapitalListApi: "/em/api/seedcapital",
        seedCapitalOptionsApi: "/em/api/seedcapital/options"
    };

    function newIssuanceGateway(gatewaySvc, $q) {
        this.$q = $q;
        this.gateway = gatewaySvc;
        this.propToArray = this.gateway.propToArray;
    }

    /**
     * Creates new seed capital issuance transactions.
     * @param {Object} transaction The object containing the seed capital data used to create the
     * new seed capital transaction.
     * @returns {Promise} A promise object representing the asynchronous operation.
     */
    newIssuanceGateway.prototype.createSeedCapitalTransactionsPromise = function(transactions) {
        return this.gateway.createResource(constants.createSeedCapitalTransactionsApi)
            .set(transactions).$promise;
    };

    newIssuanceGateway.prototype.getParticipantsListPromise = function(pageSize, pageNumber, asOfDate, filters, sort) {
        var parsedDate = asOfDate.toJSON().slice(0, 10),
            // IE requires explicit json property names apparently
            requestParams = { asOfDate: parsedDate, filters: filters, page: pageNumber, pageSize: pageSize, sort: sort };

        return this.gateway.createResourceWithParams(constants.equityholdersListApi, requestParams).query().$promise;
    };

    newIssuanceGateway.prototype.getParticipantsListOptionsPromise = function() {
        return this.gateway.createResource(constants.equityholderOptionsApi).query().$promise;
    };

    newIssuanceGateway.prototype.getSeedCapitalOptionsPromise = function() {
        return this.gateway.createResource(constants.seedCapitalOptionsApi).query().$promise;
    };

    newIssuanceGateway.prototype.convertToArray = function(object) {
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
})();
