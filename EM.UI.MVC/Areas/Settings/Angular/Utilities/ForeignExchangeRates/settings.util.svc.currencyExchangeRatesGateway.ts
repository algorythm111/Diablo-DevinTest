(function () {
    angular.module("settings.util")
        .service("currencyExchangeRatesGateway", svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function svcFn($resource, gatewaySvc, $q) {
        var me = this;

        me.getExchangeRate = function (companyId, dateFrom, dateTo, filters, sort) {
            var getCurrencyRateByDateRangeResource = gatewaySvc.createResourceWithParams('/em/api/currency/:companyId/getExchangeRate', { companyId: companyId, dateFrom: dateFrom, dateTo: dateTo });
            var deferredValue = $q.defer();
            var promise = getCurrencyRateByDateRangeResource.query().$promise;
            promise.then(function (result) {
                deferredValue.resolve(result); // not using .data as we want the metadata
            });
            return deferredValue.promise;
        };
        me.deleteExchangeRate = function (companyId, rateIds) {
            let deleteSecurityMarketPricePromise = gatewaySvc.createResourceWithParams('/em/api/currency/:companyId/deleteExchangeRate', { companyId: companyId, rateIds: rateIds });
            return deleteSecurityMarketPricePromise.delete().$promise;
        }

        me.createExchangeRate = function (companyId, exchangeRate) {
            var createExchangeRatePromise = gatewaySvc.createResourceWithParams('/em/api/currency/:companyId/createExchangeRate', { companyId: companyId });
            return createExchangeRatePromise.set(exchangeRate).$promise;
        }
    };

})();