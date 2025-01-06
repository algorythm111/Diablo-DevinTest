(function () {
    "use strict";

    var constants = {
        defaults: {
            issuance: null,
            issuanceId: 0,
            options: null,
            payments: []
        }
    };

    function SeedCapitalService(seedCapitalGateway, $localStorage) {
        this.gateway = seedCapitalGateway;
        /** Will contain issuance details model data */
        this.issuance = constants.defaults.issuance;
        /** Will contain various seed capital options data */
        this.options = constants.defaults.options;
        /** payments contains the raw resource data from the API */
        this.payments = constants.defaults.payments;
        /** paymentsListData is the static version of {@link payments} used to display in the list page */
        this.paymentsListData = constants.defaults.payments;
        this.validationContext = {};
        this.maskingRestrictions = $localStorage.userProfileLocal.maskingRestrictions;
    }
    SeedCapitalService.prototype.isComponentMasked = function(componentName) {
        return this.maskingRestrictions.includes(componentName);
    };

    SeedCapitalService.prototype.activateIssuance = function(issuanceId) {
        return this.gateway.activateIssuancePromise(issuanceId);
    };

    SeedCapitalService.prototype.createPayments = function(payments) {
        return this.gateway.createPaymentsPromise(payments);
    };

    SeedCapitalService.prototype.deleteIssuance = function(issuanceId) {
        return this.gateway.deleteIssuancePromise(issuanceId);
    };

    SeedCapitalService.prototype.deletePayments = function(paymentIds) {
        return this.gateway.deletePaymentsPromise(paymentIds);
    };

    SeedCapitalService.prototype.getIssuanceDetails = function(id) {
        return this.gateway.getIssuanceDetailsPromise(id);
    };

    SeedCapitalService.prototype.getIssuanceOptions = function() {
        return this.gateway.getIssuanceOptionsPromise();
    };

    SeedCapitalService.prototype.getPayments = function(pageSize, page, filters, sort) {
        return this.gateway.getPaymentsPromise(pageSize, page, filters, sort);
    };

    SeedCapitalService.prototype.getTransactions = function(pageSize, pageNumber, filters, sort) {
        return this.getTransactionsResource(pageSize, pageNumber, filters, sort).query().$promise;
    };

    SeedCapitalService.prototype.getTransactionsResource = function(pageSize, pageNumber, filters, sort) {
        return this.gateway.getTransactionsResource(pageSize, pageNumber, filters, sort);
    };

    SeedCapitalService.prototype.objectConvertToArray = function(object) {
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

    SeedCapitalService.prototype.reverseConvertedIssuance = function(issuanceId) {
        return this.gateway.reverseConvertedIssuancePromise(issuanceId);
    };

    SeedCapitalService.prototype.saveSeedCapitalIssuance = function(issuance) {
        return this.gateway.saveSeedCapitalIssuancePromise(issuance);
    };

    SeedCapitalService.$inject = ["seedCapitalGateway", "$localStorage"];
    angular.module("admin.transactions.seedcapital").service("seedCapitalService", SeedCapitalService);
})();
