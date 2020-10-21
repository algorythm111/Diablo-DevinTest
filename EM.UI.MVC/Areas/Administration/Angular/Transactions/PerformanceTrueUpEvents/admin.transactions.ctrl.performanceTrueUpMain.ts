(function () {
    angular.module("admin.transactions").controller("adminTransactionsPerformanceTrueUpController", serviceFn);

    serviceFn.$inject = ["performanceTrueUpService", "$window", "$scope", "uiAlertsService", "$confirm", "$state", "$q"];

    function serviceFn(performanceTrueUpService, $window, $scope, uiAlertsService, $confirm, $state, $q) {
        var vm = this;
        vm.performanceTrueUpService = performanceTrueUpService;
        vm.pageName = "Events";
        vm.datasourcepromise = getDataSourcePromise();
        vm.selectedRows = [];
        vm.spinnerStatus = { active: false };

        vm.columnDefs = [
            { field: 'name', displayName: 'NAME', visible: true },
            { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true },
            { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true },
            { field: 'awardType', displayName: 'GRANT TYPE', visible: true, filter: { type: 'select' } },
            { field: 'awardDate', displayName: 'GRANT DATE', visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'vestDate', displayName: 'VEST DATE', visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'trueUpProcessedDate', displayName: 'TRUE UP PROCESSED DATE', visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'eventTargetShares', displayName: 'TOTAL EVENT TARGET SHARES', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: vm.performanceTrueUpService.formatShareNumber() },
            { field: 'finalPerformanceFactor', displayName: 'FINAL PERF FACTOR', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header' },
            { field: 'cancelledShares', displayName: 'TOTAL CANCELLED SHARES', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: vm.performanceTrueUpService.formatShareNumber() },
            { field: 'incrementalShares', displayName: 'TOTAL INCREMENTAL SHARES', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: vm.performanceTrueUpService.formatShareNumber() },
            { field: 'totalShares', displayName: 'TOTAL SHARES AFTER FACTOR APPLIED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: vm.performanceTrueUpService.formatShareNumber() }
        ];

        vm.actionList = [
            {
                displayName: 'DELETE SELECTED',
                action: resetPerformanceTrueUpEvents,
                disabled: true,
                safeForReadOnly: false
            }
        ];

        // add isCheckboxRemoved to the data resolved, this can also be done through transformer()
        function getDataSourcePromise() {
            var listPromise = $q.defer();
            var getPromise = performanceTrueUpService.getProcessedPerformanceTrueUps();
            getPromise.then(function (result) {
                var dataList = result.data;
                dataList.forEach(function (item) {
                    item.isCheckboxRemoved = !item.deleteFlag;
                });
                listPromise.resolve(dataList);
            });
            getPromise.catch(function (err) {
                listPromise.reject(err);
            });

            return listPromise.promise;
        }

        function resetPerformanceTrueUpEvents() {
            $confirm({ text: 'Deleting the selected event(s) is permanent and cannot be undone. Continue?' }, { size: 'sm' }).then(function () {
                uiAlertsService.clearAlerts();
                vm.spinnerStatus.active = true;

                var alert = {
                    type: 'info',
                    message: 'Deleting ' + vm.selectedRows.length + ' event(s)...'
                }
                uiAlertsService.addNewAlert(alert);
                var vestingScheduleIdsForTrueUp = _.pluck(vm.selectedRows, "id");
                var promise = performanceTrueUpService.resetPerformanceTrueUpEvents(vestingScheduleIdsForTrueUp);
                promise.then(function () {
                    uiAlertsService.clearAlerts();
                    alert.type = 'success';
                    alert.message = 'Deleted the selected event(s) successfully.';
                    uiAlertsService.addNewAlert(alert);
                    vm.callingDataPagerDirFn();
                });
                promise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                promise.finally(function () {
                    $state.reload();
                    vm.spinnerStatus.active = false;
                });
            });
        }

        $scope.$watch(function () {
            return vm.selectedRows;
        }, function () {

            vm.actionList[0].disabled = vm.selectedRows.length === 0;
        });
    }
})();