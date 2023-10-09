"use strict";
(function () {
    "use strict";
    function setSeedCapitalIdFilter(definitions, seedCapitalIdNumber) {
        if (typeof seedCapitalIdNumber !== "string") {
            return;
        }
        for (var index = 0; index < definitions.length; index++) {
            if (definitions[index].name.equalsIgnoreCase("seedCapitalIdNumber")) {
                definitions[index].filter.term = seedCapitalIdNumber;
                break;
            }
        }
    }
    /**
     * Creates a new instance of the TransactionDetailsPaymentsController type.
     * @constructor
     * @param paymentsResource An angular $resource object injected by the module router that
     * represents a call to the payments API that hasn't been executed yet (with the .query() method)
     */
    function TransactionDetailsPaymentsController(uiAlertsService, seedCapitalService, seedCapitalConstants) {
        this.columnDefinitions = seedCapitalConstants.issuancePaymentsListPageColumnDefinitions;
        this.isLoadingData = { active: true };
        this.selectedPayments = [];
        this.service = seedCapitalService;
        var controller = this, loadPaymentsFiltered = true;
        this.paymentsDataPager = function (pageSize, page, asOfDate, filters, sort) {
            return controller.service.getPayments(pageSize, page, filters, sort)
                .finally(function () {
                controller.isLoadingData.active = false;
                // I can't get the filter term to show up programtically any other way yet
                // There has to be a better approach
                if (loadPaymentsFiltered) {
                    setSeedCapitalIdFilter(controller.columnDefinitions, controller.service.issuance.seedCapitalIdNumber);
                    loadPaymentsFiltered = false;
                }
            });
        };
        uiAlertsService.clearAlerts();
    }
    TransactionDetailsPaymentsController.$inject = ["uiAlertsService", "seedCapitalService", "seedCapitalConstants"];
    angular.module("admin.transactions.seedcapital")
        .controller("transactionDetailsPaymentsController", TransactionDetailsPaymentsController);
})();
//# sourceMappingURL=transaction.details.payments.ctrl.js.map