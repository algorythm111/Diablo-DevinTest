(function () {
    'use strict';

    angular.module("settings.util").controller("settingsUtilitiesForeignExchangeRatesListController", ctrlFn);

    ctrlFn.$inject = ["utilitiesMainSvc", "currencyExchangeRatesGateway", "$scope", "$q", "$localStorage", "$confirm",
        "uiAlertsService", "roleEnum", "uiGridConstants", "$timeout", "validationService"];

    function ctrlFn(utilitiesMainSvc, currencyExchangeRatesGateway, $scope, $q, $localStorage, $confirm,
        uiAlertsService, roleEnum, uiGridConstants, $timeout, validationService) {

        let vm = this;

        let userProfile = $localStorage["userProfileLocal"] || {};
        vm.foreignExchangeRateEnabled = userProfile?.foreignExchangeRateEnabled;
        vm.allowMultiCurrency = userProfile?.companyCurrencySettings?.allowMultiCurrency;
        let currencies = userProfile?.companyCurrencySettings?.currencies;
        let exchangeRateBasis = userProfile?.companyCurrencySettings?.exchangeRateBasis;
        vm.companyCurrencies = currencies.map(m => m.isoSymbol);
        vm.targetCurrencies = currencies.map(m => m.isoSymbol);
        vm.exchangeRate = {
            fromCurrency: '',
            toCurrency: ''
        };

        vm.selectedRows = [];

        vm.canWrite = $localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin || $localStorage.userProfileLocal.roleId === roleEnum.Stock_Option_Admin;
        vm.canDelete = false;
        vm.canExport = false;

        vm.canEdit = function ($scope) {
            return $scope.row.entity.isOverrideRate;
        }

        vm.gridOptions = {
            columnDefs: [
                {
                    field: "id",
                    visible: false
                },
                {
                    field: "companyId",
                    visible: false
                },
                {
                    field: "isOverrideRate",
                    visible: false
                },
                {
                    field: "asOfDate",
                    displayName: "Date",
                    filterCellFiltered: true,
                    type: "date",
                    cellFilter: "date:'MM/dd/yyyy'",
                    cellClass: "grid-align-center-read-only",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    filterHeaderTemplate:
                        '<div class="ui-grid-filter-container"><input style="display:inline; width:45%" placeholder="From" class="ui-grid-filter-input" type="text" ng-model="col.filters[0].term"/> <input style="display:inline; width:50%" placeholder="To" class="ui-grid-filter-input"  type="text" ng-model="col.filters[1].term"/></div>',
                    filters: [{ condition: checkStart }, { condition: checkEnd }],
                    sort: { direction: uiGridConstants.DESC },
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "currencyCode",
                    displayName: "From Currency",
                    enableCellEdit: false,
                    enableColumnMenu: false,
                    cellClass: "grid-align-center-read-only",
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "targetCurrencyCode",
                    displayName: "To Currency",
                    enableCellEdit: false,
                    enableColumnMenu: false,
                    cellClass: "grid-align-center-read-only",
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "highRate",
                    displayName: "High Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.canWrite,
                    cellEditableCondition: vm.canEdit,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "lowRate",
                    displayName: "Low Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency : '' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.canWrite,
                    cellEditableCondition: vm.canEdit,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "averageRate",
                    displayName: "Average Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.canWrite,
                    cellEditableCondition: vm.canEdit,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "openRate",
                    displayName: "Opening Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.canWrite,
                    cellEditableCondition: vm.canEdit,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "closeRate",
                    displayName: "Closing Price",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.canWrite,
                    cellEditableCondition: vm.canEdit,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "specialRate",
                    displayName: "Special Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.canWrite,
                    cellEditableCondition: vm.canEdit,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "defaultRate",
                    displayName: "Default Rate",
                    cellClass: "grid-align-number-right-read-only",
                    enableCellEdit: false,
                    enableColumnMenu: false,
                    enableSorting: false,
                    enableFiltering: false,
                    cellFilter: "currency :'' : '5'",
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
            ]
        };
        vm.gridOptions.selectionRowHeaderWidth = 80;
        vm.gridOptions.rowHeight = 40;

        vm.canWrite ? vm.gridOptions.enableRowHeaderSelection = true : vm.gridOptions.enableRowSelection = false;

        vm.gridOptions.enableFiltering = true;

        vm.gridOptions.exporterCsvFilename = 'ForeignExchangeRate.csv';
        vm.utilitiesMainService = utilitiesMainSvc;
        vm.utilitiesMainService.isInitialized.intialized = true;

        // server side filtering models
        vm.nextPage = 1;
        vm.pageSize = 500;
        vm.filters = {};
        vm.sort = {
            sortColumn: "asOfDate",
            sortDescending: true
        };

        vm.getDefaultRate = function (fxRate) {
            switch (exchangeRateBasis) {
                case 'Close':
                    return fxRate['closeRate'];
                case 'Average':
                    return fxRate['averageRate'];
                case 'High':
                    return fxRate['highRate'];
                case 'Low':
                    return fxRate['lowRate'];
                case 'Special':
                    return fxRate['specialeRate'];
                case 'Open':
                    return fxRate['openRate'];
                default:
                    return '';
            }


            exchangeRateBasis
        }

        // infinite scroll
        vm.gridOptions.infiniteScrollRowsFromEnd = 50;
        vm.gridOptions.infiniteScrollDown = true;
        vm.gridOptions.infiniteScrollUp = false;

        vm.reloadData = function () {
            var dataPromise = currencyExchangeRatesGateway.getExchangeRate(vm.nextPage, vm.pageSize, JSON.stringify(vm.filters), JSON.stringify(vm.sort));
            dataPromise.then(function (result) {
                result.data.forEach(function (item) {
                    item.asOfDate = new Date(item.asOfDate);
                    item.defaultRate = vm.getDefaultRate(item);
                });
                vm.gridOptions.data = result.data;
                vm.totalResults = result.totalResults;
                vm.pagesLoaded = 1;

                var keepLoading = vm.totalResults - (vm.pagesLoaded * vm.pageSize) > 0;

                vm.utilitiesMainService.isInitialized.initialized = true;

                $scope.gridApi.infiniteScroll.dataLoaded(false, keepLoading);
                $scope.gridApi.selection.clearSelectedRows();

                canDelete();
                canExport();
            });
        }

        if (vm.foreignExchangeRateEnabled && vm.allowMultiCurrency) {
            vm.reloadData();
        }


        vm.targetCurrencyChange = function (newCurrency, oldCurrency) {
            vm.exchangeRate.toCurrency = newCurrency;
            vm.companyCurrencies = currencies
                .filter(f => f.isoSymbol !== newCurrency)
                .map(s => s.isoSymbol);
        }
        vm.sourceCurrencyChange = function (newCurrency, oldCurrency) {
            vm.exchangeRate.fromCurrency = newCurrency;
            vm.targetCurrencies = currencies
                .filter(f => f.isoSymbol !== newCurrency)
                .map(s => s.isoSymbol);
        }

        $scope.$on("newExchangeRateManualValidation", function (event, data) {
            validationService.setFormDirty($scope.newExchangeRateForm);
        });

        $scope.$on("setFormPristine", function (event, data) {
            validationService.setFormPristine($scope.newExchangeRateForm);
        });

        vm.exportSelected = function () {
            $scope.gridApi.exporter.csvExport('selected', 'visible');
        }

        vm.addNewExchangeRate = function () {

            //newExchangeRateForm
            var isValid = $scope.newExchangeRateForm.$valid;
            const alert = {} as IAlert;
            if (isValid) {
                var createPromise = currencyExchangeRatesGateway.createExchangeRate(vm.exchangeRate);
                createPromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                    }
                });
                createPromise.catch(function (resp) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(resp);
                });
                createPromise.finally(function () {
                    vm.reloadData();
                    vm.exchangeRate = {};
                    $scope.$broadcast("setFormPristine", true);
                });
            } else {
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "There are missing fields required for save.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("newExchangeRateManualValidation", true);
            }
        }

        vm.deleteSelected = function () {
            $confirm({ text: "Deleting exchange rate cannot be reversed.  Continue?" }, { size: "sm" })
                .then(function () {
                    let rateIds = vm.selectedRows.map(m => m.id);
                    let deletePromise = currencyExchangeRatesGateway.deleteExchangeRate(rateIds);
                    deletePromise.then(function (result) {
                        if (result.successful) {
                            uiAlertsService.clearAlerts();
                            var alert = {
                                type: "success",
                                message: "Selected exchange rate(s) deleted."
                            };
                            uiAlertsService.addNewAlert(alert);
                        }
                    });
                    deletePromise.catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                    deletePromise.finally(function () {
                        vm.reloadData();
                    });
                });
        }

        vm.updateExchangeRate = function (rowEntity, oldValue, colDef) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            var price = {
                id: rowEntity.id,
                highRate: rowEntity.highRate,
                lowRate: rowEntity.lowRate,
                averageRate: rowEntity.averageRate,
                openingRate: rowEntity.openRate,
                closingRate: rowEntity.closeRate,
                specialRate: rowEntity.specialRate,
            }
            var updatePromise = currencyExchangeRatesGateway.updateExchangeRate(price);
            updatePromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });
            updatePromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            updatePromise.finally(function () {
                vm.reloadData();
            });
        }

        vm.gridOptions.onRegisterApi = function (gridApi) {
            $scope.gridApi = gridApi;
            gridApi.edit.on.afterCellEdit($scope,
                function (rowEntity, colDef, newValue, oldValue) {
                    $timeout(function () {
                        $confirm({ text: "Any change in exchange rate will not apply historic converted amount, updated rates will be consider for future computation.  Continue?" }, { size: "sm" })
                            .then(function () {
                                vm.updateExchangeRate(rowEntity, oldValue, colDef);
                            });
                    }, 0);
                });
            gridApi.infiniteScroll.on.needLoadMoreData($scope, function () {
                vm.nextPage = vm.pagesLoaded + 1;
                $scope.loadServerData(null, null, vm.nextPage == 1 ? true : false);
            }
            );

            gridApi.selection.on.rowSelectionChanged($scope,
                function () {
                    vm.selectedRows = gridApi.selection.getSelectedRows();
                    canDelete();
                    canExport();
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
                    canDelete();
                    canExport();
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
            vm.gridOptions.columnDefs.forEach(function (col) {
                col.headerCellClass = vm.applySortStyles;
            });
        }
        $scope.loadServerData = function (gridCols, sortCols, initialMode) {
            if (gridCols) {
                vm.filters = {};
                gridCols.forEach(function (col) {
                    if (col.filters[0].term) {
                        var defName = col.field;
                        var term = col.filters[0].term;
                        // asOfDate filter
                        if (col.filters.length === 2) {
                            var startDate = col.filters[0].term;
                            var endDate = col.filters[1].term;
                            vm.filters[defName.toLowerCase()] = [startDate, endDate];
                        } else {
                            vm.filters[defName.toLowerCase()] = [term];
                        }
                    }
                });
            }

            // set sorts
            if (sortCols) {
                vm.sort = {};
                sortCols.forEach(function (col) {
                    vm.sort.sortColumn = col.field;
                    vm.sort.sortDescending = col.sort.direction !== 'asc';
                });
            }

            var promise = currencyExchangeRatesGateway.getExchangeRate(vm.nextPage, vm.pageSize, vm.filters, vm.sort);
            vm.utilitiesMainService.isInitialized.initialized = false;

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
                vm.utilitiesMainService.isInitialized.initialized = true;
            });
        }


        function canDelete() {
            vm.canDelete = vm.canWrite && vm.selectedRows.length > 0 &&
                vm.selectedRows.filter(f => !f.isOverrideRate).length === 0;
        }

        function canExport() {
            vm.canExport = vm.canWrite && vm.selectedRows.length > 0;
        }

        vm.applySortStyles = function (grid, row, col, rowRenderIndex, colRenderIndex) {
            if (col.sort.direction === uiGridConstants.ASC || col.sort.direction === uiGridConstants.DESC) {
                return 'certent-underline';
            }
            return '';
        }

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
                if (moment(term).isBefore(now, "day")) return false;;
            }
            return true;
        }
    }
})();