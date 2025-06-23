(function () {
    angular.module("admin.transactions").controller("adminTransactionsPreviewDividendController", ctrlFn);

    ctrlFn.$inject = ["dividendsService", "$stateParams", "$state", "uiAlertsService", "$scope", "$localStorage", "divConstants", "$q", "$confirm", "$uibModal", "$timeout"];

    function ctrlFn(dividendsService, $stateParams, $state, uiAlertsService, $scope, $localStorage, divConstants, $q, $confirm, $uibModal, $timeout) {

        uiAlertsService.clearAlerts();

        var vm = this;
        vm.id = Number($stateParams.id);
        vm.precision = $localStorage.userProfileLocal.deuPrecision;
        vm.dividend = {};
        vm.updatedDividend = {};
        vm.constants = divConstants;
        vm.loading = true;
        vm.dividendsService = dividendsService;
        vm.isSavePreview = $stateParams.isSavePreview;
        vm.previewDetailPayload = vm.dividend;
        vm.isDiscrepency = false;
        vm.calcPriceExists = false;

        if (!$stateParams.dividend) {
            $state.go("Transactions.Dividends.Summary");
        }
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
        vm.discrepencyHighlightTemplate = function (field, isSuffix) {
            let template;
            let suffix = isSuffix ? " {{row.entity.securityCurrency}}" : "";

            if (vm.isSavePreview) {
                template = '<div ng-if="row.entity.updatedDividend != null" ng-class="{ \'transaction-grid-column-highlight\': row.entity.updatedDividend.'
                    + field + '!=null && row.entity.' + field + ' != row.entity.updatedDividend.' + field + ' }" class="ui-grid-cell-contents"><p>{{ row.entity.updatedDividend.'
                    + field + '}}' + suffix + ' <i ng-class="{ \'fa fa-info-circle transaction-grid-column-highlight\': row.entity.' + field + '&& row.entity.updatedDividend.'
                    + field + '!=null && row.entity.' + field + '!= row.entity.updatedDividend.'
                    + field + ' }"</i></i></p></div><div ng-if="row.entity.updatedDividend == null" class="ui-grid-cell-contents"><p>{{ row.entity.'
                    + field + '}}' + suffix + '</p></div>'
            }
            return template;
        }

        if (vm.dividend && vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend) {
            if (vm.dividend.appliesTo === vm.constants.appliesTo.grant) {
                vm.gridOptions = {
                    columnDefs: [
                        { field: "name", displayName: "Name", enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' },
                        { field: "equityHolderCode", displayName: "Participant ID", enableColumnMenu: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
                        {
                            field: "stockIncentivePlan", displayName: "Stock Incentive Plan", enableColumnMenu: false, minWidth: 150, cellTemplate: vm.discrepencyHighlightTemplate("stockIncentivePlan", false)
                        },
                        { field: "rsTypeCode", displayName: "Grant Type", enableColumnMenu: false, minWidth: 150 },
                        { field: "awardDate", displayName: "Grant Date", enableColumnMenu: false, cellFilter: "date: 'MM/dd/yyy'", cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150, cellTemplate: vm.discrepencyHighlightTemplate("awardDate", false) },
                        { field: "awardNumber", displayName: "Grant Number", enableColumnMenu: false, minWidth: 150, cellTemplate: vm.discrepencyHighlightTemplate("awardNumber", false) },
                        { field: "sharesHeld", displayName: "Shares/Units Held", enableColumnMenu: false, minWidth: 150, cellClass: 'grid-align-number-right', cellFilter: formatNumber(), type: "number", cellTemplate: vm.discrepencyHighlightTemplate("sharesHeld", false) },
                        { field: "calcPrice", displayName: "Calculation Price", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', minWidth: 150, filterCellFiltered: true },
                        { field: "securityCurrency", displayName: "Calculation Price Currency", visible: false },
                        { field: "totalPayment", displayName: "Cash Value", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', minWidth: 150, filterCellFiltered: true, cellTemplate: vm.discrepencyHighlightTemplate("totalPayment", true) },
                        { field: "securityCurrency", displayName: "Cash Value Currency", visible: false },
                        {
                            field: "sharesPaid", displayName: "Shares Paid", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: formatNumber(),
                            cellTemplate: vm.discrepencyHighlightTemplate("sharesPaid", false)
                        }
                    ]
                }
            }
            else {
                vm.gridOptions = {
                    columnDefs: [
                        { field: "name", displayName: "Name", enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' },
                        { field: "sharesHeld", displayName: "Shares/Units Held", enableColumnMenu: false, minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: "number", type: "number", cellTemplate: vm.discrepencyHighlightTemplate("sharesHeld", false) },
                        { field: "calcPrice", displayName: "Calculation Price", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', minWidth: 150, filterCellFiltered: true },
                        { field: "securityCurrency", displayName: "Calculation Price Currency", visible: false },
                        { field: "totalPayment", displayName: "Cash Value", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', minWidth: 150, filterCellFiltered: true, cellTemplate: vm.discrepencyHighlightTemplate("totalPayment", true) },
                        { field: "securityCurrency", displayName: "Cash Value Currency", visible: false },
                        {
                            field: "sharesPaid", displayName: "Shares Paid", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'number',
                            cellTemplate: vm.discrepencyHighlightTemplate("sharesPaid", false)

                        }
                    ]
                }
            }
        }
        else {
            // for deu, putting it separately as it may be changed later
            vm.gridOptions = {
                columnDefs: [
                    { field: "name", displayName: "Name", enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' },
                    { field: "equityHolderCode", displayName: "Participant ID", enableColumnMenu: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
                    { field: "stockIncentivePlan", displayName: "Stock Incentive Plan", enableColumnMenu: false, minWidth: 150, cellTemplate: vm.discrepencyHighlightTemplate("stockIncentivePlan", false) },
                    { field: "rsTypeCode", displayName: "Grant Type", enableColumnMenu: false, minWidth: 150 },
                    { field: "awardDate", displayName: "Grant Date", enableColumnMenu: false, cellFilter: "date: 'MM/dd/yyy'", cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150, cellTemplate: vm.discrepencyHighlightTemplate("awardDate", false) },
                    { field: "awardNumber", displayName: "Grant Number", enableColumnMenu: false, minWidth: 150, cellTemplate: vm.discrepencyHighlightTemplate("awardNumber", false) },
                    { field: "calcPrice", displayName: "Calculation Price", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', minWidth: 150, filterCellFiltered: true },
                    { field: "securityCurrency", displayName: "Calculation Price Currency", visible: false },
                    { field: "sharesHeld", displayName: "Shares/Units Held", enableColumnMenu: false, minWidth: 150, cellClass: 'grid-align-number-right', type: "number", cellFilter: formatNumber(), cellTemplate: vm.discrepencyHighlightTemplate("sharesHeld", false) },
                    { field: "totalPayment", displayName: "Cash Value", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', minWidth: 150, filterCellFiltered: true, cellTemplate: vm.discrepencyHighlightTemplate("totalPayment", true) },
                    { field: "securityCurrency", displayName: "Cash Value Currency", visible: false },
                    {
                        field: "sharesPaid", displayName: "Div/DE Shares", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: formatNumber(),
                        cellTemplate: vm.discrepencyHighlightTemplate("sharesPaid", false)
                    },
                    ...(vm.dividendsService.enableDividendProcessingNextgen && vm.dividendsService.enableResidualCarryForward && vm.dividend.paymentMethod && vm.dividend.paymentMethod === "Stock" ? [{ field: "previousResidualAmount", displayName: "Previous Residual Amount", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'number: 2 | customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', cellTemplate: vm.discrepencyHighlightTemplate("previousResidualAmount", true) }] :[]),
                    ...(vm.dividendsService.enableDividendProcessingNextgen && vm.dividendsService.enableResidualCarryForward && vm.dividend.paymentMethod && vm.dividend.paymentMethod === "Stock" ? [{ field: "currentResidualAmount", displayName: "Current Residual Amount", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'number: 2 | customCurrency | suffix:(row.entity.securityCurrency || entity.securityCurrency)', cellTemplate: vm.discrepencyHighlightTemplate("currentResidualAmount", true) }] : [])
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
                    previewPromise = vm.dividendsService.getDividendDetails(vm.id, true);
                } else {
                    previewPromise = vm.dividendsService.getDividendEquivalentDetails(vm.id, true);
                }

                previewPromise.then(function (result) {
                    const alert = {} as IAlert;
                    alert.type = "danger";
                    alert.message = "Error getting information.";
                    var dividend = result;
                    dividend.recordDate = new Date(dividend.recordDate);
                    dividend.paymentDate = new Date(dividend.paymentDate);
                    vm.previewDetailPayload.recordDate = dividend.recordDate;
                    vm.previewDetailPayload.paymentDate = dividend.paymentDate;
                    //if dividend and was translated to Cash Payout, show as Cash
                    if (dividend.dividendOrDividendEquivalent === vm.constants.type.dividend && dividend.paymentMethod === vm.constants.paymentMethod.cashPayout) {
                        dividend.paymentMethod = vm.constants.paymentMethod.cash;
                    }

                    if (angular.isDefined(dividend.paymentAmountPerUnit)) {
                        dividend.paymentAmountPerUnitStr = dividend.paymentAmountPerUnit;//.toFixed(2); // need this to get rid of angular error because paymentAmountPerUnit was assigned to type="number" in the previous state
                        dividend.paymentAmountPerUnit = parseFloat(vm.dividend.paymentAmountPerUnitStr);
                    }
                    vm.dividend = dividend;
                    if (angular.isDefined(vm.dividend.fmvForRecordDate)) {
                        if (vm.dividend.fmvForRecordDate.toString().indexOf('.') !== -1) {
                            vm.calculateDecimalPrecision = vm.dividend.fmvForRecordDate.toString().split('.')[1].length;
                        }
                    }
                    vm.previewDetailPayload.paymentMethod = dividend.paymentMethod;
                    vm.previewDetailPayload.paymentAmountPerUnitStr = dividend.paymentAmountPerUnitStr;
                    vm.previewDetailPayload.paymentAmountPerUnit = dividend.paymentAmountPerUnit;
                    vm.previewDetailPayload.fmvForRecordDate = vm.dividend.fmvForRecordDate;
                    vm.previewDetailPayload.grantType = vm.dividend.restrictedStockTypeCode;
                    vm.previewDetailPayload.securityCurrency = vm.dividend.securityCurrency;
                    vm.previewDetailPayload.dividendOrDividendEquivalent = vm.dividend.dividendOrDividendEquivalent;
                    vm.previewDetailPayload.Id = vm.dividend.id;
                    vm.previewDetailPayload.dividendRoundingRule = vm.dividend.dividendRoundingRule;
                    if (dividend.dividendOrDividendEquivalent === vm.constants.type.dividend && vm.dividend.dividendRate) {
                        vm.previewDetailPayload.dividendRate = vm.dividend.dividendRate;
                        vm.previewDetailPayload.paymentAmountPerUnit = vm.dividend.dividendRate;
                        vm.previewDetailPayload.calculationMethod = "Rate";
                    }
                    if (dividend.paymentMethod === vm.constants.paymentMethod.stock) {
                        vm.previewDetailPayload.taxableCompFMV = vm.dividend.taxableCompFMV;
                    }
                    result.transactions.forEach(function (transaction) {
                        if (angular.isDefined(transaction.totalPayment)) {
                            transaction.totalPayment = parseFloat(transaction.totalPayment.toString().match(/^-?\d+(?:\.\d{0,2})?/)[0]);
                        }
                        transaction.isCheckboxRemoved = transaction.isProcessed;
                        if (dividend.paymentMethod !== vm.constants.paymentMethod.stock) {
                            transaction.sharesPaid = 0;
                        }
                        if (!transaction.calcPrice) {
                            transaction.calcPrice = 0;
                        }
                        else {
                            vm.calcPriceExists = true;
                        }
                    });
                    vm.gridOptions.data = result.transactions;

                    if (dividend.dividendOrDividendEquivalent === vm.constants.type.dividend && vm.calcPriceExists) {
                        vm.previewDetailPayload.calculationPrice = "FMVForPurchaseDate";
                    }

                    if (vm.appliesTo !== "Security" && vm.divOrDe === "DE") {
                        vm.gridOptions.columnDefs.forEach((each) => {
                            if (each.displayName === "Previous Residual Amount" || each.displayName === "Current Residual Amount") {
                                each.visible = vm.dividendsService.enableDividendProcessingNextgen && vm.dividendsService.enableResidualCarryForward && vm.dividend.paymentMethod == "Stock";
                            }
                        });
                    }


                    var securitiesOptionPromise = dividendsService.getSecurityList();
                    var plansOptionPromise = dividendsService.getPlanList();
                    plansOptionPromise.then(function (resultPlan) {
                        vm.dividend.allPlanHolder = resultPlan; // holds all the plans to the preview screen, so no need to query the plans again

                        var stockIncentivePlan = _.find(resultPlan,
                            function (plan) {
                                return plan.id === vm.dividend.stockOptionPlanId;
                            });
                        vm.dividend.stockIncentivePlan = angular.isDefined(stockIncentivePlan) ? stockIncentivePlan.planName : "";
                        result.transactions.forEach(function (transaction) {

                            var stockIncentivePlan = _.find(vm.dividend.allPlanHolder,
                                function (plan) {
                                    return plan.id === transaction.stockOptionPlanId;
                                });
                            transaction.stockIncentivePlan = angular.isDefined(stockIncentivePlan) ? stockIncentivePlan.planName : "";

                        });
                    });
                    plansOptionPromise.catch(function (err) {
                        uiAlertsService.clearAlerts();
                        let alert = {
                            type: "error",
                            message: "Something went wrong."
                        }
                        uiAlertsService.addNewAlert(alert);
                    });

                    securitiesOptionPromise.then(function (result) {
                        var security = _.find(result,
                            function (security) {
                                return security.id === vm.dividend.securityId;
                            });
                        vm.dividend.securityName = angular.isDefined(security) ? security.securityName : "";
                    });

                    securitiesOptionPromise.catch(function (err) {
                        uiAlertsService.clearAlerts();
                        let alert = {
                            type: "error",
                            message: "Something went wrong."
                        }
                        uiAlertsService.addNewAlert(alert);
                    });

                    vm.previewDetailPayload.stockIncentivePlan = vm.dividend.stockIncentivePlan;
                    if (vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend && vm.dividend.appliesTo === vm.constants.appliesTo.security) {
                        vm.previewDetailPayload.securityId = vm.dividend.securityId;
                        vm.previewDetailPayload.securityName = vm.dividend.securityName;
                    }
                    vm.previewDetailPayload.appliesTo = vm.dividend.appliesTo;
                    vm.previewDetailPayload.calculatebothunvestedandvested = vm.dividend.calculatebothunvestedandvested;
                    vm.previewDetailPayload.calculatecashdivequivonvestedonly = vm.dividend.calculatecashdivequivonvestedonly;
                    vm.previewDetailPayload.grantType = vm.dividend.grantType;
                    vm.previewDetailPayload.rsTypeCode = vm.dividend.grantType;

                    vm.updateddividendPayload = vm.previewDetailPayload;
                    vm.updateddividendPayload.isPreviewDetail = true;

                    let updateddividendPayload = JSON.parse(JSON.stringify(vm.updateddividendPayload)); // Created a shallow copy for payload, to remove properties which is not required for api call


                    if (vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend) {
                        var updatedPreviewPromise = vm.dividendsService.getDividendPreview(updateddividendPayload);
                    } else {
                        var updatedPreviewPromise = vm.dividendsService.getDividendEquivalentsPreview(updateddividendPayload);
                    }
                    updatedPreviewPromise.then(function (result) {
                        result.data.forEach(function (transaction) {

                            //total div/de to be processed
                            vm.dividend.totalDivDetoBeProcesseed = result.data.length;

                            if (angular.isDefined(transaction.totalPayment)) {
                                transaction.totalPayment = parseFloat(transaction.totalPayment.toString().match(/^-?\d+(?:\.\d{0,2})?/)[0]);
                            }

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
                        vm.updatedDividend = result.data;
                        plansOptionPromise.then(function (resultPlan) {
                            vm.dividend.allPlanHolder = resultPlan; // holds all the plans to the preview screen, so no need to query the plans again

                            var stockIncentivePlan = _.find(resultPlan,
                                function (plan) {
                                    return plan.id === vm.updatedDividend.stockOptionPlanId;
                                });
                            vm.updatedDividend.forEach(function (item) {

                                var stockIncentivePlan = _.find(vm.dividend.allPlanHolder,
                                    function (plan) {
                                        return plan.id === item.stockOptionPlanId;
                                    });
                                item.stockIncentivePlan = angular.isDefined(stockIncentivePlan) ? stockIncentivePlan.planName : "";

                            });

                            vm.gridOptions.data.forEach(function (item) {
                                item.isCheckboxRemoved = item.hideCheckbox;
                                let updatedDividend = null;
                                if ((vm.dividend && vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend && vm.dividend.appliesTo === vm.constants.appliesTo.grant)
                                    || vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividendEquivalent) {
                                    updatedDividend = vm.updatedDividend.find(o => o.awardId === item.awardId);
                                }
                                else if (vm.dividend && vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend && vm.dividend.appliesTo === vm.constants.appliesTo.security) {
                                    updatedDividend = vm.updatedDividend.find(o => o.equityHolderId === item.equityHolderId);
                                }
                                if (updatedDividend != null && (item.stockIncentivePlan != updatedDividend.stockIncentivePlan || item.awardDate != updatedDividend.awardDate
                                    || item.awardNumber != updatedDividend.awardNumber || item.sharesHeld != updatedDividend.sharesHeld
                                    || item.totalPayment != updatedDividend.totalPayment || item.sharesPaid != updatedDividend.sharesPaid ||
                                    ((item.previousResidualAmount || item.currentResidualAmount) && (item.previousResidualAmount != updatedDividend.previousResidualAmount
                                        || item.currentResidualAmount != updatedDividend.currentResidualAmount)))) {
                                    vm.isDiscrepency = true;
                                }
                                item.paymentMethod = vm.dividend.paymentMethod;
                                item.updatedDividend = updatedDividend;
                                if (vm.isDiscrepency) {
                                    uiAlertsService.clearAlerts();
                                    let alert = {
                                        type: "warning",
                                        message: "Accept all changes to proceed with this action."
                                    }
                                    uiAlertsService.addNewAlert(alert);
                                }
                            });
                        });
                        vm.loading = false;
                    });

                    updatedPreviewPromise.catch(function (err) {
                        if (err.status == 401) { vm.exit(); }
                        else {
                            uiAlertsService.clearAlerts();
                            let alert = {
                                type: "error",
                                message: "Something went wrong."
                            }
                            uiAlertsService.addNewAlert(alert);
                            vm.transactionSvc.isInitialized.initialized = true;
                        }
                    });
                });

                previewPromise.catch(function (err) {
                    if (err.status == 401) { vm.exit(); }
                    else {
                        uiAlertsService.clearAlerts();
                        let alert = {
                            type: "error",
                            message: "Something went wrong."
                        }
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
            $state.reload();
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
                            uiAlertsService.addNewAlert(alert);
                            $timeout(function () {
                                vm.reloadData();
                            }, 500);
                        }, function (response) {
                            uiAlertsService.clearAlerts();
                            uiAlertsService.createErrorAlert(response);
                        });
                });
        }

        vm.exit = function () {
            $state.go("Transactions.Dividends");
        }

        vm.exitPreview = function () {
            $state.go("Transactions.Dividends.Preview");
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

        vm.processAll = function (savePreview: boolean = null) {
            vm.loading = true;
            vm.dividend.transactions = vm.selectedTransactions.map(function (item) {
                return item.updatedDividend;
            });

            if (vm.updatedDividend.TaxableCompFMV)
                vm.dividend.TaxableCompFMV = vm.updatedDividend.TaxableCompFMV;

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
                let promise;

                if (vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend) {
                    promise = vm.dividendsService.deleteDividend(vm.id);
                } else if (vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividendEquivalent) {
                    promise = vm.dividendsService.deleteDividendEquivalent(vm.id);
                }

                promise.then(function () {
                    $state.go("Transactions.Dividends.Summary", { successfulCreate: true, identifierName: vm.dividend.identifier });
                }, function (response) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(response);
                });
            });
            processPromise.catch(function (response) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(response);
            });
            processPromise.finally(function () {
                vm.loading = false;
            });
        }
        vm.exportAll = function () {
            vm.dirFunctionExporter.exportSelected("all");
        }
        vm.dirFunctionExporter = {};

        vm.exportSelected = function () {
            vm.dirFunctionExporter.exportSelected();
        }

        vm.acceptAll = function () {
            uiAlertsService.clearAlerts();
            vm.gridOptions.data.forEach(function (item) {
                let updatedDividend = null;
                if ((vm.dividend && vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend && vm.dividend.appliesTo === vm.constants.appliesTo.grant)
                    || vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividendEquivalent) {
                    updatedDividend = vm.updatedDividend.find(o => o.awardId === item.awardId);
                }
                else if (vm.dividend && vm.dividend.dividendOrDividendEquivalent === vm.constants.type.dividend && vm.dividend.appliesTo === vm.constants.appliesTo.security) {
                    updatedDividend = vm.updatedDividend.find(o => o.equityHolderId === item.equityHolderId);
                }
                if (updatedDividend != null) {
                    item.stockIncentivePlan = updatedDividend.stockIncentivePlan;
                    item.awardDate = updatedDividend.awardDate;
                    item.awardNumber = updatedDividend.awardNumber;
                    item.sharesHeld = updatedDividend.sharesHeld;
                    item.totalPayment = updatedDividend.totalPayment;
                    item.sharesPaid = updatedDividend.sharesPaid;
                    if (item.previousResidualAmount !=null || item.currentResidualAmount != null) {
                        item.previousResidualAmount = updatedDividend.previousResidualAmount;
                        item.currentResidualAmount = updatedDividend.currentResidualAmount;
                    }
                }
            });
            vm.isDiscrepency = false;
        }

        if (vm.isSavePreview) {
            vm.actionsList = [
                {
                    displayName: "Generate Preview Report",
                    action: vm.exportAll,
                    hide: (!vm.dividendsService.enableDividendProcessingNextgen || !vm.dividendsService.enableResidualCarryForward)
                },
                {
                    displayName: "Process All",
                    disabled: () => (vm.isDiscrepency || vm.selectedTransactions?.length != vm.dividend.totalDivDetoBeProcesseed),
                    action: vm.processAll
                },
                {
                    displayName: "Delete Selected",
                    action: vm.deleteSelected,
                    disabled: () => !vm.selectedTransactions?.length,
                    safeForReadOnly: false
                },
                {
                    displayName: "Accept All",
                    action: vm.acceptAll,
                    hide: () => !vm.isDiscrepency
                },
                {
                    displayName: "Exit",
                    action: vm.exitPreview
                }
            ];
        }
        else {
            vm.actionsList = [
                {
                    displayName: "Process Selected",
                    action: vm.processDividends,
                    disabled: true
                },
                {
                    displayName: "Save Preview",
                    action: vm.savePreview,
                    disabled: true,
                    hide: (!vm.dividendsService.enableDividendProcessingNextgen || !vm.dividendsService.enableResidualCarryForward)
                },
                {
                    displayName: "Generate Preview Report",
                    action: vm.exportAll,
                    hide: (!vm.dividendsService.enableDividendProcessingNextgen || !vm.dividendsService.enableResidualCarryForward)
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

        vm.goToGrantDetail = function (rowEntity) {
            window.open(
                "/em/Administration/Grants/Detail/" + rowEntity.rsTypeCode + "/" + rowEntity.awardId,
                "_blank"
            );
        }

        vm.discrepencyModal = function (rowEntity) {
            if (vm.isDiscrepency) {
                $uibModal.open({
                    templateUrl: "/em/Areas/Administration/Angular/Transactions/Dividends/admin.transactions.ctrl.dividendPreviewDiscrepancy.html",
                    controller: "adminTransactionsDividendPreviewDiscrepancyController",
                    controllerAs: "ctrl",
                    size: "medium",
                    backdrop: "static",
                    resolve: {
                        preview: function () {
                            return rowEntity;
                        },
                    }
                });
            }
        }

        function formatNumber() {
            return 'formatNumberLocale:' + vm.precision;
        }

        $scope.$watch(function () {
            return vm.selectedTransactions;
        },
            function (newVal, oldVal) {
                vm.actionsList.forEach(function (action) {
                    if (action.displayName === "PROCESS SELECTED" || action.displayName === "EXPORT SELECTED" || action.displayName === "SAVE PREVIEW") {
                        action.disabled = newVal.length === 0;
                    }
                });
            });
    }
})();