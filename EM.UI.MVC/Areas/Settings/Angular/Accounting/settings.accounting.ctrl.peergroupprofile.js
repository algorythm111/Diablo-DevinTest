(function () {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctPeerGroupProfileController', controllerFn);

    controllerFn.$inject = [
        "accountingSvc", "$scope", "validationService", "uiAlertsService", "$confirm", "$localStorage", "$uibModal", "$q"];

    function controllerFn(accountingSvc, $scope, validationService, uiAlertsService, $confirm, $localStorage, $uibModal, $q) {
        $scope.forms = {};

        var vm = this;
        vm.isInitialized = false;
        vm.peerGroupProfile = {};
        vm.selectedTickers = [];
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        var accountingOptionsPromise = accountingSvc.getAccountingOptions();
        accountingOptionsPromise.then(function (data) {
            vm.accountingOptions = accountingSvc.massageOptionsData(data);
            prependFindOption();
        });

        vm.peerGroupProfileGridOptions = {
            columnDefs: [
                { field: 'number', displayName: 'Number', enableColumnMenu: false, enableCellEdit: false, width: 100 },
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
                },
                {
                    field: 'tickerWeightingPercent',
                    displayName: 'Weighting Percent',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    width: 250
                }
            ],
            allowCheckboxRemoval: true,
            allowRowClick: vm.safeForReadOnly
        };

        vm.onClickPeerGroupProifle = function (rowEntity) {
            uiAlertsService.clearAlerts();

            if (rowEntity &&
                rowEntity.companyName === "Total" &&
                rowEntity.number === null &&
                rowEntity.tickerSymbol === null) {
                return;
            }

            var peerGroupProfile = window.angular.copy(rowEntity);
            var modalPromise = $uibModal.open({
                templateUrl:
                    "/em/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.modal.peergroupprofile.html",
                controller: "settingsAccountingPeerGroupProfileDetailsController",
                controllerAs: 'ctrl',
                size: 'sm',
                resolve: {
                    peerGroupProfile: function () {
                        return peerGroupProfile;
                    }
                }
            });
            modalPromise.result.then(function (peerGroupProfile) {
                vm.isInitialized = false;
                vm.saveProfileChanges(peerGroupProfile);
            });
        };

        // add ticker
        vm.addPeerGroupProfileTicker = function () {
            uiAlertsService.clearAlerts();
            vm.isInitialized = false;
            var ticker = {
                tickerSymbol: vm.peerGroupProfile.tickerSymbol,
                stockExchange: vm.peerGroupProfile.stockExchange
            };

            var activeForm = $scope.forms.peerGroupProfileForm;

            if (activeForm.$invalid) {
                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(
                    "There are fields missing required for save. See the field(s) indicated below.");
                vm.isInitialized = true;
            } else {
                uiAlertsService.createSavingAlert();
                var addPeerGroupProfilePromise = accountingSvc.addPeerGroupTickerPromise(ticker);
                addPeerGroupProfilePromise.then(function (data) {

                    if (data.recordsChanged > 0) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        vm.reloadData();
                    }
                });
                addPeerGroupProfilePromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                    vm.isInitialized = true;
                });
            }
        };

        // update peer group profile
        vm.saveProfileChanges = function (rowEntity) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            var profile = {
                id: rowEntity.id,
                peerGroupCalcTicker: {
                    tickerWeightingPercent: rowEntity.tickerWeightingPercent
                }
            };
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
                vm.isInitialized = true;
            });
            savePromise.finally(function () {
                vm.reloadData();
            });
        };

        vm.deleteSelectedTickers = function () {

            $confirm({ text: 'Deleting Peer Companies cannot be reversed.Continue ?' }, { size: 'sm' }).then(
                function () {
                    uiAlertsService.clearAlerts();
                    vm.isInitialized = false;
                    uiAlertsService.addNewAlert({
                        type: "info",
                        message: "Deleting " + vm.selectedTickers.length + " peer companies."
                    });

                    var deletePromises = [];
                    vm.selectedTickers.forEach(function (item) {
                        var deletePromise = accountingSvc.deletePeerGroupTickerPromise(item.tickerId);
                        deletePromises.push(deletePromise);
                    });

                    $q.all(deletePromises).then(function (results) {
                        uiAlertsService.clearAlerts();
                        var deletedCount = 0;
                        results.forEach(function (result) {
                            if (result.successful) {
                                deletedCount += 1;
                            }
                        });
                        var alert = deletedCount === results.length
                            ? {
                                type: 'success',
                                message: 'Deleted selected peer companies.'
                            }
                            : {
                                type: 'warning',
                                message: 'Unable to delete all peer companies.'
                            };
                        uiAlertsService.addNewAlert(alert);
                    }).finally(function () {
                        vm.selectedTickers = [];
                        vm.reloadData();
                    });
                });
        };

        vm.reloadData = function () {
            vm.isInitialized = false;
            var peerGroupProfileDataPromise = accountingSvc.getPeerGroupProfilesPromise();
            peerGroupProfileDataPromise.then(function (data) {
                var peerGroupProfileData = [];
                var count = 1;
                vm.peerGroupProifileTotal = 0;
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
                    };
                    vm.peerGroupProifileTotal += item.peerGroupCalcTicker.tickerWeightingPercent;
                    peerGroupProfileData.push(profile);
                    count = count + 1;
                });

                peerGroupProfileData.push({
                    number: null,
                    tickerSymbol: null,
                    tickerWeightingPercent: vm.peerGroupProifileTotal,
                    companyName: "Total",
                    isCheckboxRemoved: true
                });
                vm.peerGroupProfileGridOptions.data = peerGroupProfileData;
                vm.peerGroupProfile.tickerSymbol = null;
            });
            peerGroupProfileDataPromise.finally(function () {
                $scope.forms.peerGroupProfileForm.$setPristine();
                vm.isInitialized = true;
            });
        };

        vm.reloadData();
        prependFindOption();
        selectDefaultTickerStockExchange();

        function selectDefaultTickerStockExchange() {
            vm.peerGroupProfile.stockExchange = vm.accountingOptions.tickerStockExchanges[0].id;
        }

        function prependFindOption() {
            if (!vm.accountingOptions) vm.accountingOptions = {};
            if (!vm.accountingOptions.tickerStockExchanges) vm.accountingOptions.tickerStockExchanges = [];
            vm.accountingOptions.tickerStockExchanges.unshift({ id: 'find', value: '-- Find Best Exchange --' });
        }
    }

})();