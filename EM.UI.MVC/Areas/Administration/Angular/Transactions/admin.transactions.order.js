"use strict";
(function () {
    angular.module('admin.transactions').controller('adminTransactionsOrderController', ctrlFn);
    ctrlFn.$inject = ["transactionSvc", "uiAlertsService"];
    function ctrlFn(transactionSvc, uiAlertsService) {
        var vm = this;
        // accordion controls
        uiAlertsService.clearAlerts();
        vm.transactionSvc = transactionSvc;
        if (!vm.transactionSvc.isInitialized.initialized) {
            vm.transactionSvc.initializeExercise();
        }
        vm.brokerageFirmInformation = { open: true };
        vm.saleInformation = { open: true };
        vm.participantTransactionCosts = { open: true };
        vm.distributedMethod = { open: true };
        vm.generalInformation = { open: true };
        vm.otherInformation = { open: true };
        vm.toggleAllText = "Collapse All";
        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.brokerageFirmInformation.open = vm.saleInformation.open =
                    vm.participantTransactionCosts.open = vm.distributedMethod.open =
                        vm.generalInformation.open = vm.otherInformation.open = false;
                vm.toggleAllText = "Expand All";
            }
            else {
                vm.brokerageFirmInformation.open = vm.saleInformation.open =
                    vm.participantTransactionCosts.open = vm.distributedMethod.open =
                        vm.generalInformation.open = vm.otherInformation.open = true;
                vm.toggleAllText = "Collapse All";
            }
        };
    }
})();
//# sourceMappingURL=admin.transactions.order.js.map