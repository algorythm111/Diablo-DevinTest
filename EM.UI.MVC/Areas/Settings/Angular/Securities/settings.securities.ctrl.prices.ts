(function () {
    'use strict';

    angular.module('settings.securities').controller('settingsSecuritiesPricesController', controllerFn);

    controllerFn.$inject = ["securitySvc", "uiAlertsService", "$scope", "$q", "$timeout", "validationService", "$confirm", "$localStorage", "uiGridConstants", "roleEnum"];

    function controllerFn(securitySvc, uiAlertsService: uic.UiAlertsService, $scope, $q, $timeout, validationService, $confirm, $localStorage, uiGridConstants, roleEnum) {
        var vm = this;
        securitySvc.isInitialized.initialized = false;
        vm.securitySvc = securitySvc;

        vm.securitySvc.validationContext.activeForm = "Prices";

        vm.validationService = validationService;
        vm.selectedRows = [];
        vm.marketPrice = {};
        if (vm.securitySvc.securityDetail.securityId > 0) {
            vm.reloadData();
        }

        if ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin || $localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN) {
            vm.safeForReadOnly = false;
        } else {
            vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        }

        vm.gridOptions = {
            columnDefs: [
                {
                    field: "priceDate",
                    displayName: "Date",
                    enableColumnMenu: false,
                    filterCellFiltered: true,
                    type: "date",
                    cellFilter: "companyDate",
                    cellClass: "grid-align-center",
                    enableCellEdit: vm.safeForReadOnly,
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"effectiveDate\" input-name=\"effectiveDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit></form></div>",
                    filterHeaderTemplate:
                        '<div class="ui-grid-filter-container"><input placeholder="From" class="ui-grid-filter-input ui-grid-input-45" type="text" ng-model="col.filters[0].term"/> <input placeholder="To" class="ui-grid-filter-input ui-grid-input-50"  type="text" ng-model="col.filters[1].term"/></div>',
                    filters: [{ condition: checkStart }, { condition: checkEnd }],
                    sort: { direction: uiGridConstants.DESC },
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "highPrice",
                    displayName: "High Price",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.safeForReadOnly,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "lowPrice",
                    displayName: "Low Price",
                    enableColumnMenu: false,
                    cellFilter: "currency : '' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.safeForReadOnly,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "averagePrice",
                    displayName: "Average Price",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: vm.safeForReadOnly ? "grid-align-number-right-read-only" : "grid-align-number-right",
                    enableCellEdit: false,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "closePrice",
                    displayName: "Close Price",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.safeForReadOnly,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "specialPrice",
                    displayName: "Special Price",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.safeForReadOnly,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "defaultPrice",
                    displayName: "Default Price",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: vm.safeForReadOnly ? "grid-align-number-right-read-only" : "grid-align-number-right",
                    enableCellEdit: false,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
            ]
        };
        vm.gridOptions.selectionRowHeaderWidth = 80;
        vm.gridOptions.rowHeight = 40;
        if ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin || $localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN) {
            vm.gridOptions.enableRowHeaderSelection = false;
        }
        else {
            vm.gridOptions.enableRowSelection = true;
        }

        vm.gridOptions.enableSelectAll = true;
        vm.gridOptions.enableFiltering = true;

        // server side filtering models
        vm.pageSize = 500; //constant
        vm.filterObj = {};
        vm.sortObj = {
            sortColumn: "grantDate",
            sortDescending: true
        };
        vm.nextPage = 1;

        // infinite scroll
        vm.gridOptions.infiniteScrollRowsFromEnd = 50;
        vm.gridOptions.infiniteScrollDown = true;
        vm.gridOptions.infiniteScrollUp = false;
        vm.pagesLoaded = 0;
        vm.totalResults = 0;
        vm.allDataLoaded = false;

        vm.gridOptions.onRegisterApi = function (gridApi) {
            $scope.gridApi = gridApi;
            gridApi.edit.on.afterCellEdit($scope,
                function (rowEntity, colDef, newValue, oldValue) {
                    //FIXME: temporarily using timeout get the correct validation status
                    //open issue: https://github.com/angular-ui/ui-grid/issues/5577#issuecomment-237414060
                    $timeout(function () {
                        if (!$scope.gridApi.validate.isInvalid(rowEntity, colDef)) {
                            vm.saveChangesFn(rowEntity, oldValue, colDef);
                        };
                    }, 0);
                });
            gridApi.infiniteScroll.on.needLoadMoreData($scope, function () { vm.nextPage = vm.pagesLoaded + 1; $scope.loadServerData(null, null, vm.nextPage == 1 ? true : false); }
            );

            gridApi.selection.on.rowSelectionChanged($scope,
                function () {
                    vm.selectedRows = gridApi.selection.getSelectedRows();
                });
            gridApi.selection.on.rowSelectionChangedBatch($scope,
                function () {
                    var gridApi = $scope.gridApi;
                    var selectedCount = gridApi.selection.getSelectedCount();

                    vm.gridOptions.allRowsSelected = selectedCount === gridApi.core.getVisibleRows(gridApi.grid).length;
                    if (vm.gridOptions.allRowsSelected && vm.gridOptions.data.length < vm.totalResults) {
                        vm.loadAllGridData().then(function () {
                            $timeout(function () {
                                gridApi.selection.selectAllVisibleRows();
                            }, 100);
                        });
                    }

                    vm.selectedRows = gridApi.selection.getSelectedRows();
                });

            gridApi.core.on.sortChanged($scope, function (grid, sort) {
                vm.sortChanged(grid, sort);
                $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.COLUMN);
            });

            gridApi.core.on.filterChanged($scope,
                function () {
                    var grid = this.grid;
                    var gridCols = grid.columns;
                    vm.pagesLoaded = 0;
                    vm.nextPage = 1;
                    $scope.gridApi.selection.clearSelectedRows();

                    $scope.gridApi.infiniteScroll.resetScroll(false, false);

                    if (angular.isDefined($scope.filterTimeout)) {
                        $timeout.cancel($scope.filterTimeout);
                    }
                    $scope.filterTimeout = $timeout(function () {
                        // grab data from the server with filters
                        $scope.loadServerData(gridCols, null, true);
                    },
                        500);
                });
        }

        vm.sortChanged = function (grid, sortColumns) {
            $scope.loadServerData(grid.gridCols, sortColumns, true);
            vm.columnDefs.forEach(function (col) {
                col.headerCellClass = applySortStyles;
            });
        }

        // force loading all pages. needed for filtering and exports
        vm.allDataLoaded = false;
        var batchLoad = false;
        vm.loadAllGridData = function () {
            var deferredPromise = $q.defer();

            if (vm.allDataLoaded === true) {
                return deferredPromise.resolve();
            }

            if (vm.allDataLoaded === false) {
                securitySvc.isInitialized.initialized = false;

                var outstandingRecords = vm.totalResults - vm.gridOptions.data.length;
                // if there is a lot of data to get, increase our data retrieval chunk size
                if (outstandingRecords > 500) {
                    vm.pageSize = 1000; // kick up the page size for batch load
                    vm.pagesLoaded = 0;
                    batchLoad = true;
                }

                var neededPageCount;
                if (batchLoad) {
                    neededPageCount = Math.ceil(vm.totalResults / vm.pageSize);
                } else {
                    neededPageCount = Math.ceil(outstandingRecords / vm.pageSize);
                }
                var promises = [];

                while (neededPageCount > 0) {
                    vm.nextPage = vm.pagesLoaded + 1;
                    var promise = vm.securitySvc.getSecurityMarketPrices(vm.securitySvc.securityId, vm.nextPage, vm.pageSize, vm.filterObj, vm.sortObj);

                    vm.pagesLoaded = vm.pagesLoaded + 1;
                    neededPageCount--;
                    promises.push(promise);
                }
                $q.all(promises).then(function (values) {
                    var newData = [];
                    values.forEach(function (completePromise) {
                        newData = newData.concat(completePromise.data);
                    });

                    if (batchLoad) {
                        vm.gridOptions.data = newData;
                    }
                    else {
                        vm.gridOptions.data = vm.gridOptions.data.concat(newData);
                    }

                    $scope.gridApi.infiniteScroll.dataLoaded(false, false);
                    $scope.gridApi.core.notifyDataChange(uiGridConstants.dataChange.ALL);
                    vm.allDataLoaded = true;

                    securitySvc.isInitialized.initialized = true;
                    deferredPromise.resolve();
                });
            } else {
                deferredPromise.resolve();
            }

            return deferredPromise.promise;
        }

        function applySortStyles(grid, row, col, rowRenderIndex, colRenderIndex) {
            if (col.sort.direction === uiGridConstants.ASC || col.sort.direction === uiGridConstants.DESC) {
                return 'certent-underline';
            }
            return '';
        }

        $scope.loadServerData = function (gridCols, sortCols, initialMode) {
            if (gridCols) {
                vm.filterObj = {};
                gridCols.forEach(function (col) {
                    if (col.filters[0].term) {
                        var defName = col.field;
                        var term = col.filters[0].term;
                        // date filter
                        if (col.filters.length === 2) {
                            var startDate = col.filters[0].term;
                            var endDate = col.filters[1].term;
                            vm.filterObj[defName.toLowerCase()] = [startDate, endDate];
                        } else {
                            vm.filterObj[defName.toLowerCase()] = [term];
                        }
                    }
                });
            }

            // set sorts
            if (sortCols) {
                vm.sortObj = {};
                sortCols.forEach(function (col) {
                    vm.sortObj.sortColumn = col.field;
                    vm.sortObj.sortDescending = col.sort.direction !== 'asc';
                });
            }

            var promise = vm.securitySvc.getSecurityMarketPrices(vm.securitySvc.securityId, vm.nextPage, vm.pageSize, vm.filterObj, vm.sortObj);
            securitySvc.isInitialized.initialized = false;

            promise.then(function (result) {
                vm.totalResults = result.totalResults;
                vm.pagesLoaded = Math.ceil(vm.gridOptions.data.length / vm.pageSize);

                if (initialMode) {
                    vm.gridOptions.data = result.data;
                } else {
                    vm.gridOptions.data = vm.gridOptions.data.concat(result.data);
                }

                var keepLoading = vm.totalResults - (vm.pagesLoaded * vm.pageSize) > 0;
                $scope.gridApi.infiniteScroll.dataLoaded(false, keepLoading);

            });
            promise.finally(function () {
                securitySvc.isInitialized.initialized = true;
            });
        }

        vm.saveChangesFn = function (rowEntity, oldValue, colDef) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            var price = {
                priceDate: rowEntity.priceDate,
                highPrice: rowEntity.highPrice,
                lowPrice: rowEntity.lowPrice,
                closePrice: rowEntity.closePrice,
                defaultPrice: rowEntity.defaultPrice,
                specialPrice: rowEntity.specialPrice
            }
            var savePromise = securitySvc.updateSecurityMarketPrice(securitySvc.securityId, price);
            savePromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });
            savePromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
        }

        vm.addNewPrice = function () {
            var isValid = vm.securitySvc.validationContext.newPriceForm;

            if (isValid) {
                // For a new security we can't save the price right away because correct security Id won't be available
                if (securitySvc.securityId === -1) {
                    const idx1 = vm.gridOptions.data.findIndex(x => x.priceDate.getTime() === vm.marketPrice.priceDate.getTime());
                    if (idx1 >= 0) vm.gridOptions.data.splice(idx1, 1);
                    const idx2 = vm.securitySvc.securityDetail.marketPrices.findIndex(x => x.priceDate.getTime() === vm.marketPrice.priceDate.getTime());
                    if (idx2 >= 0) vm.securitySvc.securityDetail.marketPrices.splice(idx2, 1);
                    const itemToAdd = angular.copy(vm.marketPrice);
                    vm.securitySvc.securityDetail.marketPrices.push(itemToAdd);
                    vm.gridOptions.data.push(itemToAdd);
                    vm.marketPrice = {};
                    $scope.newPriceForm.$setPristine();
                } else {
                    vm.marketPrice.securityId = Number(securitySvc.securityId);
                    securitySvc.isInitialized.initialized = false;
                    var createPromise = securitySvc.createSecurityMarketPrice(vm.marketPrice);
                    createPromise.then(function (result) {
                        if (result.successful) {
                            uiAlertsService.clearAlerts();
                            uiAlertsService.createSavedAlert();
                            vm.marketPrice = {};
                            $scope.$broadcast("setFormPristine", true);
                        }
                    });
                    createPromise.catch(function (resp) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(resp);
                    });
                    createPromise.finally(function () {
                        securitySvc.isInitialized.initialized = true;
                        vm.reloadData();
                    });
                }
            } else {
                vm.securitySvc.validationContext.persistTabErrors = true;
                uiAlertsService.danger("There are missing fields required for save. See the tabs and fields indicated below.");
                $scope.$broadcast("newPriceManualValidation", true);
            }
        }

        vm.deleteSelected = function () {

            $confirm({ text: "Deleting a price cannot be reversed.  Continue?" }, { size: "sm" })
                .then(function () {
                    if (securitySvc.securityId === -1) {
                        for (let marketPrice of vm.selectedRows) {
                            const priceDate = marketPrice.priceDate.getTime();
                            const idx1 = vm.gridOptions.data.findIndex(x => x.priceDate.getTime() === priceDate);
                            if (idx1 >= 0) vm.gridOptions.data.splice(idx1, 1);
                            const idx2 = vm.securitySvc.securityDetail.marketPrices.findIndex(x => x.priceDate.getTime() === priceDate);
                            if (idx2 >= 0) vm.securitySvc.securityDetail.marketPrices.splice(idx2, 1);
                        }
                        vm.selectedRows = [];
                        uiAlertsService.clearAlerts();
                        return;
                    }
                    securitySvc.isInitialized.initialized = false;
                    var securityId = Number(securitySvc.securityId);
                    var deletePromises = [];
                    vm.selectedRows.forEach(function (row) {
                        var promise = securitySvc.deleteSecurityMarketPrice(securityId, row.priceDate);
                        deletePromises.push(promise);
                    });
                    $q.all(deletePromises)
                        .then(function (results) {
                            var deletedCount = 0;
                            results.forEach(function (result) {
                                if (result.successful) {
                                    deletedCount += 1;
                                }
                            });
                            vm.selectedRows = [];
                            if (deletedCount === results.length) {
                                uiAlertsService.success("Deleted selected Market Prices");
                            } else {
                                uiAlertsService.danger("Unable to delete all Market Prices.");
                            }
                            vm.reloadData();

                        }, function (err) {
                            uiAlertsService.clearAlerts();
                            uiAlertsService.createErrorAlert(err);
                            securitySvc.isInitialized.initialized = true;

                        });
                });
        }

        if (securitySvc.securityId === -1) {
            securitySvc.isInitialized.initialized = true;
        }
        else {
            var dataPromise = securitySvc.getSecurityMarketPrices(securitySvc.securityId, vm.nextPage, vm.pageSize, vm.filterObj, vm.sortObj);
            dataPromise.then(function (result) {

                result.data.forEach(function (item) {
                    item.priceDate = new Date(item.priceDate);
                });
                vm.gridOptions.data = result.data;
                vm.totalResults = result.totalResults;
                vm.pagesLoaded = 1;
                var keepLoading = vm.totalResults - (vm.pagesLoaded * vm.pageSize) > 0;

                securitySvc.isInitialized.initialized = true;

                $scope.gridApi.infiniteScroll.dataLoaded(false, keepLoading);

            });
        }

        vm.reloadData = function () {
            securitySvc.isInitialized.initialized = false;
            vm.nextPage = 1;
            vm.pageSize = 500;
            var dataPromise = securitySvc.getSecurityMarketPrices(vm.securitySvc.securityId, vm.nextPage, vm.pageSize, vm.filterObj, vm.sortObj);
            dataPromise.then(function (result) {
                result.data.forEach(function (item) {
                    item.priceDate = new Date(item.priceDate);
                });
                vm.gridOptions.data = result.data;
                vm.totalResults = result.totalResults;
                vm.pagesLoaded = 1;

                var keepLoading = vm.totalResults - (vm.pagesLoaded * vm.pageSize) > 0;

                securitySvc.isInitialized.initialized = true;

                $scope.gridApi.infiniteScroll.dataLoaded(false, keepLoading);
            });
        }


        // validation
        $scope.$watch('newPriceForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.securitySvc.validationContext.newPriceForm = value;
            }
        });

        $scope.$on("newPriceManualValidation", function (event, data) {
            vm.validationService.setFormDirty($scope.newPriceForm);
        });

        $scope.$on("setFormPristine", function (event, data) {
            vm.validationService.setFormPristine($scope.newPriceForm);
        });
        // date filter functions
        function checkStart(term, value, row, column) {
            term = term.replace(/\\/g, "");
            var now = moment(value);
            if (!value) {
                return false;
            }
            if (term) {
                if (moment(term).isAfter(now, "day")) return false;
            }
            return true;
        }

        function checkEnd(term, value, row, column) {
            term = term.replace(/\\/g, "");
            var now = moment(value);
            if (!value) {
                return false;
            }
            if (term) {
                if (moment(term).isBefore(now, "day")) return false;
            }
            return true;
        }
    }

})();