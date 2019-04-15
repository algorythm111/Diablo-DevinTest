(function() {
    "use strict";

    seedCapitalListController.$inject = ["seedCapSvc", "uiAlertsService", "uiGridConstants", "$scope", "$window", "$confirm", "$timeout", "$state", "$sessionStorage", "$q"];

    angular.module("admin.transactions")
        .controller("adminTransactionsSeedCapitalListController", seedCapitalListController);

    function seedCapitalListController(seedCapSvc, uiAlertsService, uiGridConstants, $scope, $window, $confirm, $timeout, $state, $sessionStorage, $q) {
        var vm = this;

        uiAlertsService.clearAlerts();

        vm.$confirm = $confirm;
        vm.$storage = $sessionStorage;
        vm.$window = $window;
        vm.dataTransformer = dataTransformer;
        vm.isDataLoaded = true;
        vm.service = seedCapSvc;
        vm.callingDataPagerDirFn = null;

        // TODO Adjust 'safeForReadOnly' properties as appropriate
        vm.actionButtonItems = [
            { action: newIssuance, displayName: "New Seed Capital Issuance", safeForReadOnly: false },
            { action: activateSelectedPending, disabled: true, displayName: "Activate Selected Pending", safeForReadOnly: false },
            { action: convertToStock, disabled: false, displayName: "Convert to Stock", safeForReadOnly: false },
            { action: reverseConversions, disabled: true, displayName: "Reverse Conversion", safeForReadOnly: false },
            { action: interestPayout, disabled: true, displayName: "Interest Payout", safeForReadOnly: false },
            { action: processCashRepayment, disabled: true, displayName: "Process Cash Repayment", safeForReadOnly: false },
            { action: deleteSelected, disabled: false, displayName: "Delete Selected", safeForReadOnly: false }
        ];
        vm.columnDefinitions = createColumnDefinitions(uiGridConstants);
        vm.selectedIssuances = [];

        vm.onSeedCapitalTransactionClick = function(rowEntity) {
            $state.go("Transactions.SeedCapital.Details",
                { id: rowEntity.id, seedCapitalSecurityTransaction: rowEntity });
        };

        vm.setCallingDataPagerFn = function(directiveFn) {
            vm.callingDataPagerDirFn = directiveFn;
        };

        //#region private functions

        function activateSelectedPending() {
            $confirm({ text: "Activate all the selected pending seed capital issuance(s)?" }, { size: "sm" }).then(function () {

                uiAlertsService.clearAlerts();
                vm.service.isGridLoading.active = true;
                var pendingselectedIssuances = [];
                var alert = {
                    type: "info",
                    message: "Activating all selected pending seed capital issuances..."
                }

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

                $q.all(activatePromises).then(function(results) {
                        var successfulCount = 0;

                        results.forEach(function(result) {
                            if (result.successful) successfulCount++;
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
                    function(err) {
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

            originalData.forEach(function(item) {
                if (typeof item.estimatedConversionSharesToDate === "undefined") { item.estimatedConversionSharesToDate = null; } else {
                    item.estimatedConversionSharesToDate = Math.floor(item.estimatedConversionSharesToDate);
                }
                item.seedCapitalConversion.forEach(function(conversion) {
                    conversion.createdDate = new Date(conversion.createdDate);
                });
                newData.push(item);
            });
            
            return newData;
        }

        function getSelectedIssuances() {
            return vm.selectedIssuances;
        }

        function deleteSelected() {
            vm.$confirm({ text: "Selected issuance(s) will be deleted. This cannot be reversed." }, { size: "sm" })
                .then(function() {
                    uiAlertsService.clearAlerts();
                    vm.service.isGridLoading.active = true;

                    var alert = {
                        type: 'info',
                        message: 'Deleting ' + vm.selectedIssuances.length + ' Issuance(s)...'
                    }
                    uiAlertsService.addNewAlert(alert);

                    var promises = [];
                    vm.selectedIssuances.forEach(function(issuance) {
                        promises.push(vm.service.deleteIssuance(issuance.id));
                    });

                    $q.all(promises).then(function(results) {
                        var successfulCount = 0;
                        results.forEach(function(result) {
                            if (result.data.successful) successfulCount++;
                        });

                        if (successfulCount === vm.selectedIssuances.length) {
                            alert.type = 'success';
                            alert.message = 'Deleted ' + successfulCount + ' issuance(s).';
                        } else {
                            alert.type = 'danger';
                            alert.message = 'Error deleting issuance(s).';
                        }

                        uiAlertsService.clearAlerts();

                        uiAlertsService.addNewAlert(alert);

                        vm.callingDataPagerDirFn();

                        vm.service.isGridLoading.active = false;
                    }).catch(function(error) {
                        uiAlertsService.clearAlerts(alert);
                        uiAlertsService.createErrorAlert(error);
                        vm.service.isGridLoading.active = false;
                    });
                });
        }

        function interestPayout() {
            vm.$confirm({ text: "Interest payout placholder" }, { size: "sm" })
                .then(function() {
                    // TODO
                }).catch(function(error) {
                    // TODO
                }).finally(function() {
                    // TODO
                });
        }

        function newIssuance() {
            $window.location.href = "/EM/Administration/Transactions/SeedCapital#/Issuance/Participants";
        }

        function processCashRepayment() {
            vm.$confirm({ text: "Process Cash Repayment placeholder" }, { size: "sm" })
                .then(function() {
                    // TODO
                }).catch(function(error) {
                    // TODO
                }).finally(function() {
                    // TODO
                });
        }

        function reverseConversions() {
            vm.$confirm({ text: "Selected converted issuance(s) will be reversed. This cannot be undone." },
                    { size: "sm" })
                .then(function() {
                    reverseSeedCapitalConversions(vm.selectedIssuances);
                });
        }

        /**
         * Reverses the conversions for the specified array of converted issuances.
         * @param {Array} issuances An array of converted issuances to reverse/un-convert.
         */
        function reverseSeedCapitalConversions(issuances) {
            var conversionsToReverse = vm.selectedIssuances.filter(function(issuance) {
                    return typeof issuance.status === "string" && issuance.status === "Converted";
                }),
                reverseConversionPromises = [];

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
                type: "info",
                message: "Reversing " + conversionsToReverse.length + " converted issuance(s)..."
            });
            
            issuances.forEach(function(issuance) {
                reverseConversionPromises.push(vm.service.reverseConvertedIssuance(issuance.id));
            });

            $q.all(reverseConversionPromises)
                .then(function(result) {
                    var alert = { type: "success" },
                        successfullReversionCount = result.length;

                    uiAlertsService.clearAlerts();

                    if (successfullReversionCount === 0) {
                        alert.message = "None of the selected issuances were reversed";
                    } else if (successfullReversionCount !== conversionsToReverse.length) {
                        alert.message = successfullReversionCount + " out of " + conversionsToReverse.length +
                            " converted issuances were reversed";
                    } else {
                        alert.message = "Selected converted issuances successfully reversed";
                    }

                    uiAlertsService.addNewAlert(alert);

                    // TODO revisit what to do following successfull reversion... reload state, refresh list, etc.
                    // temporary manually status change until list page API/query performance improves
                    issuances.forEach(function(issuance) {
                        issuance.status = "Active";
                    });

                    vm.callingDataPagerDirFn();
                })
                .catch(function(error) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(error);
                })
                .finally(function() {
                    vm.service.isGridLoading.active = false;
                });
        }
        
        function shouldDisableActivatePendingAction(issuances) {
            if (angular.isUndefined(issuances) || issuances.length === 0) {
                return true;
            }

            return issuances.filter(function(issuance) {
                    return typeof issuance.status === "string" &&
                        issuance.status !== null &&
                        issuance.status.toLowerCase().trim() === "pending";
                }).length === 0;
        }

        function shouldDisableReverseConversionAction(issuances) {
            if (angular.isUndefined(issuances) || issuances.length === 0) {
                return true;
            }

            return issuances.filter(function(issuance) {
                    return typeof issuance.status === "string" && 
                        issuance.status !== null &&
                        issuance.status.toLowerCase().trim() === "converted";
                }).length === 0;
        }

        //#endregion
      
        if ($state.is("Transactions.SeedCapital")) {
            vm.dataPager = function(pageSize, pageNumber, dateFilter, filters, sort) {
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
            }
        } else {
            // prevents getting all transactions again after loading the details (Transactions.SeedCapital.Details)
            vm.dataPager = function() {
                var def = $q.defer();
                return def.promise;
            }
        }

        $scope.$watch(getSelectedIssuances, function(newValue, oldValue) {
            if (oldValue === newValue) {
                return;
            }

            // enable or disable "Activate Selected Pending" action item
            vm.actionButtonItems[1].disabled = shouldDisableActivatePendingAction(newValue);
            // enable or disable "Reverse Conversion" action item
            vm.actionButtonItems[3].disabled = shouldDisableReverseConversionAction(newValue);
        });

        $scope.$on("filtersChanged", function() {
            vm.isDataLoaded = false;
            vm.dataPager();
            $timeout(function() {
                vm.isDataLoaded = true;
            });
        });        
    }

    //#region utility functions

    // if we implement partial conversion where there will be multiple conversion records for the transaction
    // we will need to figure out how to display on list page (first, sum, etc.)
    // for now we are only displaying info for the first conversion record
    function createColumnDefinitions(uiGridConstants) {
        return [
            { displayName: "NAME", field: "registeredName", visible: true },
            {
                defaultSort: { direction: uiGridConstants.ASC, priority: 0 },
                displayName: "PARTICIPANT ID",
                field: "equityHolder.equityHolderCode",
                visible: true
            },
            { displayName: "SEED CAPITAL ID", field: "debtIdNumber", visible: true },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:debtIssued || 2",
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
                cellFilter: "customCurrency:cashResidual || 2",
                displayName: "CONVERSION RESIDUAL",
                field: "cashResidual",
                filter: { type: "select" },
                headerCellClass: "grid-align-number-right-header",
                visible: false
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:interestPaid || 2",
                displayName: "INTEREST PAID IN CASH",
                field: "interestPaid",
                headerCellClass: "grid-align-number-right-header",
                visible: false
            },
            { displayName: "ISSUE STATUS", field: "status", filter: { type: "select" }, visible: true },
            { displayName: "SECURITY HOLDER CATEGORY", field: "securityHolderCategory", filter: { type: "select" }, visible: false },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:debtConverted || 2",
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
                headerCellClass: "grid-align-number-right-header",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "customCurrency:totalConversionAmount || 2",
                displayName: "TOTAL CONVERSION AMOUNT",
                field: "totalConversionAmount",
                headerCellClass: "grid-align-number-right-header",
                type: "number",
                visible: true
            },
            {
                displayName: "FRACTIONAL SHARE PAYOUT TYPE",
                field: "fractionalSharePayoutMethod",  // TODO get payout type from security in settings
                filter: { type: "select" },
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "number",
                displayName: "ESTIMATED CONVERSION SHARES",
                field: "estimatedConversionSharesToDate",
                headerCellClass: "grid-align-number-right-header",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                displayName: "WARRANT COVERAGE",
                field: "warrantCoverage",
                headerCellClass: "grid-align-number-right-header",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "percentage",
                displayName: "WARRANT COVERAGE %",
                field: "warrantCoveragePercentage",
                headerCellClass: "grid-align-number-right-header",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "number",
                displayName: "TOTAL SHARES CONVERTED",
                field: "seedCapitalConversion[0].totalSharesConverted",
                headerCellClass: "grid-align-number-right-header",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "number",
                displayName: "TOTAL CONVERSION AMOUNT",
                field: "seedCapitalConversion[0].totalConversionAmount",
                headerCellClass: "grid-align-number-right-header",
                type: "number",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "EVENT DATE",
                field: "seedCapitalConversion[0].createdDate",
                type: "date",
                visible: true
            },
            {
                cellClass: "grid-align-number-right",
                cellFilter: "number",
                displayName: "PRICE PER SHARE",
                field: "seedCapitalConversion[0].discountPurchasePrice",
                headerCellClass: "grid-align-number-right-header",
                type: "number",
                visible: true
            },
            { displayName: "SECURITY NAME", field: "securityName", visible: true } 
        ];
    }

    //#endregion
})();
