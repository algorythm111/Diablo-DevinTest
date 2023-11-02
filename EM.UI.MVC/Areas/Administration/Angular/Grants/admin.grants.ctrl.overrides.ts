(function () {
    angular.module('admin.grants').controller('adminGrantsOverridesController', ctrlFn);

    ctrlFn.$inject = ["grantService", "grantValidationService", "$scope", "uiAlertsService", "validationService", "uiGridConstants", "$localStorage"];
    function ctrlFn(grantService: GrantService, grantValidationService, $scope, uiAlertsService: uic.UiAlertsService, validationService: ValidationService, uiGridConstants: uiGrid.IUiGridConstants, $localStorage: LocalStorageService) {
        var me = this;
        me.grantService = grantService;

        // accordion controls
        me.expSection = { open: true };
        me.frSection = { open: true };
        me.fvoSection = { open: true };
        me.RSFVSection = { open: true };
        me.spoSection = { open: true };
        me.grantDetailSection = { open: true };
        me.toggleAllText = "Collapse All";
        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        me.toggleAll = function () {
            if (me.toggleAllText === "Collapse All") {
                me.expSection.open = me.frSection
                    .open = me.fvoSection
                        .open = me.spoSection.open = me.grantDetailSection.open = me.RSFVSection.open = false;
                me.toggleAllText = "Expand All";
            } else {
                me.expSection.open = me.frSection
                    .open = me.fvoSection
                        .open = me.spoSection.open = me.grantDetailSection.open = me.RSFVSection.open = true;
                me.toggleAllText = "Collapse All";
            }
        }

        /*
         * expense override section
         */
        me.newExpenseOverride = {
            asOfDate: null,
            expenseToDate: null,
            commonEquivalentExpenseToDate: null,
            vestedExpense: null
        }

        // expense grid options
        me.expenseGridOptions = {};
        me.selectedExpenses = [];
        const currency = grantService.grant.stockExchangeCurrency; // TODO won't set if grant is loading 
        me.expenseGridOptions.columnDefs = [
            {
                field: "asOfDate", displayName: "As of Date", enableColumnMenu: false, cellFilter: "date: 'MM/dd/yyyy'", cellClass: 'grid-align-center', filterCellFiltered: true, enableCellEdit: false, type: "date", minWidth: 150
            },
            {
                field: "expenseToDate", displayName: "Expense To Date", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: `customCurrency | suffix:'${currency}'`, minWidth: 150
            },
            {
                field: "commonEquivalentExpenseToDate", displayName: "CE Expense To Date", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: `customCurrency | suffix:'${currency}'`, minWidth: 150
            },
            {
                field: "vestedExpense", displayName: "Vested Expense", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: `customCurrency | suffix:'${currency}'`, minWidth: 150
            }
        ];

        me.expenseGridOptions.data = grantService.grant.expenseOverrides;

        // expense delete functions
        me.deleteExpenseOverride = function () {

            me.selectedExpenses.forEach(function (expense) {
                me.expenseGridOptions.data.splice(me.expenseGridOptions.data.indexOf(expense), 1);
            });

            grantService.grant.expenseOverrides = me.expenseGridOptions.data;

            me.selectedExpenses = [];
        }

        // expense add functions
        me.addExpenseOverride = function () {

            var activeForm = $scope.detailForm.overridesForm.addExpenseForm;

            if (activeForm.$invalid) {
                setInactive(activeForm);
            }
            else {

                var newOverrideTime = me.newExpenseOverride.asOfDate.getTime();
                for (var i = 0, j = me.expenseGridOptions.data.length; i < j; i++) {
                    if (new Date(me.expenseGridOptions.data[i].asOfDate).getTime() === newOverrideTime) {
                        uiAlertsService.clearAlerts();
                        const alert: IAlert = {
                            type: "warning",
                            message: "An override already exists for that date. The existing record must be deleted to add a new record for that date."
                        };

                        uiAlertsService.addNewAlert(alert);
                        return;
                    }
                }

                me.expenseGridOptions.data.push(angular.copy(me.newExpenseOverride));

                grantService.grant.expenseOverrides = me.expenseGridOptions.data;

                // reset fields and form
                me.newExpenseOverride = {
                    asOfDate: null,
                    expenseToDate: null,
                    commonEquivalentExpenseToDate: null,
                    vestedExpense: null
                }

                activeForm.$setPristine();
            }
        }

        /*
         * Forfeiture Rate Override Section
         */
        me.newForfeitureRate = {
            asOfDate: null,
            forfeiturePercentage: null
        }

        // forfeiture rate override grid option
        me.selectedForfeitureRates = [];
        me.forfeitureGridOptions = {};

        me.forfeitureGridOptions.columnDefs = [
            {
                field: "asOfDate", displayName: "As of Date", enableColumnMenu: false, cellFilter: "date: 'MM/dd/yyyy'", filterCellFiltered: true, cellClass: 'grid-align-center', enableCellEdit: false, type: "date", minWidth: 150
            },
            {
                field: "forfeiturePercentage", displayName: "Forfeiture %", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 150
            }
        ];

        me.forfeitureGridOptions.data = grantService.grant.forfeitureRateOverrides;

        // forfeiture rate add functions
        me.addForfRateOverride = function () {

            var activeForm = $scope.detailForm.overridesForm.addForfeitureRateForm;

            if (activeForm.$invalid) {
                setInactive(activeForm);
                return;
            }
            var newOverrideTime = me.newForfeitureRate.asOfDate.getTime();
            for (var i = 0, j = me.forfeitureGridOptions.data.length; i < j; i++) {

                if (new Date(me.forfeitureGridOptions.data[i].asOfDate).getTime() === newOverrideTime) {
                    uiAlertsService.clearAlerts();
                    const alert: IAlert = {
                        type: "warning",
                        message: "An override already exists for that date. The existing record must be deleted to add a new record for that date."
                    };

                    uiAlertsService.addNewAlert(alert);
                    return;
                }
            }

            me.forfeitureGridOptions.data.push(angular.copy(me.newForfeitureRate));
            grantService.grant.forfeitureRateOverrides = me.forfeitureGridOptions.data;

            // reset fields and form
            me.newForfeitureRate = {
                asOfDate: null,
                forfeiturePercentage: null
            }

            activeForm.$setPristine();

        }

        // forfeiture rate delete functions
        me.deleteForfRate = function () {

            me.selectedForfeitureRates.forEach(function (forfeitureRate) {
                me.forfeitureGridOptions.data.splice(me.forfeitureGridOptions.data.indexOf(forfeitureRate), 1);
            });

            grantService.grant.forfeitureRateOverrides = me.forfeitureGridOptions.data;

            me.selectedForfeitureRates = [];
        }

        /*
         * Fair Value Override Section for options
         */
        me.newOptionFVO = {
            asOfDate: null,
            fairValue: null,
            volatilityRate: null,
            pricingTerm: null,
            marketPriceAtGrant: null,
            riskFreeInterestRate: null,
            dividendRate: null,
            trancheEndDate: null
        }

        // fair value override grid option for options (FVO)
        me.selectedOptionFVOs = [];
        me.optionFVOGridOptions = {};

        me.optionFVOGridOptions.columnDefs = [
            {
                field: "asOfDate", displayName: "As of Date", enableColumnMenu: false, cellFilter: "date: 'MM/dd/yyyy'", cellClass: 'grid-align-center', filterCellFiltered: true, enableCellEdit: false, type: "date", minWidth: 100
            },
            {
                field: "fairValue", displayName: "Fair Value", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: `suffix:'${currency}'`, minWidth: 100
            },
            {
                field: "volatilityRate", displayName: "Volatility Rate", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "pricingTerm", displayName: "Expected Term", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "marketPriceAtGrant", displayName: "Market Price", enableColumnMenu: false, cellClass: 'grid-align-number-right', cellFilter: `customCurrency | suffix:'${currency}'`, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "riskFreeInterestRate", displayName: "Risk Free Rate", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "dividendRate", displayName: "Dividend Yield", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "trancheEndDate", displayName: "Tranche Date", enableColumnMenu: false, cellFilter: "date: 'MM/dd/yyyy'", cellClass: 'grid-align-center', filterCellFiltered: true, enableCellEdit: false, type: "date", minWidth: 100
            }

        ];

        me.optionFVOGridOptions.data = grantService.grant.fairValueOverrides;

        // add new FVO for options
        me.addNewOptionFVO = function () {
            var activeForm = $scope.detailForm.overridesForm.addOptionFVOForm;

            if (activeForm.$invalid) {
                setInactive(activeForm);
            }
            else {

                var newOverrideTime = me.newOptionFVO.asOfDate.getTime();
                for (var i = 0, j = me.optionFVOGridOptions.data.length; i < j; i++) {
                    var trancheDateCheck = true;
                    if (me.newOptionFVO.trancheEndDate != null && me.optionFVOGridOptions.data[i].trancheEndDate != null) {
                        trancheDateCheck = new Date(me.optionFVOGridOptions.data[i].trancheEndDate).getTime() === me.newOptionFVO.trancheEndDate.getTime();
                    }
                    else if ((me.newOptionFVO.trancheEndDate != null && me.optionFVOGridOptions.data[i].trancheEndDate == null) || (me.newOptionFVO.trancheEndDate == null && me.optionFVOGridOptions.data[i].trancheEndDate != null)) {
                        trancheDateCheck = false;
                    }
                    if (new Date(me.optionFVOGridOptions.data[i].asOfDate).getTime() === newOverrideTime && trancheDateCheck) {
                        uiAlertsService.clearAlerts();

                        const alert: IAlert = {
                            type: "warning",
                            message: "An override already exists for that date. The existing record must be deleted to add a new record for that date."
                        } as IAlert;

                        uiAlertsService.addNewAlert(alert);
                        return;
                    }
                }

                me.optionFVOGridOptions.data.push(angular.copy(me.newOptionFVO));
                grantService.grant.fairValueOverrides = me.optionFVOGridOptions.data;

                // reset fields and form
                me.newOptionFVO = {
                    asOfDate: null,
                    fairValue: null,
                    volatilityRate: null,
                    pricingTerm: null,
                    marketPriceAtGrant: null,
                    riskFreeInterestRate: null,
                    dividendRate: null,
                    trancheEndDate: null
                }

                activeForm.$setPristine();
            }
        }

        // delete FVO for options
        me.deleteOptionFVO = function () {
            me.selectedOptionFVOs.forEach(function (fvo) {
                me.optionFVOGridOptions.data.splice(me.optionFVOGridOptions.data.indexOf(fvo), 1);
            });

            grantService.grant.fairValueOverrides = me.optionFVOGridOptions.data;

            me.selectedOptionFVOs = [];
        }

        /*
         * Fair Value Override Section for RS
         */
        me.newFairValueForRS = {
            asOfDate: null,
            fairValue: null,
            fairMarketValue: null,
            purchasePrice: null,
            trancheDate: null
        }

        // grid option for Fair Value Override for RS
        me.RSFairValueGridOptions = {};
        me.selectedRSFairValues = [];

        me.RSFairValueGridOptions.columnDefs = [
            {
                field: "asOfDate", displayName: "As of Date", enableColumnMenu: false, cellFilter: "date: 'MM/dd/yyyy'", filterCellFiltered: true, cellClass: 'grid-align-center', enableCellEdit: false, type: "date", minWidth: 100
            },
            {
                field: "fairValue", displayName: "Fair Value", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: `customCurrency | suffix:'${currency}'`, minWidth: 100
            },
            {
                field: "fairMarketValue", displayName: "Market Price", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: `customCurrency | suffix:'${currency}'`, minWidth: 100
            },
            {
                field: "purchasePrice", displayName: "Purchase Price", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: `customCurrency | suffix:'${currency}'`, minWidth: 100
            },
            {
                field: "trancheDate", displayName: "Tranche Date", enableColumnMenu: false, cellFilter: "date: 'MM/dd/yyyy'", filterCellFiltered: true, cellClass: 'grid-align-center', enableCellEdit: false, type: "date", minWidth: 100
            }
        ];

        me.RSFairValueGridOptions.data = grantService.grant.fairValueOverrides;

        // add new FVO for RS
        me.addAwardFairValueOverride = function () {

            var activeForm = $scope.detailForm.overridesForm.addRSFairValueForm;

            if (activeForm.$invalid) {
                setInactive(activeForm);
            }
            else {

                var newOverrideTime = me.newFairValueForRS.asOfDate.getTime();
                for (var i = 0, j = me.RSFairValueGridOptions.data.length; i < j; i++) {
                    var trancheDateCheck = true;
                    if (me.newFairValueForRS.trancheDate != null && me.RSFairValueGridOptions.data[i].trancheDate != null) {
                        trancheDateCheck = new Date(me.RSFairValueGridOptions.data[i].trancheDate).getTime() === me.newFairValueForRS.trancheDate.getTime();
                    }
                    else if ((me.newFairValueForRS.trancheDate !== null && me.RSFairValueGridOptions.data[i].trancheDate == null) || (me.newFairValueForRS.trancheDate == null && me.RSFairValueGridOptions.data[i].trancheDate != null)) {
                        trancheDateCheck = false;
                    }
                    if (new Date(me.RSFairValueGridOptions.data[i].asOfDate).getTime() === newOverrideTime && trancheDateCheck) {
                        uiAlertsService.clearAlerts();

                        const alert: IAlert = {
                            type: "warning",
                            message: "An override already exists for that date. The existing record must be deleted to add a new record for that date."
                        };

                        uiAlertsService.addNewAlert(alert);
                        return;
                    }
                }

                me.RSFairValueGridOptions.data.push(angular.copy(me.newFairValueForRS));

                grantService.grant.fairValueOverrides = me.RSFairValueGridOptions.data;

                // reset fields and form
                me.newFairValueForRS = {
                    asOfDate: null,
                    fairValue: null,
                    fairMarketValue: null,
                    purchasePrice: null,
                    trancheDate: null
                }

                activeForm.$setPristine();
            }
        }

        // delete FVO for RS
        me.deleteRSFairValue = function () {

            me.selectedRSFairValues.forEach(function (fairValue) {
                me.RSFairValueGridOptions.data.splice(me.RSFairValueGridOptions.data.indexOf(fairValue), 1);
            });

            grantService.grant.fairValueOverrides = me.RSFairValueGridOptions.data;

            me.selectedRSFairValues = [];
        }

        /*
         * Service Period Overrides
         */
        me.newServicePeriod = {
            asOfDate: null,
            recognizeUnamortizedExpenseStraightline: false,
            servicePeriodBeginDate: null,
            servicePeriodEndDate: null
        }

        // service period grid options
        me.selectedServicePeriods = [];
        me.servicePeriodOptions = {};

        me.servicePeriodOptions.columnDefs = [
            {
                field: "asOfDate", displayName: "As of Date", enableColumnMenu: false, cellFilter: "date: 'MM/dd/yyyy'", filterCellFiltered: true, cellClass: 'grid-align-center', enableCellEdit: false, type: "date", minWidth: 150
            },
            {
                field: "servicePeriodBeginDate", displayName: "Service Period Begin Date", enableColumnMenu: false, cellFilter: "date: 'MM/dd/yyyy'", filterCellFiltered: true, cellClass: 'grid-align-center', enableCellEdit: false, type: "date", minWidth: 150
            },
            {
                field: "servicePeriodEndDate", displayName: "Service Period End Date", enableColumnMenu: false, cellFilter: "date: 'MM/dd/yyyy'", filterCellFiltered: true, cellClass: 'grid-align-center', enableCellEdit: false, type: "date", minWidth: 150
            },
            {
                field: 'recognizeUnamortizedExpenseStraightline', displayName: 'Recognize Unamortized Expense Straightline from the As of Date', enableColumnMenu: false, enableCellEdit: false,
                cellClass: 'grid-align-center', headerCellClass: 'grid-align-center',
                cellTemplate: '<div class="checkbox">' +
                    '<input disabled type="checkbox" ng-model="row.entity.recognizeUnamortizedExpenseStraightline" ng-checked="{{COL_FIELD}}"/>' +
                    '<label></label>' +
                    '</div>',
                editableCellTemplate:
                    "<div style=\"padding: 0;\"><form name=\"inputForm\">" +
                    "<div class=\"checkbox\" style=\"padding: 0; top: -10px; left: 5px;\">" +
                    "<input type=\"checkbox\" style=\"top: -15px;-ms-transform: scale(2);-moz-transform: scale(2);-webkit-transform: scale(2);\" ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown " +
                    "ng-model=\"MODEL_COL_FIELD\">" +
                    "<label></label>" +
                    "</form>" +
                    "</div>" +
                    "</div>",
                cellFilter: 'friendlyBoolFilter',
                filter: {
                    type: uiGridConstants.filter.SELECT,
                    selectOptions: [{ value: 'Yes', label: 'Yes' }, { value: 'No', label: 'No' }]
                },
                filterCellFiltered: true,
                minWidth: 500
            }
        ];

        me.servicePeriodOptions.data = grantService.grant.servicePeriodOverrides;

        // add new service period
        me.addServicePeriod = function () {
            const alert: IAlert = {} as IAlert;
            var activeForm = $scope.detailForm.overridesForm.addNewServicePeriodForm;

            if (activeForm.$invalid) {
                setInactive(activeForm);
            }
            else if (!me.newServicePeriod.recognizeUnamortizedExpenseStraightline &&
                me.newServicePeriod.servicePeriodBeginDate.getTime() > me.newServicePeriod.servicePeriodEndDate.getTime()) {
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "Service End Date cannot be earlier than Service Period Begin Date.";
                uiAlertsService.addNewAlert(alert);
                validationService.setFormDirty(activeForm);
            }
            else {

                var newOverrideTime = me.newServicePeriod.asOfDate.getTime();
                for (var i = 0, j = me.servicePeriodOptions.data.length; i < j; i++) {

                    if (new Date(me.servicePeriodOptions.data[i].asOfDate).getTime() === newOverrideTime) {
                        uiAlertsService.clearAlerts();
                        alert.type = "warning";
                        alert.message = "An override already exists for that date. The existing record must be deleted to add a new record for that date.";
                        uiAlertsService.addNewAlert(alert);
                        return;
                    }
                }

                me.servicePeriodOptions.data.push(angular.copy(me.newServicePeriod));
                grantService.grant.addNewServicePeriodForm = me.servicePeriodOptions.data;

                // reset fields and form
                me.newServicePeriod = {
                    asOfDate: null,
                    recognizeUnamortizedExpenseStraightline: false,
                    servicePeriodBeginDate: null,
                    servicePeriodEndDate: null
                }

                activeForm.$setPristine();
            }
        }

        // delete FVO for options
        me.deleteServicePeriod = function () {
            me.selectedServicePeriods.forEach(function (servicePeriod) {
                me.servicePeriodOptions.data.splice(me.servicePeriodOptions.data.indexOf(servicePeriod), 1);
            });

            grantService.grant.servicePeriodOverrides = me.servicePeriodOptions.data;

            me.selectedServicePeriods = [];
        }

        function setInactive(activeForm) {
            uiAlertsService.clearAlerts();
            const alert: IAlert = {
                type: "danger"
            } as IAlert;

            if (activeForm.$name === "addExpenseForm") {
                alert.message = "There are missing fields required for save. AsOfdate and at least one of the expense field is required.";
            } else {
                alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";
            }
            uiAlertsService.addNewAlert(alert);
            validationService.setFormDirty(activeForm);
        }

        // when refresh the page on Overrides tab, need this to listen on when the data is ready.
        $scope.$on('grantDataReady', function () {
            me.expenseGridOptions.data = grantService.grant.expenseOverrides;
            me.optionFVOGridOptions.data = grantService.grant.fairValueOverrides;
            me.forfeitureGridOptions.data = grantService.grant.forfeitureRateOverrides;
            me.servicePeriodOptions.data = grantService.grant.servicePeriodOverrides;
            me.RSFairValueGridOptions.data = grantService.grant.fairValueOverrides;

        });

    }

})();