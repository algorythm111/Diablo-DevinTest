(function () {
    "use strict";

    function SeedCapitalService($resource, seedCapitalGateway) {
        var svc = this;

        svc.isGridLoading = { active: true };
        svc.isInitialized = { initialized: false };
        svc.transaction = {};
        svc.validationContext = {};
        svc.gateway = seedCapitalGateway;
        svc.transactionType = "";

        svc.getSeedCapitalTransactions = function(pageSize, pageNumber, asOfDate, filters, sort) {
            return svc.gateway.getSeedCapitalTransactionsPromise(pageSize, pageNumber, asOfDate, filters, sort);
        };

        svc.getSeedCapitalTransactionsAndOptions = function(pageSize, pageNumber, asOfDate, filters, sort) {
            return svc.gateway.getSeedCapitalTransactionsAndOptionsPromise(pageSize,
                pageNumber,
                asOfDate,
                filters,
                sort);
        };

        svc.getSeedCapTransaction = function(transactionId) {
            return svc.gateway.getSeedCapTransaction(transactionId);
        };

        svc.getSeedCapConversion = function(issuanceId) {
            return svc.gateway.getSeedCapConversion(issuanceId);
        };

        svc.saveSeedCapTransaction = function(transaction, issuanceId) {
            return svc.gateway.saveSeedCapTransaction(transaction, issuanceId);
        };

        svc.getSeedCapOptions = function() {
            return svc.gateway.getSeedCapOptions();
        };

        svc.activateSeedCapital = function(issuanceId) {
            return svc.gateway.activateSeedCapital(issuanceId);
        };

        svc.deleteIssuance = function(issuanceId) {
            return svc.gateway.deleteIssuance(issuanceId);
        };
    }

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

    SeedCapitalService.$inject = ["$resource", "seedCapitalGateway"];
    angular.module("admin.transactions.seedcapital").service("seedCapitalService", SeedCapitalService);
})();
