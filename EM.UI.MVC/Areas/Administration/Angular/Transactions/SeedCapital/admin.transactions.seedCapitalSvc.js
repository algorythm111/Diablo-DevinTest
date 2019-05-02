(function () {
    "use strict";

    angular.module("admin.transactions").service("seedCapSvc", serviceFn);

    serviceFn.$inject = ["$resource", "seedCapGateway"];

    function serviceFn($resource, seedCapGateway) {
        var svc = this;
        svc.validationContext = {};

        var vm = this;
        vm.isGridLoading = { active: true };
        vm.isInitialized = { initialized: false };
        vm.transaction = {};
        vm.validationContext = {};
        vm.seedCapGateway = seedCapGateway;
        vm.transactionType = "";

        vm.getSeedCapitalTransactions = function(pageSize, pageNumber, asOfDate, filters, sort) {
            return vm.seedCapGateway.getSeedCapitalTransactionsPromise(pageSize, pageNumber, asOfDate, filters, sort);
        };

        vm.getSeedCapitalTransactionsAndOptions = function(pageSize, pageNumber, asOfDate, filters, sort) {
            return vm.seedCapGateway.getSeedCapitalTransactionsAndOptionsPromise(pageSize,
                pageNumber, asOfDate, filters, sort);
        };

        vm.getSeedCapTransaction = function(transId) {
            var getSeedCapTransactionPromise = vm.seedCapGateway.getSeedCapTransaction(transId);
            return getSeedCapTransactionPromise;
        };

        vm.getSeedCapConversion = function(transId) {
            var getSeedCapConversionPromise = vm.seedCapGateway.getSeedCapConversion(transId);
            return getSeedCapConversionPromise;
        };

        vm.saveSeedCapTransaction = function(transaction, transId) {
            var saveSeedCapTransactionPromise = vm.seedCapGateway.saveSeedCapTransaction(transaction, transId);
            return saveSeedCapTransactionPromise;
        };

        vm.getSeedCapOptions = function() {
            var optionsPromise = vm.seedCapGateway.getSeedCapOptions();
            return optionsPromise;
        };

        vm.activateSeedCapital = function(transId) {
            var activatePromise = vm.seedCapGateway.activateSeedCapital(transId);
            return activatePromise;
        };

        vm.deleteIssuance = function(transId) {
            var deleteIssuancePromise = vm.seedCapGateway.deleteIssuance(transId);
            return deleteIssuancePromise;
        };

        vm.reverseConvertedIssuances = function(issuanceIds) {
            return vm.seedCapGateway.reverseConvertedIssuancesPromise(issuanceIds);
        };

        vm.objectConvertToArray = function (object) {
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
    }
})();
