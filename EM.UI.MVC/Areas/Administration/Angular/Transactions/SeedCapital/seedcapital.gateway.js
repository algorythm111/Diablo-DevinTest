(function () {
    "use strict";

    var constants = {
        routes: {
            activateIssuanceApi: "/em/api/seedcapital/transactions/:id/activate",
            issuanceConversionApi: "/em/api/seedcapital/conversions/:id",
            issuanceApi: "/em/api/seedcapital/transactions/:id",
            issuancesListApi: "/em/api/seedcapital/transactions",
            issuanceDetailsApi: "/em/api/seedcapital/transactions/details/:id",
            paymentsApi: "/em/api/seedcapital/payments",
            paymentsCountApi: "/em/api/seedcapital/payments/count",
            seedCapitalOptionsApi: "/em/api/seedcapital/options"
        }
    };

    function SeedCapitalGateway(gatewaySvc) {
        this.gateway = gatewaySvc;
        this.propToArray = this.gateway.propToArray;
    }

    SeedCapitalGateway.prototype.activateIssuancePromise = function(issuanceId) {
        return this.gateway.createResourceWithParams(constants.routes.activateIssuanceApi, { id: issuanceId })
            .update().$promise;
    };

    SeedCapitalGateway.prototype.createPaymentsPromise = function(payments) {
        return this.gateway.createResourceWithParams(constants.routes.paymentsApi).set(payments).$promise;
    };

    SeedCapitalGateway.prototype.deleteIssuancePromise = function(issuanceId) {
        return this.gateway.createResourceWithParams(constants.routes.issuanceApi, { id: issuanceId })
            .delete().$promise;
    };

    SeedCapitalGateway.prototype.deletePaymentsPromise = function(paymentIds) {
        return this.gateway.createResourceWithParams(constants.routes.paymentsApi, { ids: paymentIds })
            .delete(paymentIds).$promise;
    };

    SeedCapitalGateway.prototype.getIssuanceConversionPromise = function(issuanceId) {
        return this.gateway.createResourceWithParams(constants.routes.issuanceConversionApi, { id: issuanceId })
            .query().$promise;
    };

    SeedCapitalGateway.prototype.getIssuanceDetailsPromise = function(issuanceId) {
        return this.gateway.createResourceWithParams(constants.routes.issuanceDetailsApi, { id: issuanceId })
            .query().$promise;
    };

    SeedCapitalGateway.prototype.getIssuanceOptionsPromise = function() {
        return this.gateway.createResource(constants.routes.seedCapitalOptionsApi).query().$promise;
    };

    SeedCapitalGateway.prototype.getPaymentsCountPromise = function() {
        return this.gateway.createResource(constants.routes.paymentsCountApi).query().$promise;
    };

    SeedCapitalGateway.prototype.getPaymentsPromise = function(pageSize, page, filters, sort) {
        return this.getPaymentsResource(pageSize, page, filters, sort).query().$promise;
    };

    SeedCapitalGateway.prototype.getPaymentsResource = function(pageSize, page, filters, sort) {
        var requestParams = {
            filters: typeof filters === "undefined" || filters === null ? null : filters,
            page: typeof page === "number" ? page : 1,
            pageSize: typeof pageSize === "number" ? pageSize : 100,
            sort: typeof sort === "undefined" || sort === null ? null : sort
        };
        return this.gateway.createResourceWithParams(constants.routes.paymentsApi, requestParams);
    };

    SeedCapitalGateway.prototype.getTransactionsPromise = function(pageSize, page, filters, sort) {
        return this.getTransactionsResource(pageSize, page, filters, sort).query().$promise;
    };

    SeedCapitalGateway.prototype.getTransactionsResource = function(pageSize, page, filters, sort) {
        // IE requires explicit json property names apparently
        var requestParams = { filters: filters, page: page, pageSize: pageSize, sort: sort };
        return this.gateway.createResourceWithParams(constants.routes.issuancesListApi, requestParams);
    };

    SeedCapitalGateway.prototype.reverseConvertedIssuancePromise = function(issuanceId) {
        return this.gateway.createResourceWithParams(constants.routes.issuanceConversionApi, { id: issuanceId })
            .delete().$promise;
    };

    SeedCapitalGateway.prototype.saveSeedCapitalIssuancePromise = function(issuance) {
        return this.gateway.createResourceWithParams(constants.routes.issuanceApi)
            .update(issuance).$promise;
    };

    SeedCapitalGateway.$inject = ["gatewaySvc"];
    angular.module("admin.transactions.seedcapital").service("seedCapitalGateway", SeedCapitalGateway);
})();
