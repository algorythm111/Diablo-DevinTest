(function () {

    'use strict';

    angular.module("settings.util")
    .controller("settingsPerformanceCycleController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["perfcyclesSvc", "uiAlertsService", "$uibModal", "$scope", "$timeout", "$confirm", "$state", "utilitiesMainSvc", "$q"];
    function ctrlFn(perfcyclesSvc, uiAlertsService, $uibModal, $scope, $timeout, $confirm, $state, utilitiesMainSvc, $q) {

        $scope.selectedSchedules = { rows: []};

        var vm = this;
        vm.perfcyclesSvc = perfcyclesSvc;
        vm.pageName = "Performance Cycle Parameters";
        vm.spinnerStatus = {
            active: true
        }
        vm.refreshAfterDelDirFn = null;

        utilitiesMainSvc.isInitialized.intialized = true;

        // column definitions
        vm.columnDefs = [
            { field: 'scheduleNumber', displayName: 'SCHEDULE NUMBER',visible: true, enableColumnMenu: false },
            { field: 'cycleScheduleName', displayName: 'SCHEDULE NAME', visible: true, enableColumnMenu: false },
            { field: 'performanceAwardType', displayName: 'TYPE', visible: true, enableColumnMenu: false },
            { field: 'useGrantDateForCycleStartFlag', displayName: 'GRANT DATE USED FOR CYCLE START DATE', visible: true, enableColumnMenu: false, type: 'text' },
            { field: 'cycleStartDate', displayName: 'CYCLE START DATE', visible: true, enableColumnMenu: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
        ];

        vm.datasourcePromise = getDataSourcePromise();

        vm.createNewSchedule = function() {
            $state.go("PerformanceCycles.newPerfcycle");
        }

        vm.setRefreshAfterDelFn = function (directiveFn) {
            vm.refreshAfterDelDirFn = directiveFn;
        };

        // delete schedules
        vm.deleteSchedules = function () {
            $confirm({ text: 'Deleting the selected schedule(s) cannot be reversed. Continue?' },
                { size: 'sm' })
                .then(function () {

                    var alert = {
                        type: 'info',
                        message: 'Deleting ' + $scope.selectedSchedules.rows.length + " schedule(s)."
                    };

                    vm.spinnerStatus.active = true;
                    uiAlertsService.clearAlerts();
                     
                    uiAlertsService.addNewAlert(alert);

                    var promises = [];
                    $scope.selectedSchedules.rows.forEach(function (selectedSchedule) {

                        promises.push(perfcyclesSvc.deletePerfcycleParameter(selectedSchedule.id));
                    });

                    $q.all(promises).then(function (results) {
                        var successfulCount = 0;

                        results.forEach(function (result) {
                            if (result.successful) successfulCount++;
                        });

                        if (successfulCount === $scope.selectedSchedules.rows.length) {
                            alert.type = 'success';
                            alert.message = 'Deleted ' + successfulCount + ' schedule(s).';
                        }
                        else {
                            alert.type = 'warning';
                            alert.message = 'Unable to delete all schedule(s).';
                        }
                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert(alert);
                        vm.refreshAfterDelDirFn();
                        vm.spinnerStatus.active = false;

                    }, function (err) {
                        uiAlertsService.clearAlerts(err);
                        uiAlertsService.createErrorAlert(err);
                        vm.spinnerStatus.active = false;

                    });

                });
        }

        // row on click to schedule detail 
        vm.clickToScheduleDetail = function (rowEntity) {
            $state.go("PerformanceCycles.Details", { id: rowEntity.id });
        }


        // action list
        vm.actionList = [
            {
                displayName: 'NEW SCHEDULE',
                action: vm.createNewSchedule,
                safeForReadOnly: false
            },
            {
                displayName: 'DELETE SELECTED',
                action: vm.deleteSchedules,
                safeForReadOnly: false
            }
        ];

        // add isCheckboxRemoved to the data resolved, this can also be done through transformer()
        function getDataSourcePromise() {
            var listPromise = $q.defer();
            var getPromise = perfcyclesSvc.getPerfcycleParameter();
            getPromise.then(function (result) {
                var dataList = result.data;
                dataList.forEach(function (item) {
                    item.isCheckboxRemoved = item.isAssignedToGrant;
                });
                listPromise.resolve(dataList);
            });
            getPromise.catch(function (err) {
                listPromise.reject(err);
            });

            return listPromise.promise;
        }


    }
})();