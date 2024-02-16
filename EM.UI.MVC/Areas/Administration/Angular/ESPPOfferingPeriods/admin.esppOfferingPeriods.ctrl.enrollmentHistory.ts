(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEOPEnrollmentHistoryController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "$q", "$uibModal", "uiAlertsService", "$state", "$scope", "$confirm", "commonSvc"];

    function ctrlFn(adminEsppOfferingPeriodsService, $q, $uibModal, uiAlertsService, $state, $scope, $confirm, commonSvc) {

        var vm = this;
        vm.pageName = "Elections History";
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.dataPager = getDataPager();
        vm.offeringPeriodsSvc.selectedEnrollmentId = $state.params.id;
        vm.spinner = { active: false };
        vm.selectedRows = [];
        
        const isMultiCurrencyEnabled: boolean = vm.offeringPeriodsSvc.getIsMulticurrencyEnabled();

        // custom filtering logic for currency
        vm.currencyFilter = function (searchTerm, cellValue) {
            return commonSvc.searchCurrency(searchTerm, cellValue);
        };

        vm.columnDefs = [
            { field: "electionDate", displayName: "ENROLLMENT DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date" },
            { field: "electionType", displayName: "ELECTION TYPE", visible: true },
            { field: "electionSource", displayName: "ELECTION SOURCE", visible: true},
            { field: "electionAmount", displayName: "PAYROLL DEDUCTION", visible: true, cellFilter: 'customCurrency | suffix:(row.entity.enrollmentCurrency || entity.enrollmentCurrency)', filterCellFiltered: true, Filter: { condition: vm.currencyFilter } },
            { field: "refundAmount", displayName: "REFUND AMOUNT", visible: true, cellClass: "grid-align-center", cellFilter: 'customCurrency | suffix:(row.entity.enrollmentCurrency || entity.enrollmentCurrency)', filterCellFiltered: true, Filter: { condition: vm.currencyFilter } },
            { field: "enrollmentNumber", displayName: "ENROLLMENT PERIOD NUMBER", visible: true, cellClass: "grid-align-center" },
            { field: "purchasePeriodNumber", displayName: "PURCHASE PERIOD NUMBER", visible: true, cellClass: "grid-align-center" },
            { field: "enrollmentType", displayName: "ENROLLMENT TYPE", visible: true, cellClass: "grid-align-center" },
            { field: "historyDeleted", displayName: "DELETED", visible: false, cellClass: "grid-align-center" },
            { field: "lastModDateTime", displayName: "MODIFIED DATE", visible: false }
        ];

        function getDataPager() {
            return function (pageSize, pageNum, asOfDate, filters, sort) {
                var deferredValue = $q.defer();
                if (angular.isUndefined(filters) || filters === null) {
                    filters = {}
                }

                var promise = vm.offeringPeriodsSvc.getEnrollmentHistory(vm.offeringPeriodsSvc.selectedOfferingPeriodId, pageSize, pageNum, filters, sort, vm.offeringPeriodsSvc.selectedEnrollmentId);
                promise.then(function (result) {
                    result.data.forEach(function (election) {
                        if (election.historyDeleted === "Y") {
                            election.historyDeleted = "Yes";
                        }
                        else {
                            election.historyDeleted = "No";
                        }
                        if (!angular.isUndefined(election.electionAmount)) {
                            if (election.electionContributionMethod === "Dollar" && !isMultiCurrencyEnabled) {
                                election.electionAmount = "$" + election.electionAmount;
                            } else if (election.electionContributionMethod === "Percentage") {
                                election.electionAmount = election.electionAmount + "%";
                            }

                            if (election.rolloverContributionMethod === "Dollar" && !isMultiCurrencyEnabled) {
                                election.rolloverAmount = "$" + election.rolloverAmount;
                            } else if (election.rolloverContributionMethod === "Percentage") {
                                election.rolloverAmount = election.rolloverAmount + "%";
                            }
                        }
                        election.electionType = "";
                        election.electionTypes.forEach(function(electionType) {
                            election.electionType += electionType + ", ";
                        });
                        if (election.enrollmentType == "Rollover Changes")
                        {
                            election.electionType = election.enrollmentType;
                        }
                        else {
                            election.electionType = election.electionType.slice(0, -2);
                            if (election.electionType != "Payroll Change")
                                election.electionType = election.electionType.replace(("Payroll Change, " as any) / ("" as any));
                            if (election.enrollmentType == "Initial") {
                                election.electionType = election.enrollmentType;
                            }
                        }

                        if (election.refundAmount != null) {
                            if (!isMultiCurrencyEnabled)
                                election.refundAmount = "$" + election.refundAmount;
                            election.electionAmount = null;
                        }
                    });
                    deferredValue.resolve(result);
                });
                return deferredValue.promise;
            }

        }


    }
})();