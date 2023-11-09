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
        vm.companyCurrencies = currencies.map(m => m.isoSymbol);
        vm.targetCurrencies = currencies.map(m => m.isoSymbol);
        let companyId = userProfile?.companyId;
        vm.exchangeRate = {
            fromCurrency: '',
            toCurrency: ''
        };
        if (vm.foreignExchangeRateEnabled && vm.allowMultiCurrency) {
            reloadData();
        }
        vm.selectedRows = [];

        vm.canWrite = $localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin || $localStorage.userProfileLocal.roleId === roleEnum.Stock_Option_Admin;
        vm.canDelete = canDelete();
        vm.canExport = canExport();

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
                    //enableColumnMenu: false,
                    filterCellFiltered: true,
                    //type: "date",
                    //cellFilter: "date:'MM/dd/yyyy'",
                    cellClass: "grid-align-center-read-only",
                    //enableCellEdit: vm.canWrite,
                    //editableCellTemplate:
                    //    "<div><form name=\"inputForm\">" +
                    //    "<date-picker-inline-edit input-id=\"effectiveDate\" input-name=\"effectiveDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit></form></div>",
                    filterHeaderTemplate:
                        '<div class="ui-grid-filter-container"><input style="display:inline; width:45%" placeholder="From" class="ui-grid-filter-input" type="text" ng-model="col.filters[0].term"/> <input style="display:inline; width:50%" placeholder="To" class="ui-grid-filter-input"  type="text" ng-model="col.filters[1].term"/></div>',
                    filters: [{ condition: checkStart }, { condition: checkEnd }],
                    sort: { direction: uiGridConstants.DESC },
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    //name: "currencyCode",
                    field: "currencyCode",
                    displayName: "From Currency",
                    //enableCellEdit: vm.canWrite,
                    //editDropdownValueLabel: '',
                    //editableCellTemplate: 'ui-grid/dropdownEditor',
                    //editDropdownOptionsArray: vm.sourceCurrencyChange,
                    //enableColumnMenu: false,
                    //cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-center-read-only",
                    //enableCellEdit: vm.canWrite,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "targetCurrencyCode",
                    displayName: "To Currency",
                    //enableCellEdit: vm.canWrite,
                    //editableCellTemplate: 'ui-grid/dropdownEditor',
                    //editDropdownOptionsArray: vm.targetCurrencyChange,
                    //enableColumnMenu: false,
                    //cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-center-read-only",
                    //enableCellEdit: vm.canWrite,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "highRate",
                    displayName: "High Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.canWrite,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "lowRate",
                    displayName: "Low Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency : '' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.canWrite,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "averageRate",
                    displayName: "Average Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.canWrite,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "openRate",
                    displayName: "Opening Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.canWrite,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "closeRate",
                    displayName: "Closing Price",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.canWrite,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "specialRate",
                    displayName: "Special Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: vm.canWrite,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "defaultRate",
                    displayName: "Default Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: vm.canWrite ? "grid-align-number-right-read-only" : "grid-align-number-right",
                    enableCellEdit: false,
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

        vm.targetCurrencyChange = function (newCurrency, oldCurrency) {
            vm.exchangeRate.toCurrency = newCurrency;
            vm.companyCurrencies = currencies.filter(f => f.isoSymbol !== newCurrency);
        }
        vm.sourceCurrencyChange = function (newCurrency, oldCurrency) {
            vm.exchangeRate.fromCurrency = newCurrency;
            vm.targetCurrencies = currencies.filter(f => f.isoSymbol !== newCurrency);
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
                var createPromise = currencyExchangeRatesGateway.createExchangeRate(companyId, vm.exchangeRate);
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
                    reloadData();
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
                    var promise = currencyExchangeRatesGateway.deleteExchangeRate(companyId, rateIds);
                    promise.then(function (results) {
                        uiAlertsService.clearAlerts();
                        var alert = {
                            type: "success",
                            message: "Selected exchange rate(s) deleted."
                        };
                        uiAlertsService.addNewAlert(alert);
                        reloadData();
                    }, function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                });
        }

        vm.updateExchangeRate = function (rowEntity, oldValue, colDef) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            var price = {
                id: rowEntity.id,
                companyId: rowEntity.companyId,
                asOfDate: rowEntity.asOfDate,
                fromCurrency: rowEntity.fromCurrency,
                toCurrency: rowEntity.toCurrency,
                highRate: rowEntity.highRate,
                lowRate: rowEntity.lowRate,
                averageRate: rowEntity.averageRate,
                openingRate: rowEntity.openRate,
                closingRate: rowEntity.closeRate,
                specialRate: rowEntity.specialRate,
            }
            var updatePromise = currencyExchangeRatesGateway.updateExchangeRate(companyId, price);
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
            gridApi.infiniteScroll.on.needLoadMoreData($scope, function () { vm.nextPage = vm.pagesLoaded + 1; $scope.loadServerData(null, null, vm.nextPage == 1 ? true : false); }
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

        function canDelete() {
            vm.canDelete = vm.canWrite && vm.selectedRows.length > 0;
        }

        function canExport() {
            vm.canExport = vm.canWrite && vm.selectedRows.length > 0;
        }
        function reloadData() {
            var dateFrom = new Date();
            dateFrom.setMonth(dateFrom.getMonth() - 1);
            var dateTo = new Date();
            dateTo.setMonth(dateTo.getMonth() - (1 - 1));

            let companyId = userProfile.companyId;
            let filters = null;
            let sort = null;
            vm.nextPage = 1;
            vm.pageSize = 500;
            var dataPromise = currencyExchangeRatesGateway.getExchangeRate(companyId, dateFrom.toISOString().substr(0, 10), dateTo.toISOString().substr(0, 10), filters, sort);
            dataPromise.then(function (result) {
                result.exchangeRates.forEach(function (item) {
                    item.asOfDate = new Date(item.asOfDate);
                });
                vm.gridOptions.data = result.exchangeRates;
                vm.totalResults = result.exchangeRates.length;
                vm.pagesLoaded = 1;

                var keepLoading = vm.totalResults - (vm.pagesLoaded * vm.pageSize) > 0;

                $scope.gridApi.infiniteScroll.dataLoaded(false, keepLoading);
            });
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