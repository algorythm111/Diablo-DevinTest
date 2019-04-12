(function() {
    angular.module("admin.esppTransactions").service("adminEsppTransactionsGateway", svcFn);

    svcFn.$inject = ["gatewaySvc"];

    function svcFn(gatewaySvc) {
        var me = this;

        me.getEsppTransactionsPromise = function (pageSize, pageNum, filters, sort) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/transactionAmounts", { pageNum: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return resource.query().$promise;
        }

        me.ExportAllPartTransactions = function (responseAsByteArray) {
            var resource = gatewaySvc
                .createResourceWithParams("/em/api/espp/exportallparttransactions",
                    { }, null, false, responseAsByteArray);
            return resource.set().$promise;
        }
    }
})();