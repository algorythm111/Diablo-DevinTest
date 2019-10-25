(function () {
    "use strict";
    angular.module("settings.securities").service("securityGatewaySvc", svcFn);

    //Injection notation needed for proper minification
    svcFn.$inject = ["gatewaySvc", "$q", "seedCapitalGateway", "roleEnum"];

    function svcFn(gatewaySvc, $q, seedCapitalGateway, roleEnum) {
        var vm = this;

        /**
         * Returns a promise that, when resolved, contains a combined array of all security
         * objects for the current company (common, preferred, convertible debt, SAFE, etc.)
         */
        vm.getAllSecuritiesListPromise = function(roleId) {
            // Get non-seed capital security types only if current role is ESPP Plan Admin or ESPP accounting admin
            if ((typeof roleId === "number" && roleId === roleEnum.ESPP_Plan_Admin) || (typeof roleId === "number" && roleId === roleEnum.ESPP_ACCOUNTING_ADMIN)) {
                return vm.getSecurityListPromise();
            }

            var deferred = $q.defer();

            $q.all([vm.getSecurityListPromise(), seedCapitalGateway.getSeedCapitalList()])
                .then(function(metaResult) {
                    var result = [];

                    metaResult.forEach(function(group) {
                        group.forEach(function(security) {
                            result.push(security);
                        });
                    });

                    deferred.resolve(result);
                });

            return deferred.promise;
        };

        vm.getSecurityOptions = function () {
            var getSecurityOptions = gatewaySvc.createResource('/EM/api/securities/securityoptions');
            var deferredValue = $q.defer();
            var actualPromise = getSecurityOptions.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        vm.getSecurityListPromise = function () {
            var securityListResource = gatewaySvc.createResource('/EM/api/securities');
            var deferredValue = $q.defer();
            var actualPromise = securityListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        vm.getSecurityDetailsPromise = function (securityId) {
            var securityDetailsPromise = gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id', { id: securityId });
            return securityDetailsPromise.query().$promise;
        };

        vm.getBlackoutPeriods = function (securityId, periodId) {
            var securityDetailsPromise = gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/blackoutperiods', { id: securityId });
            return securityDetailsPromise.query().$promise;
        };

        vm.deleteBlackoutPeriod = function (securityId, periodId) {
            var securityDetailsPromise = gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/blackouts/:pid', { id: securityId, pid: periodId });
            return securityDetailsPromise.delete().$promise;
        };

        vm.getBlackoutPeriodDetails = function (securityId, periodId) {
            var securityDetailsPromise = gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/blackouts/:pid', { id: securityId, pid: periodId });
            return securityDetailsPromise.query().$promise;
        };

        vm.createBlackoutPeriod = function (blackout, securityId) {
            var securityDetailsPromise = gatewaySvc.createResourceWithParams('/EM/api/securities/detail/blackouts/:id', { id: securityId });
            return securityDetailsPromise.set(blackout).$promise;
        };

        vm.updateSecurity = function (security) {
            var updateSecurityResource = gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id', { id: security.id }, false);
            return updateSecurityResource.update(security).$promise;
        };

        vm.createSecurity = function (security) {
            var createSecurityResource = gatewaySvc.createResource('/EM/api/securities/detail');
            return createSecurityResource.set(security).$promise;
        };

        vm.deleteSecurity = function (securityId) {
            var deleteSecurityResource = gatewaySvc.createResourceWithParams('/EM/api/securities/:id', { id: securityId }, false);
            return deleteSecurityResource.delete().$promise;
        };

        vm.saveStockSplits = function (securityId, splits) {
            var updateResource = gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/stocksplits', { id: securityId });
            return updateResource.update(splits).$promise;
        };

        vm.getSecurityMarketPrices = function (securityId, page, pageSize, filters, sort) {
            var getMarketPricesPromise = gatewaySvc
                .createResourceWithParams('/EM/api/securities/detail/:id/marketprices',
                    {
                        id: securityId,
                        page: page,
                        pageSize: pageSize,
                        filters: filters,
                        sort: sort
                    });
            return getMarketPricesPromise.query().$promise;
        };

        vm.createSecurityMarketPrice = function(securityId, price) {
            var createSecurityMarketPricePromise = gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/marketprices', { id: securityId });
            return createSecurityMarketPricePromise.set(price).$promise;
        };

        vm.updateSecurityMarketPrice = function(securityId, price) {
            var updateSecurityMarketPricePromise = gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/marketprices', { id: securityId });
            return updateSecurityMarketPricePromise.update(price).$promise;
        };

        vm.deleteSecurityMarketPrice = function(securityId, priceDate) {
            var deleteSecurityMarketPricePromise = gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/marketprices', { id: securityId, priceDate: priceDate });
            return deleteSecurityMarketPricePromise.delete().$promise;
        };

        vm.getStockSplits = function (securityId) {
            var getResource = gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/stocksplits', { id: securityId });
            return getResource.query().$promise;
        };
    }

})();
