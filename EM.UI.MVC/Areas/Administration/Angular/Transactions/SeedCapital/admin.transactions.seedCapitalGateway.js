(function () {
    "use strict";

    angular.module("admin.transactions").service("seedCapGateway", GatewayFn);
    GatewayFn.$inject = ["$resource", "gatewaySvc"];

    function GatewayFn($resource, gatewaySvc) {
        this.gateway = gatewaySvc;
        this.propToArray = this.gateway.propToArray;

        var vm = this;

        vm.getSeedCapitalTransactionsPromise = function(pageSize, page, asOfDate, filters, sort) {
            // TODO not sure if parsing asOfDate is necessary here; need to watch argument/values
            var parsedDate = asOfDate.toJSON().slice(0, 10),
                // IE requires explicit json property names apparently
                requestParams = { asOfDate: parsedDate, filters: filters, page: page, pageSize: pageSize, sort: sort };
            return vm.gateway.createResourceWithParams("/em/api/seedcapital/transactions", requestParams)
                .query().$promise;
        };

        vm.getSeedCapitalTransactionsAndOptionsPromise = function(pageSize, page, asOfDate, filters, sort) {
            // TODO not sure if parsing asOfDate is necessary here; need to watch argument/values
            var parsedDate = asOfDate.toJSON().slice(0, 10),
                // IE requires explicit json property names apparently
                requestParams = { asOfDate: parsedDate, filters: filters, page: page, pageSize: pageSize, sort: sort, options: true };
            //return vm.gateway.createResourceWithParams("/em/api/seedcapital/transactionsAndOptions", requestParams)
            //    .query().$promise;
            return vm.gateway.createResourceWithParams("/em/api/seedcapital/transactions", requestParams)
                .query().$promise;
        };

        vm.getSeedCapOptions = function() {
            var optionsResource = gatewaySvc.createResource("/em/api/seedcapital/options");
            return optionsResource.query().$promise;
        };

        vm.getSeedCapTransaction = function(transId) {
            var seedCapTransactionResource = gatewaySvc.createResourceWithParams("/em/api/seedcapital/transactions/:transId", { transId: transId });
            return seedCapTransactionResource.query().$promise;
        };

        vm.getSeedCapConversion = function (transId) {
            var seedCapConversionResource = gatewaySvc.createResourceWithParams("/em/api/seedcapital/conversions/:transId", { transId: transId });
            return seedCapConversionResource.query().$promise;
        };

        vm.saveSeedCapTransaction = function(transaction, transId) {
            var saveResource = gatewaySvc.createResourceWithParams("/em/api/seedcapital/transactions/:transId", { transId: transId });
            return saveResource.update(transId, transaction).$promise;
        };

        vm.activateSeedCapital = function(transId) {
            var activatePromise = gatewaySvc.createResourceWithParams("/em/api/seedcapital/transactions/:id/activate", { id: transId });
            return activatePromise.update().$promise;
        };

        vm.deleteIssuance = function(transId) {
            var deleteIssuancePromise = gatewaySvc.createResourceWithParams("/em/api/seedcapital/transactions/:id/delete", { id: transId });
            return deleteIssuancePromise.delete(transId).$promise;
        };

        vm.reverseConvertedIssuancesPromise = function(issuanceIds) {
            return gatewaySvc.createResourceWithParams("/em/api/seedcapital/conversions", { ids: issuanceIds })
                .delete().$promise;
        };
    }
})();
