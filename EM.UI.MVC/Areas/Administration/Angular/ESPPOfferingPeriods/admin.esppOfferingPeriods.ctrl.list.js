(function() {
    angular.module("admin.esppOfferingPeriods").controller("adminEsppOfferingPeriodsListController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "$confirm", "uiAlertsService", "$scope", "$q"];

    function ctrlFn(adminEsppOfferingPeriodsService, $confirm, uiAlertsService, $scope, $q) {
        var vm = this;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.dataSourcePromise = vm.offeringPeriodsSvc.getEsppOfferingPeriods();

        vm.spinnerStatus = { active: false };
        vm.selectedRows = [];
        currentContext.set("ADMINISTRATION.ESPPOFFERINGPERIODS");
        vm.detailRelativeUrl = '/em/Administration/ESPPOfferingPeriods/Detail/';
        vm.pageSource = 'ESPPOfferingPeriods';

        vm.refreshAfterDelDirFn = null;

        vm.setRefreshAfterDelFn = function (directiveFn) {
            vm.refreshAfterDelDirFn = directiveFn;
        };

        vm.columnDefs = [
            { field: "offeringPeriodNumber", displayName: "OFFERING PERIOD NUMBER", visible: true, type: "number" },
            {
                field: "beginDate", displayName: "BEGIN DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date",
                cellClass: "grid-align-center"
            },
            { 
                field: "endDate", displayName: "END DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date",
                cellClass: "grid-align-center"
            },
            { field: "plan.planName", displayName: "PLAN NAME", visible: true },
            { field: "status", displayName: "STATUS", visible: true, filter: { type: "select" } },
            { field: "enrolledCount", displayName: "ENROLLED", visibile: true},
            { field: "activeEnrollmentPeriod", displayName: "OPEN ENROLLMENT PERIOD", visibile: true, filter: {type: "select"}},
            { field: "activePurchasePeriod", displayName: "ACTIVE PURCHASE PERIOD", visible: true, filter: { type: "select" } },
            { field: "resetDate", displayName: "RESET DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date", cellClass: "grid-align-center" },
            { field: "resetToOPNumber", displayName: "RESET TO OP NUMBER", visible: true, type: "number" }
        ];


        vm.actionList = [
            {
                displayName: "NEW OFFERING PERIOD",
                action: newOfferingPeriod,
                safeForReadOnly: false
            },
            {
                displayName: "DELETE SELECTED",
                action: deleteSelected,
                safeForReadOnly: false
            }
        ];

        function newOfferingPeriod() {
            window.location.href = '/em/Administration/ESPPOfferingPeriods/Detail/0#/Profile';
        }

        function deleteSelected() {

            $confirm({ text: 'Deleting an offering period is permanent and cannot be undone. All purchase periods, contributions and purchases' +
                                ' associated with the offering period will also be deleted.  Are you sure ?' }, { size: 'sm' }).then(function () {
                uiAlertsService.clearAlerts();
                vm.spinnerStatus.active = true;

                var alert = {
                    type: 'info',
                    message: 'Deleting ' + vm.selectedRows.length + ' Offering Period(s)...'
                }
                uiAlertsService.addNewAlert(alert);

                var promises = [];
                vm.selectedRows.forEach(function (offeringPeriod) {
                    promises.push(adminEsppOfferingPeriodsService.deleteOfferingPeriod(offeringPeriod.id));
                });

                $q.all(promises).then(function (results) {
                    var successfulCount = 0;
                    results.forEach(function (result) {
                        if (result.successful) successfulCount++;
                    });

                    if (successfulCount === vm.selectedRows.length) {
                        alert.type = 'success';
                        alert.message = 'Deleted ' + successfulCount + ' offering period(s).';
                    } else {
                        alert.type = "success";
                        alert.message = "Unable to delete " +
                            (vm.selectedRows.length - successfulCount) +
                            " offering period(s).";
                    } 

                    uiAlertsService.clearAlerts();

                    uiAlertsService.addNewAlert(alert);

                    vm.refreshAfterDelDirFn();

                    vm.spinnerStatus.active = false;

                }, function (err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                    vm.spinnerStatus.active = false;

                });
            });
        }

        $scope.$watch(function () {
            return vm.selectedRows;
        },
                function (newVal, oldVal) {
                    vm.actionList.forEach(function (action) {
                        if (action.displayName === "DELETE SELECTED") {
                            action.disabled = newVal.length === 0;
                        }
                    });
                });

    }
})();