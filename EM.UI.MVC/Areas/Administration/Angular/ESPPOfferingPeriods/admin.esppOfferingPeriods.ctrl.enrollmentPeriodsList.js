(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEOPEnrollmentPeriodsListController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "$uibModal", "uiAlertsService", "$state", "$confirm", "$q"];

    function ctrlFn(adminEsppOfferingPeriodsService, $uibModal, uiAlertsService, $state, $confirm, $q) {

        var vm = this;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.isLoadingEnrollmentPeriod = { active: false };
        vm.selectedEnrollmentPeriod = [];

        var activeEnrollmentPromise = vm.offeringPeriodsSvc.getActiveEnrollmentPeriod(vm.offeringPeriodsSvc.selectedOfferingPeriodId);
        activeEnrollmentPromise.then(function (result) {
            if (result.value == 0)
                vm.offeringPeriodsSvc.offeringPeriod.activeEnrollmentPeriod = "No";
            else vm.offeringPeriodsSvc.offeringPeriod.activeEnrollmentPeriod = "Yes";
        });

        vm.columnDefs = [
            { field: "enrollmentNumber", displayName: "ENROLLMENT PERIOD NUMBER", visible: true },
            { field: "description", displayName: "DESCRIPTION", visible: true, width: 300 },
            { field: "beginDate", displayName: "OPEN DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date", cellClass: "grid-align-center" },
            { field: "endDate", displayName: "CLOSE DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date", cellClass: "grid-align-center" },
            { field: "closeDayCutOffTime", displayName: "CLOSE DAY CUTOFF TIME", visible: true },
            { field: "appliesToPurchasePeriod", displayName: "APPLIES TO PURCHASE PERIOD", visible: true }
        ];

        vm.actionList = [
            {
                displayName: "NEW ENROLLMENT PERIOD",
                action: enrollmentPeriodDetail,
                safeForReadOnly: false
            },
            {
                displayName: "DELETE SELECTED",
                action: deleteSelected,
                safeForReadOnly: false
            }
        ];

        vm.rowOnClick = function(rowEntity) {
            enrollmentPeriodDetail(rowEntity);
        }

        vm.dataSourcePromise = vm.offeringPeriodsSvc
            .getEnrollmentPeriods(vm.offeringPeriodsSvc.selectedOfferingPeriodId);

        function enrollmentPeriodDetail(rowEntity) {
            uiAlertsService.clearAlerts();

            var isCreatingNew = !angular.isDefined(rowEntity);
            var uibModalInsance = $uibModal.open({
                templateUrl: "/em/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.modal.enrollmentPeriodDetail.html",
                controller: "adminEsppOfferingPeriodsEnrollmentPeriodDetailController",
                controllerAs: "ctrl",
                size: "enrollment-period",
                backdrop: 'static',
                keyboard: false,
                resolve: {
                    enrollmentPeriod: function () {
                        return angular.copy(rowEntity); 
                    },
                    isCreatingNew: function() {
                        return isCreatingNew;
                    }
                }
            });

            uibModalInsance.result.then(function (isSaved) {
                if (isSaved) {
                    uiAlertsService.createSavedAlert();
                }

                $state.reload();
            });
        }



        function deleteSelected() {

            $confirm({ text: "Selected enrollment period(s) will be deleted. This cannot be reversed." },
                { size: "sm" })
                .then(function() {
                    uiAlertsService.clearAlerts();
                    vm.isLoadingEnrollmentPeriod.active = true;

                    var alert = {
                        type: 'info',
                        message: 'Deleting ' + vm.selectedEnrollmentPeriod.length + ' enrollment period(s)...'
                    }
                    uiAlertsService.addNewAlert(alert);
                    var promises = [];
                    vm.selectedEnrollmentPeriod.forEach(function(enrollmentPeriod) {
                        promises.push(adminEsppOfferingPeriodsService
                            .deleteEnrollmentPeriod(Number(vm.offeringPeriodsSvc.selectedOfferingPeriodId),
                                enrollmentPeriod.id));
                    });

                    $q.all(promises)
                        .then(function (results) {
                            var successfulCount = 0;

                            results.forEach(function(result) {
                                if (result.successful) successfulCount++;
                            });

                            if (successfulCount === vm.selectedEnrollmentPeriod.length) {
                                alert.type = 'success';
                                alert.message = 'Deleted ' + successfulCount + ' period(s).';
                            } else {
                                alert.type = 'success';
                                alert.message = 'Unable to delete all the selected enrollment period(s).';
                            }

                            uiAlertsService.clearAlerts();

                            uiAlertsService.addNewAlert(alert);

                            vm.isLoadingEnrollmentPeriod.active = false;

                            $state.reload();

                        }, function(err) {
                            uiAlertsService.clearAlerts(alert);
                            uiAlertsService.createErrorAlert(err);
                            vm.isLoadingEnrollmentPeriod.active = false;
                        });
                });
        }
    }
})();