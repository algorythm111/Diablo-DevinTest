(function() {
    "use strict";

    /**
     * Creates a new instance of the TransactionDetailsPaymentsController type.
     * @constructor
     * @param paymentsResource An angular $resource object injected by the module router that
     * represents a call to the payments API that hasn't been executed yet (with the .query() method)
     */
    function TransactionPaymentsController($state, seedCapitalService, seedCapitalConstants) {
        this.columnDefinitions = seedCapitalConstants.issuancePaymentsListPageColumnDefinitions;
        this.isLoadingData = { active: true };
        this.selectedPayments = [];
        this.service = seedCapitalService;

        function processCashRepayments() {
            $state.go(seedCapitalConstants.routeNames.newPayments);
        }

        this.actionsList = [
            {
                action: processCashRepayments,
                displayName: "Process Cash Repayments",
                safeForReadOnly: false
            }
        ];

        var controller = this;

        this.getSeedCapitalTransactionsListUrl = function() {
            return seedCapitalConstants.urls.seedCapitalTransactionsListUrl;
        };

        this.paymentsDataPager = function(pageSize, page, asOfDate, filters, sort) {
            return controller.service.getPayments(pageSize, page, filters, sort)
                .finally(function() {
                    controller.isLoadingData.active = false;
                });
        };
    }

    TransactionPaymentsController.$inject = ["$state", "seedCapitalService", "seedCapitalConstants"];
    angular.module("admin.transactions.seedcapital")
        .controller("transactionPaymentsController", TransactionPaymentsController);
})();
