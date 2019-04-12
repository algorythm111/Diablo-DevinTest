(function() {
    angular.module("admin.transactions").controller("adminTransactionsDividendsListController", ctrlFn);

    ctrlFn.$inject = ["dividendsService", "uiAlertsService", "$state", "$q", "$confirm", "$stateParams", "$localStorage"];

    function ctrlFn(dividendsService, uiAlertsService, $state, $q, $confirm, $stateParams, $localStorage) {

        uiAlertsService.clearAlerts();

        var vm = this;
        vm.dividendsSvc = dividendsService;
        vm.precision = $localStorage.userProfileLocal.deuPrecision;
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
                        }, function(response) {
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

        vm.columnDefs = [
            { displayName: "DIV/DE IDENTIFIER", field: "identifier", visible: true },
            { displayName: "PLAN", field: "planName", visible: true },
            { displayName: "RECORD DATE", field: "recordDate", visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { displayName: "PAYMENT DATE", field: "paymentDate", visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { displayName: "SECURITY/GRANT TYPE", field: "awardOrSecurityType", visible: true },
            { displayName: "CASH OR STOCK", field: "paymentMethod", visible: true },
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
        vm.getDataSourcePromise = function() {
            var listPromise = $q.defer();
            var dividendsPromise = dividendsService.getDividendsListPromise();
            var divEquivsPromise = dividendsService.getDividendEquivalentsListPromise();
            $q.all([dividendsPromise, divEquivsPromise])
                .then(function(results) {
                    var combinedResults = {
                        data: [],
                        totalResults: 0
                    };
                    combinedResults.data = combinedResults.data.concat(results[0].data);
                    combinedResults.totalResults += results[0].totalResults;
                    combinedResults.data = combinedResults.data.concat(results[1].data);
                    combinedResults.totalResults += results[1].totalResults;
                    combinedResults.data.forEach(function (combinedResult) {
                        if (angular.isDefined(combinedResult.totalPayment)) {
                            combinedResult.totalPayment = parseFloat(combinedResult.totalPayment.toString().match(/^-?\d+(?:\.\d{0,2})?/)[0]);
                        }

                        combinedResult.isCheckboxRemoved = combinedResult.isProcessed;
                    });

                    listPromise.resolve(combinedResults);

                    if ($stateParams.successfulCreate) { // from preview page
                        uiAlertsService.createSavedAlert();
                    }
                });
            return listPromise.promise;
        }
        vm.datasourcepromise = vm.getDataSourcePromise();
    }
})();