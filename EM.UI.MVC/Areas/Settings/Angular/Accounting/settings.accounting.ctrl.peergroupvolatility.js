(function () {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctPeerGroupVolatilityController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "$filter", "accountingGatewaySvc", "$scope", "validationService", "uiAlertsService", "deleteService", "$localStorage", "$uibModal"];

    function controllerFn(accountingSvc, $filter, accountingGatewaySvc, $scope, validationService, uiAlertsService, deleteService, $localStorage, $uibModal) {

        $scope.forms = {};

        var vm = this;
        vm.isInitialized = false;
        vm.profileLoaded = false;
        vm.volatilityRatesLoaded = false;
        vm.peerGroupProfile = {};
        vm.peerGroupVolatility = {};
        vm.selectedPeerGroupVolCalcs = [];
        vm.selectedTickers = [];
        vm.selectedTickerExchanges = [];

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        vm.frequencyOptions = [
            { id: "Daily", value: "Daily" },
            { id: "Monday", value: "Monday" },
            { id: "Tuesday", value: "Tuesday" },
            { id: "Wednesday", value: "Wednesday" },
            { id: "Thursday", value: "Thursday" },
            { id: "Friday", value: "Friday" }
        ];

        var accountingOptionsPromise = accountingGatewaySvc.getAccountingOptions();
        accountingOptionsPromise.then(function(data) {

            vm.accountingOptions = accountingSvc.massageOptionsData(data);
        });

        vm.peerGroupChooseTickerOptions = {
            columnDefs: [
                {
                    field: 'tickerSymbol',
                    displayName: 'Ticker',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    width: 250
                },
                {
                    field: 'companyName',
                    displayName: 'Company Name',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    minWidth: 350
                },
                {
                    field: 'stockExchange',
                    displayName: 'Stock Exchange',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    minWidth: 350
                }
            ]
        };

        var openModal = function(rowEntity) {
            $uibModal.open({
                templateUrl:
                    "/em/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.modal.peergroupvolatility.html",
                controller: "settingsAccountingPeerGroupVolatilityDetailsController",
                controllerAs: 'ctrl',
                size: 'xl',
                resolve: {
                    peerGroupVolatility: function() {
                        return rowEntity;
                    }
                }
            });
        };

        vm.onClick = function(rowEntity) {
            if (rowEntity.peerGroupTickers.length === 0) {
                vm.isInitialized = false;
                var detailPromise = accountingSvc.getPeerGroupValitilityRateDetail(rowEntity.id);
                detailPromise.then(function(result) {
                    rowEntity.peerGroupTickers = result.peerGroupTickers;
                    openModal(rowEntity);
                });
                detailPromise.finally(function() {
                    vm.isInitialized = true;
                });
            } else {
                openModal(rowEntity);
            }
        };

        vm.volatilityRateGridOptions = {
            columnDefs: [
                {
                    field: 'calculationStartDate',
                    displayName: 'Calculation Start Date',
                    enableColumnMenu: false,
                    cellFilter: 'date:"MM/dd/yyyy"',
                    filterCellFiltered: true,
                    type: 'date',
                    enableCellEdit: false,
                    cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                            "<date-picker-inline-edit input-id=\"startDate\" input-name=\"startDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit></form></div>"
                },
                {
                    field: 'calculationEndDate',
                    displayName: 'Calculation End Date',
                    enableColumnMenu: false,
                    cellFilter: 'date:"MM/dd/yyyy"',
                    filterCellFiltered: true,
                    type: 'date',
                    enableCellEdit: false,
                    cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                            "<date-picker-inline-edit input-id=\"startDate\" input-name=\"startDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit></form></div>"

                },
                {
                    field: 'durationYears',
                    displayName: 'Duration Years',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    cellClass: 'grid-align-right',
                    cellFilter: 'number: 4'
                },
                {
                    field: 'frequency',
                    displayName: 'Frequency',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    filter: { type: 'select' }
                },
                {
                    field: 'weightedAverageVolatility',
                    displayName: 'Weighted Average Volatility',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    cellClass: 'grid-align-right'
                }
            ],
            allowCheckboxRemoval: true,
            allowRowClick: true
        };

        // add volatility rate
        vm.addPeerGroupVolatility = function() {
            uiAlertsService.clearAlerts();
            vm.isInitialized = false;
            var volatility = {
                calculationStartDate: vm.peerGroupVolatility.startDate,
                calculationEndDate: vm.peerGroupVolatility.asOfDate,
                frequency: vm.peerGroupVolatility.frequency
            }

            var activeForm = $scope.forms.peerGroupVolatilityForm;

            if (activeForm.$invalid) {

                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(
                    "There are fields missing required for save. See the field(s) indicated below.");
                vm.isInitialized = true;
            } else {
                uiAlertsService.createSavingAlert();
                var createPromise = accountingSvc.createPeerGroupVolatilityCalculationPromise(volatility);
                createPromise.then(function(result) {
                    uiAlertsService.clearAlerts();

                    if (result.warnings.length > 0) {
                        uiAlertsService.createWarningAlerts(result.warnings);
                    }

                    uiAlertsService.createSavedAlert();
                });
                createPromise.finally(function() {
                    vm.reloadData();
                });
                createPromise.catch(function(err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                    vm.isInitialized = true;
                });
            }
        };

        // update peer group calculation
        vm.updatePeerGroupVolCalculation = function(rowEntity) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            var volatility = {
                id: rowEntity.id,
                durationYears: rowEntity.durationYears,
                frequency: rowEntity.frequency,
                calculationEndDate: rowEntity.calculationEndDate,
                calculationStartDate: rowEntity.calculationStartDate
            }
            var savePromise = accountingSvc.updatePeerGroupVolCalculationPromise(volatility);
            savePromise.then(function(result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });
            savePromise.catch(function(err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
                vm.isInitialized = false;
            });
            savePromise.finally(function() {
                vm.reloadData();
            });
        };

        // delete peer group calculation
        vm.deleteSelectedVolCalculations = function() {
            var success = deleteService.confirmAndDelete(
                'Deleting the peer volatility calculation cannot be reversed. Continue?',
                'sm',
                vm.selectedPeerGroupVolCalcs,
                'peer group volatility calculations',
                vm,
                vm.isInitialized,
                uiAlertsService,
                accountingSvc.deletePeerGroupCalculationPromise,
                null,
                function(res) {
                    vm.isInitialized = false;
                    vm.selectedPeerGroupVolCalcs = [];
                    uiAlertsService.clearAlerts();
                }
            );
        };

        var volatilityRatesDataPromise = accountingSvc.getPeerGroupVolatilityRates();
        volatilityRatesDataPromise.then(function(data) {
            data.forEach(function(item) {
                if (item.calculationStartDate) {
                    item.calculationStartDate = new Date(item.calculationStartDate);
                };
                if (item.calculationEndDate) {
                    item.calculationEndDate = new Date(item.calculationEndDate);
                }
            });
            vm.volatilityRateGridOptions.data = data;
        });
        volatilityRatesDataPromise.finally(function() {
            vm.isInitialized = true;
        });

        vm.reloadData = function() {
            vm.isInitialized = false;
            var volatilityRatesDataPromise = accountingSvc.getPeerGroupVolatilityRates();
            volatilityRatesDataPromise.then(function(data) {
                data.forEach(function(item) {
                    item.calculationDateRange = $filter('date')(item.calculationStartDate, 'MM/dd/yyyy') +
                        '-' +
                        $filter('date')(item.calculationEndDate, 'MM/dd/yyyy');

                    // make sure we have actual Date objects instead of strings for dates for the UI
                    if (item.calculationStartDate && typeof item.calculationStartDate === "string") {
                        item.calculationStartDate = new Date(item.calculationStartDate);
                    }

                    if (item.calculationEndDate && typeof item.calculationEndDate === "string") {
                        item.calculationEndDate = new Date(item.calculationEndDate);
                    }
                });
                vm.volatilityRateGridOptions.data = data;
            });
            volatilityRatesDataPromise.finally(function() {
                vm.isInitialized = true;
            });
        };
    }
})();
