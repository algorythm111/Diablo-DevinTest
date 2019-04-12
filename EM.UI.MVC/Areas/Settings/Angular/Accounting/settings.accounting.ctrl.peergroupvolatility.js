(function () {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctPeerGroupVolatilityController', controllerFn);

    controllerFn.$inject = [
        "accountingSvc", "$filter", "accountingGatewaySvc", "$scope", "validationService", "uiAlertsService", "$q",
        "$confirm", "deleteService", "$localStorage", "$uibModal"
    ];

    function controllerFn(accountingSvc, $filter, accountingGatewaySvc, $scope, validationService, uiAlertsService, $q, $confirm, deleteService, $localStorage, $uibModal) {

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
        accountingOptionsPromise.then(function (data) {

            vm.accountingOptions = accountingSvc.massageOptionsData(data);
        });

        vm.peerGroupProfileGridOptions = {
            columnDefs: [
                { field: 'number', displayName: 'Number', enableColumnMenu: false, enableCellEdit: false, width: 100 },
                { field: 'tickerSymbol', displayName: 'Ticker', enableColumnMenu: false, enableCellEdit: false, width: 250 },
                { field: 'companyName', displayName: 'Company Name', enableColumnMenu: false, enableCellEdit: false, minWidth: 350 },
                { field: 'stockExchange', displayName: 'Stock Exchange', enableColumnMenu: false, enableCellEdit: false, minWidth: 350 },
                { field: 'tickerWeightingPercent', displayName: 'Weighting Percent', enableColumnMenu: false, enableCellEdit: true, width: 250 }
            ],
            allowRowClick: true
        }

        vm.peerGroupChooseTickerOptions = {
            columnDefs: [
                { field: 'tickerSymbol', displayName: 'Ticker', enableColumnMenu: false, enableCellEdit: false, width: 250 },
                { field: 'companyName', displayName: 'Company Name', enableColumnMenu: false, enableCellEdit: false, minWidth: 350 },
                { field: 'stockExchange', displayName: 'Stock Exchange', enableColumnMenu: false, enableCellEdit: false, minWidth: 350 },
            ]
        }

        vm.onClick = function (rowEntity) {
            $uibModal.open({
                templateUrl: "/em/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.modal.peergroupvolatility.html",
                controller: "settingsAccountingPeerGroupVolatilityDetailsController",
                controllerAs: 'ctrl',
                size: 'xl',
                resolve: {
                    peerGroupVolatility: function() {
                        return rowEntity;
                    }
                }
            });
        }

        vm.volatilityRateGridOptions = {
            columnDefs: [
                {
                    field: 'calculationStartDate', displayName: 'Calculation Start Date', enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, type: 'date', enableCellEdit: false, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                            "<date-picker-input input-id=\"startDate\" input-name=\"startDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-input></form></div>"
                },
                {
                    field: 'calculationEndDate', displayName: 'Calculation End Date', enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, type: 'date', enableCellEdit: false, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-input input-id=\"startDate\" input-name=\"startDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-input></form></div>"

                },
                { field: 'durationYears', displayName: 'Duration Years', enableColumnMenu: false, enableCellEdit: false, cellClass: 'grid-align-right' },
                { field: 'frequency', displayName: 'Frequency', enableColumnMenu: false, enableCellEdit: false, filter: { type: 'select' } },
                { field: 'weightedAverageVolatility', displayName: 'Weighted Average Volatility', enableColumnMenu: false, enableCellEdit: false, cellClass: 'grid-align-right' }
            ],
            allowCheckboxRemoval: true,
            allowRowClick: true
        }

        // add ticker
        vm.addPeerGroupProfileTicker = function () {
            uiAlertsService.clearAlerts();
            var ticker = {
                tickerSymbol: vm.peerGroupProfile.tickerSymbol,
                stockExchange: vm.peerGroupProfile.stockExchange
            }

            var activeForm = $scope.forms.peerGroupProfileForm;

            if (activeForm.$invalid) {
                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                vm.isInitialized = true;
            }
            else {
                uiAlertsService.createSavingAlert();

                var addPeerGroupProfilePromise = accountingSvc.addPeerGroupTickerPromise(ticker);

                addPeerGroupProfilePromise.then(function (data) {

                    if (data.recordsChanged == 0) {
                        vm.chooseTickerFromMultipleExchanges();
                        uiAlertsService.clearAlerts();
                        vm.reloadData();
                    }
                    else {
                        uiAlertsService.clearAlerts();
                        vm.reloadData();
                        uiAlertsService.createSavedAlert();
                    }
                });
                addPeerGroupProfilePromise.catch(function (err) {

                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
            }

        }

        // choose ticker from multiple exchanges
        vm.chooseTickerFromMultipleExchanges = function () {

            var modalInstance = $uibModal.open({
                templateUrl: '/em/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.chooseticker.html',
                controller: 'settingsAcctPeerGroupVolatilityController',
                controllerAs: 'ctrl'
            });

            modalInstance.result.then(function (results) {
                alert('YYYYYY');
            });

        };

        // add volatility rate
        vm.addPeerGroupVolatility = function() {
            uiAlertsService.clearAlerts();
            vm.isInitialized = false;
            var volatility = {
                durationYears: vm.peerGroupVolatility.lookbackYears,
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
                createPromise.finally(function () {
                    vm.reloadData();
                    vm.isInitialized = true;
                });
                createPromise.catch(function(err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
            }
        };

        // choose ticker and exchange
        vm.chooseTickerSymbolExchange = function(rowEntity)
        {
            // select exchange
        }

        // update peer group profile
        vm.saveProfileChanges = function (rowEntity) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            var profile = {
                id: rowEntity.id,
                peerGroupCalcTicker: {
                    tickerWeightingPercent: rowEntity.tickerWeightingPercent
                }
            }
            var savePromise = accountingSvc.updatePeerGroupProfilePromise(profile);
            savePromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });
            savePromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            savePromise.finally(function() {
                vm.reloadData();
            });
        }

        // update peer group calculation
        vm.updatePeerGroupVolCalculation = function (rowEntity) {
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
            savePromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });
            savePromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            savePromise.finally(function() {
                vm.reloadData();
            });
        }

        // delete peer group calculation
        vm.deleteSelectedVolCalculations = function () {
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
        }

        vm.deleteSelectedTickers = function() {

            var success = deleteService.confirmAndDelete(
                'Deleting Peer Companies cannot be reversed. Continue?',
                'sm',
                vm.selectedTickers,
                'peer companies',
                vm,
                vm.isInitialized,
                uiAlertsService,
                accountingSvc.deletePeerGroupTickerPromise,
                ["tickerId"],
                function(res) {
                    vm.selectedTickers = [];
                    uiAlertsService.clearAlerts();
                }
            );
        };

        var volatilityRatesDataPromise = accountingSvc.getPeerGroupVolatilityRates();
        volatilityRatesDataPromise.then(function (data) {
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
        volatilityRatesDataPromise.finally(function () {
            vm.isInitialized = true;
        });

        var peerGroupProfileDataPromise = accountingSvc.getPeerGroupProfilesPromise();
        peerGroupProfileDataPromise.then(function (data) {
            var peerGroupProfileData = [];
            var count = 1;
            var total = 0;
            data.forEach(function (item) {
                var profile = {
                    number: count,
                    tickerSymbol: item.peerGroupCalcTicker.tickerSymbol,
                    stockExchange: item.peerGroupCalcTicker.stockExchange,
                    tickerWeightingPercent: item.peerGroupCalcTicker.tickerWeightingPercent,
                    companyName: item.peerGroupCalcTicker.tickerName,
                    tickerId: item.peerGroupCalcTicker.peerGroupTickerId,
                    id: item.id,
                    isCheckboxRemoved: false
                }
                peerGroupProfileData.push(profile);
                count = count + 1;
                total += item.peerGroupCalcTicker.tickerWeightingPercent;
            });
            peerGroupProfileData.push({
                number: null,
                tickerSymbol: null,
                tickerWeightingPercent: total,
                companyName: "Total",
                isCheckboxRemoved: true
            });

            vm.peerGroupProfileGridOptions.data = peerGroupProfileData;


        });

        peerGroupProfileDataPromise.finally(function () {
            vm.isInitialized = true;
        });

        vm.reloadData = function () {
            var volatilityRatesDataPromise = accountingSvc.getPeerGroupVolatilityRates();
            volatilityRatesDataPromise.then(function (data) {
                data.forEach(function (item) {
                    item.calculationDateRange = $filter('date')(item.calculationStartDate, 'MM/dd/yyyy') + '-' + $filter('date')(item.calculationEndDate, 'MM/dd/yyyy');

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
            volatilityRatesDataPromise.finally(function () {
                vm.isInitialized = true;
            });

            var peerGroupProfileDataPromise = accountingSvc.getPeerGroupProfilesPromise();
            peerGroupProfileDataPromise.then(function (data) {
                var peerGroupProfileData = [];
                var count = 1;
                var total = 0;
                data.forEach(function (item) {
                    var profile = {
                        number: count,
                        tickerSymbol: item.peerGroupCalcTicker.tickerSymbol,
                        tickerWeightingPercent: item.peerGroupCalcTicker.tickerWeightingPercent,
                        companyName: item.peerGroupCalcTicker.tickerName,
                        tickerId: item.peerGroupCalcTicker.peerGroupTickerId,
                        id: item.id
                    }
                    total += item.peerGroupCalcTicker.tickerWeightingPercent;
                    peerGroupProfileData.push(profile);
                    count = count + 1;

                });

                peerGroupProfileData.push({
                    number: null,
                    tickerSymbol: null,
                    tickerWeightingPercent: total,
                    companyName: "Total"
                });
                vm.peerGroupProfileGridOptions.data = peerGroupProfileData;
            });

            peerGroupProfileDataPromise.finally(function () {
                vm.isInitialized = true;
            });
        }
    }

})();