(function() {
    "use strict";

    function exit() { }

    function processCashPayment() { }

    function saveTransaction() { }

    function saveTransactionAndExit() { }

    function TransactionDetailsHeaderController($state, $stateParams, seedCapitalService, seedCapitalConstants) {
        this.$state = $state;
        this.routeNames = seedCapitalConstants.routeNames;
        this.service = seedCapitalService;

        this.issuanceId = +$stateParams.id;
        this.disabledActionButtonClass = "";

        this.actionsList = [
            {
                action: processCashPayment,
                disabled: true,
                displayName: "Process Cash Payment",
                safeForReadOnly: false
            },
            {
                action: saveTransaction,
                displayName: "Save",
                safeForReadOnly: false
            },
            {
                action: saveTransactionAndExit,
                displayName: "Save and Exit",
                safeForReadOnly: false
            },
            {
                action: exit,
                displayName: "Exit Without Saving"
            }
        ];
    }

    TransactionDetailsHeaderController.prototype.getTabLinkCssClass = function(tabName) {
        var activeClass = "tab-title-active";
        if (angular.isUndefined(tabName)) {
            return "";
        }
        return this.$state.includes(tabName) ? activeClass : "";
    };

    TransactionDetailsHeaderController.$inject = ["$state", "$stateParams", "seedCapitalService", "seedCapitalConstants"];
    angular.module("admin.transactions.seedcapital")
        .controller("transactionDetailsHeaderController", TransactionDetailsHeaderController);
})();
