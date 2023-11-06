(function () {
    'use strict';

    angular.module("settings.util").controller("settingsUtilitiesForeignExchangeRatesListController", ctrlFn);

    ctrlFn.$inject = ["utilitiesMainSvc", "currencyExchangeRatesGateway", "$scope", "$q", "$localStorage", "$confirm",
        "uiAlertsService", "roleEnum", "uiGridConstants", "$timeout", "validationService"];

    function ctrlFn(utilitiesMainSvc, currencyExchangeRatesGateway, $scope, $q, $localStorage, $confirm,
        uiAlertsService, roleEnum, uiGridConstants, $timeout, validationService) {

        var vm = this;

        var userProfile = $localStorage["userProfileLocal"] || {};
        vm.foreignExchangeRateEnabled = userProfile?.foreignExchangeRateEnabled;
        vm.allowMultiCurrency = userProfile?.companyCurrencySettings?.allowMultiCurrency;
        vm.companyCurrencies = userProfile?.companyCurrencySettings?.currencies.map(m => m.isoSymbol);
        vm.targetCurrencies = userProfile?.companyCurrencySettings?.currencies.map(m => m.isoSymbol);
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
                    field: "asOfDate",
                    displayName: "Date",
                    enableColumnMenu: false,
                    filterCellFiltered: true,
                    type: "date",
                    cellFilter: "date:'MM/dd/yyyy'",
                    cellClass: "grid-align-center",
                    enableCellEdit: vm.canWrite,
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"effectiveDate\" input-name=\"effectiveDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit></form></div>",
                    filterHeaderTemplate:
                        '<div class="ui-grid-filter-container"><input style="display:inline; width:45%" placeholder="From" class="ui-grid-filter-input" type="text" ng-model="col.filters[0].term"/> <input style="display:inline; width:50%" placeholder="To" class="ui-grid-filter-input"  type="text" ng-model="col.filters[1].term"/></div>',
                    filters: [{ condition: checkStart }, { condition: checkEnd }],
                    sort: { direction: uiGridConstants.DESC },
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "currencySymbol",
                    displayName: "From Currency",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    //cellClass: "grid-align-number-right",
                    enableCellEdit: vm.canWrite,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "currencyName",
                    displayName: "To Currency",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    //cellClass: "grid-align-number-right",
                    enableCellEdit: vm.canWrite,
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
                    cellClass: vm.canWrite ? "grid-align-number-right-read-only" : "grid-align-number-right",
                    enableCellEdit: false,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "openingRate",
                    displayName: "Opening Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: vm.canWrite ? "grid-align-number-right-read-only" : "grid-align-number-right",
                    enableCellEdit: vm.canWrite,
                    sortDirectionCycle: [null, uiGridConstants.DESC, uiGridConstants.ASC]
                },
                {
                    field: "closingPrice",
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

        //vm.gridOptions.enableSelectAll = true;
        vm.gridOptions.enableFiltering = true;

        vm.gridOptions.exporterCsvFilename = 'ForeignExchangeRate.csv';
        vm.utilitiesMainService = utilitiesMainSvc;
        vm.utilitiesMainService.isInitialized.intialized = true;

        vm.targetCurrencyChange = function (newCurrency, oldCurrency) {
            vm.exchangeRate.toCurrency = newCurrency;
        }
        vm.sourceCurrencyChange = function (newCurrency, oldCurrency) {
            vm.exchangeRate.fromCurrency = newCurrency;
            console.log('newCurrency' + "  ----  " + 'oldCurrency');
            //vm.securitySvc.changeSecurityType(newTypeSelected, oldTypeSelected);
            //vm.securitySvc.securityDetail.minConversionPrice = newTypeSelected === settings.securities.SecurityType.PreferredStockConvertible ? 0.000001 : 0;
            //if (newTypeSelected === settings.securities.SecurityType.PreferredStockConvertible || vm.securitySvc.securityDetail.conversionPrice !== undefined) {
            //    $scope.generalForm.conversionPrice.$setValidity('min', vm.securitySvc.securityDetail.conversionPrice >= vm.securitySvc.securityDetail.minConversionPrice);
            //}
            //else {
            //    $scope.generalForm.conversionPrice.$setValidity('min', true);
            //}
        }

        // validation
        //$scope.$watch('newExchangeRateForm.$valid', function (value) {
        //    if (!angular.isUndefined(value)) {
        //        currencyExchangeRatesGateway.validationContext.newExchangeRateForm = value;
        //    }
        //});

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
                asOfDate: rowEntity.asOfDate,
                fromCurrency: rowEntity.fromCurrency,
                toCurrency: rowEntity.toCurrency,
                highRate: rowEntity.highRate,
                lowRate: rowEntity.lowRate,
                averageRate: rowEntity.averageRate,
                openingRate: rowEntity.openingRate,
                closingRate: rowEntity.closingRate,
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
                        //if (!$scope.gridApi.validate.isInvalid(rowEntity, colDef)) {
                        vm.updateExchangeRate(rowEntity, oldValue, colDef);
                        //};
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

            //let currencySymbols = ['UAH', 'USD'];//userProfile?.companyCurrencySettings?.currencySymbols //Need to be updated by company settings
            let companyId = userProfile.companyId;
            let filters = null;
            let sort = null;
            //securitySvc.isInitialized.initialized = false;
            vm.nextPage = 1;
            vm.pageSize = 500;
            var dataPromise = currencyExchangeRatesGateway.getExchangeRate(companyId, dateFrom.toISOString().substr(0, 10), dateTo.toISOString().substr(0, 10), filters, sort);
            //var dataPromise = securitySvc.getSecurityMarketPrices(vm.securitySvc.securityId, vm.nextPage, vm.pageSize, vm.filterObj, vm.sortObj);
            dataPromise.then(function (result) {
                result.response.forEach(function (item) {
                    item.asOfDate = new Date(item.asOfDate);
                });
                vm.gridOptions.data = result.response;
                vm.totalResults = result.response.length;
                vm.pagesLoaded = 1;

                var keepLoading = vm.totalResults - (vm.pagesLoaded * vm.pageSize) > 0;

                //securitySvc.isInitialized.initialized = true;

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