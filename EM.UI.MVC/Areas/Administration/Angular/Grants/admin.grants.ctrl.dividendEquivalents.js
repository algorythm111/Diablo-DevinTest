(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsDividendEquivalentsController', controllerFn);

    controllerFn.$inject = ["grantService", "$scope", "$uibModal", "$localStorage", "uiAlertsService"];

    function controllerFn(grantService, $scope, $uibModal, $localStorage, uiAlertsService) {

        var vm = this;
        vm.grantService = grantService;
        var precision = $localStorage.userProfileLocal.deuPrecision;
        vm.isInitialized = false;
        vm.gridOptions = {};
        vm.gridOptions.columnDefs = [
            {
                field: "id", displayName: "Dividend Equivalent ID", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 200
            },
            {
                field: "recordDate", displayName: "Record Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 150
            },
            {
                field: "paymentDate", displayName: "Payment Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 150
            },
            {
                field: "payoutType", displayName: "Payout Type", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150
            },
            {
                field: "paymentRate", displayName: "Payment Rate", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 150
            },
            {
                field: "unvestedAwardSharesOnRecordDate", displayName: "Unvested Award Shares on Record Date", enableColumnMenu: false, filterCellFiltered: true, enableCellEdit: false, type: "number", cellFilter: formatNumber(), cellClass: 'grid-align-number-right', minWidth: 280
            },
            {
                field: "cashValue", displayName: "Div/DE Cash", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: 'number', minWidth: 150
            },
            {
                field: "fairMarketValue", displayName: "FMV", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: 'number', minWidth: 150
            },
            {
                field: "sharesAwarded", displayName: "Shares Awarded", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: "grid-align-number-right", minWidth: 150
            },
            {
                field: "sharesCancelled", displayName: "DE Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: "grid-align-number-right", minWidth: 150, cellFilter: formatNumber()
            }
        ];

        function formatNumber() {
            return 'formatNumberLocale:' + precision;
        }
        vm.showDEUScheduleModal = function (rowEntity) {
            uiAlertsService.clearAlerts();
            var uibModalInsance = $uibModal.open({
                templateUrl: "/em/Areas/Administration/Angular/Grants/admin.grants.modal.deuVestingSchedule.html",
                controller: "adminGrantsDeuVestingScheduleController",
                controllerAs: "ctrl",
                size: "lg",
                resolve: {
                    divEquivId: function () {
                        return rowEntity.id;
                    }
                }
                //backdrop: 'static',
                //keyboard: false
            });

            uibModalInsance.result.then(function () {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavedAlert();
            });
        }

        function setupDataForDividend() {
            if (vm.grantService.grant.dividendEquivalents) {
                vm.grantService.grant.dividendEquivalents.forEach(function (dividendEquivalent) {
                    if (angular.isDefined(dividendEquivalent.cashValue)) {
                        dividendEquivalent.cashValue = parseFloat(dividendEquivalent.cashValue.toString().match(/^-?\d+(?:\.\d{0,2})?/)[0]);
                    }
                });
            
                vm.gridOptions.data = vm.grantService.grant.dividendEquivalents;
            }
        }

        setupDataForDividend();

        $scope.$on("grantDataReady", function() {
            setupDataForDividend();
        });

        vm.isInitialized = true;


    }

})();