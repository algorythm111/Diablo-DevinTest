(function() {
    "use strict";
    angular.module("admin.transactions")
        .controller("adminTransactionsSecurityTransactionsRepurchaseSharesController", ctrlFn);

    ctrlFn.$inject = ["transactionSvc", "$stateParams", "$state", "$q", "uiAlertsService", "validationService", "$scope"];

    function ctrlFn(transactionSvc, $stateParams, $state, $q, uiAlertsService, validationService, $scope) {
        var vm = this;
        vm.transactionSvc = transactionSvc;
        uiAlertsService.clearAlerts();
        vm.valSvc = validationService;
        

        vm.validationContext = {
            repurchaseSharesForm: true
        }
        vm.selectedTransactions = $stateParams.selectedTransactions;
        if (!vm.selectedTransactions) {
            $state.go("Transactions.SecurityTransactions");
        }
        vm.selectedTransactions.forEach(function(transaction) {
            transaction.repurchasePrice = transaction.sharePrice;
        });
        vm.processRepurchase = function () {
            var isValid = vm.validationContext.repurchaseSharesForm;
            var alert = {};
            if (isValid) {
                uiAlertsService.clearAlerts();
                alert = {
                    type: "info",
                    message: "Processing repurchase."
                }
                uiAlertsService.addNewAlert(alert);
                vm.transactionSvc.isInitialized.initialized = false;
                var repurchasePromises = [];
                vm.selectedTransactions.forEach(function(transaction) {
                    var repurchaseDetails = {
                        repurchaseDate: vm.repurchaseDate,
                        sharesToRepurchase: transaction.sharesToRepurchase,
                        repurchasePrice: transaction.repurchasePrice
                    }
                    var promise = vm.transactionSvc.repurchaseShares(transaction.id, repurchaseDetails);
                    repurchasePromises.push(promise);
                });
                $q.all(repurchasePromises)
                    .then(
                        function(results) {
                            vm.transactionSvc.isInitialized.initialized = true;
                            uiAlertsService.clearAlerts();
                            alert = {
                                type: "success",
                                message: "Shares Repurchased Successfully."
                            }
                            uiAlertsService.addNewAlert(alert);
                        },
                        function(response) {
                            vm.transactionSvc.isInitialized.initialized = true;
                            uiAlertsService.clearAlerts();
                            uiAlertsService.createErrorAlert(response);
                        });
            } else {
                uiAlertsService.clearAlerts();
                vm.validationContext.persistTabErrors = true;
                alert = {};
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";
                
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }
        }

        vm.exit = function() {
            $state.go("Transactions.SecurityTransactions");
        }
        vm.actionList = [
            {
                displayName: "Process Repurchase",
                action: vm.processRepurchase
            },
            {
                displayName: "Exit Without Saving",
                action: vm.exit
            }
        ];


        // validation

        $scope.$watch('repurchaseSharesForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.repurchaseSharesForm = value;
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.repurchaseSharesForm);
        });
    }
})();