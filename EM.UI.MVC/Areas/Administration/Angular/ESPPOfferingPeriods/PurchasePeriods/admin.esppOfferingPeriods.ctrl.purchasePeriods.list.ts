(function () {
    angular.module("admin.esppOfferingPeriods").controller("adminEOPPurchasePeriodsListController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "$q", "$uibModal", "uiAlertsService", "$state", "$scope", "$confirm"];

    function ctrlFn(adminEsppOfferingPeriodsService, $q, $uibModal, uiAlertsService, $state, $scope, $confirm) {
        uiAlertsService.clearAlerts();
        var vm = this;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.dataSourcePromise = vm.offeringPeriodsSvc.getPurchasePeriods(vm.offeringPeriodsSvc.selectedOfferingPeriodId);
        if (vm.offeringPeriodsSvc.getIsMulticurrencyEnabled()) {
            vm.dataSourcePromise.then(function (data) {
                data.data.forEach(item => {
                    item.planSecurityCurrency = vm.offeringPeriodsSvc.planSecurityCurrency;
                });
            });
        }
        vm.spinner = { active: false };

        vm.columnDefs = [
            { field: "purchasePeriodNum", displayName: "PURCHASE PERIOD NUMBER", visible: true },
            {
                field: "beginDate", displayName: "BEGIN DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date",
                cellClass: "grid-align-center"
            },
            {
                field: "endDate", displayName: "END DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date",
                cellClass: "grid-align-center"
            },
            {
                field: "purchaseDate", displayName: "PURCHASE DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date",
                cellClass: "grid-align-center"
            },
            { field: 'purchasePrice', displayName: 'PURCHASE PRICE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix: row.entity.planSecurityCurrency' },
            { field: 'sharesPurchased', displayName: 'PURCHASED SHARES', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency' },
            { field: 'purchaseTotal', displayName: 'PURCHASE TOTAL', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix: row.entity.planSecurityCurrency' },
            { field: 'fairMarketValueAtGrant', displayName: 'GRANT DATE FMV', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix: row.entity.planSecurityCurrency' },
            { field: "resetDate", displayName: "RESET DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date", cellClass: "grid-align-center" },
            { field: "resetToOPNumber", displayName: "RESET TO OP NUMBER", visible: true, type: "number" },
            { field: "planSecurityCurrency", displayName: 'PURCHASE CURRENCY', visible: false, type: "string" }
        ];
        if (!vm.offeringPeriodsSvc.getIsMulticurrencyEnabled()) {
            const columnDefs = vm.columnDefs as uiGrid.IColumnDef[];
            const planSecurityCurrencyDef = columnDefs.findIndex(x => x.field === 'planSecurityCurrency');
            if (planSecurityCurrencyDef >= 0) columnDefs.splice(planSecurityCurrencyDef, 1);
        }

        vm.rowOnClick = function (rowEntity) {
            vm.offeringPeriodsSvc.selectedPurchasePeriodId = rowEntity.id;
            if (angular.isUndefined (rowEntity.resetDate ))
            $state.go("PurchasePeriodsProfile", { id: rowEntity.id });
        }
        
        function getDataSourcePromise() {
            return function (pageSize, pageNum, asOfDate, filters, sort) {
                var deferredValue = $q.defer();
                if (angular.isUndefined(filters) || filters === null) {
                    filters = {}
                }

                var promise = vm.offeringPeriodsSvc.getPurchasePeriods(vm.offeringPeriodsSvc.selectedOfferingPeriodId, pageSize, pageNum, filters, sort);
                promise.then(function (result) {
                    // modify data for the list
                    var enrollments = result.data;
                    var sign = "";
                    enrollments.forEach(function (enrollment) {
                        if (enrollment.payrollElections && enrollment.payrollElections.length > 0) {
                            var lastElection = enrollment.payrollElections[enrollment.payrollElections.length - 1];
                            enrollment.lastElectionDate = lastElection.electionDate;
                            if (lastElection.electionContributionMethod === "Dollar") {
                                enrollment.lastPayrollElection = "$" + lastElection.electionAmount;
                            } else if (lastElection.electionContributionMethod === "Percentage") {
                                enrollment.lastPayrollElection = lastElection.electionAmount + "%";
                            } else {
                                enrollment.lastPayrollElection = "";
                            }
                        }

                        // it was sorted in the backend, so take the fist one
                        if (enrollment.payrollElections && enrollment.payrollElections.length > 0) {
                            var firstElection = enrollment.payrollElections[0];
                            enrollment.enrollmentElectionDate = firstElection.electionDate;
                            if (firstElection.electionContributionMethod === "Dollar") {
                                enrollment.enrollmentPayrollElection = "$" + firstElection.electionAmount;
                            } else if (firstElection.electionContributionMethod === "Percentage") {
                                enrollment.enrollmentPayrollElection = firstElection.electionAmount + "%";
                            } else {
                                enrollment.enrollmentPayrollElection = "";
                            }
                        }
                    });

                    deferredValue.resolve(result);
                });
                return deferredValue.promise;
            }
        }


    }
})();