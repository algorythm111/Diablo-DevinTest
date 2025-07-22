(function () {
    "use strict";

    angular.module("admin.transactions").controller("adminTransactionsSecurityTransactionsDetailController", ctrlFn);

    ctrlFn.$inject = ["transactionSvc", "$state", "$stateParams", "uiAlertsService", "validationService", "$scope", "$localStorage", "$q", "lookupService"];

    function ctrlFn(transactionSvc, $state, $stateParams, uiAlertsService, validationService, $scope, $localStorage, $q, lookupService) {

        var vm = this;
        vm.transactionId = Number($stateParams.id);
        var profileStorage = $localStorage["userProfileLocal"];
        let allowMultiCurrency: boolean = profileStorage?.companyCurrencySettings?.allowMultiCurrency;
        vm.readOnlyUser = Number(profileStorage["securityLevel"]) < 10;
        vm.transactionSvc = transactionSvc;
        vm.transactionSvc.isInitialized.initialized = false;
        vm.valSvc = validationService;
        vm.stockIssueDetail = { open: true };
        vm.securityOwner = { open: true };
        vm.transferDetails = { open: true };
        vm.toggleAllText = "Collapse All";
        vm.certificateLocations = [];
        vm.spinnerStatus = {
            active: false
        };

        uiAlertsService.clearAlerts();

        vm.certificateDetail = function (targetSecurityIssueId) {
            $state.go("Transactions.SecurityTransactions.Details", { id: targetSecurityIssueId, securityTranscation: "Details" });
        };

        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.stockIssueDetail.open = vm.securityOwner.open = vm.transferDetails.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.stockIssueDetail.open = vm.securityOwner.open = vm.transferDetails.open = true;
                vm.toggleAllText = "Collapse All";
            }
        };

        vm.save = function () {
            vm.persistTransaction(false);
        };

        vm.saveAndExit = function () {
            vm.persistTransaction(true);
        };

        vm.exit = function () {
            $state.go("Transactions.SecurityTransactions", { selectedUsers: [1, 2, 3] });
        };

        vm.uncancel = function () {
            vm.spinnerStatus.active = true;
            var uncancelPromise = transactionSvc.uncancelSecurityTransaction([vm.securityTransaction.id]);
            uiAlertsService.clearAlerts();
            var alert = {
                type: "info",
                message: "Uncanceling transaction."
            };
            uiAlertsService.addNewAlert(alert);
            uncancelPromise.then(function () {
                uiAlertsService.clearAlerts();
                var alert = {
                    type: "success",
                    message: "Transaction Uncanceled Successfully"
                };
                uiAlertsService.addNewAlert(alert);
                $state.reload();
            });
            uncancelPromise.catch(function (response) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(response);
            });
            uncancelPromise.finally(function () {
                vm.spinnerStatus.active = false;
            });
        };

        vm.persistTransaction = function (shouldExit) {
            var activeForm = $scope.securityTransactionsDetailForm;
            var alert;
            if (activeForm.$valid) {
                vm.transactionSvc.isInitialized.initialized = false;
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();
                var savePromise = vm.transactionSvc.saveSecurityTransaction(vm.securityTransaction, vm.transactionId);
                savePromise.then(function (result) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                    if (result.successful && shouldExit) {
                        vm.exit();
                    }
                });
                savePromise.catch(function (response) {
                    uiAlertsService.createErrorAlert(response);
                });
                savePromise.finally(function () {
                    vm.transactionSvc.isInitialized.initialized = true;
                });
            } else {
                uiAlertsService.clearAlerts();
                alert = {};
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";

                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }
        };

        vm.updateTickerSymbol = function () {
            const selectedSecurityId = vm.securityTransaction ? vm.securityTransaction.security.id : null;
            if (!vm.securities || !Array.isArray(vm.securities)) return;
            let selectedSecurity = vm.securities.find(function (sec) {
                return sec.id === selectedSecurityId;
            });
            if (selectedSecurity && vm.securityTransaction) {
                vm.securityTransaction.tickerSymbol = selectedSecurity.tickerSymbol;
            }
        };

        vm.actionList = [
            {
                displayName: "Save",
                action: vm.save,
                safeForReadOnly: false
            },
            {
                displayName: "Save and Exit",
                action: vm.saveAndExit,
                safeForReadOnly: false
            },
            {
                displayName: "Uncancel",
                action: vm.uncancel,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: "Exit Without Saving",
                action: vm.exit
            }
        ];

        var promises = {
            detailsPromise: vm.transactionSvc.getsecurityTransactionDetails($stateParams.id).catch((error) => {
                if (error.status == "401") { vm.exit(); }
            }),
            securitiesPromise: vm.transactionSvc.getSecurities(),
            certificateLocationsPromise: lookupService.getCertificateLocations()
        };

        $q.all(promises).then(function (results) {
            vm.certificateLocations = results.certificateLocationsPromise.data.lookupValues;
            vm.securityTransaction = results.detailsPromise.data;
            vm.securityTransaction.issueDate = new Date(vm.securityTransaction.issueDate);
            if (vm.securityTransaction.cancellationDate) {
                vm.securityTransaction.cancellationDate = new Date(vm.securityTransaction.cancellationDate);
            }
            vm.securities = results.securitiesPromise.data;
            vm.transactionSvc.isInitialized.initialized = true;
            //test today
            if ($stateParams.type && $stateParams.type === "success") {
                var alert = {
                    type: "success",
                    message: $stateParams.message
                };
                uiAlertsService.addNewAlert(alert);
            }

            if (allowMultiCurrency && vm.securityTransaction.security.stockExchangeCurrency) {
                vm.stockExCurrency = vm.securityTransaction.security.stockExchangeCurrency;
            }
        }, function () {
            vm.transactionSvc.isInitialized.initialized = true;
        });

        $scope.$watch(function () {
            return vm.transactionSvc.isInitialized.initialized;
        },
            function () {
                vm.actionList.forEach(function (action) {
                    if (action.displayName === "UNCANCEL") {
                        action.disabled = vm.securityTransaction ? vm.securityTransaction.issueStatus !== "Cancelled" : true;
                    }

                });
            });

        // validation

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.securityTransactionsDetailForm);
        });
    }
})();