(function() {
    "use strict";

    newConversionIssuancesController.$inject = ["newConversionService", "$q", "$scope", "$sessionStorage", "$timeout", "$window", "uiGridConstants"];
    angular.module("admin.transactions.seedcapital").controller("newConversionIssuancesController", newConversionIssuancesController);

    var constants = {
        formName: "conversionIssuancesForm"
    };

    /**
     * Constructor function creates a new instance of the newConversionIssuancesController angular controller.
     * @constructor
     */
    function newConversionIssuancesController(newConversionService, $q, $scope, $sessionStorage, $timeout, $window, uiGridConstants) {
        this.$storage = $sessionStorage;
        this.$timeout = $timeout;
        this.columnDefinitions = createColumnDefinitions(uiGridConstants);
        this.dataPager = dataPager;
        this.isDataLoaded = true;
        this.service = newConversionService;
        this.viewName = "Issuance Selection";

        this.service.validator.context.activeForm = constants.formName;

        $scope.$watch(getSelectedIssuances, onSelectedIssuancesChange);
        $scope.$on("filtersChanged", onFiltersChanged);
        
        var vm = this;
        
        //#region public functions

        vm.dataTransformer = function(originalData) {
            // filter response so that only "Active" issuances are displayed
            return originalData.filter(function(issuance) {
                return issuance.status === "Active";
            });
        };

        //#endregion
        
        //#region private functions

        function dataPager(pageSize, pageNumber, dateFilter, filters, sort) {
            var dateFilterLocal;
            if (angular.isUndefined(dateFilter)) {
                dateFilterLocal = new Date();
            } else {
                dateFilterLocal = dateFilter;
            }

            if (angular.isUndefined(filters)) {
                filters = {};
            }

            filters.status = ["A"];

            return vm.service.getSeedCapitalIssuances(pageSize, pageNumber, dateFilterLocal, filters, sort);
        }

        function getSelectedIssuances() {
            return vm.service.model.selectedIssuances;
        }

        function onFiltersChanged() {
            vm.isDataLoaded = false;
            vm.dataPager = dataPager;
            vm.$timeout(function() {
                vm.isDataLoaded = true;
            });
        }

        function onSelectedIssuancesChange(newValue, oldValue) {
            if (newValue === oldValue) {
                return;
            }

            if (newValue.length > 0) {
                vm.service.validator.context.issuanceTabIsValid = true;
                vm.service.issuancesListTouched = true;
            } else if (vm.service.issuancesListTouched) {
                vm.service.validator.context.issuanceTabIsValid = false;
            }
        }

        //#endregion
    }

    //#region utility functions

    function createColumnDefinitions(uiGridConstants) {
        return [
            { displayName: "NAME", field: "equityHolder.displayName", visible: true },
            {
                defaultSort: { direction: uiGridConstants.ASC, priority: 0 },
                displayName: "PARTICIPANT ID",
                field: "equityHolder.equityHolderCode",
                type: "numberStr",
                visible: true
            },
            { displayName: "SEED CAPITAL ID", field: "debtIdNumber", visible: true },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency: debtIssued || 2",
                displayName: "PRINCIPAL ISSUED",
                field: "debtIssued",
                headerCellClass: "grid-align-number-right-header",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "ISSUE DATE",
                field: "issueDate",
                type: "date",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency: interestAccruedToDate || 2",
                displayName: "INTEREST ACCRUED",
                field: "interestAccruedToDate",
                headerCellClass: "grid-align-number-right-header",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "INTEREST START DATE",
                field: "interestStartDate",
                type: "date",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency: cashResidual || 2",
                displayName: "CONVERSION RESIDUAL",
                field: "cashResidual",
                filter: { type: "select" },
                headerCellClass: "grid-align-number-right-header",
                visible: false
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency: interestPaid || 2",
                displayName: "INTEREST PAID IN CASH",
                field: "interestPaid",
                headerCellClass: "grid-align-number-right-header",
                visible: false
            },
            { displayName: "ISSUE STATUS", field: "status", filter: { type: "select" }, visible: true },
            { displayName: "SECURITY HOLDER CATEGORY", field: "securityHolderCategory", filter: { type: "select" }, visible: false },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency: debtConverted || 2",
                displayName: "DEBT CONVERTED",
                field: "debtConverted",
                headerCellClass: "grid-align-number-right-header",
                type: "number",
                visible: false
            },
            { displayName: "CONVERSION SECURITY", field: "conversionSecurityName", visible: true },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "percentage",
                displayName: "INTEREST RATE",
                field: "interestRate",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency: totalConversionAmount || 2",
                displayName: "TOTAL CONVERSION AMOUNT",
                field: "totalConversionAmount",
                headerCellClass: "grid-align-number-right-header",
                type: "number",
                visible: true
            },
            {
                displayName: "FRACTIONAL SHARE PAYOUT TYPE",
                field: "fractionalSharePayoutMethod",
                filter: { type: "select" },
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency: estimatedConversionSharesToDate || 2",
                displayName: "ESTIMATED CONVERSION SHARES",
                field: "estimatedConversionSharesToDate",
                headerCellClass: "grid-align-number-right-header",
                type: "number",
                visible: true
            },
            { displayName: "SECURITY NAME", field: "securityName", visible: true }
        ];
    }

    //#endregion
})();
