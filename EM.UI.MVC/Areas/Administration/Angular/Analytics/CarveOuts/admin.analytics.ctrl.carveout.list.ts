(function () {
    angular.module('admin.analytics').controller('adminCarveOutListController', ctrlFn);

    ctrlFn.$inject = ["$q", "$state", "$scope", "analyticsService", "uiAlertsService", "$confirm"];
    function ctrlFn($q, $state, $scope, analyticsService, uiAlertsService, $confirm) {

        currentContext.set("ADMINISTRATION.ANALYTICS");

        var me = this;
        me.pageName = "Management Carve-Out";
        me.datasourcepromise = analyticsService.getCarveOuts();
        me.spinnerStatus = { active: true };
        me.selectedItems = [];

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

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'carveOutName', displayName: 'CARVE-OUT NAME', visible: true },
            { field: 'carveBasis', displayName: 'CARVE-OUT BASIS', visible: true },
            { field: 'totalAllocated', displayName: 'TOTAL ALLOCATED %', visible: true },
            { field: 'createdBy', displayName: 'CREATED BY', visible: true },
            {
                field: 'createDate',
                displayName: 'CREATE DATE',
                visible: true,
                cellFilter: "date:'MM/dd/yyyy'",
                filterCellFiltered: true,
                type: 'date',
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
        ];

        me.createCarveOut = function () {
            $state.go("CarveOuts.Details");
        }

        // delete selected Management Carve-Out(s)
        me.deleteCarveOut = function () {

            $confirm({ text: 'Selected Management Carve-Out(s) will be deleted. This cannot be reversed.' }, { size: 'sm' }).then(function () {
                uiAlertsService.clearAlerts();
                me.spinnerStatus.active = true;

                var alert = {
                    type: 'info',
                    message: 'Deleting ' + me.selectedItems.length + ' management Carve-Out(s)...'
                }
                uiAlertsService.addNewAlert(alert);

                var promises = [];
                me.selectedItems.forEach(function (item) {
                    promises.push(analyticsService.deleteManagementCarveOut(item));
                });

                $q.all(promises).then(function (results) {
                    var successfulCount = 0;
                    var warningArray = [];
                    var originalGrantIds = []; // id in this array should not be deleted and should be removed from the selectedGrants list so it won't disappear in the list
                    results.forEach(function (result) {
                        if (result.successful) successfulCount++;

                        if (result.successfulWithWarnings) {

                            if (result.warnings.length === 1 && warningArray.indexOf(result.warnings[0]) === -1) {
                                warningArray.push(result.warnings[0]);
                            }
                            if (result.createdIds && result.createdIds[0] !== 0) {
                                originalGrantIds.push(result.createdIds[0]);
                            }
                        }
                    });

                    if (originalGrantIds.length > 0) {
                        alert.type = 'warning';
                        alert.message = 'Unable to delete ' + originalGrantIds.length + ' grant(s).';
                    } else if (successfulCount === $scope.selectedGrants.length) {
                        alert.type = 'success';
                        alert.message = 'Deleted ' + successfulCount + ' grant(s).';
                    } else {
                        alert.type = 'danger';
                        alert.message = 'Error deleting grant(s).';
                    }

                    uiAlertsService.clearAlerts();

                    uiAlertsService.addNewAlert(alert);

                    if (warningArray.length > 0) {
                        uiAlertsService.createWarningAlerts(warningArray);
                    }

                    me.callingDataPagerDirFn();

                    me.spinnerStatus.active = false;

                }, function (err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                    me.spinnerStatus.active = false;

                });
            });
        }

        $scope.$watch('ctrl.selectedItems', function (newValue, oldValue) {
            me.actionList.forEach(function (item) {
                if (item.displayName === 'DELETE SELECTED') {
                    item.disabled = newValue === 0;
                }
            });
        });
    }
})();