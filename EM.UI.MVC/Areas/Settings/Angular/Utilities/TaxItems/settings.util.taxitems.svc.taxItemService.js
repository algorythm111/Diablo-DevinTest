(function() {
	'use strict';

	angular.module('settings.util').service('taxItemsSvc', companySvcFunction);

	companySvcFunction.$inject = ["taxItemsGatewaySvc"];
	function companySvcFunction(taxItemsGatewaySvc) {
	    var me = this;
	    me.isInitialized = { intialized: false };

        me.getTaxItems = function() {
            var getTaxItemsPromise = taxItemsGatewaySvc.getTaxItems();
            return getTaxItemsPromise;
        }
        
        me.getTaxItemDetails = function (taxItemId) {
            var getTaxItemDetailsPromise = taxItemsGatewaySvc.getTaxItem(taxItemId);
            return getTaxItemDetailsPromise;
        }

        me.createTaxItem = function(taxItem) {
            var createTaxItemPromise = taxItemsGatewaySvc.createTaxItem(taxItem);
            return createTaxItemPromise;
        }

        me.updateTaxItem = function (taxItem) {
            var updateTaxItemPromise = taxItemsGatewaySvc.updateTaxItem(taxItem);
            return updateTaxItemPromise;
        }

        me.deleteTaxItem = function(taxItemid) {
            var deleteTaxItemPromise = taxItemsGatewaySvc.deleteTaxItem(taxItemid);
            return deleteTaxItemPromise;
        }

        me.getTaxItemTransactions = function () {
            var getTaxItemTransactionsPromise = taxItemsGatewaySvc.getTaxItemTransactions();
            return getTaxItemTransactionsPromise;
        }

        me.saveTaxItemTransactions = function (taxItemTransactions) {
            var saveTaxItemTransactionsPromise = taxItemsGatewaySvc.saveTaxItemTransactions(taxItemTransactions);
            return saveTaxItemTransactionsPromise;
        }

        me.getLookUpCategoryValues = function(categoryId) {
            var getLookUpCategoryValuesPromise = taxItemsGatewaySvc.getLookUpCategoryValues(categoryId);
            return getLookUpCategoryValuesPromise;
        }
	}

})();