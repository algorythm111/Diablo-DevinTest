(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsExercisesController', controllerFn);

    controllerFn.$inject = ["grantService", "$scope", "$window", "$q", "uiAlertsService", "$confirm", "$localStorage", "uiMessageProvider"];

    function controllerFn(grantService: GrantService, $scope, $window, $q, uiAlertsService, $confirm, $localStorage, uiMessageProvider) {

        var vm = this;
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        vm.grantService = grantService;
        vm.isInitialized = false;
        vm.selectedExercises = [];
        const currency = grantService.grant.stockExchangeCurrency; // TODO won't set if grant is loading 
        const priceCellFilter = currency
            ? `customCurrency | suffix:'${currency}'`
            : 'customCurrency';
        vm.gridOptions = {};
        vm.gridOptions.columnDefs = [
            {
                field: "sequenceNumber", displayName: "Sequence Number", enableColumnMenu: false, enableCellEdit: false, width: 150
            },
            {
                field: "exerciseDate", displayName: "Exercise Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: 150
            },
            {
                field: "sharesExercised", displayName: "Shares Exercised", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: 150, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "grantPrice", displayName: "Grant Price", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: priceCellFilter, width: 150
            },
            {
                field: "taxableGain", displayName: "Taxable Gain", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', cellFilter: priceCellFilter, width: 150
            },
            {
                field: "paymentMethod", displayName: "Grant Price Payment Method", enableColumnMenu: false, enableCellEdit: false, type: "text", width: 220
            },
            {
                field: "taxPayment", displayName: "Tax Payment Method", enableColumnMenu: false, enableCellEdit: false, type: "text", width: 200
            },
            {
                field: "shareElection", displayName: "Share Election", enableColumnMenu: false, enableCellEdit: false, type: "text", width: 150
            },
            {
                field: "exerciseStatus", displayName: "Status", enableColumnMenu: false, enableCellEdit: false, type: "text", width: 150
            },
            {
                field: "dateTraded", displayName: "Date Traded", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: 150
            }
        ];

        vm.onClickToDetail = function (rowEntity) {
            var url = "/em/Administration/Transactions/Index#/Transactions/TransactionDetails/" +
                rowEntity.id +
                "/Detail";
            $window.open(url, '_self');
        };

        vm.isLongSharesEnabled = function () {
            return typeof $localStorage.userProfileLocal.enableLongShares === "boolean" &&
                $localStorage.userProfileLocal.enableLongShares;
        };

        vm.deleteExercise = function () {
            uiAlertsService.clearAlerts();

            var hasActiveLots = vm.selectedExercises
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

            var confirmMessage = 'Deleting exercise(s). Continue?';
            if (vm.isLongSharesEnabled()) {
                confirmMessage = 'Deleting exercise(s). Long Share lots associated with this transaction will also be deleted. Continue?';
            }

            $confirm({ text: confirmMessage }, { size: 'sm' }).then(function () {
                vm.isInitialized = false;

                const alert = {
                    type: "info",
                    message: "Deleting..."
                };
                uiAlertsService.addNewAlert(alert);

                var deletePromises = [];
                vm.selectedExercises.forEach(function (exercise) {
                    deletePromises.push(vm.grantService.deleteExercise(exercise.id));
                });

                $q.all(deletePromises).then(function (results) {
                    var deleteNum = 0;
                    results.forEach(function (result) {
                        if (result.successful) deleteNum++;
                    });
                    if (deleteNum === vm.selectedExercises.length) {
                        alert.type = 'success';
                        alert.message = 'Deleted all selected exercise(s).';
                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert(alert);
                    } else {
                        alert.type = 'warning';
                        alert.message = 'Unable to delete all selected exercise(s).';
                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert(alert);
                    }
                    vm.selectedExercises = [];
                    vm.isInitialized = true;
                    vm.grantService.isInitialized.initialized = false;
                    $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                }, function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                }).finally(function () {
                    vm.isInitialized = true;
                });
            });
        };

        function setupDateForExercises() {
            vm.gridOptions.data = vm.grantService.grant.exercises;
        };

        setupDateForExercises();

        $scope.$on("grantDataReady", function () {
            setupDateForExercises();
        });

        vm.isInitialized = true;


    }

})();