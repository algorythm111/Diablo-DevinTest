(function () {
    angular.module("settings.espplookups").service("settingsEsppLookupsGateway", svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc"];
    function svcFn($resource, gatewaySvc) {
        var me = this;

        me.getlookupCategories = function () {
            var promise = gatewaySvc.createResource('/EM/api/lookup/esppcategories');
            return promise.query().$promise;
        };

        me.getlookupListByCategoryId = function (lookupCategoryId) {
            var promise = gatewaySvc.createResourceWithParams("/em/api/lookup/esppcategory/:id", { id: lookupCategoryId });
            return promise.query().$promise;
        }

        me.getLookupByCategoryId = function (lookupValueId) {
            var lookupDetailsPromise = gatewaySvc
                .createResourceWithParams('/EM/api/lookup/detail/:id', { id: lookupValueId });
            return lookupDetailsPromise.query().$promise;
        };

        me.getOptions = function () {
            var getOptionsResource = gatewaySvc.createResource('/EM/api/lookup/options');
            return getOptionsResource.query().$promise;
        };

        me.saveLookupChanges = function (lookupValue) {
            var saveResource = gatewaySvc.createResource('/EM/api/lookup/detail');
            return saveResource.set(lookupValue).$promise;
        };

        me.saveAllLookupChanges = function (lookup) {
            var saveResource = gatewaySvc.createResource('/EM/api/lookup/details');
            return saveResource.set(lookup).$promise;
        };

        me.deleteLookupChanges = function (lookupValueId) {
            var deleteLookupResource = gatewaySvc
                .createResourceWithParams('/EM/api/lookup/detail/:id', { id: lookupValueId }, false);
            return deleteLookupResource.delete().$promise;
        };

        me.deleteAllLookupChanges = function (lookupId) {
            var deleteLookupResource = gatewaySvc
                .createResourceWithParams('/EM/api/lookup/details/:id', { id: lookupId }, false);
            return deleteLookupResource.delete().$promise;
        };

     
    };

})();