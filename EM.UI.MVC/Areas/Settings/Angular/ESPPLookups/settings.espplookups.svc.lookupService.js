(function () {
    angular.module("settings.espplookups").service("settingsEsppLookupsService", svcFn);

    //Injection notation needed for proper minification
    svcFn.$inject = [ "settingsEsppLookupsGateway", "gatewaySvc", "$q"];

    function svcFn(settingsEsppLookupsGateway, gatewaySvc, $q) {
        var me = this;

        me.settingsEsppLookupsGateway = settingsEsppLookupsGateway;
        me.isInitialized = { intialized: false };
        me.lookupValueId = 0;
        me.lookupDetail = {};
        me.isNewLookup = false;

        //set validation context
        me.validationContext = {};
        me.validationContext.lookupDetailForm = true;
        me.validationContext.isValid = function () {
            return me.validationContext.lookupDetailForm;
        }

        //get lookup detail list
        me.getlookupCategories = function () {
            var promise = settingsEsppLookupsGateway.getlookupCategories();
            return promise;
        };

        me.getlookupListByCategoryId = function (lookupCategoryId) {
            var promise = settingsEsppLookupsGateway.getlookupListByCategoryId(lookupCategoryId);
            return promise;
        }

        me.getLookupDetail = function (lookupValueId) {
            var promise = settingsEsppLookupsGateway.getLookupByCategoryId(lookupValueId);
            return promise;
        };


        me.saveLookupChanges = function (lookup) {
            var createPromise = settingsEsppLookupsGateway.saveLookupChanges(lookup);
            return createPromise;
        };

        me.saveAllLookupChanges = function (lookup) {
            var createPromise = settingsEsppLookupsGateway.saveAllLookupChanges(lookup);
            return createPromise;
        };

        me.deleteLookupChanges = function (lookupValueId) {
            var deletePromise = settingsEsppLookupsGateway.deleteLookupChanges(lookupValueId);
            return deletePromise;
        };

        me.deleteAllLookupChanges = function (lookupId) {
            var deletePromise = settingsEsppLookupsGateway.deleteAllLookupChanges(lookupId);
            return deletePromise;
        };


        var initializeLookupDetail = function () {
            var promise = me.getLookupDetail(me.lookupValueId);
            promise.then(function (result) {
                me.lookupDetail = result.data;
                me.lookupDetail.categorySelection = result.data.id;
            });
            return promise;
        };

        // synchronizer that will wait for all async promises to resolve
        var initializeData = function () {
            me.isInitialized.initialized = false;
            me.isNewLookup = false;
            var deferredValue = $q.defer();
            var promise1 = me.getLookupDetail(me.lookupValueId);
            var promise2 = me.getlookupCategories();
            $q.all([promise1, promise2]).then(function(result) {
                me.lookupCategories = result[1].data;
                me.lookupDetail = result[0].data;
                me.lookupDetail.categorySelection = result[0].data.id;
                me.isInitialized.initialized = true;
            });

            $q.all([promise1, promise2]).finally(function () {
                me.isInitialized.initialized = true;
            });

            return deferredValue.promise;
        };


        me.initializeData = function (lookupValueId) {
            me.lookupValueId = lookupValueId;
            if (lookupValueId === 0) {
                me.loadDefaults();
            } else {
                initializeData();
            }
        };

        //load options
        me.loadDefaults = function () {
            me.isInitialized.initialized = false;
            me.isNewLookup = true;
            me.lookupDetail = { categorySelection: '' };
            var promise = me.getlookupCategories();
            promise.then(function(result) {
                me.lookupCategories = result.data;
            });
            
        };


        me.isNewLookup = isNewLookup(me.lookupValueId);

        function isNewLookup(lookupValueId) {
            if (isNaN(lookupValueId)) {
                return true;
            } else if (lookupValueId > 0) {
                return false;
            }
            return true;
        };
    };
})();