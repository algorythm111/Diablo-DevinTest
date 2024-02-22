(function() {
    angular.module("admin.esppTransactions").service("adminEsppTransactionsService", svcFn);

    svcFn.$inject = ["adminEsppTransactionsGateway", "$localStorage"];

    function svcFn(adminEsppTransactionsGateway, $localStorage) {
        var me = this;
        me.responseAsByteArray = true;
        me.gateway = adminEsppTransactionsGateway;
        me.isLoading = true; // spinner

        me.getTransactionAmounts = function (pageSize, pageNum, filters, sort) {
            return me.gateway.getEsppTransactionsPromise(pageSize, pageNum, filters, sort);
        }
        me.getIsMulticurrencyEnabled = function () {
            return $localStorage.userProfileLocal.foreignExchangeRateEnabled
                && $localStorage.userProfileLocal.companyCurrencySettings?.allowMultiCurrency
                && $localStorage.userProfileLocal.companyCurrencySettings.currencies?.length > 0;
        }
    }
})();