namespace admin.analytics {
    (function () {
        angular.module('admin.analytics').controller('adminAnalyticsCarveOutListController', ctrlFn);

        ctrlFn.$inject = ["$q", "$state", "$scope", "analyticsSvc", "uiAlertsService", "$confirm"];
        function ctrlFn($q, $state, $scope, analyticsSvc, uiAlertsService, $confirm) {
            var me = this;
            me.pageName = "Management Carve-Out";
            me.datasourcepromise = analyticsSvc.getCarveOuts();
            me.spinnerStatus = { active: true };
            me.selectedItems = [];

            me.transformer = function (data) {
                data.forEach(function (item) {
                    item.isCheckboxRemoved = item.totalAllocated > 0;
                });
                return data;
            }

            // column definitions to be passed into the list page directive
            me.columnDefs = [
                { field: 'carveOutName', displayName: 'CARVE-OUT NAME' },
                { field: 'carveOutBasis', displayName: 'CARVE-OUT BASIS', filter: { type: 'select' } },
                { field: 'totalAllocated', displayName: 'TOTAL ALLOCATED %', type: 'number' },
                { field: 'createdBy', displayName: 'CREATED BY' },
                {
                    field: 'createDate',
                    displayName: 'CREATE DATE',
                    cellFilter: "date:'MM/dd/yyyy'",
                    filterCellFiltered: true,
                    type: 'date',
                    cellClass: 'grid-align-center',
                    headerCellClass: 'grid-align-center'
                },
            ];

            me.createCarveOut = function () {
                window.location.href = "/em/Administration/Analytics/CarveOut#/NewCarveOut";
            }

            // delete selected Management Carve-Out(s)
            me.deleteCarveOut = function () {

                $confirm({ text: 'Selected Management Carve-Out(s) will be deleted. This cannot be reversed.' }, { size: 'sm' }).then(function () {
                    uiAlertsService.clearAlerts();
                    me.spinnerStatus.active = true;

                    var alert = {
                        type: 'info',
                        message: 'Deleting ' + me.selectedItems.length + ' Management Carve-Out(s)...'
                    }
                    uiAlertsService.addNewAlert(alert);

                    var promises = [];
                    me.selectedItems.forEach(function (item) {
                        promises.push(analyticsSvc.deleteCarveOut(item));
                    });

                    $q.all(promises).then(function (results) {
                        var successfulCount = 0;
                        var warningArray = [];
                        var originalIds = []; // id in this array should not be deleted and should be removed from the selectedGrants list so it won't disappear in the list
                        results.forEach(function (result) {
                            if (result.successful) successfulCount++;

                            if (result.successfulWithWarnings) {

                                if (result.warnings.length === 1 && warningArray.indexOf(result.warnings[0]) === -1) {
                                    warningArray.push(result.warnings[0]);
                                }
                                if (result.createdIds && result.createdIds[0] !== 0) {
                                    originalIds.push(result.createdIds[0]);
                                }
                            }
                        });

                        if (originalIds.length > 0) {
                            alert.type = 'warning';
                            alert.message = 'Unable to delete ' + originalIds.length + ' management carve-out(s).';
                        } else if (successfulCount === $scope.selectedItems.length) {
                            alert.type = 'success';
                            alert.message = 'Deleted ' + successfulCount + ' management carve-out(s).';
                        } else {
                            alert.type = 'danger';
                            alert.message = 'Error deleting management carve-out(s).';
                        }

                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert(alert);

                        if (warningArray.length > 0) {
                            uiAlertsService.createWarningAlerts(warningArray);
                        }

                        me.spinnerStatus.active = false;

                    }, function (err) {
                        uiAlertsService.clearAlerts(alert);
                        uiAlertsService.createErrorAlert(err);
                        me.spinnerStatus.active = false;
                    });
                });
            }

            // action list to be passed into the list page directive
            me.actionList = [
                {
                    displayName: 'NEW CARVE-OUT',
                    action: me.createCarveOut,
                    safeForReadOnly: false
                },
                {
                    displayName: 'DELETE SELECTED',
                    action: me.deleteCarveOut,
                    disabled: true,
                    safeForReadOnly: false
                },
            ];

            $scope.$watch(() => me.selectedItems.length, function (newValue, oldValue) {
                me.actionList.forEach(function (item) {
                    if (item.displayName === 'DELETE SELECTED') {
                        item.disabled = newValue === 0;
                    }
                });
            });
        }
    })();
}
