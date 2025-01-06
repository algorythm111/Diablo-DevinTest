(function () {
    "use strict";

    function SeedCapitalListController(seedCapSvc, uiAlertsService, uiGridConstants, $scope, $window, $confirm, $timeout, $state, $sessionStorage, $q, $localStorage: LocalStorageService) {
        var vm = this;
        const userLocalProfile: UserProfileLocalStorage = $localStorage.userProfileLocal;
        uiAlertsService.clearAlerts();

        vm.$confirm = $confirm;
        vm.$storage = $sessionStorage;
        vm.$window = $window;
        vm.dataTransformer = dataTransformer;
        vm.isDataLoaded = true;
        vm.service = seedCapSvc;
        vm.callingDataPagerDirFn = null;

        vm.actionButtonItems = [
            { action: newIssuance, displayName: "New Seed Capital Issuance", safeForReadOnly: false },
            { action: activateSelectedPending, disabled: true, displayName: "Activate Selected Pending", safeForReadOnly: false },
            { action: convertToStock, disabled: false, displayName: "Convert to Stock", safeForReadOnly: false },
            { action: reverseConversions, disabled: true, displayName: "Reverse Conversion", safeForReadOnly: false },
            { action: issuancePayments, disabled: false, displayName: "Payments", safeForReadOnly: false },
            { action: deleteSelected, disabled: false, displayName: "Delete Selected", safeForReadOnly: false }
        ];

        initTransactionsSeedCapitalOptions();

        vm.columnDefinitions = createColumnDefinitions(uiGridConstants);
        
        vm.selectedIssuances = [];

        vm.onSeedCapitalTransactionClick = function (rowEntity) {
            $window.location.href = "/EM/Administration/Transactions/SeedCapital#/Details/" + rowEntity.id + "/Profile";
        };

        vm.setCallingDataPagerFn = function (directiveFn) {
            vm.callingDataPagerDirFn = directiveFn;
        };

        //#region private functions

        function activateSelectedPending() {
            $confirm({ text: "Activate all the selected pending seed capital issuance(s)?" }, { size: "sm" }).then(function () {
                uiAlertsService.clearAlerts();
                vm.service.isGridLoading.active = true;
                var pendingselectedIssuances = [];
                var alert = {
                    message: "Activating all selected pending seed capital issuances...",
                    type: "info"
                };

                vm.selectedIssuances.forEach(function (issuance) {
                    if (issuance.status === "Pending") {
                        pendingselectedIssuances.push(issuance);
                    }
                });

                if (pendingselectedIssuances.length === 0) {
                    uiAlertsService.clearAlerts();
                    alert.type = "success";
                    alert.message = "0 seed capital activated.";
                    uiAlertsService.addNewAlert(alert);
                    vm.service.isGridLoading.active = false;
                    return;
                }

                var activatePromises = [];
                pendingselectedIssuances.forEach(function (issuance) {
                    activatePromises.push(vm.service.activateSeedCapital(issuance.id));
                });

                $q.all(activatePromises)
                    .then(function (results) {
                        var successfulCount = 0;

                        results.forEach(function (result) {
                            if (result.successful) { successfulCount++; }
                        });

                        if (successfulCount === pendingselectedIssuances.length) {
                            alert.type = "success";
                            alert.message = "Activated " + successfulCount + " seed capital issuance(s).";
                        } else {
                            alert.type = "warning";
                            alert.message = "Unable to activate all the selected seed capital issuance(s).";
                        }

                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert(alert);
                        vm.service.isGridLoading.active = false;

                        vm.callingDataPagerDirFn();
                    },
                        function (err) {
                            uiAlertsService.clearAlerts(alert);
                            uiAlertsService.createErrorAlert(err);
                            vm.service.isGridLoading.active = false;
                        });
            });
        }

        function convertToStock() {
            $window.location.href = "/EM/Administration/Transactions/SeedCapital#/Convert/Issuance";
        }

        function dataTransformer(originalData) {
            var newData = [];

            originalData.forEach(function (item) {
                item.estimatedConversionSharesToDate = angular.isDefined(item.estimatedConversionSharesToDate)
                    ? Math.floor(item.estimatedConversionSharesToDate)
                    : null;
                if (angular.isDefined(item.conversion) && item.conversion !== null) {
                    item.conversion.createdDate = new Date(item.conversion.createdDate);
                }

                newData.push(item);
            });

            return newData;
        }

        function getSelectedIssuances() {
            return vm.selectedIssuances;
        }

        function issuancePayments() {
            $window.location.href = "/EM/Administration/Transactions/SeedCapital#/Payments";
        }

        function deleteSelected() {
            vm.$confirm({ text: "Selected issuance(s) will be deleted. This cannot be reversed." }, { size: "sm" })
                .then(function () {
                    uiAlertsService.clearAlerts();
                    vm.service.isGridLoading.active = true;

                    var alert = {
                        message: "Deleting " + vm.selectedIssuances.length + " Issuance(s)...",
                        type: "info"
                    };
                    uiAlertsService.addNewAlert(alert);

                    var promises = [];
                    vm.selectedIssuances.forEach(function (issuance) {
                        promises.push(vm.service.deleteIssuance(issuance.id));
                    });

                    $q.all(promises).then(function (results) {
                        var successfulCount = 0;
                        results.forEach(function (result) {
                            if (result.data.successful) { successfulCount++; }
                        });

                        if (successfulCount === vm.selectedIssuances.length) {
                            alert.type = "success";
                            alert.message = "Deleted " + successfulCount + " issuance(s).";
                        } else {
                            alert.type = "danger";
                            alert.message = "Error deleting issuance(s).";
                        }

                        uiAlertsService.clearAlerts();

                        uiAlertsService.addNewAlert(alert);

                        vm.callingDataPagerDirFn();

                        vm.service.isGridLoading.active = false;
                    }).catch(function (error) {
                        uiAlertsService.clearAlerts(alert);
                        uiAlertsService.createErrorAlert(error);
                        vm.service.isGridLoading.active = false;
                    });
                });
        }

        function newIssuance() {
            $window.location.href = "/EM/Administration/Transactions/SeedCapital#/Issuance/Participants";
        }

        function reverseConversions() {
            vm.$confirm({ text: "Selected converted issuance(s) will be reversed. This cannot be undone." }, { size: "sm" })
                .then(function () {
                    reverseSeedCapitalConversions(vm.selectedIssuances);
                });
        }

        /**
         * Reverses the conversions for the specified array of converted issuances.
         * @param {Array} issuances An array of converted issuances to reverse/un-convert.
         */
        function reverseSeedCapitalConversions(issuances) {
            var conversionsToReverse = vm.selectedIssuances.filter(function (issuance) {
                return typeof issuance.status === "string" && issuance.status === "Converted";
            });

            uiAlertsService.clearAlerts();

            if (conversionsToReverse.length === 0) {
                uiAlertsService.addNewAlert({
                    message: "No converted issuances were reversed",
                    type: "success"
                });

                return;
            }

            vm.service.isGridLoading.active = true;

            uiAlertsService.addNewAlert({
                message: "Reversing " + conversionsToReverse.length + " converted issuance(s)...",
                type: "info"
            });

            var issuanceIds = issuances.map(function (issuance) {
                return issuance.id;
            });

            vm.service.reverseConvertedIssuances(issuanceIds)
                .then(function (result) {
                    var alert = { type: "success", message: "" },
                        // for each successfull conversion record that was reversed 3 records
                        // will have been changed in the database; hence the math here:
                        successfullReversionCount = result.recordsChanged / 3;

                    uiAlertsService.clearAlerts();

                    if (successfullReversionCount === 0) {
                        alert.message = "None of the selected issuances were reversed";
                    } else if (successfullReversionCount !== conversionsToReverse.length) {
                        alert.message = successfullReversionCount + " out of " +
                            conversionsToReverse.length + " converted issuances were reversed";
                    } else {
                        alert.message = "Selected converted issuances successfully reversed";
                    }

                    uiAlertsService.addNewAlert(alert);
                    vm.callingDataPagerDirFn();
                })
                .catch(function (error) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(error);
                })
                .finally(function () {
                    vm.service.isGridLoading.active = false;
                });
        }

        function shouldDisableActivatePendingAction(issuances) {
            if (angular.isUndefined(issuances) || issuances.length === 0) {
                return true;
            }

            return issuances.filter(function (issuance) {
                return typeof issuance.status === "string" &&
                    issuance.status !== null &&
                    issuance.status.toLowerCase().trim() === "pending";
            }).length === 0;
        }

        function shouldDisableReverseConversionAction(issuances) {
            if (angular.isUndefined(issuances) || issuances.length === 0) {
                return true;
            }

            return issuances.filter(function (issuance) {
                return typeof issuance.status === "string" &&
                    issuance.status !== null &&
                    issuance.status.toLowerCase().trim() === "converted";
            }).length === 0;
        }

        //#endregion

        if ($state.is("Transactions.SeedCapital")) {
            vm.dataPager = function (pageSize, pageNumber, dateFilter, filters, sort) {
                if (angular.isUndefined(dateFilter)) {
                    dateFilter = new Date();
                }

                if (angular.isUndefined(filters)) {
                    filters = {};
                }

                var equityHolderIds = vm.$storage["participant_ids"];
                if (typeof equityHolderIds !== "undefined" && equityHolderIds !== null && equityHolderIds.length > 0) {
                    filters.id = equityHolderIds;
                }
                // get all only from the Transactions.SeedCapital state
                return vm.service.getSeedCapitalTransactionsAndOptions(pageSize, pageNumber, dateFilter, filters, sort);
            };
        } else {
            // prevents getting all transactions again after loading the details (Transactions.SeedCapital.Details)
            vm.dataPager = function () {
                var def = $q.defer();
                return def.promise;
            };
        }

        $scope.$watch(getSelectedIssuances, function (newValue, oldValue) {
            if (oldValue === newValue) {
                return;
            }

            // enable or disable "Activate Selected Pending" action item
            vm.actionButtonItems[1].disabled = shouldDisableActivatePendingAction(newValue);
            // enable or disable "Reverse Conversion" action item
            vm.actionButtonItems[3].disabled = shouldDisableReverseConversionAction(newValue);
        });

        $scope.$on("filtersChanged", function () {
            vm.isDataLoaded = false;
            vm.dataPager();
            $timeout(function () {
                vm.isDataLoaded = true;
            });
        });

        function initTransactionsSeedCapitalOptions() {

            var defer = $q.defer();
            var filters = {
                dataForAllPages: []
            };
            var seedCapitalOptionsPromise = vm.service.getSeedCapitalTransactionsAndOptions(0, 1, new Date(), filters, undefined);

            seedCapitalOptionsPromise
                .then(function (results) {
                    const filterOptionsObj = [];
                    filterOptionsObj.push({ id: 'status', value: results.data.map(item => item.status).filter((value, index, self) => self.indexOf(value) === index) });
                    filterOptionsObj.push({ id: 'fractionalSharePayoutMethod', value: results.data.map(item => item.fractionalSharePayoutMethod).filter((value, index, self) => self.indexOf(value) === index) });
                    filterOptionsObj.push({ id: 'warrantCoverage', value: results.data.map(item => item.warrantCoverage ? 'Yes' : 'No').filter((value, index, self) => self.indexOf(value) === index) });
                    filterOptionsObj.push({ id: 'conversion.conversionInterestOverridden', value: results.data.map(item => item.conversion?.conversionInterestOverridden ? 'Yes' : 'No').filter((value, index, self) => self.indexOf(value) === index) });
                    filterOptionsObj.push({ id: 'securityHolderCategory', value: results.data.map(item => item.securityHolderCategory).filter((value, index, self) => self.indexOf(value) === index) });
                    defer.resolve(filterOptionsObj);
                });
            vm.serverFilters = defer.promise;
        }
    }

    //#region utility functions

    // if we implement partial conversion where there will be multiple conversion records for the transaction
    // we will need to figure out how to display on list page (first, sum, etc.)
    // for now we are only displaying info for the first conversion record
    function createColumnDefinitions(uiGridConstants) {
        return [
            {
                displayName: "NAME",
                field: "registeredName",
                name: "equityHolderName",
                visible: true,
                maskColumns: "f_FIRST NAME|f_OWNER NAME|f_MIDDLE NAME|f_LAST NAME"
            },
            {
                displayName: "PARTICIPANT ID",
                field: "equityHolder.equityHolderCode",
                name: "equityHolderCode",
                visible: true,
                maskColumns: "f_PARTICIPANT ID"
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
                visible: true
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
                cellFilter: "number",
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
                field: "conversion.conversionInterestOverridden",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "eventInterestOverride",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "number",
                displayName: "TOTAL SHARES CONVERTED",
                field: "conversion.conversionShares",
                headerCellClass: "grid-align-number-right-header",
                name: "conversionShares",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "floorNumber",
                displayName: "CALCULATED CONVERSION SHARES",
                field: "conversion.calculatedConversionShares",
                headerCellClass: "grid-align-number-right-header",
                name: "calculatedConversionShares",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:conversion.conversionInterest || 2",
                displayName: "INTEREST CONVERTED",
                field: "conversion.conversionInterest",
                headerCellClass: "grid-align-number-right-header",
                name: "conversionInterest",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:conversion.conversionResidual || 2",
                displayName: "CONVERSION RESIDUAL",
                field: "conversion.conversionResidual",
                headerCellClass: "grid-align-number-right-header",
                name: "conversionResidual",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "EVENT DATE",
                field: "conversion.createdDate",
                name: "eventDate",
                type: "date",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:conversion.discountPurchasePrice || 2",
                displayName: "PRICE PER SHARE",
                field: "conversion.discountPurchasePrice",
                headerCellClass: "grid-align-number-right-header",
                name: "discountPurchasePrice",
                type: "number",
                visible: true
            }
        ];
    }

    //#endregion

    SeedCapitalListController.$inject = [
        "seedCapSvc", "uiAlertsService", "uiGridConstants", "$scope", "$window",
        "$confirm", "$timeout", "$state", "$sessionStorage", "$q", "$localStorage"
    ];

    angular.module("admin.transactions").controller("adminTransactionsSeedCapitalListController", SeedCapitalListController);

})();
