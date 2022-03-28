(function () {
    angular.module("settings.util")
    .service("lookupGatewaySvc", svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc"];
    function svcFn($resource, gatewaySvc) {
        var me = this;

        me.getlookupCategories = function () {
            var promise = gatewaySvc.createResource('/EM/api/lookup/categories');
            return promise.query().$promise;
        };

        me.getlookupListByCategoryId = function (lookupCategoryId) {
            var promise = gatewaySvc.createResourceWithParams("/em/api/lookup/category/:id", { id: lookupCategoryId });
            return promise.query().$promise;
        }

        me.getLookupByCategoryId = function(lookupValueId) {
            var lookupDetailsPromise = gatewaySvc
                .createResourceWithParams('/EM/api/lookup/detail/:id', { id: lookupValueId });
            return lookupDetailsPromise.query().$promise;
        };

        me.getOptions = function() {
            var getOptionsResource = gatewaySvc.createResource('/EM/api/lookup/options');
            return getOptionsResource.query().$promise;
        };

        me.saveLookupChanges = function(lookupValue) {
            var saveResource = gatewaySvc.createResource('/EM/api/lookup/detail');
            return saveResource.set(lookupValue).$promise;
        };

        me.saveAllLookupChanges = function (lookup) {
            var saveResource = gatewaySvc.createResource('/EM/api/lookup/details');
            return saveResource.set(lookup).$promise;
        };

        me.lookupsVallidation = function (lookupIds) {
            var lookupsVallidationResource = gatewaySvc
                .createResource('/EM/api/lookup/lookupsvallidation');
            return lookupsVallidationResource.set(lookupIds).$promise;
        }

        me.deleteLookupChanges = function(lookupValueId) {
            var deleteLookupResource = gatewaySvc
                .createResourceWithParams('/EM/api/lookup/detail/:id', { id: lookupValueId }, false);
            return deleteLookupResource.delete().$promise;
        };

        me.deleteAllLookupChanges = function(lookupId) {
            var deleteLookupResource = gatewaySvc
                .createResourceWithParams('/EM/api/lookup/details/:id', { id: lookupId }, false);
            return deleteLookupResource.delete().$promise;
        };

        me.getExchangeRatesPromise = function () {
            var exchangeRatesResource = gatewaySvc.createResource('/EM/api/lookup/rates');
            return exchangeRatesResource.query().$promise;
        };

        //me.getExchangeRateDetailsPromise = function (datestring) {
        //    var exchangeRateDetailsResource = gatewaySvc.createResourceWithParams('/EM/api/lookup/rates/detail/:date', { date: datestring });
        //    return exchangeRateDetailsResource.query().$promise;
        //    return null;
        //};

        me.getExchangeRateDetailsPromise = function (date) {
            var exchangeRateDetailsResource = gatewaySvc.createResourceWithParams('/EM/api/lookup/rates/detail/:date', { date: date });
            return exchangeRateDetailsResource.query().$promise;
            //return null;
        };

        me.getExchangeRateOptions = function() {
            var getExchangeRateOptionsResource = gatewaySvc.createResource('/EM/api/lookup/rates/options');
            return getExchangeRateOptionsResource.query().$promise;
        }

        me.saveExchangeRateChanges = function(dto) {
            var saveResource = gatewaySvc.createResource('/EM/api/lookup/rates/details');
            return saveResource.set(dto).$promise;
        };

    };

})();