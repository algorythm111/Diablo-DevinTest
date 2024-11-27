(function() {
    angular.module("admin.transactions").controller("adminTransactionsDividendDetailsController", ctrlFn);

    ctrlFn.$inject = ["dividendsService", "$stateParams", "transactionSvc", "uiAlertsService", "$state", "$scope", "$confirm", "$q", "$localStorage", "divConstants"];

    function ctrlFn(dividendsService, $stateParams, transactionSvc, uiAlertsService, $state, $scope, $confirm, $q, $localStorage, divConstants) {
        uiAlertsService.clearAlerts();
        //this controller is for deu detail
        var vm = this;
        vm.id = Number($stateParams.id);
        vm.divOrDe = $stateParams.divOrDe;
        vm.appliesTo = $stateParams.grantOrSecurity;
        vm.precision = $localStorage.userProfileLocal.deuPrecision;
        vm.transactionSvc = transactionSvc;
        vm.transactionSvc.isInitialized.initialized = false;
        vm.selectedRows = [];
        vm.dividendsService = dividendsService;
        vm.dividend = {};
        vm.calculateDecimalPrecision = 0;
        vm.save = function () {
            vm.persistDividend(false);
        }
        vm.constants = divConstants;

        // this function should no longer be used
        vm.persistDividend = function (shouldExit) {
            vm.transactionSvc.isInitialized.initialized = false;
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            var savePromise = vm.dividendsService.saveDividend(vm.id, vm.dividend);
            savePromise.then(function (result) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavedAlert();
                if (shouldExit) {
                    vm.exit();
                }
            });
            savePromise.catch(function(response) {
                uiAlertsService.createErrorAlert(response);
            });
            savePromise.finally(function() {
                vm.transactionSvc.isInitialized.initialized = true;
            });
        }

        vm.saveAndExit = function() {
            vm.persistDividend(true);
        }

        vm.exit = function() {
            $state.go("Transactions.Dividends");
        }

        vm.isMulticurrencyEnabled = function () {
            return $localStorage.userProfileLocal.foreignExchangeRateEnabled
                && $localStorage.userProfileLocal.companyCurrencySettings.allowMultiCurrency
                && $localStorage.userProfileLocal.companyCurrencySettings?.currencies?.length > 0;
        }

        vm.deleteSelectedDivs = function () {

            var confirmStr = " Dividend equivalent transaction(s) will be deleted. Continue?";
            var infoStr = "Deleting selected divdend equivalent transaction(s)...";
            var alertStr = "Successfully deleted selected dividend equivalent transaction(s)";
            if (vm.divOrDe === "DIV") {
                confirmStr = " Dividend transaction(s) will be deleted. Continue?";
                infoStr = "Deleting selected divdend transaction(s)...";
                alertStr = "Successfully deleted selected dividend transaction(s)";
            }

            $confirm({
                text: vm.selectedRows.length + confirmStr
            },
            {
                size: "sm"
            })
            .then(function () {
                vm.transactionSvc.isInitialized.initialized = false;
                var alert = {
                    type: "info",
                    message: infoStr
                }
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
                var promises = [];
                vm.selectedRows.forEach(function (row) {
                    if (vm.divOrDe === "DIV") {
                        promises.push(dividendsService.deleteDividendTransaction(row.id));
                    } else {
                        promises.push(dividendsService.deleteDivEquivalentTransaction(row.id));

                    }
                });
                $q.all(promises)
                    .then(function (results) {
                        vm.transactionSvc.isInitialized.initialized = true;
                        uiAlertsService.clearAlerts();
                        alert = {
                            type: "success",
                            message: alertStr
                        }
                        vm.reloadData();
                        uiAlertsService.addNewAlert(alert);
                    }, function (response) {
                        vm.transactionSvc.isInitialized.initialized = true;
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(response);
                    });
            });
        }

        vm.reloadData = function () {
            vm.reloadAfterDelete();
        }

        vm.reloadAfterDeleteFn = function (directiveFn) {
            vm.reloadAfterDelete = directiveFn;
        }

        vm.goToGrantDetail = function (rowEntity) {
                window.open(
                    "/em/Administration/Grants/Detail/" + rowEntity.grantType + "/" + rowEntity.awardId,
                    "_blank"
                );
        }


        vm.actionsList = [
            //{
            //    displayName: "Save",
            //    action: vm.save
            //},
            //{
            //    displayName: "Save and Exit",
            //    action: vm.saveAndExit
            //},
            {
                displayName: "DELETE SELECTED",
                action: vm.deleteSelectedDivs,
                disabled: true
            },
            {
                displayName: "EXIT",
                action: vm.exit
            }
        ];
        var dataPromise;
        if (vm.appliesTo === "Security") { // if it is security, it must be a dividend
            vm.gridOptions = {
                columnDefs: [
                    { field: "sequenceNumber", displayName: "Sequence Number", enableColumnMenu: false, cellEditableCondition: false, minWidth: 150 },
                    { field: "name", displayName: "Name", enableColumnMenu: false, cellEditableCondition: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' },
                    { field: "equityHolderCode", displayName: "Participant ID", enableColumnMenu: false, cellEditableCondition: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
                    { field: "grantType", displayName: "Grant Type", enableColumnMenu: false, cellEditableCondition: false, minWidth: 150 },
                    { field: "sharesHeld", displayName: "Shares/Units Held", enableColumnMenu: false, cellEditableCondition: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: formatNumber()},
                    { field: "totalPayment", displayName: "Cash Value", enableColumnMenu: false, cellEditableCondition: false, cellClass: 'grid-align-number-right', cellFilter: "number: 2 | suffix:(row.entity.securityCurrency || entity.securityCurrency)", type: "number", minWidth: 150, filterCellFiltered: true },
                    { field: "sharesPaid", displayName: "Div/DE Shares", enableColumnMenu: false, cellEditableCondition: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: formatNumber() },
                    { field: "vestedUnits", displayName: "Vested DE Shares", enableColumnMenu: false, cellEditableCondition: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: formatNumber() },
                    { field: "unvestedUnits", displayName: "Unvested DE Shares", enableColumnMenu: false, cellEditableCondition: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: formatNumber() },
                    { field: "cancelledShares", displayName: "Cancelled DE Shares", enableColumnMenu: false, cellEditableCondition: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: formatNumber() }
                ]
            }

        } else {
            vm.gridOptions = { // if it is not secuirty, it is grant. Then it could be dividend or deu
                columnDefs: [
                    { field: "sequenceNumber", displayName: "Sequence Number", enableColumnMenu: false, cellEditableCondition: false, minWidth: 150 },
                    { field: "name", displayName: "Name", enableColumnMenu: false, cellEditableCondition: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' },
                    { field: "equityHolderCode", displayName: "Participant ID", enableColumnMenu: false, cellEditableCondition: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
                    { field: "grantType", displayName: "Grant Type", enableColumnMenu: false, cellEditableCondition: false, minWidth: 150 },
                    { field: "awardDate", displayName: "Grant Date", enableColumnMenu: false, cellEditableCondition: false, cellFilter: "date: 'MM/dd/yyy'", cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                    { field: "awardNumber", displayName: "Grant Number", enableColumnMenu: false, cellEditableCondition: false, minWidth: 150 },
                    { field: "sharesHeld", displayName: "Shares/Units Held", enableColumnMenu: false, cellEditableCondition: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', cellFilter: formatNumber()  },
                    { field: "totalPayment", displayName: "Cash Value", enableColumnMenu: false, cellEditableCondition: false, cellClass: 'grid-align-number-right', cellFilter: "number: 2 | suffix:(row.entity.securityCurrency)", type: "number", minWidth: 150 },
                    { field: "sharesPaid", displayName: "Div/DE Shares", enableColumnMenu: false, cellEditableCondition: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: formatNumber() },
                    { field: "vestedUnits", displayName: "Vested DE Shares", enableColumnMenu: false, cellEditableCondition: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: formatNumber() },
                    { field: "unvestedUnits", displayName: "Unvested DE Shares", enableColumnMenu: false, cellEditableCondition: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: formatNumber() },
                    { field: "cancelledShares", displayName: "Cancelled DE Shares", enableColumnMenu: false, cellEditableCondition: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: formatNumber() },
                    { field: "previousResidualAmount", displayName: "Previous Residual Amount", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'number: 2 | customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', visible: false },
                    { field: "currentResidualAmount", displayName: "Current Residual Amount", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'number: 2 | customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', visible: false }
                ]
            }
        }

        function formatNumber() {
            return 'formatNumberLocale:' + vm.precision; 
        }

        vm.gridOptions.enableFiltering = true;
        if (vm.divOrDe === "DIV") {
            dataPromise = dividendsService.getDividendDetails(vm.id);
        } else {
            dataPromise = dividendsService.getDividendEquivalentDetails(vm.id);
        }

        dataPromise.then(function (result) {
            const alert = {} as IAlert;
            alert.type = "danger";
            alert.message = "Error getting information.";
            var dividend = result;
            dividend.recordDate = new Date(dividend.recordDate);
            dividend.paymentDate = new Date(dividend.paymentDate);
            //if dividend and was translated to Cash Payout, show as Cash
            if (dividend.dividendOrDividendEquivalent === vm.constants.type.dividend && dividend.paymentMethod === vm.constants.paymentMethod.cashPayout) {
                dividend.paymentMethod = vm.constants.paymentMethod.cash;
            }
            if (angular.isDefined(dividend.paymentAmountPerUnit)) {
                dividend.paymentAmountPerUnit = parseFloat(dividend.paymentAmountPerUnit.toString().match(/^-?\d+(?:\.\d{0,6})?/)[0]);//will show only upto 6 decimals
            }
            vm.dividend = dividend;
            if (angular.isDefined(vm.dividend.fmvForRecordDate)) {
                if (vm.dividend.fmvForRecordDate.toString().indexOf('.') !== -1) {
                    var decimalPart = vm.dividend.fmvForRecordDate.toString().split('.')[1].length;
                    vm.calculateDecimalPrecision = decimalPart > 6 ? 6 : decimalPart;
                }
            }
            result.transactions.forEach(function (transaction) {
                if (angular.isDefined(transaction.totalPayment)) {
                    transaction.totalPayment = parseFloat(transaction.totalPayment.toString().match(/^-?\d+(?:\.\d{0,2})?/)[0]);
                }
                transaction.isCheckboxRemoved = transaction.isProcessed;
            });
            vm.gridOptions.data = result.transactions;
            if (vm.appliesTo !== "Security" && vm.divOrDe === "DE") {
                vm.gridOptions.columnDefs.forEach((each) => {
                    if (each.displayName === "Previous Residual Amount" || each.displayName === "Current Residual Amount")
                    {
                        each.visible = vm.dividendsService.enableDividendProcessingNextgen && vm.dividend.paymentMethod == "Stock"; 
                    }
                });
            }

            var plansOptionPromise = dividendsService.getPlanList();
            plansOptionPromise.then(function (result) {
                var stockIncentivePlan = _.find(result,
                    function (plan) {
                        return plan.id === vm.dividend.stockOptionPlanId;
                    });
                vm.dividend.stockIncentivePlan = angular.isDefined(stockIncentivePlan) ? stockIncentivePlan.planName : "";
            });
            plansOptionPromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
            });
            plansOptionPromise.finally(function () {
                vm.transactionSvc.isInitialized.initialized = true;
            });

            if (vm.divOrDe === "DIV") {
                vm.transactionSvc.isInitialized.initialized = true;
            } else {
                vm.transactionSvc.isInitialized.initialized = true;

            }
        });
        dataPromise.catch(function (err) {
            if (err.status == 401) { vm.exit(); }
            else {
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
                vm.transactionSvc.isInitialized.initialized = true;
            }
        });

        $scope.$watch(function() {
                return vm.selectedRows;
            },
            function(newVal, oldVal) {
                vm.actionsList.forEach(function (action) {
                    if (action.displayName === "DELETE SELECTED") {
                        action.disabled = newVal.length === 0;
                    }
                });
            });
    }
})();