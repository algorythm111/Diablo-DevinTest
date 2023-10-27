(function () {
    angular.module("settings.util")
        .service("currencyExchangeRatesGateway", svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function svcFn($resource, gatewaySvc, $q) {
        var me = this;

        //get user account details - gateway
        me.getCurrencyRateByDateRange = function (companyId, currencySymbols, dateFrom, dateTo, filters, sort) {
            var getCurrencyRateByDateRangeResource = gatewaySvc.createResourceWithParams('/em/api/currency/getCurrencyRateByDateRange', { dateFrom: dateFrom, dateTo: dateTo });
            var deferredValue = $q.defer();
            var promise = getCurrencyRateByDateRangeResource.query().$promise;
            promise.then(function (result) {
                deferredValue.resolve(result); // not using .data as we want the metadata
            });
            return deferredValue.promise;
        };
        me.deleteExchangeRate = function (exchangeRateId) {
            //let deleteSecurityMarketPricePromise = this.gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/marketprices', { id: securityId, priceDate: priceDate });
            //return deleteSecurityMarketPricePromise.delete().$promise;
        }

        me.createExchangeRate = function (exchangeRate) {
            //var createSecurityMarketPricePromise = this.gatewaySvc.createResourceWithParams('/EM/api/securities/detail/:id/marketprices', { id: securityId });
            //return createSecurityMarketPricePromise.set(exchangeRate).$promise;
        }
    };

})();