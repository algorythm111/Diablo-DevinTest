(function () {
    'use strict';

    angular.module('settings.util').service('taxItemsGatewaySvc', gatewaySvcFunction);

    gatewaySvcFunction.$inject = ["$resource", "gatewaySvc", "$q"];
    function gatewaySvcFunction($resource, gatewaySvc, $q) {
        var me = this;

        me.getTaxItems = function () {
            var getTaxItemsPromise = gatewaySvc.createResource('/EM/api/tax/items');
            return getTaxItemsPromise.query().$promise;
        }

        me.getTaxItem = function (taxItemId) {
            var getTaxItemPromise = gatewaySvc.createResourceWithParams('/EM/api/tax/items/:id/detail', { id: taxItemId });
            return getTaxItemPromise.query().$promise;
        }

        me.createTaxItem = function (taxItem) {
            var createTaxItemPromise = gatewaySvc.createResource('/EM/api/tax/items/detail');
            return createTaxItemPromise.set(taxItem).$promise;
        }

        me.updateTaxItem = function (taxItem) {
            var updateTaxItemPromise = gatewaySvc.createResourceWithParams('/EM/api/tax/items/:id/detail', { id: taxItem.id });
            return updateTaxItemPromise.update(taxItem).$promise;
        }

        me.deleteTaxItem = function (taxItemId) {
            var deleteTaxItemPromise = gatewaySvc.createResourceWithParams('/EM/api/tax/items/:id', { id: taxItemId });
            return deleteTaxItemPromise.delete().$promise;
        }

        me.getTaxItemTransactions = function () {
            var taxItemTransactionsPromise = gatewaySvc.createResource('/EM/api/tax/items/transactions');
            return taxItemTransactionsPromise.query().$promise;
        }

        me.saveTaxItemTransactions = function (taxItemTransactions) {
            var saveTaxItemTransactionsPromise = gatewaySvc.createResourceWithParams('/EM/api/tax/items/transactions');
            return saveTaxItemTransactionsPromise.update(taxItemTransactions).$promise;
        }

        me.getLookUpCategoryValues = function (categoryId, searchText?: string, exclude?: number[]) {
            const p = angular.isDefined(searchText) ? { searchText: searchText, limit: 20, e: exclude } : void 0;
            return gatewaySvc.createResourceWithParams('/EM/api/lookup/category/:id', { id: categoryId }).query(p).$promise;
        }
    }

})();