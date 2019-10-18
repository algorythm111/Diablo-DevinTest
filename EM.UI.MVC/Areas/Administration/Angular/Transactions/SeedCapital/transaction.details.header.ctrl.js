(function() {
    "use strict";

    function TransactionDetailsHeaderController($scope, $state, $stateParams, $window, validationService,
        uiAlertsService, seedCapitalService, seedCapitalConstants, issuancePromise, optionsPromise, $timeout) {
        this.disabledActionButtonClass = "";
        this.isLoadingData = true;
        this.issuanceId = Number($stateParams.id);
        this.service = seedCapitalService;

        this.service.issuance = issuancePromise;
        this.service.options = optionsPromise;

        var controller = this;

        function exit() {
            $window.location.href = seedCapitalConstants.urls.seedCapitalTransactionsListUrl;
        }

        function isLoadingIssuanceData() {
            return typeof controller.service.issuance === "undefined" || controller.service.issuance === null;
        }

        function isLoadingOptionsData() {
            return typeof controller.service.options === "undefined" || controller.service.options === null;
        }

        function isLoadingData() {
            return isLoadingIssuanceData() && isLoadingOptionsData();
        }

        function isProcessCashPaymentActionEnabled() {
            return controller.service.issuance.issuanceType
                .equalsIgnoreCase(seedCapitalConstants.issuanceTypes.convertibleDebt) &&
                    controller.service.issuance.interestPaymentMethod
                        .equalsIgnoreCase(seedCapitalConstants.interestPaymentMethodTypes.paidInCash);
        }

        function onIsLoadingDataChanged(newValue) {
            if (typeof newValue === "boolean" && controller.isLoadingData !== newValue) {
                controller.isLoadingData = newValue;
            }
        }

        function onManualValidation() {
            validationService.setFormDirty(controller.service.issuanceDetailsForm);
        }

        /**
         * Resets certain values in case their defaults were set by manipulating the UI form data.
         * For example, switching the security to/from SAFE or Convertible Debt or checking
         * 'Warrant Coverage' etc.
         */
        function prepIssuanceValuesForSaving() {
            if (seedCapitalConstants.securityTypes.safe.equalsIgnoreCase(controller.service.issuance.status)) {
                controller.service.issuance.debtMaturityDate = null;
                controller.service.issuance.interestPaymentMethod = null;
                controller.service.issuance.interestRate = null;
                controller.service.issuance.interestStartDate = null;
            }

            // ensure the interest rate value is null if 'interest rate varies over time' is checked
            if (controller.service.issuance.interestRateVariesOverTime) {
                controller.service.issuance.interestRate = null;
            }

            if (!controller.service.issuance.warrantCoverage) {
                controller.service.issuance.warrantCoveragePercentage = 0;
            }
        }

        function persistTransaction(exitOnSuccess) {
            var issuanceDetailsForm = controller.service.issuanceDetailsForm;

            if (issuanceDetailsForm.$valid) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();
                controller.isLoadingData = true;

                prepIssuanceValuesForSaving();
                
                controller.service.saveSeedCapitalIssuance(controller.service.issuance)
                    .then(function(result) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        if (result.successful && exitOnSuccess) {
                            controller.exit();
                        }

                        $timeout(function() { $window.location.reload(); }, 1500);
                    })
                    .catch(function(response) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(response);
                    })
                    .finally(function() {
                        controller.isLoadingData = false;
                    });
            } else {
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert({
                    message: "There are missing fields required for save. See the tabs and fields indicated below.",
                    type: "danger"
                });
                $scope.$broadcast("manualValidation", true);
            }
        }

        function processCashPayment() {
            $state.go(seedCapitalConstants.routeNames.newPayments);
        }

        function saveTransaction() {
            persistTransaction(false);
        }

        function saveTransactionAndExit() {
            persistTransaction(true);
        }

        this.actionsList = [
            {
                action: processCashPayment,
                disabled: !isProcessCashPaymentActionEnabled(),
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

        this.getSeedCapitalTransactionsListUrl = function() {
            return seedCapitalConstants.urls.seedCapitalTransactionsListUrl;
        };

        this.getTabLinkCssClass = function(tabName) {
            var activeClass = "tab-title-active";
            if (angular.isUndefined(tabName)) {
                return "";
            }
            return $state.includes(tabName) ? activeClass : "";
        };

        this.isPaymentsTabVisible = function() {
            return isProcessCashPaymentActionEnabled();
        };

        $scope.$on("manualValidation", onManualValidation);
        $scope.$watch(isLoadingData, onIsLoadingDataChanged);
    }

    TransactionDetailsHeaderController.$inject = [
        "$scope", "$state", "$stateParams", "$window", "validationService", "uiAlertsService",
        "seedCapitalService", "seedCapitalConstants", "issuancePromise", "optionsPromise", "$timeout"
    ];

    angular.module("admin.transactions.seedcapital")
        .controller("transactionDetailsHeaderController", TransactionDetailsHeaderController);
})();
