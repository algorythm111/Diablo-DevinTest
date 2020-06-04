(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsTaxEventsController', controllerFn);

    controllerFn.$inject = ["grantService", "$scope", "uiAlertsService", "$q", "$window", "$confirm", "$localStorage", "uiMessageProvider"];

    function controllerFn(grantService, $scope, uiAlertsService, $q, $window, $confirm, $localStorage, uiMessageProvider) {

        var vm = this;
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        var precision =  $localStorage.userProfileLocal.deuPrecision;
        vm.grantService = grantService;
        vm.isInitialized = false;
        vm.selectedTaxableEvents = [];
        vm.gridOptions = {};
        vm.gridOptions.columnDefs = [
            {
                field: "taxEventType", displayName: "Event Type", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150
            },
            {
                field: "processedEventDate", displayName: "Processed Event Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", cellClass: 'grid-align-center', enableCellEdit: false, type: "date", minWidth: 200
            },
            {
                field: "scheduledDate", displayName: "Scheduled Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", cellClass: 'grid-align-center', enableCellEdit: false, type: "date", minWidth: 150
            },
            {
                field: "sharesTaxed", displayName: "Award Shares Taxed", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "deuSharesTaxed", displayName: "DE Shares Taxed", enableColumnMenu: false, enableCellEdit: false, type: "number", cellFilter: formatNumber(), cellClass: 'grid-align-number-right', minWidth: 150
            },
            {
                field: "fairMarketValueAtEvent", displayName: "Market Value", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: 'customCurrency', minWidth: 150
            },
            {
                field: "tradePrice", displayName: "Purchase Price", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: 'customCurrency', minWidth: 150
            },
            {
                field: "withheldSharesForTaxes", displayName: "Shares Withheld", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "taxableGain", displayName: "Taxable Gain", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: 'customCurrency', minWidth: 150
            },
            {
                field: "taxAmount", displayName: "Tax", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: 'customCurrency', minWidth: 150
            },
            {
                field: "netCashAmount", displayName: "Net Cash Amount", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: 'customCurrency', minWidth: 150
            }
        ];
        
        function formatNumber() {
            return 'formatNumberLocale:' + precision;
        }

        vm.isLongSharesEnabled = function () {
            return typeof $localStorage.userProfileLocal.enableLongShares === "boolean" &&
                $localStorage.userProfileLocal.enableLongShares;
        };

        vm.deleteTaxableEvents = function () {
            var hasActiveLots = vm.selectedTaxableEvents
                .filter(function (t) {
                    return t.hasLongSharesLots === true;
                })
                .length > 0;

            uiAlertsService.clearAlerts();
            if (hasActiveLots) {
                uiAlertsService.addNewAlert({
                    type: 'warning',
                    message: uiMessageProvider.ActiveLotsWarning
                });
                return;
            }

            var confirmMessage = 'Deleting taxable event(s). Continue?';
            if (vm.isLongSharesEnabled()) {
                confirmMessage = 'Deleting taxable event(s). Long Share lots associated with this transaction will also be deleted. Continue?';
            }

            $confirm({ text: confirmMessage }, { size: 'sm' }).then(function () {
                vm.isInitialized = false;
                var alert = {};
                alert.type = "info";
                alert.message = "Deleting...";
                uiAlertsService.addNewAlert(alert);

                var deletePromises = [];
                vm.selectedTaxableEvents.forEach(function (taxableEvent) {
                    deletePromises.push(grantService.deleteTaxableEvents(taxableEvent.id));
                });

                $q.all(deletePromises).then(function (results) {
                    var deleteNum = 0;
                    results.forEach(function (result) {
                        if (result.successful) deleteNum++;
                    });

                    if (deleteNum === vm.selectedTaxableEvents.length) {

                        alert.type = 'success';
                        alert.message = 'Deleted all selected taxable event(s).';
                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert(alert);
                    } else {
                        alert.type = 'warning';
                        alert.message = 'Unable to delete all selected taxable event(s).';
                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert(alert);
                    }
                    vm.selectedTaxableEvents = [];
                    vm.isInitialized = true;
                    vm.grantService.isInitialized.initialized = false;
                    $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                }, function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                    vm.isInitialized = true;
                }).finally(function () {
                    vm.isInitialized = true;
                });
            });
        };

        vm.onClickToDetail = function (rowEntity) {
            var url = "/em/Administration/Transactions/Index#/Transactions/TransactionDetails/" + rowEntity.id;
            if ((grantService.grant.awardType[0] === 'P' && grantService.grant.awardType !== 'PIU') || grantService.grant.awardType.substring(0, 2) === 'CP') {
                url += "/PerformanceEvent";
            } else if (grantService.grant.awardType === 'PIU') {
                url += grantService.grant.piuVestingType == "Performance Based" ? "/PPIUEvent" : "/PIUEvent";
            } else {
                url += url + "/RSEvent";
            }
            $window.open(url, '_self');
        }


        function setupDataForTaxEvents() {

            if (vm.grantService.grant.taxableEvents) {
                vm.grantService.grant.taxableEvents.forEach(function(taxableEvent) {
                    var taxGainDiff = taxableEvent.taxableGain - taxableEvent.taxAmount;
                    taxableEvent.netCashAmount = parseFloat(taxGainDiff >= 0 ? taxGainDiff : 0).toFixed(2);
                });
                vm.gridOptions.data = vm.grantService.grant.taxableEvents;
            }
        }

        setupDataForTaxEvents();

        $scope.$on("grantDataReady", function () {
            setupDataForTaxEvents();
        });

        vm.isInitialized = true;


    }

})();