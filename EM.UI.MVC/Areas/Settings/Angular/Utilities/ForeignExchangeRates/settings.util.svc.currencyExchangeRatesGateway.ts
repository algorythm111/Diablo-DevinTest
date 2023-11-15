(function () {
    angular.module("settings.util")
        .service("currencyExchangeRatesGateway", svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function svcFn($resource, gatewaySvc, $q) {
        var me = this;
        const fxRateUrl = '/em/api/fxrate';

        me.getExchangeRate = function (dateFrom, dateTo, page, pageSize, filters, sort) {
            var getCurrencyRateByDateRangeResource = gatewaySvc.createResourceWithParams(fxRateUrl, { dateFrom: dateFrom, dateTo: dateTo, pageSize: pageSize, page: page, filters: filters, sort: sort });
            var deferredValue = $q.defer();
            var promise = getCurrencyRateByDateRangeResource.query().$promise;
            promise.then(function (result) {
                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        };
        me.deleteExchangeRate = function (rateIds) {
            let deleteSecurityMarketPricePromise = gatewaySvc.createResourceWithParams(fxRateUrl, { rateIds: rateIds });
            return deleteSecurityMarketPricePromise.delete().$promise;
        }
        me.createExchangeRate = function (exchangeRate) {
            var createExchangeRatePromise = gatewaySvc.createResourceWithParams(fxRateUrl);
            return createExchangeRatePromise.set(exchangeRate).$promise;
        }
        me.updateExchangeRate = function (exchangeRate) {
            var createExchangeRatePromise = gatewaySvc.createResourceWithParams(fxRateUrl);
            return createExchangeRatePromise.update(exchangeRate).$promise;
        }
    };

})();