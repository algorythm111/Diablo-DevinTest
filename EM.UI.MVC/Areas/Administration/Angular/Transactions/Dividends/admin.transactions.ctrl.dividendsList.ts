(function () {
    angular.module("admin.transactions").controller("adminTransactionsDividendsListController", ctrlFn);

    ctrlFn.$inject = ["dividendsService", "uiAlertsService", "$state", "$q", "$confirm", "$stateParams", "$localStorage", "$scope", "$timeout", "uiGridConstants", "divConstants"];

    function ctrlFn(dividendsService, uiAlertsService, $state, $q, $confirm, $stateParams, $localStorage, $scope, $timeout, uiGridConstants, divConstants) {

        uiAlertsService.clearAlerts();

        var vm = this;
        vm.dividendsSvc = dividendsService;
        vm.precision = $localStorage.userProfileLocal.deuPrecision;
        vm.callingDataPagerDirFn = null;
        vm.constants = divConstants;
        let actionList: any = [];

        uiAlertsService.clearAlerts();
        vm.spinnerStatus = {
            active: false
        }
        vm.addnewRecordDatePayment = function () {
            $state.go("Transactions.NewDividend");
        }

        vm.isMulticurrencyEnabled = function () {
            return $localStorage.userProfileLocal.foreignExchangeRateEnabled
                && $localStorage.userProfileLocal.companyCurrencySettings.allowMultiCurrency
                && $localStorage.userProfileLocal.companyCurrencySettings?.currencies?.length > 0;
        }

        vm.deleteSelected = function () {
            $confirm({
                text: vm.selectedRows.length +
                    " dividends or dividend equivalents will be deleted. Continue?"
            },
                {
                    size: "sm"
                })
                .then(function () {
                    vm.spinnerStatus.active = true;
                    var alert = {
                        type: "info",
                        message: "Deleting selected dividends or Dividend Equivalents."
                    }
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);
                    var promises = [];
                    vm.selectedRows.forEach(function (row) {
                        var promise;
                        var alert;
                        if (row.dividendOrDividendEquivalent === vm.constants.type.dividend) {
                            promise = dividendsService.deleteDividend(row.id);
                            promises.push(promise);
                        } else if (row.dividendOrDividendEquivalent === vm.constants.type.dividendEquivalent) {
                            promise = dividendsService.deleteDividendEquivalent(row.id);
                            promises.push(promise);
                        }
                    });
                    $q.all(promises)
                        .then(function (results) {
                            vm.spinnerStatus.active = false;
                            uiAlertsService.clearAlerts();
                            alert = {
                                type: "success",
                                message: "Successfully delete selected Dividends or Dividend Equivalents."
                            }
                            vm.reloadData();
                            uiAlertsService.addNewAlert(alert);
                        }, function (response) {
                            vm.callingDataPagerDirFn();
                            vm.spinnerStatus.active = false;
                            uiAlertsService.clearAlerts();
                            uiAlertsService.createErrorAlert(response);
                        });
                });
        }

        vm.viewDetail = function (rowEntity) {
            var params = {
                id: rowEntity.id,
                divOrDe: undefined,
                grantOrSecurity: undefined
            };
            if (rowEntity.dividendOrDividendEquivalent === vm.constants.type.dividend) {
                params.divOrDe = "DIV";
                params.grantOrSecurity = rowEntity.appliesTo;

            } else {
                params.divOrDe = "DE";
                params.grantOrSecurity = "Grant";
            }
            if ($stateParams.isPreview) {
                $state.go("Transactions.PreviewDetailDividend", { id: params.id, dividend: rowEntity, isSavePreview: true });
            }
            else {
                $state.go("Transactions.DividendDetail", params);
            }

        }

        if (!$stateParams.isPreview) {
            actionList.push({
                displayName: "Add New Record Date Payment",
                action: vm.addnewRecordDatePayment,
                safeForReadOnly: false
            })
        }
        actionList.push({
            displayName: "Delete Selected",
            action: vm.deleteSelected,
            disabled: () => !vm.selectedRows?.length,
            safeForReadOnly: false
        });
        vm.actionList = actionList;
        vm.reloadData = function () {
            vm.reloadAfterDelete();
        }

        vm.reloadAfterDeleteFn = function (directiveFn) {
            vm.reloadAfterDelete = directiveFn;
        }

        vm.setCallingDataPagerFn = function (directiveFn) {
            vm.callingDataPagerDirFn = directiveFn;
        }

        vm.columnDefs = [
            { displayName: "DIV/DE IDENTIFIER", field: "identifier", visible: true },
            { displayName: "PLAN", field: "planName", visible: true },
            { displayName: "RECORD DATE", field: "recordDate", visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', sort: { direction: uiGridConstants.DESC } },
            { displayName: "PAYMENT DATE", field: "paymentDate", visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { displayName: "SECURITY/GRANT TYPE", field: "awardOrSecurityType", visible: true, filter: { type: 'select' } },
            { displayName: "CASH OR STOCK", field: "paymentMethod", visible: true, filter: { type: 'select' } },
            { displayName: "PAYMENT RATE", field: "dividendRate", visible: true },
            { displayName: "CASH PER SHARE", field: "paymentAmountPerUnit", visible: true, cellClass: 'grid-align-number-right', type: "number", cellFilter: 'suffix:(row.entity.securityCurrency || entity.securityCurrency) ', filterCellFiltered: true },
            { displayName: "CASH PER SHARE CURRENCY", field: "securityCurrency", visible: false },
            { displayName: "UNDERLYING SHARES HELD", field: "unvestedShares", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', visible: true, cellFilter: formatNumber() },
            { displayName: "CASH VALUE", field: "totalPayment", visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', filterCellFiltered: true },
            { displayName: "CASH VALUE CURRENCY", field: "securityCurrency", visible: false },
            { displayName: "RECORD DATE FMV", field: "fmvForRecordDate", visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', filterCellFiltered: true },
            { displayName: "RECORD DATE FMV CURRENCY", field: "securityCurrency", visible: false },
            { displayName: "TOTAL SHARES PAID", field: "sharesPaid", visible: true, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: formatNumber() },
        ];
        // When multi-currency is off, take out related columns.
        if (!vm.isMulticurrencyEnabled()) {
            const columnDefs = vm.columnDefs as uiGrid.IColumnDef[];
            ['securityCurrency'].forEach(c => {
                var indices = columnDefs.map((e, i) => e.field === c ? i : -1).filter(Number)
                for (var i = indices.length - 1; i >= 0; i--) {
                    if (indices[i] >= 0)
                        columnDefs.splice(indices[i], 1);
                }
            });
        }

        function formatNumber() {
            return 'formatNumberLocale:' + vm.precision;
        }

        vm.dataPager = getDataPager();

        function getDataPager() {
            return function (pageSize, pageNum, asOfDate, filters, sort, loadAll) {
                var listPromise = $q.defer();
                if (angular.isUndefined(asOfDate)) {
                    if (angular.isUndefined(vm.dataAsOfDate)) {
                        asOfDate = new Date();
                    } else {
                        asOfDate = vm.dataAsOfDate;
                    }
                }
                if (angular.isUndefined(filters)) {
                    filters = {}
                }
                if (angular.isUndefined(sort) || sort === null) {
                    sort = {
                        sortColumn: "RecordDate",
                        sortDescending: true
                    };
                }
                if (vm.cashAccruedSchema === false) {
                    var newFilters = [];
                    if (filters != null && filters.paymentMethod) {
                        filters.paymentMethod.forEach(function (method) {
                            if (method === vm.constants.paymentMethod.cash) {
                                newFilters.push(
                                    vm.contants.paymentMethod.cashPayout); // if schema disabled, pass in new payment method "Cash Payout" to find the proper enum
                            } else {
                                newFilters.push(method);
                            }
                        });
                        filters.paymentMethod = newFilters;
                    }
                }

                var dividendAndDeuPromise = dividendsService.getDividendAndDeuListPromise(pageSize, pageNum, asOfDate, filters, sort, loadAll, $stateParams.isPreview);
                dividendAndDeuPromise.then(function (results) {

                    results.data.forEach(function (result) {
                        if (angular.isDefined(result.totalPayment)) {
                            result.totalPayment =
                                result.totalPayment.toFixed(2);
                        }

                        if ((vm.cashAccruedSchema === false && result.paymentMethod === vm.constants.paymentMethod.cashPayout)
                            || (result.dividendOrDividendEquivalent === vm.constants.type.dividend && result.paymentMethod === vm.constants.paymentMethod.cashPayout)) {
                            result.paymentMethod = vm.constants.paymentMethod.cash;  // if schema disabled, use old payment method "Cash", also for dividend
                        }

                        result.isCheckboxRemoved = result.isProcessed;
                    });
                    vm.deuAndDivsLoaded += 1;
                    listPromise.resolve(results);

                    if ($stateParams.successfulCreate) {
                        uiAlertsService.success(`Saved successfully for ${$stateParams.identifierName}`);
;
                    }
                    if ($stateParams.successfulPreviewCreate) {
                        uiAlertsService.success(`Preview saved successfully for ${$stateParams.identifierName}`);
                    }
                });
                return listPromise.promise;
            }
        }

        var defer = $q.defer();
        var schemaPropertyValueByNamePromise = dividendsService.getSchemaPropertyValueByName(vm.constants.enableCashAccruedFeatureName, vm.constants.enableCashAccruedFeatureValue);
        schemaPropertyValueByNamePromise.then(function (result) {
            vm.cashAccruedSchema = result.value === 'ON';
            var filterOptionsObj = [];

            if (vm.cashAccruedSchema) {
                filterOptionsObj.push({
                    id: "paymentMethod", value: [vm.constants.paymentMethod.cashPayout,
                    vm.constants.paymentMethod.cashAccrued,
                    vm.constants.paymentMethod.stock]
                });
            } else {
                filterOptionsObj.push({
                    id: "paymentMethod", value: [vm.constants.paymentMethod.cash,
                    vm.constants.paymentMethod.cashAccrued,
                    vm.constants.paymentMethod.stock]
                });
            }

            filterOptionsObj.push({
                id: "awardOrSecurityType",
                value: [
                    vm.constants.awardOrSecurityType.iso,
                    vm.constants.awardOrSecurityType.nqso,
                    vm.constants.awardOrSecurityType.pnq,
                    vm.constants.awardOrSecurityType.csar,
                    vm.constants.awardOrSecurityType.ssar,
                    vm.constants.awardOrSecurityType.rsa,
                    vm.constants.awardOrSecurityType.rsu,
                    vm.constants.awardOrSecurityType.rsp,
                    vm.constants.awardOrSecurityType.crsu,
                    vm.constants.awardOrSecurityType.pss,
                    vm.constants.awardOrSecurityType.psu,
                    vm.constants.awardOrSecurityType.cpsu
                ]
            });
            defer.resolve(filterOptionsObj);
        });
        vm.serverFilters = defer.promise;


        $scope.$on("filtersChanged",
            function () {
                vm.isLoaded = false;
                vm.dataPager = getDataPager();
                $timeout(function () {
                    vm.isLoaded = true;
                });
            });
    }
})();