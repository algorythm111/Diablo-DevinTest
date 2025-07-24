(() => {

    angular.module('admin.grants').controller('adminGrantsVestingSchedulesController', ctrlFn);
    ctrlFn.$inject = ["grantService", "$scope", "uiAlertsService", "$uibModal", "validationService", "$confirm", "$localStorage"];

    function ctrlFn(grantService: GrantService, $scope: ng.IScope, uiAlertsService: uic.UiAlertsService, $uibModal: ng.ui.bootstrap.IModalService,
        validationService: ValidationService, $confirm: IConfirmFactory, $localStorage: LocalStorageService) {
        const vm = this;
        vm.grantService = grantService;
        vm.valSvc = validationService;

        const storage: UserProfileLocalStorage = $localStorage["userProfileLocal"];

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        vm.selectedScheduleIndex = -1;

        // column definitions to be passed into the list page directive
        var columnDefs = [
            { field: 'segmentNumber', displayName: 'SEGMENT NUMBER', visible: true, enableColumnMenu: false, enableCellEdit: false, headerCellClass: 'grant-grid-align-number-header', cellClass: 'grant-grid-align-number-cell' },
            {
                field: 'shares',
                visible: true,
                enableColumnMenu: false,
                enableCellEdit: false,
                enableSorting: true,
                headerCellClass: 'grant-grid-align-number-header',
                cellClass: 'grid-align-center',
                headerCellTemplate: `
                    <div
                        class="ui-grid-header-cell grants-shares"
                        ng-class="{'sortable': col.sortable !== false}"
                        ng-click="col.sortable !== false && col.sort()"
                        ui-grid-one-bind-title="col.displayName">
                        <span>SHARES</span>
                        <span class="text-muted" ng-if="grid.appScope.vm.grantService.enableRetirementEligibilityRule && grid.appScope.vm.hasAnyReShares">
                            (RE SHARES)
                        </span>
                        <span ui-grid-visible="col.sort.direction" class="ui-grid-sortarrow text-muted" aria-hidden="true">
                            <i ng-class="{ 'ui-grid-icon-up-dir': col.sort.direction === 'asc', 'ui-grid-icon-down-dir': col.sort.direction === 'desc' }"></i>
                        </span>
                    </div>
                `,
                cellTemplate: `
                    <div class="ui-grid-cell-contents">
                        {{ COL_FIELD }}
                        <span class="text-muted" ng-if="grid.appScope.vm.grantService.enableRetirementEligibilityRule && row.entity.retirementEligibleShares">
                            ({{ row.entity.retirementEligibleShares }})
                        </span>
                    </div>`
            },
            { field: 'vestFrequency', displayName: 'FREQUENCY', visible: true, enableColumnMenu: false, enableCellEdit: false },
            { field: 'vestDate', displayName: 'VEST DATE', visible: true, enableColumnMenu: false, enableCellEdit: false, cellFilter: 'companyDate', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', filterCellFiltered: true }
        ];

        vm.gridOptions = {
            columnDefs: columnDefs,
            enableSelectAll: false,
            enableCellEditOnFocus: false,
            onRegisterApi: (gridApi: uiGrid.IGridApi) => {
                vm.gridApi = gridApi;
            }
        };

        vm.loadVestingScheduleDetail = (index: number) => {
            if (typeof vm.grantService.schedule.vestingSchedules !== 'undefined') {
                vm.selectedScheduleIndex = index;
                var schedule = vm.grantService.schedule.vestingSchedules[index];
                vm.gridOptions.data = schedule.vestingSegments;
                vm.hasAnyReShares = (schedule.vestingSegments || []).some(seg => seg.retirementEligibleShares > 0);
                ($scope as any).vm = vm;
            }
        };

        vm.editSchedule = () => {
            uiAlertsService.clearAlerts();

            var modalNotification = $uibModal.open({
                templateUrl:
                    "/em/Areas/Administration/Angular/Grants/admin.grants.modal.vestingschedule.cancellationNotification.html",
                controller: "vestingCancellationNotification",
                controllerAs: "ctrl",
                size: "RS-delete-events"
            });

            modalNotification.result.then(() => {
                var modalInstance = $uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/Grants/admin.grants.modal.vestingschedules.edit.html',
                    controller: 'adminGrantsVestingScheduleEditController',
                    controllerAs: 'ctrl',
                    size: 'grant-vestingschedule',
                    resolve: {
                        param: () => {
                            return { 'awardNumber': vm.grantService.schedule.awardNumber, 'vestingStartDate': new Date(vm.grantService.schedule.vestingSchedules[0].vestingStart), 'schedule': vm.grantService.schedule.vestingSchedules[vm.selectedScheduleIndex] };
                        }
                    }
                });

                modalInstance.result.then((results: any) => {
                    vm.grantService.isInitialized.initialized = false;
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavingAlert();
                    //send notification to the target group
                    var modifyPromise = vm.grantService.modifyVestingSchedule(results.schedule);
                    modifyPromise.then((resp: any) => {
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
                    modifyPromise.catch((err: any) => {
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

        vm.newSchedule = () => {
            // Don't allow new vesting schedules if enhanced ISO $100K feature flag is enabled
            if (grantService.grant.awardType === "ISO" && storage.enableEnhancedIsoAdjustment) {
                return;
            }

            uiAlertsService.clearAlerts();
            var dates = [];

            if (vm.grantService.schedule.vestingSchedules.length > 0) {

                vm.grantService.schedule.vestingSchedules.forEach((item: any) => {
                    dates.push(new Date(item.vestingStart).setHours(0, 0, 0, 0));
                });

                var modalInstance = $uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/Grants/admin.grants.modal.vestingschedules.new.html',
                    controller: 'adminGrantsVestingScheduleNewController',
                    controllerAs: 'ctrl',
                    windowClass: 'grant-vestingschedule',
                    resolve: {
                        dates: () => {
                            return dates;
                        }
                    }
                });

                modalInstance.result.then((asOf: any) => {
                    vm.grantService.isInitialized.initialized = false;
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavingAlert();

                    var schedule = angular.copy(vm.grantService.schedule.vestingSchedules[vm.grantService.schedule.vestingSchedules.length - 1]);
                    schedule.vestingStart = asOf;
                    var createSchedulePromise = vm.grantService.createNewVestingSchedule(schedule);
                    createSchedulePromise.then((resp: any) => {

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
                    createSchedulePromise.catch((err: any) => {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                        vm.grantService.isInitialized.initialized = true;
                    });
                });
            }
        };

        vm.deleteSelected = () => {
            uiAlertsService.clearAlerts();
            $confirm({ text: 'Deleting Vesting Schedule and associated Vesting Schedule Segments is permanent and cannot be undone.' },
                { size: 'sm' })
                .then(() => {
                    vm.grantService.isInitialized.initialized = false;
                    const alert: IAlert = {
                        type: 'info',
                        message: 'Deleting ...'
                    };
                    uiAlertsService.addNewAlert(alert);
                    const schedule = vm.grantService.schedule.vestingSchedules[vm.selectedScheduleIndex];
                    const promise = vm.grantService.deleteVestingSchedule(schedule.id, new Date(schedule.vestingStart));
                    promise.then(() => {
                        uiAlertsService.clearAlerts();
                        const alert: IAlert = {
                            type: 'success',
                            message: 'Deleted ...'
                        };
                        uiAlertsService.addNewAlert(alert);
                        $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                    });
                    promise.catch((err: any) => {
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
                disabled: grantService.grant.grantHasTerminationWithProration ||(angular.isDefined(storage) &&
                    angular.isDefined(storage["readOnlyMenusPerRole"]) &&
                    storage["readOnlyMenusPerRole"].length > 0 &&
                    storage["readOnlyMenusPerRole"].indexOf(window.currentContext.get()) > -1 ||
                    $localStorage.userProfileLocal.securityLevel < 2 ) 
            }, {
                displayName: "NEW VESTING SCHEDULE",
                action: vm.newSchedule,
                disabled: grantService.grant.grantHasTerminationWithProration ||( grantService.grant.awardType === 'ISO' && storage.enableEnhancedIsoAdjustment ) ,
                safeForReadOnly: false
            }, {
                displayName: "DELETE SCHEDULE",
                action: vm.deleteSelected,
                disabled: true,
                safeForReadOnly: false
            }
        ];

        /**
         * Utility function that determines if the specified action menu item should be disabled.
         * @param actionItem The action item object to check.
         * @param defaultValue A boolean value that defaults to false that is used if no other conditions are met.
         */
        const shouldDisableActionItem = (actionItem: any, defaultValue = false): boolean => {
            if ( (grantService.grant.awardType === "ISO" && actionItem.displayName === "NEW VESTING SCHEDULE")) {
                return storage.enableEnhancedIsoAdjustment;
            }
            return defaultValue || grantService.grant.grantHasTerminationWithProration;
        };

        $scope.$on('grantDataReady', () => {
            vm.selectedScheduleIndex = vm.grantService.schedule.vestingSchedules?.length - 1;
            vm.loadVestingScheduleDetail(vm.selectedScheduleIndex);
            vm.grantService.isInitialized.initialized = true;
        });


        $scope.$watch(() => vm.selectedScheduleIndex,
            () => {
                if (angular.isDefined(storage) &&
                    angular.isDefined(storage["readOnlyMenusPerRole"]) &&
                    storage["readOnlyMenusPerRole"].length > 0 &&
                    storage["readOnlyMenusPerRole"].indexOf(window.currentContext.get()) > -1 ||
                    $localStorage.userProfileLocal.securityLevel < 2) return;

                if (vm.grantService.grant.isHybridModel) {
                    vm.actionList.forEach((item: any) => {
                        if (item.displayName === "NEW VESTING SCHEDULE") {
                            item.disabled = shouldDisableActionItem(item);
                        } else {
                            item.disabled = true;
                        }
                    });
                } else if (vm.grantService.schedule.vestingSchedules?.length === 1) {
                    vm.actionList.forEach((item: any) => {
                        if (item.displayName === "DELETE SCHEDULE") {
                            item.disabled = true;
                        }
                    });
                } else if (vm.selectedScheduleIndex === vm.grantService.schedule.vestingSchedules?.length - 1) {
                    vm.actionList.forEach((item: any) => {
                        if (item.displayName === "DELETE SCHEDULE") {
                            var segment = _.find(vm.grantService.schedule.vestingSchedules[vm.selectedScheduleIndex - 1]
                                .vestingSegments,
                                (seg) => {
                                    return !!seg.datePerformanceFactorApplied;
                                });

                            if (segment && segment.vestDate > new Date(vm.grantService.schedule.vestingSchedules[vm.selectedScheduleIndex].vestingStart)) {
                                item.disabled = true;
                            } else {
                                item.disabled =  false;
                            }

                            if (vm.grantService.grant.grantHasTerminationWithProration) {
                                item.disabled = true;
                            }
                        } else {
                            item.disabled = shouldDisableActionItem(item);
                        }
                    });
                } else {
                    vm.actionList.forEach((item: any) => {
                        if (item.displayName === "NEW VESTING SCHEDULE") {
                            item.disabled = shouldDisableActionItem(item);
                        } else {
                            item.disabled = true;
                        }
                    });
                }
            });

        const watchInitialize =
            $scope.$watch(() => vm.grantService.isInitialized.initialized,
                () => {
                    if (vm.grantService.isInitialized.initialized) {
                        if (typeof vm.grantService.schedule.vestingSchedules !== 'undefined') {
                            vm.selectedScheduleIndex = vm.grantService.schedule.vestingSchedules.length - 1;
                        } else {
                            vm.selectedScheduleIndex = 0;
                        }

                        vm.loadVestingScheduleDetail(vm.selectedScheduleIndex);
                        watchInitialize();
                    }
                }
            );
    }
})();
