(function () {
    angular.module("admin.transactions").controller("adminTransactionsPreviewDividendController", ctrlFn);

    ctrlFn.$inject = ["dividendsService", "$stateParams", "$state", "uiAlertsService", "$scope", "$localStorage", "divConstants", "$q", "$confirm"];

    function ctrlFn(dividendsService, $stateParams, $state, uiAlertsService, $scope, $localStorage, divConstants, $q, $confirm) {

        uiAlertsService.clearAlerts();

        var vm = this;
        vm.id = Number($stateParams.id);
        vm.precision = $localStorage.userProfileLocal.deuPrecision;
        vm.dividend = {};
        vm.constants = divConstants;
        vm.loading = true;
        vm.dividendsService = dividendsService;
        vm.isSavePreview = $stateParams.isSavePreview;

        if (!$stateParams.dividend) {
            $state.go("Transactions.Dividends.Summary");
        }
        uiAlertsService.clearAlerts();
        let alert = {
            type: "warning",
            message: "Accept all changes to proceed with this action."
        }
        uiAlertsService.addNewAlert(alert);
        vm.isMulticurrencyEnabled = function () {
            return $localStorage.userProfileLocal.foreignExchangeRateEnabled
                && $localStorage.userProfileLocal.companyCurrencySettings.allowMultiCurrency
                && $localStorage.userProfileLocal.companyCurrencySettings?.currencies?.length > 0;
        }

        vm.dividend = $stateParams.dividend;
        if (vm.dividend && angular.isDefined(vm.dividend.paymentAmountPerUnit)) {
            vm.dividend.paymentAmountPerUnitStr = vm.dividend.paymentAmountPerUnit;//.toFixed(2); // need this to get rid of angular error because paymentAmountPerUnit was assigned to type="number" in the previous state
            vm.dividend.paymentAmountPerUnit = parseFloat(vm.dividend.paymentAmountPerUnitStr);
        }
        vm.selectedTransactions = [];

        if (vm.dividend && vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend) {
            if (vm.dividend.appliesTo === vm.constants.appliesTo.grant) {
                vm.gridOptions = {
                    columnDefs: [
                        { field: "name", displayName: "Name", enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' },
                        { field: "equityHolderCode", displayName: "Participant ID", enableColumnMenu: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
                        { field: "stockIncentivePlan", displayName: "Stock Incentive Plan", enableColumnMenu: false, minWidth: 150 },
                        { field: "rsTypeCode", displayName: "Grant Type", enableColumnMenu: false, minWidth: 150 },
                        { field: "awardDate", displayName: "Grant Date", enableColumnMenu: false, cellFilter: "date: 'MM/dd/yyy'", cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: "awardNumber", displayName: "Grant Number", enableColumnMenu: false, minWidth: 150 },
                        { field: "sharesHeld", displayName: "Shares/Units Held", enableColumnMenu: false, minWidth: 150, cellClass: 'grid-align-number-right', cellFilter: formatNumber(), type: "number" },
                        { field: "calcPrice", displayName: "Calculation Price", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', minWidth: 150, filterCellFiltered: true },
                        { field: "securityCurrency", displayName: "Calculation Price Currency", visible: false },
                        { field: "totalPayment", displayName: "Cash Value", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', minWidth: 150, filterCellFiltered: true },
                        { field: "securityCurrency", displayName: "Cash Value Currency", visible: false },
                        { field: "sharesPaid", displayName: "Shares Paid", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: formatNumber() }
                    ]
                }
            }
            else {
                vm.gridOptions = {
                    columnDefs: [
                        { field: "name", displayName: "Name", enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' },
                        { field: "sharesHeld", displayName: "Shares/Units Held", enableColumnMenu: false, minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: "number", type: "number" },
                        { field: "calcPrice", displayName: "Calculation Price", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', minWidth: 150, filterCellFiltered: true },
                        { field: "securityCurrency", displayName: "Calculation Price Currency", visible: false },
                        { field: "totalPayment", displayName: "Cash Value", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', minWidth: 150, filterCellFiltered: true },
                        { field: "securityCurrency", displayName: "Cash Value Currency", visible: false },
                        { field: "sharesPaid", displayName: "Shares Paid", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'number' }
                    ]
                }
            }
        }
        else if (vm.isSavePreview) {
            vm.gridOptions = {
                columnDefs: [
                    { field: "name", displayName: "Name", enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' },
                    { field: "sharesHeld", displayName: "Shares/Units Held", enableColumnMenu: false, minWidth: 150, cellClass: 'grid-align-number-right', type: "number", cellFilter: formatNumber() },
                    { field: "calcPrice", displayName: "Calculation Price", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', minWidth: 150, filterCellFiltered: true },
                    // { field: "securityCurrency", displayName: "Calculation Price Currency", visible: false },
                    { field: "totalPayment", displayName: "Cash Value", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', minWidth: 150, filterCellFiltered: true },
                    // { field: "securityCurrency", displayName: "Cash Value Currency", visible: false },
                    { field: "sharesPaid", displayName: "Shares Paid", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: formatNumber() },
                    { field: "previousResidualAmount", displayName: "Previous Residual Amount", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'number: 2 | customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', visible: vm.dividendsService.enableDividendProcessingNextgen && vm.dividendsService.enableResidualCarryForward && vm.dividend.paymentMethod === "Stock" },
                    { field: "currentResidualAmount", displayName: "To Be Residual Amount", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'number: 2 | customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', visible: vm.dividendsService.enableDividendProcessingNextgen && vm.dividendsService.enableResidualCarryForward && vm.dividend.paymentMethod === "Stock" }
                    //{ field: "unvestedUnits", displayName: "Unvested DE Shares", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header' }
                ]
            }
        }
        else {
            // for deu, putting it separately as it may be changed later
            vm.gridOptions = {
                columnDefs: [
                    { field: "name", displayName: "Name", enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' },
                    { field: "equityHolderCode", displayName: "Participant ID", enableColumnMenu: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
                    { field: "stockIncentivePlan", displayName: "Stock Incentive Plan", enableColumnMenu: false, minWidth: 150 },
                    { field: "rsTypeCode", displayName: "Grant Type", enableColumnMenu: false, minWidth: 150 },
                    { field: "awardDate", displayName: "Grant Date", enableColumnMenu: false, cellFilter: "date: 'MM/dd/yyy'", cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                    { field: "awardNumber", displayName: "Grant Number", enableColumnMenu: false, minWidth: 150 },
                    { field: "calcPrice", displayName: "Calculation Price", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', minWidth: 150, filterCellFiltered: true },
                    { field: "securityCurrency", displayName: "Calculation Price Currency", visible: false },
                    { field: "sharesHeld", displayName: "Shares/Units Held", enableColumnMenu: false, minWidth: 150, cellClass: 'grid-align-number-right', type: "number", cellFilter: formatNumber() },
                    { field: "totalPayment", displayName: "Cash Value", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', minWidth: 150, filterCellFiltered: true },
                    { field: "securityCurrency", displayName: "Cash Value Currency", visible: false },
                    { field: "sharesPaid", displayName: "Div/DE Shares", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: formatNumber() },
                    { field: "previousResidualAmount", displayName: "Previous Residual Amount", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'number: 2 | customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', visible: vm.dividendsService.enableDividendProcessingNextgen && vm.dividendsService.enableResidualCarryForward && vm.dividend.paymentMethod === "Stock" },
                    { field: "currentResidualAmount", displayName: "Current Residual Amount", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'number: 2 | customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', visible: vm.dividendsService.enableDividendProcessingNextgen && vm.dividendsService.enableResidualCarryForward && vm.dividend.paymentMethod === "Stock" }
                    //{ field: "unvestedUnits", displayName: "Unvested DE Shares", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header' }
                ]
            }
        }

        const columnDefs = vm.gridOptions.columnDefs as uiGrid.IColumnDef[];
        // When multi-currency is off, take out related columns.
        if (!vm.isMulticurrencyEnabled()) {
            ['securityCurrency'].forEach(c => {
                var indices = columnDefs.map((e, i) => e.field === c ? i : -1).filter(Number)
                for (var i = indices.length - 1; i >= 0; i--) {
                    if (indices[i] >= 0)
                        columnDefs.splice(indices[i], 1);
                }
            });
        }

        vm.maskingRestrictions = $localStorage.userProfileLocal.maskingRestrictions;
        if (this.maskingRestrictions.includes('g_Name') || this.maskingRestrictions.includes('f_OWNER NAME') || this.maskingRestrictions.includes('f_FIRST NAME') || this.maskingRestrictions.includes('f_MIDDLE NAME') || this.maskingRestrictions.includes('f_LAST NAME')) {
            const index = columnDefs.findIndex(x => x.field === 'name');
            if (index >= 0) columnDefs.splice(index, 1);
        }
        if (this.maskingRestrictions.includes('f_PARTICIPANT ID')) {
            const index = columnDefs.findIndex(x => x.field === 'equityHolderCode');
            if (index >= 0) columnDefs.splice(index, 1);
        }

        if (vm.dividend) {
            var previewPromise;
            let dividendPayload = JSON.parse(JSON.stringify(vm.dividend)); // Created a shallow copy for payload, to remove properties which is not required for api call
            delete dividendPayload.allPlanHolder; // removed, allPlanHolder is not required for api call
            if (vm.isSavePreview) {
                if (vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend) {
                    previewPromise = vm.dividendsService.getDividendDetails(vm.id);
                } else {
                    previewPromise = vm.dividendsService.getDividendEquivalentDetails(vm.id);
                }

                previewPromise.then(function (result) {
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
                        dividend.paymentAmountPerUnit = parseFloat(dividend.paymentAmountPerUnit);
                    }
                    vm.dividend = dividend;
                    if (angular.isDefined(vm.dividend.fmvForRecordDate)) {
                        if (vm.dividend.fmvForRecordDate.toString().indexOf('.') !== -1) {
                            vm.calculateDecimalPrecision = vm.dividend.fmvForRecordDate.toString().split('.')[1].length;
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
                            if (each.displayName === "Previous Residual Amount" || each.displayName === "Current Residual Amount") {
                                each.visible = vm.dividendsService.enableDividendProcessingNextgen && vm.dividendsService.enableResidualCarryForward && vm.dividend.paymentMethod == "Stock";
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

                    result.transactions.forEach(function (transaction) {

                        //total div/de to be processed
                        vm.dividend.totalDivDetoBeProcesseed = result.transactions.length;
                        //get total shares held
                        var totalSharesHeld = _.reduce(result.transactions, function (a, b) { return a + b.sharesHeld; }, 0);
                        vm.dividend.totalSharesHeld = vm.dividend.paymentMethod === vm.constants.paymentMethod.cash || vm.dividend.paymentMethod === vm.constants.paymentMethod.cashPayout
                            ? parseFloat(totalSharesHeld).toFixed(4)
                            : totalSharesHeld;

                        var totalCashValue = _.reduce(result.transactions, function (a, b) { return a + b.totalPayment; }, 0);
                        vm.dividend.totalCashValue = parseFloat(totalCashValue).toFixed(2);

                        vm.dividend.totalDivDeSharesOrUnits = 0;
                        if (vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend) {
                            vm.dividend.totalDivDeSharesOrUnits = _.reduce(result.transactions, function (a, b) { return a + b.sharesPaid; }, 0);
                        } else {
                            vm.dividend.totalDivDeSharesOrUnits = _.reduce(result.transactions, function (a, b) { return a + b.sharesPaid; }, 0);
                        }
                        vm.dividend.totalDivDeSharesOrUnits = parseFloat(vm.dividend.totalDivDeSharesOrUnits).toFixed(vm.precision);
                    });
                    vm.loading = false;

                });

                previewPromise.catch(function (err) {
                    if (err.status == 401) { vm.exit(); }
                    else {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert(alert);
                        vm.transactionSvc.isInitialized.initialized = true;
                    }
                });
            }
            else {
                if (vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend) {
                    previewPromise = vm.dividendsService.getDividendPreview(dividendPayload);
                } else {
                    previewPromise = vm.dividendsService.getDividendEquivalentsPreview(dividendPayload);
                }

                previewPromise.then(function (result) {
                    result.data.forEach(function (transaction) {

                        var stockIncentivePlan = _.find(vm.dividend.allPlanHolder,
                            function (plan) {
                                return plan.id === transaction.stockOptionPlanId;
                            });
                        transaction.stockIncentivePlan = angular.isDefined(stockIncentivePlan) ? stockIncentivePlan.planName : "";


                        //total div/de to be processed
                        vm.dividend.totalDivDetoBeProcesseed = result.data.length;
                        //get total shares held
                        var totalSharesHeld = _.reduce(result.data, function (a, b) { return a + b.sharesHeld; }, 0);
                        vm.dividend.totalSharesHeld = vm.dividend.paymentMethod === vm.constants.paymentMethod.cash || vm.dividend.paymentMethod === vm.constants.paymentMethod.cashPayout
                            ? parseFloat(totalSharesHeld).toFixed(4)
                            : totalSharesHeld;

                        var totalCashValue = _.reduce(result.data, function (a, b) { return a + b.totalPayment; }, 0);
                        vm.dividend.totalCashValue = parseFloat(totalCashValue).toFixed(2);

                        vm.dividend.totalDivDeSharesOrUnits = 0;
                        if (vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend) {
                            vm.dividend.totalDivDeSharesOrUnits = _.reduce(result.data, function (a, b) { return a + b.sharesPaid; }, 0);
                        } else {
                            vm.dividend.totalDivDeSharesOrUnits = _.reduce(result.data, function (a, b) { return a + b.sharesPaid; }, 0);
                        }
                        vm.dividend.totalDivDeSharesOrUnits = parseFloat(vm.dividend.totalDivDeSharesOrUnits).toFixed(vm.precision);
                    });
                    vm.gridOptions.data = result.data;
                    vm.loading = false;
                });
            }
        }
        vm.getLinkUrl = function () {
            if (vm.isSavePreview) 
                return $state.href("Transactions.Dividends.Preview");
            else
                return $state.href("Transactions.Dividends.Summary");
          
        }
        vm.reloadData = function () {
            vm.reloadAfterDelete();
        }

        vm.reloadAfterDeleteFn = function (directiveFn) {
            vm.reloadAfterDelete = directiveFn;
        }
        vm.deleteSelected = function () {
            $confirm({
                text: vm.selectedTransactions.length +
                    " " + vm.dividend.dividendOrDividendEquivalent.toLowerCase() + "(s) preview will be deleted. Continue?"
            },
                {
                    size: "sm"
                })
                .then(function () {
                    let alert = {
                        type: "info",
                        message: "Deleting selected " + vm.dividend.dividendOrDividendEquivalent.toLowerCase() + "(s) preview."
                    }
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);
                    let promises = [];
                    vm.selectedTransactions.forEach(function (row) {
                       let isDeu = vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividendEquivalent;
                        let promise;
                        promise = dividendsService.deletePreviewDividendAndDeu(row.id, isDeu);
                        promises.push(promise);
                    });
                    $q.all(promises)
                        .then(function () {
                            uiAlertsService.clearAlerts();
                            alert = {
                                type: "success",
                                message: "Successfully delete selected " + vm.dividend.dividendOrDividendEquivalent.toLowerCase() + "(s) preview."
                            }
                            vm.reloadData();
                            uiAlertsService.addNewAlert(alert);
                        }, function (response) {
                            uiAlertsService.clearAlerts();
                            uiAlertsService.createErrorAlert(response);
                        });
                });
        }
       
        vm.exit = function () {
            $state.go("Transactions.Dividends");
        }

        vm.savePreview = function () {
            vm.processDividends(true)
        }

        vm.processDividends = function (savePreview: boolean = null) {
            vm.loading = true;
            vm.dividend.transactions = vm.selectedTransactions;
            vm.dividend.isSavePreview = savePreview;
            var processPromise;
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            if (vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend) {
                processPromise = vm.dividendsService.processDividend(vm.dividend);
            } else {
                processPromise = vm.dividendsService.processDividendEquivalent(vm.dividend);
            }
            processPromise.then(function () {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavedAlert();

                if (savePreview) {
                    $state.go("Transactions.Dividends.Preview", { successfulPreviewCreate: true, identifierName: vm.dividend.identifier });
                } else {
                    $state.go("Transactions.Dividends.Summary", { successfulCreate: true, identifierName: vm.dividend.identifier });
                }

            });
            processPromise.catch(function (response) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(response);
            });
            processPromise.finally(function () {
                vm.loading = false;
            });
        }

        vm.dirFunctionExporter = {};

        vm.exportSelected = function () {
            vm.dirFunctionExporter.exportSelected();
        }

        if (vm.isSavePreview) {
            vm.actionsList = [
                {
                    displayName: "Generate Preview Report",
                    disabled: true
                },
                {
                    displayName: "Process All",
                    disabled: true
                },
                {
                    displayName: "Delete Selected",
                    action: vm.deleteSelected,
                    disabled: () => !vm.selectedTransactions?.length,
                    safeForReadOnly: false
                },
                {
                    displayName: "Exit",
                    action: vm.exit
                }
            ];
        }
        else {
            vm.actionsList = [
                {
                    displayName: "Save Preview",
                    action: vm.savePreview,
                    disabled: true
                },
                {
                    displayName: "Generate Preview Report",
                    disabled: true
                },
                {
                    displayName: "Process Selected",
                    action: vm.processDividends,
                    disabled: true
                },
                {
                    displayName: "Export Selected",
                    action: vm.exportSelected,
                    disabled: true
                },
                {
                    displayName: "Exit without Saving",
                    action: vm.exit
                }
            ];
        }

        vm.goToGrantDetail = function(rowEntity) {
            window.open(
                "/em/Administration/Grants/Detail/" + rowEntity.rsTypeCode + "/" + rowEntity.awardId,
                "_blank"
            );
        }


        function formatNumber() {
            return 'formatNumberLocale:' + vm.precision;
        }

        $scope.$watch(function() {
            return vm.selectedTransactions;
        },
            function(newVal, oldVal) {
                vm.actionsList.forEach(function(action) {
                    if (action.displayName === "PROCESS SELECTED" || action.displayName === "EXPORT SELECTED" || action.displayName === "SAVE PREVIEW" || action.displayName === "GENERATE PREVIEW REPORT") {
                        action.disabled = newVal.length === 0;
                    }
                });
            });
    }
})();