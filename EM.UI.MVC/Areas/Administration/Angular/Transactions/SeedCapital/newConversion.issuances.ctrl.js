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
            {
                displayName: "NAME",
                field: "registeredName",
                name: "equityHolderName",
                visible: true
            },
            {
                displayName: "PARTICIPANT ID",
                field: "equityHolder.equityHolderCode",
                name: "equityHolderCode",
                visible: true
            },
            { displayName: "SEED CAPITAL ID", field: "debtIdNumber", visible: true },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:debtIssued || 2",
                displayName: "PRINCIPAL ISSUED",
                field: "debtIssued",
                headerCellClass: "grid-align-number-right-header",
                name: "principalIssued",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "ISSUE DATE",
                field: "issueDate",
                name: "issueDate",
                sort: { direction: uiGridConstants.DESC, priority: 0 },
                type: "date",
                visible: true
            },
            {
                displayName: "ISSUE STATUS",
                field: "status",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "issueStatus",
                visible: true
            },
            {
                displayName: "SECURITY HOLDER CATEGORY",
                field: "securityHolderCategory",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "securityHolderCategory",
                visible: false
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:interestAccruedToDate || 2",
                displayName: "INTEREST ACCRUED",
                field: "interestAccruedToDate",
                headerCellClass: "grid-align-number-right-header",
                name: "interestAccruedToDate",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "INTEREST START DATE",
                field: "interestStartDate",
                name: "interestStartDate",
                type: "date",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:interestPaid || 2",
                displayName: "INTEREST PAID IN CASH",
                field: "interestPaid",
                headerCellClass: "grid-align-number-right-header",
                name: "interestPaid",
                type: "number",
                visible: false
            },
            {
                displayName: "SECURITY NAME",
                field: "securityName",
                name: "securityName",
                visible: true
            },
            {
                displayName: "CONVERSION SECURITY",
                field: "conversionSecurityName",
                name: "conversionSecurityName",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "percentage",
                displayName: "INTEREST RATE",
                field: "interestRate",
                headerCellClass: "grid-align-number-right-header",
                name: "interestRate",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:conversion.totalConversionAmount || 2",
                displayName: "TOTAL CONVERSION AMOUNT",
                field: "conversion.totalConversionAmount",
                headerCellClass: "grid-align-number-right-header",
                name: "totalConversionAmount",
                type: "number",
                visible: false
            },
            {
                displayName: "FRACTIONAL SHARE PAYOUT TYPE",
                field: "fractionalSharePayoutMethod",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "fractionalSharePayoutMethod",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "floorNumber:estimatedConversionSharesToDate",
                displayName: "ESTIMATED CONVERSION SHARES",
                field: "estimatedConversionSharesToDate",
                headerCellClass: "grid-align-number-right-header",
                name: "estimatedConversionSharesToDate",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "friendlyBoolFilter",
                displayName: "WARRANT COVERAGE",
                field: "warrantCoverage",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "warrantCoverage",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "percentage",
                displayName: "WARRANT COVERAGE %",
                field: "warrantCoveragePercentage",
                headerCellClass: "grid-align-number-right-header",
                name: "warrantCoveragePercentage",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "friendlyBoolFilter",
                displayName: "EVENT INTEREST OVERRIDE",
                field: "conversion.eventInterestOverride",
                filterCellFiltered: true,
                filter: { type: "select" },
                name: "eventInterestOverride",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "number",
                displayName: "TOTAL SHARES CONVERTED",
                field: "conversion.totalSharesConverted",
                headerCellClass: "grid-align-number-right-header",
                name: "totalSharesConverted",
                type: "number",
                visible: false
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:conversion.conversionInterest || 2",
                displayName: "INTEREST CONVERTED",
                field: "conversion.conversionInterest",
                headerCellClass: "grid-align-number-right-header",
                name: "conversionInterest",
                type: "number",
                visible: false
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:conversion.conversionResidual || 2",
                displayName: "CONVERSION RESIDUAL",
                field: "conversion.conversionResidual",
                headerCellClass: "grid-align-number-right-header",
                name: "conversionResidual",
                type: "number",
                visible: false
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "EVENT DATE",
                field: "conversion.createdDate",
                name: "eventDate",
                type: "date",
                visible: false
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:conversion.discountPurchasePrice || 2",
                displayName: "PRICE PER SHARE",
                field: "conversion.discountPurchasePrice",
                headerCellClass: "grid-align-number-right-header",
                name: "discountPurchasePrice",
                type: "number",
                visible: false
            }
        ];
    }

    //#endregion
})();
