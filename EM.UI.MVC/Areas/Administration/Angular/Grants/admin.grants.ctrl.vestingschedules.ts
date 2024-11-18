(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsVestingSchedulesController', ctrlFn);

    ctrlFn.$inject = ["grantService", "$scope", "uiAlertsService", "$uibModal", "validationService", "$confirm", "$localStorage"];
    function ctrlFn(grantService, $scope, uiAlertsService, $uibModal, validationService, $confirm, $localStorage) {
        var vm = this;
        vm.grantService = grantService;
        vm.valSvc = validationService;

        var storage = $localStorage["userProfileLocal"];

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        vm.selectedScheduleIndex = -1;


        // column definitions to be passed into the list page directive
        var columnDefs = [
            { field: 'segmentNumber', displayName: 'SEGMENT NUMBER', visible: true, enableColumnMenu: false, enableCellEdit: false, headerCellClass: 'grant-grid-align-number-header', cellClass: 'grant-grid-align-number-cell' },
            { field: 'shares', displayName: 'SHARES', visible: true, enableColumnMenu: false, enableCellEdit: false, headerCellClass: 'grant-grid-align-number-header', cellClass: 'grant-grid-align-number-cell', cellFilter: vm.grantService.formatShareNumber() },
            { field: 'vestFrequency', displayName: 'FREQUENCY', visible: true, enableColumnMenu: false, enableCellEdit: false },
            { field: 'vestDate', displayName: 'VEST DATE', visible: true, enableColumnMenu: false, enableCellEdit: false, cellFilter: 'date:\'MM/dd/yyyy\'', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', filterCellFiltered: true }
        ];


        //vm.gridOptions = {
        //    columnDefs: columnDefs
        //};

        vm.gridOptions = {
            columnDefs: columnDefs,
            enableSelectAll: false,
            enableCellEditOnFocus: false,
            onRegisterApi: function (gridApi) {
                vm.gridApi = gridApi;
            }
        };

        vm.loadVestingScheduleDetail = function (index) {
            if (typeof vm.grantService.schedule.vestingSchedules !== 'undefined') {
                vm.selectedScheduleIndex = index;
                var schedule = vm.grantService.schedule.vestingSchedules[index];
                vm.gridOptions.data = schedule.vestingSegments;
            }
        };

        //vm.loadVestingScheduleDetail(vm.selectedScheduleIndex);

        vm.editSchedule = function () {
            uiAlertsService.clearAlerts();

            var modalNotification = $uibModal.open({
                templateUrl:
                    "/em/Areas/Administration/Angular/Grants/admin.grants.modal.vestingschedule.cancellationNotification.html",
                controller: "vestingCancellationNotification",
                controllerAs: "ctrl",
                size: "RS-delete-events"
            });

            modalNotification.result.then(function() {
                var modalInstance = $uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/Grants/admin.grants.modal.vestingschedules.edit.html',
                    controller: 'adminGrantsVestingScheduleEditController',
                    controllerAs: 'ctrl',
                    size: 'grant-vestingschedule',
                    resolve: {
                        param: function () {
                            return { 'awardNumber': vm.grantService.schedule.awardNumber, 'vestingStartDate': new Date(vm.grantService.schedule.vestingSchedules[0].vestingStart), 'schedule': vm.grantService.schedule.vestingSchedules[vm.selectedScheduleIndex] };
                        }
                    }
                });

                modalInstance.result.then(function (results) {
                    vm.grantService.isInitialized.initialized = false;
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavingAlert();
                    //send notification to the target group
                    var modifyPromise = vm.grantService.modifyVestingSchedule(results.schedule);
                    modifyPromise.then(function (resp) {
                        if (!resp.successful) {
                            uiAlertsService.createErrorAlert(resp.errors[0]);
                            return;
                        }
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();

                        if (resp.successfulWithWarnings) {
                            uiAlertsService.createWarningAlerts(resp.warnings);
                        }

                        $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                    });
                    modifyPromise.catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                        if (err.data.errors.indexOf('Error modifying Vesting Schedule.') < 0) {
                            $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                        } else {
                            vm.grantService.isInitialized.initialized = true;
                        }
                    });

                });
            });
        };

        vm.newSchedule = function () {

            uiAlertsService.clearAlerts();
            var dates = [];

            if (vm.grantService.schedule.vestingSchedules.length > 0) {

                vm.grantService.schedule.vestingSchedules.forEach(function(item) {
                    dates.push(new Date(item.vestingStart).setHours(0, 0, 0, 0));
                });

                var modalInstance = $uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/Grants/admin.grants.modal.vestingschedules.new.html',
                    controller: 'adminGrantsVestingScheduleNewController',
                    controllerAs: 'ctrl',
                    windowClass: 'grant-vestingschedule',
                    resolve: {
                        dates: function() {
                            return dates;
                        }
                    }
                });

                modalInstance.result.then(function(asOf) {
                    vm.grantService.isInitialized.initialized = false;
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavingAlert();

                    var schedule = angular.copy(vm.grantService.schedule.vestingSchedules[vm.grantService.schedule.vestingSchedules.length - 1]);
                    schedule.vestingStart = asOf;
                    var createSchedulePromise = vm.grantService.createNewVestingSchedule(schedule);
                    createSchedulePromise.then(function(resp) {
                        
                        if (!resp.successful) {
                            uiAlertsService.createErrorAlert(resp.errors[0]);
                            return;
                        }

                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();

                        if (resp.successfulWithWarnings) {
                            uiAlertsService.createWarningAlerts(resp.warnings);
                        }

                        $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                    });
                    createSchedulePromise.catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                        vm.grantService.isInitialized.initialized = true;
                    });
                });
            }
        };

        vm.deleteSelected = function() {
            uiAlertsService.clearAlerts();
            $confirm({ text: 'Deleting Vesting Schedule and associated Vesting Schedule Segments is permanent and cannot be undone.' },
                { size: 'sm' })
                .then(function () {
                    vm.grantService.isInitialized.initialized = false;
                    var alert = {
                        type: 'info',
                        message: 'Deleting ...'
                    };
                    uiAlertsService.addNewAlert(alert);
                    var schedule = vm.grantService.schedule.vestingSchedules[vm.selectedScheduleIndex];
                    var promise = vm.grantService.deleteVestingSchedule(schedule.id, new Date(schedule.vestingStart));
                    promise.then(function () {
                        uiAlertsService.clearAlerts();
                        var alert = {
                            type: 'success',
                            message: 'Deleted ...'
                        };
                        uiAlertsService.addNewAlert(alert);
                        $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                    });
                    promise.catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                        vm.grantService.isInitialized.initialized = true;
                    });
                });
        };

        //set up action lists
        vm.actionList = [
            {
                displayName: "MODIFY VESTING SCHEDULE",
                action: vm.editSchedule,
                //disabled: $localStorage.userProfileLocal.securityLevel < 2
                disabled: angular.isDefined(storage) &&
                    angular.isDefined(storage["readOnlyMenusPerRole"]) &&
                    storage["readOnlyMenusPerRole"].length > 0 &&
                    storage["readOnlyMenusPerRole"].indexOf(window.currentContext.get()) > -1 ||
                    $localStorage.userProfileLocal.securityLevel < 2
            }, {
                displayName: "NEW VESTING SCHEDULE",
                action: vm.newSchedule,
                disabled: false,
                safeForReadOnly: false
            }, {
                displayName: "DELETE SCHEDULE",
                action: vm.deleteSelected,
                disabled: true,
                safeForReadOnly: false
            }
        ];

        $scope.$on('grantDataReady', function () {
            vm.selectedScheduleIndex = vm.grantService.schedule.vestingSchedules.length - 1;
            vm.loadVestingScheduleDetail(vm.selectedScheduleIndex);
            vm.grantService.isInitialized.initialized = true;
        });

        $scope.$watch(function () {
            return vm.selectedScheduleIndex;
        },
            function () {

                if (angular.isDefined(storage) &&
                    angular.isDefined(storage["readOnlyMenusPerRole"]) &&
                    storage["readOnlyMenusPerRole"].length > 0 &&
                    storage["readOnlyMenusPerRole"].indexOf(window.currentContext.get()) > -1 ||
                    $localStorage.userProfileLocal.securityLevel < 2) return;

                if (typeof vm.grantService.schedule.vestingSchedules === 'undefined') {
                    vm.actionList.forEach(function (item) {
                        item.disabled = true;
                    });
                    return;
                }

                if (vm.grantService.grant.isHybridModel) {
                    vm.actionList.forEach(function (item) {
                        if (item.displayName === "NEW VESTING SCHEDULE") {
                            item.disabled = false;
                        } else {
                            item.disabled = true;
                        }
                    });
                }
                else if (vm.grantService.schedule.vestingSchedules.length === 1) {
                    vm.actionList.forEach(function (item) {
                        if (item.displayName === "DELETE SCHEDULE") {
                            item.disabled = true;
                        } else {
                            item.disabled = false;
                        }
                    });
                }
                else if (vm.selectedScheduleIndex === vm.grantService.schedule.vestingSchedules.length - 1) {
                    vm.actionList.forEach(function (item) {
                        if (item.displayName === "DELETE SCHEDULE") {
                            var segment = _.find(vm.grantService.schedule.vestingSchedules[vm.selectedScheduleIndex - 1]
                                .vestingSegments,
                                function (seg) {
                                    if (seg.datePerformanceFactorApplied) {
                                        return true;
                                    } else {
                                        return false;
                                    }
                                });
                            
                            if (segment && segment.vestDate > new Date(vm.grantService.schedule.vestingSchedules[vm.selectedScheduleIndex].vestingStart)) {
                                item.disabled = true;
                            } else {
                                item.disabled = false;
                            }

                        } else {
                            item.disabled = false;
                        }
                    });
                }
                else {
                    vm.actionList.forEach(function (item) {
                        if (item.displayName === "NEW VESTING SCHEDULE") {
                            item.disabled = false;
                        } else {
                            item.disabled = true;
                        }
                    });
                }
            });

        var watchInitialize =
            $scope.$watch(function () {
                return vm.grantService.isInitialized.initialized;
            },
            function () {
                if (vm.grantService.isInitialized.initialized) {
                    if (typeof vm.grantService.schedule.vestingSchedules !== 'undefined') {
                        vm.selectedScheduleIndex = vm.grantService.schedule.vestingSchedules.length - 1;
                        vm.loadVestingScheduleDetail(vm.selectedScheduleIndex);
                        watchInitialize();
                    } else {
                        vm.selectedScheduleIndex = 0;
                        vm.loadVestingScheduleDetail(vm.selectedScheduleIndex);
                        watchInitialize();
                    }
                }
            });

    };

})();