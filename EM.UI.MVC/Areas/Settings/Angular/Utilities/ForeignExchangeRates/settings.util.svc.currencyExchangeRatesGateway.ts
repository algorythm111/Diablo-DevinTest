(function () {
    angular.module("settings.util")
      .service("currencyExchangeRatesGateway", svcFn);

    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function svcFn($resource, gatewaySvc, $q) {
        var me = this;

        //get user account details - gateway
      me.getCurrencyRateByDateRange = function (dateFrom, dateTo, filters, sort) {
        var getCurrencyRateByDateRangeResource = gatewaySvc.createResourceWithParams('/em/api/currency/getCurrencyRateByDateRange', { dateFrom: dateFrom, dateTo: dateTo });
            var deferredValue = $q.defer();
        var promise = getCurrencyRateByDateRangeResource.query().$promise;
            promise.then(function (result) {
                deferredValue.resolve(result); // not using .data as we want the metadata
            });
            return deferredValue.promise;
        };

    };

})();