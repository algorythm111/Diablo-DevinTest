(function() {
    angular.module("admin.esppTransactions").service("adminEsppTransactionsService", svcFn);

    svcFn.$inject = ["adminEsppTransactionsGateway"];

    function svcFn(adminEsppTransactionsGateway) {
        var me = this;
        me.responseAsByteArray = true;
        me.gateway = adminEsppTransactionsGateway;
        me.isLoading = true; // spinner

        me.getTransactionAmounts = function (pageSize, pageNum, filters, sort) {
            return me.gateway.getEsppTransactionsPromise(pageSize, pageNum, filters, sort);
        }

        me.ExportAllPartTransactions = function () {
            return me.gateway.ExportAllPartTransactions(me.responseAsByteArray);
        }
    }
})();