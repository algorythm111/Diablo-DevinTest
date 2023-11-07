(function () {
    angular.module("settings.util")
        .service("currencyExchangeRatesGateway", svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function svcFn($resource, gatewaySvc, $q) {
        var me = this;

        me.getExchangeRate = function (companyId, dateFrom, dateTo, filters, sort) {
            var getCurrencyRateByDateRangeResource = gatewaySvc.createResourceWithParams('/em/api/fxrate/company/:companyId/getExchangeRate', { companyId: companyId, dateFrom: dateFrom, dateTo: dateTo });
            var deferredValue = $q.defer();
            var promise = getCurrencyRateByDateRangeResource.query().$promise;
            promise.then(function (result) {
                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        };
        me.deleteExchangeRate = function (companyId, rateIds) {
            let deleteSecurityMarketPricePromise = gatewaySvc.createResourceWithParams('/em/api/fxrate/company/:companyId/deleteExchangeRate', { companyId: companyId, rateIds: rateIds });
            return deleteSecurityMarketPricePromise.delete().$promise;
        }

        me.createExchangeRate = function (companyId, exchangeRate) {
            var createExchangeRatePromise = gatewaySvc.createResourceWithParams('/em/api/fxrate/company/:companyId/createExchangeRate', { companyId: companyId });
            return createExchangeRatePromise.set(exchangeRate).$promise;
        }

        me.updateExchangeRate = function (companyId, exchangeRate) {
            var createExchangeRatePromise = gatewaySvc.createResourceWithParams('/em/api/fxrate/company/:companyId/updateExchangeRate', { companyId: companyId });
            return createExchangeRatePromise.update(exchangeRate).$promise;
        }
    };

})();