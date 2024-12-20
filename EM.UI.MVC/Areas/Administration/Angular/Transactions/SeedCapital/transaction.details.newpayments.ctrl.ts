(function() {
    "use strict";

    var constants = {
        defaults: {
            issuanceListFilters: {
                interestPaymentMethod: ["Paid in Cash"],
                status: ["A"]
            },
            issuanceListSort: {
                sortColumn: "ISSUEDATE",
                sortDescending: true
            },
            /** Model defaults */
            model: {
                partialInterestFixedAmount: null,
                partialInterestPercentageAmount: null,
                paymentDate: new Date(),
                paymentOptions: null
            }
        },
        /**
         * Value translations/mappings for the paymentOptions radio button input element group.
         */
        paymentOptions: {
            payCurrentInterestAccrued: 1,
            payPartialInterestAccrued: 2
        }
    };

    /**
     * @typedef PaymentsModel
     *
     * @property {number} partialInterestFixedAmount A number representing the partial dollar amount to apply to interest
     * @property {number} partialInterestPercentageAmount A number representing a percentage of the total accrued interest to pay
     */

    /**
     * @typedef NewPaymentsController
     * @property {PaymentsModel} model The model used to bind the view form fields to.
     */

    /**
     * Initializes a new instance of the 'transactionDetailsNewPaymentsController'
     * @constructor
     */
    function NewPaymentsController($scope, $state, seedCapitalService, seedCapitalConstants, uiAlertsService, validationService) {
        this.$scope = $scope;
        this.actionsList = [];
        this.columnDefinitions = seedCapitalConstants.issuanceListPageColumnDefinitions;
        this.disabledActionButtonClass = "";
        this.isLoadingData = { active: true };
        this.model = constants.defaults.model;
        this.selectedIssuanceRecords = [];
        this.service = seedCapitalService;
        this.uiAlertsService = uiAlertsService;
        this.validationService = validationService;
        
        var controller = this, refreshIssuancesList;

        function handleCreateNewPaymentsErrorResponse(result) {
            // if the result was mixed (one or more successes mixed with one or more errors)
            if (result.data.createdIds.length > 0) {
                // refresh the issuances list so the successfull payment(s) are reflected in the "interest accrued" column
                if (typeof refreshIssuancesList === "function" && refreshIssuancesList !== null) {
                    refreshIssuancesList();
                }
                controller.uiAlertsService.addNewAlert({
                    message: "Succesfully created " + result.data.createdIds.length + " payment(s)",
                    type: "success"
                });
            }

            // show error message
            if (result.data.errors.length > 0) {
                controller.uiAlertsService.addNewAlert({
                    message: "Payment amount exceeded interest accrued for " + result.data.errors.length + " issuance(s)",
                    type: "danger"
                });
            }
        }

        /**
         * Internal/private function that handles submitting new payments. Called when the "Submit Payments" action
         * item/button is clicked.
         */
        function submitNewPayments() {
            var payments = {
                issuanceIds: controller.selectedIssuanceRecords.map(function(i) {
                    return i.id;
                }),
                partialInterestFixedAmount: controller.model.partialInterestFixedAmount,
                partialInterestPercentageAmount: controller.model.partialInterestPercentageAmount,
                payCurrentInterestAccrued: Number(controller.model.paymentOptions) === constants.paymentOptions.payCurrentInterestAccrued,
                paymentDate: controller.model.paymentDate,
                payPartialInterestAccrued: Number(controller.model.paymentOptions) === constants.paymentOptions.payPartialInterestAccrued
            };

            controller.uiAlertsService.clearAlerts();
            controller.isLoadingData.active = true;

            controller.service.createPayments(payments)
                .then(function() {
                    $state.go(seedCapitalConstants.routeNames.payments);
                })
                .catch(function(error) {
                    handleCreateNewPaymentsErrorResponse(error);
                })
                .finally(function() {
                    controller.isLoadingData.active = false;
                });
        }

        /** @property submitPaymentsAction
         *  Exposed as a property so that it can be enabled/disabled by controller methods.
         */
        this.submitPaymentsAction = {
            action: submitNewPayments,
            disabled: true,
            displayName: "Submit Payments",
            safeForReadOnly: false
        }
        this.actionsList.push(this.submitPaymentsAction);

        /**
         * Helper function used to get a URL for the main Seed Capital issuances/transactions list page
         * in the HTML template.
         */
        this.getSeedCapitalTransactionsListUrl = function() {
            return seedCapitalConstants.urls.seedCapitalTransactionsListUrl;
        };

        /**
         * Called by the list-page directive in order to fetch data from the server.
         * @param {number} pageSize A number representing the number of records to retrieve per page/request
         * @param {number} page If pagination is used/applicable, this will be the page number to fetch from the server.
         * @param {Date} asOfDate A date object that is not used by the server-side API
         * @param {object} filters An object containing key/value pairs where keys are entity property names to filter on
         * and the values are an array containing the values to filter.
         * @param {object} sort An object containing key/value pairs 
         */
        this.dataPaginator = function(pageSize, page, asOfDate, filters, sort) {
            // filters must always contain at least the key/value pairs defined in
            // constants.defaults.issuanceListFilters as we only want to display "active"
            // issuances and those that are set to an interest payment method of "paid in cash"
            filters = typeof filters === "undefined" || filters === null
                ? constants.defaults.issuanceListFilters
                : angular.extend(constants.defaults.issuanceListFilters, filters);

            sort = typeof sort === "undefined" || sort === null
                ? constants.defaults.issuanceListSort
                : sort;

            return controller.service.getTransactions(pageSize, page, filters, sort);
        };

        /**
         * Determines whether or not the HTML fieldset containing input#partialInterestFixedAmount and
         * input#partialInterestPercentageAmount elements should be disabled or not.
         * @returns {boolean} true if the fieldsset should be disabled; otherwise false
         */
        this.isPartialInterestPaymentOptionsDisabled = function() {
            return Number(controller.model.paymentOptions) === constants.paymentOptions.payCurrentInterestAccrued;
        };

        /**
         * Called by the list-page directive when one of the column header filters changes.
         */
        this.onIssuanceFilterChange = function() {
            // TODO Implement as necessary
            // Here is where we'd need to manually create a filters object and refresh/call
            // the dataPaginator function since server-side filtering is enabled
        };

        /**
         * Called when the HTML input element's value bound to controller.model.partialInterestFixedAmount changes.
         */
        this.onPartialInterestFixedAmountChange = function() {
            if (controller.model.partialInterestPercentageAmount !== null) {
                controller.model.partialInterestPercentageAmount = null;
            }

            if (controller.model.paymentOptions !== constants.paymentOptions.payPartialInterestAccrued) {
                controller.model.paymentOptions = constants.paymentOptions.payPartialInterestAccrued;
            }
        };

        /**
         * Sets the {@link partialInterestFixedAmount} value to null when the {@link partialInterestPercentageAmount}
         * property changes.
         */
        this.onPartialInterestPercentageAmountChange = function() {
            if (controller.model.partialInterestFixedAmount !== null) {
                controller.model.partialInterestFixedAmount = null;
            }

            if (controller.model.paymentOptions !== constants.paymentOptions.payPartialInterestAccrued) {
                controller.model.paymentOptions = constants.paymentOptions.payPartialInterestAccrued;
            }
        };

        /**
         * Determines if the HTML input element bound to controller.model.partialInterestFixedAmount
         * should show as disabled or not.
         * @returns {boolean} true if the bound input element should be disabled; otherwise false.
         */
        this.partialInterestFixedAmountDisabled = function() {
            return typeof controller.model.partialInterestPercentageAmount !== "undefined" &&
                controller.model.partialInterestPercentageAmount !== null &&
                !isNaN(Number(controller.model.partialInterestPercentageAmount));
        };

        /**
         * Determines if the HTML input element bound to controller.model.partialInterestPercentageAmount
         * should show as disabled or not.
         * @returns {boolean} true if the bound input element should be disabled; otherwise false.
         */
        this.partialInterestPercentageAmountDisabled = function() {
            return typeof controller.model.partialInterestFixedAmount !== "undefined" &&
                controller.model.partialInterestFixedAmount !== null &&
                !isNaN(Number(controller.model.partialInterestFixedAmount));
        };

        /**
         * Resets the 'newPaymentsForm' form. 
         * Handles the click event for the 'Reset' button.
         */
        this.onResetClick = function() {
            controller.model.partialInterestFixedAmount = null;
            controller.model.partialInterestPercentageAmount = null;
            controller.model.paymentDate = new Date();
            controller.model.paymentOptions = null;

            controller.validationService.setFormPristine($scope.newPaymentsForm);
        };

        /**
         * Handles the click event for the 'View Records' button.
         */
        this.onViewRecordsClick = function() {
            // TODO Need more information; the button this handler is bound to was in design wireframe but not sure what it's is used for exactly
        };

        /**
         * Called by the list page directive and used to set the reference to its data pager function
         * @param {function} dataPager The function the list page directive uses to call the API
         */
        this.setRefreshIssuancesList = function(dataPager) {
            refreshIssuancesList = dataPager;
        };

        /**
         * Determines if the "Submit Payments" button should be disabled or not.
         * @returns {boolean} true if the "Submit Payments" button should be disabled; otherwise false.
         * 
         * For the "Submit Payments" button to be enabled the following must be true:
         *   - At least one issuance must be selected
         *   - One of the payment options must be selected ('Pay Current Interest Accrued' or 'Pay Partial Interest')
         *   - If 'Pay Partial Interest' is selected, either 'Pay Fixed Amount' or 'Pay Percentage' must contain valid numbers
         *
         * The value this function returns is watched using $scope.$watch. If the value changes,
         * {@link onShouldDisableSubmitPaymentsButtonChange} is called.
         */
        function shouldDisableSubmitPaymentsButton() {
            if (controller.isLoadingData.active || controller.selectedIssuanceRecords.length === 0 || controller.model.paymentOptions === null ||
                (Number(controller.model.paymentOptions) !== constants.paymentOptions.payCurrentInterestAccrued &&
                    Number(controller.model.paymentOptions) !== constants.paymentOptions.payPartialInterestAccrued)) {
                return true;
            }

            var paymentOptionValue = Number(controller.model.paymentOptions),
                partialInterestFixedAmountIsInvalid = paymentOptionValue === constants.paymentOptions.payPartialInterestAccrued &&
                    (typeof controller.model.partialInterestFixedAmount !== "number" ||
                        Number(controller.model.partialInterestFixedAmount) < 0),
                partialInterestPercentageAmountIsInvalid = paymentOptionValue === constants.paymentOptions.payPartialInterestAccrued &&
                    (typeof controller.model.partialInterestPercentageAmount !== "number" ||
                        Number(controller.model.partialInterestPercentageAmount) < 0);

            return (partialInterestFixedAmountIsInvalid && partialInterestPercentageAmountIsInvalid);
        }

        /**
         * Disables the 'Submit Payments' button.
         * Called when the {@link shouldDisableSubmitPaymentsButton} function return value changes.
         * @param {boolean} newValue The new value
         * @param {boolean} oldValue The previous value
         */
        function onShouldDisableSubmitPaymentsButtonChange(newValue, oldValue) {
            if (newValue === oldValue || controller.submitPaymentsAction.disabled === newValue) {
                return;
            }

            controller.submitPaymentsAction.disabled = newValue;
        }

        $scope.$watch(shouldDisableSubmitPaymentsButton, onShouldDisableSubmitPaymentsButtonChange);        
    }
    
    NewPaymentsController.$inject = ["$scope", "$state", "seedCapitalService", "seedCapitalConstants", "uiAlertsService", "validationService"];
    angular.module("admin.transactions.seedcapital").controller("transactionDetailsNewPaymentsController", NewPaymentsController);
})();
