(function() {
    "use strict";

    /**
     * Creates a new instance of the TransactionDetailsPaymentsController type.
     * @constructor
     * @param paymentsResource An angular $resource object injected by the module router that
     * represents a call to the payments API that hasn't been executed yet (with the .query() method)
     */
    function TransactionPaymentsController($scope, $state, $confirm, uiAlertsService, seedCapitalService, seedCapitalConstants) {
        this.columnDefinitions = seedCapitalConstants.issuancePaymentsListPageColumnDefinitions;
        this.isLoadingData = { active: true };
        this.selectedPayments = [];
        this.service = seedCapitalService;
        
        var controller = this,
            deletePaymentsAction = {
                action: null,
                disabled: true,
                displayName: "Delete Selected Payments",
                safeForReadOnly: false
            },
            refreshPaymentsList;

        /**
         * The function referenced by the deletePaymentsAction's action property and called when the
         * user clicks on the associated 'Delete Payments' button
         */
        function deleteSelectedPayments() {
            if (controller.selectedPayments.length === 0) {
                return;
            }

            $confirm({ text: "Selected payment(s) will be deleted. This cannot be reversed." }, { size: "sm" })
                .then(function() {
                    var paymentIds = controller.selectedPayments.map(function(p) {
                        return p.id;
                    });

                    uiAlertsService.clearAlerts();
                    controller.isLoadingData.active = true;

                    controller.service.deletePayments(paymentIds)
                        .then(function(result) {
                            var alert = {
                                message: result.recordsChanged + " payment(s) deleted successfully",
                                type: "success"
                            }

                            uiAlertsService.addNewAlert(alert);
                        })
                        .catch(function() {
                            uiAlertsService.addNewAlert({
                                message: "An error occurred processing one or more payment deletion requests",
                                type: "danger"
                            });
                        })
                        .finally(function() {
                            if (typeof refreshPaymentsList === "function" && refreshPaymentsList !== null) {
                                refreshPaymentsList();
                            }
                            controller.isLoadingData.active = false;
                        });
                });
        }

        /**
         * Returns the payment objects that are currently checked/selected by the user in the UI.
         */
        function getSelectedPayments() {
            return controller.selectedPayments;
        }

        /**
         * Handles changes to the selected payments.
         * This function enables/disables the 'Delete Payments' action menu button as appropriate.
         * @param {Array} newValue The new value of the selected payments array.
         * @param {Array} oldValue The old balue of the selected payments array.
         */
        function onSelectedPaymentsChange(newValue, oldValue) {
            if (oldValue === newValue) {
                return;
            }

            deletePaymentsAction.disabled = shouldDisableDeletePaymentsAction(newValue);
        }

        /**
         * The 'Process Cash Payments' action menu item function.
         */
        function processCashRepayments() {
            $state.go(seedCapitalConstants.routeNames.newPayments);
        }

        /**
         * Determines if the 'Delete Payments' action menu button should be disabled or not.
         * @param {Array} payments An array of the selected payments from the list page.
         * @returns {boolean} true if the 'Delete Payments' action should be disabled; otherwise, false.
         */
        function shouldDisableDeletePaymentsAction(payments) {
            return angular.isUndefined(payments) || payments.length === 0;
        }

        /**
         * Gets the URL to the main Seed Capital Issuance list page in admin/transactions
         */
        this.getSeedCapitalTransactionsListUrl = function() {
            return seedCapitalConstants.urls.seedCapitalTransactionsListUrl;
        };

        /**
         * Called by the list-page directive in order to fetch data from the server.
         */
        this.paymentsDataPager = function(pageSize, page, asOfDate, filters, sort) {
            return controller.service.getPayments(pageSize, page, filters, sort)
                .finally(function() {
                    controller.isLoadingData.active = false;
                });
        };

        /**
         * Called by the list page directive and used to set the reference to its data pager function
         * @param {any} dataPagerFunction The function the list page directive uses to call the API
         */
        this.setRefreshFunction = function(dataPagerFunction) {
            refreshPaymentsList = dataPagerFunction;
        };

        // Set up action menu items
        deletePaymentsAction.action = deleteSelectedPayments;
        this.actionsList = [
            {
                action: processCashRepayments,
                displayName: "Process Cash Repayments",
                safeForReadOnly: false
            },
            deletePaymentsAction
        ];

        $scope.$watch(getSelectedPayments, onSelectedPaymentsChange);
    }

    TransactionPaymentsController.$inject = [
        "$scope", "$state", "$confirm", "uiAlertsService", "seedCapitalService", "seedCapitalConstants"
    ];

    angular.module("admin.transactions.seedcapital")
        .controller("transactionPaymentsController", TransactionPaymentsController);
})();
