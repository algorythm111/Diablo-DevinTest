(function() {
    angular.module("settings.esppplans").controller("settingsEsppPlanController", ctrlFn);
    ctrlFn.$inject = ["esppPlansService", "$confirm", "uiAlertsService", "$scope", "$q", "profileState"];

    function ctrlFn(esppPlansService, $confirm,uiAlertsService, $scope, $q, profileState) {
        var me = this;
        me.esppPlanService = esppPlansService;
        me.showErrorMsg = false;
        me.spinnerStatus = { active: true };
        me.refreshAfterDelDirFn = null;
        // selected plans
        $scope.selectedEsppPlans = [];
        me.profile = profileState.storage;
        me.roleId = me.profile.roleId;

        currentContext.set("SETTINGS.ESPPPLANS");

        // data to be passed into the list page directive
        me.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        me.pageName = "ESPP Plans";

        me.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                // modify data here
                if (item.offeringPeriodDurationMonths) {
                    item.offeringPeriodDurationMonths = item.offeringPeriodDurationMonths + (item.offeringPeriodUnits==="D"?" Day(s)":" Month(s)");
                }
                newData.push(item);
            });
            return newData;
        }


        me.columnDefs = [
            { field: 'planName', displayName: 'PLAN NAME', visible: true },
            { field: 'planNumber', displayName: 'PLAN NUMBER', type: 'number', visible: true },
            { field: 'effectiveDate', cellFilter: 'datetimeformat', displayName: 'EFFECTIVE DATE', type: 'date', visible: true, filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'expirationDate', cellFilter: 'datetimeformat', displayName: 'EXPIRATION DATE', type: 'date', visible: true, filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'offeringPeriodDurationMonths', displayName: 'OFFERING DURATION', visible: true, filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'reserveShares', displayName: 'RESERVE SHARES',type: 'number',visible: true, cellFilter: 'number', filterCellFiltered: false,cellClass: 'grid-align-number-right',headerCellClass: 'grid-align-number-right-header'}
        ];


        // functions MUST appear above the action list due to hoisting issues
        me.newEsppPlan = function () {
            // redirect to the MVC controller
            window.location.href = '/em/Settings/EsppPlans/Detail#/Profile';
        }
        me.deletePlan = function () {
            $confirm({ text: 'Deleting a Plan is permanent and cannot be undone. All data associated with the Plan will also be permanently deleted. Do you want to proceed?' }, { size: 'sm' }).then(function () {
                uiAlertsService.clearAlerts();
                me.spinnerStatus.active = true;

                var alert = {
                    type: 'info',
                    message: 'Deleting ' + $scope.selectedPlans.length + ' plan(s)...'
                }
                uiAlertsService.addNewAlert(alert);

                var promises = [];
                $scope.selectedPlans.forEach(function (plan) {

                    promises.push(esppPlansService.deletePlan(plan.id));
                });

                $q.all(promises).then(function (results) {
                    var successfulCount = 0;

                    results.forEach(function (result) {
                        if (result.successful) successfulCount++;
                    });

                    if (successfulCount === $scope.selectedPlans.length) {
                        alert.type = 'success';
                        alert.message = 'Deleted ' + successfulCount + ' plan(s).';
                    }
                    else {
                        alert.type = 'warning';
                        alert.message = 'Unable to delete all plan(s).';
                    }
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);

                    me.refreshAfterDelDirFn();

                    me.spinnerStatus.active = false;

                }, function (err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                    me.spinnerStatus.active = false;

                });
            });

        }

        me.setRefreshAfterDelFn = function (directiveFn) {
            me.refreshAfterDelDirFn = directiveFn;
        };

        // action list to be passed into the list page directive
        me.actionList = [
            {
                displayName: 'New ESPP Plan',
                action: me.newEsppPlan,
                safeForReadOnly: false
            },
            {
                displayName: 'DELETE SELECTED',
                action: me.deletePlan,
                safeForReadOnly: false
            }
        ];

        // the grid will use this url and track on the "id" property of the row entity on the end to get to a detail page
        me.detailRelativeUrl = '/em/Settings/EsppPlans/Detail/';

        // Data load
        var dataPromise = me.esppPlanService.getesppPlanList();
        me.datasourcePromise = dataPromise;
    }
})();