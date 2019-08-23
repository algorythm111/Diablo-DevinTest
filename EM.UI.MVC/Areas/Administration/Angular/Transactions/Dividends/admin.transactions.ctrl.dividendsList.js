(function() {
    angular.module("admin.transactions").controller("adminTransactionsDividendsListController", ctrlFn);

    ctrlFn.$inject = ["dividendsService", "uiAlertsService", "$state", "$q", "$confirm", "$stateParams", "$localStorage", "$scope", "$timeout", "uiGridConstants"];

    function ctrlFn(dividendsService, uiAlertsService, $state, $q, $confirm, $stateParams, $localStorage, $scope, $timeout, uiGridConstants) {

        uiAlertsService.clearAlerts();

        var vm = this;
        vm.dividendsSvc = dividendsService;
        vm.precision = $localStorage.userProfileLocal.deuPrecision;
        vm.callingDataPagerDirFn = null;
        vm.cashAccruedSchema = true;  //change to false by default

        uiAlertsService.clearAlerts();
        vm.spinnerStatus = {
            active: false
        }
        vm.addnewRecordDatePayment = function () {
            $state.go("Transactions.NewDividend");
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
                        message: "Deleting selected dividends or Divdend Equivalents."
                    }
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);
                    var promises = [];
                    vm.selectedRows.forEach(function(row) {
                        var promise;
                        var alert;
                        if (row.dividendOrDividendEquivalent == "Dividend") {
                            promise = dividendsService.deleteDividend(row.id);
                            promises.push(promise);
                        } else if (row.dividendOrDividendEquivalent === "DividendEquivalent") {
                            promise = dividendsService.deleteDividendEquivalent(row.id);
                            promises.push(promise);
                        }
                    });
                    $q.all(promises)
                        .then(function(results) {
                            vm.spinnerStatus.active = false;
                            uiAlertsService.clearAlerts();
                            alert = {
                                type: "success",
                                message: "Sucessfully delete selected Dividends or Dividend Equivalents."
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
            var params = { id: rowEntity.id };
            if (rowEntity.dividendOrDividendEquivalent === "Dividend") {
                params.divOrDe = "DIV";
                params.grantOrSecurity = rowEntity.appliesTo;

            } else {
                params.divOrDe = "DE";
                params.grantOrSecurity = "Grant";
            }
            $state.go("Transactions.DividendDetail", params);

        }

        vm.actionList = [
        {
            displayName: "Add New Record Date Payment",
            action: vm.addnewRecordDatePayment,
            safeForReadOnly: false
        },
        {
            displayName: "Delete Selected",
            action: vm.deleteSelected,
            safeForReadOnly: false
        }];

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
            { displayName: "RECORD DATE", field: "recordDate", visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', sort: {direction: uiGridConstants.DESC} },
            { displayName: "PAYMENT DATE", field: "paymentDate", visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { displayName: "SECURITY/GRANT TYPE", field: "awardOrSecurityType", visible: true, filter: { type: 'select' } },
            { displayName: "CASH OR STOCK", field: "paymentMethod", visible: true, filter: { type: 'select' } },
            { displayName: "PAYMENT RATE", field: "dividendRate", visible: true },
            { displayName: "CASH PER SHARE", field: "paymentAmountPerUnit", visible: true, cellClass: 'grid-align-number-right', type: "number", cellFilter: 'number : 4' },
            { displayName: "UNDERLYING SHARES HELD", field: "unvestedShares", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', visible: true, cellFilter: formatNumber() },
            { displayName: "CASH VALUE", field: "totalPayment", visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency' },
            { displayName: "RECORD DATE FMV", field: "fmvForRecordDate", visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency' },
            { displayName: "TOTAL SHARES PAID", field: "sharesPaid", visible: true, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter:formatNumber() }
        ];
        function formatNumber() {
            return 'formatNumberLocale:' + vm.precision;
        }

        vm.dataPager = getDataPager();

        function getDataPager() {
            return function(pageSize, pageNum, asOfDate, filters, sort, loadAll) {
                var listPromise = $q.defer();
                if (angular.isUndefined(asOfDate)) {
                    if (angular.isUndefined(me.dataAsOfDate)) {
                        asOfDate = new Date();
                    } else {
                        asOfDate = me.dataAsOfDate;
                    }
                }
                if (angular.isUndefined(filters)) {
                    filters = {}
                }
                if (angular.isUndefined(sort)) {
                    sort = {
                        sortColumn: "RecordDate",
                        sortDescending: true
                    }
                }
                
                var dividendsPromise = dividendsService.getDividendsListPromise(pageSize, pageNum, asOfDate, filters, sort, loadAll);
                var divEquivsPromise = dividendsService.getDividendEquivalentsListPromise(pageSize, pageNum, asOfDate, filters, sort, loadAll);
                //var schemaPropertyValueByNamePromise = dividendsService.getSchemaPropertyValueByName(vm.constants.enableCashAccruedFeatureName, vm.constants.enableCashAccruedFeatureValue);
                $q.all([dividendsPromise, divEquivsPromise])
                    .then(function(results) {
                        var combinedResults = {
                            data: [],
                            totalResults: 0
                        };
                        vm.cashAccruedSchema = true;  //get from api call results, results[2].value === 'ON';
                        combinedResults.data = combinedResults.data.concat(results[0].data);
                        combinedResults.totalResults += results[0].totalResults;
                        combinedResults.data = combinedResults.data.concat(results[1].data);
                        combinedResults.totalResults += results[1].totalResults;
                        combinedResults.data.forEach(function(combinedResult) {
                            if (angular.isDefined(combinedResult.totalPayment)) {
                                combinedResult.totalPayment =
                                    parseFloat(combinedResult.totalPayment.toString().match(/^-?\d+(?:\.\d{0,2})?/)[0]);
                            }

                            combinedResult.isCheckboxRemoved = combinedResult.isProcessed;
                        });
                        vm.deuAndDivsLoaded += 1;
                        listPromise.resolve(combinedResults);

                        if ($stateParams.successfulCreate) {
                            uiAlertsService.createSavedAlert();
                        }
                    });
                return listPromise.promise;
            }
        }
        
        var defer = $q.defer();
        var filterOptionsObj = [];
        if (vm.cashAccruedSchema) {
            // needs to get updated from datapager once we have schema setting to populate correctly
            // handle reverse lookup for "Cash"
            filterOptionsObj.push({ id: "paymentMethod", value: ["Cash Payout", "Cash Accrued", "Stock"] });
        } else {
            filterOptionsObj.push({ id: "paymentMethod", value: ["Cash", "Cash Accrued", "Stock"] }); 
        }
         
        filterOptionsObj.push({
            id: "awardOrSecurityType",
            value: [
                "ISO", "NQSO", "PNQ", "CSAR", "SSAR", "RSA", "RSU", "RSP", "CRSU", "PSS", "PSU", "CPSU"
            ]
        });
        defer.resolve(filterOptionsObj);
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